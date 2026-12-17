using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Diagnostics;
using SmartWindowsCtrls;
using Language;

namespace Seprays.EdgeFound
{
    [Serializable]
    public class IntersectionLinesTool
    {

        [NonSerialized]
        HTuple hv_rowA1;
        [NonSerialized]
        HTuple hv_colA1;
        [NonSerialized]
        HTuple hv_rowA2;
        [NonSerialized]
        HTuple hv_colA2;
        [NonSerialized]
        HTuple hv_rowB1;
        [NonSerialized]
        HTuple hv_colB1;
        [NonSerialized]
        HTuple hv_rowB2;
        [NonSerialized]
        HTuple hv_colB2;

        #region 结果输出
        [NonSerialized]
        private HTuple hv_row, hv_col, hv_isOverlapping;

        public HTuple Row
        {
            get { return hv_row; }
            set { hv_row = value; }
        }


        public HTuple Col
        {
            get { return hv_col; }
            set { hv_col = value; }
        }


        public bool ResultLogic { get; set; }
        [NonSerialized]
        string lastErrMsg = "";
        public string LastErrMsg
        {
            get { return lastErrMsg; }

        }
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

        [NonSerialized]
        HObject ho_Image = new HObject();
        /// <summary>
        /// 输入图像
        /// </summary>
        public HObject Image
        {
            get { return ho_Image; }
            set { ho_Image = value; }
        }

     
        public void ini()
        {
            hv_rowA1 =new HTuple(0);
            hv_colA1 = new HTuple(0);
            hv_rowA2 = new HTuple(0);
            hv_colA2 = new HTuple(0);
            hv_rowB1 = new HTuple(0);
            hv_colB1 = new HTuple(0);
            hv_rowB2 = new HTuple(0);
            hv_colB2 = new HTuple(0);

        }


        /// <summary>
        /// 设置2条线
        /// </summary>
        public void SetLine(HTuple rowA1, HTuple colA1, HTuple rowA2, HTuple colA2, HTuple rowB1, HTuple colB1, HTuple rowB2, HTuple colB2)
        {
            ResultLogic = true;//结果
            hv_rowA1 = rowA1; hv_colA1 = colA1; hv_rowA2 = rowA2; hv_colA2 = colA2; hv_rowB1 = rowB1; hv_colB1 = colB1; hv_rowB2 = rowB2; hv_colB2 = colB2;
        }
        public bool toolRun()
        {
            lastErrMsg = "";
            if ((hv_colA1.D ==0 && hv_rowB1.D ==0)||(hv_colA2.D == 0 && hv_rowB2.D==0))
            {
                lastErrMsg = EdgeFoundLang.T("直线坐标参数异常");
                return false;
            }

      
            try
            {
                ResultLogic = true;//结果
                if (dispCtrl1 != null)
                {
                    HOperatorSet.SetColor(dispCtrl1, "green");
                    HOperatorSet.DispLine(dispCtrl1, hv_rowA1, hv_colA1, hv_rowA2, hv_colA2);
                    HOperatorSet.DispLine(dispCtrl1, hv_rowB1, hv_colB1, hv_rowB2, hv_colB2);
                 
                }
                HOperatorSet.IntersectionLines(hv_rowA1, hv_colA1, hv_rowA2, hv_colA2, hv_rowB1, hv_colB1, hv_rowB2, hv_colB2, out hv_row, out hv_col, out hv_isOverlapping);
                if (dispCtrl1 != null)
                    dispresult(dispCtrl1);
                return true;
            }
         

            catch (HalconException ex)
            {             
                lastErrMsg = ex.ToString();
               ResultLogic = false;//结果异常
                return false;
            }

        }
        public  void dispresult(HTuple hWindow)
        {
            HObject ho_cross = null;
            HObject ho_ContourA = null;
            HObject ho_ContourB = null;
            if (hWindow == null) return;
            try
            {
                HTuple width, height;
                HOperatorSet.GetImageSize(ho_Image, out width, out height);
                HTuple hv_RowAEx1, hv_ColAEx1, hv_RowAEx2, hv_ColAEx2, hv_RowBEx1, hv_ColBEx1, hv_RowBEx2, hv_ColBEx2; 

                if (ResultLogic)
                {
                    HOperatorSet.SetColor(hWindow, "blue");
                    SFE_Algorithm.lineLenEx(hv_rowA1, hv_colA1, hv_rowA2, hv_colA2, width, out hv_RowAEx1, out hv_ColAEx1, out hv_RowAEx2, out hv_ColAEx2);
                    HOperatorSet.GenContourPolygonXld(out ho_ContourA, hv_RowAEx1.TupleConcat(hv_RowAEx2), hv_ColAEx1.TupleConcat(hv_ColAEx2));

                    SFE_Algorithm.lineLenEx(hv_rowB1, hv_colB1, hv_rowB2, hv_colB2, width, out hv_RowBEx1, out hv_ColBEx1, out hv_RowBEx2, out hv_ColBEx2);
                    HOperatorSet.GenContourPolygonXld(out ho_ContourB, hv_RowBEx1.TupleConcat(hv_RowBEx2), hv_ColBEx1.TupleConcat(hv_ColBEx2));
                    HOperatorSet.SetLineStyle(hWindow, ((new HTuple(5)).TupleConcat(5)).TupleConcat(5));
                    HOperatorSet.DispObj(ho_ContourA, hWindow);
                    HOperatorSet.DispObj(ho_ContourB, hWindow);
                    HOperatorSet.SetLineStyle(hWindow, new HTuple());

                    SFE_Algorithm.disp_message(hWindow, EdgeFoundLang.T("两线交点") + "\n"  + "X:"  + hv_col.TupleString("0.03f") + "  Y:" + hv_row.TupleString("0.03f") , "image", hv_row + 30, hv_col, "white", "forest green");
                    HOperatorSet.SetColor(hWindow, "red");
                    HOperatorSet.GenCrossContourXld(out ho_cross, hv_row, hv_col, 50, 0);
                    HOperatorSet.DispObj(ho_cross, hWindow);
                    ho_cross.Dispose();
                    ho_ContourA.Dispose();
                    ho_ContourB.Dispose();
                }
                else
                {
                    //SFE_Algorithm.disp_message(smartWindowsCtrl1.getHWindowControl().HalconWindow, "两线交点" + "\n" + "X:" + "\n" + hv_col.TupleString("0.03f") + "Y:" + hv_row.TupleString("0.03f"), "image", hv_row + 50, hv_col, "white", "forest green");
                    //HOperatorSet.SetColor(smartWindowsCtrl1.getHWindowControl().HalconWindow, "green");
                    //HOperatorSet.GenCrossContourXld(out ho_cross, hv_row, hv_col, 50, 0);
                    //HOperatorSet.DispObj(ho_cross, smartWindowsCtrl1.getHWindowControl().HalconWindow);
                    ho_cross?.Dispose();
                    ho_ContourA?.Dispose();
                    ho_ContourB?.Dispose();
                }
             
            }

            catch
            {
               // HOperatorSet_Ex.disp_message(WindowControl.HalconWindow, Names + "运行异常", "image", 10, 10, "red", "false");
                lastErrMsg = EdgeFoundLang.T("运行异常");
                ResultLogic = false;//结果异常
             
            }
        }

        public bool toolResult()
        {
            return ResultLogic;
        }
     
     
    }
}
