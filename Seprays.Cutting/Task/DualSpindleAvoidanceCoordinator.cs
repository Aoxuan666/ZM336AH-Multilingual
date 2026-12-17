using Seprays.Core;
using Seprays.Model;
using Seprays.Motion;
using System;
using System.Threading;

namespace Seprays.Cutting
{
    /// <summary>
    /// 双主轴模式下左右主轴（X1 / X2）干涉区安全避让协调器。
    /// 约定：
    /// - 左主轴（平台 1 / X1）：posX >= SafeAvoidanceX 视为进入干涉区，退让位 SafeLocationX，安全高度 SafeZ。
    /// - 右主轴（平台 2 / X2）：posX >= SafeAvoidanceX2 视为进入干涉区，退让位 SafeLocationX2，安全高度 SafeZ2。
    /// - 非干涉区可并行作业；进入干涉区前必须独占干涉区并确保另一侧主轴已抬 Z 并退至干涉区外。
    ///
    /// 20261123 变更：
    /// - EnsureMoveXSafe / EnsureMoveXSafeForOwnedTask 新增 retreatSelfBeforeWait 参数；
    ///   置 true 时（扫码、测高等可让路的工位），申请不到干涉区会先把本侧抬 Z 退 X 到安全位，
    ///   再进入等待，不再原地"不动作"。切割任务保持默认 false，行为不变。
    /// - 新增 RetreatSelfToSafe / TryClaimRetreat / ReleaseRetreat，
    ///   与 EnsureOtherSpindleClear 共用 _retreatingPlat 认领，避免两方同时控制同一根轴。
    /// </summary>
    public static class DualSpindleAvoidanceCoordinator
    {
        private static readonly object _sync = new object();

        // 当前占用干涉区的平台号：0-无占用，1-左主轴(X1)，2-右主轴(X2)
        private static int _zoneOwnerPlat = 0;

        // 同一平台的重入嵌套计数
        private static int _zoneOwnerDepth = 0;

        // 当前正在等待进入干涉区的平台号：0-无，1-左，2-右
        private static int _waitingPlat = 0;

        // 标记某平台轴是否正被退让动作占用（自己退让或对方代退），防止并发控制同一根轴
        private static readonly bool[] _retreatingPlat = new bool[3];

        private const float PositionTolerance = 0.1f;
        private const float ArriveVerifyTolerance = 0.5f;
        private const int PollIntervalMs = 20;

        /// <summary>
        /// 当前是否处于双主轴模式
        /// </summary>
        public static bool IsDoubleSpindle(SystemParam sysParam)
        {
            return sysParam != null && sysParam.spindlesType == SpindlesType.DoubleCutter;
        }

        /// <summary>
        /// 获取指定平台的轴号及安全参数
        /// </summary>
        public static bool TryGetSpindleParams(
            int platName,
            SystemParam sysParam,
            out int axisX,
            out int axisZ,
            out float safeAvoidanceX,
            out float safeLocationX,
            out float safeZ)
        {
            axisX = -1;
            axisZ = -1;
            safeAvoidanceX = 0f;
            safeLocationX = 0f;
            safeZ = 0f;
            if (sysParam == null)
            {
                return false;
            }
            if (platName == 1)
            {
                axisX = sysParam.iAxisX;
                axisZ = sysParam.iAxisZ;
                safeAvoidanceX = sysParam.SafeAvoidanceX;
                safeLocationX = sysParam.SafeLocationX;
                safeZ = sysParam.SafeZ;
                return axisX != -1;
            }
            if (platName == 2)
            {
                axisX = sysParam.iAxisX2;
                axisZ = sysParam.iAxisZ2;
                safeAvoidanceX = sysParam.SafeAvoidanceX2;
                safeLocationX = sysParam.SafeLocationX2;
                safeZ = sysParam.SafeZ2;
                return axisX != -1;
            }
            return false;
        }

        /// <summary>
        /// 判断指定平台 X 坐标是否位于干涉区内
        /// 注意：若 X2 与 X1 同向（非镜像轴），2 号平台应改为 posX &lt;= SafeAvoidanceX2
        /// </summary>
        public static bool IsInInterferenceZone(int platName, float posX, SystemParam sysParam)
        {
            if (sysParam == null)
            {
                return false;
            }
            if (platName == 1)
            {
                return posX >= sysParam.SafeAvoidanceX;
            }
            if (platName == 2)
            {
                return posX >= sysParam.SafeAvoidanceX2;
            }
            return false;
        }

        /// <summary>
        /// 查询指定平台当前是否持有干涉区
        /// </summary>
        public static bool IsZoneOwner(int platName)
        {
            lock (_sync)
            {
                return _zoneOwnerPlat == platName && _zoneOwnerDepth > 0;
            }
        }

        /// <summary>
        /// 查询另一侧平台是否正在等待进入干涉区
        /// </summary>
        public static bool IsOtherWaiting(int platName)
        {
            int otherPlat = GetOtherPlat(platName);
            if (otherPlat == 0)
            {
                return false;
            }
            lock (_sync)
            {
                return _waitingPlat == otherPlat;
            }
        }

        /// <summary>
        /// 移动 X 轴前的安全避让检查（可重入作用域，配合 ReleaseZone 使用）。
        /// 若当前位置与目标位置均不在干涉区内，则不阻塞对方，允许双主轴并行；
        /// 若涉及干涉区（或 forceEnterZone=true），则独占干涉区并确保另一侧主轴已退至安全位。
        /// </summary>
        /// <param name="retreatSelfBeforeWait">
        /// true：申请不到干涉区时，先把本侧抬 Z 退 X 到安全位再等待（扫码、测高等工位使用）；
        /// false：保持原行为，原地等待（切割任务使用）。
        /// </param>
        public static bool EnsureMoveXSafe(
            int platName,
            float maxTargetX,
            IZMSeries motion,
            SystemParam sysParam,
            Func<bool> shouldAbort,
            ref int err,
            out bool acquiredZone,
            bool forceEnterZone = false,
            bool retreatSelfBeforeWait = false)
        {
            acquiredZone = false;
            err = 0;

            if (!IsDoubleSpindle(sysParam) || motion == null)
            {
                return true;
            }

            int myAxisX, myAxisZ;
            float mySafeAvoidX, mySafeLocX, mySafeZ;
            if (!TryGetSpindleParams(platName, sysParam, out myAxisX, out myAxisZ, out mySafeAvoidX, out mySafeLocX, out mySafeZ))
            {
                return true;
            }

            int otherPlat = GetOtherPlat(platName);
            int otherAxisX, otherAxisZ;
            float otherSafeAvoidX, otherSafeLocX, otherSafeZ;
            if (!TryGetSpindleParams(otherPlat, sysParam, out otherAxisX, out otherAxisZ, out otherSafeAvoidX, out otherSafeLocX, out otherSafeZ))
            {
                return true;
            }

            // 1. 若对方正在帮助本侧执行退让运动，先等待该次退让动作结束，避免双线程同时控制同一轴
            if (!WaitWhileBeingRetreated(platName, shouldAbort))
            {
                return false;
            }

            // 2. 读取本侧当前 X 位置，判断本次移动是否涉及干涉区
            float curPosX = 0f;
            if (!motion.GetPosition(myAxisX, ref curPosX, ref err))
            {
                MyLog.ErrLog("DualSpindleAvoidance GetPosition ERR:" + err);
                return false;
            }

            bool needsZone = forceEnterZone
                || IsInInterferenceZone(platName, maxTargetX, sysParam)
                || IsInInterferenceZone(platName, curPosX, sysParam);

            if (!needsZone)
            {
                return true;
            }

            // 3. 申请独占干涉区（同一平台支持重入）
            if (!AcquireZoneLock(platName, motion, sysParam, shouldAbort, retreatSelfBeforeWait, ref err))
            {
                return false;
            }

            acquiredZone = true;

            // 4. 确保另一侧主轴已离开干涉区（如对方空闲停留在干涉区内，则先抬 Z 再退至安全位）
            if (!EnsureOtherSpindleClear(platName, motion, sysParam, shouldAbort, ref err))
            {
                int releaseErr = 0;
                ReleaseZone(platName, motion, sysParam, false, false, shouldAbort, ref releaseErr);
                acquiredZone = false;
                return false;
            }

            return true;
        }

        /// <summary>
        /// 在长任务循环中确保干涉区（若当前平台已持有干涉区，则不重复叠加深度，仅复核对方安全位）
        /// </summary>
        public static bool EnsureMoveXSafeForOwnedTask(
            int platName,
            float maxTargetX,
            IZMSeries motion,
            SystemParam sysParam,
            Func<bool> shouldAbort,
            ref int err,
            out bool isNowZoneOwner,
            bool forceEnterZone = false,
            bool retreatSelfBeforeWait = false)
        {
            isNowZoneOwner = false;
            err = 0;

            if (!IsDoubleSpindle(sysParam) || motion == null)
            {
                return true;
            }

            if (IsZoneOwner(platName))
            {
                int myAxisX, myAxisZ;
                float mySafeAvoidX, mySafeLocX, mySafeZ;
                if (!TryGetSpindleParams(platName, sysParam, out myAxisX, out myAxisZ, out mySafeAvoidX, out mySafeLocX, out mySafeZ))
                {
                    return true;
                }

                float curPosX = 0f;
                if (!motion.GetPosition(myAxisX, ref curPosX, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance GetPosition ERR:" + err);
                    return false;
                }

                bool stillNeedsZone = forceEnterZone
                    || IsInInterferenceZone(platName, maxTargetX, sysParam)
                    || IsInInterferenceZone(platName, curPosX, sysParam);

                if (!stillNeedsZone)
                {
                    // 当前位置与目标均已离开干涉区，立即释放干涉区让对方并行
                    ReleaseAllForPlatform(platName, motion, sysParam, false, false, shouldAbort, ref err);
                    isNowZoneOwner = false;
                    return true;
                }

                // 已持有干涉区，快速复核对方确实在安全区外
                if (!EnsureOtherSpindleClear(platName, motion, sysParam, shouldAbort, ref err))
                {
                    return false;
                }

                isNowZoneOwner = true;
                return true;
            }

            bool acquired;
            if (!EnsureMoveXSafe(platName, maxTargetX, motion, sysParam, shouldAbort, ref err, out acquired, forceEnterZone, retreatSelfBeforeWait))
            {
                return false;
            }

            isNowZoneOwner = acquired || IsZoneOwner(platName);
            return true;
        }

        /// <summary>
        /// 申请干涉区。
        /// retreatSelfBeforeWait=true 时，被对方占用期间会先把本侧抬 Z、退 X 到安全位，再进入等待。
        /// </summary>
        private static bool AcquireZoneLock(
            int platName,
            IZMSeries motion,
            SystemParam sysParam,
            Func<bool> shouldAbort,
            bool retreatSelfBeforeWait,
            ref int err)
        {
            bool selfRetreated = false;

            while (true)
            {
                bool needSelfRetreatBeforeWait = false;

                lock (_sync)
                {
                    if (shouldAbort != null && shouldAbort())
                    {
                        if (_waitingPlat == platName)
                        {
                            _waitingPlat = 0;
                        }
                        return false;
                    }

                    if (_zoneOwnerPlat == 0 || _zoneOwnerPlat == platName)
                    {
                        _zoneOwnerPlat = platName;
                        _zoneOwnerDepth++;
                        if (_waitingPlat == platName)
                        {
                            _waitingPlat = 0;
                        }
                        return true;
                    }

                    // 另一侧正在占用干涉区，登记等待状态
                    _waitingPlat = platName;
                }

                // ① 主动退安全位（扫码/测高），整次等待只做一次
                if (retreatSelfBeforeWait && !selfRetreated)
                {
                    if (!RetreatSelfToSafe(platName, motion, sysParam, shouldAbort, ref err))
                    {
                        lock (_sync)
                        {
                            if (_waitingPlat == platName)
                            {
                                _waitingPlat = 0;
                            }
                        }
                        return false;
                    }
                    selfRetreated = true;
                }

                // ② 切割侧兜底：若本侧当前意外停留在干涉区内，先自行退至安全位再继续等待，防止互锁僵持
                //    retreatSelfBeforeWait=true 时①已覆盖该职责，这里不再重复执行，避免配置异常时每 50ms 重复下发运动
                if (!retreatSelfBeforeWait)
                {
                    int myAxisX, myAxisZ;
                    float mySafeAvoidX, mySafeLocX, mySafeZ;
                    if (TryGetSpindleParams(platName, sysParam, out myAxisX, out myAxisZ, out mySafeAvoidX, out mySafeLocX, out mySafeZ))
                    {
                        float curPosX = 0f;
                        if (motion.GetPosition(myAxisX, ref curPosX, ref err) && IsInInterferenceZone(platName, curPosX, sysParam))
                        {
                            needSelfRetreatBeforeWait = true;
                        }
                    }

                    if (needSelfRetreatBeforeWait)
                    {
                        if (!RetreatSpindleIfInZone(platName, motion, sysParam, shouldAbort, ref err))
                        {
                            lock (_sync)
                            {
                                if (_waitingPlat == platName)
                                {
                                    _waitingPlat = 0;
                                }
                            }
                            return false;
                        }
                    }
                }

                lock (_sync)
                {
                    if (shouldAbort != null && shouldAbort())
                    {
                        if (_waitingPlat == platName)
                        {
                            _waitingPlat = 0;
                        }
                        return false;
                    }
                    if (_zoneOwnerPlat != 0 && _zoneOwnerPlat != platName)
                    {
                        Monitor.Wait(_sync, 50);
                    }
                }
            }
        }

        /// <summary>
        /// 本侧主动退回安全位：抬 Z 到安全高度 → 退 X 到安全位。
        /// 与 EnsureOtherSpindleClear 共用 _retreatingPlat 认领，避免两方同时控制同一根轴。
        /// </summary>
        private static bool RetreatSelfToSafe(
            int platName,
            IZMSeries motion,
            SystemParam sysParam,
            Func<bool> shouldAbort,
            ref int err)
        {
            int axisX, axisZ;
            float safeAvoidX, safeLocX, safeZ;
            if (!TryGetSpindleParams(platName, sysParam, out axisX, out axisZ, out safeAvoidX, out safeLocX, out safeZ))
            {
                return true;   // 非双主轴或参数缺失，不做处理
            }

            if (shouldAbort != null && shouldAbort())
            {
                return false;
            }

            // 对方可能正在帮本侧退让，认领不到就等它做完
            if (!TryClaimRetreat(platName))
            {
                if (!WaitWhileBeingRetreated(platName, shouldAbort))
                {
                    return false;
                }
                if (!TryClaimRetreat(platName))
                {
                    return false;
                }
            }

            try
            {
                float curPosX = 0f;
                if (!motion.GetPosition(axisX, ref curPosX, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance RetreatSelf GetPosition ERR:" + err);
                    return false;
                }

                // 已在安全位且确实不在干涉区，无需动作
                bool atSafeLoc = Math.Abs(curPosX - safeLocX) <= PositionTolerance;
                if (atSafeLoc && !IsInInterferenceZone(platName, curPosX, sysParam))
                {
                    return true;
                }

                // 1) 先抬 Z，避免带刀横移
                if (axisZ != -1)
                {
                    if (!WaitAxisStopped(axisZ, motion, shouldAbort, ref err))
                    {
                        return false;
                    }
                    if (!motion.Move(axisZ, safeZ, true, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance RetreatSelf Move Z ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(axisZ, safeZ, PositionTolerance, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance RetreatSelf Wait Z ERR:" + err);
                        return false;
                    }
                }

                // 2) 再退 X
                if (!atSafeLoc)
                {
                    if (!WaitAxisStopped(axisX, motion, shouldAbort, ref err))
                    {
                        return false;
                    }
                    if (!motion.Move(axisX, safeLocX, true, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance RetreatSelf Move X ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(axisX, safeLocX, PositionTolerance, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance RetreatSelf Wait X ERR:" + err);
                        return false;
                    }
                }

                return true;
            }
            finally
            {
                ReleaseRetreat(platName);
            }
        }

        /// <summary>
        /// 认领某平台的退让权（同一根轴同一时刻只允许一个执行者）
        /// </summary>
        private static bool TryClaimRetreat(int platName)
        {
            lock (_sync)
            {
                if (_retreatingPlat[platName])
                {
                    return false;
                }
                _retreatingPlat[platName] = true;
                return true;
            }
        }

        /// <summary>
        /// 释放退让权
        /// </summary>
        private static void ReleaseRetreat(int platName)
        {
            lock (_sync)
            {
                _retreatingPlat[platName] = false;
                Monitor.PulseAll(_sync);
            }
        }

        /// <summary>
        /// 释放一层干涉区占用；当最外层释放时，若对方正在等待或要求强制退避，且本侧仍在干涉区内，则先抬 Z 并将本侧 X 退至安全位后再释放。
        /// </summary>
        public static bool ReleaseZone(
            int platName,
            IZMSeries motion,
            SystemParam sysParam,
            bool retreatIfWaiting,
            bool forceRetreatIfInZone,
            Func<bool> shouldAbort,
            ref int err)
        {
            err = 0;
            bool shouldReleaseOuter = false;
            bool otherWaiting = false;
            int otherPlat = GetOtherPlat(platName);

            lock (_sync)
            {
                if (_zoneOwnerPlat != platName || _zoneOwnerDepth <= 0)
                {
                    return true;
                }
                if (_zoneOwnerDepth > 1)
                {
                    _zoneOwnerDepth--;
                    return true;
                }
                shouldReleaseOuter = true;
                otherWaiting = (otherPlat != 0 && _waitingPlat == otherPlat);
            }

            if (!shouldReleaseOuter)
            {
                return true;
            }

            bool ret = true;
            try
            {
                bool needRetreat = (forceRetreatIfInZone || (retreatIfWaiting && otherWaiting))
                    && IsDoubleSpindle(sysParam)
                    && motion != null
                    && (shouldAbort == null || !shouldAbort());

                if (needRetreat)
                {
                    ret = RetreatSpindleIfInZone(platName, motion, sysParam, shouldAbort, ref err);
                }
            }
            finally
            {
                lock (_sync)
                {
                    if (_zoneOwnerPlat == platName)
                    {
                        _zoneOwnerDepth = 0;
                        _zoneOwnerPlat = 0;
                        Monitor.PulseAll(_sync);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 释放指定平台的全部干涉区嵌套计数（用于任务结束 / finally / 异常清理）
        /// </summary>
        public static bool ReleaseAllForPlatform(
            int platName,
            IZMSeries motion,
            SystemParam sysParam,
            bool retreatIfWaiting,
            bool forceRetreatIfInZone,
            Func<bool> shouldAbort,
            ref int err)
        {
            err = 0;
            bool isOwner = false;
            bool otherWaiting = false;
            int otherPlat = GetOtherPlat(platName);

            lock (_sync)
            {
                if (_zoneOwnerPlat != platName)
                {
                    if (_waitingPlat == platName)
                    {
                        _waitingPlat = 0;
                        Monitor.PulseAll(_sync);
                    }
                    return true;
                }
                isOwner = true;
                otherWaiting = (otherPlat != 0 && _waitingPlat == otherPlat);
            }

            if (!isOwner)
            {
                return true;
            }

            bool ret = true;
            try
            {
                bool needRetreat = (forceRetreatIfInZone || (retreatIfWaiting && otherWaiting))
                    && IsDoubleSpindle(sysParam)
                    && motion != null
                    && (shouldAbort == null || !shouldAbort());

                if (needRetreat)
                {
                    ret = RetreatSpindleIfInZone(platName, motion, sysParam, shouldAbort, ref err);
                }
            }
            finally
            {
                lock (_sync)
                {
                    if (_zoneOwnerPlat == platName)
                    {
                        _zoneOwnerDepth = 0;
                        _zoneOwnerPlat = 0;
                    }
                    if (_waitingPlat == platName)
                    {
                        _waitingPlat = 0;
                    }
                    Monitor.PulseAll(_sync);
                }
            }

            return ret;
        }

        /// <summary>
        /// 若当前平台持有干涉区但实际 X 坐标已离开干涉区，则立即释放占用以便对方并行
        /// </summary>
        public static void ReleaseIfOutOfZone(int platName, IZMSeries motion, SystemParam sysParam)
        {
            if (!IsDoubleSpindle(sysParam) || motion == null || !IsZoneOwner(platName))
            {
                return;
            }

            int myAxisX, myAxisZ;
            float mySafeAvoidX, mySafeLocX, mySafeZ;
            if (!TryGetSpindleParams(platName, sysParam, out myAxisX, out myAxisZ, out mySafeAvoidX, out mySafeLocX, out mySafeZ))
            {
                return;
            }

            int err = 0;
            float curPosX = 0f;
            if (!motion.GetPosition(myAxisX, ref curPosX, ref err))
            {
                return;
            }

            if (!IsInInterferenceZone(platName, curPosX, sysParam))
            {
                lock (_sync)
                {
                    if (_zoneOwnerPlat == platName)
                    {
                        _zoneOwnerDepth = 0;
                        _zoneOwnerPlat = 0;
                        Monitor.PulseAll(_sync);
                    }
                }
            }
        }

        /// <summary>
        /// 强制释放指定平台的占用与等待状态（停止/急停时调用，不下发运动指令）
        /// </summary>
        public static void ForceRelease(int platName)
        {
            lock (_sync)
            {
                if (_zoneOwnerPlat == platName)
                {
                    _zoneOwnerPlat = 0;
                    _zoneOwnerDepth = 0;
                }
                if (_waitingPlat == platName)
                {
                    _waitingPlat = 0;
                }
                if (platName >= 1 && platName <= 2)
                {
                    _retreatingPlat[platName] = false;
                }
                Monitor.PulseAll(_sync);
            }
        }

        /// <summary>
        /// 全局重置（急停 / 退出服务时调用，唤醒所有等待线程）
        /// </summary>
        public static void ResetAll()
        {
            lock (_sync)
            {
                _zoneOwnerPlat = 0;
                _zoneOwnerDepth = 0;
                _waitingPlat = 0;
                _retreatingPlat[1] = false;
                _retreatingPlat[2] = false;
                Monitor.PulseAll(_sync);
            }
        }

        /// <summary>
        /// 唤醒所有等待线程以立即响应中止条件
        /// </summary>
        public static void NotifyAbort()
        {
            lock (_sync)
            {
                Monitor.PulseAll(_sync);
            }
        }

        private static int GetOtherPlat(int platName)
        {
            if (platName == 1) return 2;
            if (platName == 2) return 1;
            return 0;
        }

        private static bool WaitWhileBeingRetreated(int platName, Func<bool> shouldAbort)
        {
            if (platName < 1 || platName > 2)
            {
                return true;
            }
            lock (_sync)
            {
                while (_retreatingPlat[platName])
                {
                    if (shouldAbort != null && shouldAbort())
                    {
                        return false;
                    }
                    Monitor.Wait(_sync, PollIntervalMs);
                }
            }
            return true;
        }

        /// <summary>
        /// 确保另一侧主轴已离开干涉区：若在区内，先抬对方 Z 到安全高度，再退对方 X 到安全位。
        /// 与 RetreatSelfToSafe 共用 _retreatingPlat 认领互斥。
        /// </summary>
        private static bool EnsureOtherSpindleClear(
            int platName,
            IZMSeries motion,
            SystemParam sysParam,
            Func<bool> shouldAbort,
            ref int err)
        {
            int otherPlat = GetOtherPlat(platName);
            int otherAxisX, otherAxisZ;
            float otherSafeAvoidX, otherSafeLocX, otherSafeZ;
            if (!TryGetSpindleParams(otherPlat, sysParam, out otherAxisX, out otherAxisZ, out otherSafeAvoidX, out otherSafeLocX, out otherSafeZ))
            {
                return true;
            }

            float otherPosX = 0f;
            if (!motion.GetPosition(otherAxisX, ref otherPosX, ref err))
            {
                MyLog.ErrLog("DualSpindleAvoidance GetPosition(other) ERR:" + err);
                return false;
            }

            if (!IsInInterferenceZone(otherPlat, otherPosX, sysParam))
            {
                return true;
            }

            // 若对方 X 轴尚未停止，先等待其停止（例如刚完成一次离开干涉区的运动）
            if (!WaitAxisStopped(otherAxisX, motion, shouldAbort, ref err))
            {
                return false;
            }

            // 停止后复测对方位置
            if (!motion.GetPosition(otherAxisX, ref otherPosX, ref err))
            {
                MyLog.ErrLog("DualSpindleAvoidance GetPosition(other after stop) ERR:" + err);
                return false;
            }

            if (!IsInInterferenceZone(otherPlat, otherPosX, sysParam))
            {
                return true;
            }

            // 认领对方轴的退让权：若对方正在自行退让，等它做完再判断
            while (!TryClaimRetreat(otherPlat))
            {
                if (shouldAbort != null && shouldAbort())
                {
                    return false;
                }
                lock (_sync)
                {
                    Monitor.Wait(_sync, PollIntervalMs);
                }
            }

            try
            {
                // 认领成功后复测：对方可能已经自己退到安全位了
                if (!motion.GetPosition(otherAxisX, ref otherPosX, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance GetPosition(other after claim) ERR:" + err);
                    return false;
                }
                if (!IsInInterferenceZone(otherPlat, otherPosX, sysParam))
                {
                    return true;
                }

                if (otherAxisZ != -1)
                {
                    if (!WaitAxisStopped(otherAxisZ, motion, shouldAbort, ref err))
                    {
                        return false;
                    }
                    if (!motion.Move(otherAxisZ, otherSafeZ, true, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance Move otherZ ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(otherAxisZ, otherSafeZ, PositionTolerance, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance Wait otherZ ERR:" + err);
                        return false;
                    }
                }

                if (!motion.Move(otherAxisX, otherSafeLocX, true, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance Move otherX ERR:" + err);
                    return false;
                }
                if (!motion.WaitAxis(otherAxisX, otherSafeLocX, PositionTolerance, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance Wait otherX ERR:" + err);
                    return false;
                }

                // 复核到位位置
                if (!motion.GetPosition(otherAxisX, ref otherPosX, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance Verify otherX ERR:" + err);
                    return false;
                }

                bool arrivedSafeLoc = Math.Abs(otherPosX - otherSafeLocX) <= ArriveVerifyTolerance;
                if (IsInInterferenceZone(otherPlat, otherPosX, sysParam) && !arrivedSafeLoc)
                {
                    err = (int)SystemErr.Err_Avoidance_Alarm;
                    MyLog.ErrLog("DualSpindleAvoidance otherX still in interference zone, pos=" + otherPosX);
                    return false;
                }

                return true;
            }
            finally
            {
                ReleaseRetreat(otherPlat);
            }
        }

        private static bool RetreatSpindleIfInZone(
            int platName,
            IZMSeries motion,
            SystemParam sysParam,
            Func<bool> shouldAbort,
            ref int err)
        {
            int axisX, axisZ;
            float safeAvoidX, safeLocX, safeZ;
            if (!TryGetSpindleParams(platName, sysParam, out axisX, out axisZ, out safeAvoidX, out safeLocX, out safeZ))
            {
                return true;
            }

            float posX = 0f;
            if (!motion.GetPosition(axisX, ref posX, ref err))
            {
                MyLog.ErrLog("DualSpindleAvoidance Retreat GetPosition ERR:" + err);
                return false;
            }

            if (!IsInInterferenceZone(platName, posX, sysParam))
            {
                return true;
            }

            if (shouldAbort != null && shouldAbort())
            {
                return false;
            }

            if (!TryClaimRetreat(platName))
            {
                return WaitWhileBeingRetreated(platName, shouldAbort);
            }

            try
            {
                if (axisZ != -1)
                {
                    if (!motion.Move(axisZ, safeZ, true, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance Retreat Move Z ERR:" + err);
                        return false;
                    }
                    if (!motion.WaitAxis(axisZ, safeZ, PositionTolerance, ref err))
                    {
                        MyLog.ErrLog("DualSpindleAvoidance Retreat Wait Z ERR:" + err);
                        return false;
                    }
                }

                if (!motion.Move(axisX, safeLocX, true, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance Retreat Move X ERR:" + err);
                    return false;
                }
                if (!motion.WaitAxis(axisX, safeLocX, PositionTolerance, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance Retreat Wait X ERR:" + err);
                    return false;
                }

                return true;
            }
            finally
            {
                ReleaseRetreat(platName);
            }
        }

        private static bool WaitAxisStopped(int axis, IZMSeries motion, Func<bool> shouldAbort, ref int err)
        {
            bool isStop = false;
            while (true)
            {
                if (shouldAbort != null && shouldAbort())
                {
                    return false;
                }
                if (!motion.IsStop(axis, ref isStop, ref err))
                {
                    MyLog.ErrLog("DualSpindleAvoidance IsStop ERR:" + err);
                    return false;
                }
                if (isStop)
                {
                    return true;
                }
                Thread.Sleep(PollIntervalMs);
            }
        }
    }
}
