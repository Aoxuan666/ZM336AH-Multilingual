using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Diagnostics;
 

namespace Seprays.EdgeFound
{
    [Serializable]
    public  class DistancePointLineTool 
    {
        [NonSerialized]
        HTuple hv_rowA1;
        [NonSerialized]
        HTuple hv_colA1;
        [NonSerialized]
        HTuple hv_rowB1;
        [NonSerialized]
        HTuple hv_colB1;
        [NonSerialized]
        HTuple hv_rowB2;
        [NonSerialized]
        HTuple hv_colB2;
        [NonSerialized]
        HTuple hv_RowEx1 = null, hv_ColEx1 = null, hv_RowEx2 = null, hv_ColEx2 = null;
       
      
        #region 结果输出
        private HTuple distance, distancePp = null;
         
        public HTuple Distance
        {
            get { return distance; }
            set { distance = value; }
        }
        public bool ResultLogic { get; set; }
        #endregion
    
       
      
        [NonSerialized]
         HObject ho_Image = new  HObject();
        /// <summary>
        /// 输入图像
        /// </summary>
        public HObject Image
        {
            get { return ho_Image; }
            set { ho_Image = value; }
        }

          HTuple htRowPoint = new  HTuple();
        /// <summary>
        /// row点坐标
        /// </summary>
        public   HTuple HtRowPoint
        {
            get { return htRowPoint; }
            set { htRowPoint = value; }
        }
         HTuple htColPoint = new  HTuple();
        /// <summary>
        /// col点坐标
        /// </summary>
        public   HTuple HtColPoint
        {
            get { return htColPoint; }
            set { htColPoint = value; }
        }

        HTuple htRowLine1 = new HTuple();

        public   HTuple HtRowLine1
        {
            get { return htRowLine1; }
            set { htRowLine1 = value; }
        }
        HTuple htColLine1 = new   HTuple();

        public   HTuple HtColLine1
        {
            get { return htColLine1; }
            set { htColLine1 = value; }
        }
         HTuple htRowLine2 = new HTuple();

        public   HTuple HtRowLine2
        {
            get { return htRowLine2; }
            set { htRowLine2 = value; }
        }
          HTuple htColLine2 = new   HTuple();

        public   HTuple HtColLine2
        {
            get { return htColLine2; }
            set { htColLine2 = value; }
        }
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
        string lastErrMsg = "";
        public string LastErrMsg
        {
            get { return lastErrMsg; }

        }
        public void ini()
        {
            hv_rowA1 = new HTuple(0);
            hv_colA1 = new HTuple(0);
            hv_rowB1 = new HTuple(0);
            hv_colB1 = new HTuple(0);
            hv_rowB2 = new HTuple(0);
            hv_colB2 = new HTuple(0);
            distance = new HTuple(0);
            
        }
        public  bool toolRun()
        {
            try
            {
                lastErrMsg = "";
                ResultLogic = true;//结果
               if( hv_rowA1.D>0 && hv_rowB1.D >0)
                SetPointLine();
               else
                {
                    lastErrMsg = "测试定位设置异常或没有设置";
                    return false;
                }


                if (DispCtrl1 != null) dispresult(DispCtrl1);
                return true;

            }
            catch (HalconException ex)
            {
                lastErrMsg = ex.ToString();
                //  HTuple hv_Exception;
                ResultLogic = false;//结果异常
                return false;
            }
          
        }

         public  void dispresult(HTuple hWindow)
        {
            if (hWindow == null) return;
            try
            {
                // Local iconic variables 
                HObject ho_Arrow, ho_Contour,ho_Cross1, ho_Cross2;
                // Local control variables 
                HTuple hv_Angle = null,  hv_cenrow = null, hv_cencol = null;
                HTuple hv_Width = null, hv_Height = null;
              
                // Initialize local and output iconic variables 
                HOperatorSet.GenEmptyObj(out ho_Arrow);
                HOperatorSet.GenEmptyObj(out ho_Contour);
                HOperatorSet.GenEmptyObj(out ho_Cross1);
                HOperatorSet.GenEmptyObj(out ho_Cross2);
                HOperatorSet.GetImageSize((HObject)ho_Image , out hv_Width, out hv_Height);

           
                if (ResultLogic)
                {
                    get_cenline_point(hv_rowA1, hv_colA1, hv_rowProj, hv_colProj, out hv_Angle, out hv_cenrow, out hv_cencol);
                    SFE_Algorithm.disp_message(hWindow, "点到线间距:" + distance.TupleString("0.03f"), "image", hv_cenrow, hv_cencol, "white", "forest green");
                    HOperatorSet.SetLineWidth(hWindow, 1);
                    HOperatorSet.SetColor(hWindow, "blue");
                    HOperatorSet.SetDraw(hWindow, "margin");
                    //  HOperatorSet_Ex.set_display_font(WindowControl.HalconWindow, 12, "sans", "false", "false");//mono', 'sans', 'serif
                    SFE_Algorithm.lineLenEx(hv_rowB1, hv_colB1, hv_rowB2, hv_colB2, hv_Width, out hv_RowEx1, out hv_ColEx1, out hv_RowEx2, out hv_ColEx2);
                    ho_Contour.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Contour, hv_RowEx1.TupleConcat(hv_RowEx2),
                        hv_ColEx1.TupleConcat(hv_ColEx2));
                  
                    ho_Arrow.Dispose();
                    SFE_Algorithm.gen_arrow_contour_xld(out ho_Arrow, hv_rowA1, hv_colA1, hv_rowProj, hv_colProj,
                        hv_Height / 50, hv_Height / 50);

                    ho_Cross1.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross1, hv_rowA1, hv_colA1, hv_Height / 50, new HTuple(45).TupleRad());

                    ho_Cross2.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross2, hv_rowProj, hv_colProj, hv_Height / 50, new HTuple(45).TupleRad());

                  
                    HOperatorSet.SetLineStyle(hWindow, ((new HTuple(5)).TupleConcat(5)).TupleConcat(5));
                    HOperatorSet.DispObj(ho_Contour, hWindow);
                    HOperatorSet.SetLineStyle(hWindow, new HTuple());
                    HOperatorSet.SetColor(hWindow, "green");
                    HOperatorSet.DispObj(ho_Arrow, hWindow);
                    HOperatorSet.DispObj(ho_Cross1, hWindow);
                    HOperatorSet.DispObj(ho_Cross2, hWindow);


                    ho_Contour.Dispose();
                    ho_Arrow.Dispose();
                    ho_Cross1.Dispose();
                    ho_Cross2.Dispose();

                }
                else
                { 
                    get_cenline_point(hv_rowA1, hv_colA1, hv_rowProj, hv_colProj, out hv_Angle, out hv_cenrow, out hv_cencol);
                    // get_cenline_point(hv_rowA1, hv_colA1, hv_rowB1, hv_colB1, out hv_Angle, out hv_cenrow, out hv_cencol);
                    // HOperatorSet_Ex.disp_message(WindowControl.HalconWindow, "点到线间距:" + distance.TupleString("0.03f") + "pp:" + distancePp.TupleString("0.03f"), "image", hv_cenrow, hv_cencol, "white", "forest green");
                    SFE_Algorithm.disp_message(hWindow, "点到线间距:" + distance.TupleString("0.03f"), "image", hv_cenrow, hv_cencol, "white", "red");
                    HOperatorSet.SetLineWidth(hWindow, 1);
                    HOperatorSet.SetColor(hWindow, "red");
                    HOperatorSet.SetDraw(hWindow, "margin");
                    HTuple width, height;
                    HOperatorSet.GetImageSize((HObject)ho_Image, out width, out height);
                    SFE_Algorithm.lineLenEx(hv_rowB1, hv_colB1, hv_rowB2, hv_colB2, width, out hv_RowEx1, out hv_ColEx1, out hv_RowEx2, out hv_ColEx2);
                    ho_Contour.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Contour, hv_RowEx1.TupleConcat(hv_RowEx2),
                         hv_ColEx1.TupleConcat(hv_ColEx2));

                    ho_Arrow.Dispose();
                    SFE_Algorithm.gen_arrow_contour_xld(out ho_Arrow, hv_rowA1, hv_colA1, hv_rowProj, hv_colProj,
                        hv_Height / 50, hv_Height / 50);

                    ho_Cross1.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross1, hv_rowA1, hv_colA1, hv_Height / 50, new HTuple(45).TupleRad());

                    ho_Cross2.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross2, hv_rowProj, hv_colProj, hv_Height / 50, new HTuple(45).TupleRad());

                    HOperatorSet.DispObj(ho_Contour, hWindow);
                    HOperatorSet.DispObj(ho_Arrow, hWindow);
                    HOperatorSet.DispObj(ho_Cross1, hWindow);
                    HOperatorSet.DispObj(ho_Cross2, hWindow);


                    ho_Contour.Dispose();
                    ho_Arrow.Dispose();
                    ho_Cross1.Dispose();
                    ho_Cross2.Dispose();
                }

                
            }
            catch
            {
                lastErrMsg = "运行异常";
                //  SFE_Algorithm.disp_message(WindowControl.HalconWindow, Names + "运行异常", "image", 10, 10, "red", "false");
                ResultLogic = false;//结果异常
              
            }
         }
         public  bool set_after()
         {
             try
             {
                
             ;

                toolRun();
                if (dispCtrl1 != null)
                    dispresult(dispCtrl1);
                return true;
             
             }
             catch
             {
                
              
                return false;
             }
          }
        public  bool toolResult()
        {
            return ResultLogic;
        }
        HTuple hv_rowProj = null, hv_colProj = null;
        public void SetPar(HTuple htRowPoint, HTuple htColPoint, HTuple htRowLine1, HTuple htColLine1, HTuple htRowLine2, HTuple htColLine2)
        {
            hv_rowA1 = htRowPoint;
            hv_colA1 = htColPoint;

            hv_rowB1 = htRowLine1;
            hv_colB1 = htColLine1;
            hv_rowB2 = htRowLine2;
            hv_colB2 = htColLine2;
        }
        private void SetPointLine()
        {
            HTuple hv_rowMin = null, hv_colMin = null;
            //hv_rowA1 = htRowPoint ;
            //hv_colA1 = htColPoint ;

            //hv_rowB1 = htRowLine1 ;
            //hv_colB1 = htColLine1 ;
            //hv_rowB2 = htRowLine2 ;
            //hv_colB2 = htColLine2 ;

            //HOperatorSet_Ex.set_display_font(WindowControl.HalconWindow, 16, "mono", "true", "false");
            SFE_Algorithm.lineLenEx(hv_rowB1, hv_colB1, hv_rowB2, hv_colB2, 500, out hv_RowEx1, out hv_ColEx1, out hv_RowEx2, out hv_ColEx2);
            gen_distance_pl_point((HObject)ho_Image ,hv_rowA1, hv_colA1, hv_RowEx1, hv_ColEx1, hv_RowEx2, hv_ColEx2, out hv_rowMin, out hv_colMin, out distance);
           
            HOperatorSet.ProjectionPl(hv_rowA1, hv_colA1, hv_rowB1, hv_colB1, hv_rowB2, hv_colB2,out  hv_rowProj,out  hv_colProj);
            HOperatorSet.DistancePp(hv_rowA1, hv_colA1, hv_rowProj, hv_colProj, out distancePp);
   
        }
        void get_cenline_point(HTuple hv_Row1, HTuple hv_Column1, HTuple hv_Row2,
        HTuple hv_Column2, out HTuple hv_Angle, out HTuple hv_cenrow, out HTuple hv_cencol)
        {
            // Local iconic variables 
            // Local control variables 
            HTuple hv_Distance = null;
            // Initialize local and output iconic variables 
            HOperatorSet.AngleLx(hv_Row1, hv_Column1, hv_Row2, hv_Column2, out hv_Angle);
            HOperatorSet.DistancePp(hv_Row1, hv_Column1, hv_Row2, hv_Column2, out hv_Distance);
            hv_cenrow = hv_Row1 - ((hv_Angle.TupleSin()) * (hv_Distance/2));
            hv_cencol = hv_Column1 +((hv_Angle.TupleCos()) * (hv_Distance/2));
            HOperatorSet.TupleAbs(hv_cenrow, out hv_cenrow);
            return;
        }

        void gen_distance_pl_point(HObject ho_Image,HTuple hv_Rpoint, HTuple hv_Cpoint, HTuple hv_Row1,
            HTuple hv_Column1, HTuple hv_Row2, HTuple hv_Column2, out HTuple hv_RowMin,
            out HTuple hv_ColMin, out HTuple hv_DistanceMin)
        {
          
            // Local control variables 
            HTuple hv_Angle = null, hv_DistanceMax = null;
            HTuple hv_Deg = null;
            // Local control variables 

            HOperatorSet.AngleLx(hv_Row1, hv_Column1, hv_Row2, hv_Column2, out hv_Angle);
            HOperatorSet.DistancePs(hv_Rpoint, hv_Cpoint, hv_Row1, hv_Column1, hv_Row2, hv_Column2,
                out hv_DistanceMin, out hv_DistanceMax);
       
            HOperatorSet.TupleDeg(hv_Angle, out hv_Deg);
            hv_RowMin = ((((hv_Angle + ((new HTuple(90)).TupleRad()))).TupleSin()) * hv_DistanceMin) + hv_Rpoint;
            hv_ColMin = ((((hv_Angle + ((new HTuple(90)).TupleRad()))).TupleCos()) * hv_DistanceMin) - hv_Cpoint;
            HOperatorSet.TupleAbs(hv_ColMin, out hv_ColMin);
            return;
        }

    }
}
