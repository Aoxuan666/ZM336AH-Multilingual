using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using Language;
using Seprays.EdgeFound;

using ViewWindow.Model;

namespace Seprays.EdgeFound
{
    public partial class DPL_Frm : Form
    {
        private ToolTip toolTip1;
        private HObject ho_img;//显示图片
        private Bitmap bmp_img; //BMP图片
         HObject ho_Cross1, ho_Line;
      
        private bool draw = false;//是否要绘制
        private int style = 0;//要绘制的类型0--直线，1圆，2，矩形，3，角度矩形，4，扇形FitCircleTool ftcircle;
        public List<ViewWindow.Model.ROI> regions;//roi集合
        private FitLine ftline;
        EdgeSearchPar testPar = new EdgeSearchPar();
        EdgeSearchForOffset process = new EdgeSearchForOffset();
        public EdgeSearchPar TestPar
        {
            get { return testPar; }
            set { testPar = value; }
        }
        public DPL_Frm()
        {
            InitializeComponent();
            smartWindowsCtrl1.hWindowControl.MouseDown += HWindowControl_MouseDown;

            smartWindowsCtrl1.DoubleClickHappen += smartWindowsCtrl1_MouseDoubleClick;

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
        private void InitializeToolTip()
        {
            toolTip1 = new ToolTip();
            // 设置ToolTip的属性（可选）
            toolTip1.AutoPopDelay = 5000; // 自动消失延迟时间（毫秒）
            toolTip1.InitialDelay = 500; // 显示前的延迟时间（毫秒）
            toolTip1.ReshowDelay = 500; // 重新显示前的延迟时间（毫秒）

        }
        private void smartWindowsCtrl1_MouseDoubleClick(object sender, EventArgs e)
        {
            //int index;
            //List<HTuple> data;
            //MouseEventArgs ex = (MouseEventArgs)e;
            //double x, y;
            //int b;
            ////double x = ex.X; double y = ex.Y;
            //ViewWindow.Model.ROIRectangle1 rect;


            //// else
            //{
            //    //string name = roi.GetType().Name;//得到最后一次选中的对象名字

            //    HObject ho_RegionUnion; HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            //    smartWindowsCtrl1.getHWindowControl().HalconWindow.GetMpositionSubPix(out y, out x, out b);
            //    for (int i = 0; i < regions.Count; i++)
            //    {
            //        rect = (ViewWindow.Model.ROIRectangle1)regions[i];
            //        HObject obj1 = rect.ho_Region1;
            //        HObject obj2 = rect.ho_Region2;
            //        HOperatorSet.Union2(obj1, obj2, out ho_RegionUnion);
            //        HOperatorSet.SmallestRectangle1(ho_RegionUnion, out HTuple Row1, out HTuple Col1, out HTuple Row2, out HTuple Col2);
            //        if (x > Col1.D && x < Col2.D && y > Row1.D && y < Row2.D)
            //        {
            //            int pola = rect.PolarDir;
            //            if (pola == 1) rect.PolarDir = 2;
            //            if (pola == 2) rect.PolarDir = 3;
            //            if (pola == 3) rect.PolarDir = 1;



            //            //rect.PolarDir = pola * -1;
            //            smartWindowsCtrl1.viewWindow.repaint();
            //            return;

            //        }

            //        ViewWindow.Model.ROI roi = smartWindowsCtrl1.viewWindow.smallestActiveROI(out data, out index);//可以获取最后一次选中或者编辑对象的数据
            //        if (index > -1)
            //        {
            //            rect = (ViewWindow.Model.ROIRectangle1)regions[index];
            //            int dir = rect.scanDir;

            //            rect.scanDir = dir * -1;
            //            smartWindowsCtrl1.viewWindow.repaint();
            //            return;
            //        }
                   
            //        //if (dispItem == 0) return;
            //        //if (dispItem == 1) ftline.Dispresult(this.smartWindowsCtrl1.getHWindowControl().HalconWindow);
            //        ////   if (dispItem == 2) lininter.dispresult(this.smartWindowsCtrl1.getHWindowControl().HalconWindow);
            //        //if (dispItem == 2) process.Dispresult(smartWindowsCtrl1.getHWindowControl().HalconWindow);
            //    }
            //}
        }
        private void HWindowControl_MouseDown(object sender, MouseEventArgs e)
        {
            //int index;

            //List<HTuple> data;
            //ViewWindow.Model.ROI roi = smartWindowsCtrl1.viewWindow.smallestActiveROI(out data, out index);//可以获取最后一次选中或者编辑对象的数据

            //if (index > -1)
            //{
            //    string name = roi.GetType().Name;//得到最后一次选中的对象名字
            //    //this.dgv_ROI.Rows[index].Cells[0].Selected = true;
            //    this.regions[index] = roi;//这里更新了数据---这句话非常重要
            //}

            //if (draw == false) return;
            //smartWindowsCtrl1.hWindowControl.HalconWindow.GetMposition(out int y, out int x, out int b);

            ////  this.Text = b.ToString();
            //if (b == 4)
            //{
            //    draw = false;
            //    return;//按下的是右键
            //}
            //switch (style)
            //{
            //    case 0://dian
            //        smartWindowsCtrl1.viewWindow.genPoint(y, x, ref this.regions);
            //        break;

            //    case 1://直线
            //        smartWindowsCtrl1.viewWindow.genLine(y, x - 20, y, x + 20, ref this.regions);
            //        break;

            //    case 2://圆
            //        smartWindowsCtrl1.viewWindow.genCircle(y, x, 60.0, ref this.regions);
            //        break;
            //    case 3://矩形
            //           // smartWindowsCtrl1.viewWindow.genLine(y, x - 20, y, x + 20, ref this.region1s);
            //        smartWindowsCtrl1.viewWindow.genRect1(y - 50, x - 50, y + 50, x + 50, ref this.regions);
            //        break;
            //    case 4://角度矩形
            //        smartWindowsCtrl1.viewWindow.genRect2(y, x, 30.0 / 180.0 * Math.PI, 60.0, 30.0, ref this.regions);
            //        break;
            //    case 5://扇形
            //        smartWindowsCtrl1.viewWindow.genCircularArc(y, x, 40.0, 0, -3.14, "negative", ref this.regions);
            //        break;
            //    default:
            //        draw = false;//退出
            //        return;


            //}

            //this.regions.Last().Color = "blue";

            //draw = false;
        }
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            ReadImage();
            ho_Cross1.Dispose();
            testPar.ini();
         
            HOperatorSet.GenCrossContourXld(out ho_Cross1, testPar.pixPoint.Y, testPar.pixPoint.X, 30, 0);

            smartWindowsCtrl1.DispObj(ho_Cross1, "red");

        }
        public void ReadImage()
        {
            LoadImageFromFile();
         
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

        private void btnDrawL_Click(object sender, EventArgs e)
        {
            regions.Clear();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            smartWindowsCtrl1.HobjectToHimage(ho_img);
            draw = true;
            style = 3;
            // ftline.smartWindowsCtrl = this.smartWindowsCtrl1;
            ftline.Image = smartWindowsCtrl1.Image;
         
        }

        private void smartWindowsCtrl1_Load(object sender, EventArgs e)
        {
            InitializeToolTip();
            ftline = new FitLine();
            ftline.ini();
            //takBarRulenums.Value = testPar.Caliper.NumMeasures;
            //takBarRuleWidth.Value = (int)testPar.Caliper.MeasureWidth;
            nudThreshold.Value = (int)testPar.Caliper.Threshold;
            //ftline.MsgShowCtrl = MsgShow;
            ftline.DispCtrl1 = this.smartWindowsCtrl1.getHWindowControl().HalconWindow;
            HOperatorSet.GenEmptyObj(out ho_Cross1);
            //HOperatorSet.SetLineWidth(smartWindowsCtrl1.getHWindowControl().HalconWindow, 1);
            //HOperatorSet.SetColor(smartWindowsCtrl1.getHWindowControl().HalconWindow, "red");
            //HOperatorSet.SetDraw(smartWindowsCtrl1.getHWindowControl().HalconWindow, "margin");
            ho_Cross1.Dispose();
            HOperatorSet.GenCrossContourXld(out ho_Cross1, testPar.pixPoint.Y, testPar.pixPoint.X,30, 0);
            smartWindowsCtrl1.DispObj(ho_Cross1, "red");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            smartWindowsCtrl1.ClearWindow();
            smartWindowsCtrl1.HobjectToHimage(ho_img);
           
        }
        private void  DispResult(EdgeSearchResult rst)
        {
            if (rst == null || rst.Success == false) return;
            ho_Line?.Dispose();
     
            HOperatorSet.GenEmptyObj(out ho_Line);
            
            //HOperatorSet.SetColor(smartWindowsCtrl1.getHWindowControl., "red");
            HTuple hv_RowEx1, hv_ColEx1, hv_RowEx2, hv_ColEx2;
            hv_RowEx1 = rst.P1.Y; hv_ColEx1 = rst.P1.X; hv_RowEx2 = rst.P2.Y; hv_ColEx2 = rst.P2.X;
            HOperatorSet.GenContourPolygonXld(out ho_Line, hv_RowEx1.TupleConcat(hv_RowEx2),
                hv_ColEx1.TupleConcat(hv_ColEx2));
            // HOperatorSet.SetLineStyle(dispCtrl1, ((new HTuple(5)).TupleConcat(5)).TupleConcat(5));
            smartWindowsCtrl1.DispObj(ho_Cross1, "green");
            smartWindowsCtrl1.DispObj(ho_Line, "red");


        }

        private void btnClose_Click(object sender, EventArgs e)
        {

        }

        private void btnLeft_Click(object sender, EventArgs e)
        {
            testPar.searchIndex = 2;
          
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            if (ho_img != null)
                smartWindowsCtrl1.HobjectToHimage(ho_img);
            else
            {
                MessageBox.Show("No Image Loaded");
                return;
            }
            //smartWindowsCtrl1.viewWindow.resetWindowImage();
            EdgeSearchResult rst = process.RunInspection(bmp_img, ref testPar);
            DispResult(rst);
        }

        private void btnRight_Click(object sender, EventArgs e)
        {

            testPar.searchIndex = 3;
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            if (ho_img != null)
                smartWindowsCtrl1.HobjectToHimage(ho_img);
            else
            {
                MessageBox.Show("No Image Loaded");
                return;
            }
            //smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            //  smartWindowsCtrl1.viewWindow.clearWindowObj();
            //  smartWindowsCtrl1.viewWindow.resetWindowImage();
            EdgeSearchResult rst = process.RunInspection(bmp_img, ref testPar);
            DispResult(rst);
        }
        public  void UpdateUI()
        {
            btnTop.Text = EdgeFoundLang.T("上边");
            btnDown.Text = EdgeFoundLang.T("下边");
            btnLeft.Text = EdgeFoundLang.T("左边");
            btnRight.Text = EdgeFoundLang.T("右边");
            btnSaveSfeLinePar.Text = EdgeFoundLang.T("保存并退出");
            btnClose.Text = EdgeFoundLang.T("退出");
            btnBoardTest.Text = EdgeFoundLang.T("自动");
            label3.Text= EdgeFoundLang.T("阈值:");
        }
        private void btnTop_Click(object sender, EventArgs e)
        {
            testPar.searchIndex =0;
            //smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            //smartWindowsCtrl1.viewWindow.resetWindowImage();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            if (ho_img != null)
                smartWindowsCtrl1.HobjectToHimage(ho_img);
            else
            {
                MessageBox.Show("No Image Loaded");
                return;
            }
            EdgeSearchResult rst = process.RunInspection(bmp_img, ref testPar);
            DispResult(rst);
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            testPar.searchIndex = 1;
            //smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            //smartWindowsCtrl1.viewWindow.resetWindowImage();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            if (ho_img != null)
                smartWindowsCtrl1.HobjectToHimage(ho_img);
            else
            {
                MessageBox.Show("没有加载图片");
                return;
            }
            EdgeSearchResult rst = process.RunInspection(bmp_img, ref testPar);
            DispResult(rst);
        }

        private void nudThreshold_ValueChanged(object sender, EventArgs e)
        {
            testPar.Caliper.Threshold = (int)nudThreshold.Value;
        }

        private void btnSaveSfeLinePar_Click(object sender, EventArgs e)
        {

        }

        private void btnBoardTest_Click(object sender, EventArgs e)
        {
            //smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            //smartWindowsCtrl1.viewWindow.resetWindowImage();
            smartWindowsCtrl1.getHWindowControl().HalconWindow.ClearWindow();
            if (ho_img != null)
                smartWindowsCtrl1.HobjectToHimage(ho_img);
            else return;
            //par.roiWidthHeight.X = (float)((59 + 5) * 2); 
            //par.roiWidthHeight.Y =(float)((62.8 + 5) * 2);
            //   .process.setDispCtrl(smartWindowsCtrl1.getHWindowControl().HalconWindow);
            // EdgeSearchResult rst= process.Process(bmp_img, ref testPar, false);
            testPar.searchIndex = -1;
            EdgeSearchResult rst = process.RunInspection(bmp_img, ref testPar);
            DispResult(rst);



        }

       

       
    }
}
