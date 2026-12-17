using Seprays.Core;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Model.Module;
using Seprays.Motion;
using Seprays.Platform;

namespace Seprays.Cutting
{
    public interface ICut : IModule
    {
        /// <summary>
        /// 切割任务名称索引
        /// </summary>
        int CutIndex { get; set; }
        /// <summary>
        /// 生产产品数量
        /// </summary>
        int ProductNum { get; set; }
        /// <summary>
        /// mark点查找状态
        /// </summary>
        bool MarkSearch { get; set; }

        /// <summary>
        /// 初始化状态
        /// </summary>
        bool Init { get; set; }

        /// <summary>
        ///切割任务状态
        /// </summary>
        CutTaskState CutState { get; set; }

        /// <summary>
        /// 切割X轴
        /// </summary>
        int AxisX { get; }

        /// <summary>
        /// 切割Z轴
        /// </summary>
         int AxisZ { get; }

        /// <summary>
        /// 平台Y轴
        /// </summary>
         int AxisY { get; }

        /// <summary>
        /// 切割R轴
        /// </summary>
         int AxisR { get; }

        /// <summary>
        /// 切割Z2轴
        /// </summary>
         int AxisZ2 { get; }

        /// <summary>
        /// 换刀类型
        /// </summary>
        CutterType CutterChange { get; }

        /// <summary>
        /// 系统档案
        /// </summary>
        SystemParam SysParam { get; set; }

        /// <summary>
        /// 产品档案
        /// </summary>
        LRParam SysLRParam { get; set; }

        /// <summary>
        /// 主轴是否转动
        /// </summary>
        bool ChiefAxisIsRotate { get; set; }

        /// <summary>
        /// 事件返回标志
        /// </summary>
        EventReturnType EventReturnFlag { get; set; }
        /// <summary>
        /// X坐标偏移值
        /// </summary>
         float OffsetX { get; set; }

        /// <summary>
        /// Y坐标偏移值
        /// </summary>
        float OffsetY { get; set; }
        //202605025
        /// <summary>
        /// X坐标寻边偏移值
        /// </summary>
        float EdgeOffsetX { get; set; }

        /// <summary>
        /// Y坐标寻边偏移值
        /// </summary>
        float EdgeOffsetY { get; set; }


        /// <summary>
        /// 主轴怠速
        /// </summary>
        bool SpLowSpeed { get; set; }

        /// <summary>
        /// 是否需要避让等待
        /// </summary>
        bool AvoidanceWait { get; set; }

        /// <summary>
        /// 避让通知
        /// </summary>
        bool AvoidanceNotice { get; }

        /// <summary>
        /// 消息传递事件
        /// </summary>
        event CroppingPlatEventHandler.RecvIntDataEventHandler RecvEvent;

        /// <summary>
        /// 初始化切割任务
        /// </summary>
        /// <param name="param"></param>
        /// <param name="systemParam"></param>
        /// <param name="systemIo"></param>
        /// <param name="series"></param>
        /// <param name="platform"></param>
        /// <param name="onLine">是否是在线机</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool InitCutTask(LRParam param, SystemParam systemParam, SystemIO systemIo,
            IZMSeries series, IPlatform platform, ISepraysSpindle spindle, ISepraysSpindle spindle2, bool onLine, ref int err);


        /// <summary>
        /// 切割X轴回零
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        bool XAxisHomeFun(ref int err);
        /// <summary>
        /// 等待切割X轴回零完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool XAxisHomeWait(ref int err);

        /// <summary>
        /// 切割Y轴回零
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        bool YAxisHomeFun(ref int err);
        /// <summary>
        /// 等待切割Y轴回零完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool YAxisHomeWait(ref int err);

        /// <summary>
        /// 切割Z轴回零
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        bool ZAxisHomeFun(ref int err);
        /// <summary>
        /// 等待切割Z轴回零完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ZAxisHomeWait(ref int err);


        /// <summary>
        /// 切割Z2轴回零
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        bool Z2AxisHomeFun(ref int err);
        /// <summary>
        /// 等待切割Z2轴回零完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Z2AxisHomeWait(ref int err);

        /// <summary>
        /// 切割R轴回零
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        bool RAxisHomeFun(ref int err);

        /// <summary>
        /// 等待切割R轴回零完成
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool RAxisHomeWait(ref int err);

        /// <summary>
        /// 运行切割
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Run(ref int err);

        /// <summary>
        /// 相机焦点位
        /// </summary>
        /// <param name="status"></param>
        /// <param name="ToolChangeFlag"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToCameraFocalDistance( bool status, bool ToolChangeFlag, ref int err);

        /// <summary>
        /// 铣刀套筒开关
        /// </summary>
        /// <param name="status"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SetChiefAxisclamp(bool status, ref int err);
        /// <summary>
        /// 启动所有主轴运行
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ChiefAxisStart(ref int err);
        /// <summary>
        ///  主轴启动
        /// </summary>
        /// <param name="cutter">刀具类型</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ChiefAxisStart(CutterType cutter, ref int err);
        /// <summary>
        /// 停止主轴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ChiefAxisStop(CutterType cutter, ref int err);

        /// <summary>
        /// 停止主轴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ChiefAxisStop( ref int err);
        /// <summary>
        /// 主轴是否怠速运转
        /// </summary>
        /// <param name="state">true-怠速 false -运行速度 </param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchChiefAxisSpeed(CutterType cutter, bool state, ref int err);

        ///// <summary>
        ///// 主轴静电吹气
        ///// </summary>
        ///// <param name="status"></param>
        ///// <param name="err"></param>
        ///// <returns></returns>
        //bool SetChiefAxisCooling(bool status, ref int err);

        /// <summary>
        /// 移动切割X轴到待机位
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        bool MoveXToSafeby(ref int err);

        /// <summary>
        /// 等待切割X轴移动到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WaitXToSafeby(ref int err);

        /// <summary>
        /// 移动到工作位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveInWorkPos(ref int err);

        /// <summary>
        /// 移动切割平台到安全待机位(包含切割所有轴)
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToSafePos(ref int err, bool onLine = false);

        /// <summary>
        /// 移动Z轴到安全位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveZToSafe(ref int err);

        /// <summary>
        /// 手动换刀
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>   
        bool ManualChangeTool(CutterType cutterType, ref int err,bool isOperation = false);

        /// <summary>
        /// 自动换刀
        /// </summary>
        /// <param name="dropChief">是否需要丢刀</param>
        /// <param name="complete">换刀是否完成</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool AutoChangeTool(CutterType cutterType, bool dropChief, ref bool complete, ref int err, bool isOperation = false);


        /// <summary>
        /// 直径测量
        /// </summary>
        /// <param name="IsLeft"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool DiaMeasure(bool IsLeft, ref int err);



        /// <summary>
        /// 检测刀长
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CheckCutterLength(ref int err);

        /// <summary>
        /// 切换R轴夹紧气缸状态
        /// </summary>
        /// <param name="value">true-松开 false-夹紧 </param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchRCylinder(bool value, ref int err);

        /// <summary>
        /// R轴旋转 只能在0°和 90°两者旋转 false-0° true-90° 
        /// </summary>
        /// <param name="value">false-0° true-90° </param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool AxisRRotate(bool value, ref int err);

        /// <summary>
        /// 上层UI使用 R轴旋转 只能在0°和 90°两者旋转 false-0° true-90° 
        /// </summary>
        /// <param name="value">false-0° true-90° </param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool AxisRRotateForUI(bool value, ref int err);

        /// <summary>
        /// R轴旋转指定角度
        /// </summary>
        /// <param name="angle">旋转角度</param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool AxisRRotate(float angle, ref int err);

        ///// <summary>
        ///// 检查R轴是否在安全旋转位置
        ///// </summary>
        ///// <param name="posX"></param>
        ///// <param name="err"></param>
        ///// <returns></returns>
        //bool CheckRRotate( ref float posX, ref int err);

        /// <summary>
        /// 切换R轴夹紧气缸状态
        /// </summary>
        /// <param name="value">true 打开夹紧气缸 false 夹紧夹紧气缸 </param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchCylinder(bool value, ref int err);

        /// <summary>
        /// 查找mark点
        /// </summary>
        /// <param name="Xaxis"></param>
        /// <param name="Yaxis"></param>
        /// <param name="mi"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool VerifyMarkFun(int Xaxis, int Yaxis, int mi, ref int err);
    }
}
