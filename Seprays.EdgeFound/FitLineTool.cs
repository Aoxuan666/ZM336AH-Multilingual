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
using Language;

namespace Seprays.EdgeFound
   
{
         
   public  class FitLineTool
    {
        public EdgeRoiSettingA RoiPar = new EdgeRoiSettingA();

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
        HTuple hv_RowEx1, hv_ColEx1, hv_RowEx2, hv_ColEx2;
        public HTuple ResultRowEx1
        {
            get { return hv_RowEx1; }
            set { hv_RowEx1 = value; }
        }
        public HTuple ResultRowEx2
        {
            get { return hv_RowEx2; }
            set { hv_RowEx2 = value; }
        }
        public HTuple ResultColEx1
        {
            get { return hv_ColEx1; }
            set { hv_ColEx1 = value; }
        }
        public HTuple ResultColEx2
        {
            get { return hv_ColEx2; }
            set { hv_ColEx2 = value; }
        }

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
        public  ROIRectangle1 roiReg=new ROIRectangle1() ;//roi集合
        [NonSerialized]
        HObject ho_rake, ho_Resultline;
        public HObject ResultLine
        {
            get { return ho_Resultline; }
            set { ho_Resultline = value; }
        }
       

        ///
        /// <summary>
        /// 使用位置定位
        /// </summary>
        public bool IsFixture { get; set; }
        public bool IsRule { get; set; }
        public bool IsFitPoint { get; set; }
        public bool IsFitLine { get; set; }

        public string Polarity(int tran)
        {
            if (tran == 3)
            { return "all"; }
            else if (tran == 1)
            { return "positive"; }
            else if (tran == 2)
            { return "negative"; }
            return "all";
        }
        public string PointSelect(int sel)
        {
            if (sel == 3)
            { return "all"; }
            else if (sel == 1)
            { return "first"; }
            else if (sel == 2)
            { return "last"; }
            return "all";
        }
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


        public void ini()
        {

            IsFitLine = true;
            IsFitPoint = true;
            IsRule = true;
          //  IsMeasure = true;
            IsFixture = false;
            RoiPar.Caliper.Sigma = 1;
            RoiPar.Caliper.Threshold = 20;
            RoiPar.Caliper.NumMeasures= 30;
            RoiPar.Caliper.MeasureLength = 100;
            RoiPar.Caliper.MeasureWidth = 30;
            RoiPar.Caliper.MeasureSelect = "first";
            RoiPar.Caliper.Transition = "positive";
            RoiPar.SearchDirection = 0;
            RoiPar.Roi.X = 0; RoiPar.Roi.Y = 0; RoiPar.Roi.Width = 0; RoiPar.Roi.Height = 0;
            setPar();

        }
        public void getCheckLine(ROIRectangle1 roiRegion)
        {
            roiReg = roiRegion;
            
            HTuple reg = roiRegion.getModelData();
            if (reg.Length < 4) return;
            //  Row1 = roiRegion.Row1;
            //Col1 = roiRegion.Column1;
            //  Row2 = roiRegion.Row2;
            //  Col2 = roiRegion.Column2;
            double midR = (reg[0] + reg[2]) / 2.0;
            double midC = (reg[1] + reg[3]) / 2.0;
            double lenthC = (reg[3] - reg[1]); double lenthR = reg[2] - reg[0];
            Transition = Polarity(roiRegion.PolarDir);
            if (lenthC > lenthR)
            {
                if (roiRegion.scanDir == -1) { Row1 = midR; Row2 = midR; Col1 = midC - lenthC / 2.0; Col2 = midC + lenthC / 2.0; }

                else { Row2 = midR; Row1 = midR; Col2 = midC - lenthC / 2.0; Col1 = midC + lenthC / 2.0; }

                Ruleheiht = lenthR;
               


            }
            else
            {
                if (roiRegion.scanDir == -1) { Col2 = midC; Col1 = midC; Row2 = midR - lenthR / 2.0; Row1 = midR + lenthR / 2.0; }
                else { Col1 = midC; Col2 = midC; Row1 = midR - lenthR / 2.0; Row2 = midR + lenthR / 2.0; }
                Ruleheiht = lenthC;
            }

           // Select = PointSelect(roiRegion.scanDir);
            getPar();

            //HOperatorSet.GenContourPolygonXld(out ho_LineContour, Row1.TupleConcat(Row2),
            //   Col1.TupleConcat(Col2));
            //smartWindowsCtrl1.DispObj(ho_LineContour, "cyan");

        }

         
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
                scanDir =roi.scanDir,


            };
        }
        public  bool set_after()
        {
            try
            {

               // dispCtrl1.ClearWindow();
                 
                //smartWindowsCtrl1.viewWindow.resetWindowImage();

                if(!toolRun())
                {
                    ResultLogic = false;//结果异常
                    return (ResultLogic);
                }
                if (dispCtrl1 != null)
                    dispresult(dispCtrl1);
                ResultLogic = true;
                return ResultLogic;
            }
            catch(Exception e )
            {
             
                ResultLogic = false;//结果异常
                lastErrMsg = EdgeFoundLang.T("运行异常") + e.ToString();
                return ResultLogic; 
            }
        }
        public void setPar()
        {
            Sigma = RoiPar.Caliper.Sigma;
            Threshold = RoiPar.Caliper.Threshold;
            Rulenums = RoiPar.Caliper.NumMeasures;
            Ruleheiht = RoiPar.Caliper.MeasureLength;
            Rulewidth = RoiPar.Caliper.MeasureWidth;
            Select = RoiPar.Caliper.MeasureSelect;
            Transition = RoiPar.Caliper.Transition;
            if (roiReg != null)
            {
                // HTuple reg = roiReg.getModelData();
                if (RoiPar.SearchDirection ==EdgeSearchDirectionA.Up)
                    roiReg.scanDir =1;
                else
                    roiReg.scanDir =- 1;
                //roiReg.scanDir = ((int)RoiPar.SearchDirection);
                roiReg.Row1 = RoiPar.Roi.Y;
                roiReg.Row2 = RoiPar.Roi.Y + RoiPar.Roi.Height;
                roiReg.Column1 = RoiPar.Roi.X;
                roiReg.Column2= RoiPar.Roi.X + RoiPar.Roi.Width;
                getCheckLine(roiReg);  //roi更新了，重新获取
            }

        }
        public void getPar()
        {
             RoiPar.Caliper.Sigma = Sigma;
            RoiPar.Caliper.Threshold = Threshold;
              RoiPar.Caliper.NumMeasures= Rulenums;
              RoiPar.Caliper.MeasureLength= Ruleheiht;
              RoiPar.Caliper.MeasureWidth= Rulewidth;
              RoiPar.Caliper.MeasureSelect= Select;
              RoiPar.Caliper.Transition= Transition;
            if (roiReg != null)
            {
                if(roiReg.scanDir==-1)
                RoiPar.SearchDirection = (EdgeSearchDirectionA)0;
                else
                    RoiPar.SearchDirection = (EdgeSearchDirectionA)1;
                HTuple reg = roiReg.getModelData();

                RoiPar.Roi.Y = (float)reg[0].D;
                RoiPar.Roi.Height = (float)(reg[2].D - reg[0].D);
                RoiPar.Roi.X = (float)reg[1].D;
                RoiPar.Roi.Width = (float)(reg[3].D - reg[1].D);
            }

        }
        public bool toolRun()
        {

            //setPar();





            lastErrMsg = "";
         
            HTuple channelCnt;
            if (ho_Image == null)
            {
                lastErrMsg = EdgeFoundLang.T("请正确设置测试图片");
                return false;
            }
             
            if(ho_rake!=null)
            ho_rake.Dispose();
            //if (Arrowobj != null)
            //    Arrowobj.Dispose();
            bool ownGray = false;
            try
            {
                HOperatorSet.CountChannels(ho_Image, out channelCnt);
                if (channelCnt.I > 2)
                {
                    HOperatorSet.Rgb1ToGray(ho_Image, out testImage);
                    ownGray = true;
                }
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
                lastErrMsg = EdgeFoundLang.T("算法发生异常");
                return false;  
            }
           


            getPar();

            if (ho_Resultline != null)
            {
                ho_Resultline.Dispose();
            }
            int num = 10;
            if (Rulenums > 10)
                num = 10;
            else
                num = Rulenums;
            try {
                HTuple width, height;
                HOperatorSet.GetImageSize(ho_Image, out width, out height);
                SFE_Algorithm.pts_to_best_line(out ho_Resultline, hv_line_ResultRow, hv_line_ResultCol, num, out hv_rsultRow1, out hv_hv_rsultCol1, out hv_rsultRow2, out hv_hv_rsultCol2);
                SFE_Algorithm.lineLenEx(hv_rsultRow1, hv_hv_rsultCol1, hv_rsultRow2, hv_hv_rsultCol2, width, out hv_RowEx1, out hv_ColEx1, out hv_RowEx2, out hv_ColEx2);

            }
            catch (HalconException ex)
            {

                lastErrMsg = ex.ToString();

                 
                  ResultLogic = false;//结果异常
                return false;

            }

            finally
           {

                if (ownGray)

                {

                    testImage?.Dispose();

                    testImage = null;

                }

            }



            return true;
        }
        public  void dispresult(HTuple hWindow)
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
                lastErrMsg = EdgeFoundLang.T("显示结果发生异常");
                //  HSystem.SetSystem("flush_graphic", "true");
                //    SFE_Algorithm.disp_message(WindowControl.HalconWindow, Names + "运行异常", "image", 10, 10, "red", "false");
                ResultLogic = false;//结果异常
               // HSystem.SetSystem("flush_graphic", "false");
            }
        }
        public void ReleaseObjects()
       {
           ho_rake?.Dispose();
           ho_rake = null;
          ho_Resultline?.Dispose();
           ho_Resultline = null;
        }

}
}