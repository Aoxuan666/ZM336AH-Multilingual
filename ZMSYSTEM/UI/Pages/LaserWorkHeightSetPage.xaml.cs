using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Tools;
using Seprays.Cutting;
using Seprays.Model;
using Seprays.Model.Localization;
using Seprays.Motion;
using Seprays.Platform;
using System;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZMSYSTEM.Altimetry;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// 激光作业高度设定页面：
    /// 1. 测高解析度计算
    /// 2. 当前平台测量高度基准值(激光)
    /// 3. 测量基准铣刀高度(复用作业高度界面铣刀对刀流程)
    /// </summary>
    public partial class LaserWorkHeightSetPage : Page, IPageBase
    {
        private const string ThisFile = "LaserWorkHeightSetPage";
        private int MoErr = 0;
        private bool InitCompleted = false;
        private readonly object _obj = new object();
        private bool _isBusy = false;
        private PointF _cutterStartPos = new PointF(0, 0);

        public delegate void ShowParameterWindowHandler();
        public event ShowParameterWindowHandler ShowParameterWindowFun;

        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        private DateTime[] dtPress = new DateTime[8];

        public LaserWorkHeightSetPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Common.Common.WriteMessage(true, ThisFile, "Page_Loaded", (int)SystemErr.Err_None, Lang.T("激光作业高度设定界面加载完成"));
            global.currentPage = CurrentPage.LaserWorkHeightSetPage;
            global.Machine.SetMachineState(MachineState.OPERATE);

            // 设定相机曝光
            global.cameraOne.ExposureTime = global.leftParameter.LightResolutionCompute;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.cameraTwo != null)
            {
                global.cameraTwo.ExposureTime = global.rightParameter.LightResolutionCompute;
            }

            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Hidden;
            if (global.curUserAccount.UserName != "Developer")
            {
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
            }

            int stabTime = global.systemParameter.LaserStabTime > 0 ? global.systemParameter.LaserStabTime : 300;
            Tb_LaserStabTime.Text = stabTime.ToString(CultureInfo.InvariantCulture);

            if (global.systemParameter.LaserLocationZ)
            {
                Cb_UseCcdOffset.IsChecked = true;
                Cb_UseCcdOffset.IsEnabled = true;
            }
            else
            {
                Cb_UseCcdOffset.IsChecked = false;
                Cb_UseCcdOffset.IsEnabled = false;
            }

            // 订阅平台按钮事件
            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
                global.LPlat.RecvEvent += CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
                global.RPlat.RecvEvent += CurrPlat_RecvEvent;
            }

            EnableUI(false);

            float pos = 0;
            int err = 0;
            if (global.LPlat != null)
            {
                global.LPlat.CurrPlatPos = PlatPos.SafePos;
                global.motion.WaitAxis(global.LPlat.DevParameter.AxisIndex, ref MoErr);
                global.motion.WaitAxis(global.LCut.AxisX, ref MoErr);
                global.motion.WaitAxis(global.LCut.AxisZ, ref MoErr);
                global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
                {
                    global.LPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrPlat = global.LPlat;
                    global.CurrCut = global.LCut;
                    MainWindow.cameraPage.CameraChange(1);
                    global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    EnableUI(true);
                }
            }

            if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
            {
                global.RPlat.CurrPlatPos = PlatPos.SafePos;
                global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref MoErr);
                global.motion.WaitAxis(global.RCut.AxisX, ref MoErr);
                global.motion.WaitAxis(global.RCut.AxisZ, ref MoErr);
                global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY2 >= 50.1f)
                {
                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrPlat = global.RPlat;
                    global.CurrCut = global.RCut;
                    MainWindow.cameraPage.CameraChange(2);
                    global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    EnableUI(true);
                }
            }

            SetCameraCont();
            RefreshCurrentPlatformDisplay();
            AddStatusLog(Lang.T("请将平台移入工作位，依次完成解析度、激光基准值与铣刀高度标定。"));
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            int err = 0;
            try
            {
                if (global.LCut != null) global.LCut.ChiefAxisStop(ref err);
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.RCut != null)
                {
                    global.RCut.ChiefAxisStop(ref err);
                }
            }
            catch { }

            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
            }

            PosCheckPopup.IsOpen = false;
            global.CameraCanvasClick = false;
            Common.Common.CloseAllLed();
            MainWindow.mainWindow.ShowMainMenu();
            Common.PublicModelMethod.FlushMemory();
        }

        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = Visibility.Visible;
            MainWindow.cameraPage.SetrectVisiblity(false);
            MainWindow.cameraPage.Setrect1Visiblity(true);
            MainWindow.cameraPage.SetDirecBtnVisual(true);
            MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
            }
            MainWindow.cameraPage.Btn_CameraFocalDistance.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Markrect.Visibility = Visibility.Hidden;
        }

        private void EnableUI(bool enable)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                Btn_CalResolution.IsEnabled = enable;
                Btn_MeasureLaserBase.IsEnabled = enable;
                Btn_PosCheckCutter.IsEnabled = enable;
                Cb_PrincipalAxis.IsEnabled = enable;
                Tb_LaserStabTime.IsEnabled = enable;
                Cb_UseCcdOffset.IsEnabled = enable && global.systemParameter.LaserLocationZ;
            }));
        }

        private int GetActivePlatName()
        {
            return (global.CurrPlat != null && global.CurrPlat.PlatName == 2) ? 2 : 1;
        }

        private void RefreshCurrentPlatformDisplay()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                int platName = GetActivePlatName();
                bool isRight = (platName == 2);
                Tb_CurrentPlatform.Text = isRight ? Lang.T("右平台") : Lang.T("左平台");

                float resolution = global.systemParameter.GetLaserResolution(platName);
                Tb_LaserResolution.Text = resolution.ToString("F6", CultureInfo.InvariantCulture);

                float baseAD = isRight ? global.systemParameter.RightLaserWorkHeightBaseAD : global.systemParameter.LeftLaserWorkHeightBaseAD;
                float baseMeasureZ = isRight ? global.systemParameter.RightLaserWorkHeightBaseMeasureZ : global.systemParameter.LeftLaserWorkHeightBaseMeasureZ;
                float baseCutterZ = isRight ? global.systemParameter.RightLaserWorkHeightBaseCutterZ : global.systemParameter.LeftLaserWorkHeightBaseCutterZ;
                bool baseLaserSet = isRight ? global.systemParameter.RightLaserWorkHeightBaseLaserSet : global.systemParameter.LeftLaserWorkHeightBaseLaserSet;
                bool baseCutterSet = isRight ? global.systemParameter.RightLaserWorkHeightBaseCutterSet : global.systemParameter.LeftLaserWorkHeightBaseCutterSet;

                Tb_BaseLaserAD.Text = baseLaserSet ? baseAD.ToString("F0", CultureInfo.InvariantCulture) : "--";
                Tb_BaseLaserMm.Text = baseLaserSet ? (baseAD * resolution).ToString("F3", CultureInfo.InvariantCulture) : "--";
                Tb_BaseLaserZ.Text = baseLaserSet ? baseMeasureZ.ToString("F3", CultureInfo.InvariantCulture) : "--";
                Tb_BaseCutterZ.Text = baseCutterSet ? baseCutterZ.ToString("F3", CultureInfo.InvariantCulture) : "--";

                string missingItemKey;
                if (global.systemParameter.IsLaserWorkHeightReady(platName, out missingItemKey))
                {
                    Tb_ReadyStatus.Text = Lang.T("当前平台标准参数已标定完成，可用于激光测高生成作业高度。");
                    Tb_ReadyStatus.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(102, 240, 140));
                }
                else
                {
                    Tb_ReadyStatus.Text = Lang.T("待标定项：") + missingItemKey;
                    Tb_ReadyStatus.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 209, 102));
                }
            }));
        }

        private void AddStatusLog(string msg)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                string line = $"[{DateTime.Now:HH:mm:ss}] {msg}";
                Lb_StatusLog.Items.Add(line);
                if (Lb_StatusLog.Items.Count > 50)
                {
                    Lb_StatusLog.Items.RemoveAt(0);
                }
                if (Lb_StatusLog.Items.Count > 0)
                {
                    Lb_StatusLog.ScrollIntoView(Lb_StatusLog.Items[Lb_StatusLog.Items.Count - 1]);
                }
            }));
        }

        private void Tb_Integer_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("^[0-9]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        #region 1. 测高解析度计算

        private async void Btn_CalResolution_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;
            if (global.motion == null || global.motion.Handle == (IntPtr)0)
            {
                MessageBox.Show(Lang.T("未连接控制器！请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int stabTime = 300;
            if (!int.TryParse(Tb_LaserStabTime.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out stabTime) || stabTime < 50)
            {
                stabTime = 300;
                Tb_LaserStabTime.Text = stabTime.ToString(CultureInfo.InvariantCulture);
            }
            global.systemParameter.LaserStabTime = stabTime;

            int platName = GetActivePlatName();
            bool applyCcdOffset = (Cb_UseCcdOffset.IsChecked == true) && global.systemParameter.LaserLocationZ;

            _isBusy = true;
            EnableUI(false);
            MainWindow.cameraPage.canvas.IsEnabled = false;
            AddStatusLog(Lang.T("正在计算测高解析度，请稍候..."));

            try
            {
                bool ret = false;
                float resolution = 0f;
                int ad1 = 0, ad2 = 0;
                string errMsg = string.Empty;

                await Task.Run(() =>
                {
                    int err = 0;
                    if (global.systemParameter.LaserLocationZ)
                    {
                        ICut currCut = platName == 2 ? global.RCut : global.LCut;
                        if (currCut == null)
                        {
                            errMsg = Lang.T("当前平台切割轴未初始化！");
                            return;
                        }

                        float startX = 0f, startY = 0f, startZ = 0f;
                        if (!Common.Common.GetAxisCurrentPos(currCut.AxisX, ref startX) ||
                            !Common.Common.GetAxisCurrentPos(currCut.AxisY, ref startY) ||
                            !Common.Common.GetAxisCurrentPos(currCut.AxisZ, ref startZ))
                        {
                            errMsg = Lang.T("获取当前轴位置失败！");
                            return;
                        }

                        float offsetX = 0f, offsetY = 0f;
                        if (applyCcdOffset)
                        {
                            if (global.IsDoubleSpindles && platName == 2)
                            {
                                offsetX = global.systemParameter.MeaHtCCDOffsetX2;
                                offsetY = global.systemParameter.MeaHtCCDOffsetY2;
                            }
                            else
                            {
                                offsetX = global.systemParameter.MeaHtCCDOffsetX;
                                offsetY = global.systemParameter.MeaHtCCDOffsetY;
                            }
                        }

                        bool movedXY = false;
                        bool acquiredZone = false;
                        Func<bool> shouldAbort = () => global.IsEmerg || global.ForcedStop;
                        try
                        {
                            if (applyCcdOffset && (Math.Abs(offsetX) > 1e-4f || Math.Abs(offsetY) > 1e-4f))
                            {
                                if (!currCut.MoveZToSafe(ref err))
                                {
                                    errMsg = Common.Common.GetErrDescription(err);
                                    return;
                                }
                                float targetX = startX - offsetX;
                                float targetY = startY - offsetY;
                                if (DualSpindleAvoidanceCoordinator.IsDoubleSpindle(global.systemParameter))
                                {
                                    if (!DualSpindleAvoidanceCoordinator.EnsureMoveXSafe(
                                        platName, targetX, global.motion, global.systemParameter, shouldAbort,
                                        ref err, out acquiredZone, false, true))
                                    {
                                        errMsg = Common.Common.GetErrDescription(err);
                                        return;
                                    }
                                }
                                int[] axis = { currCut.AxisX, currCut.AxisY };
                                float[] posList = { targetX, targetY };
                                if (!global.motion.InterpolationMove(2, axis, posList, true, ref err) ||
                                    !global.motion.WaitAxis(axis, posList, 0.1f, ref err))
                                {
                                    errMsg = Common.Common.GetErrDescription(err);
                                    return;
                                }
                                movedXY = true;
                            }

                            ret = LaserAltimetry.CalResolutionEx(platName, startZ, stabTime, out resolution, out ad1, out ad2, out errMsg);
                        }
                        finally
                        {
                            if (movedXY)
                            {
                                int backErr = 0;
                                currCut.MoveZToSafe(ref backErr);
                                int[] backAxis = { currCut.AxisX, currCut.AxisY };
                                float[] backPos = { startX, startY };
                                global.motion.InterpolationMove(2, backAxis, backPos, true, ref backErr);
                                global.motion.WaitAxis(backAxis, backPos, 0.1f, ref backErr);
                                global.motion.Move(currCut.AxisZ, startZ, true, ref backErr);
                                global.motion.WaitAxis(currCut.AxisZ, startZ, 0.1f, ref backErr);
                            }
                            if (acquiredZone)
                            {
                                int relErr = 0;
                                DualSpindleAvoidanceCoordinator.ReleaseZone(
                                    platName, global.motion, global.systemParameter, true, !ret, shouldAbort, ref relErr);
                            }
                        }
                    }
                    else if (global.systemParameter.LaserLocationMZ)
                    {
                        float startMZ = 0f;
                        if (!Common.Common.GetAxisCurrentPos(global.systemParameter.iAxisMZ, ref startMZ))
                        {
                            errMsg = Lang.T("获取当前轴位置失败！");
                            return;
                        }
                        ret = LaserAltimetry.CalResolutionEx(platName, startMZ, stabTime, out resolution, out ad1, out ad2, out errMsg);
                    }
                    else
                    {
                        errMsg = Lang.T("请先在硬体设定中配置镭射安装位置(Z轴或移载)！");
                    }
                });

                if (ret)
                {
                    RefreshCurrentPlatformDisplay();
                    string okMsg = $"{Lang.T("测高解析度计算成功：")}{resolution:F6} mm/AD (AD1={ad1}, AD2={ad2})";
                    AddStatusLog(okMsg);
                    MessageBox.Show(okMsg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    string failMsg = Lang.T("计算测高解析度失败：") + errMsg;
                    AddStatusLog(failMsg);
                    MessageBox.Show(failMsg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                AddStatusLog(Lang.T("计算测高解析度异常：") + ex.Message);
                MessageBox.Show(Lang.T("计算测高解析度异常：") + ex.Message, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _isBusy = false;
                MainWindow.cameraPage.canvas.IsEnabled = true;
                EnableUI(true);
            }
        }

        #endregion

        #region 2. 当前平台测量高度基准值(激光)

        private async void Btn_MeasureLaserBase_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;
            if (global.motion == null || global.motion.Handle == (IntPtr)0)
            {
                MessageBox.Show(Lang.T("未连接控制器！请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int stabTime = 300;
            if (int.TryParse(Tb_LaserStabTime.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out stabTime) && stabTime >= 50)
            {
                global.systemParameter.LaserStabTime = stabTime;
            }

            int platName = GetActivePlatName();
            bool applyCcdOffset = (Cb_UseCcdOffset.IsChecked == true) && global.systemParameter.LaserLocationZ;

            _isBusy = true;
            EnableUI(false);
            MainWindow.cameraPage.canvas.IsEnabled = false;
            AddStatusLog(Lang.T("正在测量当前平台激光高度基准值..."));

            try
            {
                bool ret = false;
                int laserAD = 0;
                float measureZ = 0f;
                string errMsg = string.Empty;

                await Task.Run(() =>
                {
                    ret = LaserAltimetry.MeasureLaserAtCurrentCcdPoint(
                        platName, applyCcdOffset, null, out laserAD, out measureZ, out errMsg);
                });

                if (ret)
                {
                    if (platName == 2)
                    {
                        global.systemParameter.RightLaserWorkHeightBaseAD = laserAD;
                        global.systemParameter.RightLaserWorkHeightBaseMeasureZ = measureZ;
                        global.systemParameter.RightLaserWorkHeightBaseLaserSet = true;
                    }
                    else
                    {
                        global.systemParameter.LeftLaserWorkHeightBaseAD = laserAD;
                        global.systemParameter.LeftLaserWorkHeightBaseMeasureZ = measureZ;
                        global.systemParameter.LeftLaserWorkHeightBaseLaserSet = true;
                    }

                    Common.Common.SaveSystemData();
                    float res = global.systemParameter.GetLaserResolution(platName);
                    string platText = platName == 2 ? Lang.T("右平台") : Lang.T("左平台");
                    string msg = $"{platText} {Lang.T("激光基准值标定成功：")}AD={laserAD}, {Lang.T("高度=")}{(laserAD * res):F3}mm, Z={measureZ:F3}mm";
                    Common.Common.WriteMessage(true, ThisFile, "Btn_MeasureLaserBase_Click", (int)SystemErr.Err_None, msg);
                    AddStatusLog(msg);
                    RefreshCurrentPlatformDisplay();
                }
                else
                {
                    string failMsg = Lang.T("激光基准值测量失败：") + errMsg;
                    Common.Common.WriteMessage(false, ThisFile, "Btn_MeasureLaserBase_Click", (int)SystemErr.ERR_ALTIMETRY, failMsg);
                    AddStatusLog(failMsg);
                    MessageBox.Show(failMsg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                AddStatusLog(Lang.T("激光基准值测量异常：") + ex.Message);
                MessageBox.Show(Lang.T("激光基准值测量异常：") + ex.Message, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _isBusy = false;
                MainWindow.cameraPage.canvas.IsEnabled = true;
                EnableUI(true);
            }
        }

        #endregion

        #region 3. 测量铣刀高度（复用作业高度界面流程）

        private void Cb_PrincipalAxis_Checked(object sender, RoutedEventArgs e)
        {
            if (!global.motion.Opened)
            {
                MessageBox.Show(Lang.T("未链接到控制器!"), Lang.T("提示"));
                Cb_PrincipalAxis.IsChecked = false;
                return;
            }
            try
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    int err = 0;
                    global.CurrCut.ChiefAxisStart(CutterType.Milling, ref err);
                }));
            }
            catch { }
        }

        private void Cb_PrincipalAxis_Unchecked(object sender, RoutedEventArgs e)
        {
            if (!global.motion.Opened) return;
            try
            {
                int err = 0;
                global.CurrCut.ChiefAxisStop(ref err);
            }
            catch { }
        }

        private async void Btn_PosCheckCutter_Click(object sender, RoutedEventArgs e)
        {
            if (_isBusy) return;
            if (global.motion == null || global.motion.Handle == (IntPtr)0)
            {
                MessageBox.Show(Lang.T("未连接控制器！请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _isBusy = true;
            global.CameraCanvasClick = true;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.cameraPage.CameraPopup.IsOpen = false;
            Btn_Close.IsEnabled = false;
            Btn_SaveReturn.IsEnabled = false;
            Btn_Cancel.IsEnabled = false;
            EnableUI(false);

            bool movedOk = false;
            string errMsg = string.Empty;
            await Task.Run(() =>
            {
                int err = 0;
                if (!global.CurrCut.MoveZToSafe(ref err))
                {
                    errMsg = Lang.T("Z轴没有移动到原点位置！");
                    return;
                }

                float x = 0f, y = 0f;
                global.motion.GetPosition(global.CurrCut.AxisX, ref x, ref err);
                global.motion.GetPosition(global.CurrCut.AxisY, ref y, ref err);
                _cutterStartPos = new PointF(x, y);

                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                float[] poslist = { global.systemParameter.deviationXY.X, global.systemParameter.deviationXY.Y };
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                {
                    poslist = new float[] { global.systemParameter.deviationXY2.X, global.systemParameter.deviationXY2.Y };
                }

                if (!global.motion.InterpolationMove(2, axislist, poslist, false, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    return;
                }
                if (!global.motion.WaitAxis(axislist, poslist, 0.1f, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                    return;
                }
                movedOk = true;
            });

            global.CameraCanvasClick = false;
            if (movedOk)
            {
                PosCheckPopup.VerticalOffset = 20;
                PosCheckPopup.HorizontalOffset = 5;
                PosCheckPopup.IsOpen = true;
                AddStatusLog(Lang.T("铣刀已移至对位点上方，请点动Z轴使铣刀轻触基准面后点击确认。"));
            }
            else
            {
                _isBusy = false;
                Btn_Close.IsEnabled = true;
                Btn_SaveReturn.IsEnabled = true;
                Btn_Cancel.IsEnabled = true;
                MainWindow.cameraPage.canvas.IsEnabled = true;
                EnableUI(true);
                MessageBox.Show(string.IsNullOrEmpty(errMsg) ? Lang.T("移动到铣刀对位位置失败！") : errMsg,
                    Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZUp_PosCheck_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            try
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter ap = new AxisParameter();
                    float spd = 1f;
                    float.TryParse(Cb_Step_PosCheck.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out spd);
                    ap.speed = spd > 0 ? spd : 1f;
                    global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)(-1), ref MoErr);
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZUp_PosCheck_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            global.motion.Stop(global.CurrCut.AxisZ, ref MoErr, 2);
            global.CameraCanvasClick = false;
        }

        private void Bt_ZDown_PosCheck_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            try
            {
                if (global.motion.Handle != (IntPtr)0)
                {
                    AxisParameter ap = new AxisParameter();
                    float spd = 1f;
                    float.TryParse(Cb_Step_PosCheck.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out spd);
                    ap.speed = spd > 0 ? spd : 1f;
                    global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)1, ref MoErr);
                }
                else
                {
                    MessageBox.Show(Lang.T("未连接控制器！请重新连接。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZDown_PosCheck_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            global.motion.Stop(global.CurrCut.AxisZ, ref MoErr, 2);
            global.CameraCanvasClick = false;
        }

        private async void Btn_CutterHeightSet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                float curPos = 0f;
                int nAxis = global.CurrCut.AxisZ;
                if (!global.motion.GetPosition(nAxis, ref curPos, ref MoErr))
                {
                    MessageBox.Show(Lang.T("获取Z轴当前位置失败！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int platName = GetActivePlatName();
                if (platName == 2)
                {
                    global.systemParameter.RightLaserWorkHeightBaseCutterZ = curPos;
                    global.systemParameter.RightLaserWorkHeightBaseCutterSet = true;
                }
                else
                {
                    global.systemParameter.LeftLaserWorkHeightBaseCutterZ = curPos;
                    global.systemParameter.LeftLaserWorkHeightBaseCutterSet = true;
                }
                Common.Common.SaveSystemData();

                string platText = platName == 2 ? Lang.T("右平台") : Lang.T("左平台");
                string logMsg = $"{platText} {Lang.T("基准铣刀高度标定成功：")}{curPos:F3} mm";
                Common.Common.WriteMessage(true, ThisFile, "Btn_CutterHeightSet_Click", (int)SystemErr.Err_None, logMsg);
                AddStatusLog(logMsg);
                RefreshCurrentPlatformDisplay();

                PosCheckPopup.IsOpen = false;
                await ReturnToCameraPosAsync();
            }
            catch (Exception ex)
            {
                AddStatusLog(Lang.T("基准铣刀高度设定异常：") + ex.Message);
            }
        }

        private async void Btn_PosCheckPopupClose_Click(object sender, RoutedEventArgs e)
        {
            PosCheckPopup.IsOpen = false;
            await ReturnToCameraPosAsync();
        }

        private async Task ReturnToCameraPosAsync()
        {
            string errMsg = string.Empty;
            await Task.Run(() =>
            {
                int err = 0;
                if (!global.CurrCut.MoveZToSafe(ref err))
                {
                    errMsg = Lang.T("Z轴没有移动到原点位置！");
                    return;
                }
                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                float[] poslist = { _cutterStartPos.X, _cutterStartPos.Y };
                if (!global.motion.InterpolationMove(2, axislist, poslist, true, ref err) ||
                    !global.motion.WaitAxis(axislist, poslist, 0.1f, ref err))
                {
                    errMsg = Common.Common.GetErrDescription(err);
                }
            });

            _isBusy = false;
            Btn_Close.IsEnabled = true;
            Btn_SaveReturn.IsEnabled = true;
            Btn_Cancel.IsEnabled = true;
            MainWindow.cameraPage.canvas.IsEnabled = true;
            EnableUI(true);

            if (!string.IsNullOrEmpty(errMsg))
            {
                MessageBox.Show(errMsg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region 保存/返回与平台事件

        private void Btn_SaveReturn_Click(object sender, RoutedEventArgs e)
        {
            int stabTime;
            if (int.TryParse(Tb_LaserStabTime.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out stabTime) && stabTime >= 50)
            {
                global.systemParameter.LaserStabTime = stabTime;
            }
            Common.Common.SaveSystemData();
            CloseAndReturnToParameterWindow();
        }

        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            CloseAndReturnToParameterWindow();
        }

        private void CloseAndReturnToParameterWindow()
        {
            int err = 0;
            try
            {
                if (global.LCut != null) global.LCut.ChiefAxisStop(ref err);
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.RCut != null)
                {
                    global.RCut.ChiefAxisStop(ref err);
                }
            }
            catch { }

            PosCheckPopup.IsOpen = false;
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
            MainWindow.mainWindow.ShowMainMenu();
            ShowParameterWindowFun?.Invoke();
        }

        private void CurrPlat_RecvEvent(string sType, int flag)
        {
            bool ret = true;
            int err = 0;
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
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MainWindow.cameraPage.CameraChange(1);
                    }
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                                    global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                                    MainWindow.cameraPage.SetCursor(0);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret) goto ERR;
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
                                if (!ret) goto ERR;
                                EnableUI(true);
                                RefreshCurrentPlatformDisplay();
                                Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
                                if (!ret) goto ERR;
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret) goto ERR;
                                EnableUI(false);
                                Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    PosCheckPopup.IsOpen = false;
                                    MainWindow.cameraPage.canvas.IsEnabled = false;
                                    Common.Common.CloseAllPopups();
                                }));
                            }
                            break;
                    }
                }
                else if (flag == 2)
                {
                    if (global.LPlat.CurrPlatPos != PlatPos.SafePos || global.LPlat.DevParameter.State == TaskState.WORK)
                    {
                        global.RPlat.ClearPlatClickState();
                        InitCompleted = false;
                        return;
                    }
                    global.CurrPlat = global.RPlat;
                    global.CurrCut = global.RCut;
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MainWindow.cameraPage.CameraChange(2);
                    }
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                Dispatcher.BeginInvoke(new Action(() =>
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
                                if (!ret) goto ERR;
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
                                if (!ret) goto ERR;
                                EnableUI(true);
                                RefreshCurrentPlatformDisplay();
                                Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
                                if (!ret) goto ERR;
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret) goto ERR;
                                EnableUI(false);
                                Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    PosCheckPopup.IsOpen = false;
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
                InitCompleted = false;
                Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                string msg = EnumTool.GetEnumDescription(e);
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
        }

        #endregion

        #region IPageBase 键盘微调支持

        public void PageKeyDown(object sender, KeyEventArgs e)
        {
            if (_isBusy) return;
            global.CameraCanvasClick = true;
            int err = 0;

            if (e.Key == Key.Space)
            {
                if (Common.Common.IsAnyControlKeyDown1() || e.IsRepeat) return;
                if (global.CurrPlat != null)
                {
                    if (global.CurrPlat.PlatName == 1) global.leftParameter.KeySt = 1;
                    else if (global.CurrPlat.PlatName == 2) global.rightParameter.KeySt = 1;
                }
                global.CameraCanvasClick = false;
            }
            else if (e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Up || e.Key == Key.Down)
            {
                if (global.CurrPlat == null || global.CurrCut == null || global.motion.Handle == (IntPtr)0) return;
                e.Handled = true;
                bool isShift = Keyboard.Modifiers == ModifierKeys.Shift;
                int keyIdx = (e.Key == Key.Left ? 0 : e.Key == Key.Right ? 1 : e.Key == Key.Up ? 2 : 3) + (isShift ? 0 : 4);

                if (CTIME[keyIdx])
                {
                    dtPress[keyIdx] = DateTime.Now;
                    CTIME[keyIdx] = false;
                }
                double elapsedMs = (DateTime.Now - dtPress[keyIdx]).TotalMilliseconds;
                KEYPRESS[keyIdx] = false;

                try
                {
                    if (e.Key == Key.Left || e.Key == Key.Right)
                    {
                        int nAxis = global.CurrCut.AxisX;
                        bool invertX = global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrCut.CutIndex != 1;
                        bool moveInc = (e.Key == Key.Right) ^ invertX;
                        AxisParameter ap = new AxisParameter();
                        if (elapsedMs > 800)
                        {
                            ap.speed = isShift ? 4f : 2f;
                            global.motion.Move(nAxis, ap, moveInc ? MotionDirection.Increment : MotionDirection.Decrement, ref err);
                        }
                        else if (!isShift)
                        {
                            ap.speed = 10f;
                            global.motion.Move(nAxis, ap, moveInc ? 0.01f : -0.01f, false, ref err);
                        }
                    }
                    else
                    {
                        int nAxis = global.CurrPlat.DevParameter.AxisIndex;
                        bool moveInc = (e.Key == Key.Down);
                        AxisParameter ap = new AxisParameter();
                        if (elapsedMs > 800)
                        {
                            ap.speed = isShift ? 2f : 0.5f;
                            global.motion.Move(nAxis, ap, moveInc ? MotionDirection.Increment : MotionDirection.Decrement, ref err);
                        }
                        else if (!isShift)
                        {
                            ap.speed = 10f;
                            global.motion.Move(nAxis, ap, moveInc ? 0.01f : -0.01f, false, ref err);
                        }
                    }
                }
                catch { }
            }
        }

        public void PageKeyUp(object sender, KeyEventArgs e)
        {
            int err = 0;
            if (e.Key == Key.Left || e.Key == Key.Right)
            {
                KEYPRESS[0] = KEYPRESS[1] = KEYPRESS[4] = KEYPRESS[5] = true;
                CTIME[0] = CTIME[1] = CTIME[4] = CTIME[5] = true;
                if (global.CurrCut != null && global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrCut.AxisX, ref err, 2);
                }
            }
            else if (e.Key == Key.Up || e.Key == Key.Down)
            {
                KEYPRESS[2] = KEYPRESS[3] = KEYPRESS[6] = KEYPRESS[7] = true;
                CTIME[2] = CTIME[3] = CTIME[6] = CTIME[7] = true;
                if (global.CurrPlat != null && global.motion.Handle != (IntPtr)0)
                {
                    global.motion.Stop(global.CurrPlat.DevParameter.AxisIndex, ref err, 2);
                }
            }
            else if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
            {
                for (int i = 0; i < KEYPRESS.Length; i++) { KEYPRESS[i] = true; CTIME[i] = true; }
                if (global.motion.Handle != (IntPtr)0)
                {
                    global.motion.StopAll(ref err, 2);
                }
            }
            global.CameraCanvasClick = false;
        }

        #endregion
    }
}
