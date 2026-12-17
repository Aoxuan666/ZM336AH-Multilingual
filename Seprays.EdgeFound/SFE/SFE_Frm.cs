using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using Language;
using Tools;
using ViewWindow.Model;

namespace Seprays.EdgeFound

{
    public enum Set_draw
    {
        margin = 0,
        fill = 1
    }
 
    public partial class SFE_Frm : Form
    {
        private bool IsFormShown { get;  set; } = false;
        private ToolTip toolTip1;
        private Timer dispTimer;
        private int dispItem=0;
        private HObject ho_img;//显示图片
        private Bitmap bmp_img;
        public bool bShowCircleTl = false;  //找圆工具是否启用
        private  HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple(), hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
        private HTuple hv_Direct = new HTuple();
        private string lastErrMsg = "";
      //  private List<FitLineTool>BoardEdge=new List<FitLineTool>();
        private FitLineTool ftline;
        private IntersectionLinesTool lininter;
        PositionOnBoardPar roiPar=new PositionOnBoardPar();
        PositionOnBoardProcess process = new PositionOnBoardProcess();
        private PositionOnBoardResult rst = new PositionOnBoardResult();
        public PositionOnBoardPar RoiPar
        {
            get { return roiPar; }
            set { roiPar = value; }
        }
        public PositionOnBoardResult RunResult
        {
            get { return rst; }
           
        }

        //PositionOnBoardProcess positionOnBoard = new PositionOnBoardProcess();
        private bool draw = false;//是否要绘制
        private int style = 0;//要绘制的类型0--直线，1圆，2，矩形，3，角度矩形，4，扇形FitCircleTool ftcircle;
        public List<ViewWindow.Model.ROI> regions;//roi集合
        #region  参数
        public HTuple Rulewidth
        { get; set; }
        public HTuple Ruleheiht
        { get; set; }
        public HTuple Rulenums
        { get; set; }

        public int Selcet
        { get; set; }
        public int Transition
        { get; set; }
        public HTuple Sigma
        { get; set; }
        public HTuple Threshold
        { get; set; }
        #endregion
       


        public SFE_Frm()
        {
            InitializeComponent();
            smartWindowsCtrl1.hWindowControl.MouseDown += HWindowControl_MouseDown;
            smartWindowsCtrl1.hWindowControl.MouseUp += Hwindow_MouseUp;
         
            smartWindowsCtrl1.DoubleClickHappen += smartWindowsCtrl1_DoubleClick;
            this.regions = new List<ViewWindow.Model.ROI>();
            dispTimer = new Timer();
            dispTimer.Interval = 300;
            dispTimer.Tick += new EventHandler(TimerEventProcessor);
             lininter = new IntersectionLinesTool();

            UpdateUI();
            Action onLangChanged = () =>
            {
                if (IsDisposed) return;
                if (InvokeRequired) BeginInvoke(new Action(UpdateUI));
                else UpdateUI();
            };
            EdgeFoundLang.LanguageChanged += onLangChanged;
            FormClosed += (s, e) => EdgeFoundLang.LanguageChanged -= onLangChanged;
        }
        private void TimerEventProcessor(Object myObject, EventArgs myEventArgs)
        {
            if (dispItem == 0) return;
            if (dispItem == 1) ftline.dispresult(this.smartWindowsCtrl1.getHWindowControl().HalconWindow);
            if (dispItem == 2) lininter.dispresult(this.smartWindowsCtrl1.getHWindowControl().HalconWindow);

        }
        private void Hwindow_MouseUp(object sender, MouseEventArgs e)//没有在里面写代码，写到down事件下了
        {
            // smartWindowsCtrl1.viewWindow.repaint();
            //HObject ho_Region1 = new HObject();
            //ho_Region1.Dispose();
         
            //int index;

            //List<HTuple> data;
            //ViewWindow.Model.ROI roi = smartWindowsCtrl1.viewWindow.smallestActiveROI(out data, out index);//可以获取最后一次选中或者编辑对象的数据
            //if (index < 0) return;
            //HTuple col1, col2, row1, row2;
            //col1 = data[1]; row1 = data[0]; col2 = data[3]; row2 = data[2];
            //HTuple hv_col1 = new HTuple();
            //hv_col1 = hv_col1.TupleConcat(col1, col1, col1 + 20);
            //HTuple hv_row1 = new HTuple();
            //hv_row1 = hv_row1.TupleConcat(row1, row1 + 20, row1 + 20);
         
           
            //HOperatorSet.GenRegionPolygonFilled(out ho_Region1, hv_row1, hv_col1);
            //smartWindowsCtrl1.DispObj(ho_Region1, "red", "fill");
            //window.SetColor("white");
            //window.SetDraw("fill");
            //window.DispObj(ho_Region1);
            //window.SetDraw("margin");



        }

        private void HWindowControl_MouseDown(object sender, MouseEventArgs e)
        {
            int index;

            List<HTuple> data;
            ViewWindow.Model.ROI roi = smartWindowsCtrl1.viewWindow.smallestActiveROI(out data, out index);//可以获取最后一次选中或者编辑对象的数据

            if (index > -1)
            {
                string name = roi.GetType().Name;//得到最后一次选中的对象名字
                //this.dgv_ROI.Rows[index].Cells[0].Selected = true;
                this.regions[index] = roi;//这里更新了数据---这句话非常重要
            }

            if (draw == false) return;
            smartWindowsCtrl1.hWindowControl.HalconWindow.GetMposition(out int y, out int x, out int b);

            //  this.Text = b.ToString();
            if (b == 4)
            {
                draw = false;
                return;//按下的是右键
            }
            double width = (59 + 5) * 2;
            double heigth = (62.8 + 5) * 2;
            double centX = 391;
            double centY= 398;
            switch (style)
            {
                case 0://dian
                    smartWindowsCtrl1.viewWindow.genPoint(y, x, ref this.regions);
                    break;

                case 1://直线
                    smartWindowsCtrl1.viewWindow.genLine(y, x - 20, y, x + 20, ref this.regions);
                    break;

                case 2://圆
                    smartWindowsCtrl1.viewWindow.genCircle(y, x, 60.0, ref this.regions);
                    break;
                case 3://矩形
                    smartWindowsCtrl1.viewWindow.genRect1(centY, centX - width / 2, centY + heigth / 2, centX + width / 2, ref this.regions);

                       // smartWindowsCtrl1.viewWindow.genLine(y, x - 20, y, x + 20, ref this.region1s);
                       //  smartWindowsCtrl1.viewWindow.genRect1(y - 50, x - 50, y + 50, x + 50, ref this.regions);

                    break;
                case 4://角度矩形
                    smartWindowsCtrl1.viewWindow.genRect2(y, x, 30.0 / 180.0 * Math.PI, 60.0, 30.0, ref this.regions);
                    break;
                case 5://扇形
                    smartWindowsCtrl1.viewWindow.genCircularArc(y, x, 40.0, 0, -3.14, "negative", ref this.regions);
                    break;
                default:
                    draw = false;//退出
                    return;


            }

            this.regions.Last().Color = "blue";
         
         draw = false;
        }


        private void SFE_Frm_Load(object sender, EventArgs e)
        {
           // smartWindowsCtrl1.DrawModel = true;
            
            //    for (int i = 0; i < 2; i++)
            //{
            //    FitLineTool test = new FitLineTool();

            //    test.ini();
            //    BoardEdge.Add(test);


               

            //}
            InitializeToolTip();
             ftline = new FitLineTool();
            ftline.ini();
            //ftline.MsgShowCtrl = MsgShow;
            ftline.DispCtrl1 = this.smartWindowsCtrl1.getHWindowControl().HalconWindow;
            //ftcircle = new FitCircleTool();
            //ftcircle.ini();
            //ftcircle.MsgShowCtrl = MsgShow;
            DisplayVal(ftline);
            SetVal(ref ftline);
           // dispTimer.Start(); // 启动定时器

        }
        void DisplayVal(FitLineTool fitLineTool)
        {
            try
            {

                nudThreshold.Value = Convert.ToDecimal(fitLineTool.Threshold.D);

                
                if (fitLineTool.Select == "first")
                    rbntSelectFirst.Checked = true;
                if (fitLineTool.Select == "last")
                    rbntSelectLast.Checked = true;
                if (fitLineTool.Select == "all")
                    rbntSelectAll.Checked = true;

                takBarRulenums.Value = (int)fitLineTool.Rulenums.D;
                takBarRuleWidth.Value = (int)fitLineTool.Rulewidth.D;
                lblRulenums.Text = takBarRulenums.Value.ToString();

                lblRuleWidth.Text = takBarRuleWidth.Value.ToString();
            }
              
            catch(Exception e)
            {
                lastErrMsg = e.ToString();
            }
            
            
        }
        void SetVal(ref FitLineTool fitLineTool)
        {
           
            fitLineTool.Threshold = (int)nudThreshold.Value;

            fitLineTool.Rulenums = takBarRulenums.Value;
       
            fitLineTool.Rulewidth = takBarRuleWidth.Value;
            lblRulenums.Text = takBarRulenums.Value.ToString();
           
            lblRuleWidth.Text = takBarRuleWidth.Value.ToString();

            if (rbntSelectFirst.Checked)
                fitLineTool.Select = "first";
            if (rbntSelectLast.Checked)
                fitLineTool.Select = "last";
            if (rbntSelectAll.Checked)
                fitLineTool.Select = "all";
        }


        private void InitializeToolTip()
        {
            toolTip1 = new ToolTip();
            // 设置ToolTip的属性（可选）
            toolTip1.AutoPopDelay = 5000; // 自动消失延迟时间（毫秒）
            toolTip1.InitialDelay = 500; // 显示前的延迟时间（毫秒）
            toolTip1.ReshowDelay = 500; // 重新显示前的延迟时间（毫秒）
                  
            toolTip1.SetToolTip(btnLoadImage, EdgeFoundLang.T("加载图片"));
            toolTip1.SetToolTip(btnDrawL, EdgeFoundLang.T("绘制查找区域"));
             toolTip1.SetToolTip(btnClear, EdgeFoundLang.T("清除显示"));
       
            

        }

        private void btnPanel_Click(object sender, EventArgs e)
        {
            smartWindowsCtrl1.DrawModel = false;
            
        }

        public void ShowDebugDialog()
        {
         
                this.ShowDialog();
           

        }

        private void btnDrawAric_Click(object sender, EventArgs e)
        {
        
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.HobjectToHimage(ho_img);
            //ftcircle.smartWindowsCtrl = this.smartWindowsCtrl1;
            //ftcircle.Image = smartWindowsCtrl1.Image;
            //ftcircle.draw_roi();
            //ftcircle.toolRun();
            //ftcircle.dispresult();

            //  smartWindowsCtrl1.DrawModel = true;

            //         smartWindowsCtrl1.Focus();

            //  HOperatorSet.SetDraw(smartWindowsCtrl1.getHWindowControl().HalconWindow, Set_draw.margin.ToString());
            //  HOperatorSet.SetColor(smartWindowsCtrl1.getHWindowControl().HalconWindow, "green");

            //  HOperatorSet.GenEmptyObj(out ho_ROI_0);
            //  ho_ROI_0.Dispose();
            //  HOperatorSet.DispObj(smartWindowsCtrl1.Image, smartWindowsCtrl1.getHWindowControl().HalconWindow);
            ////  smartWindowsCtrl1.getHWindowControl().HalconWindow.DispImage(smartWindowsCtrl1.Image);


            //  SFE_Algorithm.draw_spoke3(smartWindowsCtrl1.Image, out ho_ROI_0, smartWindowsCtrl1.getHWindowControl().HalconWindow,
            //               Rulenums,
            //               Ruleheiht,
            //               Rulewidth, msgShow,
            //          out hv_Row1, out hv_Col1,
            //          out hv_Direct);
            //  if ((ho_ROI_0 != null) && (smartWindowsCtrl1.HWindowHalconID != IntPtr.Zero))
            //  {
            //      smartWindowsCtrl1.DispObj(ho_ROI_0, "green");


            //  }

        }
  

        private void btnClear_Click(object sender, EventArgs e)
        {
            smartWindowsCtrl1.ClearWindow();
              smartWindowsCtrl1.HobjectToHimage(ho_img);
            dispItem = 0;

        }
        public void UpdateUI()
        {
            label7.Text = EdgeFoundLang.T("卡尺数量：");
            label9.Text = EdgeFoundLang.T("卡尺宽度：");
            label3.Text = EdgeFoundLang.T("阈值:");
            groupBox4.Text= EdgeFoundLang.T("边选择");
            rbntSelectFirst.Text = EdgeFoundLang.T("第1条");
            rbntSelectLast.Text = EdgeFoundLang.T("最后1条");
            rbntSelectAll.Text = EdgeFoundLang.T("所有");
            groupBox2.Text = EdgeFoundLang.T("板边定位");
            btnSfeLine1.Text= EdgeFoundLang.T("设为边1");
            btnSfeLine2.Text = EdgeFoundLang.T("设为边2");
            btnBoardTest.Text = EdgeFoundLang.T("测试");
            groupBox3.Text = EdgeFoundLang.T("板边编辑");
            btnEditLine1.Text= EdgeFoundLang.T("板边1");
            btnEditLine2.Text = EdgeFoundLang.T("板边2");
            btnEditLine2.Text = EdgeFoundLang.T("板边2");
            btnSaveSfeLinePar.Text = EdgeFoundLang.T("保存并退出");
            btnClose.Text = EdgeFoundLang.T("退出");
            groupBox1.Text = EdgeFoundLang.T("工具箱");
        }
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            ReadImage();
           // smartWindowsCtrl1.DispObj(polaHImage180);
        }

        private void nudThreshold_ValueChanged(object sender, EventArgs e)
        {
           Threshold = (int)nudThreshold.Value;
            ftline.Threshold = Threshold;
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            ftline.set_after();
          
        }

        private void takBarRulenums_Scroll(object sender, EventArgs e)
        {
             Rulenums = takBarRulenums.Value;
            ftline.Rulenums = Rulenums;
           // ftline.getPar();
            lblRulenums.Text = takBarRulenums.Value.ToString();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            ftline.set_after();
        }

       
        private void takBarRuleWidth_Scroll(object sender, EventArgs e)
        {
             Rulewidth = takBarRuleWidth.Value;
            ftline.Rulewidth = Rulewidth;
        
            lblRuleWidth.Text = takBarRuleWidth.Value.ToString();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            ftline.set_after();
        }

        private void rbntPostive_CheckedChanged(object sender, EventArgs e)
        {
            Transition = 1;
            ftline.Transition = ftline.Polarity(Transition);
            ftline.getPar();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            ftline.set_after();
        }

        private void rbntNegative_CheckedChanged(object sender, EventArgs e)
        {
         Transition = 2;
            ftline.Transition = ftline.Polarity(Transition);
            ftline.getPar();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            ftline.set_after();
        }

        private void rbntAll_CheckedChanged(object sender, EventArgs e)
        {
          Transition = 3;
            ftline.Transition = ftline.Polarity( Transition);
            ftline.getPar();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            ftline.set_after();
        }

        private void rbntSelectFirst_CheckedChanged(object sender, EventArgs e)
        {
            if (rbntSelectFirst.Checked)
            {
                Selcet = 1;
                ftline.Select = ftline.PointSelect(Selcet);
                smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
                smartWindowsCtrl1.viewWindow.resetWindowImage();
                ftline.set_after();
            }
        }

        private void rbntSelectLast_CheckedChanged(object sender, EventArgs e)
        {
            if (rbntSelectLast.Checked)
            {
                Selcet = 2;
                ftline.Select = ftline.PointSelect(Selcet);
                ftline.getPar();
                smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
                smartWindowsCtrl1.viewWindow.resetWindowImage();
                ftline.set_after();
            }
        }

        private void rbntSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (rbntSelectAll.Checked)
            {
                Selcet = 3;
                ftline.Select = ftline.PointSelect(Selcet);
                // ftline.getPar();
                smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
                smartWindowsCtrl1.viewWindow.resetWindowImage();
                ftline.set_after();
            }
        }

      




        private void btnShowResult_Click(object sender, EventArgs e)
        {
         
          //  ftline.dispresult();
          //  ftcircle.dispresult();
        }

        private void btnSfeLine1_Click(object sender, EventArgs e)
        {
            //ftline.Image = smartWindowsCtrl1.Image;
       
            //Thread.Sleep(SystemCofigXml.findMarkWait);
          //  MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
            if (regions.Count==0)
            {
                MessageBox.Show(EdgeFoundLang.T("请选设定区域"));
                return;

            }
            ftline.getCheckLine((ROIRectangle1)regions[0]);
            roiPar.LineARoi = CloneObject.DeepCopy(ftline.RoiPar);

            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
              smartWindowsCtrl1.viewWindow.resetWindowImage();
            if (!ftline.set_after() )
            {
                MessageBox.Show(EdgeFoundLang.T("设置边1失败") + ftline.LastErrMsg);
                return;
            }
          //  smartWindowsCtrl1.viewWindow.resetWindowImage();

            //BoardEdge[0]=ftline.Clone() as FitLineTool ;
            //BoardEdge[0].roiReg = ftline.CloneROI((ROIRectangle1)regions[0]) as ROIRectangle1;
            dispItem = 1;
        }
        public static void ChangeLangu(int index)
        {
            // 已统一接入全局多语言桥接 EdgeFoundLang，语言随主程序实时同步，无需单独切换
        }
        private void btnBoardTest_Click(object sender, EventArgs e)
        {
          //  ftcircle.toolRun();
           //if(BoardEdge[0].ResultRow1==null || BoardEdge[1].ResultRow1==null)
           // {
           //     MessageBox.Show("请分别正确设置边1和边2");
           //     return;

           // }

            process.setDispCtrl(smartWindowsCtrl1.getHWindowControl().HalconWindow);
            rst= process.Process(bmp_img, roiPar);
            if (rst.Success) MessageBox.Show(EdgeFoundLang.T("找边成功"));

            process.dispResutl(smartWindowsCtrl1.getHWindowControl().HalconWindow);
           //lininter.DispCtrl1 = smartWindowsCtrl1.getHWindowControl().HalconWindow; lininter.ini();lininter.Image = this.smartWindowsCtrl1.Image;
           // lininter.SetLine(BoardEdge[0].ResultRow1, BoardEdge[0].ResultCol1, BoardEdge[0].ResultRow2, BoardEdge[0].ResultCol2, BoardEdge[1].ResultRow1, BoardEdge[1].ResultCol1, BoardEdge[1].ResultRow2, BoardEdge[1].ResultCol2);
           // lininter.toolRun();
            dispItem = 2;
        }

        private void btnSfeLine2_Click(object sender, EventArgs e)
        {

            if (regions.Count == 0)
            {
                MessageBox.Show(EdgeFoundLang.T("请选设定区域"));
                return;

            }

            ftline.getCheckLine((ROIRectangle1)regions[0]);
            roiPar.LineBRoi = CloneObject.DeepCopy(ftline.RoiPar);
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            if (!ftline.set_after())
            {
                MessageBox.Show(EdgeFoundLang.T("设置边2失败") + ftline.LastErrMsg);
                return;
            }
            //  smartWindowsCtrl1.viewWindow.resetWindowImage();

            //BoardEdge[1] = ftline.Clone() as FitLineTool;
            //BoardEdge[1].roiReg = ftline.CloneROI((ROIRectangle1)regions[0]) as ROIRectangle1;
            dispItem = 1;
        }

       

     
        private void smartWindowsCtrl1_DoubleClick(object sender, EventArgs e)
        {
            int index;
            List<HTuple> data;
            MouseEventArgs ex = (MouseEventArgs)e;
               double x, y;
            int b;
            //double x = ex.X; double y = ex.Y;
            ViewWindow.Model.ROIRectangle1 rect;


           // else
            {
                //string name = roi.GetType().Name;//得到最后一次选中的对象名字
               
                HObject ho_RegionUnion; HOperatorSet.GenEmptyObj(out ho_RegionUnion);
                smartWindowsCtrl1.getHWindowControl().HalconWindow.GetMpositionSubPix(out y, out x, out b);
                for(int i=0;i< regions.Count;i++)
                {
                    rect = (ViewWindow.Model.ROIRectangle1)regions[i];
                    HObject obj1 = rect.ho_Region1;
                    HObject obj2 = rect.ho_Region2;
                    HOperatorSet.Union2(obj1, obj2, out ho_RegionUnion);
                    HOperatorSet.SmallestRectangle1(ho_RegionUnion, out HTuple Row1, out HTuple Col1, out HTuple Row2, out HTuple Col2);
                    if (x > Col1.D && x < Col2.D && y > Row1.D && y < Row2.D)
                    {
                        int pola = rect.PolarDir;
                        if (pola == 1) rect.PolarDir = 2;
                        if (pola == 2) rect.PolarDir =3;
                        if (pola == 3) rect.PolarDir = 1;



                        //rect.PolarDir = pola * -1;
                        smartWindowsCtrl1.viewWindow.repaint();
                        return;

                    }

                    ViewWindow.Model.ROI roi = smartWindowsCtrl1.viewWindow.smallestActiveROI(out data, out index);//可以获取最后一次选中或者编辑对象的数据
                    if (index > -1)
                    {
                         rect = (ViewWindow.Model.ROIRectangle1)regions[index];
                        int dir = rect.scanDir;
                      
                             rect.scanDir = dir * -1;
                        smartWindowsCtrl1.viewWindow.repaint();
                        return;
                    }
                    if (dispItem == 0) return;
                    if (dispItem == 1) ftline.dispresult(this.smartWindowsCtrl1.getHWindowControl().HalconWindow);
                    //   if (dispItem == 2) lininter.dispresult(this.smartWindowsCtrl1.getHWindowControl().HalconWindow);
                    if (dispItem == 2)
                    {
                        smartWindowsCtrl1.ClearWindow();
                        smartWindowsCtrl1.HobjectToHimage(ho_img);
                        process.dispResutl(smartWindowsCtrl1.getHWindowControl().HalconWindow);
                    }
                }
            //    ftline.dispresult(smartWindowsCtrl1.getHWindowControl().HalconWindow);
             
              //  smartWindowsCtrl1.viewWindow.repaint(); 
                //this.dgv_ROI.Rows[index].Cells[0].Selected = true;

            }
           
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void smartWindowsCtrl1_Load(object sender, EventArgs e)
        {

        }

        private void btnSaveSfeLinePar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditLine1_Click(object sender, EventArgs e)
        {

            if (regions.Count == 0)
            {
                MessageBox.Show(EdgeFoundLang.T("请设定边1区域"));
                return;

            }
            if((roiPar.LineARoi.Roi.Height==0) && (roiPar.LineARoi.Roi.Width == 0))
            {
                MessageBox.Show(EdgeFoundLang.T("请设定边1"));
                return;
            }
        
            ftline.RoiPar = CloneObject.CloneRoiA(roiPar.LineARoi);
            ftline.setPar();
            regions[0] = ftline.roiReg;
            DisplayVal(ftline);
         
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();

            smartWindowsCtrl1.viewWindow._roiController.ROIList.Clear();
            smartWindowsCtrl1.viewWindow._roiController.ROIList.Add(regions[0]);
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            dispItem = 1;
        }

        private void btnEditLine2_Click(object sender, EventArgs e)
        {
            if (regions.Count == 0)
            {
                MessageBox.Show(EdgeFoundLang.T("请设定边2区域"));
                return;

            }
            if ((roiPar.LineBRoi.Roi.Height == 0) && (roiPar.LineBRoi.Roi.Width == 0))
            {
                MessageBox.Show(EdgeFoundLang.T("请设定边2"));
                return;
            }

            ftline.RoiPar = CloneObject.DeepCopy(roiPar.LineBRoi);
            ftline.setPar();
            regions[0] = ftline.roiReg;
            DisplayVal(ftline);

            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();

            smartWindowsCtrl1.viewWindow._roiController.ROIList.Clear();
            smartWindowsCtrl1.viewWindow._roiController.ROIList.Add(regions[0]);
            smartWindowsCtrl1.viewWindow.resetWindowImage();
            dispItem = 1;
        }
        private void LoadImageFromFile()
        {
            using (var ofd = new OpenFileDialog { Filter = "Images|*.bmp;*.jpg;*.png" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (var bmp = new Bitmap(ofd.FileName))
                    {
                        SetImage(bmp);
                    }
                }
            }
        }
        public void SetImage(Bitmap bmp)
        {
            if (ho_img == null) HOperatorSet.GenEmptyObj(out ho_img);//显示图片
            ho_img.Dispose();
            if (bmp_img != null)
                bmp_img.Dispose();
            bmp_img = (Bitmap)bmp.Clone();
           SFE_Algorithm.Bitmap2Hobject(bmp, out ho_img);
                smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            HOperatorSet.SetDraw(smartWindowsCtrl1.getHWindowControl().HalconWindow, Set_draw.margin.ToString());
            smartWindowsCtrl1.HobjectToHimage(ho_img);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }

        public void ReadImage()
        {
            LoadImageFromFile();
            //OpenFileDialog opnDlg = new OpenFileDialog();
            //opnDlg.Filter = "所有图像文件 | *.bmp; *.pcx; *.png; *.jpg; *.gif;" +
            //    "*.tiff; *.ico; *.dxf; *.cgm; *.cdr; *.wmf; *.eps; *.emf";
            //opnDlg.Title = "打开图像文件";
            //opnDlg.ShowHelp = true;
            //opnDlg.Multiselect = false;
            ////opnDlg.InitialDirectory = startImagePath;
            ////    smartWindowsCtrl1.viewWindow._hWndControl.changeGraphicSettings("DrawMode", "fill");

            //if (opnDlg.ShowDialog() == DialogResult.OK)
            //{
            //    string filename = opnDlg.FileName;
            //    if (ho_img == null) HOperatorSet.GenEmptyObj(out ho_img);//显示图片
            //     ho_img.Dispose();
            //    HOperatorSet.ReadImage(out this.ho_img, filename);
            //    smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            //    HOperatorSet.SetDraw(smartWindowsCtrl1.getHWindowControl().HalconWindow, Set_draw.margin.ToString());
            //    smartWindowsCtrl1.HobjectToHimage(ho_img);
            //    //  smartWindowsCtrl1.EditModel = false;
            //    //smartWindowsCtrl1.DrawModel = true;
              
            //}
        }
     

        private void AddImage_Click(object sender, EventArgs e)
        {
            ReadImage();
          
        }
      
        private void btnDrawL_Click(object sender, EventArgs e)
        {

            //smartWindowsCtrl1.viewWindow.clearAllRoi();
            //draw = true;
            //style = 4;
            regions.Clear();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.HobjectToHimage(ho_img);
             draw = true;
           style = 3;
           // ftline.smartWindowsCtrl = this.smartWindowsCtrl1;
            ftline.Image = smartWindowsCtrl1.Image;
            dispItem = 0;
            //ftline.draw_roi();

            //ftline.toolRun();
            //ftline.dispresult();



        }
    }
}
