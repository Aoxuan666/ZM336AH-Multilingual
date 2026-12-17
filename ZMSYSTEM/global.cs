using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Seprays.Apparatus;
using Seprays.Apparatus.Scan;
using Seprays.Camera;
using Seprays.Core;
using Seprays.Cutting;
using Seprays.Model;
using Seprays.Motion;
using Seprays.Motion.Interface;
using Seprays.Palletize;
using Seprays.Platform;
using Seprays.Store.Interface;
using Seprays.Vision;
using Seprays.Vision.Interface;
using ZMSYSTEM.Machine;
using Seprays.Cutting.Interface;
using Seprays.Cutting.Spindle;
using Seprays.MES.Interface;
using Seprays.MES;
using Seprays.MES.Model;
using Seprays.Model.IOManage;
using Seprays.Model.Enum;
using System.Drawing;
using Seprays.VisionCut;
using Seprays.Core.ThreadManage;
using Seprays.Model.Enum.Laser;
using Seprays.WindSpeedInst;
using Seprays.Monitor.spindle;
using EdgeAlignInspect;
using QrCodeReader;
using ZMSYSTEM.MES;
using Seprays.MES.Model.MachineStateControl;

namespace ZMSYSTEM
{
    public class global
    {

        /// <summary>
        /// 上次上传机器状态时间
        /// </summary>
        public static DateTime lastUploadMachineStatusTime = DateTime.Now;
        /// <summary>
        /// 上传机器状态间隔(秒)
        /// </summary>
        public static int uploadMachineStatusInterval = 0;
        /// <summary>
        /// 当前语言序号 0：中文 1：英文
        /// </summary>
        public static int IndexLanguage = 0;
        /// <summary>
        ///是否已进入开始程序了，解决异步启动按钮重复进入问题
        /// </summary>
        public static bool IsStarted = false;
        /// <summary>
        ///是否按下启动键
        /// </summary>
        public static bool IsBtnStart = false;

        /// <summary>
        ///手动换刀过程中禁用机台硬件按钮
        /// </summary>
        public static bool IsBtnEnable = false;

        /// <summary>
        /// 异常标志
        /// </summary>
        public static bool Exception = false;
        /// <summary>
        /// 运行标志
        /// </summary>
        public static bool RunFlag = false;
        /// <summary>
        /// 系统报警停止
        /// </summary>
        public static bool SysArmStop = false;
        /// <summary>
        /// 是否停止中
        /// </summary>
        public static bool isStoping = false;
        /// <summary>
        /// 强制停止
        /// </summary>
        public static bool ForcedStop = false;
        /// <summary>
        /// 是否是在线机
        /// </summary>
        public static bool IsOnLine = false;

        /// <summary>
        /// 是否是双平台
        /// </summary>
        public static bool IsDoublePlat = false;

        /// <summary>
        /// 是否是双主轴
        /// </summary>
        public static bool IsDoubleSpindles = false;

        /// <summary>
        /// 是否复位中
        /// </summary>
        public static bool IsHome = false;

        /// <summary>
        /// 复位成功
        /// </summary>
        public static bool HomeSuccess = false;
        /// <summary>
        /// 是否复位失败
        /// </summary>
        public static bool StopHome = false;
        
     /// <summary>
        /// 是否换刀中
        /// </summary>
        public static bool IsChangeing = false;
        /// <summary>

        /// <summary>
        /// 是否换刀
        /// </summary>
        public static bool Change = false;
        /// <summary>
        /// 是否开始运行
        /// </summary>
        public static bool IsStart = false;
        /// <summary>
        /// 是否暂停
        /// </summary>
        public static bool IsPause = false;

        /// <summary>
        /// 左切割异常
        /// </summary>
        public static bool LeftCutFail = false;

        /// <summary>
        /// 右切割异常
        /// </summary>
        public static bool RightCutFail = false;

        /// <summary>
        /// 异常后安全门打开操作
        /// </summary>
        public static bool SafeDoorOpend = false ;

        /// <summary>
        /// 授权类型
        /// </summary>
        public static int Type = 11;
        /// <summary>
        /// 授权时间
        /// </summary>
        public static string Date = string.Empty;

        /// <summary>
        /// 是否急停
        /// </summary>
        public static bool IsEmerg = false;

        /// <summary>
        /// 左切割初始化完成
        /// </summary>
        public static bool LeftCutInit = false;
        /// <summary>
        /// 右切割初始化完成
        /// </summary>
        public static bool RightCutInit = false;

        /// <summary>
        /// 设备型号
        /// </summary>
        public static DevicesType Devices = DevicesType.ZM360AT;

        /// <summary>
        /// 移载模块
        /// </summary>
        public static IPalletize palletize = PalletizeFactory.CreateInstance(Devices);

        /// <summary>
        /// 左平台
        /// </summary>
        public static IPlatform LPlat;

        /// <summary>
        /// 右平台
        /// </summary>
        public static IPlatform RPlat;

        /// <summary>
        /// 当前平台
        /// </summary>
        public static IPlatform CurrPlat;

        /// <summary>
        /// 左切割
        /// </summary>
        public static ICut LCut;

        /// <summary>
        /// 右切割
        /// </summary>
        public static ICut RCut;
        /// <summary>
        /// 授权类型
        /// </summary>
        public static int tepy;
        

        /// <summary>
        /// 当前切割对象
        /// </summary>
        public static ICut CurrCut;

        /// <summary>
        /// 设备io
        /// </summary>
        public static SystemIO systemIO = null;

        /// <summary>
        /// 相机初始化
        /// </summary>
        public static bool Camera_Ret = false;

        /// <summary>
        /// 日志
        /// </summary>
        public static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        /// <summary>
        /// PLC轴参数
        /// </summary>
        public static Dictionary<int, Seprays.Motion.AxisParameter> PLCAxisParamList = new Dictionary<int, Seprays.Motion.AxisParameter>();

        /// <summary>
        /// 控制卡轴参数
        /// </summary>
        public static Dictionary<int, Seprays.Motion.AxisParameter> SystemAxisParamList;

        /// <summary>
        /// 设备管理
        /// </summary>
        public static MachineManager Machine = new MachineManager();

        /// <summary>
        /// 设备系统档案
        /// </summary>
        public static SystemParam systemParameter;

        /// <summary>
        /// 左产品档案
        /// </summary>
        public static LRParam leftParameter = new LRParam();

        /// <summary>
        /// 右产品档案
        /// </summary>
        public static LRParam rightParameter = new LRParam();

        /// <summary>
        /// 用户管理
        /// </summary>
        public static UserAccount curUserAccount;

        /// <summary>
        /// PLC控制
        /// </summary>
        public static IZMSeries plc = AxisToolFactory.CreateInstance(MotionType.PLC);

        /// <summary>
        /// 轴卡控制
        /// </summary>
        public static IZMSeries motion = AxisToolFactory.CreateInstance(MotionType.ZM);

        /// <summary>
        /// 相机
        /// </summary>
        public static ICamera cameraOne = CamreaFactory.CreateCamrea(CamreaType.MVS);
        /// <summary>
        /// 相机2
        /// </summary>
        public static ICamera cameraTwo = CamreaFactory.CreateCamrea(CamreaType.MVS);

        /// <summary>
        /// 相机3
        /// </summary>
        public static ICamera cameraThree = CamreaFactory.CreateCamrea(CamreaType.MVS);
        
        /// <summary>
        /// 扫码枪
        /// </summary>
        public static IScanner scanner = ScannerFactory.CreateInstance(ScannerType.SmartMore);
        /// <summary>
        /// 扫码枪2
        /// </summary>
        public static IScanner scanner2 = ScannerFactory.CreateInstance(ScannerType.SmartMore);

        /// <summary>
        /// 数据管理
        /// </summary>
        public static IStore store = new StoreManage();
        /// <summary>
        /// 视觉库
        /// </summary>
        public static IVision vision = VisionFactory.CreateInstance(VisionType.Halcon);
        /// <summary>
        /// 切割检测库
        /// </summary>
        public static TemplateEdgeInspectSdk VisionCut = new TemplateEdgeInspectSdk();

        /// <summary>
        /// CCD扫码库
        /// </summary>
        public static QrCodeReaderSdk VisionCodeReader = new QrCodeReaderSdk();

        /// <summary>
        /// 激光测高读取类型
        /// </summary>
        public static LaserType Laser = LaserType.Motion_Card;

        #region MES相关
        /// <summary>
        /// MES服务
        /// </summary>
        public static IMes mes = null;
        /// <summary>
        /// 分板机当前机器数据(MES上传使用)
        /// </summary>
        public static GeneralSeparatorDataModel currentSeparatorMesData = new GeneralSeparatorDataModel();
        
        /// <summary>
        /// MES 后台上传调度器实例
        /// </summary>
        private static MesUploadScheduler _mesUploadScheduler;
        /// <summary>
        /// 程序启动时调用：恢复未上传队列、建立首段状态、启动后台上传
        /// </summary>
        public static void StartMesUpload()
        {
            int uploadInterval = global.systemParameter?.mesDataCollectionInterval ?? 0;
            int collectMinutes = 10;
            if (collectMinutes <= 0)
            {
                collectMinutes = 1;
            }

            // 配置参数
            StateDurationCollectorOptions collectorOptions = new StateDurationCollectorOptions
            {
                MachineId = "分板机",
                Period = TimeSpan.FromMinutes(collectMinutes > 0 ? collectMinutes : 1),

                // 上传被禁用时关闭采集，避免队列无限增长
                CollectEnabled = uploadInterval > 0,
                CumulativeOutputProvider = () => (int)(global.systemParameter?.CumulativeProduction ?? 0),
                PendingFilePath = null,   // 用默认路径
                MaxPendingCount = 500
            };
            // 初始化采集器
            StateDurationCollector.Initialize(collectorOptions);

            // 班次管理器。
            ShiftManager.Instance.Initialize(
                () => (int)(global.systemParameter?.CumulativeProduction ?? 0),
                () => (int)(global.systemParameter?.CumulativeProduction ?? 0),// 此处后续修改为OK产量
                () => (int)(0),// 此处后续修改为NG产量
                8);// 此处后续修改为单次班次小时数

            // 建立首段状态（同时建立周期累加的起点）
            global.Machine.SetMachineState(Seprays.Model.MachineState.IDEL);

            // 报警收集器订阅状态段
            AlarmEventCollector.Instance.Subscribe();

            // UPH 存储：初始化 + 订阅周期封存
            HourlyOutputStore.Instance.Initialize(null);
            HourlyOutputStore.Instance.Subscribe();

            // 建立首段状态
            global.Machine.SetMachineState(Seprays.Model.MachineState.IDEL);

            // 启动后台上传；周期 <= 0 时调度器内部直接返回
            _mesUploadScheduler = new MesUploadScheduler(uploadInterval);
            _mesUploadScheduler.Start();
        }

        /// <summary>
        /// 程序退出时调用：封存当前周期、停止上传循环
        /// </summary>
        public static void StopMesUpload()
        {
            // 先封存当前周期，避免最后一段数据丢失。
            StateDurationCollector.Instance.Flush(DateTime.Now, MesHelpFunc.StateTransition(Machine.currMachineState));

            if (_mesUploadScheduler != null)
            {
                _mesUploadScheduler.Stop();
                _mesUploadScheduler = null;
            }
        }

        #endregion

        public static PosType posType = PosType.FeedPointPos;

        public static bool Shot = false;
        /// <summary>
        /// 授权时间
        /// </summary>
        public static string  datetime = string.Empty;

        /// <summary>
        /// 相机视野大小LRParam
        /// </summary>
        public static int CameraView_Width = 960;
        /// <summary>
        /// 相机视野大小
        /// </summary>
        public static int CameraView_Height = 768;
        public static double CameraUIView_Width;
        public static double CameraUIView_Height;
        public static double MouseWidth;
        public static double MouseHeight;

        public static int LPINDEX = -1;
        public static int RPINDEX = -1;
        public static int LPCINDEX = 3;
        public static int RPCINDEX = 3;

        /// <summary>
        /// 检视界面区分索引
        /// </summary>
        public static int PlatformIndexP = 0;
        public static int CutterTotalNum = 12;

        // 标识当前页面，用于相机改变亮度时获取当前页面
        public static CurrentPage currentPage = CurrentPage.MainWindow;

        /// <summary>
        /// 当前刀具类型
        /// </summary>
        public static CutterType cutterType = CutterType.Milling;
        /// <summary>
        /// 左扫描条码
        /// </summary>
        public static List<string> LeftBarcode =new List<string>();

        /// <summary>
        /// 右扫描条码
        /// </summary>
        public static List<string> RightBarcode = new List<string>();
        /// <summary>
        /// 轨道扫描条码
        /// </summary>
        public static List<string> TrackBarcode = new List<string>();



        /// <summary>
        /// 左切割开始时间
        /// </summary>
        public static DateTime LeftCutTime = DateTime.Now;
        /// <summary>
        /// 右切割开始时间
        /// </summary>
        public static DateTime RightCutTime = DateTime.Now;
        /// <summary>
        /// 旋转相机视野
        /// </summary>
        public static bool IsRotateAngle = false;

        /// <summary>
        /// 手动校正mark事件
        /// </summary>
        public static AutoResetEvent ManualCalMarkEvent = new AutoResetEvent(false);
        /// <summary>
        /// 手动mark返回值
        /// </summary>
        public static bool ManualOK = false;

     

        /// <summary>
        /// 上游要料信号
        /// </summary>
        public static bool FeedAllow = false;

        /// <summary>
        /// 需要左直径检测
        /// </summary>
        public static bool LeftDiaMeasure;

        /// <summary>
        /// 需要右直径检测
        /// </summary>
        public static bool RightDiaMeasure;
        /// <summary>
        /// 左主轴控制
        /// </summary>
        public static  ISepraysSpindle LeftSpindle;
        /// <summary>
        /// 右主轴控制
        /// </summary>
        public static  ISepraysSpindle RightSpindle;

        /// <summary>
        /// 左锯片主轴控制
        /// </summary>
        public static ISepraysSpindle LeftSawSpindle;
        /// <summary>
        /// 右锯片主轴控制
        /// </summary>
        public static ISepraysSpindle RightSawSpindle;

        /// <summary>
        /// 左边查找mark点中
        /// </summary>
        public static bool LeftFindMark =false;

        /// <summary>
        /// 右边查找mark 点中
        /// </summary>
        public static bool RightFindMark = false;

        /// <summary>
        /// 设备参数设置
        /// </summary>
        public static DeviceManagement Management = new DeviceManagement();
        /// <summary>
        /// 当前界面mark 点坐标1
        /// </summary>
        public static  PointF CurMarkPoint1 = new PointF();
        /// <summary>
        /// 当前界面mark 点坐标2
        /// </summary>
        public static PointF CurMarkPoint2 = new PointF();

        /// <summary>
        /// 移栽模块类型
        /// </summary>
        public static PalletizeType PType = PalletizeType.None;

        /// <summary>
        /// 集尘机是否进入待机状态
        /// </summary>
        public static bool dustStandby = false;
        /// <summary>
        /// 相机画面拖拽
        /// </summary>
        public static bool CameraCanvasClick = false;
        /// <summary>
        /// 是否跳过主轴重启
        /// </summary>
        public static bool IsNotResetChief = false;
        /// <summary>
        /// 上下风速测试
        /// </summary>
        public static IWindInst UpWindTest = WindSpeedFactory.CreateInstance(InstrumentType.ModbusRTU);
        public static IWindInst DnWindTest = WindSpeedFactory.CreateInstance(InstrumentType.ModbusRTU);
        // /// 单双主轴测试
        public static ISpindleMonitor SpindleMonitor = SpindleMonitorFactory.CreateInstance(SpindleType.Sycotec4330);
        public static ISpindleMonitor SpindleMonitor2 = SpindleMonitorFactory.CreateInstance(SpindleType.Sycotec4330);

        /// <summary>
        /// 左激光测高重测
        /// </summary>
        public static bool LeftAltimetryRetry = false;
        /// <summary>
        /// 右激光测高重测
        /// </summary>
        public static bool RightAltimetryRetry = false;
        /// <summary>
        /// 左MARK重测
        /// </summary>
        public static bool LeftMarkRetryManual = false;
        /// <summary>
        /// 右MARK重测
        /// </summary>
        public static bool RightMarkRetryManual = false;
        /// <summary>
        /// 左置料检测重测(平台感应器)
        /// </summary>
        public static bool LeftMaterialDetector = false;
        /// <summary>
        /// 右置料检测重测(平台感应器)
        /// </summary>
        public static bool RightMaterialDetector = false;
        /// <summary>
        /// 当前出料平台
        ///</summary>
        public static int curOutputPlat = 0;
        #region 服务
        /// <summary>
        /// 老化服务
        /// </summary>
        public static TaskServiceManager AgingTask = new TaskServiceManager();
        /// <summary>
        /// 出料轨道、皮带任务
        /// </summary>
        public static TaskServiceManager DischargeTask = new TaskServiceManager();

        /// <summary>
        /// 入料轨道入料任务
        /// </summary>
        public static TaskServiceManager FeedTask = new TaskServiceManager();

        /// <summary>
        /// 换刀任务
        /// </summary>
        public static TaskServiceManager ChangeTask = new TaskServiceManager();

        /// <summary>
        /// 移载出料任务
        /// </summary>
        public static TaskServiceManager PalletizeDischargeTask = new TaskServiceManager();


        /// <summary>
        /// 入料任务
        /// </summary>
        public static TaskServiceManager PalletizeFeedTask = new TaskServiceManager();

        /// <summary>
        /// 主轴管理
        /// </summary>
        public static TaskServiceManager SpindlesTask = new TaskServiceManager();
        /// <summary>
        /// 左平台切割任务
        /// </summary>
        public static TaskServiceManager leftCroptask = new TaskServiceManager();
        /// <summary>
        /// 右平台切割任务
        /// </summary>
        public static TaskServiceManager rightCroptask = new TaskServiceManager();

        /// <summary>
        /// 下层轨道回流任务
        /// </summary>
        public static TaskServiceManager RefluxTask = new TaskServiceManager();
        /// <summary>
        /// 退出运行服务
        /// </summary>
        public static TaskServiceManager StopRunTask = new TaskServiceManager();

        /// <summary>
        /// 回零服务
        /// </summary>
        public static TaskServiceManager homeServer = new TaskServiceManager();
        #endregion
        public static void Init()
        {
            scanner = ScannerFactory.CreateInstance(systemParameter.ScanCodeType);
            if (global.IsDoubleSpindles)
            {
                scanner2 = ScannerFactory.CreateInstance(systemParameter.ScanCodeType);
               
            }
          

        }
    }


    public enum PosType
    {
        FeedPointPos,//入料点位置
        FeedTrackWidth,//入料轨道宽度
        FirstPlatMaterialPlacement,//第一台板置料
        FirstPlatGetMaterial,//第一台板取料
        SecondPlatMaterialPlacement,//第二台板置料
        SecondPlatGetMaterial,//第二台板取料
        SecondPlatWasteMaterial,//第二台板废料区
        OutputMaterial,//出料区位置
        FirstPlatWasteMaterial,//第一台板废料区
        OutputTrackWidth,//出料轨道宽度
        TransportPos,//中转台位置
    }

    public enum CurrentPage
    {
        MainWindow,
        AutomaticToolChangePage,
        CameraPage,
        CenterCorrectionPage,
        CutterFixturePage,
        HomePage,
        ParaPositionPage,
        ProgramPage,
        resolutionComputePage,
        SetBasicMarkStylePage,
        SimulatedPage,
        WorkingHeightPage,
        LaserWorkHeightSetPage,
    }
}
