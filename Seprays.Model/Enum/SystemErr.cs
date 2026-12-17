using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Seprays.Model.Language;
namespace Seprays.Model
{
    public enum SystemErr
    {
        /// <summary>
        /// 无错误
        /// </summary>
        [Description("ErrID:O Msg:无错误")]
        [DescriptionEn("ErrID:O Msg:No Error")]
        Err_None = 0,

        /// <summary>
        /// 当前索引不存在
        /// </summary>
        [Description("ErrID:-1 当前索引不存在")]
        [DescriptionEn("ErrID:-1 Msg:The index does not exist")]
        Err_Index_Not_Exist = -1,

        [Description("ErrID:-2 连接运动控制卡失败")]
        [DescriptionEn("ErrID:-2 Msg:Failed to connect the motion control card")]
        Err_Motion_Open_Failed = -2,

        [Description("ErrID:-3 断开运动控制卡失败")]
        [DescriptionEn("ErrID:-3 Msg:Disconnection of the motion control card failed")]
        Err_Motion_Close_Failed = -3,
          
        [Description("ErrID:-4 运动控制卡未连接")]
        [DescriptionEn("ErrID:-4 Msg:The motion control card is not connected")]
        Err_Motion_Not_Connected = -4,

        [Description("ErrID:-5 轴初始化失败")]
        [DescriptionEn("ErrID:-5 Msg:Axis initialization failed")]
        Err_Motion_AxisInit_Failed = -5,

        [Description("ErrID:-6 设置轴类型失败")]
        [DescriptionEn("ErrID:-6 Msg:Failed to set axis type")]
        Err_Motion_SetAxisType_Failed = -6,

        [Description("ErrID:-7 设置轴脉冲当量失败")]
        [DescriptionEn("ErrID:-7 Msg:Failed to set axial pulse equivalent")]
        Err_Motion_SetAxisUnits_Failed = -7,

        [Description("ErrID:-8 获取轴状态失败")]
        [DescriptionEn("ErrID:-8 Msg:Failed to obtain axis status")]
        Err_Motion_GetIfIdle_Failed = -8,

        [Description("ErrID:-9 设置轴速度参数失败")]
        [DescriptionEn("ErrID:-9 Msg:Failed to set axis speed parameters")]
        Err_Motion_SetAxisSpeed_Failed = -9,

        [Description("ErrID:-10 设置轴回零参数失败")]
        [DescriptionEn("ErrID:-10 Msg:Failed to set axis zeroing parameters")]
        Err_Motion_SetAxisHome_Failed = -10,

        [Description("ErrID:-11 设置输出口失败")]
        [DescriptionEn("ErrID:-11 Msg:Failed to set output port")]
        Err_Motion_SetOutput_Failed = -11,

        [Description("ErrID:-40 获取输出口失败")]
        [DescriptionEn("ErrID:-40 Msg:Failed to retrieve the output port")]
        Err_Motion_GetOutput_Failed = -40,

        [Description("ErrID:-12 获取输入口失败")]
        [DescriptionEn("ErrID:-12 Msg:Failed to retrieve the input port")]
        Err_Motion_GetInput_Failed = -12,

        [Description("ErrID:-13 设置输入口失败")]
        [DescriptionEn("ErrID:-13 Msg:Failed to set input port")]
        Err_Motion_SetInput_Failed = -13,

        [Description("ErrID:-14 设置叠加轴失败")]
        [DescriptionEn("ErrID:-14 Msg:Failed to add overlay axis")]
        Err_Motion_AddAxis_Failed = -14,

        [Description("ErrID:-15 设置轴命令位置失败")]
        [DescriptionEn("ErrID:-15 Msg:Failed to set axis command position")]
        Err_Motion_SetPosition_Failed = -15,

        [Description("ErrID:-16 读取轴命令位置失败")]
        [DescriptionEn("ErrID:-16 Msg:Failed to read the axis command position")]
        Err_Motion_GetPosition_Failed = -16,

        [Description("ErrID:-17 判定是否运动到目标位置失败")]
        [DescriptionEn("ErrID:-17 Msg:Failed to determine whether to move to the target location")]
        Err_Motion_TargetPosition_Failed = -17,

        [Description("ErrID:-18 获取轴状态失败")]
        [DescriptionEn("ErrID:-18 Msg:Failed to obtain axis status")]
        Err_Motion_GetStatus_Failed = -18,

        [Description("ErrID:-19 获取轴速度失败")]
        [DescriptionEn("ErrID:-19 Msg:Failed to obtain axis speed")]
        Err_Motion_GetSpeed_Failed = -19,

        [Description("ErrID:-20 设置轴运行速度失败")]
        [DescriptionEn("ErrID:-20 Msg:Failed to set the axis rotation speed")]
        Err_Motion_SetSpeed_Failed = -20,

        [Description("ErrID:-21 设置轴加速度失败")]
        [DescriptionEn("ErrID:-21 Msg:Failed to set axis acceleration")]
        Err_Motion_SetAccel_Failed = -21,

        [Description("ErrID:-22 设置轴启动速度失败")]
        [DescriptionEn("ErrID:-22 Msg:Failed to set axis startup speed")]
        Err_Motion_SetStart_Failed = -22,

        [Description("ErrID:-23 获取轴加速度失败")]
        [DescriptionEn("ErrID:-23 Msg:Failed to obtain axial acceleration")]
        Err_Motion_GetAccel_Failed = -23,

        [Description("ErrID:-24 设置轴减速度失败")]
        [DescriptionEn("ErrID:-24 Msg:Failed to obtain axial acceleration")]
        Err_Motion_SetDecel_Failed = -24,

        [Description("ErrID:-25 获取轴减速度失败")]
        [DescriptionEn("ErrID:-25 Msg:Failed to obtain the axial deceleration")]
        Err_Motion_GetDecel_Failed = -25,

        [Description("ErrID:-26 设置轴正向软限位失败")]
        [DescriptionEn("ErrID:-26 Msg:Failed to set positive axis soft limit")]
        Err_Motion_SetFsLimit_Failed = -26,

        [Description("ErrID:-27 设置轴回零失败")]
        [DescriptionEn("ErrID:-27 Msg:Failed to reset axis zero")]
        Err_Motion_Reset_Failed = -27,

        [Description("ErrID:-28 设置轴持续运动失败")]
        [DescriptionEn("ErrID:-28 Msg:Failed to set axis continuous motion")]
        Err_Motion_Move_Failed = -28,

        [Description("ErrID:-29 设置轴暂停运动失败")]
        [DescriptionEn("ErrID:-29 Msg:Failed to pause motion on axis")]
        Err_Motion_MovePause_Failed = -29,

        [Description("ErrID:-30 设置轴恢复暂停失败")]
        [DescriptionEn("ErrID:-30 Msg:Failed to pause axis restoration")]
        Err_Motion_MoveResume_Failed = -30,

        [Description("ErrID:-31 停止所有轴运动失败")]
        [DescriptionEn("ErrID:-31 Msg:Failed to stop all axis movements")]
        Err_Motion_StopAll_Failed = -31,

        [Description("ErrID:-32 停止轴运动失败")]
        [DescriptionEn("ErrID:-32 Msg:Failed to stop the axis movement")]
        Err_Motion_MoveBrake_Failed = -32,

        [Description("ErrID:-33 轴运动到相对位置失败")]
        [DescriptionEn("ErrID:-33 Msg:Failed to move the axis to the relative position")]
        Err_Motion_MoveSteps_Failed = -33,

        [Description("ErrID:-34 轴运动到绝对位置失败")]
        [DescriptionEn("ErrID:-34 Msg:Failed to move the axis to the absolute position")]
        Err_Motion_MoveToGoal_Failed = -34,

        [Description("ErrID:-35 多轴插补相对运动失败")]
        [DescriptionEn("ErrID:-35 Msg:Relative motion failure during multi-axis interpolation")]
        Err_Motion_AxisMove_Failed = -35,

        [Description("ErrID:-36 多轴插补绝对运动失败")]
        [DescriptionEn("ErrID:-36 Msg:Absolute motion failure during multi-axis interpolation")]
        Err_Motion_AxisMoveAbs_Failed = -36,

        [Description("ErrID:-37 设置轴使能失败")]
        [DescriptionEn("ErrID:-37 Msg:Axis enablement failed")]
        Err_Motion_SetAxisEnable_Failed = -37,

        [Description("ErrID:-38 获取轴使能失败")]
        [DescriptionEn("ErrID:-38 Msg:Failed to enable axis access")]
        Err_Motion_GetAxisEnable_Failed = -38,

        [Description("ErrID:-39 清除轴报警")]
        [DescriptionEn("ErrID:-39 Msg:Clear Axis Alarm")]
        Err_Motion_ClearAlarm_Failed = -39,

        [Description("ErrID:-41 未运动到指定位置")]
        [DescriptionEn("ErrID:-41 Msg:Not moved to the specified location")]
        Err_Motion_MoveTarget_Failed = -41,

        [Description("ErrID:-42 圆弧插补运动失败")]
        [DescriptionEn("ErrID:-42 Msg:Arc interpolation motion failed")]
        Err_Motion_AxisMoveCirc_Failed = -42,

        [Description("ErrID:-43 圆插补运动失败")]
        [DescriptionEn("ErrID:-43 Msg:Circle interpolation failed")]
        Err_Motion_AxisMoveMEc_Failed = -43,

        [Description("ErrID:-44 设置回零爬行速度失败")]
        [DescriptionEn("ErrID:-44 Msg:Failed to set the zeroing crawling speed")]
          Err_Motion_SetCreep_Failed = -44,

        [Description("ErrID:-45 设置曲线加速度失败")]
        [DescriptionEn("ErrID:-45 Msg:Failed to set curve acceleration")]
        Err_Motion_SetSramp_Failed = -45,

        [Description("ErrID:-46 获取曲线加速度失败")]
        [DescriptionEn("ErrID:-46 Msg:Failed to obtain curve acceleration")]
        Err_Motion_GetSramp_Failed = -46,

        [Description("ErrID:-47 设置轴负向软限位失败")]
        [DescriptionEn("ErrID:-47 Msg:Failed to set negative axis soft limit")]
        Err_Motion_SetRsLimit_Failed = -47,

        [Description("ErrID:-48 设置轴原点限位输入端口失败")]
        [DescriptionEn("ErrID:-48 Msg:Failed to set the axis origin limit input port")]
        Err_Motion_SetDatumIn_Failed = -48,

        [Description("ErrID:-49 设置轴正硬限位输入端口失败")]
        [DescriptionEn("ErrID:-49 Msg:Failed to set axis hard limit input port")]
        Err_Motion_SetFwdIn_Failed = -49,

        [Description("ErrID:-50 设置轴负硬限位输入端口失败")]
        [DescriptionEn("ErrID:-50 Msg:Failed to set the hard limit input port for axis axes")]
        Err_Motion_SetRevIn_Failed = -50,

        [Description("ErrID:-51 当前处于急停状态")]
        [DescriptionEn("ErrID:-51 Msg:Currently in emergency stop mode")]
        Err_Motion_StopAll = -51,

        [Description("ErrID:-52 当前处于暂停状态")]
        [DescriptionEn("ErrID:-52 Msg:Currently paused")]
        Err_Motion_Pause = -52,

        [Description("ErrID:-53 轴报警")]
        [DescriptionEn("ErrID:-53 Msg:Axis Alarm")]
        Err_Motion_Axis_Alarm = -53,

        [Description("ErrID:-54 读取输入口反转状态失败")]
        [DescriptionEn("ErrID:-54 Msg:Failed to read the reverse state of the input port")]
        Err_Motion_GetInvInput_Failed = -54,

        [Description("ErrID:-55 轴触发正向软限位")]
        [DescriptionEn("ErrID:-55 Msg:Axis trigger positive soft limit")]
        Err_Motion_Axis_fsLimit = -55,

        [Description("ErrID:-56 轴触发负向软限位")]
        [DescriptionEn("ErrID:-56 Msg:Axis Trigger Negative Soft Limit")]
        Err_Motion_Axis_rsLimit = -56,

        [Description("ErrID:-57 轴触发正限位报警")]
        [DescriptionEn("ErrID:-57 Msg:Axis Trigger Positive Limit Alarm")]
        Err_Motion_Axis_fwdIn = -57,

        [Description("ErrID:-58 轴触发负限位报警")]
        [DescriptionEn("ErrID:-58 Msg:Axis activation negative limit alarm")]
        Err_Motion_Axis_revIn = -58,

        /// <summary>
        /// 强制停止中
        /// </summary>
        [Description("强制停止中")]
        [DescriptionEn("ErrID:-59 Msg:Forced stop in progress")]
        Err_Motion_ForceStop = -59,

        /// <summary>
        /// 目标位置将触发正限位报警,请检查限位信息
        /// </summary>
        [Description("目标位置将触发正限位报警,请检查限位信息")]
        [DescriptionEn("ErrID:-60 Msg:The target position will trigger a positive limit alarm. Please check the limit information")]
        Err_Motion_Axis_Will_fwdIn = -60,

        /// <summary>
        /// 目标位置将触发负限位报警,请检查限位信息
        /// </summary>
        [Description("目标位置将触发负限位报警,请检查限位信息")]
        [DescriptionEn("ErrID:-61 Msg:The target position will trigger a negative limit alarm. Please check the limit information")]
        Err_Motion_Axis_Will_revIn = -61,
        [Description("启动条件不满足，请检测档案和硬件配置")]
        [DescriptionEn("ErrID:-62 Msg:The document or hard parameter set error ,the machine can not auto ruan ")]
        Err_START_STATE = -62,




        [Description("ErrID:-101 关闭盖板失败,请检查气缸和传感器")]
        [DescriptionEn("ErrID:-101 Msg:Failed to close the cover plate. Check the cylinder and sensor")]
        Err_Platform_CoverClose_Failed = -101,

        [Description("ErrID:-102 打开盖板失败,请检查气缸和传感器")]
        [DescriptionEn("ErrID:-102 Msg:Failed to open the cover plate. Check the cylinder and sensor")]
        Err_Platform_CoverOpen_Failed = -102,

        [Description("ErrID:-103 下降盖板失败,请检查气缸和传感器")]
        [DescriptionEn("ErrID:-103 Msg:Down cover failure. Check the cylinder and sensor.")]
        Err_Platform_CoverDown_Failed = -103,

        [Description("ErrID:-104 上升盖板失败,请检查气缸和传感器")]
        [DescriptionEn("ErrID:-104 Msg:The cover plate installation failed. Check the cylinder and sensor.")]
        Err_Platform_CoverUp_Failed = -104,

        [Description("ErrID:-105 主轴停转失败,请检查主轴停转感应器是否异常")]
        [DescriptionEn("ErrID:-105 Msg:Main spindle stop failure. Check if the spindle stop sensor is faulty")]
        Err_Cutter_Rotate_Failed = -105,

        [Description("ErrID:-106 铣刀库存已用完，请重新添加库存并重置库存！")]
        [DescriptionEn("ErrID:-106 Msg:The milling cutter inventory is depleted. Add new stock and reset the inventory")]
        Err_Cutter_Inventory_Failed = -106,

        /// <summary>
        /// 铣刀无法丢弃
        /// </summary>
        [Description("ErrID:-107 铣刀无法丢弃！")]
        [DescriptionEn("ErrID:-107 Msg:The milling cutter cannot be discarded")]
        Err_Cutter_CutterDiscard_Failed = -107,

        [Description("ErrID:-108 未设置，请先设置所有靶标位置！")]
        [DescriptionEn("ErrID:-108 Msg:The milling cutter cannot be discarded")]
        Err_Cutter_Targetlocation_Failed = -108,

        [Description("ErrID:-109 铣刀查找失败！")]
        [DescriptionEn("ErrID:-109 Msg:Milling cutter search failed")]
        Err_Cutter_Search_Failed = -109,

        [Description("ErrID:-110 未测量到铣刀,断刀或滑刀")]
        [DescriptionEn("ErrID:-110 Msg:No milling cutter, broken cutter, or slipped cutter")]
        Err_Cutter_Check_Failed = -110,

        [Description("ErrID:-111 X轴移动不到位")]
        [DescriptionEn("ErrID:-111 Msg:X axis can not move to target position")]
        Err_Cutter_XAxisMove_Failed = -111,

        [Description("ErrID:-112 Y轴移动不到位")]
        [DescriptionEn("ErrID:-112 Msg:Y axis can not move to target position")]
        Err_Cutter_YAxisMove_Failed = -112,

        [Description("ErrID:-113 铣刀刃长检测异常,请确认是否滑刀")]
        [DescriptionEn("ErrID:-113 Msg:Abnormal milling cutter length detection. Confirm whether to slide the cutter")]
        Err_Cutter_LenghtCheck_Failed = -113,

        [Description("ErrID:-114 铣刀换刀成功")]
        [DescriptionEn("ErrID:-114 Msg:Milling cutter changed successfully")]
        Err_Cutter_Change_Success = -114,

        [Description("ErrID:-115 更换铣刀！")]
        [DescriptionEn("ErrID:-115 Msg:Change the milling cutter")]
        Err_Cutter_Change_Tips1 = -115,

        [Description("ErrID:-116 铣刀使用寿命已到，是否换刀！")]
        [DescriptionEn("ErrID:-116 Msg:The milling cutter has reached the end of its service life. Should I replace it?")]
        Err_Cutter_Change_Tips2 = -116,

        [Description("ErrID:-117 铣刀长度检测异常,请处理板材后，点击确定")]
        [DescriptionEn("ErrID:-117 Msg:Abnormal milling cutter length detection. Process the plate and click OK")]
        Err_Cutter_LenghtCheck_Handle = -117,

        [Description("ErrID:-118 主气压未达标，请确认后复归。")]
        [DescriptionEn("ErrID:-118 Msg:Main pressure not meeting requirements. Confirm and reset")]
        Err_airPressure_Abnormal = -118,

        [Description("ErrID:-119 主气压正常")]
        [DescriptionEn("ErrID:-119 Msg:Main air pressure is normal")]
        Err_airPressure_Normal = -119,

        [Description("ErrID:-120 铣刀使用寿命已到，请手动更换铣刀！")]
        [DescriptionEn("ErrID:-120 Msg:The milling cutter has reached the end of its service life. Replace it manually.")]
        Err_Cutter_Change_Tips3 = -120,

        [Description("ErrID:-121 插入铣刀后，请点击确定！")]
        [DescriptionEn("ErrID:-121 Msg:After inserting the milling cutter, click OK")]
        Err_Cutter_Change_Tips4 = -121,

        [Description("ErrID:-122 请推入平台")]
        [DescriptionEn("ErrID:-122 Msg:Push to the platform")]
        Err_Plat_State_Tips1 = -122,

        [Description("ErrID:-123 铣刀使用寿命已到，手动更换铣刀后，请点击确定！")]
        [DescriptionEn("ErrID:-123 Msg:The milling cutter has reached the end of its service life. After manually replacing it, click OK")]
        Err_Cutter_Change_Tips5 = -123,

        [Description("ErrID:-124  平台移动到安全位失败！")]
        [DescriptionEn("ErrID:-124 Msg:Platform failed to move to a secure location")]
        Err_Platform_MoveToSafe_Failed = -124,

        [Description("ErrID:-125 自动换刀失败！")]
        [DescriptionEn("ErrID:-125 Msg:Automatic tool change failed")]
        Err_Cutter_AutoChanage_Failed = -125,

        [Description("ErrID:-126 左边测量铣刀失败")]
        [DescriptionEn("ErrID:-126 Msg:Left-side milling cutter measurement failed")]
        L_Err_Cutte_Failed = -126,

        [Description("ErrID:-127 右边测量铣刀失败")]
        [DescriptionEn("ErrID:-127 Msg:Right-side milling cutter measurement failed")]
        R_Err_Cutte_Failed = -127,

        [Description("ErrID:-128 提刀高度大于作业高度设定值")]
        [DescriptionEn("ErrID:-128 Msg:The knife cutting height exceeds the set operation height value")]
        Err_Cutte_CutRise_Failed = -128,

        [Description("ErrID:-129 左台板下吸尘气缸打开失败")]
        [DescriptionEn("ErrID:-129 Msg:The left platform's suction cylinder failed to open")]
        Err_Left_Platform_Cylinder_Open_Failed = -129,

        [Description("ErrID:-130 左台板下吸尘气缸关闭失败")]
        [DescriptionEn("ErrID:-130 Msg:The left platform's suction cylinder failed to close")]
        Err_Left_Platform_Cylinder_Close_Failed = -130,

        [Description("ErrID:-131 右台板下吸尘气缸打开失败")]
        [DescriptionEn("ErrID:-131 Msg:The right platform's suction cylinder failed to open")]
        Err_Right_Platform_Cylinder_Open_Failed = -131,

        [Description("ErrID:-132 右台板下吸尘气缸关闭失败")]
        [DescriptionEn("ErrID:-132 Msg:The right platform's suction cylinder failed to close")]
        Err_Right_Platform_Cylinder_Close_Failed = -132,

        [Description("ErrID:-133 左台板上吸尘气缸打开失败")]
        [DescriptionEn("ErrID:-133 Msg:The vacuum cylinder on the left platform failed to open")]
        Err_Left_UP_Cylinder_Open_Failed = -133,

        [Description("ErrID:-134 左台板上吸尘气缸关闭失败")]
        [DescriptionEn("ErrID:-134 Msg:The vacuum cylinder on the left platform failed to close")]
        Err_Left_UP_Cylinder_Close_Failed = -134,

        [Description("ErrID:-135 右台板上吸尘气缸打开失败")]
        [DescriptionEn("ErrID:-135 Msg:The vacuum cylinder on the Right platform failed to open")]
        Err_Right_UP_Cylinder_Open_Failed = -135,

        [Description("ErrID:-136 右台板上吸尘气缸关闭失败")]
        [DescriptionEn("ErrID:-136 Msg:The vacuum cylinder on the Right platform failed to close")]
        Err_Right_UP_Cylinder_Close_Failed = -136,
        [Description("ErrID:-137 扫描枪初始化失败")]
        [DescriptionEn("ErrID:-137 Msg:The barcod scanner init error")]
        Err_Scanner_Init_Error= -137,
        [Description("ErrID:-138 扫描枪2初始化失败")]
        [DescriptionEn("ErrID:-138 Msg:The barcod scanner init error")]
        Err_Scanner2_Init_Error = -138,

        [Description("ErrID:-139 上集尘风速测试仪初始化错误")]
        [DescriptionEn("ErrID:-139 Msg:The Up wind speed test instrument init error")]
        Err_UpWindTest_Init_Error = -139,
        [Description("ErrID:-140 上集尘风速测试仪初始化错误")]
        [DescriptionEn("ErrID:-140 Msg:The Dn wind speed test instrument init error")]
        Err_DnWindTest_Init_Error = -140,

        [Description("ErrID:-141 主轴采集初始化错误")]
        [DescriptionEn("ErrID:-141 Msg:Spindle acquisition initialization error")]
        Err_SpindleMonitor_Init_Error = -141,
        [Description("ErrID:-142 主轴2采集初始化错误")]
        [DescriptionEn("ErrID:-142 Msg:Spindle2 acquisition initialization error")]
        Err_Spindle2Monitor_Init_Error = -142,









        [Description("ErrID:-201 相机获取图像失败")]
        [DescriptionEn("ErrID:-201 Msg:The camera failed to capture an image")]
        Err_Camera_GetPhoto_Failed = -201,

        [Description("ErrID:-202 相机保存参数失败")]
        [DescriptionEn("ErrID:-202 Msg:Camera save parameters failed")]
        Err_Camera_Save_Failed = -202,



        [Description("ErrID:-300 切割任务未进行初始化")]
        [DescriptionEn("ErrID:-300 Msg:The cutting task has not been initialized")]
        Err_CutTask_NOT_INIT = -300,

        [Description("ErrID:-301 切割档案未制作")]
        [DescriptionEn("ErrID:-301 Msg:The cut file has not been created")]
        Err_CutTask_NO_PATH = -301,


        [Description("ErrID:-302 R轴不在安全旋转位置")]
        [DescriptionEn("ErrID:-302 Msg:The X-axis is not in the safe rotation position")]
        Err_RotatE_NOT_Safe = -302,
        
        [Description("ErrID:-303 切割任务已中止, 请修正左档案切割笔记录数据")]
        [DescriptionEn("ErrID:-303 Msg:The cutting task has been terminated. Correct the left file cutter record data")]
        Err_LEFT_PATH_FAIL = -303,

        [Description("ErrID:-304 切割任务已中止, 请修正右档案切割笔记录数据")]
        [DescriptionEn("ErrID:-304 Msg:The cutting task has been terminated. Correct the recording data of the right file cutter")]
        Err_RIGHT_PATH_FAIL = -304,

        [Description("ErrID:-305 左档案作业高度未设定,已停止切割")]
        [DescriptionEn("ErrID:-305 Msg:The file's operation height is not set; cutting has been stopped")]
        Err_LEFT_WORKHEIGHT_FAIL = -305,

        [Description("ErrID:-306 右档案作业高度未设定,已停止切割")]
        [DescriptionEn("ErrID:-306 Msg:The file's operation height is not set; cutting has been stopped")]
        Err_RIGHT_WORKHEIGHT_FAIL = -306,

        [Description("ErrID:-307 切割异常")]
        [DescriptionEn("ErrID:-307 Msg:Cutting anomaly")]
        Err_CutTask_FAIL = -307,

        [Description("ErrID:-308 mark点查找失败")]
        [DescriptionEn("ErrID:-308 Msg:Mark point search failed")]
        Err_CutTask_FIND_MARK_FAIL = -308,

        [Description("ErrID:-309 换刀任务异常")]
        [DescriptionEn("ErrID:-309 Msg:switch task failed")]
        Err_ChangeTask_FAIL = -309,

        [Description("ErrID:-310 主轴管理任务异常")]
        [DescriptionEn("ErrID:-310 Msg:Main spindle management task error")]
        Err_SpindlesTask_FAIL = -310,

        [Description("ErrID:-311 系统回零失败")]
        [DescriptionEn("ErrID:-311 Msg:System reset failed")]
        Err_System_Home_FAIL = -311,


        [Description("ErrID:-312 获取切割模式异常")]
        [DescriptionEn("ErrID:-312 Msg:Obtaining abnormal cutting pattern")]
        Err_Run_CutModel_FAIL = -312,

        [Description("ErrID:-313 切割X轴回零失败")]
        [DescriptionEn("ErrID:-313 Msg:Failed to reset the X-axis to zero")]
        Err_CutTask_X_Failed = -313,
        [Description("ErrID:-314 切割Y轴回零失败")]
        [DescriptionEn("ErrID:-314 Msg:Failed to reset the Y-axis to zero")]
        Err_CutTask_Y_Failed = -314,
        [Description("ErrID:-315 切割Z轴回零失败")]
        [DescriptionEn("ErrID:-315 Msg:Failed to reset the Z-axis to zero")]
        Err_CutTask_Z_Failed = -315,
        [Description("ErrID:-316 切割Z2轴回零失败")]
        [DescriptionEn("ErrID:-316 Msg:Failed to reset the Z2 axis")]
        Err_CutTask_Z2_Failed = -316,
        [Description("ErrID:-317 切割R轴回零失败")]
        [DescriptionEn("ErrID:-317 Msg:Failed to reset the R-axis")]
        Err_CutTask_R_Failed = -317,
        

        [Description("rrID:-318 切割X轴运动到待机位失败")]
        [DescriptionEn("ErrID:-318 Msg:Failed to move along the X-axis to the standby position")]
        Err_CutTask_XSafe_Failed = -318,
        [Description("ErrID:-319 切割Y轴运动到待机位失败")]
        [DescriptionEn("ErrID:-319 Msg:Failed to move the Y-axis to the standby position")]
        Err_CutTask_YSafe_Failed = -319,
        [Description("ErrID:-320 切割Z轴运动到待机位失败")]
        [DescriptionEn("ErrID:-320 Msg:Failed to move along the Z-axis to the standby position")]
        Err_CutTask_ZSafe_Failed = -320,
        [Description("ErrID:-321 切割Z2轴运动到待机位失败")]
        [DescriptionEn("ErrID:-321 Msg:Failed to move along the Z2-axis to the standby position")]
        Err_CutTask_Z2Safe_Failed = -321,
        [Description("ErrID:-322切割R轴运动到待机位失败")]
        [DescriptionEn("ErrID:-322 Msg:Failed to move the R-axis to the standby position")]
        Err_CutTask_RSafe_Failed = -322,

        #region 移载模块
        [Description("ErrID:-400 摆盘任务未初始化")]
        [DescriptionEn("ErrID:-400 Msg:The plate arrangement task has not been initialized")]
        Err_Palletize_NOT_INIT = -400,

        [Description("ErrID:-401废板边笔数异常")]
        [DescriptionEn("ErrID:-401 Msg:Abnormal number of brush strokes on the waste board edge")]
        Err_Palletize_WasteNum_Failed = -401,

        [Description("ErrID:-402 入料允许取板异常")]
        [DescriptionEn("ErrID:-402 Msg:Abnormality detected during material feeding plate detection")]
        Err_Palletize_allowTake_Failed = -402,

        [Description("ErrID:-403 移载取板升降气缸上升异常")]
        [DescriptionEn("ErrID:-403 Msg:Abnormal upward movement of the transfer plate lifting cylinder")]
        Err_Palletize_PCBIN_UP_Failed = -403,

        [Description("ErrID:-404 移载放板升降气缸上升异常")]
        [DescriptionEn("ErrID:-404 Msg:Abnormal upward movement of the lifting cylinder for the transfer plate")]
        Err_Palletize_PCBOUT_UP_Failed = -404,

        [Description("ErrID:-405 移载取板升降气缸下降异常")]
        [DescriptionEn("ErrID:-405 Msg:Abnormal descent of the transfer plate lifting cylinder")]
        Err_Palletize_PCBIN_DOWN_Failed = -405,

        [Description("ErrID:-406 移载放板升降气缸下降异常")]
        [DescriptionEn("ErrID:-406 Msg:Abnormal descent of the lifting cylinder for the transfer plate")]
        Err_Palletize_PCBOUT_DOWN_Failed = -406,


        [Description("ErrID:-407 取板边真空吸异常")]
        [DescriptionEn("ErrID:-407 Msg:Abnormal vacuum suction at the plate edge")]
        Err_Palletize_TakeBoard_Open_Failed = -407,

        [Description("ErrID:-408 取板边真空破异常")]
        [DescriptionEn("ErrID:-408 Msg:Abnormal vacuum breakdown at the plate edge")]
        Err_Palletize_PTakeBoard_Close_Failed = -408,

        [Description("ErrID:-409 板真空1吸异常")]
        [DescriptionEn("ErrID:-409 Msg:Abnormal vacuum reading during plate extraction (step 1)")]
        Err_Palletize_TakePcb1_Open_Failed = -409,

        [Description("ErrID:-410 取板真空1破异常")]
        [DescriptionEn("ErrID:-410 Msg:Abnormality in vacuum breakdown during plate removal")]
        Err_Palletize_TakePcb1_Close_Failed = -410,

        [Description("ErrID:-411 取板真空2吸异常")]
        [DescriptionEn("ErrID:-411 Msg:Abnormal vacuum reading during plate extraction (step 2)")]
        Err_Palletize_TakePcb2_Open_Failed = -411,

        [Description("ErrID:-412 取板真空2破异常")]
        [DescriptionEn("ErrID:-412 Msg:Abnormal breakdown in the vacuum of plate removal system 2")]
        Err_Palletize_TakePcb2_Close_Failed = -412,

        [Description("ErrID:-413 移载开真空异常")]
        [DescriptionEn("ErrID:-413 Msg:Vacuum anomaly during transfer")]
        Err_Palletize_TakePcb_Vacuum_Failed = -413,

   
        [Description("ErrID:-414 移载破真空异常")]
        [DescriptionEn("ErrID:-414 Msg:Abnormality in the transfer process during vacuum breakdown")]
        Err_Palletize_PushPcb_Vacuum_Failed = -414,

        [Description("ErrID:-415 移载真空编号不存在")]
        [DescriptionEn("ErrID:-415 Msg:The transfer vacuum number does not exist")]
        Err_Palletize_Vacuum_Index_Failed = -415,

        [Description("ErrID:-416 平台Y轴将移动到非安全位，请确认")]
        [DescriptionEn("ErrID:-416 Msg:The platform's Y-axis will move to an unsafe position. Confirm")]
        Err_Palletize_SafeY_Failed = -416,
        
        [Description("ErrID:-417 设定轴运动中,请等待轴停止后,再点击设定")]
        [DescriptionEn("ErrID:-417 Msg:During axis movement, wait for the axis to stop before setting.")]
        Err_Palletize_SetAxisPos_Failed = -417,

        [Description("ErrID:-418 移载入料真空检测有料")]
        [DescriptionEn("ErrID:-418 Msg:The vacuum detection system for material loading confirms that there is indeed material present.")]
        Err_Palletize_VacuumFeeding_Failed = -418,

        [Description("ErrID:-419 移载出料真空检测有料")]
        [DescriptionEn("ErrID:-419 Msg:The vacuum detection system for material discharge has confirmed that there is indeed material present.")]
        Err_Palletize_VacuumPush_Failed = -419,

   
        [Description("ErrID:-420 进料轨道检测有料")]
        [DescriptionEn("ErrID:-420 Msg:The feeding track is being checked to ensure that there is material present.")]
        Err_Palletize_InTrack_Failed = -420,

        [Description("ErrID:-421 出料轨道检测有料")]
        [DescriptionEn("ErrID:-421 Msg:The discharge track is detecting that there is material present.")]
        Err_Palletize_OutTrack_Failed = -421,

      
        [Description("ErrID:-422 入料轨道调宽轴回零失败")]
        [DescriptionEn("ErrID:-422 Msg:Failure to reset the width adjustment axis of the feeding track")]
        Err_Palletize_IY_Failed = -422,
        [Description("ErrID:-423 出料轨道调宽轴回零失败")]
        [DescriptionEn("ErrID:-423 Msg:Failed to reset the width adjustment axis for the discharge track")]
        Err_Palletize_OY_Failed = -423,
        [Description("ErrID:-424 入料轨道拉带轴回零失败")]
        [DescriptionEn("ErrID:-424 Msg:Failure to reset the feed track belt shaft axis")]
        Err_Palletize_IX_Failed = -424,
        [Description("ErrID:-425入料轨道拉带轴回零失败")]
        [DescriptionEn("ErrID:-425 Msg:Failure to reset the feed track belt shaft axis")]
        Err_Palletize_OX_Failed = -425,
        [Description("ErrID:-426 移载Z轴回零失败")]
        [DescriptionEn("ErrID:-426 Msg:Failed to reset the Z-axis position")]
        Err_Palletize_MZ_Failed = -426,
        [Description("ErrID:-427 移载Z2轴回零失败")]
        [DescriptionEn("ErrID:-427 Msg:Failed to reset the Z2 axis position")]
        Err_Palletize_MZ2_Failed = -427,
        [Description("ErrID:-428 移载MX轴回零失败")]
        [DescriptionEn("ErrID:-428 Msg:Failed to reset the MX axis position.")]
        Err_Palletize_MX_Failed = -428,
        [Description("ErrID:-429 移载MX2轴回零失败")]
        [DescriptionEn("ErrID:-429 Msg:Failed to reset the MX2 axis position")]
        Err_Palletize_MX2_Failed = -429,
        [Description("ErrID:-430 载MY轴回零失败")]
        [DescriptionEn("ErrID:-430 Msg:Failed to reset the MY axis position")]
        Err_Palletize_MY_Failed = -430,
        [Description("ErrID:-431 移载R轴回零失败")]
        [DescriptionEn("ErrID:-431 Msg:Failed to reset the R axis position")]
        Err_Palletize_R_Failed = -431,
       
        [Description("ErrID:-432 移载废料拉带轴回零失败")]
        [DescriptionEn("ErrID:-432 Msg:Failed to reset the waste material conveyor shaft axis.")]
        Err_Palletize_WX_Failed = -432,
            
        [Description("ErrID:-433 入料轨道调宽轴运动到待机位失败")]
        [DescriptionEn("ErrID:-433 Msg:The feed track width adjustment shaft failed to move to the standby position.")]
        Err_Palletize_IYSafe_Failed = -433,
        [Description("ErrID:-434 出料轨道调宽轴运动到待机位失败")]
        [DescriptionEn("ErrID:-434 Msg:The adjustment axis for widening the discharge track failed to move to the standby position.")]
        Err_Palletize_OYSafe_Failed = -434,
        [Description("ErrID:-435 入料轨道拉带轴运动到待机位失败")]
        [DescriptionEn("ErrID:-435 Msg:The feed track belt shaft failed to move to the standby position.")]
        Err_Palletize_IXSafe_Failed = -435,
        [Description("ErrID:-436 入料轨道拉带轴运动到待机位失败")]
        [DescriptionEn("ErrID:-436 Msg:The feed track belt shaft failed to move to the standby position.")]
        Err_Palletize_OXSafe_Failed = -436,
        [Description("ErrID:-437 移载Z轴运动到待机位失败")]
        [DescriptionEn("ErrID:-437 Msg:Failed to move the Z-axis to the standby position")]
        Err_Palletize_MZSafe_Failed = -437,
        [Description("ErrID:-438 移载Z2轴运动到待机位失败")]
        [DescriptionEn("ErrID:-438 Msg:Failed to move the Z2 axis to the standby position")]
        Err_Palletize_MZ2Safe_Failed = -438,
        [Description("ErrID:-439 移载MX轴运动到待机位失败")]
        [DescriptionEn("ErrID:-439 Msg:Failed to move the MX axis to the standby position")]
        Err_Palletize_MXSafe_Failed = -439,
        [Description("ErrID:-440 移载MX2轴运动到待机位失败")]
        [DescriptionEn("ErrID:-440 Msg:Failed to move the MX2 axis to the standby position")]
        Err_Palletize_MX2Safe_Failed = -440,
        [Description("rrID:-441 移载MY轴运动到待机位失败")]
        [DescriptionEn("ErrID:-441 Msg:Failed to move the MY axis to the standby position")]
        Err_Palletize_MYSafe_Failed = -441,
        [Description("rrID:-442 移载R轴运动到待机位失败")]
        [DescriptionEn("ErrID:-442 Msg:Failed to move the R axis to the standby position")]
        Err_Palletize_RSafe_Failed = -442,

        

        [Description("rrID:-443 移载废料拉带轴运动到待机位失败")]
        [DescriptionEn("ErrID:-443 Msg:The transfer waste belt shaft failed to move to the standby position.")]
        Err_Palletize_WXSafe_Failed = -443,


        [Description("rrID:-444 入料超时")]
        [DescriptionEn("ErrID:-444 Msg:Input timed out")]
        Err_Palletize_FeedTimeOut_Failed = -444,
        [Description("rrID:-445 入料轨道进料卡板，请手动拿出！")]
        [DescriptionEn("ErrID:-445 Msg:Insert the feeding plate from the feeding track manually")]
        Err_Palletize_FeedTrack_Failed = -445,

        [Description("rrID:-446 出料超时")]
        [DescriptionEn("ErrID:-446 Msg:Output timed out")]
        Err_Palletize_DischargeTimeOut_Failed = -446,

        /// <summary>
        /// 入料轨道升降气缸下降未下降到位
        /// </summary>
        [Description("ErrID:-447 入料轨道升降气缸下降未下降到位")]
        [DescriptionEn("ErrID:-447 Msg:Input track Up/Dn cylinder down error")]
        Err_PCB_IN_cylinder_Down_Fail = -447,

        /// <summary>
        /// 入料轨道升降气缸上升未上升到位
        /// </summary>
        [Description("ErrID:-448 入料轨道升降气缸上升未上升到位")]
        [DescriptionEn("ErrID:-448 Msg:Input track Up/Dn cylinder up error")]
        Err_PCB_IN_cylinder_Up_Fail = -448,

        /// <summary>
        /// 入料轨道阻挡气缸放行未放行到位
        /// </summary>
        [Description("ErrID:-449 入料轨道阻挡气缸放行未放行到位")]
        [DescriptionEn("ErrID:-449 Msg:Input track Block Cylinder open error")]
        Err_PCB_IN_cylinder_Open_Fail = -449,

        /// <summary>
        /// 入料轨道阻挡气缸阻挡未阻挡到位
        /// </summary>
        [Description("ErrID:-450 入料轨道阻挡气缸阻挡未阻挡到位")]
        [DescriptionEn("ErrID:-450 Msg:Input track Block Cylinder close error")]
        Err_PCB_IN_cylinder_Close_Fail = -450,

        /// <summary>
        /// 出料拉带定位气缸缩回未缩回到位
        /// </summary>
        [Description("ErrID:-451 出料拉带定位气缸缩回未缩回到位")]
        [DescriptionEn("ErrID:-451 Msg:Output shrink position Cylinder shrink error")]
        Err_PCB_IN_cylinder_Shrink_Fail = -451,

        /// <summary>
        /// 出料拉带定位气缸伸出未伸出到位
        /// </summary>
        [Description("ErrID:-452 出料拉带定位气缸伸出未伸出到位")]
        [DescriptionEn("ErrID:-452 Msg:Output shrink position Cylinder extend error")]
        Err_PCB_IN_cylinder_Extend_Fail = -452,

        /// <summary>
        /// 出料轨道升降气缸下降未下降到位
        /// </summary>
        [Description("ErrID:-453 出料轨道升降气缸下降未下降到位")]
        [DescriptionEn("ErrID:-453 Msg:Output track up/dn Cylinder down error")]
        Err_PCB_Out_cylinder_Down_Fail = -453,

        /// <summary>
        /// 出料轨道升降气缸上升未上升到位
        /// </summary>
        [Description("ErrID:-454 出料轨道升降气缸上升未上升到位")]
        [DescriptionEn("ErrID:-454 Msg:Output track up/dn Cylinder up error")]
        Err_PCB_Out_cylinder_Up_Fail = -454,

        /// <summary>
        /// 出料轨道阻挡气缸放行未放行到位
        /// </summary>
        [Description("ErrID:-455 出料轨道阻挡气缸放行未放行到位")]
        [DescriptionEn("ErrID:-455 Msg:Output track Block Cylinder open error")]
        Err_PCB_Out_cylinder_Open_Fail = -455,

        /// <summary>
        /// 出料轨道阻挡气缸阻挡未阻挡到位
        /// </summary>
        [Description("ErrID:-456 出料轨道阻挡气缸阻挡未阻挡到位")]
        [DescriptionEn("ErrID:-456 Msg:Output track Block Cylinder close error")]
        Err_PCB_Out_cylinder_Close_Fail = -456,

        /// <summary>
        /// 系统初始化超时
        /// </summary>
        [Description("ErrID:-457 系统初始化超时")]
        [DescriptionEn("ErrID:-457 Msg:System initialization timed out")]
        Err_PLC_Init_TimeOut_Fail = -457,

        /// <summary>
        /// 入料轨道皮带入口与出口检测有料，请确认是否传感器故障
        /// </summary>
        [Description("ErrID:-458 料轨道皮带入口与出口检测有料，请确认是否传感器故障")]
        [DescriptionEn("ErrID:-458 Msg:The feed track belt has material detected at both the inlet and outlet. Check if the sensor is faulty.")]
        Err_PLC_PCB_IN_Sensor_Fail = -458,

        /// <summary>
        /// 入料轨道入料皮带卡板
        /// </summary>
        [Description("ErrID:-459 入料轨道入料皮带卡板")]
        [DescriptionEn("ErrID:-459 Msg:Feed track, feed belt, clamping plate")]
        Err_PLC_PCB_IN_Card_Fail = -459,

        /// <summary>
        /// 出料轨道皮带入口与出口检测有料，请确认是否传感器故障
        /// </summary>
        [Description("ErrID:-460 出料轨道皮带入口与出口检测有料，请确认是否传感器故障")]
        [DescriptionEn("ErrID:-460 Msg:The material detection at the inlet and outlet of the discharge track belt indicates presence of material. Please confirm whether there is a sensor malfunction.")]
        Err_PLC_PCB_Out_Sensor_Fail = -460,


        /// <summary>
        /// 出料轨道出料皮带卡板
        /// </summary>
        [Description("ErrID:-461 出料轨道出料皮带卡板")]
        [DescriptionEn("ErrID:-461 Msg:Material feeding belt clamping plate for the discharge track")]
        Err_PLC_PCB_Out_Card_Fail = -461,

        /// <summary>
        /// 回流轨道入料卡板
        /// </summary>
        [Description("ErrID:-462 回流轨道入料卡板,请检查!")]
        [DescriptionEn("ErrID:-462 Msg:Reflux track feeding card board, please check")]
        Err_Reflux_Feed_Fail = -462,

        /// <summary>
        /// 回流轨道入料卡板
        /// </summary>
        [Description("ErrID:-463 回流轨道出料卡板,请检查!")]
        [DescriptionEn("ErrID:-463 Msg:Reflux track Out card board, please check")]
        Err_Reflux_Out_Fail = -463,

        /// <summary>
        /// 回流轨道出料阻挡气缸上升异常
        /// </summary>
        [Description("回流轨道出料阻挡气缸上升异常,请检查!")]
        [DescriptionEn("Reflux Out Cylinder Open Fail")]
        Err_Reflux_Out_Cylinder_Open_Fail = -464,

        /// <summary>
        /// 回流轨道出料阻挡气缸下降异常
        /// </summary>
        [Description("回流轨道出料阻挡气缸下降异常,请检查!")]
        [DescriptionEn("Reflux Out Cylinder Close Fail")]
        Err_Reflux_Out_Cylinder_Close_Fail = -465,

        /// <summary>
        /// 回流轨道入料阻挡气缸上升异常
        /// </summary>
        [Description("回流轨道入料阻挡气缸上升异常,请检查!")]
        [DescriptionEn("Reflux Out Cylinder Open Fail")]
        Err_Reflux_IN_Cylinder_Open_Fail = -466,

        /// <summary>
        /// 回流轨道入料阻挡气缸下降异常
        /// </summary>
        [Description("回流轨道入料阻挡气缸下降异常,请检查!")]
        [DescriptionEn("Reflux Out Cylinder Close Fail")]
        Err_Reflux_IN_Cylinder_Close_Fail = -467,


        /// <summary>
        /// 入料超时参数未设置
        /// </summary>
        [Description("rrID:-468 入料超时参数未设置")]
        [DescriptionEn("ErrID:-468 Msg:Input timed out Not Set")]
        Err_Palletize_FeedTimeOut_NotSet = -468,

        [Description("ErrID:-469 出料平台轴运动到待机位失败")]
        [DescriptionEn("ErrID:-469 Msg:The axis of the discharge platform failed to move to the standby position.")]
        Err_Palletize_OPSafe_Failed = -469,
        #endregion


        [Description("ErrID:-600 切削笔记录数据不完整")]
        [DescriptionEn("ErrID:-600 Msg:The cutting pen record data is incomplete")]
        Err_OPERATE_SPATH_FAIL = -600,

        [Description("ErrID:-601 运动控制器连接失败")]
        [DescriptionEn("ErrID:-601 Msg:Motion controller connection failed")]
        Err_SYSTEM_MOTION_FAIL = -601,

        [Description("ErrID:-602 指纹登录失败")]
        [DescriptionEn("ErrID:-602 Msg:Fingerprint login failed")]
        Err_SYSTEM_FINGER_FAIL = -602,
        
        [Description("ErrID:-603 系统IO配置表加载失败")]
        [DescriptionEn("ErrID:-603 Msg:System I/O configuration table loading failed")]
        Err_SYSTEM_IOLOAD_FAIL = -603,

        [Description("ErrID:-604 连接接PLC失败")]
        [DescriptionEn("ErrID:-604 Msg:Failed to connect to the PLC")]
        Err_SYSTEM_PLC_FAIL = -604,

        [Description("ErrID:-605 加载左右切割模形")]
        [DescriptionEn("ErrID:-605 Msg:Load Left and Right Cutting Dies")]
        Err_SYSTEM_LRDATA_FAIL = -605,

        [Description("ErrID:-606 加载相机失败")]
        [DescriptionEn("ErrID:-606 Msg:Camera loading failed")]
        Err_SYSTEM_CAMERA_FAIL = -606,

        [Description("ErrID:-607 没有指纹仪可链接")]
        [DescriptionEn("ErrID:-607 Msg:No fingerprint reader is connected")]
        Err_SYSTEM_FINGER_INIT_FAIL = -607,

        [Description("ErrID:-608 没有指纹仪可链接")]
        [DescriptionEn("ErrID:-608 Msg:No fingerprint reader is connected")]
        Err_SYSTEM_NOT_FIND_FINGER = -608,

        [Description("ErrID:-609 初始化指纹仪DB失败")]
        [DescriptionEn("ErrID:-609 Msg:Failed to initialize the fingerprint database")]
        Err_SYSTEM_INIT_DB_FAIL = -609,

        [Description("ErrID:-610移载模块初始化失败")]
        [DescriptionEn("ErrID:-610 Msg:Transfer module initialization failed")]
        Err_SYSTEM_INIT_PALLETIZE_FAIL = -610,

        [Description("ErrID:-611 Mark设置失败")]
        [DescriptionEn("ErrID:-611 Msg:Mark setup failed")]
        Err_SYSTEM_SET_MARK_FAIL = -611,

        [Description("ErrID:-612 定点修正异常")]
        [DescriptionEn("ErrID:-612 Msg:Point fixation anomaly")]
        Err_SYSTEM_Fixtaking_FAIL = -612,

        [Description("ErrID:-613 变更操作异常")]
        [DescriptionEn("ErrID:-613 Msg:Change operation error")]
        Err_SYSTEM_Alter_FAIL = -613,

        [Description("ErrID:-614 MARK点阵列异常")]
        [DescriptionEn("ErrID:-614 Msg:MARK Array Abnormality")]
        Err_SYSTEM_MuchMark_FAIL = -614,

        [Description("ErrID:-615 多MARK点切换异常")]
        [DescriptionEn("ErrID:-615 Msg:Multiple MARK point switching exception")]
        Err_SYSTEM_MarkGroupSelect_FAIL = -615,


        [Description("ErrID:-616 绘制路径异常")]
        [DescriptionEn("ErrID:-616 Msg:Path drawing error")]
        Err_SYSTEM_DrawPath_FAIL = -616,

        [Description("ErrID:-617 更新路径异常")]
        [DescriptionEn("ErrID:-617 Msg:Update path is invalid")]
        Err_SYSTEM_UpdatePath_FAIL = -617,

        [Description("ErrID:-618 UI使能异常")]
        [DescriptionEn("ErrID:-618 Msg:UI Enablement Exception")]
        Err_SYSTEM_Enable_FAIL = -618,

        [Description("ErrID:-619 保存参数失败")]
        [DescriptionEn("ErrID:-619 Msg:Save parameters failed")]
        Err_System_Save_Failed = -619,

        [Description("ErrID:-620 插入操作异常")]
        [DescriptionEn("ErrID:-620 Msg:Insert operation error")]
        Err_System_Insert_Failed = -620,

        [Description("ErrID:-621 删除操作异常")]
        [DescriptionEn("ErrID:-621 Msg:Delete operation error")]
        Err_System_Delete_Failed = -621,

        [Description("ErrID:-622 全选操作异常")]
        [DescriptionEn("ErrID:-622 Msg:All Selection Operation Abnormal")]
        Err_System_All_Checked_Failed = -622,

        [Description("ErrID:-623 取消全选操作异常")]
        [DescriptionEn("ErrID:-623 Msg:Abnormal cancellation of the full selection operation")]
        Err_System_All_UnCheck_Failed = -623,

        [Description("ErrID:-624 扫码错误")]
        [DescriptionEn("ErrID:-624 Msg:Scan error")]
        ERR_SCANNER = -624,

        [Description("ErrID:-625 测高错误")]
        [DescriptionEn("ErrID:-625 Msg:Altitude measurement error")]
        ERR_ALTIMETRY = -625,

        [Description("ErrID:-626 移动到测高工作高度失败")]
        [DescriptionEn("ErrID:-626 Msg:Failed to move to the elevation measurement height")]
        ERR_ALTIMETRY_WORKHEIGHT_FAIL = -626,

        [Description("ErrID:-627 学习标准值失败")]
        [DescriptionEn("ErrID:-627 Msg:Failed to learn the standard value")]
        ERR_ALTIMETRY_Learn_FAIL = -627,

        [Description("ErrID:-628 计算测高解析度失败")]
        [DescriptionEn("ErrID:-628 Msg:Failed to calculate elevation resolution")]
        ERR_ALTIMETRY_CalResolution_FAIL = -628,

        [Description("ErrID:-629 左平台测高档案未制作")]
        [DescriptionEn("ErrID:-629 Msg:The elevation measurement records for the left platform have not been prepared.")]
        ERR_Left_ALTIMETRY_FAIL = -629,

        [Description("ErrID:-630 右平台测高档案未制作")]
        [DescriptionEn("ErrID:-630 Msg:The elevation measurement records for the right platform have not been created.")]
        ERR_Right_ALTIMETRY_FAIL = -630,


        [Description("ErrID:-631 高度超过标准值")]
        [DescriptionEn("ErrID:-631 Msg:Height exceeds the standard value")]
        ERR_ALTIMETRY_FAIL = -631,


        [Description("ErrID:-632 扫码点为NULL")]
        [DescriptionEn("ErrID:-632 Msg:The QR code scanning point is NULL")]
        ERR_Scan_PointNull_FAIL = -632,

        [Description("ErrID:-633 左平台扫码档案未制作")]
        [DescriptionEn("ErrID:-633 Msg:")]
        ERR_LEFT_Scan_FAIL = -633,

        [Description("ErrID:-634 右平台扫码档案未制作")]
        [DescriptionEn("ErrID:-634 Msg:The scan archive for the left platform has not been created")]
        ERR_RIGHT_Scan_FAIL = -634,

        [Description("ErrID:-635 未识别到二维码或条码")]
        [DescriptionEn("ErrID:-635 Msg:No QR code or barcode detected")]
        ERR_Scan_Unrecognized = -635,

        [Description("ErrID:-636 扫码初始化失败")]
        [DescriptionEn("ErrID:-636 Msg:Scan initialization failed")]
        ERR_Scan_Init_FAIL = -636,

        [Description("ErrID:-637 档案加载有误,请确认!")]
        [DescriptionEn("ErrID:-637 Msg:File loading error. Confirm")]
        Err_System_LoadProject_Failed = -637,

        [Description("ErrID:-638 MES_产品换型失败")]
        [DescriptionEn("ErrID:-638 Msg:MES Product Change Failure")]
        Err_MES_Failed = -638,

        [Description("ErrID:-639 MES_验证条码异常")]
        [DescriptionEn("ErrID:-639 Msg:MES: Barcode verification error")]
        Err_MES_SCAN_Failed = -639,

        [Description("ErrID:-640 MES_切割完成数据上传失败")]
        [DescriptionEn("ErrID:-640 Msg:MES: Data upload failed after cutting completion")]
        Err_MES_CutEndCheck_Failed = -640,

        [Description("ErrID:-641 MES_在线机入料检测失败")]
        [DescriptionEn("ErrID:-641 Msg:MES Online Machine feeding detection failed")]
        Err_MES_FeedCheck_Failed = -641,

        [Description("ErrID:-642 MES_在线机出料通知失败")]
        [DescriptionEn("ErrID:-642 Msg:MES Online Machine Outbound Notification Failed")]
        Err_MES_PCBOutCheck_Failed = -642,

        [Description("ErrID:-643 MES_切割前检测失败")]
        [DescriptionEn("ErrID:-643 Msg:MES: Pre-cutting inspection failed")]
        Err_MES_CutStartCheck_Failed = -643,
         
        [Description("ErrID:-644 扫码枪未配置")]
        [DescriptionEn("ErrID:-644 Msg:The QR code scanner is not configured")]
        ERR_Scan_NOT_SETTING = -644,

        [Description("ErrID:-645 激光测高串口通信返回失败")]
        [DescriptionEn("ErrID:-645 Msg:Laser height measurement serial communication returned failure")]
        ERR_Laser_Receive_Fail = -645,
        [Description("ErrID:-646 移载夹爪轴回零失败")]
        [DescriptionEn("ErrID:-646 Msg:Failed to reset the CJ axis position")]
        Err_Palletize_CJ_Failed = -646,

        [Description("rrID:-647 移载CJ轴运动到待机位失败")]
        [DescriptionEn("ErrID:-647 Msg:Failed to move the CJ axis to the standby position")]
        Err_Palletize_CJSafe_Failed = -647,

        [Description("rrID:-648 移载切割检测失败")]
        [DescriptionEn("ErrID:-648 Msg:Moblie Carrier vision check returned failure")]
        Err_Palletize_VisionChk_Failed = -648,

        /// <summary>
        /// 正面急停
        /// </summary>
        [Description("ErrID:-1000正面急停被按下，请先解除急停按钮并复位系统！")]
        [DescriptionEn("ErrID:-1000 Msg:The emergency stop button on the front is pressed. Unpress it and reset the system first.")]
        Err_Ermg_Front = -1000,

        /// <summary>
        /// 背面急停
        /// </summary>
        [Description("ErrID:-1001背面急停被按下，请先解除急停按钮并复位系统！")]
        [DescriptionEn("ErrID:-1001 Msg:The emergency stop button on the back is pressed. Unpress it and reset the system first.")]
        Err_Ermg_Back = -1001,

        /// <summary>
        /// 主轴报警
        /// </summary>
        [Description("ErrID:-1002 主轴报警")]
        [DescriptionEn("ErrID:-1002 Msg:Main Spindle Alarm")]
        Err_Spindle_Alarm = -1002,

        /// <summary>
        /// 主气压报警
        /// </summary>
        [Description("ErrID:-1003 主气压报警")]
        [DescriptionEn("ErrID:-1003 Msg:Main Air Pressure Alarm")]
        Err_AirPressure_Alarm = -1003,

        /// <summary>
        /// 切割X轴报警
        /// </summary>
        [Description("ErrID:-1004 切割X轴报警")]
        [DescriptionEn("ErrID:-1004 Msg:X-axis Cutting Alarm")]
        Err_iAxisX_Alarm = -1004,

        /// <summary>
        /// 切割Y轴报警
        /// </summary>
        [Description("ErrID:-1005 左平台轴报警")]
        [DescriptionEn("ErrID:-1005 Msg:Left Platform Axis Alarm")]
        Err_iAxisY_Alarm = -1005,

        /// <summary>
        /// 切割Y2轴报警
        /// </summary>
        [Description("ErrID:-1006 右平台轴报警")]
        [DescriptionEn("ErrID:-1006 Msg:Right Platform Axis Alarm")]
        Err_iAxisY2_Alarm = -1006,

        /// <summary>
        /// 切割Z轴报警
        /// </summary>
        [Description("ErrID:-1007 切割Z轴报警")]
        [DescriptionEn("ErrID:-1007 Msg:Z-axis Cutting Alarm")]
        Err_iAxisZ_Alarm = -1007,

        /// <summary>
        /// 右切割X轴报警
        /// </summary>
        [Description("ErrID:-1008 右切割X轴报警")]
        [DescriptionEn("ErrID:-1008 Msg:Right-side X-axis cutting alarm")]
        Err_iAxisX2_Alarm = -1008,

        /// <summary>
        /// 右切割Z轴报警
        /// </summary>
        [Description("ErrID:-1009 右切割Z轴报警")]
        [DescriptionEn("ErrID:-1009 Msg:Right-side Z-axis rotation alarm")]
        Err_iAxisZ2_Alarm = -1009,

        /// <summary>
        /// 移载X轴报警
        /// </summary>
        [Description("ErrID:-1010 移载X轴报警")]
        [DescriptionEn("ErrID:-1010 Msg:移载X轴报警")]
        Err_iAxisMX_Alarm = -1010,

        /// <summary>
        /// 移载Y轴报警
        /// </summary>
        [Description("ErrID:-1011 移载Y轴报警")]
        [DescriptionEn("ErrID:-1011 Msg:Transfer Y-axis Alarm")]
        Err_iAxisMY_Alarm = -1011,

        /// <summary>
        /// 移载Z轴报警
        /// </summary>
        [Description("ErrID:-1012 移载Z轴报警")]
        [DescriptionEn("ErrID:-1012 Msg:Transfer Z-axis Alarm")]
        Err_iAxisMZ_Alarm = -1012,

        /// <summary>
        /// 移载R轴报警
        /// </summary>
        [Description("ErrID:-1013 移载R轴报警")]
        [DescriptionEn("ErrID:-1013 Msg:R-axis relocation alarm")]
        Err_iAxisMR_Alarm = -1013,

        /// <summary>
        /// 进料皮带轴报警
        /// </summary>
        [Description("ErrID:-1014 进料皮带轴报警")]
        [DescriptionEn("ErrID:-1014 Msg:Alarming signal for the feed belt shaft")]
        Err_iAxisIX_Alarm = -1014,

        /// <summary>
        /// 进料调宽轴报警
        /// </summary>
        [Description("ErrID:-1015 进料调宽轴报警")]
        [DescriptionEn("ErrID:-1015 Msg:Alarming signal for the feed width adjustment shaft")]
        Err_iAxisIY_Alarm = -1015,

        /// <summary>
        /// 出料皮带轴报警
        /// </summary>
        [Description("ErrID:-1016 出料皮带轴报警")]
        [DescriptionEn("ErrID:-1016 Msg:Alarm for the discharge belt shaft")]
        Err_iAxisOX_Alarm = -1016,

        /// <summary>
        /// 出料调宽轴报警
        /// </summary>
        [Description("ErrID:-1017 出料调宽轴报警")]
        [DescriptionEn("ErrID:-1017 Msg:Alarm for the width adjustment shaft during material discharge")]
        Err_iAxisOY_Alarm = -1017,

        /// <summary>
        /// 入料轨道调宽轴正限位报警
        /// </summary>
        [Description("ErrID:-1018 入料轨道调宽轴正限位报警")]
        [DescriptionEn("ErrID:-1018 Msg:Alarming signal for the positive limit of the feed track width adjustment shaft")]
        Err_PCB_IN_FsLimit_Alarm = -1018,

        /// <summary>
        /// 入料轨道调宽轴负限位报警
        /// </summary>
        [Description("ErrID:-1019 入料轨道调宽轴负限位报警")]
        [DescriptionEn("ErrID:-1019 Msg:Alarming signal for the negative limit of the feed track adjustment shaft width adjustment mechanism")]
        Err_PCB_IN_RsLimit_Alarm = -1019,

        /// <summary>
        /// 入料轨道调宽轴报警
        /// </summary>
        [Description("ErrID:-1020入料轨道调宽轴报警")]
        [DescriptionEn("ErrID:-1020 Msg:Alarm for the width adjustment shaft of the feeding track")]
        Err_PCB_IN_Alarm = -1020,

        /// <summary>
        /// 出料轨道调宽轴正限位报警
        /// </summary>
        [Description("ErrID:-1021 出料轨道调宽轴正限位报警")]
        [DescriptionEn("ErrID:-1021 Msg:Alarming signal for the positive limit of the width-adjusting shaft on the discharge track")]
        Err_PCB_Out_FsLimit_Alarm = -1021,

        /// <summary>
        /// 出料轨道调宽轴负限位报警
        /// </summary>
        [Description("ErrID:-1022 出料轨道调宽轴负限位报警")]
        [DescriptionEn("ErrID:-1022 Msg:Alarming for negative limit of the width-adjusting shaft on the discharge track")]
        Err_PCB_Out_RsLimit_Alarm = -1022,

        /// <summary>
        /// 出料轨道调宽轴报警
        /// </summary>
        [Description("ErrID:-1023出料轨道调宽轴报警")]
        [DescriptionEn("ErrID:-1023 Msg:Alarm for the axis used to adjust the width of the discharge track")]
        Err_PCB_Out_Alarm = -1023,

        /// <summary>
        /// NG拉带_X轴报警
        /// </summary>
        [Description("ErrID:-1024 G拉带_X轴报警")]
        [DescriptionEn("ErrID:-1024 Msg:NG Tension Band _X-axis Alarm")]
        Err_NG_Pulling_X_Alarm = -1024,

        /// <summary>
        /// NG拉带_X轴正限位报警
        /// </summary>
        [Description("ErrID:-1025 NG拉带_X轴正限位报警")]
        [DescriptionEn("ErrID:-1025 Msg:")]
        Err_NG_X_FsLimit_Alarm = -1025,

        /// <summary>
        /// NG拉带_X轴负限位报警
        /// </summary>
        [Description("ErrID:-1026 NG拉带_X轴负限位报警")]
        [DescriptionEn("ErrID:-1026 Msg:NG Tension Belt – Positive Limitation Alarm on X-axis")]
        Err_NG_X_RsLimit_Alarm = -1026,

       
        /// <summary>
        /// PLC与PC通讯超时
        /// </summary>
        [Description("ErrID:-1042 PLC与PC通讯超时")]
        [DescriptionEn("ErrID:-1042 Msg:Communication timeout between PLC and PC")]
        Err_PLC_PC_TimeOut = -1042,

        /// <summary>
        /// 暂停
        /// </summary>
        [Description("ErrID:-1043 暂停")]
        [DescriptionEn("ErrID:-1043 Msg:suspend")]
        Err_Pause = -1043,

        /// <summary>
        /// 安全门前门被打开
        /// </summary>
        [Description("ErrID:-1044 安全门前门被打开")]
        [DescriptionEn("ErrID:-1044 Msg:The front door of the safety door is open")]
        Err_SafeDoor1 = -1044,

        /// <summary>
        /// 安全门左后门被打开
        /// </summary>
        [Description("ErrID:-1045 安全门左后门被打开")]
        [DescriptionEn("ErrID:-1045 Msg:The left rear door of the safety door is open")]
        Err_SafeDoor2 = -1045,

        /// <summary>
        /// 安全门右后门被打开   
        /// </summary>
        [Description("ErrID:-1046 安全门右后门被打开")]
        [DescriptionEn("ErrID:-1046 Msg:The right rear door of the safety door is open")]
        Err_SafeDoor3 = -1046,

        /// <summary>
        /// 安全门左侧门被打开   
        /// </summary>
        [Description("ErrID:-1047 安全门左侧门被打开")]
        [DescriptionEn("ErrID:-1047 Msg:The left side of the safety door is open")]
        Err_SafeDoor4 = -1047,

        /// <summary>
        /// 安全门右侧门被打开   
        /// </summary>
        [Description("ErrID:-1048 安全门右侧门被打开")]
        [DescriptionEn("ErrID:-1048 Msg:The right side of the safety door is open")]
        Err_SafeDoor5 = -1048,

        /// <summary>
        /// 左安全光栅被触碰 
        /// </summary>
        [Description("ErrID:-1049 左安全光栅被触碰")]
        [DescriptionEn("ErrID:-1049 Msg:The left safety grid has been touched")]
        Err_LeftGrating = -1049,

        /// <summary>
        /// 右安全光栅被触碰   
        /// </summary>
        [Description("ErrID:-1050 右安全光栅被触碰")]
        [DescriptionEn("ErrID:-1050 Msg:The right security grid has been touched")]
        Err_RightGrating = -1050,

        /// <summary>
        /// 左平台按钮按下   
        /// </summary>
        [Description("ErrID:-1051 左平台按钮按下")]
        [DescriptionEn("ErrID:-1051 Msg:Press the left platform button")]
        Sig_LeftPlatform = -1051,

        /// <summary>
        /// 左平台按钮按下   
        /// </summary>
        [Description("ErrID:-1052 右平台按钮按下")]
        [DescriptionEn("ErrID:-1052 Msg:Press the right platform button")]
        Sig_RightPlatform = -1052,


        /// <summary>
        /// 主轴转动检测   
        /// </summary>
        [Description("ErrID:-1053 主轴转动检测")]
        [DescriptionEn("ErrID:-1053 Msg:When the button on the right platform is pressed, the spindle rotation is detected.")]
        Sig_Spindle1_Turn = -1053,

        /// <summary>
        /// 主轴2转动检测   
        /// </summary>
        [Description("ErrID:-1054 主轴2转动检测")]
        [DescriptionEn("ErrID:-1054 Msg:Main Spindle 2 Rotation Detection")]
        Sig_Spindle2_Turn = -1054,

        /// <summary>
        /// 启动按钮被按下   
        /// </summary>
        [Description("ErrID:-1055 启动按钮被按下")]
        [DescriptionEn("ErrID:-1055 Msg:The start button has been pressed")]
        Sig_Start = -1055,

        /// <summary>
        /// 停止按钮被按下   
        /// </summary>
        [Description("ErrID:-1056 停止按钮被按下")]
        [DescriptionEn("ErrID:-1056 Msg:The stop button has been pressed")]
        Sig_Stop = -1056,


        /// <summary>
        /// 主轴2报警   
        /// </summary>
        [Description("ErrID:-1057 主轴2报警")]
        [DescriptionEn("ErrID:-1057 Msg:Main Spindle 2 Alarm")]
        Err_Spindle_Alarm2 = -1057,
        /// <summary>
        /// 锯片主轴报警   
        /// </summary>
        [Description("ErrID:-1058 锯片主轴报警")]
        [DescriptionEn("ErrID:-1058 Msg:Saw blade spindle alarm")]
        Err_Saw_Alarm = -1058,

        /// <summary>
        /// 主轴转动检测   
        /// </summary>
        [Description("ErrID:-1059 主轴转速无法到达指定速度")]
        [DescriptionEn("ErrID:-1059 Msg:The spindle speed cannot reach the specified value")]
        Sig_Spindle1_SpeedCheck = -1059,

        /// <summary>
        /// 移载R轴报警
        /// </summary>
        [Description("ErrID:-1060切割R轴报警")]
        [DescriptionEn("ErrID:-1060 Msg:R-axis Cutting Alarm")]
        Err_iAxisR_Alarm = -1060,


        /// <summary>
        /// 安全避让报警
        /// </summary>
        [Description("ErrID:-1061 安全避让报警")]
        [DescriptionEn("ErrID:-1061 Msg:Safety Avoidance Alarm")]
        Err_Avoidance_Alarm = -1061,

        /// <summary>
        /// 左换刀按钮信号
        /// </summary>
        [Description("ErrID:-1062 左换刀按钮信号")]
        [DescriptionEn("ErrID:-1062 Msg:Left Tool Switch Button Signal")]
        Sig_ToolChange_Left = -1062,

        /// <summary>
        /// 右换刀按钮信号
        /// </summary>
        [Description("ErrID:-1063 右换刀按钮信号")]
        [DescriptionEn("ErrID:-1063 Msg:Signal from the left knife-switching button; Signal from the right knife-switching button")]
        Sig_ToolChange_Right = -1063,

        /// <summary>
        /// 切割避让
        /// </summary>
        [Description("ErrID:-1064 切割避让被触发，请先复位系统并检查切割点位！")]
        [DescriptionEn("ErrID:-1064 Msg:Cut avoidance triggered. Reset the system and check the cutting point first")]
        Err_Avoidance_Fail = -1064,

        /// <summary>
        /// 移载避让
        /// </summary>
        [Description("ErrID:-1065 移载避让被触发，请先复位系统并检查移载点位！")]
        [DescriptionEn("ErrID:-1065 Msg:The transfer avoidance has been triggered. Reset the system and check the transfer location.")]
        Err_Avoidance2_Fail = -1065,

        /// <summary>
        /// 集尘机负压报警
        /// </summary>
        [Description("ErrID:-1066 集尘机负压/气缸报警")]
        [DescriptionEn("ErrID:-1066 Msg:Dust collector negative pressure/cylinder alarm")]
        Err_DustCollectorCheck_Alarm = -1066,
        /// <summary>
        /// 左治具夹紧气缸位置异常
        /// </summary>
        [Description("ErrID:-1067 左治具夹紧气缸位置异常")]
        [DescriptionEn("ErrID:-1067 Msg:Abnormal position of the clamping cylinder in the left fixture")]
        Err_FixLeftCylDNCheck_Alarm = -1067,
        /// <summary>
        /// 右治具夹紧气缸位置异常
        /// </summary>
        [Description("ErrID:-1068 右治具夹紧气缸位置异常")]
        [DescriptionEn("ErrID:-1068 Msg:Abnormal position of the clamping cylinder in the right fixture")]
        Err_FixRightCylDNCheck_Alarm = -1068,


        /// <summary>
        /// 集尘转接气缸左打开到位异常
        /// </summary>
        [Description("ErrID:-1069 集尘转接气缸左打开到位异常")]
        [DescriptionEn("ErrID:-1069 Msg:Abnormal left opening of the dust collection transfer cylinder")]
        Err_DustCollectorOpen_Left_Alarm = -1069,
        /// <summary>
        /// 集尘转接气缸右打开到位异常
        /// </summary>
        [Description("ErrID:-1070 集尘转接气缸右打开到位异常")]
        [DescriptionEn("ErrID:-1070 Msg:Abnormal right opening of the dust collection transfer cylinder")]
        Err_DustCollectorOpen_Right_Alarm = -1070,

        /// <summary>
        /// 前电箱安全门被打开   
        /// </summary>
        [Description("ErrID:-1071 前电箱安全门被打开")]
        [DescriptionEn("ErrID:-1071 Msg:The safety door of the front electrical cabinet was opened")]
        Err_SafeDoor6 = -1071,

        /// <summary>
        /// 移载夹爪轴报警
        /// </summary>
        [Description("ErrID:-1072 移载夹爪轴报警")]
        [DescriptionEn("ErrID:-1072 Msg:CJ-axis relocation alarm")]
        Err_iAxisCJ_Alarm = -1072,

        /// <summary>
        /// 废料拉带轴报警
        /// </summary>
        [Description("ErrID:-1073 废料拉带轴报警")]
        [DescriptionEn("ErrID:-1073 Msg:WX-axis relocation alarm")]
        Err_iAxisWX_Alarm = -1073,

        /// <summary>
        /// 集尘转接气缸左打开到位异常
        /// </summary>
        [Description("ErrID:-1074 上吸尘转接气缸左打开到位异常")]
        [DescriptionEn("ErrID:-1074 Msg:Abnormal left opening of the up dust collection transfer cylinder")]
        Err_Up_DustCollectorOpen_Left_Alarm = -1074,
        /// <summary>
        /// 集尘转接气缸右打开到位异常
        /// </summary>
        [Description("ErrID:-1075 上吸尘转接气缸右打开到位异常")]
        [DescriptionEn("ErrID:-1075 Msg:Abnormal right opening of the up dust collection transfer cylinder")]
        Err_Up_DustCollectorOpen_Right_Alarm = -1075,


        /// <summary>
        /// 在线安全光栅被触碰 
        /// </summary>
        [Description("ErrID:-1076 在线安全光栅被触碰")]
        [DescriptionEn("ErrID:-1076 Msg:The online safety light curtain is triggered")]
        Err_OnLineGrating = -1076,

        #region 主轴相关报警
        /// <summary>
        /// 主轴通信方式打开异常
        /// </summary>
        [Description("ErrID:-3000 主轴通信方式打开异常")]
        [DescriptionEn("ErrID:-3000 Msg:Main spindle communication method activation error")]
        Spindle_Connect_Err = -3000,

        /// <summary>
        /// 主轴关闭失败,未接收到返回数据
        /// </summary>
        [Description("ErrID:-3001 主轴关闭失败,未接收到返回数据")]
        [DescriptionEn("ErrID:-3001 Msg:Main spindle shutdown failed; no return data received")]
        Spindle_Close_Receive_Err = -3001,

        /// <summary>
        /// 主轴关闭静电吹气失败
        /// </summary>
        [Description("ErrID:-3002 主轴关闭静电吹气失败")]
        [DescriptionEn("ErrID:-3002 Msg:Main spindle failed to shut off the electrostatic blowing process.")]
        Spindle_Close_Cool_Err = -3002,

        /// <summary>
        /// 主轴关闭失败,未接收到返回数据
        /// </summary>
        [Description("ErrID:-3003 主轴关闭失败,还原速度参数失败")]
        [DescriptionEn("ErrID:-3003 Msg:Main spindle shutdown failed. Restoration of speed parameters failed")]
        Spindle_Close_Speed_Err = -3003,

        /// <summary>
        /// 主轴获取速度,未接收到返回数据
        /// </summary>
        [Description("ErrID:-3004 主轴获取速度,未接收到返回数据")]
        [DescriptionEn("ErrID:-3004 Msg:The spindle failed to retrieve the speed; no response data was received.")]
        Spindle_GetSpeed_Receive_Err = -3004,

        /// <summary>
        /// 主轴获取速度,返回指令格式有误
        /// </summary>
        [Description("ErrID:-3005 主轴获取速度,返回指令格式有误")]
        [DescriptionEn("ErrID:-3005 Msg:The spindle acquisition speed has an incorrect return command format")]
        Spindle_GetSpeed_Receive_Err2 = -3005,

        /// <summary>
        /// 主轴启动静电吹气失败
        /// </summary>
        [Description("ErrID:-3006 主轴启动静电吹气失败")]
        [DescriptionEn("ErrID:-3006 Msg:Failed to initiate electrostatic blowing on the spindle.")]
        Spindle_Open_Cool_Err = -3006,

        /// <summary>
        /// 主轴启动失败，未接收到指令反馈
        /// </summary>
        [Description("ErrID:-3007 主轴启动失败，未接收到指令反馈")]
        [DescriptionEn("ErrID:-3007 Msg:Main spindle startup failed; no command feedback received")]
        Spindle_Open_Receive_Err = -3007,

        /// <summary>
        /// 主轴启动失败，接收到的指令格式不正确
        /// </summary>
        [Description("ErrID:-3008 主轴启动失败，接收到的指令格式不正确")]
        [DescriptionEn("ErrID:-3008 Msg:Main spindle startup failed. The received command format is incorrect.")]
        Spindle_Open_Receive_Err1 = -3008,

        /// <summary>
        /// 主轴启动失败，设置运行速度失败
        /// </summary>
        [Description("ErrID:-3009 主轴启动失败，设置运行速度失败")]
        [DescriptionEn("ErrID:-3009 Msg:Main spindle startup failed. Setting the operating speed failed.")]
        Spindle_Open_SetSpeed_Err = -3009,

        /// <summary>
        /// 主轴复位失败，未接收到指令反馈
        /// </summary>
        [Description("ErrID:-3010 主轴复位失败，未接收到指令反馈")]
        [DescriptionEn("ErrID:-3010 Msg:Main spindle reset failed; no command feedback received")]
        Spindle_Reset_Receive_Err = -3010,

        /// <summary>
        /// 主轴复位失败，接收到的指令格式不正确
        /// </summary>
        [Description("ErrID:-3011 主轴复位失败，接收到的指令格式不正确")]
        [DescriptionEn("ErrID:-3011 Msg:Main spindle reset failed. The received command format is incorrect.")]
        Spindle_Reset_Receive_Err1 = -3011,

        /// <summary>
        /// 主轴复位失败，获取主轴报警状态异常
        /// </summary>
        [Description("ErrID:-3012 主轴复位失败，获取主轴报警状态异常")]
        [DescriptionEn("ErrID:-3012 Msg:Main spindle reset failed; abnormal alarm status detected for the main spindle")]
        Spindle_Reset_GetAlarm_Err = -3012,

        /// <summary>
        /// 主轴复位失败，停止主轴运行失败
        /// </summary>
        [Description("ErrID:-3013 主轴复位失败，停止主轴运行失败")]
        [DescriptionEn("ErrID:-3013 Msg:Main spindle reset failed; stopping main spindle operation failed")]
        Spindle_Reset_Stop_Err = -3013,

        /// <summary>
        /// 主轴速度设置有误，超出有效范围内
        /// </summary>
        [Description("ErrID:-3014 主轴速度设置有误，超出有效范围内")]
        [DescriptionEn("ErrID:-3014 Msg:The spindle speed is set incorrectly and exceeds the valid range")]
        Spindle_SetSpeed_Err = -3014,

        /// <summary>
        /// 主轴速度设置有误，未接收到指令反馈
        /// </summary>
        [Description("ErrID:-3015 主轴速度设置有误，未接收到指令反馈")]
        [DescriptionEn("ErrID:-3015 Msg:The spindle speed is set incorrectly; no command feedback was received.")]
        Spindle_SetSpeed_Receive_Err = -3015,

        /// <summary>
        /// 主轴速度设置有误，接收到的指令格式不正确
        /// </summary>
        [Description("ErrID:-3016 主轴速度设置有误，接收到的指令格式不正确")]
        [DescriptionEn("ErrID:-3016 Msg:The spindle speed is set incorrectly, and the received command format is invalid")]
        Spindle_SetSpeed_Receive_Err1 = -3016,

        /// <summary>
        /// 主轴停转检测失败，判定停转速度异常
        /// </summary>
        [Description("ErrID:-3017 主轴停转检测失败，判定停转速度异常")]
        [DescriptionEn("ErrID:-3017 Msg:Main spindle stop detection failed; abnormal stop speed detected")]
        Spindle_Rotate_Err = -3017,

        /// <summary>
        /// 主轴报警监听异常
        /// </summary>
        [Description("ErrID:-3018 主轴报警监听异常")]
        [DescriptionEn("ErrID:-3018 Msg:Abnormal monitoring of spindle alarm")]
        Spindle_Alarm_Err = -3018,

        /// <summary>
        /// 主轴转速检测失败，未接收到指令反馈
        /// </summary>
        [Description("ErrID:-3019 主轴转速检测失败，未接收到指令反馈")]
        [DescriptionEn("ErrID:-3019 Msg:Abnormal spindle alarm monitoring: Spindle speed detection failed; no command feedback received.")]
        Spindle_CheckSpeed_Receive_Err = -3019,

        /// <summary>
        /// 主轴转速检测失败，未接收到指令反馈
        /// </summary>
        [Description("ErrID:-3020 主轴转速检测失败，接收到的指令格式不正确")]
        [DescriptionEn("ErrID:-3020 Msg:Main spindle speed detection failed. The received command format is incorrect.")]
        Spindle_CheckSpeed_Receive_Err1 = -3020,


        /// <summary>
        /// 主轴转速检测失败，获取当前速度异常
        /// </summary>
        [Description("ErrID:-3021 主轴转速检测失败，获取当前速度异常")]
        [DescriptionEn("ErrID:-3021 Msg:Main spindle speed detection failed; the current speed is abnormal")]
        Spindle_CheckSpeed_GetSpeed_Err = -3021,

        /// <summary>
        /// 主轴转速检测失败，超出指定等待转速到达时间
        /// </summary>
        [Description("ErrID:-3022 主轴转速检测失败，超出指定等待转速到达时间")]
        [DescriptionEn("ErrID:-3022 Msg:Main spindle speed detection failed due to exceeding the specified waiting speed arrival time")]
        Spindle_CheckSpeed_TimeOut_Err = -3022,


        /// <summary>
        /// 主轴切换运行速度异常
        /// </summary>
        [Description("ErrID:-3023 主轴切换运行速度异常")]
        [DescriptionEn("ErrID:-3023 Msg:Abnormal spindle switching speed during operation")]
        Spindle_SwitchIdle_Run_Err = -3023,

        /// <summary>
        /// 主轴切换怠速异常
        /// </summary>
        [Description("ErrID:-3024 主轴切换怠速异常")]
        [DescriptionEn("ErrID:-3024 Msg:Abnormal idle during spindle switching")]
        Spindle_SwitchIdle_Idle_Err = -3024,
        /// <summary>
        /// 锯片主轴停转检测失败，判定停转速度异常
        /// </summary>
        [Description("ErrID:-3025 锯片主轴停转检测失败，判定停转速度异常")]
        [DescriptionEn("ErrID:-3025 Msg:Saw blade spindle stop detection failed; abnormal stop speed detected")]
        Saw_Rotate_Err = -3025,
        /// <summary>
        /// 锯片主轴报警监听异常
        /// </summary>
        [Description("ErrID:-3026 锯片主轴报警监听异常")]
        [DescriptionEn("ErrID:-3026 Msg:Abnormal alarm monitoring on the saw blade spindle")]
        Saw_Alarm_Err = -3026,

        /// <summary>
        /// 锯片主轴转动检测   
        /// </summary>
        [Description("ErrID:-3027 锯片主轴转动检测")]
        [DescriptionEn("ErrID:-3027 Msg")]
        Sig_Saw_Turn = -3027,
        /// <summary>
        /// 锯片主轴转动检测   
        /// </summary>
        [Description("ErrID:-3028 锯片主轴转速无法到达指定速度")]
        [DescriptionEn("ErrID:-3028 Msg:Detection of the rotation of the saw blade spindle")]
        Sig_Saw_SpeedCheck = -3028,
        #endregion

        [Description("ErrID:1000 运动模块返回错误偏移")]
        [DescriptionEn("ErrID:1000 Msg:Motion module returns error offset")]
        ERR_MOTION_OFFSET = 1000,
        [Description("ErrID:1002 无运动缓冲")]
        [DescriptionEn("ErrID:1002 Msg:No motion buffer")]
        ERR_MOTION_BUFFERING = 1002,

        [Description("ErrID:1004 从轴运动中")]
        [DescriptionEn("ErrID:1004 Msg:During axial motion")]
        ERR_FROM_AXIS_MOTION = 1004,
        [Description("ErrID:1005 不支持得运动功能")]
        [DescriptionEn("ErrID:1005 Msg:This exercise function is not supported.")]
        ERR_UNSUPPORTED_SPORTS = 1005,
        [Description("ErrID:1006 圆弧位置错误")]
        [DescriptionEn("ErrID:1006 Msg:Arc position is incorrect")]
        ERR_ARC = 1006,
        [Description("ErrID:1007 椭圆AB参数错误")]
        [DescriptionEn("ErrID:1007 Msg:Elliptical AB parameter error")]
        ERR_ELLIPTICAL_AB = 1007,

        [Description("ErrID:1009 运动中，无法操作")]
        [DescriptionEn("ErrID:1009 Msg:Cannot operate during movement")]
        ERR_UNABLE_OPERATE = 1009,
        [Description("ErrID:1010 暂停等重复操作")]
        [DescriptionEn("ErrID:1010 Msg:Pause or repeat operations")]
        ERR_PAUSE_REPEAT = 1010,
        [Description("ErrID:1011 IDLE无法做暂停等操作")]
        [DescriptionEn("ErrID:1011 Msg:IDLE cannot perform operations such as pausing.")]
        ERR_IDLE = 1011,
        [Description("ErrID:1012 当前运动不支持暂停")]
        [DescriptionEn("ErrID:1012 Msg:The current exercise does not support pausing")]
        ERR_NOT_SUPPORT_PAUSE = 1012,
        [Description("ErrID:1013 找不到暂停点")]
        [DescriptionEn("ErrID:1013 Msg:No pause point found")]
        ERR_FIND_PAUSE_POINT = 1013,
        [Description("ErrID:1014 TYPE不支持")]
        [DescriptionEn("ErrID:1014 Msg:ATYPE nonsupport")]
        ERR_ATYPE = 1014,
        [Description("ErrID:1015 ZCAN得ATYPE冲突")]
        [DescriptionEn("ErrID:1015 Msg:ZCAN Type Conflict")]
        ERR_ZCAN_ATYPE = 1015,

        [Description("ErrID:20010控制卡连接失败")]
        [DescriptionEn("ErrID:20010 Msg:Control card connection failed")]
        ERR_NOCONNN = 20010,

        [Description("ErrID:30001 无应答")]
        [DescriptionEn("ErrID:30001 Msg:")]
        ERR_NOACK = 30001,
        [Description("ErrID:30002 应答错误")]
        [DescriptionEn("ErrID:30002 Msg:no-reply")]
        ERR_ACKERROR = 30002,
        [Description("ErrID:30003 参数错误")]
        [DescriptionEn("ErrID:30003 Msg:parameter error")]
        ERR_AUX_NOTSUPPORT = 30003,
        [Description("ErrID:30004 不支持")]
        [DescriptionEn("ErrID:30004 Msg:nonsupport")]
        ERR_AUX_FILE_ERROR = 30004,
        [Description("ErrID:30005 参数错误")]
        [DescriptionEn("ErrID:30005 Msg:parameter error")]
        ERR_AUX_OS_ERR = 30005,

        [Description("ErrID:-30006 平台Y1轴回零失败")]
        [DescriptionEn("ErrID:-30006 Msg:Failed to reset the Y1-axis to zero")]
        Err_PlatTask_Y1_Failed = -30006,

        [Description("ErrID:-30007 平台Y2轴回零失败")]
        [DescriptionEn("ErrID:-30007 Msg:Failed to reset the Y2-axis to zero")]
        Err_PlatTask_Y2_Failed = -30007,

        /// <summary>
        /// 安全门右前门被打开
        /// </summary>
        [Description("ErrID:-30008 安全门右前门被打开")]
        [DescriptionEn("ErrID:-30008 Msg:The right front door of the safety door is open")]
        Err_SafeDoor7 = -30008,

        /// <summary>
        /// 正面急停(右)
        /// </summary>
        [Description("ErrID:-30009正面急停(右)被按下，请先解除急停按钮并复位系统！")]
        [DescriptionEn("ErrID:-30009 Msg:The emergency stop button on the right front is pressed. Unpress it and reset the system first.")]
        Err_Ermg_Front2 = -30009,

        /// <summary>
        /// 背面急停(右)
        /// </summary>
        [Description("ErrID:-30010背面急停(右)被按下，请先解除急停按钮并复位系统！")]
        [DescriptionEn("ErrID:-30010 Msg:The emergency stop button on the right back is pressed. Unpress it and reset the system first.")]
        Err_Ermg_Back2 = -30010,
 [Description("ErrID:-30011 换刀时mark点查找失败")]
        [DescriptionEn("ErrID:-30011 Msg:Mark point search failed when change knife")]
        Err_KniftChange_FIND_MARK_FAIL = -30011, /// <summary>
        /// 泄压打开检测异常
        /// </summary>
        [Description("ErrID:-40000 泄压打开检测异常！")]
        [DescriptionEn("ErrID:-40000 Msg:Abnormal Pressure Open Inspection")]
        Err_Pressure_Open_Inspection = -40000,

        /// <summary>
        /// 泄压关闭检测异常
        /// </summary>
        [Description("ErrID:-40001 泄压关闭检测异常！")]
        [DescriptionEn("ErrID:-40001 Msg:Abnormal Pressure Close Inspection")]
        Err_Pressure_Close_Inspection = -40001,    }
}
