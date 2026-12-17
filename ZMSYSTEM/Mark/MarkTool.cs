using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ZMSYSTEM.UI;
using Seprays.EdgeFound;
using Seprays.MarkVision;
namespace ZMSYSTEM.Mark
{
    public  class MarkTool
    {
        private static  PointF BaseMarkPoint;
        private static  double Score;
        /// <summary>
        /// 相机X方向分辨率
        /// </summary>
        private static float ResolutionX = 0.00905f;
        /// <summary>
        /// 相机Y方向分辨率
        /// </summary>
        private static float ResolutionY = 0.00905f;
        #region mark点操作

        /// <summary>
        /// mark点查找
        /// </summary>
        /// <param name="platindex"></param>
        /// <param name="MI"></param>
        /// <param name="ob"></param>
        /// <returns></returns>
        public static bool FindMark(int platindex, int MI, object ob)
        {
            int err = 0;
            PointF MarkPoint=new PointF(0,0);
            //double Score;
            Bitmap ho_ImageMark = null;
            float curpos = 0;
            int nAxis = 0;
            ThreadParam threadParam = ob as ThreadParam;
            double minScore = 30;
            MyRect rect = new MyRect();
            Seprays.Vision.MarkSearchType type = Seprays.Vision.MarkSearchType.Template;
            int Template = 5;
            int MatchedFilter = 2;
            float radius = 0;
         
            MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (MainWindow.cameraPage.lineA.Visibility ==Visibility.Visible)
                MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                
            }));
           
            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && platindex == 2)
            {
                ResolutionX = global.systemParameter.ResolutionX2;
                ResolutionY = global.systemParameter.ResolutionY2;
            }
            if (platindex == 1)
            {
                minScore = global.leftParameter.MinScore;
                type = (Seprays.Vision.MarkSearchType)((int)global.leftParameter.markType);
                Template = global.leftParameter.TemplateFiltering;
                MatchedFilter = global.leftParameter.MatchedFilter;
                //需确认 当前位置是否要添加 防呆mark 点得分标准
                //if(threadParam.CurMarkIndex == -1)
                //{
                //    minScore = global.leftParameter.MinScore;
                //}
                switch (threadParam.CurMarkIndex)
                {
                    case 1:
                        if (global.leftParameter.ImageMark1 == null || MI < 0 || MI >= global.leftParameter.ImageMark1.Length || global.leftParameter.ImageMark1[MI] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.leftParameter.ImageMark1[MI].Clone();
                        rect = (global.leftParameter.SearchRectangle1 != null && MI < global.leftParameter.SearchRectangle1.Length && global.leftParameter.SearchRectangle1[MI] != null && global.leftParameter.SearchRectangle1[MI].Width > 0 && global.leftParameter.SearchRectangle1[MI].Height > 0)
                            ? global.leftParameter.SearchRectangle1[MI]
                            : threadParam.SerachRectangle;
                        radius = (global.leftParameter.CircleRadius1 != null && MI < global.leftParameter.CircleRadius1.Length && global.leftParameter.CircleRadius1[MI] > 0)
                            ? global.leftParameter.CircleRadius1[MI]
                            : threadParam.rectangle.Width / 2;
                        break;
                    case 2:
                        if (global.leftParameter.ImageMark2 == null || MI < 0 || MI >= global.leftParameter.ImageMark2.Length || global.leftParameter.ImageMark2[MI] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.leftParameter.ImageMark2[MI].Clone();
                        rect = (global.leftParameter.SearchRectangle2 != null && MI < global.leftParameter.SearchRectangle2.Length && global.leftParameter.SearchRectangle2[MI] != null && global.leftParameter.SearchRectangle2[MI].Width > 0 && global.leftParameter.SearchRectangle2[MI].Height > 0)
                            ? global.leftParameter.SearchRectangle2[MI]
                            : threadParam.SerachRectangle;
                        radius = (global.leftParameter.CircleRadius2 != null && MI < global.leftParameter.CircleRadius2.Length && global.leftParameter.CircleRadius2[MI] > 0)
                            ? global.leftParameter.CircleRadius2[MI]
                            : threadParam.rectangle.Width / 2;
                        break;
                    case 3:
                        if (global.leftParameter.FoolProofImageMark == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.leftParameter.FoolProofImageMark.Clone();
                        rect = (global.leftParameter.SearchRectangle3 != null && global.leftParameter.SearchRectangle3.Width > 0 && global.leftParameter.SearchRectangle3.Height > 0)
                            ? global.leftParameter.SearchRectangle3
                            : threadParam.SerachRectangle;
                        radius = global.leftParameter.CircleRadius3 > 0
                            ? global.leftParameter.CircleRadius3
                            : threadParam.rectangle.Width / 2;
                        break;
                }
            }
            else if (platindex == 2)
            {
                minScore = global.rightParameter.MinScore;
                type = (Seprays.Vision.MarkSearchType)((int)global.rightParameter.markType);
                Template = global.rightParameter.TemplateFiltering;
                MatchedFilter = global.rightParameter.MatchedFilter;
                //需确认 当前位置是否要添加 防呆mark 点得分标准
                //if(threadParam.CurMarkIndex == -1)
                //{
                //    minScore = global.leftParameter.MinScore;
                //}
                switch (threadParam.CurMarkIndex)
                {
                    case 1:
                        if (global.rightParameter.ImageMark1 == null || MI < 0 || MI >= global.rightParameter.ImageMark1.Length || global.rightParameter.ImageMark1[MI] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.rightParameter.ImageMark1[MI].Clone();
                        rect = (global.rightParameter.SearchRectangle1 != null && MI < global.rightParameter.SearchRectangle1.Length && global.rightParameter.SearchRectangle1[MI] != null && global.rightParameter.SearchRectangle1[MI].Width > 0 && global.rightParameter.SearchRectangle1[MI].Height > 0)
                            ? global.rightParameter.SearchRectangle1[MI]
                            : threadParam.SerachRectangle;
                        radius = (global.rightParameter.CircleRadius1 != null && MI < global.rightParameter.CircleRadius1.Length && global.rightParameter.CircleRadius1[MI] > 0)
                            ? global.rightParameter.CircleRadius1[MI]
                            : threadParam.rectangle.Width / 2;
                        break;
                    case 2:
                        if (global.rightParameter.ImageMark2 == null || MI < 0 || MI >= global.rightParameter.ImageMark2.Length || global.rightParameter.ImageMark2[MI] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.rightParameter.ImageMark2[MI].Clone();
                        rect = (global.rightParameter.SearchRectangle2 != null && MI < global.rightParameter.SearchRectangle2.Length && global.rightParameter.SearchRectangle2[MI] != null && global.rightParameter.SearchRectangle2[MI].Width > 0 && global.rightParameter.SearchRectangle2[MI].Height > 0)
                            ? global.rightParameter.SearchRectangle2[MI]
                            : threadParam.SerachRectangle;
                        radius = (global.rightParameter.CircleRadius2 != null && MI < global.rightParameter.CircleRadius2.Length && global.rightParameter.CircleRadius2[MI] > 0)
                            ? global.rightParameter.CircleRadius2[MI]
                            : threadParam.rectangle.Width / 2;
                        break;
                    case 3:
                        if (global.rightParameter.FoolProofImageMark == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.rightParameter.FoolProofImageMark.Clone();
                        rect = (global.rightParameter.SearchRectangle3 != null && global.rightParameter.SearchRectangle3.Width > 0 && global.rightParameter.SearchRectangle3.Height > 0)
                            ? global.rightParameter.SearchRectangle3
                            : threadParam.SerachRectangle;
                        radius = global.rightParameter.CircleRadius3 > 0
                            ? global.rightParameter.CircleRadius3
                            : threadParam.rectangle.Width / 2;
                        break;
                }
            }
            if (ho_ImageMark == null)
            {
                return false;
            }
            //待添加 ho_ImageMark 判断 是否制作mark点样式
            //global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out MarkPoint, out Score, ho_ImageMark);

            //新的检测方式
            MarkParameter parameter = new MarkParameter();
            parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
            parameter.Mark = (Bitmap)ho_ImageMark.Clone();
            parameter.ImgRect = threadParam.rectangleView;
            parameter.Rectangle = rect;
            parameter.radius = radius;
            parameter.type = type;//临时固定写法
            parameter.Template = Template;
            parameter.MachTemplate = MatchedFilter;
            //20260525
            bool rst = false;
            string msg = "";
            if (type == Seprays.Vision.MarkSearchType.FinfBoard)
            {
                PositionOnBoardResult restult = new PositionOnBoardResult();
                PositionOnBoard positionOnBoard = new PositionOnBoard();
                PositionOnBoardPar boardPar = null;
                if (platindex == 1)
                {
                    if (threadParam.CurMarkIndex == 1 && global.leftParameter.postitionBoardMark1 != null)
                        boardPar = global.leftParameter.postitionBoardMark1[MI];
                    else if (threadParam.CurMarkIndex == 2 && global.leftParameter.postitionBoardMark2 != null)
                        boardPar = global.leftParameter.postitionBoardMark2[MI];
                }
                else if (platindex == 2)
                {
                    if (threadParam.CurMarkIndex == 1 && global.rightParameter.postitionBoardMark1 != null)
                        boardPar = global.rightParameter.postitionBoardMark1[MI];
                    else if (threadParam.CurMarkIndex == 2 && global.rightParameter.postitionBoardMark2 != null)
                        boardPar = global.rightParameter.postitionBoardMark2[MI];
                }
                if (boardPar != null)
                {
                    restult = positionOnBoard.RunInspection(parameter.Image, boardPar);
                }
                rst = restult.Success;
                MarkPoint = restult.LineCross;
                if (rst && restult.LineA != null && restult.LineB != null)
                {
                    MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        MainWindow.cameraPage.ShowMarkDoubleLine(restult.LineA, restult.LineB, true);
                    }));
                }
            }
            else
            {
                if (type == Seprays.Vision.MarkSearchType.Template || type == Seprays.Vision.MarkSearchType.Template_Circle)
                {
                    FindResult result = new FindResult();
                    global.vision.FindShape(parameter, ref result);
                    MarkPoint = result.ModelPoint; //临时写法
                    MainWindow.mainWindow.MainScore(result.Score);
                     msg = string.Format(@"Mark Score:{0}  Limit:{1}", (result.Score * 100).ToString("F4"), minScore);
                    Common.Common.WriteMessage(true, "MarkTool", "FindMark", 0, msg);
                    rst = (result.Score * 100 > minScore);
                    result.Dispose();
                }
                else if(type== Seprays.Vision.MarkSearchType.Template_Mask)
                {
                    MarkLocateResult resultMarkLoc = new MarkLocateResult();
                    MarkLocatorSdk markJob = new MarkLocatorSdk();
                    MarkLocateJob job = null;
                    if (platindex == 1)
                    {
                        if (threadParam.CurMarkIndex == 1 && global.leftParameter.VisionMarkJobMark1 != null)
                            job = global.leftParameter.VisionMarkJobMark1[MI];
                        else if (threadParam.CurMarkIndex == 2 && global.leftParameter.VisionMarkJobMark2 != null)
                            job = global.leftParameter.VisionMarkJobMark2[MI];
                    }
                    else if (platindex == 2)
                    {
                        if (threadParam.CurMarkIndex == 1 && global.rightParameter.VisionMarkJobMark1 != null)
                            job = global.rightParameter.VisionMarkJobMark1[MI];
                        else if (threadParam.CurMarkIndex == 2 && global.rightParameter.VisionMarkJobMark2 != null)
                            job = global.rightParameter.VisionMarkJobMark2[MI];
                    }
                    if (job != null)
                    {
                        resultMarkLoc = markJob.RunInspection(parameter.Image, job, true);
                        MarkPoint = resultMarkLoc.ModelPoint;
                        MainWindow.mainWindow.MainScore(resultMarkLoc.Score);
                        msg = string.Format(@"Mark Score:{0}  Limit:{1}", (resultMarkLoc.Score * 100).ToString("F4"), minScore);
                        Common.Common.WriteMessage(true, "MarkTool", "FindMark", 0, msg);
                        rst = (resultMarkLoc.Score * 100 > minScore);
                    }
                }
              
            }

            if (rst)
            {
                if (platindex == 1)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            nAxis = global.LCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.CurMarkPoint1.X = Convert.ToSingle((curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
                            nAxis = global.LPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.CurMarkPoint1.Y = Convert.ToSingle((curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY).ToString("F3"));
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;

                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);

                            }));
                            Thread.Sleep(200);
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            }));
                            break;
                        case 2:
                            nAxis = global.LCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            global.leftParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            nAxis = global.LPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            global.leftParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));
                            Thread.Sleep(200);
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            }));
                            break;

                        case 3:
                            nAxis = global.LCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.CurMarkPoint3.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            nAxis = global.LPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            global.leftParameter.CurMarkPoint3.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));
                            Thread.Sleep(200);
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            }));
                            break;
                    }
                }
                else if (platindex == 2)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            nAxis = global.RCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint1.X = Convert.ToSingle((curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint1.X = Convert.ToSingle((curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
                            }
                            nAxis = global.RPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.rightParameter.CurMarkPoint1.Y = Convert.ToSingle((curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY).ToString("F3"));

                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));
                            Thread.Sleep(200);
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            }));
                            break;
                        case 2:
                            nAxis = global.RCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint2.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            nAxis = global.RPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.rightParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;

                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));
                            Thread.Sleep(200);
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            }));
                            break;


                        case 3:
                            nAxis = global.RCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint3.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint3.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            nAxis = global.RPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            global.rightParameter.CurMarkPoint3.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));
                            Thread.Sleep(200);
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            }));
                            break;
                    }
                }
                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();

                }
                if (threadParam.ho_Image != null)
                {
                    threadParam.ho_Image.Dispose();

                }
                // result.Dispose();
                return true;
            }
            if (ho_ImageMark != null)
            {
                ho_ImageMark.Dispose();

            }
            if (threadParam.ho_Image != null)
            {
                threadParam.ho_Image.Dispose();

            }
            //  result.Dispose();
            return false;
        }

        private static readonly object _markObj = new object();

        /// <summary>
        /// 查找测试MARK点
        /// </summary>
        /// <param name="plantindex"></param>
        /// <param name="markindex"></param>
        /// <param name="mi"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool MarkPointSearch(int plantindex, int markindex, int mi, ref string msg)
        {
            PointF baseM1 = (global.CurrPlat.PlatName == 1)
                                  ? global.leftParameter.BaseMarkPoint1[mi]
                                  : global.rightParameter.BaseMarkPoint1[mi];
            PointF curM1 = (global.CurrPlat.PlatName == 1)
                ? global.leftParameter.CurMarkPoint1
                : global.rightParameter.CurMarkPoint1;

            PointF baseM2 = (global.CurrPlat.PlatName == 1)
                ? global.leftParameter.BaseMarkPoint2[mi]
                : global.rightParameter.BaseMarkPoint2[mi];
            PointF curM2 = (global.CurrPlat.PlatName == 1)
                ? global.leftParameter.CurMarkPoint2
                : global.rightParameter.CurMarkPoint2;

            string platNameStr = (global.CurrPlat.PlatName == 1) ? "左平台" : "右平台";
            lock (_markObj)
            {
                float dst = 0;
                try
                {
                    Bitmap ho_Image = null;
                    MainWindow.cameraPage.GetHobjectImage(plantindex, ref ho_Image);
                    ThreadParam threadParam = new ThreadParam();
                    threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                    if (ho_Image != null)
                    {
                        ho_Image.Dispose();
                       
                    }

                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        threadParam.rectangleView.X = 0;
                        threadParam.rectangleView.Y = 0;
                        threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                        threadParam.CurMarkIndex = markindex;
                    }));
                    if (FindMark(plantindex, mi, threadParam))
                    {
                        float dstX = 0;
                        float dstY = 0;
                        if (plantindex == 1)
                        {
                            if (markindex == 1)
                            {
                                dstX = Math.Abs(global.leftParameter.CurMarkPoint1.X - global.leftParameter.BaseMarkPoint1[mi].X);
                                dstY = Math.Abs(global.leftParameter.CurMarkPoint1.Y - global.leftParameter.BaseMarkPoint1[mi].Y);
                            }
                            else if (markindex == 2)
                            {
                                dstX = Math.Abs(global.leftParameter.CurMarkPoint2.X - global.leftParameter.BaseMarkPoint2[mi].X);
                                dstY = Math.Abs(global.leftParameter.CurMarkPoint2.Y - global.leftParameter.BaseMarkPoint2[mi].Y);
                            }
                            else if (markindex == 3)
                            {
                                dstX = Math.Abs(global.leftParameter.CurMarkPoint3.X - global.leftParameter.FoolProofPoint.X);
                                dstY = Math.Abs(global.leftParameter.CurMarkPoint3.Y - global.leftParameter.FoolProofPoint.Y);
                            }
                        }
                        else
                        {
                            if (markindex == 1)
                            {
                                dstX = Math.Abs(global.rightParameter.CurMarkPoint1.X - global.rightParameter.BaseMarkPoint1[mi].X);
                                dstY = Math.Abs(global.rightParameter.CurMarkPoint1.Y - global.rightParameter.BaseMarkPoint1[mi].Y);
                            }
                            else if (markindex == 2)
                            {
                                dstX = Math.Abs(global.rightParameter.CurMarkPoint2.X - global.rightParameter.BaseMarkPoint2[mi].X);
                                dstY = Math.Abs(global.rightParameter.CurMarkPoint2.Y - global.rightParameter.BaseMarkPoint2[mi].Y);
                            }
                            else if (markindex == 3)
                            {
                                dstX = Math.Abs(global.rightParameter.CurMarkPoint3.X - global.rightParameter.FoolProofPoint.X);
                                dstY = Math.Abs(global.rightParameter.CurMarkPoint3.Y - global.rightParameter.FoolProofPoint.Y);
                            }
                        }

                        dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                        bool withinLimit = dst <= global.systemParameter.MarkDeviationUpperLimit;

                      //  msg = string.Format(@"Mark Offset X:{0}  Y:{1}", dstX, dstY);
                      if(markindex==1)
                        msg =string.Format("-->[{0}][组{1}] 标靶测试 Mark1{2} | 当前坐标(X:{3:F3}, Y:{4:F3}) | 原始坐标(X:{5:F3}, Y:{6:F3}) | 对比差值(ΔX:{7:+0.000;-0.000;0.000}, ΔY:{8:+0.000;-0.000;0.000}, 距离:{9:F3}mm, 上限:{10:F3}mm)",
                                      platNameStr, mi + 1, withinLimit ? "成功" : "偏差超限",
                                       curM1.X, curM1.Y, baseM1.X, baseM1.Y,
                                       dstX, dstY, dst, global.systemParameter.MarkDeviationUpperLimit);
                      else if(markindex == 2)
                            msg = string.Format("-->[{0}][组{1}] 标靶测试 Mark2{2} | 当前坐标(X:{3:F3}, Y:{4:F3}) | 原始坐标(X:{5:F3}, Y:{6:F3}) | 对比差值(ΔX:{7:+0.000;-0.000;0.000}, ΔY:{8:+0.000;-0.000;0.000}, 距离:{9:F3}mm, 上限:{10:F3}mm)",
                                     platNameStr, mi + 1, withinLimit ? "成功" : "偏差超限",
                                      curM2.X, curM2.Y, baseM2.X, baseM2.Y,
                                      dstX, dstY, dst, global.systemParameter.MarkDeviationUpperLimit);

                        Common.Common.WriteMessage(true, "MarkTool", "MarkPointSearch", 0, msg);
                        if (dst <= global.systemParameter.MarkDeviationUpperLimit)
                        {
                            return true;
                        }
                        else
                        {
                            msg = Lang.T("Mark点偏差值大于设定上限！\r\n设定值：") + global.systemParameter.MarkDeviationUpperLimit.ToString("f3") + Lang.T("mm 偏差值：") + dst.ToString("f3") + "mm";

                            return false;
                        }
                    }
                    else
                    {
                        if (threadParam.ho_Image != null)
                        {
                            threadParam.ho_Image.Dispose();
                           
                        }
                        msg = Lang.T("Mark点寻找失败！");

                        return false;
                    }
                }
                catch
                {
                    msg = Lang.T("Mark点寻找异常！");
                    return false;
                }
            }
        }

        /// <summary>
        /// 换刀时查找刀具mark点
        /// </summary>
        /// <param name="index"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static EventReturnType  FindCutterMark(int index, ref int err)
        {
            int reset = 0;
            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && index == 2)
            {
                ResolutionX = global.systemParameter.ResolutionX2;
                ResolutionY = global.systemParameter.ResolutionY2;
            }

        AGAIN:
            Bitmap ho_Image = null;
            MainWindow.cameraPage.GetHobjectImage(index, ref ho_Image);
            if (index == 1)
            {
                global.LCut.OffsetX = 0;
                global.LCut.OffsetY = 0;
            }
            else
            {
                global.RCut.OffsetX = 0;
                global.RCut.OffsetY = 0;
            }
            if (ho_Image == null)
            {
                err = -201;
                return EventReturnType.False;
            }

            MyRect myrect = new MyRect();
            myrect.X = 0;
            myrect.Y = 0;
            float VWidth = 0;
            float VHeight = 0;
            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                VWidth = (float)MainWindow.cameraPage.canvas.Width;
                VHeight = (float)MainWindow.cameraPage.canvas.Height;
                myrect.Width = (float)MainWindow.cameraPage.canvas.Width;
                myrect.Height = (float)MainWindow.cameraPage.canvas.Height;
            }));


            try
            {
                int cn = 0;
                double minScore = 30;
                if(global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    if( index == 1)
                    {
                        if(global.systemParameter.LeftCutterNumber >0)
                        {
                            cn = global.systemParameter.platCutterNum - global.systemParameter.LeftCutterNumber;
                            minScore = global.systemParameter.LeftMinScore;
                        }
                        else
                        {
                            err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                            return EventReturnType.False;
                        }
                    }
                    else
                    {
                        if (global.systemParameter.RightCutterNumber > 0)
                        {
                            cn =10 + global.systemParameter.platCutterNum - global.systemParameter.RightCutterNumber;
                            minScore = global.systemParameter.RightMinScore;
                        }
                        else
                        {
                            err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                            return EventReturnType.False;
                        }
                    }
                }
                else
                {
                    if (global.systemParameter.LeftCutterNumber > 0)
                    {
                        cn = global.systemParameter.platCutterNum - global.systemParameter.LeftCutterNumber;
                        minScore = global.systemParameter.LeftMinScore;

                    }
                    else if(global.systemParameter.RightCutterNumber > 0)
                    {
                        cn = 10 + global.systemParameter.platCutterNum - global.systemParameter.RightCutterNumber;
                        minScore = global.systemParameter.RightMinScore;
                    }
                    else
                    {
                        err = (int)SystemErr.Err_Cutter_Inventory_Failed;
                        return EventReturnType.False;
                    }
                }

                Bitmap ImageCutter = (Bitmap)global.systemParameter.ImageCutter[cn].Clone();
               // global.vision.FindShape(ho_Image, myrect, out BaseMarkPoint, out Score, ImageCutter);
                //新的检测方式
                MarkParameter parameter = new MarkParameter();
                parameter.Image = (Bitmap)ho_Image.Clone();
                //parameter.Mark = (Bitmap)ImageCutter.Clone();
              

                parameter.ImgRect = myrect;
                parameter.Rectangle = global.systemParameter.SearchRectangle[cn];
                parameter.radius = global.systemParameter.CircleRadius[cn];
                parameter.type = Seprays.Vision.MarkSearchType.Template_Circle;//临时固定写法
                parameter.Template = 10;
                parameter.MachTemplate = 8;
                FindResult findResult = new FindResult();
                if (parameter.type == Seprays.Vision.MarkSearchType.Template || parameter.type == Seprays.Vision.MarkSearchType.Template_Circle)
                {
                    parameter.Mark = (Bitmap)ImageCutter.Clone();
                }


                global.vision.FindShape(parameter, ref findResult);

                BaseMarkPoint = findResult.CirclePoint; //临时写法
                Score = findResult.Score;
                findResult.Dispose();


                MainWindow.mainWindow.MainScore(Score);
                string msg = string.Format(@"Mark Score:{0}  Limit:{1}", Score * 100, minScore);
                Common.Common.WriteMessage(true, "MarkTool", "FindCutterMark", 0, msg);
                int width = ImageCutter.Width;
                int heigth = ImageCutter.Height;
                if (Score * 100 > minScore)
                {
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                        MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                        MainWindow.cameraPage.Markrect.Visibility = Visibility.Visible;
                        PointF pointF = new PointF();
                        pointF.X = BaseMarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                        pointF.Y = BaseMarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                        Canvas.SetLeft(MainWindow.cameraPage.Markrect, pointF.X);
                        Canvas.SetTop(MainWindow.cameraPage.Markrect, pointF.Y);
                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
                    }));
                    Thread.Sleep(200);
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                        MainWindow.cameraPage.Markrect.Visibility = Visibility.Hidden;
                    }));
                    float dstX = (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                    float dstY = (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                    if (index == 1)
                    {
                        global.LCut.OffsetX = dstX;
                        global.LCut.OffsetY = dstY;
                    }
                    else
                    {
                        global.RCut.OffsetX = dstX;
                        global.RCut.OffsetY = dstY;
                    }

                    float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                    msg = string.Format(@"Mark Offset X:{0}  Y:{1}", dstX, dstY);
                    Common.Common.WriteMessage(true, "MarkTool", "FindCutterMark", 0, msg);
                    if (ho_Image != null)
                    {
                        ho_Image.Dispose();
                       
                    }
                    if (ImageCutter != null)
                    {
                        ImageCutter.Dispose();
                       
                    }
                    if (global.systemParameter.CutterPosOffsetCheck)
                    {
                        if (dst <= global.systemParameter.CutterPosOffset)
                            return EventReturnType.True;
                        else
                        {
                            if (!global.IsOnLine && reset < 1)
                            {
                                reset++;
                                Common.Common.LightingControlAndBuzzer(true, false, false, 2, ref err);
                                MessageResult result = Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("铣刀安装偏差过大，请确认是否需要重新安装过后继续换刀操作。点击 YES 继续更换当前铣刀 点击 Turn 跳过  点击 NO 停止换刀。"), MessageButton.Turn, MessageLevel.Warn);
                                Common.Common.LightingControlAndBuzzer(false, true, false, 0, ref err);
                                if (result.Type == ResultType.Yes)
                                {
                                    goto AGAIN;
                                }
                                else if (result.Type == ResultType.No)
                                {
                                  return  EventReturnType.End;
                                }
                                else if (result.Type == ResultType.Turn)
                                {
                                   return EventReturnType.False;
                                }
                            }
                            return EventReturnType.False;
                        }
                    }
                    else
                    {
                        return EventReturnType.True;
                    }
                }
                else
                {
                    Common.Common.WriteMessage(true, "MarkTool", "FindCutterMark", 0, Lang.T("铣刀Mark点查找失败"));
                    if (ho_Image != null)
                    {
                        ho_Image.Dispose();

                    }
                    if (ImageCutter != null)
                    {
                        ImageCutter.Dispose();

                    }
                    return EventReturnType.False;
                }
            }
            catch (Exception ex)
            {
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                   
                }
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("查找MARK点失败,异常信息:") + ex.Message, MessageButton.Yes, MessageLevel.Error);
            }
             return EventReturnType.False;
        }

        /// <summary>
        /// 查找mark点-自动修正
        /// </summary>
        /// <param name="ob"></param>
        /// <param name="MSINDEX"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool AutoFindMark(object ob, int MSINDEX, ref int err)
        {
            PointF MarkPoint=new PointF(0,0);
            //double Score;
            Bitmap ho_ImageMark = null;
            float curpos = 0;
            int nAxis = 0;
            ThreadParam threadParam = ob as ThreadParam;
            MyRect rect = new MyRect();
            Seprays.Vision.MarkSearchType type = Seprays.Vision.MarkSearchType.Template;
            int Template = 5;
            int MatchedFilter = 2;
            float radius = 0;
            err = 0;
            double minScore = 30;
            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
            {
                ResolutionX = global.systemParameter.ResolutionX2;
                ResolutionY = global.systemParameter.ResolutionY2;
            }
            if (global.CurrPlat.PlatName == 1)
            {
                minScore = global.leftParameter.MinScore;
                type = (Seprays.Vision.MarkSearchType)((int)global.leftParameter.markType);
                Template = global.leftParameter.TemplateFiltering;
                MatchedFilter = global.leftParameter.MatchedFilter;
                switch (threadParam.CurMarkIndex)
                {
                    case 1:
                        if (global.leftParameter.ImageMark1[MSINDEX] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.leftParameter.ImageMark1[MSINDEX].Clone();

                        if (global.leftParameter.SearchRectangle1 == null)
                        {
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                global.leftParameter.SearchRectangle1 = new MyRect[16];
                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                global.leftParameter.SearchRectangle1[MSINDEX] = threadParam.SerachRectangle;
                            }));
                        }
                        rect = global.leftParameter.SearchRectangle1[MSINDEX];
                        if (global.leftParameter.CircleRadius1 == null)
                        {
                            global.leftParameter.CircleRadius1 = new float[16];
                        }
                        global.leftParameter.CircleRadius1[MSINDEX] = threadParam.rectangle.Width / 2;
                        radius = global.leftParameter.CircleRadius1[MSINDEX];
                        break;
                    case 2:
                        if (global.leftParameter.ImageMark2[MSINDEX] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.leftParameter.ImageMark2[MSINDEX].Clone();
                        if (global.leftParameter.SearchRectangle2 == null)
                        {
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                global.leftParameter.SearchRectangle2 = new MyRect[16];
                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                global.leftParameter.SearchRectangle2[MSINDEX] = threadParam.SerachRectangle;
                            }));
                        }
                        rect = global.leftParameter.SearchRectangle2[MSINDEX];
                        if (global.leftParameter.CircleRadius2 == null)
                        {
                            global.leftParameter.CircleRadius2 = new float[16];
                        }
                        global.leftParameter.CircleRadius2[MSINDEX] = threadParam.rectangle.Width / 2;
                        radius = global.leftParameter.CircleRadius2[MSINDEX];
                        rect = global.leftParameter.SearchRectangle2[MSINDEX];
                        break;
                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                minScore = global.rightParameter.MinScore;
                type = (Seprays.Vision.MarkSearchType)((int)global.rightParameter.markType);
                Template = global.rightParameter.TemplateFiltering;
                MatchedFilter = global.rightParameter.MatchedFilter;
                switch (threadParam.CurMarkIndex)
                {
                    case 1:
                        if (global.rightParameter.ImageMark1[MSINDEX] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.rightParameter.ImageMark1[MSINDEX].Clone();

                        if (global.rightParameter.SearchRectangle1 == null)
                        {
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                global.rightParameter.SearchRectangle1 = new MyRect[16];
                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                global.rightParameter.SearchRectangle1[MSINDEX] = threadParam.SerachRectangle;
                            }));
                        }
                        rect = global.rightParameter.SearchRectangle1[MSINDEX];
                        if (global.rightParameter.CircleRadius1 == null)
                        {
                            global.rightParameter.CircleRadius1 = new float[16];
                        }
                        global.rightParameter.CircleRadius1[MSINDEX] = threadParam.rectangle.Width / 2;

                        rect = global.rightParameter.SearchRectangle1[MSINDEX];
                        radius = global.rightParameter.CircleRadius1[MSINDEX];
                        break;
                    case 2:
                        if (global.rightParameter.ImageMark2[MSINDEX] == null)
                        {
                            return false;
                        }
                        ho_ImageMark = (Bitmap)global.rightParameter.ImageMark2[MSINDEX].Clone();
                        if (global.rightParameter.SearchRectangle2 == null)
                        {
                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                global.rightParameter.SearchRectangle2 = new MyRect[16];
                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                global.rightParameter.SearchRectangle2[MSINDEX] = threadParam.SerachRectangle;
                            }));
                        }
                        rect = global.rightParameter.SearchRectangle2[MSINDEX];
                        if (global.rightParameter.CircleRadius2 == null)
                        {
                            global.rightParameter.CircleRadius2 = new float[16];
                        }
                        global.rightParameter.CircleRadius2[MSINDEX] = threadParam.rectangle.Width / 2;
                        radius = global.rightParameter.CircleRadius2[MSINDEX];
                        rect = global.rightParameter.SearchRectangle2[MSINDEX];
                        break;
                }
            }

            //global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out MarkPoint, out Score, ho_ImageMark);
            //新的检测方式
            MarkParameter parameter = new MarkParameter();
            parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
            //parameter.Mark = (Bitmap)ho_ImageMark.Clone();
            parameter.ImgRect = threadParam.rectangleView;
            parameter.Rectangle = rect;
            parameter.radius = radius;
            parameter.type = type;//临时固定写法
            parameter.Template = Template;
            parameter.MachTemplate = MatchedFilter;
            FindResult result = new FindResult();
            if (type == Seprays.Vision.MarkSearchType.FinfBoard)
            {
                PositionOnBoard positionOnBoard = new PositionOnBoard();
                PositionOnBoardPar par = new PositionOnBoardPar();
                PositionOnBoardResult rst = new PositionOnBoardResult();
                if (global.CurrPlat.PlatName == 1)
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            par = global.leftParameter.postitionBoardMark1[MSINDEX];
                            break;
                        case 2:
                            par = global.leftParameter.postitionBoardMark2[MSINDEX];
                            break;

                    }
                else if (global.CurrPlat.PlatName == 2)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            par = global.rightParameter.postitionBoardMark1[MSINDEX];
                            break;
                        case 2:
                            par = global.rightParameter.postitionBoardMark2[MSINDEX];
                            break;

                    }

                }
                rst = positionOnBoard.RunInspection(parameter.Image, par);
                if (rst.Success)
                {
                    Score = 100;
                    result.Score = 100;
                    MarkPoint = rst.LineCross;
                    if (rst.LineA != null && rst.LineB != null)
                    {
                        MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MainWindow.cameraPage.ShowMarkDoubleLine(rst.LineA, rst.LineB, true);
                        }));
                    }
                }
                else
                {
                    Score = 0;
                    result.Score = 0;
                }


            }    
            else if(type == Seprays.Vision.MarkSearchType.Template|| type == Seprays.Vision.MarkSearchType.Template_Circle)
            {
                parameter.Mark = (Bitmap)ho_ImageMark.Clone();
                global.vision.FindShape(parameter, ref result);
                MarkPoint = result.ModelPoint; //临时写法
              
            }
            else if (type == Seprays.Vision.MarkSearchType.Template_Mask)
            {
               
                MarkLocateJob job = new MarkLocateJob();
                MarkLocateResult rst = new MarkLocateResult();
                MarkLocatorSdk sdk = new MarkLocatorSdk();

                if (global.CurrPlat.PlatName == 1)
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            job = global.leftParameter.VisionMarkJobMark1[MSINDEX];
                           

                            break;
                        case 2:
                            job = global.leftParameter.VisionMarkJobMark2[MSINDEX];
                         
                            break;

                    }
                else if (global.CurrPlat.PlatName == 2)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            job = global.rightParameter.VisionMarkJobMark1[MSINDEX];
                            break;
                        case 2:
                            job = global.rightParameter.VisionMarkJobMark2[MSINDEX];
                            break;

                    }

                }
                rst = sdk.RunInspection(parameter.Image, job, true);
                MarkPoint = rst.ModelPoint;
                result.Score = rst.Score;
            }
            if (threadParam.ho_Image != null)
            {
                threadParam.ho_Image.Dispose();

            }



            int width = ho_ImageMark.Width;
            int heigth = ho_ImageMark.Height;
            MainWindow.mainWindow.MainScore(result.Score);
            string msg = string.Format(@"Mark Score:{0}  Limit:{1} Mark Offset X:{2}  Y:{3}", (result.Score * 100).ToString("F4"), minScore, MarkPoint.X, MarkPoint.Y);
            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, msg);
            if (result.Score * 100 > minScore)
            {
                if (global.CurrPlat.PlatName == 1)
                {

                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            nAxis = global.CurrCut.AxisX;

                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  X:" + curpos.ToString() + "\r\n" + " MarkPoint.X:" + MarkPoint.X + "\r\n"
                                           + " Width:" + global.CameraView_Width + "\r\n" + " ResolutionX:" + ResolutionX);
                            global.leftParameter.CurMarkPoint1.X = Convert.ToSingle((curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;

                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  Y:" + curpos.ToString() + "\r\n" + " MarkPoint.Y:" + MarkPoint.Y + "\r\n"
                                        + " Height:" + global.CameraView_Height + "\r\n" + " ResolutionY:" + ResolutionY);
                            global.leftParameter.CurMarkPoint1.Y = Convert.ToSingle((curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY).ToString("F3"));

                            Application.Current.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;

                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);

                            }));
                            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist = { global.leftParameter.CurMarkPoint1.X, global.leftParameter.CurMarkPoint1.Y };
                            global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                            global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;

                            }));
                            break;
                        case 2:
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  X:" + curpos.ToString() + "\r\n" + " MarkPoint.X:" + MarkPoint.X + "\r\n"
                                           + " Width:" + global.CameraView_Width + "\r\n" + " ResolutionX:" + ResolutionX);
                            global.leftParameter.CurMarkPoint2.X = Convert.ToSingle((curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  Y:" + curpos.ToString() + "\r\n"+ " MarkPoint.Y:" + MarkPoint.Y + "\r\n" 
                                + " Height:" + global.CameraView_Height + "\r\n" + " ResolutionY:"+ ResolutionY);
                            global.leftParameter.CurMarkPoint2.Y = Convert.ToSingle((curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY).ToString("F3"));
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));
                            int[] axislist2 = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist2 = { global.leftParameter.CurMarkPoint2.X, global.leftParameter.CurMarkPoint2.Y };
                            global.motion.InterpolationMove(axislist2.Length, axislist2, poslist2, true, ref err);
                            if (err != 0)
                                return false;
                            global.motion.WaitAxis(axislist2, poslist2, 0.01f, ref err);
                            if (err != 0)
                                return false;
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                            }));

                            break;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            //x
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  X:" + curpos.ToString() + "\r\n" + " MarkPoint.X:" + MarkPoint.X + "\r\n"
                                           + " Width:" + global.CameraView_Width + "\r\n" + " ResolutionX:" + ResolutionX);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint1.X = Convert.ToSingle((curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
                                
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint1.X = Convert.ToSingle((curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
                            }
                            //y
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  Y:" + curpos.ToString() + "\r\n" + " MarkPoint.Y:" + MarkPoint.Y + "\r\n"
                                                      + " Height:" + global.CameraView_Height + "\r\n" + " ResolutionY:" + ResolutionY);
                            global.rightParameter.CurMarkPoint1.Y = Convert.ToSingle((curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY).ToString("F3"));

                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));

                            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist = { global.rightParameter.CurMarkPoint1.X, global.rightParameter.CurMarkPoint1.Y };
                            global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
                            if (err != 0)
                                return false;
                            global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
                            if (err != 0)
                                return false;
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                            }));

                            break;
                        case 2:
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  X:" + curpos.ToString() + "\r\n" + " MarkPoint.X:" + MarkPoint.X + "\r\n"
                                    + " Width:" + global.CameraView_Width + "\r\n" + " ResolutionX:" + ResolutionX);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint2.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }

                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            Common.Common.WriteMessage(true, "MarkTool", "AutoFindMark", 0, "  Y:" + curpos.ToString() + "\r\n" + " MarkPoint.Y:" + MarkPoint.Y + "\r\n"
                                + " Height:" + global.CameraView_Height + "\r\n" + " ResolutionY:" + ResolutionY);
                            global.rightParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
               
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.curRect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Visible;
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.curRect, pointF.X - MainWindow.cameraPage.curRect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.curRect, pointF.Y - MainWindow.cameraPage.curRect.Height / 2);
                            }));

                            int[] axislist2 = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist2 = { global.rightParameter.CurMarkPoint2.X, global.rightParameter.CurMarkPoint2.Y };
                            global.motion.InterpolationMove(axislist2.Length, axislist2, poslist2, true, ref err);
                            if (err != 0)
                                return false;
                            global.motion.WaitAxis(axislist2, poslist2, 0.01f, ref err);
                            if (err != 0)
                                return false;
                            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;

                            }));
                            break;
                    }
                }

                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();
                   
                }
                result.Dispose();
                return true;
            }
                
            result.Dispose();
            return false;
        }
        #endregion
    }
}
