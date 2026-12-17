using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;

namespace Seprays.EdgeFound
{
    /// <summary>
    /// 上位机调用接口：纯算法运行入口。
    /// </summary>
   public sealed class PositionOnBoardProcess
    {
        FitLineTool fitLineToolA = new FitLineTool();
        FitLineTool fitLineToolB = new FitLineTool();
        //public string AutoSaveDir { get; set; } = @"D:\VisionRuns";
        IntersectionLinesTool lininter = new IntersectionLinesTool();
        HObject testImage;
        public HObject TestImage
        {
            get { return testImage; }
            set { testImage = value; }
        }
       public FitLineTool FitLineToolA
        {
            get { return fitLineToolA; }
            set { fitLineToolA = value; }
        }
        public FitLineTool FitLineToolB
        {
            get { return fitLineToolB; }
            set { fitLineToolB = value; }
        }
        public  void setDispCtrl(HWindow ctrl)
        {
            if (ctrl == null) return;
            lininter.DispCtrl1 = ctrl;
            fitLineToolA.DispCtrl1 = ctrl;
            fitLineToolB.DispCtrl1 = ctrl;

        }
        public void dispResutl(HWindow ctrl)
        {
            if (ctrl == null) return;
         
            lininter.dispresult(ctrl);
            //fitLineToolA.dispresult(ctrl);
            //fitLineToolB.dispresult(ctrl);

        }
        public  void setImage(HObject image)
        {
            if (image == null) return;
            testImage = image;
            //form.SetImage(testImage);

        }
        public PositionOnBoardResult Process(Bitmap testImage, PositionOnBoardPar par, bool autoSave = false)
        {
            if (testImage == null) throw new ArgumentNullException(nameof(testImage));
            if (par == null) throw new ArgumentNullException(nameof(par));
            HObject image = null;
            try
            {
                SFE_Algorithm.Bitmap2Hobject(testImage, out image);
                var res = new PositionOnBoardResult();
                fitLineToolA.Image = image; fitLineToolB.Image = image;
                fitLineToolA.RoiPar = par.LineARoi; fitLineToolB.RoiPar = par.LineBRoi;
                fitLineToolA.setPar(); fitLineToolB.setPar();
                //A线
                fitLineToolA.IsFitLine = true; fitLineToolA.IsFitPoint = true; fitLineToolA.IsRule = true;
                if (fitLineToolA.set_after())
                {
                    //res.LineA.P1.X = (float)fitLineToolA.ResultCol1.D;
                    //res.LineA.P1.Y = (float)fitLineToolA.ResultRow1.D;
                    //res.LineA.P2.X = (float)fitLineToolA.ResultCol2.D;
                    //res.LineA.P2.Y = (float)fitLineToolA.ResultRow2.D;
                    res.LineA.P1.X = (float)fitLineToolA.ResultColEx1.D;
                    res.LineA.P1.Y = (float)fitLineToolA.ResultRowEx1.D;
                    res.LineA.P2.X = (float)fitLineToolA.ResultColEx2.D;
                    res.LineA.P2.Y = (float)fitLineToolA.ResultRowEx2.D;
                    res.LineA.Success = true;

                }
                else
                {
                    res.LineA.Success = false;
                    res.Success = false;
                    res.ErrMessage = fitLineToolA.LastErrMsg;
                    return res;
                }
                //B线
                //  fitLineToolB.IsFitLine = true; fitLineToolB.IsFitPoint = true; fitLineToolB.IsRule = true;
                if (fitLineToolB.set_after())
                {

                    res.LineB.P1.X = (float)fitLineToolB.ResultColEx1.D;
                    res.LineB.P1.Y = (float)fitLineToolB.ResultRowEx1.D;
                    res.LineB.P2.X = (float)fitLineToolB.ResultColEx2.D;
                    res.LineB.P2.Y = (float)fitLineToolB.ResultRowEx2.D;

                    //res.LineB.P1.X = (float)fitLineToolB.ResultCol1.D;
                    //res.LineB.P1.Y = (float)fitLineToolB.ResultRow1.D;
                    //res.LineB.P2.X = (float)fitLineToolB.ResultCol2.D;
                    //res.LineB.P2.Y = (float)fitLineToolB.ResultRow2.D;
                    res.LineB.Success = true;

                }
                else
                {
                    res.LineB.Success = false;
                    res.Success = false;
                    res.ErrMessage = fitLineToolB.LastErrMsg;
                    return res;
                }
                //求交点
                lininter.Image = image;
                if (fitLineToolA.ResultRow1.D == 0 || fitLineToolA.ResultCol1.D == 0 || fitLineToolB.ResultRow1.D == 0 || fitLineToolB.ResultCol1.D == 0)
                {
                    res.Success = false;
                    return res;
                }

                lininter.SetLine(fitLineToolA.ResultRow1, fitLineToolA.ResultCol1, fitLineToolA.ResultRow2, fitLineToolA.ResultCol2, fitLineToolB.ResultRow1, fitLineToolB.ResultCol1, fitLineToolB.ResultRow2, fitLineToolB.ResultCol2);


                if (lininter.toolRun())
                {
                    res.LineCross.X = (float)lininter.Col.D; res.LineCross.Y = (float)lininter.Row.D;
                    res.Success = true;
                }
                else
                {
                    res.Success = false;
                    res.ErrMessage = lininter.LastErrMsg;
                    return res;
                }

                return res;

            }
            finally
           {
                image?.Dispose();
                fitLineToolA?.ReleaseObjects();
                fitLineToolB?.ReleaseObjects();
             }

            }

    }




 




}
