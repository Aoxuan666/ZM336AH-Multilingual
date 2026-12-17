using Newtonsoft.Json;
using OfficeOpenXml;
using Seprays.MES.Model;
using Seprays.MES.Model.MachineStateControl;
using Seprays.MES.Tools;
using Seprays.Model;
using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MachineState = Seprays.Model.MachineState;

namespace ZMSYSTEM.MES
{
    public class MesHelpFunc
    {


        /// <summary>
        /// 每批最多上传多少个周期快照
        /// </summary>
        private static int GetUploadBatchCount()
        {
            //int value = global.systemParameter?.MesUploadBatchCount ?? 20;
            int value = 20;
            return value > 0 ? value : 20;
        }

        /// <summary>
        /// 队列为空时是否仍上传一次实时数据
        /// </summary>
        private static bool GetUploadRealtimeWhenQueueEmpty()
        {
            // return global.systemParameter?.MesUploadRealtimeWhenEmpty ?? true;
            return true;
        }

        /// <summary>
        /// 更新当前要上传 MES 的机器数据
        /// </summary>
        public static void UpdateCurrentMesData()
        {
            UpdateCurrentMesData(null);
        }

        /// <summary>
        /// 更新当前要上传 MES 的机器数据，并挂载指定的周期时长批次
        /// </summary>
        /// <param name="durationBatch">
        /// 要随本次上传的周期快照批次；传 null 或空列表表示本次只传实时字段
        /// </param>
        public static void UpdateCurrentMesData(List<StateDurationSnapshot> durationBatch)
        {
            try
            {
                // 写操作加锁
                lock (global.currentSeparatorMesData)
                {
                    FillRealtimeFieldsLocked();
                    FillDurationBatchLocked(durationBatch);
                }
            }
            catch (Exception ex)
            {
                MesLogger.Error($"MES获取当前机器数据时发生异常: [{ex}]");
            }
        }

        /// <summary>
        /// 更新当前要上传MES的机器数据
        /// </summary>
        /// <returns></returns>
        public static void FillRealtimeFieldsLocked()
        {

            try
            {
                global.currentSeparatorMesData.IP = Utils.GetUniqueIPv4Address();
                //global.currentSeparatorMesData.TestResult = "PASS";
                //global.currentSeparatorMesData.ZOver = 0;
                //global.currentSeparatorMesData.EndTime = DateTime.Now;
                global.currentSeparatorMesData.DeviceNumber = global.systemParameter?.MachineCode ?? "";

                global.currentSeparatorMesData.CurrentUsePlatformsType = (AllEnum.CurrentUsePlatformsTypeSeparatorEnum)((global.CurrPlat?.PlatName ?? 1) - 1);

                global.currentSeparatorMesData.UserName = global.curUserAccount?.UserName ?? "";
                global.currentSeparatorMesData.RunFlag = global.RunFlag;
                global.currentSeparatorMesData.IsPause = global.IsPause;
                global.currentSeparatorMesData.isStoping = global.isStoping;
                global.currentSeparatorMesData.SysArmStop = global.SysArmStop;
                global.currentSeparatorMesData.ForcedStop = global.ForcedStop;
                global.currentSeparatorMesData.MachineWorkingTime = TimeSpan.FromMinutes(global.systemParameter?.WorkHours ?? 0);
                global.currentSeparatorMesData.MachinePauseTime = global.systemParameter?.PauseTimeSpan ?? new TimeSpan();
                global.currentSeparatorMesData.MachineDownTime = global.systemParameter?.StopTimeSpan ?? new TimeSpan();
                global.currentSeparatorMesData.MachineFaultTime = global.systemParameter?.Stop_AccidentTimeSpan ?? new TimeSpan();
                global.currentSeparatorMesData.MachineTactTime = global.systemParameter?.ProductionTaktTimeSpan ?? new TimeSpan();
                global.currentSeparatorMesData.ProductCount = (int)(global.systemParameter?.CumulativeProduction ?? 0);
                global.currentSeparatorMesData.CutTaskState_L = (AllEnum.CutTaskStateEnum)(global.LCut?.State ?? 0);
                global.currentSeparatorMesData.CutTaskState_R = (AllEnum.CutTaskStateEnum)(global.RCut?.State ?? 0);
                global.currentSeparatorMesData.MachineStatus = global.Machine?.m_nAlarmCode ?? 0;
                global.currentSeparatorMesData.MachineStatusDesc = GetMaChineStateDescription(global.Machine?.m_nAlarmCode ?? 0);
                global.currentSeparatorMesData.TotalMillSegments = global.systemParameter?.SegmentNuber ?? 0;
                global.currentSeparatorMesData.MillSegment = global.systemParameter?.CurSegmentNuber ?? 0;
                global.currentSeparatorMesData.MillDiameter = global.systemParameter?.CutterDiameter ?? 0;
                global.currentSeparatorMesData.StartTime = DateTime.Now;//需要修改
                global.currentSeparatorMesData.EndTime = DateTime.Now;//需要修改
                global.currentSeparatorMesData.RaiseHeight_Current = (global.CurrPlat != null && global.CurrPlat.PlatName == 2)
                    ? (global.systemParameter?.RightUpCutter ?? 0) : (global.systemParameter?.LeftUpCutter ?? 0);
                // 主轴转速
                if (global.systemParameter.spindlesType == SpindlesType.Cutter)
                {
                    global.currentSeparatorMesData.SpindleSpeed_Current = global.RightSpindle?.RunSpeed ?? 0;
                }
                else if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    global.currentSeparatorMesData.SpindleSpeed_Current = global.RightSawSpindle?.RunSpeed ?? 0;
                }
                else
                {
                    global.currentSeparatorMesData.SpindleSpeed_Current = global.RightSpindle?.RunSpeed ?? 0;
                }
                // 锯片功率(暂无)
                // global.currentSeparatorMesData.SawBladePower;
                global.currentSeparatorMesData.SawBladeTotalDis = global.systemParameter?.SawLifetime ?? 0;
                global.currentSeparatorMesData.SawBladeDis = global.systemParameter?.SawLength ?? 0;
                // 锯片直径(有误)
                // global.currentSeparatorMesData.SawBladeDiameter = global.systemParameter.SawDistance;
                global.currentSeparatorMesData.SawBladeThickness = global.systemParameter?.SawThickness ?? 0;
                // 相机原点位置(暂无)
                // global.currentSeparatorMesData.CameraOrigin_Current = ;
                // 铣刀轻触板面高度(暂无)
                // global.currentSeparatorMesData.TouchSurfaceHeight_Current = ;
                // 马达最大速度设置(暂无)
                // global.currentSeparatorMesData.SpindleSpeed_Max
                // 当前扫描到的条码(暂无)
                // global.currentSeparatorMesData.SN_Current;
                global.currentSeparatorMesData.ProductCount = (int)(global.systemParameter?.CumulativeProduction ?? 0);
                global.currentSeparatorMesData.ProgramName_Left = global.systemParameter?.LeftProjName ?? "";
                global.currentSeparatorMesData.ProgramName_Right = global.systemParameter?.RightProjName ?? "";
                global.currentSeparatorMesData.RaiseHeight_Left = global.systemParameter?.LeftUpCutter ?? 0;
                global.currentSeparatorMesData.RaiseHeight_Right = global.systemParameter?.RightUpCutter ?? 0;
                // 当前平台为右平台
                if (global.CurrPlat != null && global.CurrPlat.PlatName == 2)
                {
                    global.currentSeparatorMesData.ProgramName_Current = global.systemParameter?.RightProjName ?? "";
                    global.currentSeparatorMesData.MarkPoint_Current = global.rightParameter?.FoolProofPoint ?? new System.Drawing.PointF();
                    global.currentSeparatorMesData.CuttingDepth_Current = global.rightParameter?.PcbThickness ?? 0;
                    global.currentSeparatorMesData.MillDis = Convert.ToDouble((global.systemParameter?.CutDistance2 ?? 0) / 1000.0);
                    // 铣刀总切割距离(暂无)
                    // global.currentSeparatorMesData.MillTotalDis;
                    global.currentSeparatorMesData.Z_AxisSafetyHeight_Current = global.systemParameter?.RightUpCutter ?? 0;
                    global.currentSeparatorMesData.CutSpeed = global.systemParameter?.RightCutSpeed ?? 0;
                    global.currentSeparatorMesData.CutSpeed_Right = global.systemParameter?.RightCutSpeed ?? 0;
                    global.currentSeparatorMesData.BoardThinness = global.rightParameter?.PcbThickness ?? 0;
                    global.currentSeparatorMesData.HandEyePosition_Current = (global.systemParameter?.spindlesType ?? 0) == SpindlesType.Saw ? (global.systemParameter?.deviationXYR ?? new System.Drawing.PointF()) : (global.systemParameter?.deviationXY2 ?? new System.Drawing.PointF());
                    global.currentSeparatorMesData.SpindleToolChangePosition_Current = new System.Drawing.PointF(global.systemParameter?.ChangeLocationX2 ?? 0, global.systemParameter?.SafeLocationY2 ?? 0);
                    global.currentSeparatorMesData.CameraInitialPosition_Current = global.rightParameter?.WorkingHeight ?? 0;
                    global.currentSeparatorMesData.SpindleCheckPosition_Current = global.systemParameter?.BrokenNeedleTestHeightZ2 ?? 0;
                    global.currentSeparatorMesData.CuttingStartTime_Right = global.systemParameter?.CuttingStartTime_Right ?? new DateTime();
                    global.currentSeparatorMesData.CuttingEndTime_Right = global.systemParameter?.CuttingEndTime_Right ?? new DateTime();
                }
                // 当前平台为左平台/未知平台
                //else if (global.CurrPlat.PlatName == 1)
                else
                {
                    global.currentSeparatorMesData.ProgramName_Current = global.systemParameter?.LeftProjName ?? "";
                    global.currentSeparatorMesData.MarkPoint_Current = global.leftParameter?.FoolProofPoint ?? new System.Drawing.PointF();
                    global.currentSeparatorMesData.CuttingDepth_Current = global.leftParameter?.PcbThickness ?? 0;
                    global.currentSeparatorMesData.MillDis = Convert.ToDouble((global.systemParameter?.CutDistance ?? 0) / 1000.0);
                    // 铣刀总切割距离(暂无)
                    // global.currentSeparatorMesData.MillTotalDis,
                    global.currentSeparatorMesData.Z_AxisSafetyHeight_Current = global.systemParameter?.LeftUpCutter ?? 0;
                    global.currentSeparatorMesData.CutSpeed = global.systemParameter?.LeftCutSpeed ?? 0;
                    global.currentSeparatorMesData.CutSpeed_Left = global.systemParameter?.LeftCutSpeed ?? 0;
                    global.currentSeparatorMesData.BoardThinness = global.leftParameter?.PcbThickness ?? 0;
                    global.currentSeparatorMesData.HandEyePosition_Current = (global.systemParameter?.spindlesType ?? 0) == SpindlesType.Saw ? (global.systemParameter?.deviationXYR ?? new System.Drawing.PointF()) : (global.systemParameter?.deviationXY ?? new System.Drawing.PointF());
                    global.currentSeparatorMesData.SpindleToolChangePosition_Current = new System.Drawing.PointF((global.systemParameter?.ChangeLocationX ?? 0), (global.systemParameter?.SafeLocationY1 ?? 0));
                    global.currentSeparatorMesData.CameraInitialPosition_Current = global.leftParameter?.WorkingHeight ?? 0;
                    global.currentSeparatorMesData.SpindleCheckPosition_Current = global.systemParameter?.BrokenNeedleTestHeightZ ?? 0;
                    //global.currentSeparatorMesData.SN_Left = "";
                    //global.currentSeparatorMesData.SN_Current = "";
                    global.currentSeparatorMesData.CuttingStartTime_Left = global.systemParameter?.CuttingStartTime_Left ?? new DateTime();
                    global.currentSeparatorMesData.CuttingEndTime_Left = global.systemParameter?.CuttingEndTime_Left ?? new DateTime();
                }

                // OEE / 报警 / 瓶颈工位 
                FillOeeFieldsLocked();
                FillCapacityFieldsLocked();

            }
            catch (Exception ex)
            {
                MesLogger.Error($"MES获取当前机器数据时发生异常: [{ex}]");
            }
        }
        /// <summary>
        /// 把一批周期快照挂到 MES 对象的周期时长字段上
        /// 必须在持有 <c>global.currentSeparatorMesData</c> 锁的情况下调用
        /// </summary>
        /// <param name="durationBatch">要挂载的周期快照批次；null 或空表示清空周期字段</param>
        private static void FillDurationBatchLocked(List<StateDurationSnapshot> durationBatch)
        {
            List<StateDurationDto> durationDtos = new List<StateDurationDto>();

            if (durationBatch != null)
            {
                foreach (StateDurationSnapshot snapshot in durationBatch)
                {
                    durationDtos.AddRange(snapshot.ToDtos());
                }
            }

            global.currentSeparatorMesData.StateDurations = durationDtos;
            global.currentSeparatorMesData.DurationBatchCount =
                durationBatch == null ? 0 : durationBatch.Count;

            if (durationBatch != null && durationBatch.Count > 0)
            {
                global.currentSeparatorMesData.DurationBatchStart = durationBatch[0].PeriodStart;
                global.currentSeparatorMesData.DurationBatchEnd =
                    durationBatch[durationBatch.Count - 1].PeriodEnd;
            }
            else
            {
                global.currentSeparatorMesData.DurationBatchStart = null;
                global.currentSeparatorMesData.DurationBatchEnd = null;
            }
        }

        /// <summary>
        /// 深拷贝一个对象，用于上传前生成局部快照，避免上传期间全局对象被主逻辑改写
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="source">源对象</param>
        /// <returns>深拷贝后的新对象</returns>
        private static T DeepClone<T>(T source)
        {
            if (source == null)
            {
                return default(T);
            }
            string json = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(json);
        }


        /// <summary>调度一次 MES 上传：周期快照 + 报警事件 + 实时字段</summary>
        /// <returns>成功或接口未启用时返回 true，失败返回 false</returns>
        public static bool ScheduledUploadMachineData()
        {
            int interval = global.systemParameter?.mesDataCollectionInterval ?? 0;
            if (interval <= 0)
            {
                return true;   // 上传禁用
            }

            try
            {
                StateDurationCollector durationCollector = StateDurationCollector.Instance;
                AlarmEventCollector alarmCollector = AlarmEventCollector.Instance;

                int batchCount = GetUploadBatchCount();

                // 分别取两个队列的批次（都不删除）
                List<StateDurationSnapshot> durationBatch = durationCollector.PeekPending(batchCount);
                List<AlarmRecordDto> alarmBatch = alarmCollector.PeekPending(batchCount);

                if (durationBatch.Count == 0 && alarmBatch.Count == 0 && !GetUploadRealtimeWhenQueueEmpty())
                {
                    return true;
                }

                // 锁内填充 + 深拷贝，网络调用在锁外
                GeneralSeparatorDataModel payload;
                lock (global.currentSeparatorMesData)
                {
                    FillRealtimeFieldsLocked();
                    FillDurationBatchLocked(durationBatch);

                    // 报警批次挂上去
                    global.currentSeparatorMesData.AlarmRecords = alarmBatch;

                    payload = DeepClone(global.currentSeparatorMesData);
                }

                MesBaseResultModel<string> result = global.mes.DataAcquisition<string>(payload);

                if (result.InterfaceIsEnable == false)
                {
                    return true;
                }
                if (!result.Result)
                {
                    string noData = Lang.T("无数据返回！");
                    string msg = Lang.F("MES数采接口上传失败! 原因:{0} 返回的数据为:{1}",
                        result.Desc ?? string.Empty,
                        result.Data == null ? noData : string.Join(",", result.Data));
                    MesLogger.Info(msg);
                    //Common.Common.WriteMessage(false, "MesHelpFunc", "ScheduledUploadMachineData",
                    //    (int)SystemErr.Err_MES_Failed, msg);
                    return false;
                }

                // 两类批次都成功才各自确认删除
                if (durationBatch.Count > 0)
                {
                    durationCollector.ConfirmUploaded(durationBatch);
                }
                if (alarmBatch.Count > 0)
                {
                    alarmCollector.ConfirmUploaded(alarmBatch);
                }
                return true;
            }
            catch (Exception ex)
            {
                MesLogger.Error($"MES上传调度异常: [{ex}]");
                return false;
            }
        }

        /// <summary>
        /// 填充 OEE 字段时长从周期快照按当前班次聚合，产量从班次管理器取
        /// 必须在持有 <c>global.currentSeparatorMesData</c> 锁的情况下调用
        /// </summary>
        private static void FillOeeFieldsLocked()
        {
            ShiftManager shift = ShiftManager.Instance;
            DateTime now = DateTime.Now;
            DateTime shiftStart = shift.CurrentShiftStart;

            // 先让班次管理器检查是否跨班（跨班时重置班次起始累计）
            shift.CheckShift(now);

            StateDurationCollector collector = StateDurationCollector.Instance;

            // 时长：周期快照按 [班次开始, now] 聚合，秒 → 分钟，float
            global.currentSeparatorMesData.OeeRunTime = ToMinutes(
                collector.GetGroupSeconds(shiftStart, now, OeeStateGroups.Run));
            global.currentSeparatorMesData.OeeDownTime = ToMinutes(
                collector.GetGroupSeconds(shiftStart, now, OeeStateGroups.Down));
            global.currentSeparatorMesData.OeeWaitingTime = ToMinutes(
                collector.GetGroupSeconds(shiftStart, now, OeeStateGroups.Waiting));
            global.currentSeparatorMesData.OeePauseTime = ToMinutes(
                collector.GetGroupSeconds(shiftStart, now, OeeStateGroups.Pause));

            // 产量：当前累计 − 班次起始累计（班次管理器内部维护）
            global.currentSeparatorMesData.OeeOutput = shift.CurrentShiftOutput;
            global.currentSeparatorMesData.OeeGoodNumber = shift.CurrentShiftGoodNumber;
            global.currentSeparatorMesData.OeeBadNumber = shift.CurrentShiftBadNumber;

            // 班次编号
            global.currentSeparatorMesData.OeeCurrentShift = shift.CurrentShiftIndex;
        }

        /// <summary>
        /// 填充瓶颈工位分析字段：当日 0~23 点每小时 UPH
        /// 必须在持有 <c>global.currentSeparatorMesData</c> 锁的情况下调用
        /// </summary>
        private static void FillCapacityFieldsLocked()
        {
            int[] uph = HourlyOutputStore.Instance.GetHourlyOutput(DateTime.Today);
            global.currentSeparatorMesData.UphByHour = uph;
        }

        /// <summary>OEE 统计用的状态分组</summary>
        public static class OeeStateGroups
        {
            /// <summary>运行类：计入 runTime需按业务确认是否包含 OPERATE</summary>
            public static readonly Seprays.MES.Model.MachineStateControl.MachineState[] Run =
                { Seprays.MES.Model.MachineStateControl.MachineState.RUN,
                Seprays.MES.Model.MachineStateControl.MachineState.STARTING,
                Seprays.MES.Model.MachineStateControl.MachineState.HOME };

            /// <summary>异常类：计入 downTime</summary>
            public static readonly Seprays.MES.Model.MachineStateControl.MachineState[] Down =
                { Seprays.MES.Model.MachineStateControl.MachineState.ERROR,
                Seprays.MES.Model.MachineStateControl.MachineState.HOMEFAIL,
                Seprays.MES.Model.MachineStateControl.MachineState.EMERG };

            /// <summary>待料类：计入 waitingTime需按业务确认 IDEL/STANDBY 归哪类</summary>
            public static readonly Seprays.MES.Model.MachineStateControl.MachineState[] Waiting =
                { Seprays.MES.Model.MachineStateControl.MachineState.IDEL,
                Seprays.MES.Model.MachineStateControl.MachineState.STANDBY };

            /// <summary>停止类：计入 pauseTime</summary>
            public static readonly Seprays.MES.Model.MachineStateControl.MachineState[] Pause =
                { Seprays.MES.Model.MachineStateControl.MachineState.PAUSE,
                Seprays.MES.Model.MachineStateControl.MachineState.STOPPING,
                Seprays.MES.Model.MachineStateControl.MachineState.STOPPED };
        }

        /// <summary>
        /// 将分板机机器状态转换为MES定义的状态
        /// </summary>
        /// <param name="machineState"></param>
        /// <returns></returns>
        public static Seprays.MES.Model.MachineStateControl.MachineState StateTransition(Seprays.Model.MachineState machineState)
        {
            switch (machineState)
            {
                case MachineState.IDEL:
                    return Seprays.MES.Model.MachineStateControl.MachineState.IDEL;
                case MachineState.RUN:
                    return Seprays.MES.Model.MachineStateControl.MachineState.RUN;
                case MachineState.STANDBY:
                    return Seprays.MES.Model.MachineStateControl.MachineState.STANDBY;
                case MachineState.PAUSE:
                    return Seprays.MES.Model.MachineStateControl.MachineState.PAUSE;
                case MachineState.EMERG:
                    return Seprays.MES.Model.MachineStateControl.MachineState.EMERG;
                case MachineState.OPERATE:
                    return Seprays.MES.Model.MachineStateControl.MachineState.OPERATE;
                case MachineState.HOME:
                    return Seprays.MES.Model.MachineStateControl.MachineState.HOME;
                case MachineState.ERROR:
                    return Seprays.MES.Model.MachineStateControl.MachineState.ERROR;
                case MachineState.STOPPING:
                    return Seprays.MES.Model.MachineStateControl.MachineState.STOPPING;
                case MachineState.STOPPED:
                    return Seprays.MES.Model.MachineStateControl.MachineState.STOPPED;
                case MachineState.HOMEFAIL:
                    return Seprays.MES.Model.MachineStateControl.MachineState.HOMEFAIL;
                case MachineState.STARTING:
                    return Seprays.MES.Model.MachineStateControl.MachineState.STARTING;
            }

            return Seprays.MES.Model.MachineStateControl.MachineState.IDEL;
        }

        /// <summary>秒转分钟并保留 2 位小数</summary>
        /// <param name="seconds">秒数</param>
        /// <returns>分钟数</returns>
        private static float ToMinutes(double seconds)
        {
            return (float)Math.Round(seconds / 60.0, 2);
        }



        //  CSV 写入锁
        private static readonly object _csvWriteLock = new object();

        /// <summary>
        /// 获取本地每日 MES 切割数据 CSV 的标准列头（中文基准键）
        /// </summary>
        public static readonly string[] DefaultDailyCsvHeaderKeys = new[]
        {
            "PCB板条码",
            "扫码时间",
            "分板开始时间",
            "分板结束时间",
            "单片工时(s)",
            "档案名称",
            "当日累计产量",
            "主轴1转速",
            "主轴2转速",
            "左切割速度",
            "右切割速度",
            "铣刀1直径",
            "铣刀2直径",
            "铣刀1寿命",
            "铣刀2寿命",
            "锯片寿命",
            "断刀检测情况"
        };

        /// <summary>
        /// 获取按当前语言本地化后的本地 MES 切割数据 CSV 列头
        /// </summary>
        public static string[] GetLocalizedDailyCsvHeaders()
        {
            return DefaultDailyCsvHeaderKeys.Select(k => Lang.T(k)).ToArray();
        }

        /// <summary>
        /// 每次切割完成后将当前小板数据追加写入本地 CSV
        /// </summary>
        /// <param name="model">当前小板数据</param>
        /// <param name="index">1=左平台，2=右平台</param>
        /// <param name="columns">列配置，为空时使用默认列</param>
        /// <returns>写入成功返回 true</returns>
        public static bool WriteCutDataToDailyCsv(
            GeneralSeparatorDataModel model,
            int index,
            List<(string Header, Func<GeneralSeparatorDataModel, object> ValueGetter)> columns = null)
        {
            try
            {
                // 调用方未传入列配置时使用默认配置（表头通过 Lang.T 动态适配当前语言）
                if (columns == null)
                {
                    columns = new List<(string, Func<GeneralSeparatorDataModel, object>)>
                    {
                        ("PCB板条码", m => (index == 1 ? model.SN_Left : model.SN_Right)),
                        ("扫码时间", m => (index == 1 ? model.ScannerStartTime_Left.ToString("yyyy-MM-dd HH:mm:ss") : model.ScannerStartTime_Right.ToString("yyyy-MM-dd HH:mm:ss"))),
                        ("分板开始时间", m => (index == 1 ? model.CuttingStartTime_Left.ToString("yyyy-MM-dd HH:mm:ss") : model.CuttingStartTime_Right.ToString("yyyy-MM-dd HH:mm:ss"))),
                        ("分板结束时间", m => (index == 1 ? model.CuttingEndTime_Left.ToString("yyyy-MM-dd HH:mm:ss") : model.CuttingEndTime_Right.ToString("yyyy-MM-dd HH:mm:ss"))),
                        ("单片工时(s)", m => m.CT),
                        ("档案名称", m => (index == 1 ? model.ProgramName_Left : model.ProgramName_Right)),
                        //("档案名称(左)", m => m.ProgramName_Left),
                        //("档案名称(右)", m => m.ProgramName_Right),
                        ("当日累计产量", m => m.ProductCount),
                        ("主轴1转速", m => m.SpindleSpeed_Current),
                        ("主轴2转速", m => ""), // 暂时没添加 
                        ("左切割速度", m => m.CutSpeed_Left),
                        ("右切割速度", m => m.CutSpeed_Right),
                        ("铣刀1直径", m => m.MillDiameter),
                        ("铣刀2直径", m => ""), // 暂时没添加 
                        ("铣刀1寿命", m => m.MillDis),
                        ("铣刀2寿命", m => ""), // 暂时没添加 
                        ("锯片寿命", m => m.SawBladeDis),
                        ("断刀检测情况", m => (m.CutLengthCheck_Current ? "PASS" : "FAIL")),
                    };
                }

                string today = DateTime.Now.ToString("yyyyMMdd");
                string platform = index == 1 ? "LeftPlatform" : "RightPlatform";
                string fileName = $"cutting_data_{platform}_{today}.csv";
                string savePath = Path.Combine(System.Windows.Forms.Application.StartupPath, "MES_Data");
                if (!Directory.Exists(savePath))
                    Directory.CreateDirectory(savePath);
                string fullPath = Path.Combine(savePath, fileName);

                lock (_csvWriteLock)
                {
                    // 用 FileInfo 拿长度判断是否新文件，避免开读写流
                    long existingLength = File.Exists(fullPath) ? new FileInfo(fullPath).Length : 0;
                    bool needHeader = existingLength == 0;

                    // 表头行（按当前语言自动本地化）
                    string headerLine = null;
                    if (needHeader)
                    {
                        var hs = new StringBuilder(256);
                        for (int i = 0; i < columns.Count; i++)
                        {
                            if (i > 0) hs.Append(',');
                            hs.Append(EscapeCsv(Lang.T(columns[i].Header)));
                        }
                        headerLine = hs.ToString();
                    }

                    // 只拼装本次数据行
                    var ds = new StringBuilder(512);
                    for (int i = 0; i < columns.Count; i++)
                    {
                        if (i > 0) ds.Append(',');
                        // 判空防止委托报错；数值统一用不变文化转字符串，避免小数点被本地化
                        object raw = columns[i].ValueGetter != null ? columns[i].ValueGetter(model) : null;
                        ds.Append(EscapeCsv(Convert.ToString(raw, CultureInfo.InvariantCulture)));
                    }
                    string dataLine = ds.ToString();

                    // 上次若异常退出导致末行缺换行，需要先补一个换行，避免新数据粘到旧行行尾
                    bool needLineBreak = !needHeader && !EndsWithNewLine(fullPath);

                    var sb = new StringBuilder(headerLine != null ? headerLine.Length + dataLine.Length + 4 : dataLine.Length + 4);
                    if (headerLine != null)
                    {
                        sb.Append(headerLine).Append("\r\n");
                    }
                    if (needLineBreak)
                    {
                        sb.Append("\r\n");
                    }
                    sb.Append(dataLine).Append("\r\n");

                    byte[] body = new UTF8Encoding(true).GetBytes(sb.ToString());

                    // Append 模式使用 FileAccess.Write（只写），否则抛 ArgumentException
                    using (var fs = new FileStream(fullPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                    {
                        if (needHeader)
                        {
                            // 带 BOM，防止 Excel 双击打开中文乱码
                            byte[] bom = new UTF8Encoding(true).GetPreamble();
                            fs.Write(bom, 0, bom.Length);
                        }

                        fs.Write(body, 0, body.Length);
                        fs.Flush();
                    }
                }

                MesLogger.Info(Lang.F("{0} 数据已追加到CSV：{1}", platform, fileName));

                // 写入文件完成后重置断刀检测状态
                global.currentSeparatorMesData.CutLengthCheck_Current = true;
                return true;
            }
            catch (Exception ex)
            {
                MesLogger.Info(Lang.F("写入CSV失败：{0}", ex.ToString()));
                return false;
            }
        }

        /// <summary>
        /// 检测文件最后一个字节是否已是换行符
        /// </summary>
        /// <param name="path">CSV 文件完整路径</param>
        /// <returns>已换行或探测失败返回 true</returns>
        private static bool EndsWithNewLine(string path)
        {
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    if (fs.Length == 0) return true;
                    fs.Seek(-1, SeekOrigin.End);
                    int last = fs.ReadByte();
                    return last == '\n' || last == '\r';
                }
            }
            catch
            {
                // 探测失败就不做补换行，防止写失败
                return true;
            }
        }


        /// <summary>
        /// CSV 字段转义：字段内含逗号、双引号或换行时用双引号包裹，内部双引号翻倍
        /// </summary>
        /// <param name="value">原始字段文本</param>
        /// <returns>可直接拼接的 CSV 字段</returns>
        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }



        public static string GetMaChineStateDescription(int index)
        {
            if (Enum.IsDefined(typeof(Seprays.Model.MachineState), index))
                return Lang.Enum((Seprays.Model.MachineState)index);
            return index.ToString();
        }
    }
}
