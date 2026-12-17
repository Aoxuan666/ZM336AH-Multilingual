using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewWindow.Model;
using HalconDotNet;

namespace Seprays.EdgeFound
{
  public   class EdgeSearchProcess
    {
        FitLine fitLine = new FitLine();
        public FitLine Fitline
        {
            get { return fitLine; }
            set { fitLine = value; }
        }

        DistancePointLineTool distancePointLine = new DistancePointLineTool();

        public DistancePointLineTool DistancePointLine
        {
            get { return distancePointLine; }
            set { distancePointLine = value; }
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
        HObject ho_Line; //结果线用于显示


        public string AutoSaveDir { get; set; } = @"D:\VisionRuns";
       
        public void setDispCtrl(HWindow ctrl)
        {
            if (ctrl == null) return;
            dispCtrl1 = ctrl;


        }
        private EdgeSearchResult processUp(HObject testImage, ref EdgeSearchPar par)
        {
            ROIRectangle1 Roi = new ROIRectangle1();
            EdgeSearchPar processPar = par.Clone();
            Roi.Column1 = par.pixPoint.X - par.roiWidthHeight.X / 2; Roi.Row1 = par.pixPoint.Y - par.roiWidthHeight.Y / 2;
            Roi.Column2 = par.pixPoint.X + par.roiWidthHeight.X / 2; Roi.Row2 = par.pixPoint.Y;
            EdgeSearchResult rst = new EdgeSearchResult();
            processPar.Caliper.SearchDirection = -1;
            rst=GetDistance(testImage, processPar, Roi);
            if (rst.Success) par.searchIndex = 0;

            return rst;

        }
        private EdgeSearchResult processDn(HObject testImage, ref EdgeSearchPar par)
        {
            ROIRectangle1 Roi = new ROIRectangle1();
            EdgeSearchPar processPar = par.Clone();
            Roi.Column1 = par.pixPoint.X - par.roiWidthHeight.X / 2; Roi.Row1 = par.pixPoint.Y;
            Roi.Column2 = par.pixPoint.X + par.roiWidthHeight.X / 2; Roi.Row2 = par.pixPoint.Y + par.roiWidthHeight.Y / 2;
            EdgeSearchResult rst = new EdgeSearchResult();
            processPar.Caliper.SearchDirection = 1;
            rst = GetDistance(testImage, processPar, Roi);
            if (rst.Success) par.searchIndex = 1;
            return rst;

        }
        private EdgeSearchResult processLeft(HObject testImage, ref EdgeSearchPar par)
        {
            ROIRectangle1 Roi = new ROIRectangle1();
            EdgeSearchPar processPar = par.Clone();
            Roi.Column1 = par.pixPoint.X - par.roiWidthHeight.X / 2; Roi.Row1 = par.pixPoint.Y - par.roiWidthHeight.Y / 2;
            Roi.Column2 = par.pixPoint.X; Roi.Row2 = par.pixPoint.Y + par.roiWidthHeight.Y / 2;
            EdgeSearchResult rst = new EdgeSearchResult();
            processPar.Caliper.SearchDirection = -1;
         
            rst = GetDistance(testImage, processPar, Roi);
            if (rst.Success) par.searchIndex = 2;
            return rst;

        }
        private EdgeSearchResult processRight(HObject testImage, ref EdgeSearchPar par)
        {
            ROIRectangle1 Roi = new ROIRectangle1();
            EdgeSearchPar processPar = par.Clone();
            Roi.Column1 = par.pixPoint.X; Roi.Row1 = par.pixPoint.Y - par.roiWidthHeight.Y / 2;
            Roi.Column2 = par.pixPoint.X + par.roiWidthHeight.X / 2; Roi.Row2 = par.pixPoint.Y + par.roiWidthHeight.Y / 2;

            EdgeSearchResult rst = new EdgeSearchResult();
            processPar.Caliper.SearchDirection = 1;
            rst = GetDistance(testImage, processPar, Roi);
            if (rst.Success) par.searchIndex = 3;
            return rst;

        }


        public EdgeSearchResult Process(Bitmap testImage, ref EdgeSearchPar par)
        {
            HObject Image = null;
            HObject GrayImage = null;
            try 
            { 

            if (testImage == null) throw new ArgumentNullException(nameof(testImage));
            if (par == null) throw new ArgumentNullException(nameof(par));
         
            HOperatorSet.GenEmptyObj(out Image); HOperatorSet.GenEmptyObj(out GrayImage);

            SFE_Algorithm.Bitmap2Hobject(testImage, out Image);
            HOperatorSet.Rgb1ToGray(Image, out GrayImage);
         
             EdgeSearchPar[] processPar = new EdgeSearchPar[4];
                //ROIRectangle1[] RoiRec = new ROIRectangle1[4];
                //RoiRec[0] = new ROIRectangle1(); RoiRec[1] =  new ROIRectangle1(); RoiRec[2] = new ROIRectangle1(); RoiRec[3] = new ROIRectangle1();
            processPar[0] = par.Clone(); processPar[1] = par.Clone(); processPar[2] = par.Clone(); processPar[3] = par.Clone();
                double[] dist = new double[4] { 99999, 99999, 99999, 99999 };
                EdgeSearchResult[] rst = new EdgeSearchResult[4];
              
                //0:up 1:dn 2:left  3:right
                //processPar[0].Caliper.SearchDirection = -1; processPar[1].Caliper.SearchDirection = 1; processPar[2].Caliper.SearchDirection =- 1; processPar[3].Caliper.SearchDirection = -1;
                if (par.searchIndex == 0) return processUp(GrayImage, ref par);
                if (par.searchIndex == 1) return processDn(GrayImage, ref par );
                if (par.searchIndex == 2) return processLeft(GrayImage, ref par);
                if (par.searchIndex == 3) return processRight(GrayImage, ref par);
                //其他的就是没有确定方向，自动搜索了，同时确定参数
                rst[0] = processUp(GrayImage, ref processPar[0]); dist[0] = rst[0].DistancePx;
                 rst[1] = processDn(GrayImage, ref processPar[1]); dist[1] = rst[1].DistancePx;
                rst[2] = processLeft(GrayImage, ref processPar[2]); dist[2] = rst[2].DistancePx;
                rst[3] = processRight(GrayImage, ref processPar[3]); dist[3] = rst[3].DistancePx;
                double minValue = dist.Min();
                int minIndex = Array.IndexOf(dist, minValue);
                par = processPar[minIndex].Clone();
                testImage?.Dispose();
                return rst[minIndex];
        }
        catch
            {
             
                return new EdgeSearchResult();
          }
            finally
           {
                GrayImage?.Dispose();
                Image?.Dispose();
                testImage?.Dispose();
             }
            }
        public  void Dispresult(EdgeSearchResult rst)
        {
            
            if (dispCtrl1 == null) return;
            if (rst == null || !rst.Success) return;
            ho_Line?.Dispose();
            HOperatorSet.SetColor(dispCtrl1, "red");
            HOperatorSet.GenEmptyObj(out ho_Line);
            HTuple hv_RowEx1, hv_ColEx1, hv_RowEx2, hv_ColEx2;
            hv_RowEx1 = rst.P1.Y; hv_ColEx1 = rst.P1.X; hv_RowEx2 = rst.P2.Y; hv_ColEx2 = rst.P2.X;
            HOperatorSet.GenContourPolygonXld(out ho_Line, hv_RowEx1.TupleConcat(hv_RowEx2),
                hv_ColEx1.TupleConcat(hv_ColEx2));
            HOperatorSet.SetLineStyle(dispCtrl1, ((new HTuple(5)).TupleConcat(5)).TupleConcat(5));
            HOperatorSet.DispObj(ho_Line, dispCtrl1);
            HOperatorSet.SetLineStyle(dispCtrl1, new HTuple());

            //distancePointLine.dispresult(ctrl);
            //fitLine.Dispresult(ctrl);


        }

        private EdgeSearchResult GetDistance(HObject grayImage, EdgeSearchPar par,ROIRectangle1 rect )
        {
           
            var res = new EdgeSearchResult();
            fitLine.Image = grayImage;
            fitLine.RoiPar = par  ;
            fitLine.ROI = rect;
            if (fitLine.set_after())
            {
                res.P1.X = (float)fitLine.ResultCol1.D;
                res.P1.Y = (float)fitLine.ResultRow1.D;
                res.P2.X = (float)fitLine.ResultCol2.D;
                res.P2.Y = (float)fitLine.ResultRow2.D;
                if (res.P1.X==0 && res.P2.X==0)
                {
                    res.DistancePx = 9999;
                    res.Success = false;
                    return res;

                }
                res.Success = true;
                 
            }
            else
            {
               
                res.Success = false;
                res.DistancePx = 9999;
                res.ErrMessage = fitLine.LastErrMsg;
                return res;
            }

            //求点线距离
            distancePointLine.Image = grayImage;
            distancePointLine.SetPar(par.pixPoint.Y, par.pixPoint.X, fitLine.ResultRow1, fitLine.ResultCol1, fitLine.ResultRow2, fitLine.ResultCol2);

            if (distancePointLine.toolRun())
            {
                res.DistancePx = (float)distancePointLine.Distance.D;
                res.Success = true;
            }
            else
            {
                res.Success = false;
                res.ErrMessage = distancePointLine.LastErrMsg;
                res.DistancePx = 999999;
            }

            return res;







           
        }
    }


}
