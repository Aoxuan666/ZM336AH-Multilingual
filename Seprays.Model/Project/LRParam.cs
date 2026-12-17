using HalconDotNet;
using Seprays.Apparatus.Model;
using Seprays.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using Seprays.EdgeFound;
using EdgeAlignInspect;
using Seprays.Model.CutVision;
using QrCodeReader;
using Seprays.MarkVision;
namespace Seprays.Model
{
    [Serializable]
    public class LRParam
    {
        //是否在移栽界面保存过一次移栽档案
        public bool haveSaved = false;

        public int KeySt = -1;
        public int BtSt = -1;
        public PointF[] BaseMarkPoint1 = new PointF[16];
        public Bitmap[] ImageMark1 = new Bitmap[16];
        public HObject[] Ho_ImageMark1 = new HObject[16];
        public double Score1;
        public bool BaseMarkPoint1St = false;
        public MyRect[] BaseMarkRect1 = new MyRect[16];
        public PointF[] BaseMarkPoint2 = new PointF[16];
        public Bitmap[] ImageMark2 = new Bitmap[16];
        public HObject[] Ho_ImageMark2 = new HObject[16];
        public double Score2;
        public bool BaseMarkPoint2St = false;
        public MyRect[] BaseMarkRect2 = new MyRect[16];
        public PointF CurMarkPoint1 = new PointF();
        public bool CurMarkPoint1St = false;
        public PointF CurMarkPoint2 = new PointF();
        public bool CurMarkPoint2St = false;
        public MyRect FoolMarkRect = new MyRect();
        /// <summary>
        ///20260525 板边定位
        /// </summary>
        public PositionOnBoardPar[] postitionBoardMark1 = new PositionOnBoardPar[16];
        public PositionOnBoardPar[] postitionBoardMark2 = new PositionOnBoardPar[16];

        /// <summary>
        /// 条码上传方式
        /// </summary>
        public BarCodeUpType barCodeUp;

        /// <summary>
        /// 防呆mark得分
        /// </summary>
        public double Score3;

        /// <summary>
        /// 防呆Mark点坐标
        /// </summary>
        public PointF FoolProofPoint = new PointF();

        public PointF CurMarkPoint3 = new PointF();
        public bool CurMarkPoint3St = false;   

        /// <summary>
        /// 防呆mark点模型
        /// </summary>
        public Bitmap FoolProofImageMark = null;

        public HObject Ho_FoolProofImageMark = null;
        public int FoolMinScore = 0;
        public int MinScore = 0;
        public float CameraFocalDistance = 0;
        /// <summary>
        /// 工作高度
        /// </summary>
        public float WorkingHeight = 0;
        /// <summary>
        /// 工作高度(一体机时使用)
        /// </summary>
        public float WorkingHeight2 = 0;
        /// <summary>
        /// 铣刀直径
        /// </summary>
        public float CutterDiameter = 1;

        /// <summary>
        /// 板厚
        /// </summary>
        public float PcbThickness = 2;
        public bool SimulatedSpeed1;
        public bool SimulatedSpeed2;
        public bool SimulatedSpeed3;
        public float SimulatedSpeed;
        public float SimulatedStopTime;

        public PointF StartScanPoint = new PointF();
        public PointF EndScanPoint = new PointF();

        public Bitmap ho_ImageScan = null;
        public int ns;
        public int nx;
        public int ny;

        /// <summary>
        /// 相机对位亮度
        /// </summary>
        public long LightFunction3;
        /// <summary>
        /// 相机程式亮度
        /// </summary>
        public long LightFunction4;
        /// <summary>
        /// 相机模拟亮度
        /// </summary>
        public long LightFunction5;
        /// <summary>
        /// 相机作业高度亮度
        /// </summary>
        public long LightFunction6;
        /// <summary>
        /// 相机中心校正亮度
        /// </summary>
        public long LightFunction7;
        /// <summary>
        /// 相机参数设置-软体设定-解析度计算亮度
        /// </summary>
        public long LightResolutionCompute;
        /// <summary>
        /// 相机参数设置-软体设定-设定样式亮度
        /// </summary>
        public long LightBasicMarkStyleAcquisition;
        /// <summary>
        /// 相机相机参数设置-软体设定-标靶设定亮度
        /// </summary>
        public long LightTargetSet;
        /// <summary>
        /// 移栽相机的曝光设置
        /// </summary>
        public long LightFunctionCarr;

        //public bool VisionParaPosition = false;
        /// <summary>
        /// 慢下刀
        /// </summary>
        public bool PlungeCutCheck;
        /// <summary>
        /// 缓收刀
        /// </summary>
        public bool BackCutCheck;

        /// <summary>
        /// 切割起始笔画
        /// </summary>
        public int CutAmountStart;
        /// <summary>
        /// 切割终止笔画
        /// </summary>
        public int CutAmountEnd;
        /// <summary>
        /// 切割全部
        /// </summary>
        public bool CutAmountAll;
        /// <summary>
        /// 指定切割笔画
        /// </summary>
        public bool CutAmountAppoint;


        /// <summary>
        /// 修改指定笔数起始
        /// </summary>
        public int ShiftingStart;
        /// <summary>
        ///  修改指定笔数终止
        /// </summary>
        public int ShiftingEnd;
        /// <summary>
        /// 修改全选
        /// </summary>
        public bool ShiftingAll;
        /// <summary>
        /// 指定笔数
        /// </summary>
        public bool ShiftingAppoint;

        /// <summary>
        /// 工件数
        /// </summary>
        public int Workpiece;

        /// <summary>
        /// 多mark点
        /// </summary>
        public bool MuchMark;

        public long BatchYield;
        public long AverageWorkHours;
        public long PieceTime;
        public long CumulativeProduction;

        public DataTable appointDt = new DataTable();
        public DataTable sappointDt = new DataTable();
        //[NonSerialized]
        public DataTable dt = new DataTable();

        /// <summary>
        /// 吸板减速距离
        /// </summary>
        public float PcbDownDecPos;

        /// <summary>
        /// 吸板减速速度
        /// </summary>
        public float PcbDownDecSpeed;

        /// <summary>
        /// 吸板减速距离
        /// </summary>
        public float PcbUpDecPos;

        /// <summary>
        /// 吸板减速速度
        /// </summary>
        public float PcbUpDecSpeed;

        /// <summary>
        /// 破真空时长
        /// </summary>
        public int VacuumTime;

        /// <summary>
        /// 入料拉带速度
        /// </summary>
        public float PcbSpeed;

        /// <summary>
        /// 入料拉带慢行速度
        /// </summary>
        public float SlowSpeed;

        /// <summary>
        /// 减速时间
        /// </summary>
        public float DecTime;

        /// <summary>
        /// 慢行时间
        /// </summary>
        public float SlowTime;

        /// <summary>
        /// 基板宽度
        /// </summary>
        public float PCBWidth;
        /// <summary>
        /// 靠板距离
        /// </summary>
        public float LeanAgainstDst;
        /// <summary>
        /// 出板宽度
        /// </summary>
        public float OutPCBWidth;

        /// <summary>
        /// 废料笔数
        /// </summary>
        public int WasteNum;

        /// <summary>
        /// 出料真空组数
        /// </summary>
        public int OutVacuumNum;

        /// <summary>
        /// 入料真空组数
        /// </summary>
        public int InVacuumNum;

        /// <summary>
        /// 出料翻转笔数
        /// </summary>
        public int OutTurnOverNum;

        /// <summary>
        /// 废料满料数
        /// </summary>
        public int WasteFullNum;

        /// <summary>
        /// 真空复吸一次
        /// </summary>
        public bool RepeatOnce = false;
        /// <summary>
        /// 摆盘Z轴上升高度
        /// </summary>
        public float PcbOutPos;

        /// <summary>
        /// 摆满盘功能
        /// </summary>
        public bool Plateful;

        /// <summary>
        /// 出货优先
        /// </summary>
        public bool OutFirst;

        /// <summary>
        /// 移栽Y轴安全位 为了避免撞到安全门
        /// </summary>
        public float SafePosMY;

        /// <summary>
        /// 安全位置
        /// </summary>
        public CoordSystem SafePos;

        /// <summary>
        /// 入料点位置
        /// </summary>
        public CoordSystem PosIn;

        /// <summary>
        /// 中转台位置
        /// </summary>
        public CoordSystem TransportPos;
        /// <summary>
        /// 左平台置料
        /// </summary>
        public List<CoordSystem> LeftPlaInPos = new List<CoordSystem>();
        /// <summary>
        /// 右平台置料
        /// </summary>
        public List<CoordSystem> RightPlaInPos = new List<CoordSystem>();
        /// <summary>
        /// 左平台取料
        /// </summary>
        public List<CoordSystem> LeftPlaOutPos = new List<CoordSystem>();
        /// <summary>
        /// 右平台取料
        /// </summary>
        public List<CoordSystem> RightPlaOutPos = new List<CoordSystem>();

        /// <summary>
        /// 丢废料位
        /// </summary>
        public CoordSystem LeftDropPos;
        /// <summary>
        /// 右丢料位
        /// </summary>
        public CoordSystem RightDropPos;
        /// <summary>
        /// NG料位
        /// </summary>
        public List<CoordSystem> NGPos = new List<CoordSystem>();
        /// <summary>
        /// 出料 等待位
        /// </summary>
        public CoordSystem StandbyPos;

        /// <summary>
        /// 左出料位  ok料位
        /// </summary>
        public List<CoordSystem> LeftOutPos = new List<CoordSystem>();

        /// <summary>
        /// 右出料位
        /// </summary>
        public List<CoordSystem> RightOutPos = new List<CoordSystem>();
        /// <summary>
        /// 扫码枪点位列表
        /// </summary>
        public List<ScanPointModel> ScanPointList = new List<ScanPointModel>();
        /// <summary>
        /// 测高点列表
        /// </summary> 
        public List<MeaHeightPointModel> MeaHeightPointList = new List<MeaHeightPointModel>();

        /// <summary>
        /// 压板测高点列表
        /// </summary>
        public List<MeaHeightPointModel> PlatHeightPointList = new List<MeaHeightPointModel>();

        /// <summary>
        /// 产品有无测高点列表
        /// </summary>
        public List<MeaHeightPointModel> ExistHeightPointList = new List<MeaHeightPointModel>();

        /// <summary>
        /// 使用压板测高
        /// </summary>
        public bool UserPlateAlt =false;

        /// <summary>
        /// 使用产品有无检测测高
        /// </summary>
        public bool UserExistAlt = false;

        /// <summary>
        /// 防呆对位
        /// </summary>
        public bool FoolProofParaPosition = false;

        /// <summary>
        /// 使用基板镭射测高
        /// </summary>
        public bool EnableAltimetry = false;
        /// <summary>
        /// 启用扫码功能
        /// </summary>
        public bool EnableScan = false;
        /// <summary>
        /// 启用轨道扫描枪
        /// </summary>
        public bool EnableTrackScan = false;
        /// <summary>
        /// mark类型
        /// </summary>
        public  MarkSearchType markType;
        /// <summary>
        /// 限定区域
        /// </summary>
        public  int RestrictedArea = 200;
        /// <summary>
        /// 自动阈值
        /// </summary>
        public  bool AutomaticThreshold { get; set; }
        /// <summary>
        /// 边缘阈值
        /// </summary>
        public  double EdgeThreshold { get; set; } = 0;
        /// <summary>
        /// 模板滤波
        /// </summary>
        public  int TemplateFiltering { get; set; } = 0;
        /// <summary>
        /// 匹配滤波
        /// </summary>
        public  int MatchedFilter { get; set; } = 0;
        /// <summary>
        /// 匹配个数
        /// </summary>
        public  int Number { get; set; } = 0;

        /// <summary>
        /// mark点查找区域
        /// </summary>
        public  MyRect[] SearchRectangle1 = new MyRect[16];
        /// <summary>
        /// 圆形mark点半径
        /// </summary>
        public float[] CircleRadius1= new float[16];


        /// <summary>
        /// mark点查找区域
        /// </summary>
        public MyRect[] SearchRectangle2 = new MyRect[16];
        /// <summary>
        /// 圆形mark点半径
        /// </summary>
        public float[] CircleRadius2 = new float[16];

        /// <summary>
        /// 防呆mark点查找区域
        /// </summary>
        public MyRect SearchRectangle3 = new MyRect();
        /// <summary>
        /// 防呆mark 圆半径
        /// </summary>
        public float CircleRadius3 = 0;

        /// <summary>
        /// 检测参数-新
        /// </summary>
        public Dictionary<string, EdgeInspectJob> NewVisionCut = new Dictionary<string, EdgeInspectJob>();

        /// <summary>
        /// 检测参数-当前方式已取消
        /// </summary>
        public Dictionary<string, EdgeMetrologyJob> VisionCut = new Dictionary<string, EdgeMetrologyJob>();
        public float MobileCameraFocalDistance = 0;
        //20260814
        /// <summary>
        /// Mark点
        /// </summary>
        public MarkLocateJob[] VisionMarkJobMark1 = new MarkLocateJob[16];
        public MarkLocateJob[] VisionMarkJobMark2 = new MarkLocateJob[16];

        //20260525
        /// <summary>
        /// 寻边补偿
        /// </summary>
        public Dictionary<string, EdgeSearchPar> SearchForOffsetStart = new Dictionary<string, EdgeSearchPar>();
        public Dictionary<string, EdgeSearchPar> SearchForOffsetSecond = new Dictionary<string, EdgeSearchPar>();
        public Dictionary<string, EdgeSearchPar> SearchForOffsetEnd = new Dictionary<string, EdgeSearchPar>();
        public float edgeOffsetMax = 0.1F;
        public float clampPosTranCJ = 0.0F;   //夹爪轴夹紧
        public float loosenPosTranCJ = 0.0F;   //夹爪轴松开

        public List<CarrVisionChkPar> CarrVisionChkPosList = new List<CarrVisionChkPar>();
        public bool UserCarrVisionChk = false;
        public int chkRow = 1;
        public int chkCol = 1;
        public float chkRowDist = 0.1f;
        public float chkColDist = 0.1f;
        //是否丢NG盒
        public bool CarrVisionNgGoNgBox = false;
        public int CarrNgBoxCapa = 3;
        //CCD扫码
        public QrCodeJob QrCodeJob = new QrCodeJob();

        public LRParam()
        {
            InitDataTable();
            InitAppointDataTable();
            InitShiftingAppointDataTable();
            markType = MarkSearchType.Template_Circle;
        }

        public void InitMark()
        {
            for (int i = 0; i < 16; i++)
            {
                BaseMarkPoint1[i] = new PointF();
                BaseMarkPoint2[i] = new PointF();
                BaseMarkRect1[i] = new MyRect();
                BaseMarkRect2[i] = new MyRect();
           
            }
        }

        public void InitDataTable()
        {
            dt.Columns.Add("ID", typeof(string));//编号
            dt.Columns.Add("GATEGORY", typeof(string));//类别
            dt.Columns.Add("PATTERN", typeof(string));//模式
            dt.Columns.Add("STARTX", typeof(string));//起始点X
            dt.Columns.Add("STARTY", typeof(string));//起始点Y
            dt.Columns.Add("SECONDX", typeof(string));//第二点X
            dt.Columns.Add("SECONDY", typeof(string));//第二点Y
            dt.Columns.Add("ENDX", typeof(string));//终止点X
            dt.Columns.Add("ENDY", typeof(string));//终止点Y
            dt.Columns.Add("SPEED", typeof(string));//速度
            dt.Columns.Add("GRIFFE", typeof(string));//提刀
            dt.Columns.Add("TYPE", typeof(int));//切割笔画类型
            dt.Columns.Add("ANGLE", typeof(int));//切割角度
            dt.Columns.Add("CUTTER", typeof(int));//刀具模式 0代表 铣刀 1代表锯片
            dt.Columns.Add("VisionID", typeof(string ));//检测ID
            dt.Columns.Add("CutTurn", typeof(bool));//是否跳过切割
            dt.Columns.Add("VisionTurn", typeof(bool));//是否跳过检测
            dt.Columns.Add("EdgeOffset", typeof(bool));//是否切割补充
        }

        public void InitAppointDataTable()
        {
            appointDt.Columns.Add("ID", typeof(string));
            appointDt.Columns.Add("GATEGORY", typeof(string));
            appointDt.Columns.Add("APPOINT", typeof(bool));
            appointDt.Columns.Add("TYPE", typeof(int));
        }

        public void InitShiftingAppointDataTable()
        {
            sappointDt.Columns.Add("ID", typeof(string));
            sappointDt.Columns.Add("GATEGORY", typeof(string));
            sappointDt.Columns.Add("APPOINT", typeof(bool));
            sappointDt.Columns.Add("TYPE", typeof(int));
        }
    }
}
