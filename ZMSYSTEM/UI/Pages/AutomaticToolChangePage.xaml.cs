using Seprays.Model.Localization;
using HalconDotNet;
using Seprays.Core;
using ZMSYSTEM.Common;

using Seprays.Motion;
using Seprays.Platform;
using Seprays.Vision;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Seprays.Model;
using Seprays.Core.Control;
using Seprays.Core.Tools;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// ResolutionComputeWindow.xaml 的交互逻辑
    /// </summary>
    public partial class AutomaticToolChangePage : Page, IPageBase
    {

        public static bool pTRun = true;
        public static bool CRun = true;
        //public static bool pLRun = true;
        public delegate void ShowParameterWindowHandler();
        public event ShowParameterWindowHandler ShowParameterWindowFun;
        public delegate void UpdateResolutionHandler(float ResolutionX, float ResolutionY);
        //public event UpdateResolutionHandler UpdateResolutionFun;
        public PointF BaseMarkPoint;
        public float pointX1;
        public float pointX2;
        public float pointY1;
        public float pointY2;
        public float moveX;
        public float moveY;
        public float ResolutionX;
        public float ResolutionY;
        public double Score;
        public Bitmap ho_ImageMark;
        public static bool Shot = false;
        public int CutterIndex = 0;
        public bool LEFTPRESSRUN = true;
        public bool RIGHTPRESSRUN = true;
        public bool PlatIn = false;
        //public bool LeftPlatMove = false;
        //public bool RightPlatMove = false;
        public float TrimSpeed = 0.01f;
        public SystemParam ParamOrg;
        public int PlatIndexT = 0;
        private int MoErr;

        public AutomaticToolChangePage()
        {
            InitializeComponent();
        }

        private void EnabledUI(int PlatformIndex, bool Enable)
        {
            try
            {
                if (PlatformIndex == 1)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Btn_ToCutter1.IsEnabled = Enable;
                        Btn_ToCutter2.IsEnabled = Enable;
                        Btn_ToCutter3.IsEnabled = Enable;
                        Btn_ToCutter4.IsEnabled = Enable;
                        Btn_ToCutter5.IsEnabled = Enable;
                        Btn_ToCutter6.IsEnabled = Enable;
                        Btn_SetCutter1Pos.IsEnabled = Enable;
                        Btn_SetCutterPos.IsEnabled = Enable;
                        Btn_GetCamera.IsEnabled = Enable;
                        Tb_CutterSimilarity.IsEnabled = Enable;
                        Btn_Save.IsEnabled = Enable;
                    }));
                    if (Enable)
                    {
                        //BinaryFormatterClass.filename = global.systemParameter.LeftProjPath + global.systemParameter.LeftProjName + "\\" + global.systemParameter.LeftProjName + ".pro";
                        //global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                        BinaryFormatterClass.filename = System.Windows.Forms.Application.StartupPath + "\\SysParam.dat";
                        global.systemParameter = BinaryFormatterClass.Deserialize() as SystemParam;
                        ParamOrg = BinaryFormatterClass.Deserialize() as SystemParam;
                        if (ParamOrg == null)
                            ParamOrg = new SystemParam();
                        if (global.systemParameter.LeftMinScore == 0)
                        {
                            global.systemParameter.LeftMinScore = 85;
                        }
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            Tb_CutterSimilarity.Text = global.systemParameter.LeftMinScore.ToString();
                            //Tb_Similarity.Text = global.leftParameter.MinScore.ToString();
                        }));
                        if (global.systemParameter.BaseCutterPos == null)
                        {
                            global.systemParameter.BaseCutterPos = new PointF[20];
                            for (int i = 0; i < 20; i++)
                                global.systemParameter.BaseCutterPos[i] = new PointF();
                        }
                        if (global.systemParameter.ImageCutter == null)
                        {
                            global.systemParameter.ImageCutter = new Bitmap[20];
                            //for (int i = 0; i < 20; i++)
                            //    HOperatorSet.GenEmptyObj(out global.systemParameter.ImageCutter[i]);
                        }
                        if (global.systemParameter.SinglePlatMode)
                        {
                            Cb_PlatSelect.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            Cb_PlatSelect.Visibility = Visibility.Hidden;
                        }
                    }
                }
                else if (PlatformIndex == 2)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {

                        Btn_ToCutter1.IsEnabled = Enable;
                        Btn_ToCutter2.IsEnabled = Enable;
                        Btn_ToCutter3.IsEnabled = Enable;
                        Btn_ToCutter4.IsEnabled = Enable;
                        Btn_ToCutter5.IsEnabled = Enable;
                        Btn_ToCutter6.IsEnabled = Enable;
                        Btn_SetCutter1Pos.IsEnabled = Enable;
                        Btn_SetCutterPos.IsEnabled = Enable;
                        Btn_GetCamera.IsEnabled = Enable;
                        Tb_CutterSimilarity.IsEnabled = Enable;
                        Btn_Save.IsEnabled = Enable;
                    }));
                    if (Enable)
                    {
                        BinaryFormatterClass.filename = System.Windows.Forms.Application.StartupPath + "\\SysParam.dat";
                        global.systemParameter = BinaryFormatterClass.Deserialize() as SystemParam;
                        ParamOrg = BinaryFormatterClass.Deserialize() as SystemParam;
                        if (ParamOrg == null)
                            ParamOrg = new SystemParam();
                        if (global.systemParameter.RightMinScore == 0)
                        {
                            global.systemParameter.RightMinScore = 85;
                        }
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            Tb_CutterSimilarity.Text = global.systemParameter.RightMinScore.ToString();
                            //Tb_Similarity.Text = global.rightParameter.MinScore.ToString();
                        }));
                        if (global.systemParameter.BaseCutterPos == null)
                        {
                            global.systemParameter.BaseCutterPos = new PointF[20];
                            for (int i = 10; i < 20; i++)
                                global.systemParameter.BaseCutterPos[i] = new PointF();
                        }
                        if (global.systemParameter.ImageCutter == null)
                        {
                            global.systemParameter.ImageCutter = new Bitmap[20];
                            //for (int i = 0; i < 20; i++)
                            //    HOperatorSet.GenEmptyObj(out global.systemParameter.ImageCutter[i]);
                        }
                        Cb_PlatSelect.Visibility = Visibility.Visible;
                    }

                }
                else if (!Enable)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {

                        Btn_ToCutter1.IsEnabled = Enable;
                        Btn_ToCutter2.IsEnabled = Enable;
                        Btn_ToCutter3.IsEnabled = Enable;
                        Btn_ToCutter4.IsEnabled = Enable;
                        Btn_ToCutter5.IsEnabled = Enable;
                        Btn_ToCutter6.IsEnabled = Enable;
                        Btn_SetCutter1Pos.IsEnabled = Enable;
                        Btn_SetCutterPos.IsEnabled = Enable;
                        Btn_GetCamera.IsEnabled = Enable;
                        Tb_CutterSimilarity.IsEnabled = Enable;
                        Btn_Save.IsEnabled = Enable;
                        Lb_ResolutionCompute.Items.Clear();
                    }));
                }
            }
            catch
            { }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // 设定相机亮度
                global.cameraOne.ExposureTime = global.leftParameter.LightTargetSet;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.cameraTwo.ExposureTime = global.rightParameter.LightTargetSet;
                }
                global.currentPage = CurrentPage.AutomaticToolChangePage;
                MainWindow.mainWindow.dpTimer.Start();
                Rb_1Plate.Visibility = Visibility.Hidden;
                Rb_2Plate.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.canvas.IsEnabled = false;
                MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Hidden;
                 if (global.curUserAccount.UserName == "Developer")
                {
                    MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
                }
                global.cutterType = CutterType.Milling;
                MainWindow.cameraPage.Btn_CameraFocalDistance.Visibility = Visibility.Visible;
                float pos = 0;
                int err = 0;
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
                global.LPlat.RecvEvent += CurrPlat_RecvEvent;
                if (global.RPlat != null)
                {
                    global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                    global.RPlat.RecvEvent += CurrPlat_RecvEvent;
                }
                global.LPlat.CurrPlatPos = PlatPos.SafePos;
                global.motion.WaitAxis(global.LPlat.DevParameter.AxisIndex, ref MoErr);
                global.motion.WaitAxis(global.LCut.AxisX, ref MoErr);
                global.motion.WaitAxis(global.LCut.AxisZ, ref MoErr);
                EnabledUI(global.LPlat.PlatName, false);
                global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
                {
                    EnabledUI(global.LPlat.PlatName, true);
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    global.LPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrCut = global.LCut;
                    MainWindow.cameraPage.CameraChange(1);
                }
                if (global.RPlat != null)
                {
                    global.RPlat.CurrPlatPos = PlatPos.SafePos;
                    global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref MoErr);
                    global.motion.WaitAxis(global.RCut.AxisX, ref MoErr);
                    global.motion.WaitAxis(global.RCut.AxisZ, ref MoErr);

                    global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                    if (pos - global.systemParameter.SafeLocationY2 >= 50.1f)
                    {
                        EnabledUI(global.RPlat.PlatName, true);
                        MainWindow.cameraPage.canvas.IsEnabled = true;
                        global.RPlat.CurrPlatPos = PlatPos.Workpos;
                        global.CurrCut = global.RCut;
                        MainWindow.cameraPage.CameraChange(2);
                    }
                }

                SetCameraCont();
                
                ResolutionX = global.systemParameter.ResolutionX;
                ResolutionY = global.systemParameter.ResolutionY;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                {
                    ResolutionX = global.systemParameter.ResolutionX2;
                    ResolutionY = global.systemParameter.ResolutionY2;
                }
                //MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
            }
            catch
            { }
        }

        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            //MainWindow.cameraPage.lineD.Visibility = System.Windows.Visibility.Visible;

            MainWindow.cameraPage.rect1.Width = 200;
            MainWindow.cameraPage.rect1.Height = MainWindow.cameraPage.rect1.Width;
            MainWindow.cameraPage.rect.Width = MainWindow.cameraPage.rect1.Width - 100;
            MainWindow.cameraPage.rect.Height = MainWindow.cameraPage.rect.Width;
            MainWindow.cameraPage.Setrect1Visiblity(true);
            MainWindow.cameraPage.SetrectVisiblity(true);
            MainWindow.cameraPage.SetDirecBtnVisual(true);

            MainWindow.cameraPage.rect2.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
            }
        }

        private bool InitCompleted = false;
        private object _obj = new object();
        public void CurrPlat_RecvEvent(string sType, int flag)
        {
            int err = 0;
            bool ret = true;
            if (InitCompleted) return;
            lock (_obj)
            {
                InitCompleted = true;
                if (flag == 1)
                {
                    if (global.RPlat != null)
                    {
                        if (global.RPlat.CurrPlatPos != PlatPos.SafePos || global.RPlat.DevParameter.State == TaskState.WORK)
                        {
                            global.LPlat.ClearPlatClickState();
                            InitCompleted = false;
                            return;
                        }
                    }
                    global.CurrPlat = global.LPlat;
                    global.CurrCut = global.LCut;
                    global.cameraOne.ExposureTime = global.leftParameter.LightTargetSet;
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MainWindow.cameraPage.CameraChange(1);
                        ResolutionX = global.systemParameter.ResolutionX;
                        ResolutionY = global.systemParameter.ResolutionY;
                    }
                    MainWindow.cameraPage.CameraChange(1);
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                                    global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                                    MainWindow.cameraPage.SetCursor(0);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                EnabledUI(global.LPlat.PlatName, true);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                                global.CurrCut.MoveToSafePos(ref err);
                                EnabledUI(global.LPlat.PlatName, false);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                    Common.Common.CloseAllPopups();
                                }));
                            }
                            break;
                    }
                }
                else if (flag == 2)
                {
                    //单平台有刀槽不允许右平台进入
                    if(global.systemParameter.platCutterNum == global.systemParameter.CutterTotalNum )
                    {
                        global.RPlat.ClearPlatClickState();
                        InitCompleted = false;
                        return;
                    }
                    if (global.LPlat.CurrPlatPos != PlatPos.SafePos || global.LPlat.DevParameter.State == TaskState.WORK)
                    {
                        global.RPlat.ClearPlatClickState();
                        InitCompleted = false;
                        return;
                    }
                    global.CurrPlat = global.RPlat;
                    global.CurrCut = global.RCut;
                    global.cameraOne.ExposureTime = global.rightParameter.LightTargetSet;
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        ResolutionX = global.systemParameter.ResolutionX2;
                        ResolutionY = global.systemParameter.ResolutionY2;
                        global.cameraTwo.ExposureTime = global.rightParameter.LightTargetSet;
                    }
                    MainWindow.cameraPage.CameraChange(2);
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                    {
                                        global.MouseWidth = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX2 * global.CameraView_Width);
                                        global.MouseHeight = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY2 * global.CameraView_Height);
                                    }
                                    else
                                    {
                                        global.MouseWidth = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                                        global.MouseHeight = global.rightParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                                    }
                                    MainWindow.cameraPage.SetCursor(0);
                                }));

                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                EnabledUI(global.RPlat.PlatName, true);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                EnabledUI(global.RPlat.PlatName, false);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                    Common.Common.CloseAllPopups();
                                }));
                            }
                            break;
                    }
                }
                else
                {
                    Common.Common.ShowMessageBox(flag);
                }
                InitCompleted = false;

                return;
            ERR:
                string msg = "";
                Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                if (string.IsNullOrEmpty(msg))
                    msg = EnumTool.GetEnumDescription(e);
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
        }

        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
            if (!Common.Common.CompareObj(ParamOrg, global.systemParameter))
            {
                if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    try
                    {
                        Common.Common.SaveSystemData();
                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    }
                    catch
                    {
                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    }
                }
                else
                {
                    BinaryFormatterClass.filename = System.Windows.Forms.Application.StartupPath + "\\SysParam.dat";
                    global.systemParameter = BinaryFormatterClass.Deserialize() as SystemParam;
                }
            }

      
            if (global.CurrPlat.CurrPlatPos != PlatPos.SafePos)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("台板及切割轴即将回待机位，请注意!"), MessageButton.Yes, MessageLevel.Error);
                bool ret = true;
                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                if (!ret)
                {
                    goto ERR;
                }
                ret = global.CurrCut.MoveToSafePos(ref MoErr);
                if (!ret)
                {
                    goto ERR;
                }
            }

            MainWindow.cameraPage.rect1.Width = 220;
            MainWindow.cameraPage.rect1.Height = MainWindow.cameraPage.rect1.Width;
            MainWindow.cameraPage.rect.Width = MainWindow.cameraPage.rect1.Width - 20;
            MainWindow.cameraPage.rect.Height = MainWindow.cameraPage.rect.Width;
            MainWindow.cameraPage.Setrect1Visiblity(true);
            MainWindow.cameraPage.SetrectVisiblity(true);
            MainWindow.cameraPage.SetDirecBtnVisual(true);
            MainWindow.cameraPage.SetrectVisiblity(false);
            MainWindow.mainWindow.ShowMainMenu();
            Common.Common.CloseAllLed();
            MainWindow.cameraPage.SaveLight();
            if (ParameterWindow.parameterWindow != null)
                ParameterWindow.parameterWindow.UpdateCutterGroove();
            ShowParameterWindowFun();
            //global.isKeyPressing = false;
            //global.isMouseMoving = false;
            //global.isKeyUnEnable = false;
            return;
        ERR:
            string msg = "";
            Enum ee = EnumTool.GetEnumByValue(typeof(SystemErr), MoErr.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = EnumTool.GetEnumDescription(ee);
            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);

        }

        private void Page_Unloaded(object sender, EventArgs e)
        {
           
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = true;
            }));
            global.CameraCanvasClick = false;
            Common.PublicModelMethod.FlushMemory();
        }
        /// <summary>
        /// 设定标靶mark
        /// </summary>
        /// <param name="ob"></param>
        private void ThreadFun(object ob)
        {
            try
            {
                bool runstate = false;
                float curposX = 0;
                float curposY = 0;
                ThreadParam threadParam = ob as ThreadParam;
                //global.vision.DealShapeModel(threadParam.ho_Image, threadParam.rectangleView, threadParam.rectangle, out BaseMarkPoint, out Score, out ho_ImageMark);

                //新的检测方式
                MarkParameter parameter = new MarkParameter();
                parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
                parameter.ImgRect = threadParam.rectangleView;
                parameter.Rectangle = threadParam.rectangle;
                parameter.Template = 5;
                FindResult result = new FindResult();
                global.vision.DealShapeModel(parameter, ref result);
                Score = result.Score;
                ho_ImageMark = (Bitmap)result.ImageMark.Clone();
                BaseMarkPoint = result.ModelPoint;

                Bitmap bitmap1 = (Bitmap)ho_ImageMark.Clone();
                if (ho_ImageMark != null)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        pic.Source = Common.Common.ToBitmapSource(bitmap1);
                    }));
                }
                double minScore = 30;
                if (global.CurrPlat.PlatName == 1)
                {
                    minScore = global.systemParameter.LeftMinScore;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    minScore = global.systemParameter.RightMinScore;
                }
                global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                //float CurPosX = curposX - (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                //float CurPosY = curposY + (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;

                if (Score * 100 > minScore)
                {
                    global.systemParameter.ImageCutter[CutterIndex] =(Bitmap) ho_ImageMark.Clone();
                    global.systemParameter.BaseCutterPos[CutterIndex].X = curposX;// CurPosX ;
                    global.systemParameter.BaseCutterPos[CutterIndex].Y = curposY;// CurPosY ;
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Lb_ResolutionCompute.Items.Add(Lang.T("取像完成！"));
                        Lb_ResolutionCompute.Items.Add(Lang.T("中心位置X：") + curposX.ToString("f3"));
                        Lb_ResolutionCompute.Items.Add(Lang.T("中心位置Y：") + curposY.ToString("f3"));
                        Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                    }));
                }
                else
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        ListBoxItem listBoxItem = new ListBoxItem();
                        listBoxItem.FontSize = Lb_ResolutionCompute.FontSize;
                        listBoxItem.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
                        listBoxItem.Content = Lang.T("相似度未达标") + (CutterIndex + 1).ToString() + " " + (Score * 100).ToString();
                        Lb_ResolutionCompute.Items.Add(listBoxItem);
                        //  Lb_ResolutionCompute.Items.Add(System.Windows.Application.Current.Resources["IMAGE_CAPTURE_COMPLETED"] as string);
                        Lb_ResolutionCompute.Items.Add(Lang.T("中心位置X：") + curposX.ToString("f3"));
                        Lb_ResolutionCompute.Items.Add(Lang.T("中心位置Y：") + curposY.ToString("f3"));
                        Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                    }));
                }

                if (threadParam.ho_Image != null)
                {
                    threadParam.ho_Image.Dispose();
                }
                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();
                }
            }
            catch { }
        }
        /// <summary>
        /// 查找标靶mark
        /// </summary>
        /// <param name="ob"></param>
        private void MarkThreadFun(object ob)
        {
            try
            {
                ThreadParam threadParam = ob as ThreadParam;
                ho_ImageMark = (Bitmap)global.systemParameter.ImageCutter[CutterIndex].Clone();
                //   global.vision.FindShape(threadParam.ho_Image, threadParam.rectangleView, out BaseMarkPoint, out Score, ho_ImageMark);
                //新的检测方式
                MarkParameter parameter = new MarkParameter();
                parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
                parameter.Mark = (Bitmap)ho_ImageMark.Clone();
                parameter.ImgRect = threadParam.rectangleView;
                parameter.Rectangle = global.systemParameter.SearchRectangle[CutterIndex];
                parameter.radius = global.systemParameter.CircleRadius[CutterIndex];
                parameter.type = Seprays.Vision.MarkSearchType.Template_Circle;//临时固定写法
                parameter.Template = 10;
                parameter.MachTemplate = 5;
                FindResult result = new FindResult();
                global.vision.FindShape(parameter, ref result);

                BaseMarkPoint = result.CirclePoint; //临时写法
                Score = result.Score;
                result.Dispose();


                int width = ho_ImageMark.Width;
                int heigth = ho_ImageMark.Height;
                double minScore = 30;
                if (global.CurrPlat.PlatName == 1)
                {
                    minScore = global.systemParameter.LeftMinScore;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    minScore = global.systemParameter.RightMinScore;
                }
                float dstX = (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                float dstY = (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                PointF pointF = new PointF();
                pointF.X = BaseMarkPoint.X * (float)threadParam.ViewWidth / (float)global.CameraView_Width;
                pointF.Y = BaseMarkPoint.Y * (float)threadParam.ViewHeight / (float)global.CameraView_Height;

                if (Score * 100 > minScore)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {

                        Lb_ResolutionCompute.Items.Add(Lang.T("相似度达标") + (CutterIndex + 1).ToString() + " " + (Score * 100).ToString());

                        Lb_ResolutionCompute.Items.Add(Lang.T("中心坐标偏差值") + dst.ToString("f3") + "mm");
                        MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                        MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                        //MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
                        Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);

                        //new Thread(() =>
                        //{
                        //    HidecurRectThread();
                        //}).Start();
                    }));

                }
                else
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        ListBoxItem listBoxItem = new ListBoxItem();
                        listBoxItem.FontSize = Lb_ResolutionCompute.FontSize;
                        listBoxItem.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
                        listBoxItem.Content = Lang.T("相似度未达标") + (CutterIndex + 1).ToString() + " " + (Score * 100).ToString();
                        Lb_ResolutionCompute.Items.Add(listBoxItem);

                        ListBoxItem listBoxItem2 = new ListBoxItem();
                        listBoxItem2.FontSize = Lb_ResolutionCompute.FontSize;
                        listBoxItem2.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
                        listBoxItem2.Content = Lang.T("中心坐标偏差值") + dst.ToString("f3") + "mm";
                        Lb_ResolutionCompute.Items.Add(listBoxItem2);
                        Lb_ResolutionCompute.ScrollIntoView(Lb_ResolutionCompute.Items[Lb_ResolutionCompute.Items.Count - 1]);
                    }));

                }

                if (threadParam.ho_Image != null)
                {
                    threadParam.ho_Image.Dispose();
                }
                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();
                }
            }
            catch { }
        }

        private void HidecurRectThread()
        {
            Thread.Sleep(1000);
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
            }));
        }
        private void Btn_ToCutter1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.systemParameter.ImageCutter == null)
                {
                    global.systemParameter.ImageCutter = new Bitmap[20];
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    CutterIndex = 0;
                    if (global.systemParameter.SinglePlatMode && PlatIndexT == 1)
                    {
                        CutterIndex = 10;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CutterIndex = 10;
                }
                Btn_SetCutterPos.Content = Lang.T("设定标靶1");
                Btn_SetCutterPos.IsEnabled = true;
                Btn_SetCutter1Pos.Content = Lang.T("设定1");
                Btn_SetCutter1Pos.IsEnabled = true;
                if (global.systemParameter.ImageCutter[CutterIndex] != null)
                {
                    ho_ImageMark = (Bitmap)global.systemParameter.ImageCutter[CutterIndex].Clone();
                }

                Thread moveToCutterThread = new Thread(MoveToCutterFun);
                moveToCutterThread.IsBackground = true;
                moveToCutterThread.Start();
            }
            catch { }
        }

        private void Btn_SetCutter1Pos_Click(object sender, RoutedEventArgs e)//设定刀槽位
        {
            try
            {

                switch (CutterIndex)
                {
                    case 0:
                    case 10:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第一刀槽坐标资料吗？\r\n请确认是否位于第一刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutter1Pos.Content = Lang.T("设定1");
                            Btn_SetCutter1Pos.IsEnabled = true;
                            float curposX = 0;
                            float curposY = 0;
                            bool runstate = false;
                            global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                            global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                            global.systemParameter.BaseCutterPos[CutterIndex].X = curposX;
                            global.systemParameter.BaseCutterPos[CutterIndex].Y = curposY;
                        }
                        catch { }
                        break;
                    case 1:
                    case 11:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第二刀槽坐标资料吗？\r\n请确认是否位于第二刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutter1Pos.Content = Lang.T("设定2");
                            Btn_SetCutter1Pos.IsEnabled = true;
                            float curposX = 0;
                            float curposY = 0;
                            bool runstate = false;
                            global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                            global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                            global.systemParameter.BaseCutterPos[CutterIndex].X = curposX;
                            global.systemParameter.BaseCutterPos[CutterIndex].Y = curposY;
                        }
                        catch { }
                        break;
                    case 2:
                    case 12:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第三刀槽坐标资料吗？\r\n请确认是否位于第三刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutter1Pos.Content = Lang.T("设定3");
                            Btn_SetCutter1Pos.IsEnabled = true;
                            float curposX = 0;
                            float curposY = 0;
                            bool runstate = false;
                            global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                            global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                            global.systemParameter.BaseCutterPos[CutterIndex].X = curposX;
                            global.systemParameter.BaseCutterPos[CutterIndex].Y = curposY;
                        }
                        catch { }
                        break;
                    case 3:
                    case 13:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第四刀槽坐标资料吗？\r\n请确认是否位于第四刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutter1Pos.Content = Lang.T("设定4");
                            Btn_SetCutter1Pos.IsEnabled = true;
                            float curposX = 0;
                            float curposY = 0;
                            bool runstate = false;
                            global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                            global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                            global.systemParameter.BaseCutterPos[CutterIndex].X = curposX;
                            global.systemParameter.BaseCutterPos[CutterIndex].Y = curposY;
                        }
                        catch { }
                        break;
                    case 4:
                    case 14:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第五刀槽坐标资料吗？\r\n请确认是否位于第五刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutter1Pos.Content = Lang.T("设定5");
                            Btn_SetCutter1Pos.IsEnabled = true;
                            float curposX = 0;
                            float curposY = 0;
                            bool runstate = false;
                            global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                            global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                            global.systemParameter.BaseCutterPos[CutterIndex].X = curposX;
                            global.systemParameter.BaseCutterPos[CutterIndex].Y = curposY;
                        }
                        catch { }
                        break;
                    case 5:
                    case 15:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第六刀槽坐标资料吗？\r\n请确认是否位于第六刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutter1Pos.Content = Lang.T("设定6");
                            Btn_SetCutter1Pos.IsEnabled = true;
                            float curposX = 0;
                            float curposY = 0;
                            bool runstate = false;
                            global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                            global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                            global.systemParameter.BaseCutterPos[CutterIndex].X = curposX;
                            global.systemParameter.BaseCutterPos[CutterIndex].Y = curposY;
                        }
                        catch { }
                        break;
                }
            }
            catch { }
        }

        private void Btn_ToCutter2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.systemParameter.ImageCutter == null)
                {
                    global.systemParameter.ImageCutter = new Bitmap[20];
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    CutterIndex = 1;
                    if (global.systemParameter.SinglePlatMode && PlatIndexT == 1)
                    {
                        CutterIndex = 11;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CutterIndex = 11;
                }
                Btn_SetCutterPos.Content = Lang.T("设定标靶2");
                Btn_SetCutterPos.IsEnabled = true;
                Btn_SetCutter1Pos.Content = Lang.T("设定2");
                Btn_SetCutter1Pos.IsEnabled = true;
                if(global.systemParameter.ImageCutter[CutterIndex]!= null)
                ho_ImageMark = (Bitmap)global.systemParameter.ImageCutter[CutterIndex].Clone();
                Thread moveToCutterThread = new Thread(MoveToCutterFun);
                moveToCutterThread.IsBackground = true;
                moveToCutterThread.Start();
            }
            catch { }
        }

        private void Btn_ToCutter3_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.systemParameter.ImageCutter == null)
                {
                    global.systemParameter.ImageCutter = new Bitmap[20];
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    CutterIndex = 2;
                    if (global.systemParameter.SinglePlatMode && PlatIndexT == 1)
                    {
                        CutterIndex = 12;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CutterIndex = 12;
                }
                Btn_SetCutterPos.Content = Lang.T("设定标靶3");
                Btn_SetCutterPos.IsEnabled = true;
                Btn_SetCutter1Pos.Content = Lang.T("设定3");
                Btn_SetCutter1Pos.IsEnabled = true;
                if(global.systemParameter.ImageCutter[CutterIndex]!=null)
                ho_ImageMark = (Bitmap)global.systemParameter.ImageCutter[CutterIndex].Clone();
                Thread moveToCutterThread = new Thread(MoveToCutterFun);
                moveToCutterThread.IsBackground = true;
                moveToCutterThread.Start();
            }
            catch { }
        }

        private void Btn_ToCutter4_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.systemParameter.ImageCutter == null)
                {
                    global.systemParameter.ImageCutter = new Bitmap[20];
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    CutterIndex = 3;
                    if (global.systemParameter.SinglePlatMode && PlatIndexT == 1)
                    {
                        CutterIndex = 13;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CutterIndex = 13;
                }
                Btn_SetCutterPos.Content = Lang.T("设定标靶4");
                Btn_SetCutterPos.IsEnabled = true;
                Btn_SetCutter1Pos.Content = Lang.T("设定4");
                Btn_SetCutter1Pos.IsEnabled = true;
                if (global.systemParameter.ImageCutter[CutterIndex] != null)
                    ho_ImageMark = (Bitmap)global.systemParameter.ImageCutter[CutterIndex].Clone();
                Thread moveToCutterThread = new Thread(MoveToCutterFun);
                moveToCutterThread.IsBackground = true;
                moveToCutterThread.Start();
            }
            catch { }
        }

        private void Btn_ToCutter5_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.systemParameter.ImageCutter == null)
                {
                    global.systemParameter.ImageCutter = new Bitmap[20];
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    CutterIndex = 4;
                    if (global.systemParameter.SinglePlatMode && PlatIndexT == 1)
                    {
                        CutterIndex = 14;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CutterIndex = 14;
                }
                Btn_SetCutterPos.Content = Lang.T("设定标靶5");
                Btn_SetCutterPos.IsEnabled = true;
                Btn_SetCutter1Pos.Content = Lang.T("设定5");
                Btn_SetCutter1Pos.IsEnabled = true;
                if (global.systemParameter.ImageCutter[CutterIndex] != null)
                    ho_ImageMark = (Bitmap)global.systemParameter.ImageCutter[CutterIndex].Clone();
                Thread moveToCutterThread = new Thread(MoveToCutterFun);
                moveToCutterThread.IsBackground = true;
                moveToCutterThread.Start();
            }
            catch { }
        }

        private void Btn_ToCutter6_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.systemParameter.ImageCutter == null)
                {
                    global.systemParameter.ImageCutter = new Bitmap[20];
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    CutterIndex = 5;
                    if (global.systemParameter.SinglePlatMode && PlatIndexT == 1)
                    {
                        CutterIndex = 15;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CutterIndex = 15;
                }
                Btn_SetCutterPos.Content = Lang.T("设定标靶6");
                Btn_SetCutterPos.IsEnabled = true;
                Btn_SetCutter1Pos.Content = Lang.T("设定6");
                Btn_SetCutter1Pos.IsEnabled = true;
                if (global.systemParameter.ImageCutter[CutterIndex] != null)
                    ho_ImageMark = (Bitmap)global.systemParameter.ImageCutter[CutterIndex].Clone();
                Thread moveToCutterThread = new Thread(MoveToCutterFun);
                moveToCutterThread.IsBackground = true;
                moveToCutterThread.Start();
            }
            catch { }
        }

        private void Btn_SetCutterPos_Click(object sender, RoutedEventArgs e)//设定靶标
        {
            MainWindow.cameraPage.SetrectVisiblity(true);
            try
            {
                switch (CutterIndex)
                {
                    case 0:
                    case 10:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第一刀槽坐标资料吗？\r\n请确认是否位于第一刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutterPos.Content = Lang.T("设定标靶1");
                            Btn_SetCutterPos.IsEnabled = true;
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                            if (ho_Image == null)
                            {
                                Lb_ResolutionCompute.Items.Add(Lang.T("相机获取图像失败"));
                                return;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                            //搜索区域
                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                            if (global.systemParameter.SearchRectangle == null)
                            {
                                global.systemParameter.SearchRectangle = new MyRect[20];
                            }
                            global.systemParameter.SearchRectangle[CutterIndex] = threadParam.SerachRectangle;
                            if (global.systemParameter.CircleRadius == null)
                            {
                                global.systemParameter.CircleRadius = new float[20];
                            }
                            global.systemParameter.CircleRadius[CutterIndex] = threadParam.rectangle.Width / 2;

                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                            Thread thread = new Thread(ThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                        }
                        catch { }
                        break;
                    case 1:
                    case 11:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第二刀槽坐标资料吗？\r\n请确认是否位于第二刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutterPos.Content = Lang.T("设定标靶2");
                            Btn_SetCutterPos.IsEnabled = true;
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                            if (ho_Image == null)
                            {
                                Lb_ResolutionCompute.Items.Add(Lang.T("相机获取图像失败"));
                                return;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                            //搜索区域
                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                            if (global.systemParameter.SearchRectangle == null)
                            {
                                global.systemParameter.SearchRectangle = new MyRect[20];
                            }
                            global.systemParameter.SearchRectangle[CutterIndex] = threadParam.SerachRectangle;
                            if (global.systemParameter.CircleRadius == null)
                            {
                                global.systemParameter.CircleRadius = new float[20];
                            }
                            global.systemParameter.CircleRadius[CutterIndex] = threadParam.rectangle.Width / 2;
                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                            Thread thread = new Thread(ThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                        }
                        catch { }
                        break;
                    case 2:
                    case 12:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第三刀槽坐标资料吗？\r\n请确认是否位于第三刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutterPos.Content = Lang.T("设定标靶3");
                            Btn_SetCutterPos.IsEnabled = true;
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                            if (ho_Image == null)
                            {
                                Lb_ResolutionCompute.Items.Add(Lang.T("相机获取图像失败"));
                                return;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                            //搜索区域
                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                            if (global.systemParameter.SearchRectangle == null)
                            {
                                global.systemParameter.SearchRectangle = new MyRect[20];
                            }
                            global.systemParameter.SearchRectangle[CutterIndex] = threadParam.SerachRectangle;
                            if (global.systemParameter.CircleRadius == null)
                            {
                                global.systemParameter.CircleRadius = new float[20];
                            }
                            global.systemParameter.CircleRadius[CutterIndex] = threadParam.rectangle.Width / 2;
                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                            Thread thread = new Thread(ThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                        }
                        catch { }
                        break;
                    case 3:
                    case 13:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第四刀槽坐标资料吗？\r\n请确认是否位于第四刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutterPos.Content = Lang.T("设定标靶4");
                            Btn_SetCutterPos.IsEnabled = true;
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                            if (ho_Image == null)
                            {
                                Lb_ResolutionCompute.Items.Add(Lang.T("相机获取图像失败"));
                                return;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                            //搜索区域
                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                            if (global.systemParameter.SearchRectangle == null)
                            {
                                global.systemParameter.SearchRectangle = new MyRect[20];
                            }
                            global.systemParameter.SearchRectangle[CutterIndex] = threadParam.SerachRectangle;
                            if (global.systemParameter.CircleRadius == null)
                            {
                                global.systemParameter.CircleRadius = new float[20];
                            }
                            global.systemParameter.CircleRadius[CutterIndex] = threadParam.rectangle.Width / 2;
                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                            Thread thread = new Thread(ThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                        }
                        catch { }
                        break;
                    case 4:
                    case 14:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第五刀槽坐标资料吗？\r\n请确认是否位于第五刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutterPos.Content = Lang.T("设定标靶5");
                            Btn_SetCutterPos.IsEnabled = true;
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                            if (ho_Image == null)
                            {
                                Lb_ResolutionCompute.Items.Add(Lang.T("相机获取图像失败"));
                                return;
                            }

                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                            //搜索区域
                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                            if (global.systemParameter.SearchRectangle == null)
                            {
                                global.systemParameter.SearchRectangle = new MyRect[20];
                            }
                            global.systemParameter.SearchRectangle[CutterIndex] = threadParam.SerachRectangle;
                            if (global.systemParameter.CircleRadius == null)
                            {
                                global.systemParameter.CircleRadius = new float[20];
                            }
                            global.systemParameter.CircleRadius[CutterIndex] = threadParam.rectangle.Width / 2;
                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                            Thread thread = new Thread(ThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                        }
                        catch { }
                        break;
                    case 5:
                    case 15:
                        try
                        {
                            if (ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("确定要设置第六刀槽坐标资料吗？\r\n请确认是否位于第六刀槽位置！"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.No)
                            {
                                return;
                            }
                            Btn_SetCutterPos.Content = Lang.T("设定标靶6");
                            Btn_SetCutterPos.IsEnabled = true;
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                            if (ho_Image == null)
                            {
                                Lb_ResolutionCompute.Items.Add(Lang.T("相机获取图像失败"));
                                return;
                            }
                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                            threadParam.rectangleView.X = 0;
                            threadParam.rectangleView.Y = 0;
                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                            //搜索区域
                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                            if (global.systemParameter.SearchRectangle == null)
                            {
                                global.systemParameter.SearchRectangle = new MyRect[20];
                            }
                            global.systemParameter.SearchRectangle[CutterIndex] = threadParam.SerachRectangle;
                            if (global.systemParameter.CircleRadius == null)
                            {
                                global.systemParameter.CircleRadius = new float[20];
                            }
                            global.systemParameter.CircleRadius[CutterIndex] = threadParam.rectangle.Width / 2;
                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                            Thread thread = new Thread(ThreadFun);
                            thread.IsBackground = true;
                            thread.Start(threadParam);
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();
                                
                            }
                            }
                        catch { }
                        break;
                }
            }
            catch { }
        }

        private void Btn_GetCamera_Click(object sender, RoutedEventArgs e)//取像
        {
            //this.Dispatcher.BeginInvoke(new Action(() =>
            //{
            //    MainWindow.cameraPage.rect.Width = MainWindow.cameraPage.rect1.Width - 20;
            //    MainWindow.cameraPage.rect.Height = MainWindow.cameraPage.rect.Width;
            //}));

            MainWindow.cameraPage.SetrectVisiblity(true);
            try
            {
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                if (ho_Image == null)
                {
                    Lb_ResolutionCompute.Items.Add(Lang.T("相机获取图像失败"));
                    return;
                }
                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                    
                }
                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                Thread thread = new Thread(MarkThreadFun);
                thread.IsBackground = true;
                thread.Start(threadParam);
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                    
                }
            }
            catch { }
        }

        private void Btn_Save_Click(object sender, RoutedEventArgs e)
        {
            Common.Common.SaveSystemData();
            ParamOrg = BinaryFormatterClass.Deserialize() as SystemParam;
            try
            {
               global.cameraOne.UserSetSave();

            }
            catch (Exception ex)
            {
                global.logger.Info(Lang.T("UserSetSave左台版保存失败") + ex);
            }
            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功！ 提示"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.DefaultDesktopOnly);

            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("台板及切割轴即将回待机位，请注意!"), MessageButton.Yes, MessageLevel.Error);

        //    bool ret = true;
        //    int err = 0;
        //    ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
        //    if (!ret)
        //    {
        //        goto ERR;
        //    }
        //    ret = global.CurrCut.MoveToSafePos(ref err);
        //    if (!ret)
        //    {
        //        goto ERR;
        //    }
        //    return;
        //ERR:
        //    string msg = "";
        //    Enum ee = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
        //    if (string.IsNullOrEmpty(msg))
        //        msg = EnumTool.GetEnumDescription(ee);
        //    Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
        }

        public  void MoveToCutterFun()//移动到刀槽位
        {
            try
            {
                if (global.systemParameter.BaseCutterPos[CutterIndex].X == 0 &&
                    global.systemParameter.BaseCutterPos[CutterIndex].Y == 0)
                {
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("请先设定靶标位置\r\n靶标位置未确定！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                    return;
                }
                bool runstate = false;
                float curposX = 0;
                float curposY = 0;
                global.motion.GetMotionStatus(global.CurrCut.AxisX, ref runstate, ref curposX, ref MoErr);
                if (runstate != true)
                {
                    global.motion.GetMotionStatus(global.CurrPlat.DevParameter.AxisIndex, ref runstate, ref curposY, ref MoErr);
                    if (runstate != true)
                    {
                        if (Math.Abs(global.systemParameter.BaseCutterPos[CutterIndex].X - curposX) < 15)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {

                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                float[] poslist = { global.systemParameter.BaseCutterPos[CutterIndex].X, global.systemParameter.BaseCutterPos[CutterIndex].Y };
                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                if (MoErr != 0)
                                {
                                    Common.Common.ShowMessageBox(MoErr);
                                    return;
                                }
                                global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                                if (MoErr != 0)
                                {
                                    Common.Common.ShowMessageBox(MoErr);
                                    return;
                                }
                            }
                            else
                            {
                                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                return;
                            }
                        }
                        else
                        {

                            PointF curPointF = new PointF();
                            if (! global.CurrCut.MoveToCameraFocalDistance(false, true, ref MoErr))
                            {
                                Common.Common.ShowMessageBox(MoErr);
                                return;
                            }
                            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            curPointF.X = global.systemParameter.BaseCutterPos[CutterIndex].X;
                            curPointF.Y = global.systemParameter.BaseCutterPos[CutterIndex].Y;
                            float[] poslist = { curPointF.X, curPointF.Y };
                            global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                            if (MoErr != 0)
                            {
                                Common.Common.ShowMessageBox(MoErr);
                                return;
                            }
                            global.motion.WaitAxis(axislist, poslist, 0.01f, ref MoErr);
                            if (MoErr != 0)
                            {
                                Common.Common.ShowMessageBox(MoErr);
                                return;
                            }
                            if (!global.CurrCut.MoveToCameraFocalDistance(true, true, ref MoErr))
                            {
                                Common.Common.ShowMessageBox(MoErr);
                                return;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void Tb_Displacement_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            //if (Regex.IsMatch(textBox.Text, @"[\u4e00-\u9fbb]+$"))
            //{
            //textBox.Text = "";
            //   e.Handled = true;
            //  return;
            //}
            //匹配只能输入一个小数点的浮点数
            Regex numbeRegex = new Regex("^[0-9]*$");
            //Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            textBox.Text = textBox.Text.Trim();
        }

        private void Tb_CutterSimilarity_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    global.systemParameter.LeftMinScore = Convert.ToInt32(Tb_CutterSimilarity.Text);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.systemParameter.RightMinScore = Convert.ToInt32(Tb_CutterSimilarity.Text);
                }
            }
            catch { }
        }

        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        //DateTime dt1 = DateTime.Now;
        private DateTime[] dtPress = new DateTime[8];
        public void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            //global.isKeyPressing = true;
            int err = 0;
            if (e.Key == Key.Space)
            {
                if (Common.Common.IsAnyControlKeyDown1())
                {
                    return;
                }
                // 忽略系统自动重复，避免长按时反复进入判定逻辑
                if (e.IsRepeat)
                    return;

                global.CameraCanvasClick = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.KeySt = 1;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.KeySt = 1;
                }
                global.CameraCanvasClick = false;
                Lb_ResolutionCompute.Focus();
            }
            else if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[0])
                {
                    dtPress[0] = DateTime.Now;
                    CTIME[0] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[0]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[0] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            AxisParameter parameter = new AxisParameter();
                            parameter.speed = 4f;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                if (global.CurrCut.CutIndex == 1)
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                }
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                            }


                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[1])
                {
                    dtPress[1] = DateTime.Now;
                    CTIME[1] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[1]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[1] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            AxisParameter parameter = new AxisParameter();
                            parameter.speed = 4f;
                            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                            {
                                if (global.CurrCut.CutIndex == 1)
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                }
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                            }
                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[2])
                {
                    dtPress[2] = DateTime.Now;
                    CTIME[2] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[2]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[2] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            AxisParameter parameter = new AxisParameter();
                            parameter.speed = 2f;
                            global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                            }
                            else
                            {
                                MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[3])
                {
                    dtPress[3] = DateTime.Now;
                    CTIME[3] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[3]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[3] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                            }
                            else
                            {
                                MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                            }
                            else
                            {
                                MessageBox.Show(Lang.T("未连接控制器！\r\n请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        catch
                        {
                            MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else if (e.Key == Key.Left)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[4])
                {
                    dtPress[4] = DateTime.Now;
                    CTIME[4] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[4]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[4] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    if (global.CurrCut.CutIndex == 1)
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                    }
                                    else
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                    }
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                }
                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        KEYPRESS[4] = false;
                        int nAxis = global.CurrCut.AxisX;
                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            if (global.CurrCut.CutIndex == 1)
                            {
                                global.motion.Move(nAxis, parameter, -0.01f, false, ref err);
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, 0.01f, false, ref err);
                            }
                        }
                        else
                        {
                            global.motion.Move(nAxis, parameter, -0.01f, false, ref err);
                        }

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }

                }
            }
            else if (e.Key == Key.Right)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[5])
                {
                    dtPress[5] = DateTime.Now;
                    CTIME[5] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[5]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[5] = false;

                    if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrCut.AxisX;
                            //int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 2f;
                                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                                {
                                    if (global.CurrCut.CutIndex == 1)
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                    }
                                    else
                                    {
                                        global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
                                    }
                                }
                                else
                                {
                                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
                                }
                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        KEYPRESS[5] = false;
                        int nAxis = global.CurrCut.AxisX;
                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            if (global.CurrCut.CutIndex == 1)
                            {
                                global.motion.Move(nAxis, parameter, 0.01f, false, ref err);
                            }
                            else
                            {
                                global.motion.Move(nAxis, parameter, -0.01f, false, ref err);
                            }
                        }
                        else
                        {
                            global.motion.Move(nAxis, parameter, 0.01f, false, ref err);
                        }

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }
                }
            }
            else if (e.Key == Key.Up)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[6])
                {
                    dtPress[6] = DateTime.Now;
                    CTIME[6] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[6]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[6] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            //int dir = -1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        KEYPRESS[6] = false;
                        int nAxis = global.CurrCut.AxisY;

                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        global.motion.Move(nAxis, parameter, -0.01f, false, ref err);

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }

                }
            }
            else if (e.Key == Key.Down)
            {
                global.CameraCanvasClick = true;
                e.Handled = true;
                if (CTIME[7])
                {
                    dtPress[7] = DateTime.Now;
                    CTIME[7] = false;
                }
                DateTime dt2 = DateTime.Now;
                TimeSpan ts = dt2.Subtract(dtPress[7]);
                if (ts.TotalMilliseconds > 800)
                {
                    KEYPRESS[7] = false;

                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            //int dir = 1;
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        try
                        {
                            int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            if (global.motion.Handle != (IntPtr)0)
                            {

                                AxisParameter parameter = new AxisParameter();
                                parameter.speed = 0.5f;
                                global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("未连接控制器！\r\n请重新连接。"), MessageButton.Yes, MessageLevel.Error);
                            }
                        }
                        catch
                        {
                            //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                            Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                        }
                    }
                }
                else
                {
                    try
                    {
                        int nAxis = global.CurrCut.AxisY;
                        KEYPRESS[7] = false;
                        AxisParameter parameter = new AxisParameter();
                        parameter.speed = 10f;
                        global.motion.Move(nAxis, parameter, 0.01f, false, ref err);

                    }
                    catch
                    {
                        //MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("Z轴异常！\r\n请检查参数。"), MessageButton.Yes, MessageLevel.Error);
                    }

                }
            }
            global.CameraCanvasClick = false;
     
  
        }

        private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}

            e.Handled = true;
            int err = 0;
            if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[0]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[0] = true;
                CTIME[0] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = 0;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        nAxis = global.LCut.AxisX;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        nAxis = global.RCut.AxisX;
                    }
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        //zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[1]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[1] = true;
                CTIME[1] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = 0;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        nAxis = global.LCut.AxisX;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        nAxis = global.RCut.AxisX;
                    }
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[2]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[2] = true;
                CTIME[2] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[3]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[3] = true;
                CTIME[3] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Left/* && !KEYPRESS[4]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[4] = true;
                CTIME[4] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = 0;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        nAxis = global.LCut.AxisX;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        nAxis = global.RCut.AxisX;
                    }
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Right/* && !KEYPRESS[5]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[5] = true;
                CTIME[5] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = 0;
                    if (global.CurrPlat.PlatName ==1)
                    {
                        nAxis = global.LCut.AxisX;
                    }
                    else if(global.CurrPlat.PlatName == 2)
                    {
                        nAxis = global.RCut.AxisX;
                    }
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Up /*&& !KEYPRESS[6]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[6] = true;
                CTIME[6] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Down/* && !KEYPRESS[7]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[7] = true;
                CTIME[7] = true;
                if (global.CurrPlat.PlatName == 1)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
            {
                for (int i = 0; i < KEYPRESS.Length; i++) KEYPRESS[i] = true;
                for (int i = 0; i < CTIME.Length; i++) CTIME[i] = true;
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.StopAll(ref err, 2);
                }
            }
            //if (!Common.Common.IsAnyControlKeyDown1())
            //{
            //    global.isKeyPressing = false;
            //}
            global.CameraCanvasClick = false;
        }
        public void PageKeyDown(object sender, KeyEventArgs e)
        {
            Window_PreviewKeyDown(sender, e);
        }
        public void PageKeyUp(object sender, KeyEventArgs e)
        {
            Window_PreviewKeyUp(sender, e);
        }

        private void Cb_PlatSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PlatIndexT = Cb_PlatSelect.SelectedIndex;
        }

        private void Cb_1Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.LPlat;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private void Cb_2Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.RPlat;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
                // global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                // global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            global.CameraCanvasClick = false;
        }
    }
}
