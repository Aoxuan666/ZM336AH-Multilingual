using Seprays.Core;
using Seprays.Model;
using Seprays.Model.Enum;
using Seprays.Model.Module;
using Seprays.Motion;
using Seprays.Platform;
using System;

namespace Seprays.Palletize
{
    public interface IPalletize : IModule
    {
        /// <summary>
        /// 移载X轴
        /// </summary>
        int AxisX { get; }

        /// <summary>
        /// 移载Z轴
        /// </summary>
        int AxisZ { get; }

        /// <summary>
        /// 移载Y轴
        /// </summary>
        int AxisY { get; }

        /// <summary>
        /// 移载R轴
        /// </summary>
        int AxisR { get; }

        /// <summary>
        /// 移载X2轴
        /// </summary>
        int AxisX2 { get; }

        /// <summary>
        /// 移载Z2轴
        /// </summary>
        int AxisZ2 { get; }

        /// <summary>
        /// 入料皮带轴
        /// </summary>
        int AxisIX { get; }


        /// <summary>
        /// 入料调宽轴
        /// </summary>
        int AxisIY { get; }

        /// <summary>
        /// 出料皮带轴
        /// </summary>
        int AxisOX { get; }


        /// <summary>
        /// 出料调宽轴
        /// </summary>
        int AxisOY { get; }

        /// <summary>
        /// 废料皮带轴
        /// </summary>
        int AxisWX { get; }

        /// <summary>
        /// 系统档案
        /// </summary>
        SystemParam SysParam { get; set; }

        /// <summary>
        /// 产品档案
        /// </summary>
        LRParam SysLRParam { get; set; }

        /// <summary>
        /// IO配置表
        /// </summary>
        SystemIO SysIO { set; }
        /// <summary>
        /// 移载模块任务
        /// </summary>
        PalletizeSignalState PalletizeState { get; }

        /// <summary>
        /// 入料轨道状态
        /// </summary>
        FeedState FeedTrackState { get; }
        /// <summary>
        /// 连续入料模式入料轨道状态
        /// </summary>
        KeepFeedStage KeepFeedState { get; }

        /// <summary>
        /// 出料轨道状态
        /// </summary>
        DischargeState DischargeTrackState { get; }

        /// <summary>
        /// 移载入料状态
        /// </summary>
        PalletizeFeedState FeedTaskState { get; }

        /// <summary>
        /// 移载出料状态
        /// </summary>
        PalletizeDischargeState DischargeTaskState { get; }

        /// <summary>
        /// 回流轨道任务状态
        /// </summary>
        RefluxState RefluxTrackState { get; }
        /// <summary>
        /// 第一平台状态
        /// </summary>
        PlatState PlatformOne { get; }

        /// <summary>
        /// 第二平台状态
        /// </summary>
        PlatState PlatformTwo { get; }

        bool MoveToPcbInPos(ref int err);

        /// <summary>
        /// 中转治具状态
        /// </summary>
        TransportState FixState { get; }

        /// <summary>
        /// 停止标志
        /// </summary>
        bool RunStopFlag { get; set; }

        /// <summary>
        /// 入料吸附有料---临时逻辑
        /// </summary>
        bool Material { get; }
        /// <summary>
        /// 是否点击启动按钮
        /// </summary>
        bool IsStop { get; }
        /// <summary>
        /// 扫码结果
        /// </summary>
        bool ScanResult { get; set; }

        /// <summary>
        /// 置料检测状态
        /// </summary>
        bool MaterialState { get; set; }


        /*来料 平台空闲后 取料 放入平台  切割完成 
        * 取料  1.先全部吸取 移动到丢废料位 两个平台移动到安全位  丢废料 等待放料信号 开始放料
        * 放料完成 有取料信号 先取料到平台 再去取切割完成的料
        */

        /// <summary>
        /// 初始化移栽参数
        /// </summary>
        /// <param name="param"></param>
        /// <param name="systemParam"></param>
        /// <param name="systemIo"></param>
        /// <param name="series"></param>
        /// <param name="PLC"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Init(LRParam param, SystemParam systemParam, SystemIO systemIo, IZMSeries series, IZMSeries PLC, IPlatform leftPlat, IPlatform rightPlat, PalletizeType type, ref int err);

        /// <summary>
        /// 清除报警
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ClearAlarm(ref int err);

        /// <summary>
        /// 开始清料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Cleaning(ref int err);

        /// <summary>
        /// 清料完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CleaningCompleted(ref int err);

        /// <summary>
        /// 移载推入通知
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool TransplantPush(bool value, ref int err);
        /// <summary>
        /// 入料允许
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool FeedAllowance(bool value, ref int err);

        /// <summary>
        /// 移载出料通知
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool TransplantOut(ref int err);
        /// <summary>
        /// 移载入料信号监控
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool FeedSignal(ref bool feed, ref int err);
        /// <summary>
        /// 连续入料模式
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool FeedSignalByKeep(ref bool feed, ref int err);

        /// <summary>
        /// 移载出料允许信号
        /// </summary>
        /// <param name="allow"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeSignal(ref bool allow, ref int err);
        /// <summary>
        /// 移载出料允许信号-皮带对接外部信号
        /// </summary>
        /// <param name="allow"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeBeltSignal(ref bool allow, ref int err);
        /// <summary>
        /// 获取移载出料信号
        /// </summary>
        /// <param name="allowOut1"></param>
        /// <param name="allowOut2"></param>
        /// <param name="requestTake"></param>
        /// <param name="allowTake"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeAllowed(ref bool allowOut1, ref bool allowOut2, ref bool requestTake, ref bool allowTake, ref int err);
        /// <summary>
        /// 后端取料完成信号
        /// </summary>
        /// <param name="allow"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MaterialCompletedSignal(ref bool allow, ref int err);
        #region 回流轨道
        /// <summary>
        /// 回流轨道入料允许 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RefluxAllowance(bool value, ref int err);

        /// <summary>
        /// 回流轨道出料允许信号
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RefluxDischargeSignal(ref bool value, ref int err);

        /// <summary>
        /// 回流轨道入料信号监控
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RefluxFeedSignal(ref bool feed, ref int err);
        /// <summary>
        /// 回流轨道出料口感应器信号
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RefluxOutSignal(ref bool value, ref int err);

        /// <summary>
        /// 回流轨道入料任务
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RefluxInTask(ref int err);

        /// <summary>
        /// 回流轨道出料任务
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RefluxOutTask(ref int err);


        /// <summary>
        /// 回流轨道出料阻挡气缸
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchBlockCylinder(bool value, ref int err);

        /// <summary>
        /// 回流轨道入料阻挡气缸
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchInCylinder(bool value, ref int err);

        /// <summary>
        /// 回流轨道进出料气缸切换
        /// </summary>
        /// <param name="feed"></param>
        /// <param name="requestTake"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchRefluxCylinder(bool Cylinder, bool state, ref int err);
        #endregion

        /// <summary>
        /// 移栽Z轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ZAxisHomeFun(ref int err);

        /// <summary>
        /// 移栽Z轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ZAxisHomeWait(ref int err);

        /// <summary>
        /// 移栽R轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RAxisHomeFun(ref int err);

        /// <summary>
        /// 移栽R轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RAxisHomeWait(ref int err);

        /// <summary>
        /// 移栽R轴安全回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RAxisSafeHome(ref int err);

        /// <summary>
        /// 移栽X轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool XAxisHomeFun(ref int err);

        /// <summary>
        /// 移栽X轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool XAxisHomeWait(ref int err);

        /// <summary>
        /// 移栽Y轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool YAxisHomeFun(ref int err);

        /// <summary>
        /// 移栽Y轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool YAxisHomeWait(ref int err);

        /// <summary>
        /// PLC轴回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool PLCHomeFun(ref int err);

        /// <summary>
        /// PLC轴回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool PLCHomeWait(ref int err);

        /// <summary>
        /// 入料调宽轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool IYAxisSafeFun(ref int err);
        /// <summary>
        /// 入料调宽轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool IYAxisSafeWait(ref int err);
        /// <summary>
        /// 出料调宽轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool OYAxisSafeFun(ref int err);
        /// <summary>
        /// 出料调宽轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool OYAxisSafeWait(ref int err);
        /// <summary>
        /// 移载X轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool XAxisSafeFun(ref int err);
        /// <summary>
        /// 移载X轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool XAxisSafeWait(ref int err);
        /// <summary>
        /// 移载X2轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool X2AxisSafeFun(ref int err);
        /// <summary>
        /// 移载X2轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool X2AxisSafeWait(ref int err);
        /// <summary>
        /// 移载Y轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool YAxisSafeFun(ref int err);
        /// <summary>
        /// 移载Y轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool YAxisSafeWait(ref int err);
        /// <summary>
        /// 入料轨道X轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool IXAxisSafeFun(ref int err);
        /// <summary>
        /// 入料轨道X轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool IXAxisSafeWait(ref int err);
        /// <summary>
        /// 出料轨道X轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool OXAxisSafeFun(ref int err);
        /// <summary>
        /// 出料轨道X轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool OXAxisSafeWait(ref int err);
        /// <summary>
        /// 废料轨道X轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WXAxisSafeFun(ref int err);
        /// <summary>
        /// 废料轨道X轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WXAxisSafeWait(ref int err);
        /// <summary>
        /// 移载R轴运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RAxisSafeFun(ref int err);
        /// <summary>
        /// 移载R轴运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RAxisSafeWait(ref int err);

        /// <summary>
        ///设置进出料轴及调宽轴相关参数 
        /// </summary>
        /// <param name="speed">输板速度</param>
        /// <param name="MultiSpeed">定点慢行速度</param>
        /// <param name="decTime">减速时间</param>
        /// <param name="SlowTime">慢行时间</param>
        /// <param name="inWith">基板板宽</param>
        /// <param name="outWith">出板板宽</param>
        /// <param name="clampPcb">靠板距离</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SetPcbWith(float speed, float MultiSpeed, float decTime, float SlowTime, float inWith, float outWith, float clampPcb, ref int err);

        /// <summary>
        /// 设置PLC轴原点回零值
        /// </summary>
        /// <param name="axisIndex"></param>
        /// <param name="offset"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SetPLCHomeOffset(int axisIndex, float offset, ref int err);
        /// <summary>
        /// 进出料检测
        /// </summary>
        /// <param name="inTrack"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool InOutTrackCheck(bool inTrack, ref int err);
        /// <summary>
        /// 入料轨道任务
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool FeedTrackTask(ref int err);

       /// <summary>
       /// 连续入料模式轨道调度任务
       /// </summary>
       bool FeedTrackTaskByKeep(ref int err);
        /// <summary>
        /// 入料靠板
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool FeedLeanAgainst(bool value, ref int err);

        /// <summary>
        ///  整料靠板
        /// </summary>
        /// <param name="axisIndex"></param>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool LeanAgainst(int axisIndex, bool value, ref int err);
        /// <summary>
        /// 出料靠板
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeLeanAgainst(bool value, ref int err);

        /// <summary>
        /// 入料宽度调整
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool FeedTrackWidth(float pos, ref int err);

        /// <summary>
        /// 出料宽度调整
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool OutputTrackWidth(float pos, ref int err);
        /// <summary>
        /// 皮带出料任务
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeTrackTask(ref int err);
        /// <summary>
        /// 皮带对接外部出料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeTrackOutTask(ref int err);
        /// <summary>
        /// 出料轨道/皮带任务-手动出料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeTrackOutByHand(ref int err);

        /// <summary>
        /// 内部治具对接下游设备出料
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargePlatOutTask(ref int err);

        /// <summary>
        /// 内部治具对接下游设备平台回到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargePlatReturn(ref int err);
        /// <summary>
        /// 皮带对接外部信号
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool BeltExternalSignal(ref int err);
        /// <summary>
        ///中间有信号的出料模式
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool BeltMiddleSignal(ref int err);
        bool BeltMiddleWaitSignal(ref int err);

        bool BeltKeepRun(ref int err);
        /// <summary>
        /// 出料气缸伸出
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SingleCylinderDischarge(ref int err);
        /// <summary>
        /// 出料气缸缩回
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SingleCylinderRetract(ref int err);
        /// <summary>       
        /// 入料传送
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveFeedingTrack(bool value, ref int err);

        /// <summary>
        /// 出料传送
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveOutTrack(bool value, ref int err);

        /// <summary>
        /// 关闭所有真空
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CloseVacuum(ref int err);

        /// <summary>
        /// 开关移栽入料气缸升降
        /// </summary>
        /// <param name="up"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchPalletizeIn(bool up, ref int err);

        /// <summary>
        /// 开关移栽出料气缸升降
        /// </summary>
        /// <param name="up"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchPalletizeOut(bool up, ref int err);
        /// <summary>
        /// 启动前平台有料检查
        /// </summary>
        /// <param name="platIndex"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool PlatCheckByStart(int platIndex, ref int err);
        /// <summary>
        /// 移栽入料取料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool PcbaInTask(int index, ref bool turn, ref int err);
        /// <summary>
        /// 移载入料置料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="turn"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MaterialTask(int index, bool turn, ref int err);

        /// <summary>
        /// 移栽出料取料任务
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MaterialTakeTask(int platIndex, int index, ref bool turn, ref int err);
        /// <summary>
        /// 移载出料任务
        /// </summary>
        /// <param name="platIndex">平台索引</param>
        /// <param name="index">当前出料取料索引</param>
        /// <param name="turn">是否跳过</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool PcbaOutTask(int platIndex, int index, bool turn, ref int err);


        /// <summary>
        /// 移动到来料取料处
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToPcbaIn(ref int err);

        /// <summary>
        /// 移动到中转台位置
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToTransport(bool task, ref int err);

        /// <summary>
        /// 移动到出料处
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToPcbaOut(int index, ref int err, bool OKNGPos = true);
        /// <summary>
        /// 移载相机到焦距位
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToCarrCameraFocalDistance(bool status, ref int err);
        bool CarrVisionChk(int platIndex,ref int err); //移栽切割检测

        /// <summary>
        /// 移动到左平台置料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToLeftPlatformIn(int index, ref int err,bool bIsAutoRun=true);

        /// <summary>
        /// 移动到右平台置料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToRightPlatformIn(int index, ref int err);

        /// <summary>
        /// 移动左平台取料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToLeftPlatformOut(int index, ref int err, bool notY = false);

        /// <summary>
        /// 移动右平台取料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToRightPlatformOut(int index, ref int err, bool notY = false);

        /// <summary>
        /// 运动到左丢废料处
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToLeftDrop(ref int err);

        /// <summary>
        /// 运动到右丢废料处
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToRightDrop(ref int err);


        /// <summary>
        /// 移动到放料待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToStadby(ref int err);


        /// <summary>
        /// 获取移栽升降气缸状态
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool GetCylinderState(ref bool state, ref int err);

        /// <summary>
        /// 获取PLC模块报警信息
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool GetPLCAlarm(ref int err);
        /// <summary>
        /// PLC轴报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool GetPLCAxisAlarm(ref bool alarm, ref int err);

        /// <summary>
        /// PLC系统报警
        /// </summary>
        /// <param name="alarm"></param>
        /// <param name="err"></param>
        /// <returns></returns>  
        bool GetPLCSystemAlarm(ref bool alarm, ref int err);
        /// <summary>
        /// 基板吸附
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool OutputMaterialVacuumAdsorption(bool isOpen, ref int err);

        /// <summary>
        /// 废料吸附
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WasteMaterialVacuumAdsorption(bool isOpen, ref int err);

        /// <summary>
        /// 入料真空
        /// </summary>
        /// <param name="isOpen"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool FeedVacuumAdsorption(bool isOpen, ref int err);
        /// <summary>
        /// 老化模式
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchTestMode(bool value, ref int err);

        /// <summary>
        /// 旋转R轴
        /// </summary>
        /// <param name="dirPos">数值+方向</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RevolveMR(float dirPos, ref int err);

        /// <summary>
        /// 真空吸附
        /// </summary>
        /// <param name="isOpen">打开或关闭</param>
        /// <param name="VacuumNum">组数</param>
        /// <param name="ScrapsVacuum">是否包含废料真空，包含则算进组数</param>
        /// <param name="IsFeed">是否进料,用于判断使用哪个延时</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool OutputVacuumAdsorption(bool isOpen, int VacuumNum, bool ScrapsVacuum, bool IsFeed, ref int err);

        /// <summary>
        /// 检查真空是否带料
        /// </summary>
        /// <param name="isWithMaterial">是否带料</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CheckVacuumIsWithMaterial(ref bool isWithMaterial, ref int err, bool outVacuum = false);
        /// <summary>
        /// 从出料治具处搬运中转平台
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveTransportByOut(int index, ref int err);

        /// <summary>
        /// 复位治具状态
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        bool ResetPlatformState(int index);
        bool CJClampPos(float pos, ref int err);

        bool CJLoosenPos(float pos, ref int err);
        bool SwitchCJState(bool value, ref int err);
        /// <summary>
        /// 20260918 允许拉带出料
        /// </summary> 
        /// <param name="allow"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DischargeBeltMidSignal(ref bool allow, ref int err);
        bool CheckNgTray(ref int err);
        bool OutTrackInCheck(ref int err);

    }
}
