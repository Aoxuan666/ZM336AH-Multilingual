using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Windows.Forms;
using SmartWindowsCtrls;
using System.Drawing;
using ViewWindow.Model;
using Tools;
namespace Seprays.EdgeFound

{

    public class FitLine 
    {
         EdgeSearchPar roiPar = new EdgeSearchPar();
         ROIRectangle1 Roi = new ROIRectangle1();

        public EdgeSearchPar RoiPar
        {
            get { return roiPar; }
            set { roiPar = value; }
        }
        public ROIRectangle1 ROI
        {
            get { return Roi; }
            set { Roi = value; }
        }
        //用于显示结果
        public bool IsFixture { get; set; }
        public bool IsRule { get; set; }
        public bool IsFitPoint { get; set; }
        public bool IsFitLine { get; set; }
        [NonSerialized]
        HWindow dispCtrl1;
        public HWindow DispCtrl1
        {
            get
            {
                return dispCtrl1;
            }
            set
            {
                dispCtrl1 = value;
            }
        }

        [NonSerialized]
        HTuple hv_line_ResultRow, hv_line_ResultCol;
        [NonSerialized]
        string lastErrMsg = "";
        public string LastErrMsg
        {
            get { return lastErrMsg; }

        }
        #region  结果输出
        /// <summary>
        /// 输出结果
        /// </summary>
        public bool ResultLogic { get; set; } //运行结果
        [NonSerialized]
        HTuple hv_rsultRow1, hv_hv_rsultCol1, hv_rsultRow2, hv_hv_rsultCol2;
        public HTuple ResultRow1
        {
            get { return hv_rsultRow1; }
            set { hv_rsultRow1 = value; }
        }
        public HTuple ResultCol1
        {
            get { return hv_hv_rsultCol1; }
            set { hv_hv_rsultCol1 = value; }
        }
        public HTuple ResultRow2
        {
            get { return hv_rsultRow2; }
            set { hv_rsultRow2 = value; }
        }
        public HTuple ResultCol2
        {
            get { return hv_hv_rsultCol2; }
            set { hv_hv_rsultCol2 = value; }
        }
        [NonSerialized]
        HObject ho_cross = null;

        #endregion
        #region 参数
        //ho_ROI_0 ROI参数
        HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple(), hv_Row2 = new HTuple(), hv_Col2 = new HTuple();

        public HTuple Row1
        {
            get { return hv_Row1; }
            set { hv_Row1 = value; }
        }

        public HTuple Col1
        {
            get { return hv_Col1; }
            set { hv_Col1 = value; }
        }

        public HTuple Row2
        {
            get { return hv_Row2; }
            set { hv_Row2 = value; }
        }

        public HTuple Col2
        {
            get { return hv_Col2; }
            set { hv_Col2 = value; }
        }
        #endregion

        /// <summary>
        /// 图像名称

        [NonSerialized]
        HObject ho_Image;
        /// <summary>
        /// 输入图像
        /// </summary>
        public HObject Image
        {
            get { return ho_Image; }
            set { ho_Image = value; }
        }
        /// <summary>
        /// 实际测试图片,灰度图
        /// </summary>
        [NonSerialized]
        HObject testImage;

        public HObject TestImage
        {
            get { return testImage; }
            set { testImage = value; }
        }

        #region  找线参数
        public HTuple Rulewidth
        { get; set; }
        public HTuple Ruleheiht
        { get; set; }
        public HTuple Rulenums
        { get; set; }

        public string Select
        { get; set; }
        public string Transition
        { get; set; }
        public HTuple Sigma
        { get; set; }
        public HTuple Threshold
        { get; set; }
        public HTuple Direct
        { get; set; }
        #endregion




        [NonSerialized]
        HObject ho_rake, ho_Resultline;
        public HObject ResultLine
        {
            get { return ho_Resultline; }
            set { ho_Resultline = value; }
        }
        public void ini()
        {

            IsFitLine = true;
            IsFitPoint = true;
            IsRule = true;
            //  IsMeasure = true;
            IsFixture = false;
            RoiPar.ini();
           




        }

        ///



        //private string Polarity()
        //{
        //    if (Transition == 3)
        //    { return "all"; }
        //    else if (Transition == 1)
        //    { return "positive"; }
        //    else if (Transition == 2)
        //    { return "negative"; }
        //    return "all";
        //}
        //private string PointSelect()
        //{
        //    if (Selcet == 3)
        //    { return "all"; }
        //    else if (Selcet == 1)
        //    { return "first"; }
        //    else if (Selcet == 2)
        //    { return "last"; }
        //    return "all";
        //}






        public object Clone()
        {
            if (this == null) return null;
            return CloneObject.DeepCopyObject(this);
            //  return this.MemberwiseClone();
        }
        public ROI CloneROI(ROIRectangle1 roi)
        {
            if (roi == null) return null;

            return new ROIRectangle1
            {
                Row1 = roi.Row1,
                Row2 = roi.Row2,
                Column1 = roi.Column1,
                Column2 = roi.Column2,
                PolarDir = roi.PolarDir,
                scanDir = roi.scanDir,


            };
        }
        public bool set_after()
        {
            try
            {

                // dispCtrl1.ClearWindow();

                //smartWindowsCtrl1.viewWindow.resetWindowImage();
                GetCheckLine(roiPar.Caliper, Roi);
               

                if (!toolRun())
                {
                    ResultLogic = false;//结果异常
                    return (ResultLogic);
                }
                return true;
              
            }
            catch (Exception e)
            {

                ResultLogic = false;//结果异常
                lastErrMsg = "运行异常: " + e.ToString();
                return ResultLogic;
            }
        }
  
     
        public bool toolRun()
        {

            //setPar();





            lastErrMsg = "";

            HTuple channelCnt;
            if (ho_Image == null)
            {
                lastErrMsg = "请正确设置测试图片";
                return false;
            }

            if (ho_rake != null)
                ho_rake.Dispose();
            //if (Arrowobj != null)
            //    Arrowobj.Dispose();
            try
            {
                HOperatorSet.CountChannels(ho_Image, out channelCnt);
                if (channelCnt.I > 2)
                    HOperatorSet.Rgb1ToGray(ho_Image, out testImage);
                else
                {
                    testImage = ho_Image;
                }

                SFE_Algorithm.rake((HObject)testImage,
                out ho_rake,
                    Rulenums,
                    Ruleheiht,
                    Rulewidth,
                     Sigma,
                    Threshold,
                      Transition,
                    Select,
                    hv_Row1, hv_Col1,
                    hv_Row2, hv_Col2,
                    out hv_line_ResultRow, out hv_line_ResultCol);

                //if (ho_rake != null)
                //{

                //    smartWindowsCtrl1.DispObj(Arrowobj, "cyan");


                //}
            }

            catch
            {
                ResultLogic = false;//结果异常
                lastErrMsg = "找点发生异常";
                return false;
            }
         

            if (ho_Resultline != null)
            {
                ho_Resultline.Dispose();
            }
            int num = 10;
            if (RoiPar.Caliper.NumMeasures > 10)
                num = 10;
            else
                num = RoiPar.Caliper.NumMeasures;
            try
            {

                SFE_Algorithm.pts_to_best_line(out ho_Resultline, hv_line_ResultRow, hv_line_ResultCol, num, out hv_rsultRow1, out hv_hv_rsultCol1, out hv_rsultRow2, out hv_hv_rsultCol2);

            }
            catch (HalconException ex)
            {

                lastErrMsg = ex.ToString();


                ResultLogic = false;//结果异常
                return false;

            }
            return true;
        }
        public void Dispresult(HTuple hWindow)
        {
            if (hWindow == null) return;
            try
            {

                lastErrMsg = "";
                HOperatorSet.SetDraw(hWindow, Set_draw.margin.ToString());
                if (IsRule)//显示卡尺图形
                {
                    HOperatorSet.SetColor(hWindow, "green");
                    HOperatorSet.DispObj(ho_rake, hWindow);
                }
                if (IsFitPoint)//显示mark
                {
                    HOperatorSet.SetColor(hWindow, "blue");
                    HOperatorSet.GenCrossContourXld(out ho_cross, hv_line_ResultRow, hv_line_ResultCol, Rulewidth / 3, 0);
                    HOperatorSet.SetLineWidth(hWindow, 1);
                    HOperatorSet.SetColor(hWindow, "blue");
                    HOperatorSet.DispObj(ho_cross, hWindow);
                    ho_cross.Dispose();


                }
                if (IsFitLine)//显示拟合线
                {

                    HObject ho_Contour = null;
                    HTuple hv_RowEx1, hv_ColEx1, hv_RowEx2, hv_ColEx2;
                    HOperatorSet.SetLineWidth(hWindow, 1);
                    HOperatorSet.SetColor(hWindow, "blue");
                    HOperatorSet.DispObj(ho_Resultline, hWindow);
                    HTuple width, height;
                    HOperatorSet.GetImageSize(ho_Image, out width, out height);
                    SFE_Algorithm.lineLenEx(hv_rsultRow1, hv_hv_rsultCol1, hv_rsultRow2, hv_hv_rsultCol2, width, out hv_RowEx1, out hv_ColEx1, out hv_RowEx2, out hv_ColEx2);
                    HOperatorSet.GenContourPolygonXld(out ho_Contour, hv_RowEx1.TupleConcat(hv_RowEx2),
                        hv_ColEx1.TupleConcat(hv_ColEx2));
                    HOperatorSet.SetLineStyle(hWindow, ((new HTuple(5)).TupleConcat(5)).TupleConcat(5));
                    HOperatorSet.DispObj(ho_Contour, hWindow);
                    HOperatorSet.SetLineStyle(hWindow, new HTuple());
                    ho_Contour.Dispose();
                }
                //   HSystem.SetSystem("flush_graphic", "false");
            }
            catch
            {
                lastErrMsg = "显示结果发生异常";
                //  HSystem.SetSystem("flush_graphic", "true");
                //    SFE_Algorithm.disp_message(WindowControl.HalconWindow, Names + "运行异常", "image", 10, 10, "red", "false");
                ResultLogic = false;//结果异常
                                    // HSystem.SetSystem("flush_graphic", "false");
            }
        }
        public  bool GetCheckLine(EdgeFindParameters roiRegionPar,ROIRectangle1 Roi)
        {

            //   scanDir = 1; //1:从上往下 从左往右，-1：从下往上，从右往左
            //ROIRectangle1 roiReg = new ROIRectangle1();
                 EdgeFindParameters par = roiRegionPar.Clone();
            //    roiReg.Row1 = Roi.Y; roiReg.Column1 = Roi.X; roiReg.Row2 = Roi.Y+Roi.Height;
            //    roiReg.Column2 = Roi.X + Roi.Width;
            Roi.scanDir = roiRegionPar.SearchDirection;
            HTuple reg = Roi.getModelData();
            if (reg.Length < 4) return false;
            //  Row1 = roiRegion.Row1;
            //Col1 = roiRegion.Column1;
            //  Row2 = roiRegion.Row2;
            //  Col2 = roiRegion.Column2;
            double midR = (reg[0] + reg[2]) / 2.0;
            double midC = (reg[1] + reg[3]) / 2.0;
            double lenthC = (reg[3] - reg[1]); double lenthR = reg[2] - reg[0];
        
            if (lenthC > lenthR)
            {
                if (roiRegionPar.SearchDirection== -1) { Row1 = midR; Row2 = midR; Col1 = midC - lenthC / 2.0; Col2 = midC + lenthC / 2.0; }

                else { Row2 = midR; Row1 = midR; Col2 = midC - lenthC / 2.0; Col1 = midC + lenthC / 2.0; }

                par.MeasureHeight   = lenthR;



            }
            else
            {
                if (roiRegionPar.SearchDirection == -1) { Col2 = midC; Col1 = midC; Row2 = midR - lenthR / 2.0; Row1 = midR + lenthR / 2.0; }
                else { Col1 = midC; Col2 = midC; Row1 = midR - lenthR / 2.0; Row2 = midR + lenthR / 2.0; }
                par.MeasureHeight = lenthC;
            }

            // Select = PointSelect(roiRegion.scanDir);
            setPar(par);
            return true;
            //HOperatorSet.GenContourPolygonXld(out ho_LineContour, Row1.TupleConcat(Row2),
            //   Col1.TupleConcat(Col2));
            //smartWindowsCtrl1.DispObj(ho_LineContour, "cyan");

        }
        public void setPar(EdgeFindParameters roiPar)
        {
            Sigma = roiPar.Sigma;
            Threshold = roiPar.Threshold;
            Rulenums = roiPar.NumMeasures;
            Ruleheiht = roiPar.MeasureHeight;
            Rulewidth = roiPar.MeasureWidth;
            Select = roiPar.MeasureSelect;
            Transition = roiPar.Transition;
            

        }
    }
}