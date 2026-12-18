using Seprays.Model.Localization;
using HalconDotNet;
using IoTClient;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Math;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.ThreadManage;
using Seprays.Core.Tools;
using Seprays.Model;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using ZMQX.CPK;
using ZMQX.CPK.Model;
using ZMSYSTEM.Common;
using ZMSYSTEM.CPK;
using ZMSYSTEM.Language;
using ZMSYSTEM.Services;
using ZMSYSTEM.UI.Pages;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using Seprays.Apparatus.Model;
using EdgeAlignInspect;
using Seprays.MarkVision;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI
{

    /// <summary>
    /// MobileCarrierWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MobileCarrierWindow : Window
    {
        /// <summary>
        /// 套用联动-基板板宽
        /// </summary>
        private const int APPLY_LINK_BASE_BOARD_WIDTH = (1 << 0);

        /// <summary>
        /// 套用联动操作
        /// </summary>
        private int applyLinkOperation = 0;

        private Color vacuumCloseClr = Color.FromRgb(0x78, 0x78, 0x78);
        private Color vacuumOpenClr = Colors.Green;
        public static MobileCameraPage cameraPage = null;
        private const string ThisFile = "MobileCarrierWindow";
        /// <summary>
        /// 置料数据
        /// </summary>
        public List<PlaceMaterialFormData> placeMaterialFormDatas = new List<PlaceMaterialFormData>();
     
        /// <summary>
        /// 取料数据
        /// </summary>
        public List<PlaceMaterialFormData> getMaterialFormDatas = new List<PlaceMaterialFormData>();
        public List<DischargingFormData> OKMaterialFormDatas = new List<DischargingFormData>();
        public List<DischargingFormData> NGMaterialFormDatas = new List<DischargingFormData>();
        public int SetIndex = 1;
        private DispatcherTimer dpTimer; //在UI线程中，当UI线程暂停时，dpTimer也会中断。
        public LRParam lrParamOrg;
        public bool MRun = false;
        private int err = 0;
        private TaskState state = TaskState.IDEL;
        //private ParaPositionPage paraPositionPage = null;
        public DataViewModel dataViewModel = new DataViewModel();
        /// <summary>
        /// PLC运动锁
        /// </summary>
        public object plcMoveLock = new object();
        public TaskState _taskState = TaskState.IDEL;

        /// <summary>
        /// 选中的tab页类型
        /// </summary>
        private DATAGRID_TYPE selectDataGridType = DATAGRID_TYPE.NONE;
        private string dgSelectedColumn = string.Empty;
        /// <summary>
        /// 是否加载完成
        /// </summary>
        private bool isLoaded = false;

        //当前平台
        public int currPlat = 1;
        public bool cameraShow = false;

        //按键状态记忆
        public MobileCarrierWindow()
        {
            InitializeComponent();
            this.Closed += (s, e) =>
            {
                if (dpTimer != null)
                {
                    dpTimer.Stop();
                    dpTimer.Tick -= Dptimer_Tick;
                }
                cameraPage?.CameraSwitch(false);
                MainWindow.mainWindow?.dpTimer?.Start();
            };
            MainWindow.mainWindow.dpTimer.Stop();
            dpTimer = new DispatcherTimer();
            dpTimer.Interval = TimeSpan.FromMilliseconds(100);
            if (MainWindow.g_moduleErr[2] == true)
            {
                dpTimer.Tick += Dptimer_Tick;
                dpTimer.Start();
            }

            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                Btn_OutputTrackWidth.Visibility = Visibility.Hidden;

                Btn_RightPlaten.Visibility = Visibility.Visible;
                Btn_RightPlatenUp.Visibility = Visibility.Visible;
                Btn_RightPlatenDown.Visibility = Visibility.Visible;
                Btn_RightPlatenIn.Visibility = Visibility.Visible;
                Btn_RightPlatenOut.Visibility = Visibility.Visible;
                B300AT1.Visibility = Visibility.Visible;
                B300AT2.Visibility = Visibility.Visible;
                B360AT1.Visibility = Visibility.Hidden;
                Feed.IsSelected = true;
                TransferOnline.Visibility = Visibility.Collapsed;
            }
            else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
            {
                B300AT1.Visibility = Visibility.Hidden;
                B300AT2.Visibility = Visibility.Hidden;
                B360AT1.Visibility = Visibility.Visible;
                Feed.Visibility = Visibility.Hidden;
                PlaceMaterial.Visibility = Visibility.Hidden;
                TakeMaterial.Visibility = Visibility.Hidden;
                PutMaterial.Visibility = Visibility.Hidden;
            }

            if (!global.IsOnLine)
            {
                border1.Visibility = Visibility.Hidden;
                border2.Visibility = Visibility.Hidden;
                border3.Visibility = Visibility.Hidden;
                border4.Visibility = Visibility.Hidden;
                border5.Visibility = Visibility.Hidden;

                IOFarceSet.Visibility = Visibility.Hidden;
                B300AT1.Visibility = Visibility.Hidden;
                B300AT2.Visibility = Visibility.Hidden;
                B360AT1.Visibility = Visibility.Visible;
            }

            if (global.systemParameter.EnableRightPlatform)
            {
                Btn_RightPlaten.Visibility = Visibility.Hidden;
                Btn_RightPlatenUp.Visibility = Visibility.Hidden;
                Btn_RightPlatenDown.Visibility = Visibility.Hidden;
                Btn_RightPlatenIn.Visibility = Visibility.Hidden;
                Btn_RightPlatenOut.Visibility = Visibility.Hidden;
            }
            if (global.systemParameter.EnableLeftPlatform)
            {
                Btn_LeftPlaten.Visibility = Visibility.Hidden;
                Btn_LeftPlatenUp.Visibility = Visibility.Hidden;
                Btn_LeftPlatenDown.Visibility = Visibility.Hidden;
                Btn_LeftPlatenIn.Visibility = Visibility.Hidden;
                Btn_PlatenOut.Visibility = Visibility.Hidden;
            }

            if (global.RPlat == null || global.systemParameter.SinglePlatMode)
            {
                Btn_RightPlaten.Visibility = Visibility.Hidden;
                Btn_RightPlatenUp.Visibility = Visibility.Hidden;
                Btn_RightPlatenDown.Visibility = Visibility.Hidden;
                Btn_RightPlatenIn.Visibility = Visibility.Hidden;
                Btn_RightPlatenOut.Visibility = Visibility.Hidden;
                Tb_Curpos_Y2.Visibility = Visibility.Hidden;
                lb_Curpos_Y2.Visibility = Visibility.Hidden;
            }
            if (global.systemParameter.DischargeType != Seprays.Model.Enum.TrayTran.DischargeTypeEnum.EX_FIXTURE2_TRANSPORT)
            {
                Btn_TransportPos.Visibility = Visibility.Hidden;
            }

            global.Machine.SetMachineState(MachineState.OPERATE);

            DataContext = this;

            CPKTest.DataContext = dataViewModel;
        }


        /// <summary>
        /// 通知按钮变色
        /// </summary>
        /// <param name="button"></param>
        /// <param name="address"></param>
        /// <param name="Out"></param>
        public void ContentControlDisplay(Button button, int address)
        {
            int err = 0; UInt32 Out = 0;

            global.motion.GetInput(address, ref Out, ref err);

            if (Out == 0)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    button.Background = new SolidColorBrush(Colors.Gray);
                }));
            }
            else if (Out == 1)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    button.Background = new SolidColorBrush(Colors.Red);
                }));
            }
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    button.Background = new SolidColorBrush(Colors.White);
                }));
            }
        }

        /// <summary>
        /// 通知按钮变色
        /// </summary>
        /// <param name="button"></param>
        /// <param name="address"></param>
        /// <param name="Out"></param>
        public void ContentControlDisplay(Border button, int address)
        {
            int err = 0; UInt32 Out = 0;

            global.motion.GetInput(address, ref Out, ref err);

            if (Out == 0)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    button.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }));
            }
            else if (Out == 1)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    button.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }));
            }
            else
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    button.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }));
            }
        }
        /// <summary>
        /// 监控信号
        /// </summary>
        /// <param name="num">数量</param>
        /// <param name="textBox">控件</param>
        /// <param name="flag">是否待废料</param>
        private void CheckVacuumStatus(int num, bool feed)
        {
            var inputIndices = new List<int>();
            for (int i = 1; i <= num; i++)
            {
                if (feed)
                {
                    switch (i)
                    {
                        case 1: inputIndices.Add(global.systemIO.Input.TakePcb1.index); break;
                        case 2: inputIndices.Add(global.systemIO.Input.TakePcb2.index); break;
                        case 3: inputIndices.Add(global.systemIO.Input.TakePcb3.index); break;
                        case 4: inputIndices.Add(global.systemIO.Input.TakePcb4.index); break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 1: inputIndices.Add(global.systemIO.Input.PushPcb1.index); break;
                        case 2: inputIndices.Add(global.systemIO.Input.PushPcb2.index); break;
                        case 3: inputIndices.Add(global.systemIO.Input.PushPcb3.index); break;
                        case 4: inputIndices.Add(global.systemIO.Input.PushPcb4.index); break;
                    }
                }
            }
            if (FeedVacuumAdsorptionStatus == 2)
            {
                inputIndices.Add(global.systemIO.Input.TakeBoard.index);
            }
            int err = 0;
            bool allValid = true;
            foreach (var index in inputIndices)
            {
                uint ioState = 0;
                global.motion.GetInput(index, ref ioState, ref err);
                Console.WriteLine($"IO信号:{index},输出值{ioState}");
                if (ioState != 1)
                {
                    allValid = false;
                    break;
                }
            }
            UpdateVacuumStatusUI(allValid, feed);
        }
        /// <summary>
        /// 设置控件UI
        /// </summary>
        /// <param name="isAllValid"></param>
        /// <param name="textBox"></param>
        private void UpdateVacuumStatusUI(bool isAllValid, bool feed)
        {
            Color targetColor = isAllValid ? Color.FromRgb(255, 255, 0) : Color.FromRgb(120, 120, 120);
            if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
            {
                if (feed)
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_FeedVacuumStatus.Background = new SolidColorBrush(targetColor);
                    }));
                }
                else
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_OutputMaterialVacuumStatus.Background = new SolidColorBrush(targetColor);
                    }));
                }
            }
            else
            {
                if (OutputMaterialVacuumAdsorptionStatus == 2)
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_OutputMaterialVacuumStatus.Background = new SolidColorBrush(targetColor);
                    }));
                }
                else
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_OutputMaterialVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }));
                }

                if (FeedVacuumAdsorptionStatus == 2)
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_FeedVacuumStatus.Background = new SolidColorBrush(targetColor);
                    }));
                }
                else
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_FeedVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }));
                }
            }
        }
        private void Dptimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!global.IsOnLine) return;
                //入料检知
                ContentControlDisplay(Bd_FeedInStatus, global.systemIO.Input.FeedingTrackInIo.index);
                //ContentControlDisplay(Bd_FeedInStatus1, global.systemIO.Input.FeedingTrackInIo2.index);
                //入料输送停止检知
                ContentControlDisplay(Bd_FeedStopStatus, global.systemIO.Input.FeedingTrackOutIo.index);
                //ContentControlDisplay(Bd_FeedStopStatus2, global.systemIO.Input.FeedingTrackOutIoDoubleIn.index);
                //出料通知
                ContentControlDisplay(Bd_OutputMaterialOutStatus, global.systemIO.Input.OutTrackInIo.index);
                ContentControlDisplay(Bd_OutputMaterialStopStatus, global.systemIO.Input.OutTrackOutIo.index);
                //出料允许
                ContentControlDisplay(bt_AllowOutDownstream1ManualSwitch, global.systemIO.Input.PushAllow.index);
                
                if (FeedVacuumAdsorptionStatus == 2)
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        CheckVacuumStatus(int.Parse(tb_InVacuumNum.Text), true);
                    }));
            
                }
                if (OutputMaterialVacuumAdsorptionStatus == 2)
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        CheckVacuumStatus(int.Parse(tb_OutVacuumNum.Text), true);
                    }));

                }

                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                {
                    CheckVacuumStatus(global.systemParameter.OutVacuumGroupQty, false);
                }

                float curpos = 0;
                int nAxis = global.systemParameter.iAxisMX;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MX.Text = curpos.ToString("f3");
                Tb_Curpos_MX1.Text = curpos.ToString("f3");
                Tb_Curpos_MX_Car.Text = curpos.ToString("f3");
                nAxis = global.systemParameter.iAxisMZ;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MZ.Text = curpos.ToString("f3");
                Tb_Curpos_MZ1.Text = curpos.ToString("f3");
                Tb_Curpos_MZ_Car.Text = curpos.ToString("f3");
                nAxis = global.systemParameter.iAxisY1;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_Y1.Text = curpos.ToString("f3");

                if (global.systemParameter.iAxisY2 != -1)
                {
                    nAxis = global.systemParameter.iAxisY2;
                    curpos = 0;
                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                    Tb_Curpos_Y2.Text = curpos.ToString("f3");
                }
                if (global.systemParameter.iAxisCJ != -1)
                {
                    nAxis = global.systemParameter.iAxisCJ;
                    curpos = 0;
                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                    Tb_Curpos_CJ.Text = curpos.ToString("f3");
                }


                nAxis = global.systemParameter.iAxisMY;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MY1.Text = curpos.ToString("f3");
                Tb_Curpos_MY_Car.Text = curpos.ToString("f3");
                nAxis = global.systemParameter.iAxisMR;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MR1.Text = curpos.ToString("f3");
                Tb_Curpos_MR_Car.Text = curpos.ToString("f3");

                uint iostate = 0;
                uint iostate1 = 0;

                if(WasteMaterialVacuumAdsorptionStatus ==2)
                {
                    global.motion.GetInput(global.systemIO.Input.TakeBoard.index, ref iostate, ref err);
                    if (iostate == 1 || iostate1 == 1)
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            Bd_WasteMaterialVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        }));
                    }
                    else
                    {
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            Bd_WasteMaterialVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        }));
                    }
                }

                //移栽置板检测
                global.motion.GetInput(global.systemIO.Input.Palletize1.index, ref iostate, ref err);
                global.motion.GetInput(global.systemIO.Input.Palletize2.index, ref iostate1, ref err);
                if (iostate == 1 || iostate1 == 1)
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_MaterialPlacementVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    }));
                }
                else
                {
                    this.Dispatcher.Invoke(new Action(() =>
                    {
                        Bd_MaterialPlacementVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }));
                }

                if (global.systemIO.Input.PushAllow.enable)
                {
                    GetIO(global.systemIO.Input.PushAllow.index, bt_AllowOutDownstream1ManualSwitch);
                }

                if (global.systemIO.Input.PushAllow2.enable)
                {
                    GetIO(global.systemIO.Input.PushAllow2.index, bt_AllowOutDownstream2ManualSwitch);
                }


            }
            catch { }
        }
        /// <summary>
        /// 设置控件UI
        /// </summary>
        /// <param name="isAllValid"></param>
        /// <param name="textBox"></param>
        private void UpdateVacuumStatusUI(bool isAllValid, TextBox textBox)
        {
            Color targetColor = isAllValid ? Color.FromRgb(255, 255, 0) : Color.FromRgb(120, 120, 120);
            if (textBox == tb_InVacuumNum)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Bd_FeedVacuumStatus.Background = new SolidColorBrush(targetColor);
                }));
            }
            if (textBox == tb_OutVacuumNum)
            {
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Bd_OutputMaterialVacuumStatus.Background = new SolidColorBrush(targetColor);
                }));
            }
        }
        /// <summary>
        /// 监控信号
        /// </summary>
        /// <param name="num">数量</param>
        /// <param name="textBox">控件</param>
        /// <param name="flag">是否待废料</param>
        private void CheckVacuumStatus(int num, TextBox textBox, bool flag, ref bool allValid)
        {
            var inputIndices = new List<int>();
            for (int i = 1; i <= num; i++)
            {
                switch (i)
                {
                    case 1: inputIndices.Add(global.systemIO.Input.TakePcb1.index); break;
                    case 2: inputIndices.Add(global.systemIO.Input.TakePcb2.index); break;
                    case 3: inputIndices.Add(global.systemIO.Input.TakePcb3.index); break;
                    case 4: inputIndices.Add(global.systemIO.Input.TakePcb4.index); break;
                }
            }
            if (flag)
            {
                inputIndices.Add(global.systemIO.Input.TakeBoard.index);
            }
            int err = 0;
            allValid = true;
            foreach (var index in inputIndices)
            {
                uint ioState = 0;
                global.motion.GetInput(index, ref ioState, ref err);
                Console.WriteLine($"IO信号:{index},输出值{ioState}");
                if (ioState != 1)
                {
                    allValid = false;
                    break;
                }
            }
            UpdateVacuumStatusUI(allValid, textBox);
        }
        /// <summary>
        /// 退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;

            if (global.IsOnLine)
            {
                bool isWithMaterial = false;
                // 检测真空是否吸咐,有吸咐报警Err_Palletize_VacuumFeeding_Failed，无吸咐则关真空
                if (!global.palletize.CheckVacuumIsWithMaterial(ref isWithMaterial, ref err)) return;
             
                    // 带料
                    if (isWithMaterial && !global.systemParameter.TestMode)
                {
                    // 关真空
                    err = (int)SystemErr.Err_Palletize_VacuumFeeding_Failed;
                    string msg = Lang.T("保存移栽档案数据异常，请确认！") + Common.Common.GetErrDescription(err);
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                    return;
                }
                // 关真空
                global.palletize.CloseVacuum(ref err);
                //复位入料顶升气缸
                global.motion.SetOutput(global.systemIO.Output.PCB_IN_cylinder.index, 0, ref err);
                //global.motion.SetOutput(global.systemIO.Output.PCB_IN_cylinder_Down_Out.index, 1, ref err);
            }
            dpTimer.Stop();
            MainWindow.mainWindow.dpTimer.Start();
            if (global.Machine.currMachineState != MachineState.EMERG)
            {
                //上升 移栽气缸
                bool ret = global.palletize.SwitchPalletizeOut(true, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移载出料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                    return;
                }

                ret = global.palletize.SwitchPalletizeIn(true, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移载入料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                    return;
                }
                if (global.systemParameter.iAxisMZ != -1)
                {
                    //Z轴上升
                    global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                    try
                    {
                        global.palletize.FeedTrackWidth(global.leftParameter.PCBWidth, ref err);
                        global.palletize.OutputTrackWidth(global.leftParameter.OutPCBWidth, ref err);
                    }
                    catch
                    {
                        Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
                    }
                    global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);//臨時注釋
                }

                // global.palletize.LeanAgainst(global.systemParameter.iAxisIY, false, ref err);//臨時注解
                // global.palletize.LeanAgainst(global.systemParameter.iAxisOY, false, ref err);//臨時注解
            }
            if (global.Machine.currMachineState == MachineState.OPERATE)
            {
                global.Machine.SetMachineState(MachineState.STANDBY);
            }
            MRun = false;
            Common.PublicModelMethod.FlushMemory();
            //关闭相机光源
            cameraPage?.EnvironmentLights(false);
            cameraPage?.CameraSwitch(false);
            cameraShow = false;


            this.Close();
        }

        /// <summary>
        /// 加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (global.systemIO.Device.CameraThree.Enable) CarrVisionCheck.Visibility = Visibility.Visible; else CarrVisionCheck.Visibility = Visibility.Collapsed;
            this.Top = 0;
            this.Left = (System.Windows.SystemParameters.PrimaryScreenWidth - this.ActualWidth) / 2;
            try
            {

                CameraContainer.Source = new Uri("pages/MobileCameraPage.xaml", UriKind.RelativeOrAbsolute);
                BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                if (global.leftParameter == null)
                {
                    return;
                }
                lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                global.leftParameter.KeySt = -1;
                lrParamOrg.KeySt = -1;

                //加载档案

                global.leftParameter.SafePos = global.palletize.SysLRParam.SafePos;
                global.leftParameter.PosIn = global.palletize.SysLRParam.PosIn;
                global.leftParameter.LeftPlaInPos = global.palletize.SysLRParam.LeftPlaInPos;
                global.leftParameter.RightPlaInPos = global.palletize.SysLRParam.RightPlaInPos;
                global.leftParameter.LeftPlaOutPos = global.palletize.SysLRParam.LeftPlaOutPos;
                global.leftParameter.RightPlaOutPos = global.palletize.SysLRParam.RightPlaOutPos;
                global.leftParameter.LeftDropPos = global.palletize.SysLRParam.LeftDropPos;
                global.leftParameter.RightDropPos = global.palletize.SysLRParam.RightDropPos;
                global.leftParameter.NGPos = global.palletize.SysLRParam.NGPos;
                global.leftParameter.StandbyPos = global.palletize.SysLRParam.StandbyPos;
                global.leftParameter.LeftOutPos = global.palletize.SysLRParam.LeftOutPos;
                global.leftParameter.RightOutPos = global.palletize.SysLRParam.RightOutPos;
                if (global.rightParameter != null)
                {
                    global.rightParameter.SafePos = global.palletize.SysLRParam.SafePos;
                    global.rightParameter.PosIn = global.palletize.SysLRParam.PosIn;
                    global.rightParameter.LeftPlaInPos = global.palletize.SysLRParam.LeftPlaInPos;
                    global.rightParameter.RightPlaInPos = global.palletize.SysLRParam.RightPlaInPos;
                    global.rightParameter.LeftPlaOutPos = global.palletize.SysLRParam.LeftPlaOutPos;
                    global.rightParameter.RightPlaOutPos = global.palletize.SysLRParam.RightPlaOutPos;
                    global.rightParameter.LeftDropPos = global.palletize.SysLRParam.LeftDropPos;
                    global.rightParameter.RightDropPos = global.palletize.SysLRParam.RightDropPos;
                    global.rightParameter.NGPos = global.palletize.SysLRParam.NGPos;
                    global.rightParameter.StandbyPos = global.palletize.SysLRParam.StandbyPos;
                    global.rightParameter.LeftOutPos = global.palletize.SysLRParam.LeftOutPos;
                    global.rightParameter.RightOutPos = global.palletize.SysLRParam.RightOutPos;
                }
                RefreshChkDataGrid();

                //输板速度
                Tb_PcbSpeed.Text = global.leftParameter.PcbSpeed.ToString();
                //定点慢行速度
                Tb_SlowSpeed.Text = global.leftParameter.SlowSpeed.ToString();
                //减速时间
                Tb_DecTime.Text = global.leftParameter.DecTime.ToString();
                //慢行时间
                Tb_SlowTime.Text = global.leftParameter.SlowTime.ToString();
                //基板板宽
                Tb_PCBWidth.Text = global.leftParameter.PCBWidth.ToString("f3");
                //靠板距离
                Tb_LeanAgainstDst.Text = global.leftParameter.LeanAgainstDst.ToString("f3");
                //出板板宽
                Tb_OutPCBWidth.Text = global.leftParameter.OutPCBWidth.ToString("f3");

                Cb_EnableCarrVisionChk.IsChecked = global.leftParameter.UserCarrVisionChk;
                Cb_EnableVisionChkNgGo.IsChecked = global.leftParameter.CarrVisionNgGoNgBox;
                txtRow.Text = global.leftParameter.chkRow.ToString();
                txtCol.Text = global.leftParameter.chkCol.ToString();
                txtRowDist.Text = global.leftParameter.chkRowDist.ToString();
                txtColDist.Text = global.leftParameter.chkColDist.ToString();

                if (global.RPlat == null)
                {

                    Tb_SecondPlatGetMaterialY.Visibility = Visibility.Hidden;
                    lb_SecondPlatMaterialPlacementY.Visibility = Visibility.Hidden;
                    lb_SecondPlatGetMaterialY.Visibility = Visibility.Hidden;
                    Btn_RightPlaten.Visibility = Visibility.Hidden;
                    Btn_RightPlatenUp.Visibility = Visibility.Hidden;
                    Btn_RightPlatenDown.Visibility = Visibility.Hidden;
                    Btn_RightPlatenIn.Visibility = Visibility.Hidden;
                    Btn_RightPlatenOut.Visibility = Visibility.Hidden;
                    Btn_SecondPlatMaterialPlacement.Visibility = Visibility.Hidden;
                    Btn_SecondPlatGetMaterial.Visibility = Visibility.Hidden;
                    Btn_SecondPlatWasteMaterial.Visibility = Visibility.Hidden;
                }

                Tb_PCBWidth.Text = global.leftParameter.PCBWidth.ToString("f3");
                Tb_LeanAgainstDst.Text = global.leftParameter.LeanAgainstDst.ToString("f3");
                Tb_OutPCBWidth.Text = global.leftParameter.OutPCBWidth.ToString("f3");

                Tb_PcbSpeed.Text = global.leftParameter.PcbSpeed.ToString("f3");
                Tb_SlowSpeed.Text = global.leftParameter.SlowSpeed.ToString("f3");
                Tb_DecTime.Text = global.leftParameter.DecTime.ToString("f3");
                Tb_SlowTime.Text = global.leftParameter.SlowTime.ToString("f3");
                Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

                if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    ///一些参数
                    tb_InVacuumNum.Text = global.leftParameter.InVacuumNum.ToString() == "0" ? "1" : global.leftParameter.InVacuumNum.ToString();
                    tb_OutVacuumNum.Text = global.leftParameter.OutVacuumNum.ToString() == "0" ? "1" : global.leftParameter.OutVacuumNum.ToString();

                    tb_WasteNum.Text = global.leftParameter.WasteNum.ToString();
                    tb_OutTurnOverNum.Text = global.leftParameter.OutTurnOverNum.ToString();
                    tb_WasteFullNum.Text = global.leftParameter.WasteFullNum.ToString();

                    //入料位置
                    Tb_FeedPointPosMX1.Text = global.leftParameter.PosIn.MX.pos.ToString("f3");
                    Tb_FeedPointPosMY1.Text = global.leftParameter.PosIn.MY.pos.ToString("f3");
                    Tb_FeedPointPosMZ1.Text = global.leftParameter.PosIn.MZ.pos.ToString("f3");
                    Tb_FeedPointPosMR1.Text = global.leftParameter.PosIn.MR.pos.ToString("f3");
                    //夹爪位
                    Tb_TransCJClampPos.Text= global.leftParameter.clampPosTranCJ.ToString("f3");
                    Tb_TransCJLoosenPos.Text = global.leftParameter.loosenPosTranCJ.ToString("f3");

                    //bool ret = true, axisIsStop = false;
                    //float curpos = 0;
                    //int nAxis;
                    //// 判断轴是否停止
                    
                    //curpos = 0;
                    //global.motion.GetPosition(global.systemParameter.iAxisCJ, ref curpos, ref err);
                    //if (curpos==)
                    //{

                    //}

                    //中转台位置
                    Tb_TransportPosMX.Text = global.leftParameter.TransportPos.MX.pos.ToString("f3");
                    Tb_TransportPosMY.Text = global.leftParameter.TransportPos.MY.pos.ToString("f3");
                    Tb_TransportPosMZ.Text = global.leftParameter.TransportPos.MZ.pos.ToString("f3");
                    Tb_TransportPosMR.Text = global.leftParameter.TransportPos.MR.pos.ToString("f3");

                    //置料位置
                    UnPointsFlushed(global.leftParameter.LeftPlaInPos,
                        global.leftParameter.RightPlaInPos, PlaceMaterialDataGrid,
                        ref placeMaterialFormDatas);

                    //取料位置
                    UnPointsFlushed(global.leftParameter.LeftPlaOutPos,
                       global.leftParameter.RightPlaOutPos, GetMaterialDataGrid,
                       ref getMaterialFormDatas);

                    //第一废料位置
                    Tb_FirstPlatWasteMaterialMX1.Text = global.leftParameter.LeftDropPos.MX.pos.ToString("f3");
                    Tb_PlatWasteMaterialMY1.Text = global.leftParameter.LeftDropPos.MY.pos.ToString("f3");
                    Tb_PlatWasteMaterialMZ1.Text = global.leftParameter.LeftDropPos.MZ.pos.ToString("f3");
                    Tb_PlatWasteMaterialMR1.Text = global.leftParameter.LeftDropPos.MR.pos.ToString("f3");
                    //出料区位置
                    UnOKNGPointsFlushed(global.leftParameter.LeftOutPos, OKGetMaterialDataGrid, ref OKMaterialFormDatas);
                    UnOKNGPointsFlushed(global.leftParameter.NGPos, NGGetMaterialDataGrid, ref NGMaterialFormDatas);

                    if(!global.systemIO.Axis.iAxisCJ.Enable)
                    {
                        CJBorder.Visibility = Visibility.Hidden;
                        lb_CJ.Visibility = Visibility.Hidden;
                        Btn_ClampAxis_Set.Visibility = Visibility.Hidden;

                    }
                }
                else if(global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    #region 左平台
                    //入料位置
                    Tb_FeedPointPosMX.Text = global.leftParameter.PosIn.MX.pos.ToString("f3");
                    Tb_FeedPointPosMZ.Text = global.leftParameter.PosIn.MZ.pos.ToString("f3");
                    //第一置料位置
                    Tb_FirstPlatMaterialPlacementMX.Text = "0";
                    Tb_FirstPlatMaterialPlacementMZ.Text = "0";
                    Tb_FirstPlatMaterialPlacementY.Text = "0";
                    if (global.leftParameter.LeftPlaInPos.Count > 0)
                    {
                        Tb_FirstPlatMaterialPlacementMX.Text = global.leftParameter.LeftPlaInPos[0].MX.pos.ToString("f3");
                        Tb_FirstPlatMaterialPlacementMZ.Text = global.leftParameter.LeftPlaInPos[0].MZ.pos.ToString("f3");
                        if (global.leftParameter.LeftPlaInPos[0].MY.enable)
                        {
                            Tb_FirstPlatMaterialPlacementY.Text = global.leftParameter.LeftPlaInPos[0].MY.pos.ToString("f3");
                        }
                        else
                        {
                            Tb_FirstPlatMaterialPlacementY.Text = global.leftParameter.LeftPlaInPos[0].Y.pos.ToString("f3");
                        }
                    }

                    //第一取料位置
                    Tb_FirstPlatGetMaterialMX.Text = "0";
                    Tb_FirstPlatGetMaterialMZ.Text = "0";
                    Tb_FirstPlatGetMaterialY.Text = "0";

                    if (global.leftParameter.LeftPlaOutPos.Count > 0)
                    {
                        Tb_FirstPlatGetMaterialMX.Text = global.leftParameter.LeftPlaOutPos[0].MX.pos.ToString("f3");
                        Tb_FirstPlatGetMaterialMZ.Text = global.leftParameter.LeftPlaOutPos[0].MZ.pos.ToString("f3");

                        if (global.leftParameter.LeftPlaOutPos[0].MY.enable)
                        {
                            Tb_FirstPlatGetMaterialY.Text = global.leftParameter.LeftPlaOutPos[0].MY.pos.ToString("f3");
                        }
                        else
                        {
                            Tb_FirstPlatGetMaterialY.Text = global.leftParameter.LeftPlaOutPos[0].Y.pos.ToString("f3");
                        }
                    }
                    //第一废料位置
                    Tb_FirstPlatWasteMaterialMX.Text = global.leftParameter.LeftDropPos.MX.pos.ToString("f3");
                    Tb_PlatWasteMaterialMZ.Text = global.leftParameter.LeftDropPos.MZ.pos.ToString("f3");
                    //出料区位置
                    Tb_OutputMaterialMX.Text = "0";
                    Tb_OutputMaterialMZ.Text = "0";
                    if (global.leftParameter.LeftOutPos.Count > 0)
                    {
                        Tb_OutputMaterialMX.Text = global.leftParameter.LeftOutPos[0].MX.pos.ToString("f3");
                        Tb_OutputMaterialMZ.Text = global.leftParameter.LeftOutPos[0].MZ.pos.ToString("f3");
                    }
                    #endregion
                    #region 右平台
                    if (global.RPlat != null)
                    {

                        //置料位置
                        Tb_SecondPlatMaterialPlacementMX.Text = "0";
                        Tb_SecondPlatMaterialPlacementMZ.Text = "0";
                        Tb_SecondPlatMaterialPlacementY.Text = "0";
                        if (global.leftParameter.RightPlaInPos.Count > 0)
                        {
                            Tb_SecondPlatMaterialPlacementMX.Text = global.leftParameter.RightPlaInPos[0].MX.pos.ToString("f3");
                            Tb_SecondPlatMaterialPlacementMZ.Text = global.leftParameter.RightPlaInPos[0].MZ.pos.ToString("f3");
                            if (global.leftParameter.RightPlaInPos[0].MY.enable)
                            {
                                Tb_SecondPlatMaterialPlacementY.Text = global.leftParameter.RightPlaInPos[0].MY.pos.ToString("f3");
                            }
                            else
                            {
                                Tb_SecondPlatMaterialPlacementY.Text = global.leftParameter.RightPlaInPos[0].Y.pos.ToString("f3");
                            }
                        }


                        Tb_SecondPlatGetMaterialMX.Text = "0";
                        Tb_SecondPlatGetMaterialMZ.Text = "0";
                        Tb_SecondPlatGetMaterialY.Text = "0";
                        if (global.leftParameter.RightPlaOutPos.Count > 0)
                        {
                            Tb_SecondPlatGetMaterialMX.Text = global.leftParameter.RightPlaOutPos[0].MX.pos.ToString("f3");
                            Tb_SecondPlatGetMaterialMZ.Text = global.leftParameter.RightPlaOutPos[0].MZ.pos.ToString("f3");
                            Tb_SecondPlatGetMaterialY.Text = global.leftParameter.RightPlaOutPos[0].MY.pos.ToString("f3");
                            if (global.leftParameter.RightPlaOutPos[0].MY.enable)
                            {
                                Tb_SecondPlatGetMaterialY.Text = global.leftParameter.RightPlaOutPos[0].MY.pos.ToString("f3");
                            }
                            else
                            {
                                Tb_SecondPlatGetMaterialY.Text = global.leftParameter.RightPlaOutPos[0].Y.pos.ToString("f3");
                            }
                        }
                        //待补充第二废料区位置
                        //第一废料位置
                        Tb_SecondPlatWasteMaterialMX.Text = global.leftParameter.RightDropPos.MX.pos.ToString("f3");
                        Tb_PlatWasteMaterialMZ.Text = global.leftParameter.RightDropPos.MZ.pos.ToString("f3");

                    }
                    #endregion
                }
                if (global.systemIO.Input.PCB_IN_Cylinder_Down.enable)
                {
                    uint val = 0;
                    global.motion.GetInput(global.systemIO.Input.PCB_IN_Cylinder_Down.index, ref val, ref err);
                    if (val == 1)
                    {
                        Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }
                    else
                    {
                        Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    }
                }
                if (global.systemParameter.FeedCylinder)
                {
                    Btn_FeedCyl.Visibility = Visibility.Visible;
                }
                else
                {
                    Btn_FeedCyl.Visibility = Visibility.Hidden;
                }
                InitCoverPlatState();
                if (global.leftParameter.CarrNgBoxCapa <= 0) global.leftParameter.CarrNgBoxCapa = 1;  //防止设定错误
                Tb_NGBoxCnt.Text = global.leftParameter.CarrNgBoxCapa.ToString();

            }
            catch { }
            isLoaded = true;
        }

        /// <summary>
        /// 初始化盖板状态
        /// </summary>
        private void InitCoverPlatState()
        {
            if (global.systemParameter.CoverPlate)
            {
                if (global.LPlat.IsClose())
                {
                    Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }
                else
                {
                    Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
                if (global.LPlat.IsUp())
                {
                    Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
                else
                {
                    Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }

                if (global.RPlat != null)
                {
                    if (global.RPlat.IsClose())
                    {
                        Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    }
                    else
                    {
                        Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }
                    if (global.RPlat.IsUp())
                    {
                        Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }
                    else
                    {
                        Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }
                }

            }
            else
            {
                Btn_LeftPlaten.Visibility = Visibility.Hidden;
                Btn_LeftPlatenUp.Visibility = Visibility.Hidden;
                Btn_LeftPlatenDown.Visibility = Visibility.Hidden;
                Btn_RightPlaten.Visibility = Visibility.Hidden;
                Btn_RightPlatenUp.Visibility = Visibility.Hidden;
                Btn_RightPlatenDown.Visibility = Visibility.Hidden;
            }


        }

        /// <summary>
        /// 置料位置添加
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_PlaceMaterialAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PlaceMaterialFormData placeMaterialFormData = new PlaceMaterialFormData();
                if (!global.motion.Opened)
                {

                    placeMaterialFormData.Index = (placeMaterialFormDatas.Count + 1).ToString();
                    placeMaterialFormData.X1 = "10.303";
                    placeMaterialFormData.Y1 = "10.303";
                    placeMaterialFormData.Z1 = "10.303";
                    placeMaterialFormData.θ1 = "10.303";
                    placeMaterialFormData.X2 = "10.303";
                    placeMaterialFormData.Y2 = "10.303";
                    placeMaterialFormData.Z2 = "10.303";
                    placeMaterialFormData.θ2 = "10.303";
                    placeMaterialFormDatas.Add(placeMaterialFormData);
                }
                else
                {
                    bool ret;
                    float MXPos = 0, MYPos = 0, MZPos = 0, MRPos = 0;
                    int MXAxis, MYAxis, MZAxis, MRAxis;
                    MXAxis = global.systemParameter.iAxisMX;
                    MYAxis = global.systemParameter.iAxisMY;
                    MZAxis = global.systemParameter.iAxisMZ;
                    MRAxis = global.systemParameter.iAxisMR;
                    ret = global.motion.GetPosition(MXAxis, ref MXPos, ref err);
                    ret = global.motion.GetPosition(MYAxis, ref MYPos, ref err);
                    ret = global.motion.GetPosition(MZAxis, ref MZPos, ref err);
                    ret = global.motion.GetPosition(MRAxis, ref MRPos, ref err);


                    placeMaterialFormData.Index = (placeMaterialFormDatas.Count + 1).ToString();
                    placeMaterialFormData.X1 = MXPos.ToString();
                    placeMaterialFormData.Y1 = MYPos.ToString();
                    placeMaterialFormData.Z1 = MZPos.ToString();
                    placeMaterialFormData.θ1 = MRPos.ToString();
                    placeMaterialFormData.X2 = MXPos.ToString();
                    placeMaterialFormData.Y2 = MYPos.ToString();
                    placeMaterialFormData.Z2 = MZPos.ToString();
                    placeMaterialFormData.θ2 = MRPos.ToString();
                    placeMaterialFormDatas.Add(placeMaterialFormData);
                }
                RefreshCurPageDataGrid();
                PointsFlushed(placeMaterialFormDatas, ref global.palletize.SysLRParam.LeftPlaInPos);
                PointsFlushed(placeMaterialFormDatas, ref global.palletize.SysLRParam.RightPlaInPos, false);


            }
            catch
            {

            }
        }

        public bool UnOKNGPointsFlushed(List<CoordSystem> coordSystems, DataGrid dataGrid, ref List<DischargingFormData> dischargingFormDatas)
        {
            dischargingFormDatas.Clear();
            int i = 0;
            foreach (var item in coordSystems)
            {
                i++;
                dischargingFormDatas.Add(new DischargingFormData()
                {
                    Index = i.ToString(),
                    X = item.MX.pos.ToString("f3"),
                    Y = item.MY.pos.ToString("f3"),
                    Z = item.MZ.pos.ToString("f3"),
                    θ = item.MR.pos.ToString("f3"),
                    Vacuum = item.vacuumNum
                });

            }
            dataGrid.ItemsSource = dischargingFormDatas;
            dataGrid.UpdateLayout();
            dataGrid.Items.Refresh();

            return true;
        }

        /// <summary>
        /// 点位刷新(带ui更新)--从档案转到ui层
        /// </summary>
        /// <param name="LeftSystems">左平台</param>
        /// <param name="RightSystems">右平台</param>
        /// <param name="placeMaterialFormDatas">输出列表</param>
        /// <returns></returns>
        public bool UnPointsFlushed(List<CoordSystem> LeftSystems, List<CoordSystem> RightSystems,
            DataGrid dataGrid, ref List<PlaceMaterialFormData> placeMaterialFormDatas)
        {
            placeMaterialFormDatas.Clear();
            if (LeftSystems.Count == RightSystems.Count)
            {
                for (int i = 0; i < LeftSystems.Count; i++)
                {
                    placeMaterialFormDatas.Add(new PlaceMaterialFormData()
                    {
                        Index = (i + 1).ToString(),
                        X1 = LeftSystems[i].MX.pos.ToString("f3"),
                        Y1 = LeftSystems[i].MY.pos.ToString("f3"),
                        Z1 = LeftSystems[i].MZ.pos.ToString("f3"),
                        θ1 = LeftSystems[i].MR.pos.ToString("f3"),
                        X2 = RightSystems[i].MX.pos.ToString("f3"),
                        Y2 = RightSystems[i].MY.pos.ToString("f3"),
                        Z2 = RightSystems[i].MZ.pos.ToString("f3"),
                        θ2 = RightSystems[i].MR.pos.ToString("f3"),
                    });
                }
                dataGrid.ItemsSource = placeMaterialFormDatas;
                dataGrid.UpdateLayout();
                dataGrid.Items.Refresh();
            }
            else
            {
                MessageBox.Show(Lang.T("数据有误，请检查数据！"));
                return false;
            }

            return true;
        }

        /// <summary>
        /// 点位刷新--PlaceMaterialFormData
        /// </summary>
        /// <param name="placeMaterialFormDatas">传入列表</param>
        /// <param name="coordSystems">返回点位列表</param>
        ///  <param name="IsLeft">是否左边</param>
        /// <returns></returns>
        private bool PointsFlushed(List<PlaceMaterialFormData> placeMaterialFormDatas, ref List<CoordSystem> coordSystems, bool IsLeft = true)
        {
            coordSystems.Clear();
            CoordSystem coord = new CoordSystem();
            AxisPos axis = new AxisPos();
            axis.num = global.systemParameter.iAxisMX;
            axis.pos = global.systemParameter.PcbInPos_MX;
            axis.enable = global.systemParameter.iAxisMX == -1 ? false : true; ;
            coord.MX = axis;

            axis.num = global.systemParameter.iAxisMY;
            axis.pos = global.systemParameter.PcbInPos_MY;
            axis.enable = global.systemParameter.iAxisMY == -1 ? false : true;
            coord.MY = axis;

            axis.num = global.systemParameter.iAxisMZ;
            axis.pos = global.systemParameter.PcbInPos_MZ;
            axis.enable = global.systemParameter.iAxisMZ == -1 ? false : true;
            coord.MZ = axis;

            axis.num = global.systemParameter.iAxisMR;
            axis.pos = global.systemParameter.PcbInPos_MR;
            axis.enable = global.systemParameter.iAxisMR == -1 ? false : true;
            coord.MR = axis;

            axis.num = -1;
            axis.pos = 0;
            axis.enable = false;
            coord.Y = axis;


            if (IsLeft)
            {
                foreach (var item in placeMaterialFormDatas)
                {
                    coord.MX.pos = float.Parse(item.X1);
                    coord.MY.pos = float.Parse(item.Y1);
                    coord.MZ.pos = float.Parse(item.Z1);
                    coord.MR.pos = float.Parse(item.θ1);
                    coordSystems.Add(coord);
                }
            }
            else
            {
                foreach (var item in placeMaterialFormDatas)
                {
                    coord.MX.pos = float.Parse(item.X2);
                    coord.MY.pos = float.Parse(item.Y2);
                    coord.MZ.pos = float.Parse(item.Z2);
                    coord.MR.pos = float.Parse(item.θ2);
                    coordSystems.Add(coord);
                }
            }

            return true;
        }

        /// <summary>
        /// OKNG点位刷新
        /// </summary>
        /// <param name="dischargingFormDatas">输入点位</param>
        /// <param name="coordSystems">输出点位</param>
        /// <returns></returns>
        public bool OKNGPointsFlushed(List<DischargingFormData> dischargingFormDatas, ref List<CoordSystem> coordSystems)
        {
            coordSystems.Clear();
            CoordSystem coord = new CoordSystem();
            AxisPos axis = new AxisPos();
            axis.num = global.systemParameter.iAxisMX;
            axis.pos = global.systemParameter.PcbInPos_MX;
            axis.enable = global.systemParameter.iAxisMX == -1 ? false : true; ;
            coord.MX = axis;

            axis.num = global.systemParameter.iAxisMY;
            axis.pos = global.systemParameter.PcbInPos_MY;
            axis.enable = global.systemParameter.iAxisMY == -1 ? false : true;
            coord.MY = axis;

            axis.num = global.systemParameter.iAxisMZ;
            axis.pos = global.systemParameter.PcbInPos_MZ;
            axis.enable = global.systemParameter.iAxisMZ == -1 ? false : true;
            coord.MZ = axis;

            axis.num = global.systemParameter.iAxisMR;
            axis.pos = global.systemParameter.PcbInPos_MR;
            axis.enable = global.systemParameter.iAxisMR == -1 ? false : true;
            coord.MR = axis;

            axis.num = -1;
            axis.pos = 0;
            axis.enable = false;
            coord.Y = axis;


            foreach (var item in dischargingFormDatas)
            {
                coord.MX.pos = float.Parse(item.X);
                coord.MY.pos = float.Parse(item.Y);
                coord.MZ.pos = float.Parse(item.Z);
                coord.MR.pos = float.Parse(item.θ);
                coord.vacuumNum = item.Vacuum;
                coordSystems.Add(coord);
            }

            return true;
        }

        private void Btn_PlaceMaterialRemove_Click(object serder, RoutedEventArgs e)
        {
            var placeMaterialFormData = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
            placeMaterialFormDatas.Remove(placeMaterialFormData);
            ResetPlaceMaterialFormDataNo(ref placeMaterialFormDatas);
            RefreshCurPageDataGrid();
        }

        private void RefreshCurPageDataGrid()
        {
            // 当前哪个Tab页选中
            if (Feed.IsSelected)
            {
                // 入料/废料页
            }
            else if (PlaceMaterial.IsSelected)
            {
                // 置料位置设定
                PlaceMaterialDataGrid.ItemsSource = placeMaterialFormDatas;
                PlaceMaterialDataGrid.UpdateLayout();
                PlaceMaterialDataGrid.Items.Refresh();
            }
            else if (TakeMaterial.IsSelected)
            {
                // 取料位置设定
                GetMaterialDataGrid.ItemsSource = getMaterialFormDatas;
                GetMaterialDataGrid.UpdateLayout();
                GetMaterialDataGrid.Items.Refresh();
            }
            else if (PutMaterial.IsSelected)
            {
                // 出料位置设定
                if (OKAreaTabItem.IsSelected)
                {
                    // OK页
                    OKGetMaterialDataGrid.ItemsSource = OKMaterialFormDatas;
                    OKGetMaterialDataGrid.UpdateLayout();
                    OKGetMaterialDataGrid.Items.Refresh();
                }
                else if (NGAreaTabItem.IsSelected)
                {
                    // NG页
                    NGGetMaterialDataGrid.ItemsSource = NGMaterialFormDatas;
                    NGGetMaterialDataGrid.UpdateLayout();
                    NGGetMaterialDataGrid.Items.Refresh();
                }
            }
        }


        private void Btn_GetMaterialOKNGRemove_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (OKNGTabControl.SelectedIndex == 0)
                {
                    var FormData = OKGetMaterialDataGrid.SelectedItem as DischargingFormData;
                    OKMaterialFormDatas.Remove(FormData);
                    ResetDischargingFormDataNo(ref OKMaterialFormDatas);
                    RefreshCurPageDataGrid();
                }
                else
                {
                    var FormData = NGGetMaterialDataGrid.SelectedItem as DischargingFormData;
                    NGMaterialFormDatas.Remove(FormData);
                    ResetDischargingFormDataNo(ref NGMaterialFormDatas);
                    RefreshCurPageDataGrid();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// OKNG出料位置添加
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_GetMaterialOKNGAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret;
                float MXPos = 0, MYPos = 0, MZPos = 0, MRPos = 0;
                int MXAxis, MYAxis, MZAxis, MRAxis;
                MXAxis = global.systemParameter.iAxisMX;
                MYAxis = global.systemParameter.iAxisMY;
                MZAxis = global.systemParameter.iAxisMZ;
                MRAxis = global.systemParameter.iAxisMR;
                ret = global.motion.GetPosition(MXAxis, ref MXPos, ref err);
                ret = global.motion.GetPosition(MYAxis, ref MYPos, ref err);
                ret = global.motion.GetPosition(MZAxis, ref MZPos, ref err);
                ret = global.motion.GetPosition(MRAxis, ref MRPos, ref err);
                if (OKNGTabControl.SelectedIndex == 0)
                {
                    DischargingFormData getMaterialFormData = new DischargingFormData();
                    getMaterialFormData.Index = (OKMaterialFormDatas.Count + 1).ToString();
                    getMaterialFormData.X = MXPos.ToString();
                    getMaterialFormData.Y = MYPos.ToString();
                    getMaterialFormData.Z = MZPos.ToString();
                    getMaterialFormData.θ = MRPos.ToString();
                    getMaterialFormData.Vacuum = VacuumGroup;
                    OKMaterialFormDatas.Add(getMaterialFormData);
                    RefreshCurPageDataGrid();



                    //DischargingFormData getMaterialFormData = new DischargingFormData();
                    //getMaterialFormData.Index = (OKMaterialFormDatas.Count + 1).ToString();
                    //getMaterialFormData.X = "10.303";
                    //getMaterialFormData.Y = "10.303";
                    //getMaterialFormData.Z = "10.303";
                    //getMaterialFormData.θ = "10.303";
                    //getMaterialFormData.Vacuum = "10.303";
                    //OKMaterialFormDatas.Add(getMaterialFormData);
                    //GetMaterialDataGrid1.ItemsSource = OKMaterialFormDatas;
                    //GetMaterialDataGrid1.UpdateLayout();
                    //GetMaterialDataGrid1.Items.Refresh();
                }
                else
                {
                    DischargingFormData getMaterialFormData = new DischargingFormData();
                    getMaterialFormData.Index = (NGMaterialFormDatas.Count + 1).ToString();
                    getMaterialFormData.X = MXPos.ToString();
                    getMaterialFormData.Y = MYPos.ToString();
                    getMaterialFormData.Z = MZPos.ToString();
                    getMaterialFormData.θ = MRPos.ToString();
                    getMaterialFormData.Vacuum = VacuumGroup;
                    NGMaterialFormDatas.Add(getMaterialFormData);
                    RefreshCurPageDataGrid();
                }
                OKNGPointsFlushed(OKMaterialFormDatas, ref global.palletize.SysLRParam.LeftOutPos);
                OKNGPointsFlushed(NGMaterialFormDatas, ref global.palletize.SysLRParam.NGPos);
            }
            catch
            {

            }
        }

        string VacuumGroup = "1";
        /// <summary>
        /// 真空修改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_VacuumChange_Click(object sender, RoutedEventArgs e)
        {
            VacuumGroup = UpdateSelectedValues();

            if (OKNGTabControl.SelectedIndex == 0)
            {
                var i = OKGetMaterialDataGrid.SelectedItem as DischargingFormData;
                if (i != null)
                {
                    i.Vacuum = VacuumGroup;
                    OKGetMaterialDataGrid.UpdateLayout();
                    OKGetMaterialDataGrid.Items.Refresh();
                }

            }
            else
            {
                var i = NGGetMaterialDataGrid.SelectedItem as DischargingFormData;
                if (i != null)
                {
                    i.Vacuum = VacuumGroup;
                    NGGetMaterialDataGrid.UpdateLayout();
                    NGGetMaterialDataGrid.Items.Refresh();
                }
            }

            DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
            DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
            System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
            DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
            DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
            DischargeMaterialPopup1.IsOpen = false;
        }

        /// <summary>
        /// 真空编号转str
        /// </summary>
        /// <returns></returns>
        private string UpdateSelectedValues()
        {
            if (Rb_Default.IsChecked ?? false) return Lang.T("预设值");

            List<string> selectedValues = new List<string>();

            if (Cb_vacuum1.IsChecked == true) selectedValues.Add("1");
            if (Cb_vacuum2.IsChecked == true) selectedValues.Add("2");
            if (Cb_vacuum3.IsChecked == true) selectedValues.Add("3");
            if (Cb_vacuum4.IsChecked == true) selectedValues.Add("4");
            if (Cb_vacuum5.IsChecked == true) selectedValues.Add("5");
            if (Cb_vacuum6.IsChecked == true) selectedValues.Add("6");
            if (Cb_vacuum7.IsChecked == true) selectedValues.Add("7");

            string result = string.Join(",", selectedValues);
            return result;
        }

        /// <summary>
        /// 真空修改取消
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_VacuumCancel_Click(object sender, RoutedEventArgs e)
        {
            DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
            DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
            System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
            DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
            DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
            DischargeMaterialPopup1.IsOpen = false;
        }

        private void Btn_GetMaterialAdd_Click(object sender, RoutedEventArgs e)
        {
            bool ret;
            float MXPos = 0, MYPos = 0, MZPos = 0, MRPos = 0;
            int MXAxis, MYAxis, MZAxis, MRAxis;
            MXAxis = global.systemParameter.iAxisMX;
            MYAxis = global.systemParameter.iAxisMY;
            MZAxis = global.systemParameter.iAxisMZ;
            MRAxis = global.systemParameter.iAxisMR;
            ret = global.motion.GetPosition(MXAxis, ref MXPos, ref err);
            ret = global.motion.GetPosition(MYAxis, ref MYPos, ref err);
            ret = global.motion.GetPosition(MZAxis, ref MZPos, ref err);
            ret = global.motion.GetPosition(MRAxis, ref MRPos, ref err);


            PlaceMaterialFormData getMaterialFormData = new PlaceMaterialFormData();
            getMaterialFormData.Index = (getMaterialFormDatas.Count + 1).ToString();
            getMaterialFormData.X1 = MXPos.ToString();
            getMaterialFormData.Y1 = MYPos.ToString();
            getMaterialFormData.Z1 = MZPos.ToString();
            getMaterialFormData.θ1 = MRPos.ToString();
            getMaterialFormData.X2 = MXPos.ToString();
            getMaterialFormData.Y2 = MYPos.ToString();
            getMaterialFormData.Z2 = MZPos.ToString();
            getMaterialFormData.θ2 = MRPos.ToString();
            getMaterialFormDatas.Add(getMaterialFormData);
            RefreshCurPageDataGrid();

            PointsFlushed(getMaterialFormDatas, ref global.palletize.SysLRParam.LeftPlaOutPos);
            PointsFlushed(getMaterialFormDatas, ref global.palletize.SysLRParam.RightPlaOutPos, false);
            GetMaterialPopup1.IsOpen = false;
        }

        /// <summary>
        /// 阵列复制->取消
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_GetMaterialCancel_Click(object sender, RoutedEventArgs e)
        {
            GetMaterialPopup1.IsOpen = false;
        }

        private void Btn_GetMaterialRemove_Click(object sender, RoutedEventArgs e)
        {
            var getMaterialFormData = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
            getMaterialFormDatas.Remove(getMaterialFormData);
            ResetPlaceMaterialFormDataNo(ref getMaterialFormDatas);
            RefreshCurPageDataGrid();
        }

        private void Btn_GetMaterialCopy1_Click(object sender, RoutedEventArgs e)
        {
            if (GetMaterialPopup1.IsOpen)
            {
                GetMaterialPopupGrid1.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                GetMaterialPopupGrid1.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                GetMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
                GetMaterialPopup1.VerticalOffset = GetMaterialPopupGrid1.Height + point.Y;
                GetMaterialPopup1.IsOpen = false;
            }
            else
            {
                GetMaterialPopupGrid1.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                GetMaterialPopupGrid1.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                GetMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
                GetMaterialPopup1.VerticalOffset = GetMaterialPopupGrid1.Height + point.Y;
                GetMaterialPopup1.IsOpen = true;
                GetMaterialPopup2.IsOpen = false;
            }

        }

        private void Btn_GetMaterialCopy2_Click(object sender, RoutedEventArgs e)
        {
            if (GetMaterialPopup2.IsOpen)
            {
                GetMaterialPopupGrid2.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                GetMaterialPopupGrid2.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                GetMaterialPopup2.HorizontalOffset = border1.ActualWidth + point.X;
                GetMaterialPopup2.VerticalOffset = GetMaterialPopupGrid2.Height + point.Y;
                GetMaterialPopup2.IsOpen = false;
            }
            else
            {
                GetMaterialPopupGrid2.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                GetMaterialPopupGrid2.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                GetMaterialPopup2.HorizontalOffset = border1.ActualWidth + point.X;
                GetMaterialPopup2.VerticalOffset = GetMaterialPopupGrid2.Height + point.Y;
                GetMaterialPopup2.IsOpen = true;
                GetMaterialPopup1.IsOpen = false;
            }
        }

        private void Btn_DischargeMaterialVacuum_Click(object sender, RoutedEventArgs e)
        {
            if (DischargeMaterialPopup1.IsOpen)
            {
                DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
                DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
                DischargeMaterialPopup1.IsOpen = false;
            }
            else
            {
                DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
                DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
                UpdateVacuumDisplayState();
                DischargeMaterialPopup1.IsOpen = true;
                Rb_Default.IsChecked = true;
            }
        }

        private void Btn_DischargeMaterialCopy_Click(object sender, RoutedEventArgs e)
        {
            if (DischargeMaterialPopup2.IsOpen)
            {
                DischargeMaterialPopupGrid2.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                DischargeMaterialPopupGrid2.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                DischargeMaterialPopup2.HorizontalOffset = border1.ActualWidth + point.X;
                DischargeMaterialPopup2.VerticalOffset = DischargeMaterialPopupGrid2.Height + point.Y;
                DischargeMaterialPopup2.IsOpen = false;
            }
            else
            {
                DischargeMaterialPopupGrid2.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                DischargeMaterialPopupGrid2.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                DischargeMaterialPopup2.HorizontalOffset = border1.ActualWidth + point.X;
                DischargeMaterialPopup2.VerticalOffset = DischargeMaterialPopupGrid2.Height + point.Y;
                DischargeMaterialPopup2.IsOpen = true;
            }
        }

        #region X、Y、Z 点动
        /// <summary>
        /// Y+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_YForward_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true;
                if (Convert.ToSingle(Cb_Step.Text) > 5)
                {
                    ret = CheckCylinderState();
                    if (!ret) return;
                }
                err = 0;
                int nAxis = 0;
                int dir = 1;
                bool stop = false;

                AxisParameter ap = new AxisParameter();
                float pos1 = Convert.ToSingle(Cb_Step.Text);
                if (pos1 > 50)
                {
                    ap.speed = global.systemParameter.ManualSpeed_MY;
                }
                else
                {
                    ap.speed = pos1 * 2;
                }

                switch (global.posType)
                {
                    case PosType.TransportPos:
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.OutputMaterial://出料区位置
                        nAxis = global.systemParameter.iAxisMY; //进出料轨道轴
                        dir = 1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.FeedTrackWidth://入料轨道宽度
                        nAxis = global.systemParameter.iAxisIY; //进出料轨道轴
                        dir = 1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.FirstPlatMaterialPlacement: //第一台板置料
                    case PosType.FirstPlatGetMaterial://第一台板取料
                    case PosType.FirstPlatWasteMaterial://第一台板废料
                        nAxis = global.systemParameter.iAxisMY;
                        if (nAxis == -1)
                        {
                            nAxis = global.systemParameter.iAxisY1;
                            if (global.posType != PosType.FirstPlatWasteMaterial)
                            {
                                float pos = 0;
                                ret = global.motion.GetPosition(nAxis, ref pos, ref err);
                               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                if (pos + Convert.ToSingle(Cb_Step.Text) > global.systemParameter.LeftCoverSafePos)
                                {
                                    Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                    return;
                                }
                            }
                        }
                        //这里添加判断逻辑 判断目标位置是否超出安全区
                        dir = 1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.SecondPlatMaterialPlacement://第二台板置料
                    case PosType.SecondPlatGetMaterial://第二台板取料
                    case PosType.SecondPlatWasteMaterial:
                        nAxis = global.systemParameter.iAxisMY;
                        if (nAxis == -1)
                        {
                            nAxis = global.systemParameter.iAxisY2;
                            if (global.posType != PosType.SecondPlatWasteMaterial)
                            {
                                float pos = 0;
                                ret = global.motion.GetPosition(nAxis, ref pos, ref err);
                               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                if (pos + Convert.ToSingle(Cb_Step.Text) > global.systemParameter.RightCoverSafePos)
                                {
                                    Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                    return;
                                }
                            }
                        }
                        dir = 1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.OutputTrackWidth:
                        nAxis = global.systemParameter.iAxisOY;
                        dir = 1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                }
                return;

            ERR:
                string msg = Lang.T("Y+运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                Common.Common.ShowMessageBox(msg);


            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
            }
        }

        /// <summary>
        /// Y-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_YNegative_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int nAxis = 0;
                int dir = -1;
                bool stop = false;
                bool ret = true;
                if (Convert.ToSingle(Cb_Step.Text) > 5)
                {
                    ret = CheckCylinderState();
                    if (!ret) return;
                }
                err = 0;
                AxisParameter ap = new AxisParameter();
                float pos1 = Convert.ToSingle(Cb_Step.Text);
                if (pos1 > 50)
                {
                    ap.speed = global.systemParameter.ManualSpeed_MY;
                }
                else
                {
                    ap.speed = pos1 * 2;
                }
                switch (global.posType)
                {
                    case PosType.TransportPos:
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.OutputMaterial://出料区位置
                        nAxis = global.systemParameter.iAxisMY; //进出料轨道轴
                        dir = -1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.FeedTrackWidth://入料轨道宽度
                        nAxis = global.systemParameter.iAxisIY; //进出料轨道轴
                        dir = -1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.FirstPlatMaterialPlacement: //第一台板置料
                    case PosType.FirstPlatGetMaterial://第一台板取料
                    case PosType.FirstPlatWasteMaterial://第一台板取料
                        nAxis = global.systemParameter.iAxisMY;
                        if (nAxis < 0)
                            nAxis = global.systemParameter.iAxisY1;
                        dir = -1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;

                    case PosType.SecondPlatMaterialPlacement://第二台板置料
                    case PosType.SecondPlatGetMaterial://第二台板取料
                    case PosType.SecondPlatWasteMaterial:
                        nAxis = global.systemParameter.iAxisMY;
                        if (nAxis < 0)
                            nAxis = global.systemParameter.iAxisY2;
                        dir = -1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.OutputTrackWidth:
                        nAxis = global.systemParameter.iAxisOY;
                        dir = -1;
                        ret = global.motion.IsStop(nAxis, ref stop, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (stop)
                        {
                            ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                }
                return;
            ERR:
                string msg = Lang.T("Y-运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                Common.Common.ShowMessageBox(msg);
            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
            }
        }
        /// <summary>
        /// X+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_MXForward_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true;
                if (Convert.ToSingle(Cb_Step.Text) > 5)
                {
                    ret = CheckCylinderState();
                    if (!ret) return;
                }
                bool runstate = false;
                int nAxis = global.systemParameter.iAxisMX;
                int dir = 1;
                AxisParameter ap = new AxisParameter();
                float pos1 = Convert.ToSingle(Cb_Step.Text);
                if (pos1 > 50)
                {
                    ap.speed = global.systemParameter.ManualSpeed_MX;
                }
                else
                {
                    ap.speed = pos1 * 2;
                }
                err = 0;
                ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("X+运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    ret = global.motion.WaitAxis(nAxis, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("X+运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                }
            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("X轴异常！\r\n请检查参数。"));
            }
        }
        /// <summary>
        /// X-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_MXNegative_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true;
                if (Convert.ToSingle(Cb_Step.Text) > 5)
                {
                    ret = CheckCylinderState();
                    if (!ret) return;
                }
                int nAxis = global.systemParameter.iAxisMX;
                int dir = -1;
                err = 0;
                AxisParameter ap = new AxisParameter();
                float pos1 = Convert.ToSingle(Cb_Step.Text);
                if (pos1 > 50)
                {
                    ap.speed = global.systemParameter.ManualSpeed_MX;
                }
                else
                {
                    ap.speed = pos1 * 2;
                }
                bool runstate = false;
                ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("X-运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    ret = global.motion.WaitAxis(nAxis, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("X-运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                }
            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("X轴异常！\r\n请检查参数。"));
            }
        }
        /// <summary>
        /// Z+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_MZForward_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int nAxis = global.systemParameter.iAxisMZ;
                int dir = 1;
                AxisParameter ap = new AxisParameter();
                float pos1 = Convert.ToSingle(Cb_StepZ.Text);
                if (pos1 > 50)
                {
                    ap.speed = global.systemParameter.ManualSpeed_MZ;
                }
                else
                {
                    ap.speed = pos1 * 2;
                }
                err = 0;
                bool runstate = false;
                bool ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_StepZ.Text), false, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("MZ+运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    ret = global.motion.WaitAxis(nAxis, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("MZ+运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                }
            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("MZ轴异常！\r\n异常信息:"));
            }
        }
        /// <summary>
        /// Z-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_MZNegative_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int nAxis = global.systemParameter.iAxisMZ;
                int dir = -1;
                AxisParameter ap = new AxisParameter();
                float pos1 = Convert.ToSingle(Cb_StepZ.Text);
                if (pos1 > 50)
                {
                    ap.speed = global.systemParameter.ManualSpeed_MZ;
                }
                else
                {
                    ap.speed = pos1 * 2;
                }
                bool runstate = false;
                bool ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, ap, dir * Convert.ToSingle(Cb_StepZ.Text), false, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("MZ-运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    ret = global.motion.WaitAxis(nAxis, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("MZ-运动异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                }

            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
            }
        }
        /// <summary>
        /// R轴旋转+
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_PositiveRotation_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            global.palletize.RevolveMR(-(Convert.ToSingle(Cb_StepR.Text)), ref err);
        }
        /// <summary>
        /// R轴旋转-
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_NegativeRotation_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            global.palletize.RevolveMR((Convert.ToSingle(Cb_StepR.Text)), ref err);
        }
        #endregion
        /// <summary>
        /// 入料点位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FeedPointPos_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;


         
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                TransferTab.SelectedIndex = 1;
                global.palletize.SysLRParam.PosIn.MX.pos = Convert.ToSingle(Tb_FeedPointPosMX1.Text);
                global.palletize.SysLRParam.PosIn.MY.pos = Convert.ToSingle(Tb_FeedPointPosMY1.Text);
                global.palletize.SysLRParam.PosIn.MR.pos = Convert.ToSingle(Tb_FeedPointPosMR1.Text);
            }
            else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
            {
                TransferTab.SelectedIndex = 0;
                global.palletize.SysLRParam.PosIn.MX.pos = Convert.ToSingle(Tb_FeedPointPosMX.Text);
                global.palletize.SysLRParam.PosIn.MY.pos = 0;
                global.palletize.SysLRParam.PosIn.MR.pos = 0;
            }
            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            //预留逻辑 移栽有 Y轴时启用
            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;

            global.posType = PosType.FeedPointPos;

            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 1;
            Task task = new Task(() =>
            {
                _taskState = TaskState.WORK;
                ret = global.palletize.MoveToPcbaIn(ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到来料取料处异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = TaskState.IDEL;
            });
            task.Start();

        }



        /// <summary>
        /// 第一台板置料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FirstPlatMaterialPlacement_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            int Seti = 0;
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                if (PlaceMaterialDataGrid.ItemsSource == null)
                {
                    MessageBox.Show(Lang.T("置料点未设置"));
                    return;
                }
                //是否在置料选项卡
                if (TransferTab.SelectedIndex == 2 && PlaceMaterialDataGrid.SelectedItem != null)
                {
                    var placeMaterialFormData = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                }
                else
                {
                    TransferTab.SelectedIndex = 2;
                    PlaceMaterialDataGrid.SelectedIndex = 0;
                }
                Seti = PlaceMaterialDataGrid.SelectedIndex;
            }
            CoordSystem coord = global.palletize.SysLRParam.LeftPlaInPos[Seti];

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_YForward.Visibility = Visibility.Visible;
            global.posType = PosType.FirstPlatMaterialPlacement;


            global.posType = PosType.FirstPlatMaterialPlacement;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 2;

            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                Task task = new Task(() =>
                {
                    _taskState = Seprays.Core.TaskState.WORK;
                    ret = global.palletize.MoveToLeftPlatformIn(Seti, ref err,false);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第一台板置料异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    _taskState = Seprays.Core.TaskState.IDEL;
                });
                task.Start();
            }
            else
            {
                Task task = new Task(() =>
                {
                    _taskState = Seprays.Core.TaskState.WORK;
                    ret = global.palletize.MoveToLeftPlatformIn(0, ref err,false);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第一台板置料异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    _taskState = Seprays.Core.TaskState.IDEL;
                });
                task.Start();
            }
        }

        /// <summary>
        /// 第一台板取料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FirstPlatGetMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            int Seti = 0;
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                if (GetMaterialDataGrid.ItemsSource == null)
                {
                    MessageBox.Show(Lang.T("取料点未设置"));
                    return;
                }
                //是否在取料选项卡
                if (TransferTab.SelectedIndex == 3 && GetMaterialDataGrid.SelectedItem != null)
                {
                    var placeMaterialFormData = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                }
                else
                {
                    TransferTab.SelectedIndex = 3;
                    GetMaterialDataGrid.SelectedIndex = 0;
                }
                Seti = GetMaterialDataGrid.SelectedIndex;
            }
            CoordSystem coord = global.palletize.SysLRParam.LeftPlaOutPos[Seti];

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_YForward.Visibility = Visibility.Visible;

            global.posType = PosType.FirstPlatGetMaterial;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 3;

            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;

                ret = global.palletize.MoveToLeftPlatformOut(Seti, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到第一台板取料异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();
        }

        /// <summary>
        /// 第一台板废料区
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FirstPlatWasteMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;


            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                TransferTab.SelectedIndex = 1;
                global.palletize.SysLRParam.LeftDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX1.Text);
                global.palletize.SysLRParam.LeftDropPos.MY.pos = Convert.ToSingle(Tb_PlatWasteMaterialMY1.Text);
                global.palletize.SysLRParam.LeftDropPos.MR.pos = Convert.ToSingle(Tb_PlatWasteMaterialMR1.Text);
                global.palletize.SysLRParam.LeftDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ1.Text);
                global.palletize.SysLRParam.LeftDropPos.Y.pos = global.systemParameter.OnLineSafePosY1;
                global.palletize.SysLRParam.LeftDropPos.Y2.pos = global.systemParameter.OnLineSafePosY2;
            }
            else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
            {
                TransferTab.SelectedIndex = 0;
                global.palletize.SysLRParam.LeftDropPos.MX.pos = Convert.ToSingle(Tb_SecondPlatWasteMaterialMX.Text);
                global.palletize.SysLRParam.LeftDropPos.MY.pos = 0;
                global.palletize.SysLRParam.LeftDropPos.MR.pos = 0;
                global.palletize.SysLRParam.LeftDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                global.palletize.SysLRParam.LeftDropPos.Y.pos = global.systemParameter.OnLineSafePosY1;
                global.palletize.SysLRParam.LeftDropPos.Y2.pos = global.systemParameter.OnLineSafePosY2;
            }
            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            //预留逻辑 移栽有 Y轴时启用
            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;

            global.posType = PosType.FirstPlatWasteMaterial;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 4;

            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.MoveToLeftDrop(ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到第一台板废料区异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();

        }

        /// <summary>
        /// 第二台板置料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_SecondPlatMaterialPlacement_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            int Seti = 0;
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                if (PlaceMaterialDataGrid.ItemsSource == null)
                {
                    MessageBox.Show(Lang.T("置料点未设置"));
                    return;
                }
                //是否在置料选项卡
                if (TransferTab.SelectedIndex == 2 && PlaceMaterialDataGrid.SelectedItem != null)
                {
                    var placeMaterialFormData = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                }
                else
                {
                    TransferTab.SelectedIndex = 2;
                    PlaceMaterialDataGrid.SelectedIndex = 0;
                }
                Seti = PlaceMaterialDataGrid.SelectedIndex;
            }
            CoordSystem coord = global.palletize.SysLRParam.RightPlaInPos[Seti];

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_YForward.Visibility = Visibility.Visible;
            global.posType = PosType.SecondPlatMaterialPlacement;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 0));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 5;

            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.MoveToRightPlatformIn(Seti, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到第二台板置料异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();

        }
        /// <summary>
        /// 第二台板取料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_SecondPlatGetMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            int Seti = 0;
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                if (GetMaterialDataGrid.ItemsSource == null)
                {
                    MessageBox.Show(Lang.T("取料点未设置"));
                    return;
                }
                //是否在取料选项卡
                if (TransferTab.SelectedIndex == 3 && GetMaterialDataGrid.SelectedItem != null)
                {
                    var placeMaterialFormData = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                }
                else
                {

                    TransferTab.SelectedIndex = 3;
                    GetMaterialDataGrid.SelectedIndex = 0;
                }

                Seti = GetMaterialDataGrid.SelectedIndex;
            }
            CoordSystem coord = global.palletize.SysLRParam.RightPlaOutPos[Seti];
            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_YForward.Visibility = Visibility.Visible;
            global.posType = PosType.SecondPlatGetMaterial;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 6;
            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.MoveToRightPlatformOut(Seti, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到第二台板取料异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();
        }

        /// <summary>
        /// 第二台板废料区
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_SecondPlatWasteMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;

            bool ret = CheckCylinderState();
            if (!ret) return;

  
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                TransferTab.SelectedIndex = 1;
                global.palletize.SysLRParam.RightDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX1.Text);
                global.palletize.SysLRParam.RightDropPos.MY.pos = Convert.ToSingle(Tb_PlatWasteMaterialMY1.Text);
                global.palletize.SysLRParam.RightDropPos.MR.pos = Convert.ToSingle(Tb_PlatWasteMaterialMR1.Text);
                global.palletize.SysLRParam.RightDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ1.Text);
                global.palletize.SysLRParam.RightDropPos.Y.pos = global.systemParameter.OnLineSafePosY1;
                global.palletize.SysLRParam.RightDropPos.Y2.pos = global.systemParameter.OnLineSafePosY2;
            }
            else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
            {
                TransferTab.SelectedIndex = 0;
                global.palletize.SysLRParam.RightDropPos.MX.pos = Convert.ToSingle(Tb_SecondPlatWasteMaterialMX.Text);
                global.palletize.SysLRParam.RightDropPos.MY.pos = 0;
                global.palletize.SysLRParam.RightDropPos.MR.pos = 0;
                global.palletize.SysLRParam.RightDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                global.palletize.SysLRParam.RightDropPos.Y.pos = global.systemParameter.OnLineSafePosY1;
                global.palletize.SysLRParam.RightDropPos.Y2.pos = global.systemParameter.OnLineSafePosY2;
            }

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            //预留逻辑 移栽有 Y轴时启用
            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;

            global.posType = PosType.SecondPlatWasteMaterial;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 7;
            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.MoveToRightDrop(ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到第二台板废料区异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();
        }

        /// <summary>
        /// 出料区位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_OutputMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            int Seti = 0; bool IsOKNG = true;
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                if (OKGetMaterialDataGrid.ItemsSource == null || OKMaterialFormDatas.Count == 0)
                {
                    MessageBox.Show(Lang.T("出料位置未设置"));
                    return;
                }
                //是否在出料选项卡
                if (TransferTab.SelectedIndex == 4)
                {
                    ///是否选中OK区
                    if (OKNGTabControl.SelectedIndex == 0)
                    {
                        //走OK出料位置
                        Seti = OKGetMaterialDataGrid.SelectedIndex;
                        if (Seti < 0)
                        {
                            Seti = 0;
                        }
                        CoordSystem coord = global.palletize.SysLRParam.LeftOutPos[Seti];
                    }
                    else
                    {
                        if (NGGetMaterialDataGrid.ItemsSource == null || NGMaterialFormDatas.Count == 0)
                        {
                            MessageBox.Show(Lang.T("NG出料位置未设置"));
                            return;
                        }

                        //走NG出料位置
                        Seti = NGGetMaterialDataGrid.SelectedIndex;
                        if (Seti < 0)
                        {
                            Seti = 0;
                        }
                        IsOKNG = false;
                        CoordSystem coord = global.palletize.SysLRParam.NGPos[Seti];
                    }
                }
                else
                {
                    TransferTab.SelectedIndex = 4;
                    OKNGTabControl.SelectedIndex = 0;
                    OKGetMaterialDataGrid.SelectedIndex = 0;
                    //走OK出料位置
                    Seti = OKGetMaterialDataGrid.SelectedIndex;

                    CoordSystem coord = global.palletize.SysLRParam.LeftOutPos[Seti];
                }
            }
            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            //预留逻辑 移栽有 Y轴时启用
            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            global.posType = PosType.OutputMaterial;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 8;

            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.MoveToPcbaOut(Seti, ref err, IsOKNG);
                if (!ret)
                {
                    string msg = Lang.T("移动到出料区位置异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();

        }


        /// <summary>
        /// 入料轨道调宽
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FeedTrackWidth_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            float width = Convert.ToSingle(Tb_PCBWidth.Text);
            if (width < 50 || width > 400)
            {
                string msg = Lang.T("基板板宽设置有误,请确认！");
                Common.Common.ShowMessageBox(msg);
                return;
            }
            bool ret = CheckCylinderState();
            if (!ret) return;

            Btn_MXNegative.Visibility = Visibility.Hidden;
            Btn_MXForward.Visibility = Visibility.Hidden;
            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            global.posType = PosType.FeedTrackWidth;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            SetIndex = 9;

            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.FeedTrackWidth(width, ref err);
                if (!ret)
                {
                    string msg = Lang.T("入料调宽移动异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();
        }

        /// <summary>
        /// 出料轨道宽度
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_OutputTrackWidth_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;

            float width_Out = Convert.ToSingle(Tb_OutPCBWidth.Text);

            if (width_Out < 50 || width_Out > 400)
            {
                string msg = Lang.T("出板板宽设置有误,请确认！");
                Common.Common.ShowMessageBox(msg);
                return;
            }

            bool ret = CheckCylinderState();
            if (!ret) return;

            global.posType = PosType.OutputTrackWidth;
            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_MXNegative.Visibility = Visibility.Hidden;
            Btn_MXForward.Visibility = Visibility.Hidden;

            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 10;
            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.OutputTrackWidth(width_Out, ref err);
                if (!ret)
                {
                    string msg = Lang.T("出料调宽移动异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();


        }

        /// <summary>
        /// 真空编号转str
        /// </summary>
        /// <param name="vancuumNum">数量</param>
        /// <param name="IsScraps">是否包含废料吸嘴</param>
        /// <returns></returns>
        private string UpdateSelectedValues(int vancuumNum, bool IsScraps)
        {
            switch (vancuumNum)
            {
                case 0:
                    return "0";
                case 1:
                    if (IsScraps)
                        return "0,1";
                    else
                        return "1";
                case 2:
                    if (IsScraps)
                        return "0,1,2";
                    else
                        return "1,2";
                case 3:
                    if (IsScraps)
                        return "0,1,2,3";
                    else
                        return "1,2,3";
                case 4:
                    if (IsScraps)
                        return "0,1,2,3,4";
                    else
                        return "1,2,3,4";
                case 5:
                    if (IsScraps)
                        return "0,1,2,3,4,5";
                    else
                        return "1,2,3,4,5";
                case 6:
                    if (IsScraps)
                        return "0,1,2,3,4,5,6";
                    else
                        return "1,2,3,4,5,6";
                case 7:
                    if (IsScraps)
                        return "0,1,2,3,4,5,6,7";
                    else
                        return "1,2,3,4,5,6,7";
                default:
                    return "0";
            }
        }

        private void EnabelButton(bool isEnabel)
        {
            Btn_Save.IsEnabled = isEnabel;
            Btn_SaveDefault.IsEnabled = isEnabel;
            Btn_Exit.IsEnabled = isEnabel;
            Btn_CPK_Save.IsEnabled = isEnabel;
            Btn_CPK_Exit.IsEnabled = isEnabel;
        }

        /// <summary>
        /// 套用
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Save_Click(object sender, RoutedEventArgs e)
        {
            EnabelButton(false);
            try
            {
                if (CarrVisionCheck.IsSelected)
                {
                    SaveCarrVisionChkPar();
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);

                    return;
                }



                //检测基板板宽、出板板宽、靠板距离
                float width = Convert.ToSingle(Tb_PCBWidth.Text);
                float width_Out = Convert.ToSingle(Tb_OutPCBWidth.Text);
                float LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);

                if (width < 50 || width > global.systemParameter.HomeOffset_IY)
                {
                    string msg = Lang.T("基板板宽设置有误,请确认！");
                    Common.Common.ShowMessageBox(msg);
                    return;
                }
                if (width_Out < 50 || width_Out > global.systemParameter.HomeOffset_OY)
                {
                    string msg = Lang.T("出板板宽设置有误,请确认！");
                    Common.Common.ShowMessageBox(msg);
                    return;
                }
                if (LeanAgainstDst < 0)
                {
                    string msg = Lang.T("靠板距离不能小于0,请确认！");
                    Common.Common.ShowMessageBox(msg);
                    return;
                }
                if (global.systemParameter.iAxisMY == -1)
                {
                    if (Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text) > global.systemParameter.LeftCoverSafePos)
                    {
                        string msg = Lang.T("第一台板置料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    if (Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text) > global.systemParameter.LeftCoverSafePos)
                    {
                        string msg = Lang.T("第一台板取料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    if (global.RPlat != null)
                    {
                        if (Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text) > global.systemParameter.RightCoverSafePos)
                        {
                            string msg = Lang.T("第二台板置料位置台板Y轴坐标设置有误，请确认。");
                            Common.Common.ShowMessageBox(msg);
                            return;
                        }
                        if (Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text) > global.systemParameter.RightCoverSafePos)
                        {
                            string msg = Lang.T("第二台板取料位置台板Y轴坐标设置有误，请确认。");
                            Common.Common.ShowMessageBox(msg);
                            return;
                        }
                    }
                }

                if (Math.Abs(width - global.leftParameter.PCBWidth) > 0.1)
                {
                    applyLinkOperation |= APPLY_LINK_BASE_BOARD_WIDTH;
                }

                global.leftParameter.PcbSpeed = Convert.ToSingle(Tb_PcbSpeed.Text);
                global.leftParameter.SlowSpeed = Convert.ToSingle(Tb_SlowSpeed.Text);
                global.leftParameter.DecTime = Convert.ToSingle(Tb_DecTime.Text);
                global.leftParameter.SlowTime = Convert.ToSingle(Tb_SlowTime.Text);
                global.leftParameter.PCBWidth = Convert.ToSingle(Tb_PCBWidth.Text);
                global.leftParameter.LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);
                global.leftParameter.OutPCBWidth = Convert.ToSingle(Tb_OutPCBWidth.Text);
              
                ///一些参数
                global.leftParameter.InVacuumNum = int.Parse(tb_InVacuumNum.Text);
                global.leftParameter.OutVacuumNum = int.Parse(tb_OutVacuumNum.Text);
                global.leftParameter.WasteNum = int.Parse(tb_WasteNum.Text);
                global.leftParameter.OutTurnOverNum = int.Parse(tb_OutTurnOverNum.Text);
                global.leftParameter.WasteFullNum = int.Parse(tb_WasteFullNum.Text);
                global.leftParameter.clampPosTranCJ = float.Parse(Tb_TransCJClampPos.Text);
                global.leftParameter.loosenPosTranCJ = float.Parse(Tb_TransCJLoosenPos.Text);
                global.leftParameter.CarrNgBoxCapa = int.Parse(Tb_NGBoxCnt.Text);
                bool ret = true;
                //真空组数
                global.systemParameter.InVacuumNum = Convert.ToInt32(tb_InVacuumNum.Text);
                global.systemParameter.WasteNum = Convert.ToInt32(tb_WasteNum.Text);
                global.systemParameter.OutVacuumNum = Convert.ToInt32(tb_OutVacuumNum.Text);

                if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    if (global.leftParameter.WasteNum == 0)
                    {
                        global.leftParameter.WasteNum = 1;
                        global.systemParameter.WasteNum = 1;
                     }


                    //入料点位置
                    CoordSystem coord = new CoordSystem();
                    AxisPos axis = new AxisPos();
                    axis.num = global.systemParameter.iAxisMX;
                    axis.pos = Convert.ToSingle(Tb_FeedPointPosMX1.Text);
                    axis.enable = true;
                    coord.MX = axis;

                    axis.num = global.systemParameter.iAxisMY;
                    axis.pos = Convert.ToSingle(Tb_FeedPointPosMY1.Text);
                    axis.enable = true;
                    coord.MY = axis;

                    axis.num = global.systemParameter.iAxisMZ;
                    axis.pos = Convert.ToSingle(Tb_FeedPointPosMZ1.Text);
                    axis.enable = true;
                    coord.MZ = axis;

                    axis.num = global.systemParameter.iAxisMR;
                    axis.pos = Convert.ToSingle(Tb_FeedPointPosMR1.Text);
                    axis.enable = true;
                    coord.MR = axis;

                    int num = int.Parse(tb_InVacuumNum.Text);
                    var vacuumNum = UpdateSelectedValues(num, true);
                    coord.vacuumNum = vacuumNum;
                    global.leftParameter.PosIn = coord;

                    //中转台位置
                    {
                        coord = new CoordSystem();
                        axis = new AxisPos();
                        axis.num = global.systemParameter.iAxisMX;
                        axis.pos = Convert.ToSingle(Tb_TransportPosMX.Text);
                        global.systemParameter.TransportPos_MX = axis.pos;
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMY;
                        axis.pos = Convert.ToSingle(Tb_TransportPosMY.Text);
                        global.systemParameter.TransportPos_MY = axis.pos;
                        axis.enable = true;
                        coord.MY = axis;

                        axis.num = global.systemParameter.iAxisMZ;
                        axis.pos = Convert.ToSingle(Tb_TransportPosMZ.Text);
                        global.systemParameter.TransportPos_MZ = axis.pos;
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisMR;
                        axis.pos = Convert.ToSingle(Tb_TransportPosMR.Text);
                        global.systemParameter.TransportPos_MR = axis.pos;
                        axis.enable = true;
                        coord.MR = axis;

                        num = int.Parse(tb_InVacuumNum.Text);
                        vacuumNum = UpdateSelectedValues(num, true);
                        coord.vacuumNum = vacuumNum;
                        global.leftParameter.TransportPos = coord;

                    }

                    //第一台板置料
                    {
                        global.leftParameter.LeftPlaInPos.Clear();
                        foreach (var item in placeMaterialFormDatas)
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(item.X1);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMY;
                            axis.pos = Convert.ToSingle(item.Y1);
                            axis.enable = true;
                            coord.MY = axis;

                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(item.Z1);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisMR;
                            axis.pos = Convert.ToSingle(item.θ1);
                            axis.enable = true;
                            coord.MR = axis;
                            num = int.Parse(tb_InVacuumNum.Text);
                            vacuumNum = UpdateSelectedValues(num, true);
                            coord.vacuumNum = vacuumNum;

                            coord.Y.num = global.systemParameter.iAxisY1;
                            coord.Y.pos = global.systemParameter.MaterialPlacePosY1;// 平台
                            coord.Y.enable = true;

                            global.leftParameter.LeftPlaInPos.Add(coord);

                        }
                    }

                    //第一台板取料
                    {
                        global.leftParameter.LeftPlaOutPos.Clear();
                        foreach (var item in getMaterialFormDatas)
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(item.X1);
                            axis.enable = true;
                            coord.MX = axis;
                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(item.Z1);
                            axis.enable = true;
                            coord.MZ = axis;
                            axis.num = global.systemParameter.iAxisMY;
                            axis.pos = Convert.ToSingle(item.Y1);
                            axis.enable = true;
                            coord.MY = axis;
                            axis.num = global.systemParameter.iAxisMR;
                            axis.pos = Convert.ToSingle(item.θ1);
                            axis.enable = true;
                            coord.MR = axis;

                            coord.Y.num = global.systemParameter.iAxisY1;
                            coord.Y.pos = global.systemParameter.PickUpPosY1;
                            coord.Y.enable = true;

                            num = int.Parse(tb_OutVacuumNum.Text);
                            vacuumNum = UpdateSelectedValues(num, true);
                            coord.vacuumNum = vacuumNum;

                            global.leftParameter.LeftPlaOutPos.Add(coord);

                        }

                    }

                    //第一台板废料
                    {
                        axis.num = global.systemParameter.iAxisMX;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX1.Text);
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMR;
                        axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMR1.Text);
                        axis.enable = true;
                        coord.MR = axis;

                        axis.num = global.systemParameter.iAxisMZ;
                        axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ1.Text);
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisMY;
                        axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMY1.Text);
                        axis.enable = true;
                        coord.MY = axis;

                        coord.Y.enable = true;
                        coord.Y.num = global.systemParameter.iAxisY1;
                        coord.Y.pos = global.systemParameter.LeftCuttingPosition;

                        //平台Y2
                        coord.Y2.enable = true;
                        coord.Y2.num = global.systemParameter.iAxisY2;
                        coord.Y2.pos = global.systemParameter.RightCuttingPosition;

                        coord.vacuumNum = "0";
                        global.leftParameter.LeftDropPos = coord;
                    }

                    //出料位置 LeftOutPos
                    {
                        global.leftParameter.LeftOutPos.Clear();
                        foreach (var item in OKMaterialFormDatas)
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(item.X);
                            axis.enable = true;
                            coord.MX = axis;
                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(item.Z);
                            axis.enable = true;
                            coord.MZ = axis;
                            axis.num = global.systemParameter.iAxisMY;
                            axis.pos = Convert.ToSingle(item.Y);
                            axis.enable = true;
                            coord.MY = axis;
                            axis.num = global.systemParameter.iAxisMR;
                            axis.pos = Convert.ToSingle(item.θ);
                            axis.enable = true;
                            coord.MR = axis;

                            coord.vacuumNum = item.Vacuum;
                            global.leftParameter.LeftOutPos.Add(coord);

                        }

                        global.leftParameter.NGPos.Clear();
                        foreach (var item in NGMaterialFormDatas)
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(item.X);
                            axis.enable = true;
                            coord.MX = axis;
                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(item.Z);
                            axis.enable = true;
                            coord.MZ = axis;
                            axis.num = global.systemParameter.iAxisMY;
                            axis.pos = Convert.ToSingle(item.Y);
                            axis.enable = true;
                            coord.MY = axis;
                            axis.num = global.systemParameter.iAxisMR;
                            axis.pos = Convert.ToSingle(item.θ);
                            axis.enable = true;
                            coord.MR = axis;

                            coord.vacuumNum = item.Vacuum;
                            global.leftParameter.NGPos.Add(coord);
                        }


                    }

                    if (global.RPlat != null)
                    {
                        //第二台板置料
                        {
                            global.leftParameter.RightPlaInPos.Clear();
                            foreach (var item in placeMaterialFormDatas)
                            {
                                axis.num = global.systemParameter.iAxisMX;
                                axis.pos = Convert.ToSingle(item.X2);
                                axis.enable = true;
                                coord.MX = axis;

                                axis.num = global.systemParameter.iAxisMY;
                                axis.pos = Convert.ToSingle(item.Y2);
                                axis.enable = true;
                                coord.MY = axis;

                                axis.num = global.systemParameter.iAxisMZ;
                                axis.pos = Convert.ToSingle(item.Z2);
                                axis.enable = true;
                                coord.MZ = axis;

                                axis.num = global.systemParameter.iAxisMR;
                                axis.pos = Convert.ToSingle(item.θ2);
                                axis.enable = true;
                                coord.MR = axis;

                                coord.Y.num = global.systemParameter.iAxisY2;
                                coord.Y.pos = global.systemParameter.MaterialPlacePosY2;
                                coord.Y.enable = true;

                                num = int.Parse(tb_InVacuumNum.Text);
                                vacuumNum = UpdateSelectedValues(num, true);
                                coord.vacuumNum = vacuumNum;

                                global.leftParameter.RightPlaInPos.Add(coord);
                            }
                        }
                        //第二台板取料
                        {
                            global.leftParameter.RightPlaOutPos.Clear();
                            foreach (var item in getMaterialFormDatas)
                            {
                                axis.num = global.systemParameter.iAxisMX;
                                axis.pos = Convert.ToSingle(item.X2);
                                axis.enable = true;
                                coord.MX = axis;
                                axis.num = global.systemParameter.iAxisMZ;
                                axis.pos = Convert.ToSingle(item.Z2);
                                axis.enable = true;
                                coord.MZ = axis;
                                axis.num = global.systemParameter.iAxisMY;
                                axis.pos = Convert.ToSingle(item.Y2);
                                axis.enable = true;
                                coord.MY = axis;
                                axis.num = global.systemParameter.iAxisMR;
                                axis.pos = Convert.ToSingle(item.θ2);
                                axis.enable = true;
                                coord.MR = axis;

                                coord.Y.num = global.systemParameter.iAxisY2;
                                coord.Y.pos = global.systemParameter.PickUpPosY2;
                                coord.Y.enable = true;

                                num = int.Parse(tb_OutVacuumNum.Text);
                                vacuumNum = UpdateSelectedValues(num, true);
                                coord.vacuumNum = vacuumNum;

                                global.leftParameter.RightPlaOutPos.Add(coord);

                            }
                        }
                        //第一台板废料
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX1.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMR;
                            axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMR1.Text);
                            axis.enable = true;
                            coord.MR = axis;

                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ1.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisMY;
                            axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMY1.Text);
                            axis.enable = true;
                            coord.MY = axis;

                            coord.Y.enable = true;
                            coord.Y.num = global.systemParameter.iAxisY1;
                            coord.Y.pos = global.systemParameter.LeftCuttingPosition;

                            //平台Y2
                            coord.Y2.enable = true;
                            coord.Y2.num = global.systemParameter.iAxisY2;
                            coord.Y2.pos = global.systemParameter.RightCuttingPosition;

                            coord.vacuumNum = "0";
                            global.leftParameter.RightDropPos = coord;

                        }
                        //出料位置 LeftOutPos
                        {
                            global.leftParameter.RightOutPos.Clear();
                            foreach (var item in OKMaterialFormDatas)
                            {
                                axis.num = global.systemParameter.iAxisMX;
                                axis.pos = Convert.ToSingle(item.X);
                                axis.enable = true;
                                coord.MX = axis;
                                axis.num = global.systemParameter.iAxisMZ;
                                axis.pos = Convert.ToSingle(item.Z);
                                axis.enable = true;
                                coord.MZ = axis;
                                axis.num = global.systemParameter.iAxisMY;
                                axis.pos = Convert.ToSingle(item.Y);
                                axis.enable = true;
                                coord.MY = axis;
                                axis.num = global.systemParameter.iAxisMR;
                                axis.pos = Convert.ToSingle(item.θ);
                                axis.enable = true;
                                coord.MR = axis;

                                //num = int.Parse(tb_OutVacuumNum.Text);
                                //vacuumNum = UpdateSelectedValues(num, false);
                                //coord.vacuumNum = vacuumNum;
                                coord.vacuumNum = item.Vacuum;
                                global.leftParameter.RightOutPos.Add(coord);

                            }

                            foreach (var item in NGMaterialFormDatas)
                            {
                                axis.num = global.systemParameter.iAxisMX;
                                axis.pos = Convert.ToSingle(item.X);
                                axis.enable = true;
                                coord.MX = axis;
                                axis.num = global.systemParameter.iAxisMZ;
                                axis.pos = Convert.ToSingle(item.Z);
                                axis.enable = true;
                                coord.MZ = axis;
                                axis.num = global.systemParameter.iAxisMY;
                                axis.pos = Convert.ToSingle(item.Y);
                                axis.enable = true;
                                coord.MY = axis;
                                axis.num = global.systemParameter.iAxisMR;
                                axis.pos = Convert.ToSingle(item.θ);
                                axis.enable = true;
                                coord.MR = axis;

                                num = int.Parse(tb_OutVacuumNum.Text);
                                vacuumNum = UpdateSelectedValues(num, false);
                                coord.vacuumNum = vacuumNum;
                                if (global.leftParameter.RightOutPos == null || global.leftParameter.RightOutPos.Count == 0)
                                {
                                    global.leftParameter.RightOutPos.Add(coord);
                                }
                            }
                        }
                    }
                    global.rightParameter.SafePos = global.palletize.SysLRParam.SafePos;
                    global.rightParameter.PosIn = global.palletize.SysLRParam.PosIn;
                    global.rightParameter.LeftPlaInPos = global.palletize.SysLRParam.LeftPlaInPos;
                    global.rightParameter.RightPlaInPos = global.palletize.SysLRParam.RightPlaInPos;
                    global.rightParameter.LeftPlaOutPos = global.palletize.SysLRParam.LeftPlaOutPos;
                    global.rightParameter.RightPlaOutPos = global.palletize.SysLRParam.RightPlaOutPos;
                    global.rightParameter.LeftDropPos = global.palletize.SysLRParam.LeftDropPos;
                    global.rightParameter.RightDropPos = global.palletize.SysLRParam.RightDropPos;
                    global.rightParameter.NGPos = global.palletize.SysLRParam.NGPos;
                    global.rightParameter.StandbyPos = global.palletize.SysLRParam.StandbyPos;
                    global.rightParameter.LeftOutPos = global.palletize.SysLRParam.LeftOutPos;
                    global.rightParameter.RightOutPos = global.palletize.SysLRParam.RightOutPos;

                }
                else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    CoordSystem coord = new CoordSystem();
                    AxisPos axis = new AxisPos();
                    //入料点位置
                    {
                        axis.num = global.systemParameter.iAxisMX;
                        axis.pos = Convert.ToSingle(Tb_FeedPointPosMX.Text);
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMY;
                        axis.pos = 0;
                        axis.enable = false;
                        coord.MY = axis;

                        axis.num = global.systemParameter.iAxisMZ;
                        axis.pos = Convert.ToSingle(Tb_FeedPointPosMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisMR;
                        axis.pos = 0;
                        axis.enable = false;
                        coord.MR = axis;

                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = 0;
                        axis.enable = false;
                        coord.MR = axis;

                        coord.vacuumNum = "1,2";
                        global.leftParameter.PosIn = coord;
                    }

                    //第一台板置料
                    {
                        axis.num = global.systemParameter.iAxisMX;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMX.Text);
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMZ;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                        axis.enable = true;
                        coord.Y = axis;
                        coord.vacuumNum = "1,2";

                        if (global.leftParameter.LeftPlaInPos == null || global.leftParameter.LeftPlaInPos.Count == 0)
                        {
                            global.leftParameter.LeftPlaInPos.Add(coord);
                        }
                        else if (global.leftParameter.LeftPlaInPos.Count > 0)
                        {
                            global.leftParameter.LeftPlaInPos[0] = coord;
                        }
                    }

                    //第一台板取料
                    {
                        axis.num = global.systemParameter.iAxisMX;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMX.Text);
                        axis.enable = true;
                        coord.MX = axis;
                        axis.num = global.systemParameter.iAxisMZ;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;
                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                        axis.enable = true;
                        coord.Y = axis;
                        coord.vacuumNum = "0,3,4";
                        if (global.leftParameter.LeftPlaOutPos == null || global.leftParameter.LeftPlaOutPos.Count == 0)
                        {
                            global.leftParameter.LeftPlaOutPos.Add(coord);
                        }
                        else if (global.leftParameter.LeftPlaOutPos.Count > 0)
                        {
                            global.leftParameter.LeftPlaOutPos[0] = coord;
                        }
                    }

                    //第一台板废料
                    {
                        axis.num = global.systemParameter.iAxisMX;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMZ;
                        axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = global.systemParameter.OnLineSafePosY2;
                        axis.enable = true;
                        coord.Y = axis;

                        coord.vacuumNum = "0";
                        global.leftParameter.LeftDropPos = coord;
                    }

                    //出料位置 LeftOutPos
                    {
                        axis.num = global.systemParameter.iAxisMX;
                        axis.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMZ;
                        axis.pos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = 0;
                        axis.enable = false;
                        coord.Y = axis;


                        coord.vacuumNum = "0,3,4";
                        if (global.leftParameter.LeftOutPos == null || global.leftParameter.LeftOutPos.Count == 0)
                        {
                            global.leftParameter.LeftOutPos.Add(coord);
                        }
                        else if (global.leftParameter.LeftOutPos.Count > 0)
                        {
                            global.leftParameter.LeftOutPos[0] = coord;
                        }
                    }

                    global.leftParameter.WasteNum = 1;

                    if (global.RPlat != null)
                    {
                        //第二台板置料
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMX.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMZ.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisY2;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
                            axis.enable = true;
                            coord.Y = axis;
                            coord.vacuumNum = "1,2";
                            if (global.leftParameter.RightPlaInPos == null || global.leftParameter.RightPlaInPos.Count == 0)
                            {
                                global.leftParameter.RightPlaInPos.Add(coord);
                            }
                            else if (global.leftParameter.RightPlaInPos.Count > 0)
                            {
                                global.leftParameter.RightPlaInPos[0] = coord;
                            }

                        }
                        //第二台板取料
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMX.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMZ.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisY2;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                            axis.enable = true;
                            coord.Y = axis;
                            coord.vacuumNum = "0,3,4";
                            if (global.leftParameter.RightPlaOutPos == null || global.leftParameter.RightPlaOutPos.Count == 0)
                            {
                                global.leftParameter.RightPlaOutPos.Add(coord);
                            }
                            else if (global.leftParameter.RightPlaOutPos.Count > 0)
                            {
                                global.leftParameter.RightPlaOutPos[0] = coord;
                            }

                        }
                        //第二台板废料
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatWasteMaterialMX.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisY2;
                            axis.pos = global.systemParameter.OnLineSafePosY2;
                            axis.enable = true;
                            coord.Y = axis;
                            coord.vacuumNum = "0";
                            global.leftParameter.RightDropPos = coord;

                        }
                        //出料位置 LeftOutPos
                        {
                            axis.num = global.systemParameter.iAxisMX;
                            axis.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMZ;
                            axis.pos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisY2;
                            axis.pos = 0;
                            axis.enable = false;
                            coord.Y = axis;
                            coord.vacuumNum = "0,3,4";
                            if (global.leftParameter.RightOutPos == null || global.leftParameter.RightOutPos.Count == 0)
                            {
                                global.leftParameter.RightOutPos.Add(coord);
                            }
                            else if (global.leftParameter.RightOutPos.Count > 0)
                            {
                                global.leftParameter.RightOutPos[0] = coord;
                            }
                        }
                        global.rightParameter.WasteNum = 1;
                        global.rightParameter.SafePos = global.palletize.SysLRParam.SafePos;
                        global.rightParameter.PosIn = global.palletize.SysLRParam.PosIn;
                        global.rightParameter.LeftPlaInPos = global.palletize.SysLRParam.LeftPlaInPos;
                        global.rightParameter.RightPlaInPos = global.palletize.SysLRParam.RightPlaInPos;
                        global.rightParameter.LeftPlaOutPos = global.palletize.SysLRParam.LeftPlaOutPos;
                        global.rightParameter.RightPlaOutPos = global.palletize.SysLRParam.RightPlaOutPos;
                        global.rightParameter.LeftDropPos = global.palletize.SysLRParam.LeftDropPos;
                        global.rightParameter.RightDropPos = global.palletize.SysLRParam.RightDropPos;
                        global.rightParameter.NGPos = global.palletize.SysLRParam.NGPos;
                        global.rightParameter.StandbyPos = global.palletize.SysLRParam.StandbyPos;
                        global.rightParameter.LeftOutPos = global.palletize.SysLRParam.LeftOutPos;
                        global.rightParameter.RightOutPos = global.palletize.SysLRParam.RightOutPos;

                    }
                }

                ret = global.palletize.Init(global.leftParameter, global.systemParameter, global.systemIO, global.motion,
                                  global.plc, global.LPlat, global.RPlat, global.PType, ref err);
                if (!ret)
                {
                    Common.Common.ShowMessageBox(Lang.T("保存移栽档案数据异常，请确认！"));
                    return;
                }

                if (!Directory.Exists(global.systemParameter.LeftProjPath))
                {
                    Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                }

                global.leftParameter.haveSaved = true;

                Common.Common.SaveProductData(true);

                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);

                global.systemParameter.PCBWidth = Convert.ToSingle(Tb_PCBWidth.Text);
                global.systemParameter.OutPCBWidth = Convert.ToSingle(Tb_OutPCBWidth.Text);

                ApplyLinkOperationFunc();
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.ShowMessageBox(Lang.T("保存失败"));
            }
            finally
            {
                EnabelButton(true);
            }

        }
        private void SaveCarrVisionChkPar()
        {
           global.leftParameter.chkRow = int.Parse(txtRow.Text);
           global.leftParameter.chkCol= int.Parse(txtCol.Text);
            global.leftParameter.chkRowDist= float.Parse(txtRowDist.Text);
            global.leftParameter.chkColDist = float.Parse(txtColDist.Text);
           global.leftParameter.UserCarrVisionChk= (bool)Cb_EnableCarrVisionChk.IsChecked;
            global.leftParameter.CarrVisionNgGoNgBox = (bool)Cb_EnableVisionChkNgGo.IsChecked;
            Common.Common.SaveProductData(true);


        }
        private void CpkFlowData(bool IsLeft)
        {
            if (IsLeft)
            {
                global.systemParameter.LMeasureCount = tx_MeasureCount.Text;
                global.systemParameter.LPrecision = tx_Precision.Text;
                global.systemParameter.CompanyName = tx_CompanyName.Text;
                global.systemParameter.LCpkAssessmentCriteria = tx_CpkAssessmentCriteria.Text;
                global.systemParameter.LGrabImageCount = tx_GrabImageCount.Text;
                global.systemParameter.LCCD_Timer = CCD_Timer.Text;
                global.systemParameter.Character = tx_Character.Text;
                global.systemParameter.IndustryTitle = tx_IndustryTitle.Text;
                global.systemParameter.ApprovingAuthority = tx_ApprovingAuthority.Text;
                global.systemParameter.MeasurementPersonnel = tx_MeasurementPersonnel.Text;
            }
            else
            {

                global.systemParameter.RMeasureCount = tx_MeasureCount.Text;
                global.systemParameter.RPrecision = tx_Precision.Text;
                global.systemParameter.CompanyName = tx_CompanyName.Text;
                global.systemParameter.RCpkAssessmentCriteria = tx_CpkAssessmentCriteria.Text;
                global.systemParameter.RGrabImageCount = tx_GrabImageCount.Text;
                global.systemParameter.RCCD_Timer = CCD_Timer.Text;
                global.systemParameter.Character = tx_Character.Text;
                global.systemParameter.IndustryTitle = tx_IndustryTitle.Text;
                global.systemParameter.ApprovingAuthority = tx_ApprovingAuthority.Text;
                global.systemParameter.MeasurementPersonnel = tx_MeasurementPersonnel.Text;

            }

            Common.Common.SaveSystemData();
        }

        /// <summary>
        /// 轴点位设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_AxisSet_Click(object sender, RoutedEventArgs e)
        {
            bool ret = true;
            try
            {
                bool axisIsStop = false;
                float curpos = 0;
                int nAxis;
                int Seti = 0;
                int[] axisArr = new int[4];
                if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    axisArr =new int[] { global.systemParameter.iAxisMX, global.systemParameter.iAxisMY, global.systemParameter.iAxisMR };
                }
                else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    axisArr = new int[] { global.systemParameter.iAxisMX, global.systemParameter.iAxisY1};
                    if(global.RPlat != null)
                    {
                        axisArr = new int[] { global.systemParameter.iAxisMX, global.systemParameter.iAxisY1, global.systemParameter.iAxisY2 };
                    }
                }
                CoordSystem coord;
                switch (global.posType)
                {
                    //中转点
                    case PosType.TransportPos:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMX;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_TransportPosMX.Text = curpos.ToString("f3");

                        nAxis = global.systemParameter.iAxisMY;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_TransportPosMY.Text = curpos.ToString("f3");

                        nAxis = global.systemParameter.iAxisMR;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_TransportPosMR.Text = curpos.ToString("f3");
                        break;
                    //入料点
                    case PosType.FeedPointPos:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        curpos = 0;
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FeedPointPosMX1.Text = curpos.ToString("f3");

                            nAxis = global.systemParameter.iAxisMY;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FeedPointPosMY1.Text = curpos.ToString("f3");

                            nAxis = global.systemParameter.iAxisMR;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FeedPointPosMR1.Text = curpos.ToString("f3");
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FeedPointPosMX.Text = curpos.ToString("f3");
                        }
                        break;
                    ///第一置料点
                    case PosType.FirstPlatMaterialPlacement:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在置料选项卡
                            if (TransferTab.SelectedIndex == 2 && PlaceMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {
                                TransferTab.SelectedIndex = 2;
                                PlaceMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = PlaceMaterialDataGrid.SelectedIndex;

                            //移载X
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].X1 = curpos.ToString("f3");

                            //移载Y
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMY;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].Y1 = curpos.ToString("f3");

                            //移载R
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMR;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].θ1 = curpos.ToString("f3");

                            //判定平台最大位置
                            if (curpos > global.systemParameter.LeftCoverSafePos)
                            {
                                Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                return;
                            }

                            coord = global.palletize.SysLRParam.LeftPlaInPos[Seti];
                            coord.MX.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].X1);
                            coord.MX.enable = true;

                            coord.MY.num = global.systemParameter.iAxisMY;
                            coord.MY.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].Y1);
                            coord.MY.enable = true;

                            coord.Y.num = global.systemParameter.iAxisY1;
                            coord.Y.pos = global.systemParameter.MaterialPlacePosY1;
                            coord.Y.enable = true;

                            PlaceMaterialDataGrid.ItemsSource = placeMaterialFormDatas;
                            PlaceMaterialDataGrid.UpdateLayout();
                            PlaceMaterialDataGrid.Items.Refresh();
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatMaterialPlacementMX.Text = curpos.ToString("f3");
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisY1;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            //判定平台最大位置
                            if (curpos > global.systemParameter.LeftCoverSafePos)
                            {
                                Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                return;
                            }
                            Tb_FirstPlatMaterialPlacementY.Text = curpos.ToString("f3");

                            coord = global.palletize.SysLRParam.LeftPlaInPos[0];
                            coord.MX.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMX.Text);

                            coord.MY.num = global.systemParameter.iAxisMY;
                            coord.MY.pos = 0;
                            coord.MY.enable = false;

                            coord.Y.num = global.systemParameter.iAxisY1;
                            coord.Y.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                            coord.Y.enable = true;

                        }

                        break;
                    ///第一取料位
                    case PosType.FirstPlatGetMaterial:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在取料选项卡
                            if (TransferTab.SelectedIndex == 3 && GetMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {

                                TransferTab.SelectedIndex = 3;
                                GetMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = GetMaterialDataGrid.SelectedIndex;

                            //移载X
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].X1 = curpos.ToString("f3");


                            //移载Y
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMY;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].Y1 = curpos.ToString("f3");

                            //移载R
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMR;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].θ1 = curpos.ToString("f3");

                            //判定平台最大位置
                            if (curpos > global.systemParameter.LeftCoverSafePos)
                            {
                                Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                return;
                            }

                            coord = global.palletize.SysLRParam.LeftPlaOutPos[Seti];
                            coord.MX.pos = Convert.ToSingle(getMaterialFormDatas[Seti].X1);

                            coord.MY.num = global.systemParameter.iAxisMY;
                            coord.MY.pos = Convert.ToSingle(getMaterialFormDatas[Seti].Y1);
                            coord.MY.enable = true;

                            coord.Y.num = global.systemParameter.iAxisY1;
                            coord.Y.pos = global.systemParameter.PickUpPosY1;
                            coord.Y.enable = true;

                            GetMaterialDataGrid.ItemsSource = getMaterialFormDatas;
                            GetMaterialDataGrid.UpdateLayout();
                            GetMaterialDataGrid.Items.Refresh();
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {

                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatGetMaterialMX.Text = curpos.ToString("f3");
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisY1;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (curpos > global.systemParameter.LeftCoverSafePos)
                            {
                                Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                return;
                            }
                            Tb_FirstPlatGetMaterialY.Text = curpos.ToString("f3");
                            coord = global.palletize.SysLRParam.LeftPlaOutPos[0];
                            coord.MX.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMX.Text);

                            coord.MY.num = global.systemParameter.iAxisMY;
                            coord.MY.pos = 0;
                            coord.MY.enable = false;

                            coord.Y.num = global.systemParameter.iAxisY1;
                            coord.Y.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                            coord.Y.enable = true;

                        }

                        break;
                    ///第一废料点
                    case PosType.FirstPlatWasteMaterial:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //移载X
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatWasteMaterialMX1.Text = curpos.ToString("f3");
                            //移载Y
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMY;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_PlatWasteMaterialMY1.Text = curpos.ToString("f3");

                            //移载R
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMR;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_PlatWasteMaterialMR1.Text = curpos.ToString("f3");
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatWasteMaterialMX.Text = curpos.ToString("f3");

                        }
                        break;
                    ///第二置料位
                    case PosType.SecondPlatMaterialPlacement:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在置料选项卡
                            if (TransferTab.SelectedIndex == 2 && PlaceMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {
                                TransferTab.SelectedIndex = 2;
                                PlaceMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = PlaceMaterialDataGrid.SelectedIndex;

                            //移载X
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].X2 = curpos.ToString("f3");


                            //移载Y
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMY;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].Y2 = curpos.ToString("f3");

                            //移载R
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMR;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].θ2 = curpos.ToString("f3");

                            coord = global.palletize.SysLRParam.RightPlaInPos[Seti];
                            coord.MX.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].X2);

                            coord.MY.num = global.systemParameter.iAxisMY;
                            coord.MY.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].Y2);
                            coord.MY.enable = true;

                            coord.Y.num = global.systemParameter.iAxisY2;
                            coord.Y.pos = global.systemParameter.MaterialPlacePosY2;
                            coord.Y.enable = true;

                            PlaceMaterialDataGrid.ItemsSource = placeMaterialFormDatas;
                            PlaceMaterialDataGrid.UpdateLayout();
                            PlaceMaterialDataGrid.Items.Refresh();
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_SecondPlatMaterialPlacementMX.Text = curpos.ToString("f3");
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisY2;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (curpos > global.systemParameter.RightCoverSafePos)
                            {
                                Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                return;
                            }
                            Tb_SecondPlatMaterialPlacementY.Text = curpos.ToString("f3");

                            coord = global.palletize.SysLRParam.RightPlaInPos[0];
                            coord.MX.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMX.Text);
                            coord.MY.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);

                        }
                        break;
                    ///第二取料点
                    case PosType.SecondPlatGetMaterial:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在取料选项卡
                            if (TransferTab.SelectedIndex == 3 && GetMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {
                                TransferTab.SelectedIndex = 3;
                                GetMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = GetMaterialDataGrid.SelectedIndex;

                            //移载X
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].X2 = curpos.ToString("f3");


                            //移载Y
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMY;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].Y2 = curpos.ToString("f3");

                            //移载R
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMR;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].θ2 = curpos.ToString("f3");

                            coord = global.palletize.SysLRParam.LeftPlaOutPos[Seti];
                            coord.MX.pos = Convert.ToSingle(getMaterialFormDatas[Seti].X2);

                            coord.MY.num = global.systemParameter.iAxisMY;
                            coord.MY.pos = Convert.ToSingle(getMaterialFormDatas[Seti].Y2);
                            coord.MY.enable = true;

                            coord.Y.num = global.systemParameter.iAxisY2;
                            coord.Y.pos = global.systemParameter.PickUpPosY2;
                            coord.Y.enable = true;

                            GetMaterialDataGrid.ItemsSource = getMaterialFormDatas;
                            GetMaterialDataGrid.UpdateLayout();
                            GetMaterialDataGrid.Items.Refresh();
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_SecondPlatGetMaterialMX.Text = curpos.ToString("f3");
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisY2;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            if (curpos > global.systemParameter.RightCoverSafePos)
                            {
                                Common.Common.ShowMessageBox(Lang.T("当前设置点位无效，平台位置超出盖板打开安全设置值"));
                                return;
                            }
                            Tb_SecondPlatGetMaterialY.Text = curpos.ToString("f3");

                            coord = global.palletize.SysLRParam.RightPlaOutPos[0];
                            coord.MX.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMX.Text);

                            coord.MY.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);

                        }
                        break;
                    ///第二废料点
                    case PosType.SecondPlatWasteMaterial:

                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //移载X
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatWasteMaterialMX1.Text = curpos.ToString("f3");
                            //    global.palletize.SysLRParam.RightDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX1.Text);

                            //移载Y
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMY;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_PlatWasteMaterialMY1.Text = curpos.ToString("f3");
                            //    global.palletize.SysLRParam.RightDropPos.MY.pos = Convert.ToSingle(Tb_PlatWasteMaterialMY1.Text);

                            //移载R
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMR;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_PlatWasteMaterialMR1.Text = curpos.ToString("f3");
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_SecondPlatWasteMaterialMX.Text = curpos.ToString("f3");
                        }
                        break;
                    ///出料位置
                    case PosType.OutputMaterial:
                        if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            bool IsOKNG = true;
                            //是否在出料选项卡
                            if (TransferTab.SelectedIndex == 4)
                            {
                                ///是否选中OK区
                                if (OKNGTabControl.SelectedIndex == 0)
                                {
                                    //走OK出料位置
                                    Seti = OKGetMaterialDataGrid.SelectedIndex;
                                    if (Seti < 0)
                                    {
                                        Seti = 0;
                                    }
                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMX;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    OKMaterialFormDatas[Seti].X = curpos.ToString("f3");

                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMY;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    OKMaterialFormDatas[Seti].Y = curpos.ToString("f3");

                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMR;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    OKMaterialFormDatas[Seti].θ = curpos.ToString("f3");


                                    coord = global.palletize.SysLRParam.LeftOutPos[Seti];
                                    //   global.palletize.SysLRParam.LeftOutPos[Seti] = coord;

                                    OKGetMaterialDataGrid.ItemsSource = OKMaterialFormDatas;
                                    OKGetMaterialDataGrid.UpdateLayout();
                                    OKGetMaterialDataGrid.Items.Refresh();
                                }
                                else
                                {
                                    if (NGGetMaterialDataGrid.ItemsSource == null || NGMaterialFormDatas.Count == 0)
                                    {
                                        MessageBox.Show(Lang.T("NG出料位置未设置"));
                                        return;
                                    }

                                    //走NG出料位置
                                    Seti = NGGetMaterialDataGrid.SelectedIndex;
                                    if (Seti < 0)
                                    {
                                        Seti = 0;
                                    }
                                    IsOKNG = false;


                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMX;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    NGMaterialFormDatas[Seti].X = curpos.ToString("f3");
                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMY;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    NGMaterialFormDatas[Seti].Y = curpos.ToString("f3");
                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMR;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    NGMaterialFormDatas[Seti].θ = curpos.ToString("f3");

                                    coord = global.palletize.SysLRParam.LeftOutPos[Seti];
                                    //    global.palletize.SysLRParam.LeftOutPos[Seti] = coord;

                                    NGGetMaterialDataGrid.ItemsSource = NGMaterialFormDatas;
                                    NGGetMaterialDataGrid.UpdateLayout();
                                    NGGetMaterialDataGrid.Items.Refresh();
                                }

                            }
                            else
                            {
                                MessageBox.Show(Lang.T("未知异常"));
                            }
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_OutputMaterialMX.Text = curpos.ToString("f3");
                            //coord = global.palletize.SysLRParam.LeftOutPos[0];
                            //coord.MX.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                        }
                        break;
                    //入料轨道宽度
                    case PosType.FeedTrackWidth:
                        if (!global.motion.IsStop(global.systemParameter.iAxisIY, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisIY;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_PCBWidth.Text = (global.systemParameter.HomeOffset_IY + curpos).ToString("f3");

                        break;
                    //出料轨道宽度
                    case PosType.OutputTrackWidth:
                        if (!global.motion.IsStop(global.systemParameter.iAxisOY, ref axisIsStop, ref err)) goto ERR;
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisOY;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_OutPCBWidth.Text = (global.systemParameter.HomeOffset_OY + curpos).ToString("f3");

                        break;

                    default:
                        return;
                }
            }
            catch { }
            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("轴点设定成功！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

            return;
        ERR:
            string msg = Lang.T("轴点设定异常，异常信息：") + Common.Common.GetErrDescription(err);
            Common.Common.ShowMessageBox(msg);
        }

        /// <summary>
        /// Z轴点位设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_AxisZSet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true, axisIsStop = false;
                float curpos = 0;
                int nAxis; CoordSystem coord;
                int Seti = 0;
                bool IsOKNG = true;
                // 判断轴是否停止
                if (!global.motion.IsStop(global.systemParameter.iAxisMZ, ref axisIsStop, ref err)) goto ERR;
                if (!axisIsStop)
                {
                    err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                    goto ERR;
                }

                switch (global.posType)
                {
                    case PosType.TransportPos: //中转台位置
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_TransportPosMZ.Text = curpos.ToString("f3");
                        break;
                    case PosType.FeedPointPos://入料点位置
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            Tb_FeedPointPosMZ1.Text = curpos.ToString("f3");
                        }
                        else
                        {
                            Tb_FeedPointPosMZ.Text = curpos.ToString("f3");
                        }
                        break;
                    case PosType.FirstPlatMaterialPlacement://第一置料位置
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在置料选项卡
                            if (TransferTab.SelectedIndex == 2 && PlaceMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {

                                TransferTab.SelectedIndex = 2;
                                PlaceMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = PlaceMaterialDataGrid.SelectedIndex;

                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].Z1 = curpos.ToString("f3");
                            coord = global.palletize.SysLRParam.LeftPlaInPos[Seti];
                            coord.MX.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].X1);
                            coord.MY.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].Y1);
                            coord.MZ.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].Z1);

                            PlaceMaterialDataGrid.ItemsSource = placeMaterialFormDatas;
                            PlaceMaterialDataGrid.UpdateLayout();
                            PlaceMaterialDataGrid.Items.Refresh();
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatMaterialPlacementMZ.Text = curpos.ToString("f3");
                            //coord = global.palletize.SysLRParam.LeftPlaInPos[0];
                            //coord.MX.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMX.Text);
                            //coord.MZ.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMZ.Text);
                            //if (coord.MY.enable)
                            //{
                            //    coord.MY.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                            //}
                            //else
                            //{
                            //    coord.Y.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                            //}
                        }

                        break;
                    case PosType.FirstPlatGetMaterial://第一取料位置
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在取料选项卡
                            if (TransferTab.SelectedIndex == 3 && GetMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {

                                TransferTab.SelectedIndex = 3;
                                GetMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = GetMaterialDataGrid.SelectedIndex;
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].Z1 = curpos.ToString("f3");
                            coord = global.palletize.SysLRParam.LeftPlaOutPos[Seti];
                            coord.MX.pos = Convert.ToSingle(getMaterialFormDatas[Seti].X1);
                            coord.MZ.pos = Convert.ToSingle(getMaterialFormDatas[Seti].Z1);
                            coord.MY.pos = Convert.ToSingle(getMaterialFormDatas[Seti].Y1);

                            GetMaterialDataGrid.ItemsSource = getMaterialFormDatas;
                            GetMaterialDataGrid.UpdateLayout();
                            GetMaterialDataGrid.Items.Refresh();
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatGetMaterialMZ.Text = curpos.ToString("f3");
                            //coord = global.palletize.SysLRParam.LeftPlaOutPos[0];
                            //coord.MX.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMX.Text);
                            //coord.MZ.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);
                            //if (coord.MY.enable)
                            //{
                            //    coord.MY.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                            //}
                            //else
                            //{
                            //    coord.Y.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                            //}
                        }

                        break;
                    case PosType.FirstPlatWasteMaterial://第一废料位置
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            Tb_PlatWasteMaterialMZ1.Text = curpos.ToString("f3");
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            Tb_PlatWasteMaterialMZ.Text = curpos.ToString("f3");
                        }
                        break;
                    case PosType.SecondPlatMaterialPlacement://第二置料位置
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在置料选项卡
                            if (TransferTab.SelectedIndex == 2 && PlaceMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {

                                TransferTab.SelectedIndex = 2;
                                PlaceMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = PlaceMaterialDataGrid.SelectedIndex;

                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            placeMaterialFormDatas[Seti].Z2 = curpos.ToString("f3");
                            coord = global.palletize.SysLRParam.LeftPlaInPos[Seti];
                            coord.MX.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].X2);
                            coord.MY.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].Y2);
                            coord.MZ.pos = Convert.ToSingle(placeMaterialFormDatas[Seti].Z2);

                            PlaceMaterialDataGrid.ItemsSource = placeMaterialFormDatas;
                            PlaceMaterialDataGrid.UpdateLayout();
                            PlaceMaterialDataGrid.Items.Refresh();
                        }
                        else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_SecondPlatMaterialPlacementMZ.Text = curpos.ToString("f3");

                            //coord = global.palletize.SysLRParam.RightPlaInPos[0];
                            //coord.MX.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMX.Text);
                            //coord.MZ.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMZ.Text);
                            //if (coord.MY.enable)
                            //{
                            //    coord.MY.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
                            //}
                            //else
                            //{
                            //    coord.Y.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
                            //}
                        }
                        break;
                    case PosType.SecondPlatGetMaterial://第二取料位置
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在取料选项卡
                            if (TransferTab.SelectedIndex == 3 && GetMaterialDataGrid.SelectedItem != null)
                            {
                                var placeMaterialFormData = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                            }
                            else
                            {

                                TransferTab.SelectedIndex = 3;
                                GetMaterialDataGrid.SelectedIndex = 0;
                            }
                            Seti = GetMaterialDataGrid.SelectedIndex;

                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            getMaterialFormDatas[Seti].Z2 = curpos.ToString("f3");
                            coord = global.palletize.SysLRParam.LeftPlaOutPos[Seti];
                            coord.MX.pos = Convert.ToSingle(getMaterialFormDatas[Seti].X2);
                            coord.MZ.pos = Convert.ToSingle(getMaterialFormDatas[Seti].Z2);
                            coord.MY.pos = Convert.ToSingle(getMaterialFormDatas[Seti].Y2);

                            GetMaterialDataGrid.ItemsSource = getMaterialFormDatas;
                            GetMaterialDataGrid.UpdateLayout();
                            GetMaterialDataGrid.Items.Refresh();
                        }
                        else
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_SecondPlatGetMaterialMZ.Text = curpos.ToString("f3");
                            //coord = global.palletize.SysLRParam.RightPlaOutPos[0];
                            //coord.MX.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMX.Text);
                            //coord.MZ.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMZ.Text);
                            //if (coord.MY.enable)
                            //{
                            //    coord.MY.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                            //}
                            //else
                            //{
                            //    coord.Y.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                            //}
                        }
                        break;
                    case PosType.SecondPlatWasteMaterial: //第二废料位置
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            Tb_PlatWasteMaterialMZ1.Text = curpos.ToString("f3");
                        }
                        else
                        {
                            Tb_PlatWasteMaterialMZ.Text = curpos.ToString("f3");
                        }
                        break;
                    case PosType.OutputMaterial://出料位置
                        if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                        {
                            //是否在出料选项卡
                            if (TransferTab.SelectedIndex == 4)
                            {
                                ///是否选中OK区
                                if (OKNGTabControl.SelectedIndex == 0)
                                {
                                    //走OK出料位置
                                    Seti = OKGetMaterialDataGrid.SelectedIndex;
                                    if (Seti < 0)
                                    {
                                        Seti = 0;
                                    }

                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMZ;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    OKMaterialFormDatas[Seti].Z = curpos.ToString("f3");
                                    coord = global.palletize.SysLRParam.LeftOutPos[Seti];
                                    coord.MY.pos = Convert.ToSingle(OKMaterialFormDatas[Seti].Y);
                                    coord.MX.pos = Convert.ToSingle(OKMaterialFormDatas[Seti].X);
                                    coord.MZ.pos = Convert.ToSingle(OKMaterialFormDatas[Seti].Z);

                                    OKGetMaterialDataGrid.ItemsSource = OKMaterialFormDatas;
                                    OKGetMaterialDataGrid.UpdateLayout();
                                    OKGetMaterialDataGrid.Items.Refresh();
                                }
                                else
                                {
                                    if (NGGetMaterialDataGrid.ItemsSource == null || NGMaterialFormDatas.Count == 0)
                                    {
                                        MessageBox.Show(Lang.T("NG出料位置未设置"));
                                        return;
                                    }
                                    //走NG出料位置
                                    Seti = NGGetMaterialDataGrid.SelectedIndex;
                                    if (Seti < 0)
                                    {
                                        Seti = 0;
                                    }
                                    IsOKNG = false;

                                    curpos = 0;
                                    nAxis = global.systemParameter.iAxisMZ;
                                    ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    NGMaterialFormDatas[Seti].Z = curpos.ToString("f3");
                                    coord = global.palletize.SysLRParam.NGPos[Seti];
                                    coord.MY.pos = Convert.ToSingle(NGMaterialFormDatas[Seti].Y);
                                    coord.MX.pos = Convert.ToSingle(NGMaterialFormDatas[Seti].X);
                                    coord.MZ.pos = Convert.ToSingle(NGMaterialFormDatas[Seti].Z);

                                    NGGetMaterialDataGrid.ItemsSource = NGMaterialFormDatas;
                                    NGGetMaterialDataGrid.UpdateLayout();
                                    NGGetMaterialDataGrid.Items.Refresh();
                                }
                            }
                            else
                            {
                                MessageBox.Show(Lang.T("未知错误"));
                            }
                        }
                        else
                        {
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMZ;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_OutputMaterialMZ.Text = curpos.ToString("f3");
                            //coord = global.palletize.SysLRParam.LeftOutPos[0];
                            //coord.MX.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                            //coord.MZ.pos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                            ////    global.palletize.param.LeftOutPos[0] = coord;
                        }
                        break;
                    default:
                        return;
                }
            }
            catch
            {

            }

            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("轴点设定成功！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

            return;
        ERR:
            string msg = Lang.T("轴点设定异常，异常信息：") + Common.Common.GetErrDescription(err);
            Common.Common.ShowMessageBox(msg);
        }

        /// <summary>
        /// 获取当前入料Z轴位置
        /// </summary>
        /// <param name="isFirst">是否第一台板</param>
        /// <returns></returns>
        private float GetMaterialPlacementMZPos(bool isFirst)
        {
            var data = PlaceMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
            if (null == data) return 0f;
            return Convert.ToSingle(isFirst ? data.Z1 : data.Z2);
        }

        /// <summary>
        /// 获取当前取料Z轴位置
        /// </summary>
        /// <param name="isFirst">是否第一台板</param>
        /// <returns></returns>
        private float GetGetMaterialMzPos(bool isFirst)
        {
            switch (global.PType)
            {
                case Seprays.Model.Enum.PalletizeType.Single_Suction:
                    {
                        var data = GetMaterialDataGrid.SelectedItem as PlaceMaterialFormData;
                        if (data == null) return 0f;
                        return Convert.ToSingle(isFirst ? data.Z1 : data.Z2);
                    }
                default:
                    return Convert.ToSingle((isFirst ? Tb_FirstPlatGetMaterialMZ : Tb_SecondPlatGetMaterialMZ).Text);
            }
        }

        /// <summary>
        /// 获取出料Z轴位置
        /// </summary>
        /// <returns></returns>
        private float GetOutputTrackWidth()
        {
            switch (global.PType)
            {
                case Seprays.Model.Enum.PalletizeType.Single_Suction:
                    {
                        if (OKNGTabControl.SelectedIndex == 1)
                        {
                            var data = NGGetMaterialDataGrid.SelectedItem as DischargingFormData;
                            if (data == null) return 0f;
                            return Convert.ToSingle(data.Z);
                        }
                        else
                        {
                            var data = OKGetMaterialDataGrid.SelectedItem as DischargingFormData;
                            if (data == null) return 0f;
                            return Convert.ToSingle(data.Z);
                        }
                    }
                default:
                    return Convert.ToSingle(Tb_OutputMaterialMZ.Text);
            }
        }
        /// <summary>
        /// 获取对应类型Z轴坐标
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        /// <summary>
        /// 获取对应类型Z轴坐标
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        private void GetMZPos(PosType type, ref float pos, ref float decPos)
        {
            pos = 0;
            decPos = 0;
            try
            {
                if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    switch (type)
                    {
                        case PosType.FeedPointPos:
                            pos = Convert.ToSingle(Tb_FeedPointPosMZ1.Text);
                            decPos = global.systemParameter.PcbUpDecPos_MZ;
                            break;
                        case PosType.FirstPlatMaterialPlacement:
                            pos = GetMaterialPlacementMZPos(true);
                            decPos = global.systemParameter.PcbPutDecPos_MZ;
                            break;
                        case PosType.FirstPlatGetMaterial:
                            pos = GetGetMaterialMzPos(true);
                            decPos = global.systemParameter.PcbTakeDecPos_MZ;
                            break;
                        case PosType.FirstPlatWasteMaterial:
                            pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ1.Text);
                            decPos = pos;
                            break;
                        case PosType.SecondPlatMaterialPlacement:
                            pos = GetMaterialPlacementMZPos(false);
                            decPos = global.systemParameter.PcbPutDecPos_MZ;
                            break;
                        case PosType.SecondPlatGetMaterial:
                            pos = GetGetMaterialMzPos(false);
                            decPos = global.systemParameter.PcbTakeDecPos_MZ;
                            break;
                        case PosType.SecondPlatWasteMaterial:
                            pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ1.Text);
                            decPos = pos;
                            break;
                        case PosType.OutputMaterial:
                            pos = GetOutputTrackWidth();
                            decPos = global.systemParameter.PcbDownDecPos_MZ;
                            break;
                        default:
                            break;
                    }
                }
                else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction)
                {
                    switch (type)
                    {
                        case PosType.FeedPointPos:
                            pos = Convert.ToSingle(Tb_FeedPointPosMZ.Text);
                            decPos = global.systemParameter.PcbUpDecPos_MZ;
                            break;
                        case PosType.FirstPlatMaterialPlacement:
                            pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMZ.Text);
                            decPos = global.systemParameter.PcbPutDecPos_MZ;
                            break;
                        case PosType.FirstPlatGetMaterial:
                            pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);
                            decPos = global.systemParameter.PcbTakeDecPos_MZ;
                            break;
                        case PosType.FirstPlatWasteMaterial:
                            pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                            decPos = pos;
                            break;
                        case PosType.SecondPlatMaterialPlacement:
                            pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMZ.Text);
                            decPos = global.systemParameter.PcbPutDecPos_MZ;
                            break;
                        case PosType.SecondPlatGetMaterial:
                            pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMZ.Text);
                            decPos = global.systemParameter.PcbTakeDecPos_MZ;
                            break;
                        case PosType.SecondPlatWasteMaterial:
                            pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                            decPos = pos;
                            break;
                        case PosType.OutputMaterial:
                            pos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                            decPos = global.systemParameter.PcbDownDecPos_MZ;
                            break;
                        default:
                            break;
                    }
                }
            }
            catch { }

            return;
        }

        /// <summary>
        /// Z轴下降防呆检查
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        private bool BtnMZCheck(PosType pos)
        {
            bool ret = true;
            try
            {
                switch (pos)
                {
                    case PosType.FeedPointPos:
                    case PosType.FirstPlatWasteMaterial:
                    case PosType.SecondPlatWasteMaterial:
                    case PosType.OutputMaterial:
                        ret = true;
                        break;
                    case PosType.FirstPlatMaterialPlacement:
                        if (global.systemParameter.CoverPlate)
                        {
                            ret = global.LPlat.IsOpen();
                        }
                        break;
                    case PosType.FirstPlatGetMaterial:
                        if (global.systemParameter.CoverPlate)
                        {
                            ret = global.LPlat.IsOpen();
                        }
                        break;

                    case PosType.SecondPlatMaterialPlacement:
                        if (global.systemParameter.CoverPlate)
                        {
                            ret = global.RPlat.IsOpen();
                        }
                        break;
                    case PosType.SecondPlatGetMaterial:
                        if (global.systemParameter.CoverPlate)
                        {
                            ret = global.RPlat.IsOpen();
                        }
                        break;
                    default:
                        ret = true;
                        break;
                }
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// 同步抬升移栽气缸与移栽Z轴到安全零位，确保压板/平台运动前移栽已避让到位
        /// </summary>
        private bool LiftMZAndCylindersSync(ref int liftErr)
        {
            if (!global.IsOnLine) return true;
            if (state == TaskState.WORK) return false;
            state = TaskState.WORK;
            try
            {
                float curpos = 0;
                float upPos = 0;
                if (Dispatcher.CheckAccess())
                {
                    GetMZPos(global.posType, ref curpos, ref upPos);
                    Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    Btn_DownMZ.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
                else
                {
                    Dispatcher.Invoke(new Action(() =>
                    {
                        GetMZPos(global.posType, ref curpos, ref upPos);
                        Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        Btn_DownMZ.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }));
                }

                //上升 移栽气缸
                bool ret = global.palletize.SwitchPalletizeOut(true, ref liftErr);
                if (!ret)
                {
                    string msg = Lang.T("移载出料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(liftErr);
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                    return false;
                }

                ret = global.palletize.SwitchPalletizeIn(true, ref liftErr);
                if (!ret)
                {
                    string msg = Lang.T("移载入料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(liftErr);
                    Common.Common.ShowMessageBox(msg);
                    return false;
                }

                int nAxis = global.systemParameter.iAxisMZ;
                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                {
                    switch (global.posType)
                    {
                        case PosType.OutputMaterial:
                        case PosType.FirstPlatWasteMaterial:
                        case PosType.SecondPlatWasteMaterial:
                        case PosType.FirstPlatGetMaterial:
                        case PosType.SecondPlatGetMaterial:
                            nAxis = global.systemParameter.iAxisMZ2;
                            break;
                    }
                }
                if (!LiftSingleMZAxisSync(nAxis, curpos, upPos, ref liftErr)) return false;

                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                {
                    int otherAxis = (nAxis == global.systemParameter.iAxisMZ)
                        ? global.systemParameter.iAxisMZ2
                        : global.systemParameter.iAxisMZ;
                    if (otherAxis != -1)
                    {
                        if (!LiftSingleMZAxisSync(otherAxis, 0, 0, ref liftErr)) return false;
                    }
                }
                return true;
            }
            finally
            {
                state = TaskState.STANDBY;
            }
        }

        private bool LiftSingleMZAxisSync(int nAxis, float curpos, float decPos, ref int liftErr)
        {
            if (nAxis == -1) return true;
            float curpos1 = 0;
            bool ret = global.motion.GetPosition(nAxis, ref curpos1, ref liftErr);
            if (!ret) return false;

            //缓速上升.get
            float upPos = curpos1 < curpos - decPos ? 0 : curpos - decPos;
            if (upPos <= 0)
            {
                ret = global.motion.Move(nAxis, 0, true, ref liftErr);
                if (!ret) return false;
                ret = global.motion.WaitAxis(nAxis, ref liftErr);
                if (!ret) return false;
            }
            else
            {
                AxisParameter parameter = new AxisParameter();
                parameter.speed = global.systemParameter.PcbDecSpeed_MZ;
                ret = global.motion.Move(nAxis, parameter, upPos, true, ref liftErr);
                if (!ret) return false;
                ret = global.motion.WaitAxis(nAxis, upPos, 0.1f, ref liftErr);
                if (!ret) return false;
                ret = global.motion.Move(nAxis, 0, true, ref liftErr);
                if (!ret) return false;
                ret = global.motion.WaitAxis(nAxis, ref liftErr);
                if (!ret) return false;
            }
            return true;
        }

        /// <summary>
        /// 移栽Z轴上升
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_UpMZ_Click(object sender, RoutedEventArgs e)
        {
            if (!global.IsOnLine) return;
            if (state != TaskState.WORK)
            {
                Task task = new Task(() =>
                {
                    LiftMZAndCylindersSync(ref err);
                });
                task.Start();
            }
        }


        /// <summary>
        /// 移栽Z轴下降
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_DownMZ_Click(object sender, RoutedEventArgs e)
        {
            if (state != TaskState.WORK)
            {
                Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                Btn_DownMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                if (!BtnMZCheck(global.posType))
                {
                    Common.Common.ShowMessageBox(Lang.T("盖板处于关闭状态，无法下降Z轴！"));
                    return;
                }
                float curpos = 0;
                float decPos = 0;
                GetMZPos(global.posType, ref curpos, ref decPos);
                Task task = new Task(() =>
                {
                    state = TaskState.WORK;
                    bool ret = true;
                    if (global.posType == PosType.FeedPointPos || global.posType == PosType.FeedTrackWidth || global.posType == PosType.FirstPlatMaterialPlacement ||
                       global.posType == PosType.SecondPlatMaterialPlacement)
                    {
                        ret = global.palletize.SwitchPalletizeIn(false, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("移载入料气缸下降失败,异常信息：") + Common.Common.GetErrDescription(err);
                            Common.Common.ShowMessageBox(msg);
                            return;
                        }
                    }
                    if (global.posType == PosType.OutputTrackWidth || global.posType == PosType.OutputMaterial || global.posType == PosType.FirstPlatGetMaterial ||
                        global.posType == PosType.SecondPlatGetMaterial)
                    {
                        ret = global.palletize.SwitchPalletizeOut(false, ref err);
                        if (!ret)
                        {
                            string msg = Lang.T("移载出料气缸下降失败,异常信息：") + Common.Common.GetErrDescription(err);
                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                            return;
                        }
                    }
                    int nAxis = global.systemParameter.iAxisMZ;
                    if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                    {
                        switch (global.posType)
                        {
                            case PosType.OutputMaterial:
                            case PosType.FirstPlatWasteMaterial:
                            case PosType.SecondPlatWasteMaterial:
                            case PosType.FirstPlatGetMaterial:
                            case PosType.SecondPlatGetMaterial:
                                nAxis = global.systemParameter.iAxisMZ2;
                                break;
                        }
                    }

                    decPos = curpos > decPos ? curpos - decPos : curpos;

                    ret = global.motion.Move(nAxis, decPos, true, ref err);

                    ret = global.motion.WaitAxis(nAxis, decPos, 0.1f, ref err);

                    AxisParameter parameter = new AxisParameter();
                    parameter.speed = global.systemParameter.PcbDecSpeed_MZ;
                    global.motion.Move(nAxis, parameter, curpos, true, ref err);
                    global.motion.WaitAxis(nAxis, ref err);
                    state = TaskState.STANDBY;
                });
                task.Start();
            }
        }

        /// <summary>
        /// 入料吸附
        /// </summary>
        int FeedVacuumAdsorptionStatus = 1;
        //bool FeedMaterialFlag = false;
        //bool flag = false;
        private void Btn_FeedVacuumAdsorption_Click(object sender, RoutedEventArgs e)
        {
            OutputMaterialVacuumAdsorptionStatus = 1;
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                bool IsOpenVacuum = false;
                if (FeedVacuumAdsorptionStatus == 1)
                {
                    IsOpenVacuum = true;
                    int num = int.Parse(tb_InVacuumNum.Text);
                    //设置信号
                    if (!global.palletize.OutputVacuumAdsorption(IsOpenVacuum, num, true, true, ref err))
                    {
                        string msg = Lang.T("打开入料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    FeedVacuumAdsorptionStatus = 2;
                    //int InVacuumNum = Convert.ToInt32(tb_InVacuumNum.Text);
                    ////监控信号
                    //Thread.Sleep(100);
                    //CheckVacuumStatus(InVacuumNum, tb_InVacuumNum, true, ref flag);
                    //FeedMaterialFlag = flag;
                    Btn_FeedVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }
                else
                {
                    IsOpenVacuum = false;
                    int num = int.Parse(tb_InVacuumNum.Text);
                    if (!global.palletize.OutputVacuumAdsorption(IsOpenVacuum, num, true, true, ref err))
                    {
                        string msg = Lang.T("打开入料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    FeedVacuumAdsorptionStatus = 1;
                    //int InVacuumNum = Convert.ToInt32(tb_InVacuumNum.Text);
                    ////监控信号
                    //Thread.Sleep(100);
                    //CheckVacuumStatus(InVacuumNum, tb_InVacuumNum, true, ref flag);
                    //FeedMaterialFlag = flag;
                    Bd_FeedVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    Btn_FeedVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            }
            else
            {
                if (FeedVacuumAdsorptionStatus == 1)
                {
                    if (!global.palletize.FeedVacuumAdsorption(true, ref err))
                    {
                        string msg = Lang.T("打开入料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    FeedVacuumAdsorptionStatus = 2;
                    //bool ret = global.motion.SetOutput(50, 1, ref err);
                    //ret = global.motion.SetOutput(52, 1, ref err);
                    Btn_FeedVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }
                else
                {
                    if (!global.palletize.FeedVacuumAdsorption(false, ref err))
                    {
                        string msg = Lang.T("关闭入料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    FeedVacuumAdsorptionStatus = 1;
                    //bool ret = global.motion.SetOutput(50, 0, ref err);
                    //ret = global.motion.SetOutput(52, 0, ref err);

                    //ret = global.motion.SetOutput(51, 1, ref err);
                    //ret = global.motion.SetOutput(53, 1, ref err);
                    //Thread.Sleep(1000);
                    //ret = global.motion.SetOutput(51, 0, ref err);
                    //ret = global.motion.SetOutput(53, 0, ref err);
                    Bd_FeedVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    Btn_FeedVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            }

        }


        //废料吸附
        int WasteMaterialVacuumAdsorptionStatus = 1;
        private void Btn_WasteMaterialVacuumAdsorption_Click(object sender, RoutedEventArgs e)
        {
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                bool IsOpenVacuum = false;
                if (WasteMaterialVacuumAdsorptionStatus == 1)
                {
                    IsOpenVacuum = true;

                    if (!global.palletize.OutputVacuumAdsorption(IsOpenVacuum, 0, true, false, ref err))
                    {
                        string msg = Lang.T("打开废料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    WasteMaterialVacuumAdsorptionStatus = 2;
                    Btn_WasteMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    //Bd_WasteMaterialVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }
                else
                {
                    IsOpenVacuum = false;

                    if (!global.palletize.OutputVacuumAdsorption(IsOpenVacuum, 0, true, false, ref err))
                    {
                        string msg = Lang.T("打开废料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    WasteMaterialVacuumAdsorptionStatus = 1;
                    Btn_WasteMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    Bd_WasteMaterialVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            }
            else
            {
                if (WasteMaterialVacuumAdsorptionStatus == 1)
                {
                    if (!global.palletize.WasteMaterialVacuumAdsorption(true, ref err))
                    {
                        string msg = Lang.T("打开废料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    WasteMaterialVacuumAdsorptionStatus = 2;
                    //bool ret = global.motion.SetOutput(48, 1, ref err);
                    Btn_WasteMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }
                else
                {
                    if (!global.palletize.WasteMaterialVacuumAdsorption(false, ref err))
                    {
                        string msg = Lang.T("关闭废料吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    WasteMaterialVacuumAdsorptionStatus = 1;
                    //bool ret = global.motion.SetOutput(48, 0, ref err);
                    //ret = global.motion.SetOutput(49, 1, ref err);
                    //Thread.Sleep(1000);
                    //ret = global.motion.SetOutput(49, 0, ref err);
                    Btn_WasteMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            }

        }

        //基板吸附
        int OutputMaterialVacuumAdsorptionStatus = 1;
        //bool OutputMaterialFlag = false;
        private void Btn_OutputMaterialVacuumAdsorption_Click(object sender, RoutedEventArgs e)
        {
            FeedVacuumAdsorptionStatus = 1;
            if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
            {
                bool IsOpenVacuum = false;
                if (OutputMaterialVacuumAdsorptionStatus == 1)
                {
                    IsOpenVacuum = true;
                    int num = int.Parse(tb_OutVacuumNum.Text);
                    if (!global.palletize.OutputVacuumAdsorption(IsOpenVacuum, num, false, false, ref err))
                    {
                        string msg = Lang.T("打开基板吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    OutputMaterialVacuumAdsorptionStatus = 2;
                    //int InVacuumNum = Convert.ToInt32(tb_OutVacuumNum.Text);
                    ////监控信号
                    //Thread.Sleep(100);
                    //CheckVacuumStatus(InVacuumNum, tb_OutVacuumNum, false, ref flag);
                    //OutputMaterialFlag = flag;
                    Btn_OutputMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }
                else
                {
                    IsOpenVacuum = false;
                    int num = int.Parse(tb_OutVacuumNum.Text);
                    if (!global.palletize.OutputVacuumAdsorption(IsOpenVacuum, num, false, false, ref err))
                    {
                        string msg = Lang.T("打开基板吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }

                    //int InVacuumNum = Convert.ToInt32(tb_OutVacuumNum.Text);
                    ////监控信号
                    //Thread.Sleep(100);
                    //CheckVacuumStatus(InVacuumNum, tb_OutVacuumNum, false, ref flag);
                    //OutputMaterialFlag = flag;
                    Bd_OutputMaterialVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    OutputMaterialVacuumAdsorptionStatus = 1;
                    Btn_OutputMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            }
            else
            {

                if (OutputMaterialVacuumAdsorptionStatus == 1)
                {
                    if (!global.palletize.OutputMaterialVacuumAdsorption(true, ref err))
                    {
                        string msg = Lang.T("打开基板吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    OutputMaterialVacuumAdsorptionStatus = 2;
                    //bool ret = global.motion.SetOutput(54, 1, ref err);
                    //ret = global.motion.SetOutput(56, 1, ref err);
                    Btn_OutputMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                }
                else
                {
                    if (!global.palletize.OutputMaterialVacuumAdsorption(false, ref err))
                    {
                        string msg = Lang.T("关闭基板吸附异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    OutputMaterialVacuumAdsorptionStatus = 1;
                    //bool ret = global.motion.SetOutput(54, 0, ref err);
                    //ret = global.motion.SetOutput(56, 0, ref err);

                    //ret = global.motion.SetOutput(55, 1, ref err);
                    //ret = global.motion.SetOutput(57, 1, ref err);
                    //Thread.Sleep(1000);
                    //ret = global.motion.SetOutput(55, 0, ref err);
                    //ret = global.motion.SetOutput(57, 0, ref err);
                    Bd_OutputMaterialVacuumStatus.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    Btn_OutputMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            }

        }

       
        int FeedTurnStatus = 1;
        /// <summary>
        /// 入料传送
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FeedTurn_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            bool ret = true;
            Task.Run(() =>
            {
                try
                {
                    int nAxis = global.systemParameter.iAxisIX;
                    if (FeedTurnStatus == 1)
                    {
                        FeedTurnStatus = 2;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedTurn.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        });
                        //bool ret = global.palletize.SetPcbWith(global.leftParameter.PcbSpeed, global.leftParameter.SlowSpeed, global.leftParameter.DecTime, global.leftParameter.SlowTime,
                        //   global.leftParameter.PCBWidth, global.leftParameter.OutPCBWidth, global.leftParameter.LeanAgainstDst, ref err);
                        ret = global.palletize.MoveFeedingTrack(true, ref err);
                        if (!ret)
                        {
                            MyLog.ErrLog(" ERR:" + err);
                            Common.Common.ShowMessageBox(Lang.F("入料传送失败, ERR码: {0}", err));
                            return;
                        }
                        FeedTurnStatus = 1;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedTurn.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                    }
                    else
                    {
                        FeedTurnStatus = 1;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedTurn.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                        //global.palletize.MoveFeedingTrack(false, ref err);
                    }
                }
                catch(Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                    //  Common.Common.ShowMessageBox(System.Windows.Application.Current.Resources["FEED_ERROR"] as string);
                }
                _taskState = TaskState.IDEL;
            });
        }

        int OutputMaterialTurnStatus = 1;
        /// <summary>
        /// 出料输送
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_OutputMaterialTurn_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    if (OutputMaterialTurnStatus == 1)
                    {
                        OutputMaterialTurnStatus = 2;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_OutputMaterialTurn.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        });
                        global.palletize.MoveOutTrack(true, ref err);
                        OutputMaterialTurnStatus = 1;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_OutputMaterialTurn.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                    }
                    else
                    {
                        OutputMaterialTurnStatus = 1;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_OutputMaterialTurn.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                            global.palletize.MoveOutTrack(false, ref err);
                    }
                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Z轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

        int FeedLeanAgainstStatus = 1;

        /// <summary>
        /// 入料整料靠板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FeedLeanAgainst_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    if (FeedLeanAgainstStatus == 1)
                    {
                        FeedLeanAgainstStatus = 2;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        });
                        global.palletize.FeedLeanAgainst(true,ref err);
                    }
                    else
                    {
                        FeedLeanAgainstStatus = 1;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                        err = 0;
                        global.palletize.FeedLeanAgainst(false, ref err);
                    }

                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

        /// <summary>
        /// 左压板上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftPlatenUp_Click(object sender, RoutedEventArgs e)
        {
            if (global.LPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (!global.LPlat.IsClose())
            {
                return;
            }
            if (global.LPlat.IsUp())
            {
                return;
            }
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;

            Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    global.LPlat.CoverUp(ref err);
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }
            });
            task.Start();
        }

        /// <summary>
        /// 左压板下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftPlatenDown_Click(object sender, RoutedEventArgs e)
        {
            if (global.LPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (!global.LPlat.IsClose())
            {
                return;
            }
            if (global.LPlat.IsDown())
            {
                return;
            }
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;

            Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    global.LPlat.CoverDown(ref err);
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }
            });
            task.Start();

        }

        /// <summary>
        /// 左压板开关盖板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftPlaten_Click(object sender, RoutedEventArgs e)
        {
            if (global.LPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }

            if (global.LPlat.CurrPlatPos != PlatPos.SafePos)
            {
                return;
            }
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;

            float pos = 0f;
            if (global.systemIO.Axis.iAxisY1.Index != -1)
            {
                global.motion.GetPosition(global.systemIO.Axis.iAxisY1.Index, ref pos, ref err);
                if (pos > global.systemParameter.LeftCoverSafePos)
                {
                    MessageBox.Show(Lang.T("平台Y轴没在安全位,不能打开盖板"));
                    _taskState = TaskState.IDEL;
                    return;
                }
            }


            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            if (Btn_LeftPlaten.Tag.ToString() == "1")
            {
                Btn_LeftPlaten.Tag = 2;
                Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                Task task = new Task(() =>
                {
                    try
                    {
                        if (!LiftMZAndCylindersSync(ref err)) return;
                        if (global.LPlat.CoverClose(ref err))
                        {
                            global.LPlat.CoverDown(ref err);
                        }
                    }
                    finally
                    {
                        _taskState = TaskState.IDEL;
                    }
                });
                task.Start();
            }
            else
            {
                Btn_LeftPlaten.Tag = 1;
                Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                Task task = new Task(() =>
                {
                    try
                    {
                        if (!LiftMZAndCylindersSync(ref err)) return;
                        if (global.LPlat.CoverUp(ref err))
                        {
                            global.LPlat.CoverOpen(ref err);
                        }
                    }
                    finally
                    {
                        _taskState = TaskState.IDEL;
                    }
                });
                task.Start();
            }
        }
        /// <summary>
        /// 左平台入料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftPlatenIn_Click(object sender, RoutedEventArgs e)
        {
            if (global.LPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
            {
                return;
            }

            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    //判断右台板状态
                    if (global.RPlat != null && global.RPlat.CurrPlatPos == PlatPos.SafePos)
                    {
                        global.LPlat.MoveToWork(ref err);
                        //平台状态设置 必须
                        global.CurrPlat = global.LPlat;
                    }
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }
            });
            task.Start();
        }
        /// <summary>
        /// 左平台出料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_PlatenOut_Click(object sender, RoutedEventArgs e)
        {
            if (global.LPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            //if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
            //{
            //    return;
            //}

            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    global.LPlat.MoveToSafe(false,ref err);
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }

            });
            task.Start();
            Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlaten.Tag = 1;
            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
        }


        /// <summary>
        /// 右压板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightPlaten_Click(object sender, RoutedEventArgs e)
        {

            if (global.RPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (global.RPlat.CurrPlatPos != PlatPos.SafePos)
            {
                return;
            }
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            float pos = 0f;
            if (global.systemIO.Axis.iAxisY2.Index != -1)
            {
                global.motion.GetPosition(global.systemIO.Axis.iAxisY2.Index, ref pos, ref err);
                if (pos > global.systemParameter.RightCoverSafePos)
                {
                    MessageBox.Show(Lang.T("平台Y轴没在安全位,不能打开盖板"));
                    _taskState = TaskState.IDEL;
                    return;
                }
            }

            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            if (Btn_RightPlaten.Tag.ToString() == "1")
            {
                Btn_RightPlaten.Tag = 2;
                Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                Task task = new Task(() =>
                {
                    try
                    {
                        if (!LiftMZAndCylindersSync(ref err)) return;
                        if (global.RPlat.CoverClose(ref err))
                        {
                            global.RPlat.CoverDown(ref err);
                        }
                    }
                    finally
                    {
                        _taskState = TaskState.IDEL;
                    }
                });
                task.Start();
            }
            else
            {

                Btn_RightPlaten.Tag = 1;
                Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

                Task task = new Task(() =>
                {
                    try
                    {
                        if (!LiftMZAndCylindersSync(ref err)) return;
                        if (global.RPlat.CoverUp(ref err))
                        {
                            global.RPlat.CoverOpen(ref err);
                        }
                    }
                    finally
                    {
                        _taskState = TaskState.IDEL;
                    }
                });
                task.Start();
            }
        }

        /// <summary>
        /// 右压板上
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightPlatenUp_Click(object sender, RoutedEventArgs e)
        {

            if (global.RPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (!global.RPlat.IsClose())
            {
                return;
            }
            if (global.RPlat.IsUp())
            {
                return;
            }
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    global.RPlat.CoverUp(ref err);
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }
            });
            task.Start();
        }

        /// <summary>
        /// 右压板下
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightPlatenDown_Click(object sender, RoutedEventArgs e)
        {

            if (global.RPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (!global.RPlat.IsClose())
            {
                return;
            }
            if (global.RPlat.IsDown())
            {
                return;
            }

            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    global.RPlat.CoverDown(ref err);
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }
            });
            task.Start();
        }
        /// <summary>
        /// 右压板出料 移动到等待位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightPlatenOut_Click(object sender, RoutedEventArgs e)
        {

            if (global.RPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            //if (global.RPlat.CurrPlatPos == PlatPos.SafePos)
            //{
            //    Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            //    Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            //    return;
            //}
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    global.RPlat.MoveToSafe(false,ref err);
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }
            });
            task.Start();
            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

        }

        /// <summary>
        /// 右压板入料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_RightPlatenIn_Click(object sender, RoutedEventArgs e)
        {
            if (global.RPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            //if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
            //{
            //    return;
            //}

            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;

            Task task = new Task(() =>
            {
                try
                {
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                    {
                        global.RPlat.MoveToWork(ref err);
                        //平台状态设置 必须
                        global.CurrPlat = global.RPlat;
                    }
                }
                finally
                {
                    _taskState = TaskState.IDEL;
                }
            });
            task.Start();
            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_RightPlaten.Tag = 1;
        }

        //入料气缸上升
        private void Btn_PcbInUp_Click(object sender, RoutedEventArgs e)
        {
            err = 0;
            bool ret = global.palletize.SwitchPalletizeIn(true, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载入料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                Common.Common.ShowMessageBox(msg);
                return;
            }
            Btn_PcbInUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 120));
            Btn_PcbInDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

        }

        /// <summary>
        /// 入料气缸下降
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_PcbInDown_Click(object sender, RoutedEventArgs e)
        {
            //判断移载Z轴当前位置
            float pos = Convert.ToSingle(Tb_Curpos_MZ1.Text);
            //global.motion.GetPosition(global.systemParameter.iAxisMZ,ref pos ,ref err );
            if (pos != 0)
            {
                Common.Common.ShowMessageBox(Lang.T("请先将移载Z轴回零"));
                return;
            }

            err = 0;
            bool ret = global.palletize.SwitchPalletizeIn(false, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载入料气缸下降失败,异常信息：") + Common.Common.GetErrDescription(err);
                Common.Common.ShowMessageBox(msg);
                return;
            }
            Btn_PcbInDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 120));
            Btn_PcbInUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
        }

        //出料上升
        private void Btn_PcbOutUp_Click(object sender, RoutedEventArgs e)
        {
            err = 0;
            bool ret = global.palletize.SwitchPalletizeOut(true, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载出料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                return;
            }
            Btn_PcbOutDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_PcbOutUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 120));
        }

        /// <summary>
        /// 出料下降
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_PcbOutDown_Click(object sender, RoutedEventArgs e)
        {
            //判断移载Z轴当前位置
            float pos = Convert.ToSingle(Tb_Curpos_MZ1.Text);
            if (pos != 0)
            {
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("请先将移载Z轴回零"));
                return;
            }
            err = 0;
            bool ret = global.palletize.SwitchPalletizeOut(false, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载出料气缸下降失败,异常信息：") + Common.Common.GetErrDescription(err);
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                return;
            }
            Btn_PcbOutDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 120));
            Btn_PcbOutUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
        }

        /// <summary>
        /// 出料吸附
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //System.Windows.Forms.DialogResult dialog = System.Windows.Forms.MessageBox.Show(System.Windows.Application.Current.Resources["DISCHARGE_CLEAN_CONFIRM"] as string, System.Windows.Application.Current.Resources["CLEANING_REMINDER"] as string, System.Windows.Forms.MessageBoxButtons.OKCancel);
            //if (dialog == System.Windows.Forms.DialogResult.OK)
            //{
            //    bool ret = global.palletize.PcbaOutTask(0, ref err);
            //    if (!ret)
            //    {
            //        string msg = System.Windows.Application.Current.Resources["TRANSFER_DISCHARGE_CLEAN_FAIL"] as string + Common.Common.GetErrDescription(err);
            //        System.Windows.MessageBox.Show(msg);
            //        return;
            //    }
            //}
        }

        /// <summary>
        /// 上升出入料气缸
        /// </summary>
        /// <returns></returns>
        private bool CheckCylinderState()
        {
            err = 0;
            //上升 移栽气缸
            bool ret = global.palletize.SwitchPalletizeOut(true, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载出料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                return false;
            }

            ret = global.palletize.SwitchPalletizeIn(true, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载入料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                Common.Common.ShowMessageBox(msg);
                return false;
            }
            Btn_DownMZ.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            return true;
        }


        private void SavePcbWidth()
        {
            //检测基板板宽、出板板宽
            float width = Convert.ToSingle(Tb_PCBWidth.Text);
            float width_Out = Convert.ToSingle(Tb_OutPCBWidth.Text);

            if (width < 50 || width > 400)
            {
                string msg = Lang.T("基板板宽设置有误,请确认！");
                Common.Common.ShowMessageBox(msg);
                return;
            }
            if (width_Out < 50 || width_Out > 400)
            {
                string msg = Lang.T("出板板宽设置有误,请确认！");
                Common.Common.ShowMessageBox(msg);
                return;
            }

            global.systemParameter.PCBWidth = Convert.ToSingle(Tb_PCBWidth.Text);
            global.systemParameter.OutPCBWidth = Convert.ToSingle(Tb_OutPCBWidth.Text);

        }

        /// <summary>
        /// 储存内定值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_SaveDefault_Click(object sender, RoutedEventArgs e)
        {
            if (!Btn_SaveDefault.IsEnabled) return;
            EnabelButton(false);
            try
            {
                float LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);


                if (LeanAgainstDst < 0)
                {
                    string msg = Lang.T("靠板距离不能小于0,请确认！");
                    Common.Common.ShowMessageBox(msg);
                    return;
                }

                if (global.PType == Seprays.Model.Enum.PalletizeType.Single_Suction)
                {
                    //输板参数
                    global.systemParameter.PcbSpeed = Convert.ToSingle(Tb_PcbSpeed.Text);
                    global.systemParameter.SlowSpeed = Convert.ToSingle(Tb_SlowSpeed.Text);
                    global.systemParameter.DecTime = Convert.ToSingle(Tb_DecTime.Text);
                    global.systemParameter.SlowTime = Convert.ToSingle(Tb_SlowTime.Text);
                    global.systemParameter.PCBWidth = Convert.ToSingle(Tb_PCBWidth.Text);
                    global.systemParameter.OutPCBWidth = Convert.ToSingle(Tb_OutPCBWidth.Text);
                    global.systemParameter.LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);

                    //移栽X 
                    global.systemParameter.WorkPos_MX = Convert.ToSingle(Tb_FeedPointPosMX1.Text);
                    global.systemParameter.PcbInPos_MX = Convert.ToSingle(Tb_FeedPointPosMX1.Text);
                    global.systemParameter.PcbPutPos_MX = Convert.ToSingle(placeMaterialFormDatas[0].X1);
                    global.systemParameter.PcbTakePos_MX = Convert.ToSingle(getMaterialFormDatas[0].X1);
                    global.systemParameter.PcbPutPos2_MX = Convert.ToSingle(placeMaterialFormDatas[0].X2);
                    global.systemParameter.PcbTakePos2_MX = Convert.ToSingle(getMaterialFormDatas[0].X2);
                    global.systemParameter.WastePos_MX = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX1.Text);
                    global.systemParameter.PcbOutPos_MX = Convert.ToSingle(OKMaterialFormDatas[0].X);
                    global.systemParameter.TransportPos_MX = Convert.ToSingle(Tb_TransportPosMX.Text);
                    //global.systemParameter.PcbOutCompensate_MX = Convert.ToSingle(Tbx_PcbOutCompensate_MX.Text);

                    //移栽Y   
                    global.systemParameter.WorkPos_MY = Convert.ToSingle(Tb_FeedPointPosMY1.Text);
                    global.systemParameter.PcbInPos_MY = Convert.ToSingle(Tb_FeedPointPosMY1.Text);
                    global.systemParameter.PcbPutPos_MY = Convert.ToSingle(placeMaterialFormDatas[0].Y1);
                    global.systemParameter.PcbTakePos_MY = Convert.ToSingle(getMaterialFormDatas[0].Y1);
                    global.systemParameter.PcbPutPos2_MY = Convert.ToSingle(placeMaterialFormDatas[0].Y2);
                    global.systemParameter.PcbTakePos2_MY = Convert.ToSingle(getMaterialFormDatas[0].Y2);
                    global.systemParameter.WastePos_MY = Convert.ToSingle(Tb_PlatWasteMaterialMY1.Text);
                    global.systemParameter.PcbOutPos_MY = Convert.ToSingle(OKMaterialFormDatas[0].Y);
                    global.systemParameter.TransportPos_MY = Convert.ToSingle(Tb_TransportPosMY.Text);
                    //global.systemParameter.PcbOutCompensate_MY = Convert.ToSingle(Tbx_PcbOutCompensate_MY.Text);
                    //global.systemParameter.SafeRevolve_MY = Convert.ToSingle(Tbx_SafeRevolve_MY.Text);

                    //移栽Z
                    global.systemParameter.WorkPos_MZ = Convert.ToSingle(Tb_FeedPointPosMZ1.Text);
                    global.systemParameter.PcbInPos_MZ = Convert.ToSingle(Tb_FeedPointPosMZ1.Text);
                    global.systemParameter.PcbPutPos_MZ = Convert.ToSingle(placeMaterialFormDatas[0].Z1); ;
                    global.systemParameter.PcbTakePos_MZ = Convert.ToSingle(getMaterialFormDatas[0].Z1);
                    global.systemParameter.PcbPutPos2_MZ = Convert.ToSingle(placeMaterialFormDatas[0].Z2);
                    global.systemParameter.PcbTakePos2_MZ = Convert.ToSingle(getMaterialFormDatas[0].Z2);
                    global.systemParameter.WastePos_MZ = Convert.ToSingle(Tb_PlatWasteMaterialMZ1.Text);
                    global.systemParameter.PcbOutPos_MZ = Convert.ToSingle(OKMaterialFormDatas[0].Z);
                    global.systemParameter.TransportPos_MZ = Convert.ToSingle(Tb_TransportPosMZ.Text);
                    //global.systemParameter.PcbOutLiftingHeight_MZ = Convert.ToSingle(Tbx_PcbOutLiftingHeight_MZ.Text);
                    //global.systemParameter.PcbDownDecPos_MZ = Convert.ToSingle(Tbx_PcbDownDecPos_MZ.Text);
                    //global.systemParameter.PcbUpDecPos_MZ = Convert.ToSingle(Tbx_PcbUpDecPos_MZ.Text);
                    //global.systemParameter.PcbPutDecPos_MZ = Convert.ToSingle(Tbx_PcbPutDecPos_MZ.Text);
                    //global.systemParameter.PcbTakeDecPos_MZ = Convert.ToSingle(Tbx_PcbTakeDecPos_MZ.Text);

                    //移栽R
                    global.systemParameter.WorkPos_MR = Convert.ToSingle(Tb_FeedPointPosMR1.Text);
                    global.systemParameter.PcbInPos_MR = Convert.ToSingle(Tb_FeedPointPosMR1.Text);
                    global.systemParameter.PcbPutPos_MR = Convert.ToSingle(placeMaterialFormDatas[0].θ1);
                    global.systemParameter.PcbTakePos_MR = Convert.ToSingle(getMaterialFormDatas[0].θ1);
                    global.systemParameter.PcbPutPos2_MR = Convert.ToSingle(placeMaterialFormDatas[0].θ2);
                    global.systemParameter.PcbTakePos2_MR = Convert.ToSingle(getMaterialFormDatas[0].θ2);
                    global.systemParameter.WastePos_MR = Convert.ToSingle(Tb_PlatWasteMaterialMR1.Text);
                    global.systemParameter.PcbOutPos_MR = Convert.ToSingle(OKMaterialFormDatas[0].θ);
                    global.systemParameter.TransportPos_MR = Convert.ToSingle(Tb_TransportPosMR.Text);
                    //global.systemParameter.SafeLimitPos_MR = Convert.ToSingle(Tbx_SafeLimitPos_MR.Text);

                    //入料轨道X
                    //global.systemParameter.WorkPos_IX = Convert.ToSingle(Tbx_WorkPos_IX.Text);
                    //global.systemParameter.WorkPos2_IX = Convert.ToSingle(Tbx_WorkPos2_IX.Text);
                    //global.systemParameter.WorkPos3_IX = Convert.ToSingle(Tbx_WorkPos3_IX.Text);
                    //global.systemParameter.TransportSpeed_IX = Convert.ToSingle(Tbx_TransportSpeed_IX.Text);
                    //global.systemParameter.DoubleSubstrate_IX = Convert.ToInt32(Tbx_DoubleSubstrate_IX.Text);
                    //global.systemParameter.BackEnable_IX = Convert.ToInt32(Tbx_DoubleSubstrate_IX.Text);
                    //global.systemParameter.OutFirst_IX = Convert.ToInt32(Tbx_OutFirst_IX.Text);

                    //真空组数
                    global.systemParameter.InVacuumNum = Convert.ToInt32(tb_InVacuumNum.Text);
                    global.systemParameter.WasteNum = Convert.ToInt32(tb_WasteNum.Text);
                    global.systemParameter.OutVacuumNum = Convert.ToInt32(tb_OutVacuumNum.Text);

                    global.systemParameter.WorkPos_IY = Convert.ToSingle(Tb_PCBWidth.Text);
                    global.systemParameter.PcbClampPos_IY = Convert.ToSingle(Tb_PCBWidth.Text) - Convert.ToSingle(Tb_LeanAgainstDst.Text);
                    //global.systemParameter.HomeOffset_IY = Convert.ToSingle(Tbx_HomeOffset_IY.Text);

                    if (global.systemParameter.iAxisOY != -1)
                    {
                        global.systemParameter.WorkPos_OY = Convert.ToSingle(Tb_OutPCBWidth.Text);
                        global.systemParameter.PcbClampPos_OY = Convert.ToSingle(Tb_OutPCBWidth.Text) - Convert.ToSingle(Tb_LeanAgainstDst.Text);
                        //global.systemParameter.HomeOffset_OY = Convert.ToSingle(Tbx_HomeOffset_OY.Text);
                    }

                    global.systemParameter.clampPosTranCJ = float.Parse(Tb_TransCJClampPos.Text);
                    global.systemParameter.loosenPosTranCJ = float.Parse(Tb_TransCJLoosenPos.Text);

                    //global.systemParameter.TransportLength_OX = Convert.ToSingle(Tbx_TransportLength_OX.Text);
                    //global.systemParameter.TransportInterval_OX = Convert.ToSingle(Tbx_TransportInterval_OX.Text);
                    //global.systemParameter.TransportSpeed_OX = Convert.ToSingle(Tbx_TransportSpeed_OX.Text);
                }
                else
                {
                    if (Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text) > global.systemParameter.LeftCoverSafePos)
                    {
                        string msg = Lang.T("第一台板置料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    if (Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text) > global.systemParameter.LeftCoverSafePos)
                    {
                        string msg = Lang.T("第一台板取料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }

                    if (global.RPlat != null)
                    {
                        if (Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text) > global.systemParameter.RightCoverSafePos)
                        {
                            string msg = Lang.T("第二台板置料位置台板Y轴坐标设置有误，请确认。");
                            Common.Common.ShowMessageBox(msg);
                            return;
                        }
                        if (Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text) > global.systemParameter.RightCoverSafePos)
                        {
                            string msg = Lang.T("第二台板取料位置台板Y轴坐标设置有误，请确认。");
                            Common.Common.ShowMessageBox(msg);
                            return;
                        }
                    }
                    global.systemParameter.PcbSpeed = Convert.ToSingle(Tb_PcbSpeed.Text);
                    global.systemParameter.SlowSpeed = Convert.ToSingle(Tb_SlowSpeed.Text);
                    global.systemParameter.DecTime = Convert.ToSingle(Tb_DecTime.Text);
                    global.systemParameter.SlowTime = Convert.ToSingle(Tb_SlowTime.Text);
                    global.systemParameter.PCBWidth = Convert.ToSingle(Tb_PCBWidth.Text);
                    global.systemParameter.OutPCBWidth = Convert.ToSingle(Tb_OutPCBWidth.Text);
                    global.systemParameter.LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);
                    //移栽X 

                    global.systemParameter.TransportPos_MX = Convert.ToSingle(Tb_TransportPosMX.Text);
                    //global.systemParameter.PcbOutCompensate_MX = Convert.ToSingle(Tbx_PcbOutCompensate_MX.Text);

                    //移栽Y   待定
                    global.systemParameter.PcbPutPos_MY = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                    global.systemParameter.PcbTakePos_MY = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                    global.systemParameter.PcbPutPos2_MY = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
                    global.systemParameter.PcbTakePos2_MY = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                    global.systemParameter.WastePos_MY = Convert.ToSingle(Tb_FirstPlatWasteMaterial.Text);
                    global.systemParameter.TransportPos_MY = Convert.ToSingle(Tb_TransportPosMY.Text);


                    global.systemParameter.TransportPos_MZ = Convert.ToSingle(Tb_TransportPosMZ.Text);


                    //真空组数
                    global.systemParameter.InVacuumNum = Convert.ToInt32(tb_InVacuumNum.Text);
                    global.systemParameter.WasteNum = Convert.ToInt32(tb_WasteNum.Text);
                    global.systemParameter.OutVacuumNum = Convert.ToInt32(tb_OutVacuumNum.Text);

                    global.systemParameter.WorkPos_IY = Convert.ToSingle(Tb_PCBWidth.Text);
                    global.systemParameter.PcbClampPos_IY = Convert.ToSingle(Tb_PCBWidth.Text) - Convert.ToSingle(Tb_LeanAgainstDst.Text);
   

                    global.systemParameter.WorkPos_OY = Convert.ToSingle(Tb_OutPCBWidth.Text);
                    global.systemParameter.PcbClampPos_OY = Convert.ToSingle(Tb_OutPCBWidth.Text) - Convert.ToSingle(Tb_LeanAgainstDst.Text);
                }

                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("储存内定值成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK/*, MessageBoxOptions.DefaultDesktopOnly*/);
            }
            catch (Exception ex)
            {

                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("储存内定值失败，失败明细：") + ex.Message);
            }
            finally
            {
                EnabelButton(true);
            }

        }
        /// <summary>
        /// 旋转回零
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_MRGoHome_Click(object sender, RoutedEventArgs e)
        {
            bool ret = global.palletize.SwitchPalletizeOut(true, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载出料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                return;
            }
            ret = global.palletize.SwitchPalletizeIn(true, ref err);
            if (!ret)
            {
                string msg = Lang.T("移载入料气缸上升失败,异常信息：") + Common.Common.GetErrDescription(err);
                Common.Common.ShowMessageBox(msg);
                return;
            }
            //Z轴上升
            global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
            global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);
            global.palletize.RAxisSafeHome(ref err);
            MRun = false;
        }

        int OutputLeanAgainstStatus = 1;
        /// <summary>
        /// 出料靠板
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_OutPutLeanAgainst_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    if (OutputLeanAgainstStatus == 1)
                    {
                        OutputLeanAgainstStatus = 2;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_OutPutLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        });
                        global.palletize.DischargeLeanAgainst(true,ref err);
                    }
                    else
                    {
                        OutputLeanAgainstStatus = 1;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_OutPutLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                        global.palletize.DischargeLeanAgainst(false, ref err);
                    }

                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        bool SetIO(int IOindex, Button button)
        {
            SolidColorBrush brush = (SolidColorBrush)button.Background;
            Color color = (Color)ColorConverter.ConvertFromString(brush.ToString());

            uint value = 0;

            if (IOindex == -1)
            {
                button.Background = new SolidColorBrush(Colors.Red);
                Common.Common.ShowMessageBox(Lang.T("未配置IO信号，请检查"));
                return false;
            }
            global.motion.GetOutput(IOindex,ref value,ref err);

            if (value==1)
            {
                global.motion.SetOutput(IOindex, 0, ref err);
                button.Background = new SolidColorBrush(Colors.Gray);
            }
            else
            {
                global.motion.SetOutput(IOindex, 1, ref err);
                button.Background = new SolidColorBrush(Colors.Green);
            }

            //if (color != Colors.Gray)
            //{
            //    global.motion.SetOutput(IOindex, 0, ref err);
            //}
            //else
            //{
            //    global.motion.SetOutput(IOindex, 1, ref err);
            //}
            return true;
        }

        bool GetIO(int IOindex, Button button)
        {
            SolidColorBrush brush = (SolidColorBrush)button.Background;
            Color color = (Color)ColorConverter.ConvertFromString(brush.ToString());

            uint value = 0;

            if (IOindex == -1)
            {
                button.Background = new SolidColorBrush(Colors.Red);
                Common.Common.ShowMessageBox(Lang.T("未配置IO信号，请检查"));
                return false;
            }
            global.motion.GetInput(IOindex, ref value, ref err);

            if (value == 0)
            {
                button.Background = new SolidColorBrush(Colors.Gray);
            }
            else
            {
                button.Background = new SolidColorBrush(Colors.Green);
            }

           
            return true;
        }

        private void bt_UpstreamRequestSignalManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetIO(global.systemIO.Output.FeedAllowance.index, bt_UpstreamRequestSignalManualSwitch);
        }

        private void bt_DownstreamOutNotification1ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetIO(global.systemIO.Output.PushOut1.index, bt_DownstreamOutNotification1ManualSwitch);
        }

        private void bt_DownstreamPushNotification1ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetIO(global.systemIO.Output.PushIn1.index, bt_DownstreamPushNotification1ManualSwitch);
        }

        private void bt_AllowOutDownstream1ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void bt_DownstreamOutNotification2ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetIO(global.systemIO.Output.PushOut2.index, bt_DownstreamOutNotification2ManualSwitch);
        }

        private void bt_DownstreamPushNotification2ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetIO(global.systemIO.Output.PushIn1.index, bt_DownstreamPushNotification2ManualSwitch);
        }

        private void bt_AllowOutDownstream2ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private void Btn_Test_Click(object sender, RoutedEventArgs e)
        {

        }

        //bool IsEn = false;
        /// <summary>
        /// cpk界面初始化
        /// </summary>
        private void CpkData_Initialize()
        {
            //先清空cpk原始和结果数据
            //dataViewModel.CpkSource.Clear();
            //dataViewModel.CpkResult.Clear();

            //读取软件语言确定界面展示
            isEn = !Lang.IsDefaultChinese;

            //if (IsEn)
            //{
            //    for (int i = 0; i < EnColIndex.Length; i++)
            //    {
            //        CpkResult newCpk_Result = new CpkResult
            //        {
            //            Cpk_RProject = EnColIndex[i],
            //            Mark1_X = 0.0,
            //            Mark1_Y = 0.0,
            //            Mark2_X = 0.0,
            //            Mark2_Y = 0.0,
            //            X_Distance = 0.0,
            //            Y_Distance = 0.0
            //        };
            //        cpkResult.Add(newCpk_Result);
            //    }
            //}
            //else
            //{
            //    for (int i = 0; i < Zh_CnColIndex.Length; i++)
            //    {
            //        CpkResult newCpk_Result = new CpkResult
            //        {
            //            Cpk_RProject = Zh_CnColIndex[i],
            //            Mark1_X = 0.0,
            //            Mark1_Y = 0.0,
            //            Mark2_X = 0.0,
            //            Mark2_Y = 0.0,
            //            X_Distance = 0.0,
            //            Y_Distance = 0.0
            //        };
            //        cpkResult.Add(newCpk_Result);
            //    }
            //}
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!ReferenceEquals(e.OriginalSource, sender))
                return;

            TabControl tabControl = (TabControl)sender;
            if (tabControl.SelectedIndex == 1)
            {
                //if (DataG_Cpk_Result.Items.Count > 1)
                //{
                //    cpkResult.Clear();
                //}
                CpkData_Initialize();
                Rb_CPK_Left_Checked(null, null);
            }
            if (CarrVisionCheck != null)
            {
                if (CarrVisionCheck.IsSelected &&!cameraShow)
                {
                    global.cameraThree.ExposureTime = global.leftParameter.LightFunctionCarr;

                     ShowCarmer();
                    cameraShow = true;
                   // RefreshChkDataGrid();
                }
                else if(!CarrVisionCheck.IsSelected)
                {
                    cameraPage?.EnvironmentLights(false);
                    cameraPage?.CameraSwitch(false);
                    cameraShow = false;
                }
            }
        }

        private static string LocalizeDefaultCpkText(string saved, string fallback, string defaultZhKey)
        {
            string val = string.IsNullOrEmpty(saved) ? fallback : saved;
            if (string.IsNullOrWhiteSpace(val) || string.Equals(val.Trim(), defaultZhKey, StringComparison.Ordinal))
                return Lang.T(defaultZhKey);
            return val;
        }

        private void Rb_CPK_Left_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TabFlow.SelectedIndex == 1)
                {
                    tx_MeasureCount.Text = string.IsNullOrEmpty(global.systemParameter.RMeasureCount)
                        ? dataViewModel.cpkParam.MeasureCount
                        : global.systemParameter.RMeasureCount;

                    tx_Precision.Text = string.IsNullOrEmpty(global.systemParameter.RPrecision)
                        ? dataViewModel.cpkParam.Precision
                        : global.systemParameter.RPrecision;

                    tx_CompanyName.Text = LocalizeDefaultCpkText(global.systemParameter.CompanyName, dataViewModel.cpkParam.CompanyName, "东莞市智茂自动化设备有限公司");

                    tx_CpkAssessmentCriteria.Text = string.IsNullOrEmpty(global.systemParameter.RCpkAssessmentCriteria)
                        ? dataViewModel.cpkParam.CpkAssessmentCriteria
                        : global.systemParameter.RCpkAssessmentCriteria;

                    tx_GrabImageCount.Text = string.IsNullOrEmpty(global.systemParameter.RGrabImageCount)
                        ? dataViewModel.cpkParam.GrabImageCount
                        : global.systemParameter.RGrabImageCount;

                    CCD_Timer.Text = string.IsNullOrEmpty(global.systemParameter.RCCD_Timer)
                        ? dataViewModel.cpkParam.CCD_Timer
                        : global.systemParameter.RCCD_Timer;

                    tx_Character.Text = LocalizeDefaultCpkText(global.systemParameter.Character, dataViewModel.cpkParam.Character, "对位两点轴间距");

                    tx_IndustryTitle.Text = LocalizeDefaultCpkText(global.systemParameter.IndustryTitle, dataViewModel.cpkParam.IndustryTitle, "生产部门");

                    tx_ApprovingAuthority.Text = string.IsNullOrEmpty(global.systemParameter.ApprovingAuthority)
                        ? dataViewModel.cpkParam.ApprovingAuthority
                        : global.systemParameter.ApprovingAuthority;

                    tx_MeasurementPersonnel.Text = string.IsNullOrEmpty(global.systemParameter.MeasurementPersonnel)
                        ? dataViewModel.cpkParam.MeasurementPersonnel
                        : global.systemParameter.MeasurementPersonnel;

                    currPlat = 2;

                    //tx_MeasureCount.Text = global.systemParameter.RMeasureCount;
                    //tx_Precision.Text = global.systemParameter.RPrecision;
                    //tx_CompanyName.Text = global.systemParameter.CompanyName;
                    //tx_CpkAssessmentCriteria.Text = global.systemParameter.RCpkAssessmentCriteria;
                    //tx_GrabImageCount.Text = global.systemParameter.RGrabImageCount;
                    //CCD_Timer.Text = global.systemParameter.RCCD_Timer;
                    //tx_Character.Text = global.systemParameter.Character;
                    //tx_IndustryTitle.Text = global.systemParameter.IndustryTitle;
                    //tx_ApprovingAuthority.Text = global.systemParameter.ApprovingAuthority;
                    //tx_MeasurementPersonnel.Text = global.systemParameter.MeasurementPersonnel;
                }
            }
            catch (Exception)
            {

            }


        }

        private void Rb_CPK_Left_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TabFlow.SelectedIndex == 1)
                {
                    tx_MeasureCount.Text = string.IsNullOrEmpty(global.systemParameter.LMeasureCount)
                        ? dataViewModel.cpkParam.MeasureCount
                        : global.systemParameter.LMeasureCount;

                    tx_Precision.Text = string.IsNullOrEmpty(global.systemParameter.LPrecision)
                        ? dataViewModel.cpkParam.Precision
                        : global.systemParameter.LPrecision;

                    tx_CompanyName.Text = LocalizeDefaultCpkText(global.systemParameter.CompanyName, dataViewModel.cpkParam.CompanyName, "东莞市智茂自动化设备有限公司");

                    tx_CpkAssessmentCriteria.Text = string.IsNullOrEmpty(global.systemParameter.LCpkAssessmentCriteria)
                        ? dataViewModel.cpkParam.CpkAssessmentCriteria
                        : global.systemParameter.LCpkAssessmentCriteria;

                    tx_GrabImageCount.Text = string.IsNullOrEmpty(global.systemParameter.LGrabImageCount)
                        ? dataViewModel.cpkParam.GrabImageCount
                        : global.systemParameter.LGrabImageCount;

                    CCD_Timer.Text = string.IsNullOrEmpty(global.systemParameter.LCCD_Timer)
                        ? dataViewModel.cpkParam.CCD_Timer
                        : global.systemParameter.LCCD_Timer;

                    tx_Character.Text = LocalizeDefaultCpkText(global.systemParameter.Character, dataViewModel.cpkParam.Character, "对位两点轴间距");

                    tx_IndustryTitle.Text = LocalizeDefaultCpkText(global.systemParameter.IndustryTitle, dataViewModel.cpkParam.IndustryTitle, "生产部门");

                    tx_ApprovingAuthority.Text = string.IsNullOrEmpty(global.systemParameter.ApprovingAuthority)
                        ? dataViewModel.cpkParam.ApprovingAuthority
                        : global.systemParameter.ApprovingAuthority;

                    tx_MeasurementPersonnel.Text = string.IsNullOrEmpty(global.systemParameter.MeasurementPersonnel)
                        ? dataViewModel.cpkParam.MeasurementPersonnel
                        : global.systemParameter.MeasurementPersonnel;

                    currPlat = 1;
                    //tx_MeasureCount.Text = global.systemParameter.LMeasureCount;
                    //tx_Precision.Text = global.systemParameter.LPrecision;
                    //tx_CompanyName.Text = global.systemParameter.CompanyName;
                    //tx_CpkAssessmentCriteria.Text = global.systemParameter.LCpkAssessmentCriteria;
                    //tx_GrabImageCount.Text = global.systemParameter.LGrabImageCount;
                    //CCD_Timer.Text = global.systemParameter.LCCD_Timer;
                    //tx_Character.Text = global.systemParameter.Character;
                    //tx_IndustryTitle.Text = global.systemParameter.IndustryTitle;
                    //tx_ApprovingAuthority.Text = global.systemParameter.ApprovingAuthority;
                    //tx_MeasurementPersonnel.Text = global.systemParameter.MeasurementPersonnel;
                }
            }
            catch (Exception)
            {

            }

        }

        //bool isRunning = false;
        private async void bt_CpkTest_Click(object sender, RoutedEventArgs e)
        {
       
            this.IsEnabled = false;

            if (rb_CPK_Left.IsChecked == true)
            {
                currPlat = 1;
            }
            else
            {
                currPlat = 2;
            }
            dataViewModel.CpkResult.Clear();
            dataViewModel.CpkSource.Clear();

            
            await ExecuteCPKTestasync();
        }

        private async Task ExecuteCPKTestasync() {
            await Cpk_Thread();
            this.IsEnabled = true;
        }

        private async Task Cpk_Thread()
        {
            bool ret = false;
            string msg;
            Common.Common.EnvironmentLights(global.LPlat.PlatName, true);
            if (global.IsDoubleSpindles)
            {
                Common.Common.EnvironmentLights(global.RPlat.PlatName, true);
            }
            //锯片机盖板不在平台上 所以回零的时候要先下压盖板
            if (global.systemParameter.CoverPlate)
            {
                ret = global.LPlat.CoverCloseTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台盖板关闭异常，异常信息:");

                }
                if (global.RPlat != null)
                {
                    ret = global.RPlat.CoverCloseTask(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("右平台盖板关闭异常，异常信息:");

                    }
                }
                //等待
                ret = global.LPlat.WaitCoverCloseTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("等待左平台盖板下降到位异常，异常信息:");

                }

                ret = global.LPlat.CoverDownTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台盖板下降异常，异常信息:");

                }
                if (global.RPlat != null)
                {
                    ret = global.RPlat.WaitCoverCloseTask(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("等待右平台盖板关闭到位异常，异常信息:");

                    }
                    ret = global.RPlat.CoverDown(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("右平台盖板下降异常，异常信息:");

                    }
                }

                ret = global.LPlat.WaitCoverDownTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台等待盖板下降到位异常，异常信息:");

                }
            }

            if (isEn)
            {
                ColIndex = dataViewModel.cpkParam.CPK ? dataViewModel.EnColIndexCPK : dataViewModel.EnColIndexCMK;
            }
            else
            {
                ColIndex = dataViewModel.cpkParam.CPK ? dataViewModel.Zh_CnColIndexCPK : dataViewModel.Zh_CnColIndexCMK;
            }

            CCD_Timer1 = dataViewModel.cpkParam.CCD_Timer;
            GrabImageCount = dataViewModel.cpkParam.GrabImageCount;
            MeasureCount = dataViewModel.cpkParam.MeasureCount;
            Precision = dataViewModel.cpkParam.Precision;
            index = dataViewModel.cpkParam.CPK ? 0 : 1;

            if (string.IsNullOrEmpty(CCD_Timer1)|| string.IsNullOrEmpty(GrabImageCount) || string.IsNullOrEmpty(MeasureCount) || string.IsNullOrEmpty(Precision))
            {
                MessageBox.Show(Lang.T("参数填写为空，请检查"));
                return;
            }

            bool cpkResult = await Task.Run(() => { return CPKTreadFun(); });

            if (cpkResult)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    for (int i = 0; i < listSource1.Count; i++)
                    {
                        dataViewModel.CpkSource.Add(listSource1[i]);
                    }
                    for (int i = 0; i < listSource2.Count; i++)
                    {
                        dataViewModel.CpkSource.Add(listSource2[i]);
                    }

                    for (int i = 0; i < listResult.Count; i++)
                    {
                        dataViewModel.CpkResult.Add(listResult[i]);
                    }
                    openExcelReport.Visibility = Visibility.Visible;
                });
            }
        }

        private void ResetPlaceMaterialFormDataNo(ref List<PlaceMaterialFormData> list)
        {
            int index = 1;
            foreach (PlaceMaterialFormData item in list)
            {
                item.Index = index.ToString();
                index++;
            }
        }
        private void ResetDischargingFormDataNo(ref List<DischargingFormData> list)
        {
            int index = 1;
            foreach (DischargingFormData item in list)
            {
                item.Index = index.ToString();
                index++;
            }
        }

        private void Btn_BatchDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DeletePopup.IsOpen)
            {
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                DeletePopup.HorizontalOffset = border1.ActualWidth + point.X;
                DeletePopup.VerticalOffset = GetMaterialPopupGrid1.Height + point.Y;
                DeletePopup.IsOpen = false;
            }
            else
            {
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                DeletePopup.HorizontalOffset = border1.ActualWidth + point.X;
                DeletePopup.VerticalOffset = GetMaterialPopupGrid1.Height + point.Y;
                DeletePopup.IsOpen = true;
            }
        }

        private void Btn_BatchDeleteOk_Click(object sender, RoutedEventArgs e)
        {
            int startNo = 0, endNo = 0;
            if (!int.TryParse(Tb_BatchDelStart.Text, out startNo) || startNo < 1)
            {
                MessageBox.Show(Lang.T("批量删除起始点错误"));
                return;
            }
            if (!int.TryParse(Tb_BatchDelEnd.Text, out endNo) || endNo < 1)
            {
                MessageBox.Show(Lang.T("批量删除结束点错误"));
                return;
            }
            if (startNo > endNo)
            {
                MessageBox.Show(Lang.T("批量删除结束点错误"));
                return;
            }
            for (int i = endNo - 1; i >= startNo - 1; i--)
            {
                if (PlaceMaterial.IsSelected && placeMaterialFormDatas.Count > i)
                {
                    // 置料位置设定
                    placeMaterialFormDatas.RemoveAt(i);
                }
                else if (TakeMaterial.IsSelected && getMaterialFormDatas.Count > i)
                {
                    // 取料位置设定
                    getMaterialFormDatas.RemoveAt(i);
                }
                else if (PutMaterial.IsSelected)
                {
                    // 出料位置设定
                    if (OKAreaTabItem.IsSelected && OKMaterialFormDatas.Count > i)
                    {
                        // OK页
                        OKMaterialFormDatas.RemoveAt(i);
                    }
                    else if (NGAreaTabItem.IsSelected && NGMaterialFormDatas.Count > i)
                    {
                        // NG页
                        NGMaterialFormDatas.RemoveAt(i);
                    }
                }
            }
            if (PlaceMaterial.IsSelected)
            {
                ResetPlaceMaterialFormDataNo(ref placeMaterialFormDatas);
            }
            else if (TakeMaterial.IsSelected)
            {
                ResetPlaceMaterialFormDataNo(ref getMaterialFormDatas);
            }
            else if (PutMaterial.IsSelected)
            {
                if (NGAreaTabItem.IsSelected)
                {
                    ResetDischargingFormDataNo(ref NGMaterialFormDatas);
                }
                else
                {
                    ResetDischargingFormDataNo(ref OKMaterialFormDatas);
                }
            }
            DeletePopup.IsOpen = false;
            RefreshCurPageDataGrid();
        }

        private void Btn_BatchDeleteCancel_Click(object sender, RoutedEventArgs e)
        {
            DeletePopup.IsOpen = false;
            RefreshCurPageDataGrid();
        }

        /// <summary>
        /// 出料位置设定->阵列复制->取消
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_DischargeMaterialPopupCancel_Click(object sender, RoutedEventArgs e)
        {
            DischargeMaterialPopup2.IsOpen = false;
            RefreshCurPageDataGrid();
        }

        /// <summary>
        /// 取料位置设定->单边复制->取消
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_GetMaterial2Cancel_Click(object sender, RoutedEventArgs e)
        {
            GetMaterialPopup2.IsOpen = false;
            RefreshCurPageDataGrid();
        }

        /// <summary>
        /// 出料位置设定->OK/NG->阵列复制
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_DischargeMaterialPopupConfirm_Click(object sender, RoutedEventArgs e)
        {
            int row = 0, col = 0;
            double spaceX = 0d, spaceY = 0d;
            if (!int.TryParse(Txb_DischargeMaterialCol.Text, out col))
            {
                MessageBox.Show(Lang.T("阵列复制[列]为非法数字"));
                return;
            }
            if (!int.TryParse(Txb_DischargeMaterialRow.Text, out row))
            {
                MessageBox.Show(Lang.T("阵列复制[行]为非法数字"));
                return;
            }
            if (!double.TryParse(Txb_DischargeMaterialSpaceX.Text, out spaceX))
            {
                MessageBox.Show(Lang.T("阵列复制[X偏移]为非法数字"));
                return;
            }
            if (!double.TryParse(Txb_DischargeMaterialSpaceY.Text, out spaceY))
            {
                MessageBox.Show(Lang.T("阵列复制[Y偏移]为非法数字"));
                return;
            }
            ArrayDischargeMaterialData(row, col, spaceX, spaceY);
            RefreshCurPageDataGrid();
        }

        /// <summary>
        /// 入料位置设定->阵列复制
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_GetMaterialCopyConfirm_Click(object sender, RoutedEventArgs e)
        {
            int row = 0, col = 0;
            double spaceX = 0d, spaceY = 0d;
            if (!int.TryParse(Txb_GetMaterialCopyCol.Text, out col))
            {
                MessageBox.Show(Lang.T("阵列复制[列]为非法数字"));
                return;
            }
            if (!int.TryParse(Txb_GetMaterialCopyRow.Text, out row))
            {
                MessageBox.Show(Lang.T("阵列复制[行]为非法数字"));
                return;
            }
            if (!double.TryParse(Txb_GetMaterialCopySpaceX.Text, out spaceX))
            {
                MessageBox.Show(Lang.T("阵列复制[X偏移]为非法数字"));
                return;
            }
            if (!double.TryParse(Txb_GetMaterialCopySpaceY.Text, out spaceY))
            {
                MessageBox.Show(Lang.T("阵列复制[Y偏移]为非法数字"));
                return;
            }

            ArrayGetMaterialData(row, col, spaceX, spaceY);
            RefreshCurPageDataGrid();
        }

        /// <summary>
        /// 阵列入料位置数据
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="spaceX"></param>
        /// <param name="spaceY"></param>
        private void ArrayGetMaterialData(int row, int col, double spaceX, double spaceY)
        {
            if (GetMaterialDataGrid.SelectedIndex == -1) GetMaterialDataGrid.SelectedIndex = GetMaterialDataGrid.Items.Count - 1;
            PlaceMaterialFormData data = getMaterialFormDatas[GetMaterialDataGrid.SelectedIndex];

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if (i == 0 && j == 0) continue;
                    PlaceMaterialFormData tmp = new PlaceMaterialFormData
                    {
                        Index = (getMaterialFormDatas.Count + 1).ToString(),
                        X1 = (double.Parse(data.X1) + j * spaceX).ToString("F3"),
                        X2 = (double.Parse(data.X2) + j * spaceX).ToString("F3"),
                        Y1 = (double.Parse(data.Y1) + i * spaceY).ToString("F3"),
                        Y2 = (double.Parse(data.Y2) + i * spaceY).ToString("F3"),
                        Z1 = data.Z1,
                        Z2 = data.Z2,
                        θ1 = data.θ1,
                        θ2 = data.θ2,
                    };
                    getMaterialFormDatas.Add(tmp);
                }
            }
        }

        /// <summary>
        /// 阵列出料位置设定->OK/NG
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="spaceX"></param>
        /// <param name="spaceY"></param>
        private void ArrayDischargeMaterialData(int row, int col, double spaceX, double spaceY)
        {
            int index = 0;
            DischargingFormData curData = null;
            if (OKNGTabControl.SelectedIndex == 0)
            {
                if (OKGetMaterialDataGrid.SelectedIndex == -1) OKGetMaterialDataGrid.SelectedIndex = OKGetMaterialDataGrid.Items.Count - 1;
                curData = OKMaterialFormDatas[OKGetMaterialDataGrid.SelectedIndex];
                index = OKMaterialFormDatas.Count;
            }
            else
            {
                if (NGGetMaterialDataGrid.SelectedIndex == -1) NGGetMaterialDataGrid.SelectedIndex = NGGetMaterialDataGrid.Items.Count - 1;
                curData = NGMaterialFormDatas[NGGetMaterialDataGrid.SelectedIndex];
                index = NGMaterialFormDatas.Count;
            }
            // 阵列列表
            List<DischargingFormData> arrayList = new List<DischargingFormData>();
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++, index++)
                {
                    if (i == 0 && j == 0) continue;
                    DischargingFormData tmp = new DischargingFormData
                    {
                        Index = index.ToString(),
                        X = (double.Parse(curData.X) + j * spaceX).ToString("F3"),
                        Y = (double.Parse(curData.Y) + i * spaceY).ToString("F3"),
                        Vacuum = curData.Vacuum,
                        Z = curData.Z,
                        θ = curData.θ
                    };
                    arrayList.Add(tmp);
                }
            }
            // 添加到对应列表中
            if (OKNGTabControl.SelectedIndex == 0)
            {
                OKMaterialFormDatas.AddRange(arrayList);
            }
            else
            {
                NGMaterialFormDatas.AddRange(arrayList);
            }
        }

        private void Tb_Start_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void Tb_End_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        #region 真空检知->真空点击处理

        private void Btn_vacuum1_Click(object sender, RoutedEventArgs e)
        {
            bool state = SwitchVacuumSignal(global.systemIO.Output.TakePcbOpen1.index, global.systemIO.Output.TakePcbClose1.index);
            Btn_vacuum1.Background = new SolidColorBrush(state ? vacuumOpenClr : vacuumCloseClr);
        }

        private void Btn_vacuum2_Click(object sender, RoutedEventArgs e)
        {
            bool state = SwitchVacuumSignal(global.systemIO.Output.TakePcbOpen2.index, global.systemIO.Output.TakePcbClose2.index);
            Btn_vacuum2.Background = new SolidColorBrush(state ? vacuumOpenClr : vacuumCloseClr);
        }

        private void Btn_vacuum3_Click(object sender, RoutedEventArgs e)
        {
            bool state = SwitchVacuumSignal(global.systemIO.Output.TakePcbOpen3.index, global.systemIO.Output.TakePcbClose3.index);
            Btn_vacuum3.Background = new SolidColorBrush(state ? vacuumOpenClr : vacuumCloseClr);
        }

        private void Btn_vacuum4_Click(object sender, RoutedEventArgs e)
        {
            bool state = SwitchVacuumSignal(global.systemIO.Output.TakePcbOpen4.index, global.systemIO.Output.TakePcbClose4.index);
            Btn_vacuum4.Background = new SolidColorBrush(state ? vacuumOpenClr : vacuumCloseClr);
        }

        private void Btn_vacuum5_Click(object sender, RoutedEventArgs e)
        {
            bool state = SwitchVacuumSignal(global.systemIO.Output.TakePcbOpen5.index, global.systemIO.Output.TakePcbClose5.index);
            Btn_vacuum4.Background = new SolidColorBrush(state ? vacuumOpenClr : vacuumCloseClr);
        }

        private void Btn_vacuum6_Click(object sender, RoutedEventArgs e)
        {
            bool state = SwitchVacuumSignal(global.systemIO.Output.TakePcbOpen6.index, global.systemIO.Output.TakePcbClose6.index);
            Btn_vacuum4.Background = new SolidColorBrush(state ? vacuumOpenClr : vacuumCloseClr);
        }

        private void Btn_vacuum7_Click(object sender, RoutedEventArgs e)
        {
            bool state = SwitchVacuumSignal(global.systemIO.Output.TakePcbOpen7.index, global.systemIO.Output.TakePcbClose7.index);
            Btn_vacuum4.Background = new SolidColorBrush(state ? vacuumOpenClr : vacuumCloseClr);
        }

        private bool SwitchVacuumSignal(int openOutput, int closeOutput)
        {
            int err = 0;
            uint level = 0;
            global.motion.GetOutput(openOutput, ref level, ref err);
            global.motion.SetOutput(openOutput, (uint)(level == 0 ? 1 : 0), ref err);
            // level为1,即由开到关
            if (level == 1)
            {
                global.motion.SetOutput(closeOutput, 1, ref err);
                Thread.Sleep(global.systemParameter.PcbOutVacuumCloseTime * 100);
                global.motion.SetOutput(closeOutput, 0, ref err);
            }
            // level为1,即由开到关,所以当前状态是关
            return level == 1 ? false : true;
        }

        /// <summary>
        /// 预设值,固定的,不可改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_Default_Checked(object sender, RoutedEventArgs e)
        {
            Button[] btnArray = { Btn_vacuum1, Btn_vacuum2, Btn_vacuum3, Btn_vacuum4, Btn_vacuum5, Btn_vacuum6, Btn_vacuum7 };
            CheckBox[] ckbArray = { Cb_vacuum1, Cb_vacuum2, Cb_vacuum3, Cb_vacuum4, Cb_vacuum5, Cb_vacuum6, Cb_vacuum7 };

            for (int i = 0; i < btnArray.Length; i++)
            {
                bool isUsed = i < global.leftParameter.OutVacuumNum;
                btnArray[i].IsEnabled = isUsed;//i < global.systemParameter.VacuumGroupQty;
                ckbArray[i].IsChecked = isUsed;// i < global.systemParameter.VacuumGroupQty;
                ckbArray[i].IsEnabled = isUsed;// i < global.systemParameter.VacuumGroupQty;
            }
        }

        /// <summary>
        /// 自定义,是可以修改的
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_Custom_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_Custom.IsFocused)
            {
                RefreshCurVacuumData();
            }
        }

        /// <summary>
        /// 获取当前出料数据
        /// </summary>
        /// <returns></returns>
        private DischargingFormData GetCurrDischargingFormData()
        {
            DischargingFormData curData = null;
            if (OKNGTabControl.SelectedIndex == 0)
            {
                if (OKGetMaterialDataGrid.SelectedIndex == -1) OKGetMaterialDataGrid.SelectedIndex = OKGetMaterialDataGrid.Items.Count - 1;
                curData = OKMaterialFormDatas[OKGetMaterialDataGrid.SelectedIndex];
            }
            else
            {
                if (NGGetMaterialDataGrid.SelectedIndex == -1) NGGetMaterialDataGrid.SelectedIndex = NGGetMaterialDataGrid.Items.Count - 1;
                curData = NGMaterialFormDatas[NGGetMaterialDataGrid.SelectedIndex];
            }
            return curData;
        }

        /// <summary>
        /// 刷新真空数据
        /// </summary>
        private void RefreshCurVacuumData()
        {
            Button[] btnArray = { Btn_vacuum1, Btn_vacuum2, Btn_vacuum3, Btn_vacuum4, Btn_vacuum5, Btn_vacuum6, Btn_vacuum7 };
            CheckBox[] ckbArray = { Cb_vacuum1, Cb_vacuum2, Cb_vacuum3, Cb_vacuum4, Cb_vacuum5, Cb_vacuum6, Cb_vacuum7};

            DischargingFormData curData = GetCurrDischargingFormData();
            //if (OKNGTabControl.SelectedIndex == 0)
            //{
            //    if (OKGetMaterialDataGrid.SelectedIndex == -1) OKGetMaterialDataGrid.SelectedIndex = OKGetMaterialDataGrid.Items.Count - 1;
            //    curData = OKMaterialFormDatas[OKGetMaterialDataGrid.SelectedIndex];
            //}
            //else
            //{
            //    if (NGGetMaterialDataGrid.SelectedIndex == -1) NGGetMaterialDataGrid.SelectedIndex = NGGetMaterialDataGrid.Items.Count - 1;
            //    curData = NGMaterialFormDatas[NGGetMaterialDataGrid.SelectedIndex];
            //}

            string[] list;
            string defaultVal = Lang.T("预设值");
            if (string.IsNullOrEmpty(curData.Vacuum))
            {
                list = new string[0];
            }
            else if (defaultVal.Equals(curData.Vacuum))
            {
                list = new string[global.systemParameter.VacuumGroupQty];
                for (int i = 1; i <= global.systemParameter.VacuumGroupQty; i++)
                {
                    list[i - 1] = i.ToString();
                }
            }
            else
            {
                list = curData.Vacuum.Replace("，", ",").Split(',');
            }
            for (int i = 0; i < btnArray.Length; i++)
            {
                string item = (i + 1).ToString();
                bool isUsed = i < global.leftParameter.OutVacuumNum;
                btnArray[i].IsEnabled = isUsed;//list.Contains(item);
                ckbArray[i].IsChecked = list.Contains(item) && isUsed;
                ckbArray[i].IsEnabled = isUsed;//list.Contains(item);
                ckbArray[i].Foreground = isUsed ? Brushes.Black : Brushes.Red;
            }

            CoordChangePopup.IsOpen = false;
        }

        #endregion 真空检知->真空点击处理

        /// <summary>
        /// 入料真空组数->数据修改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tb_InVacuumNum_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!isLoaded) return;
            TextBox txb = sender as TextBox;
            string name = Lang.T("入料真空组数");
            // 入料真空组数可以为零
            if (!global.IsOnLine || !TextChangeJudge(txb, name, 0, global.systemParameter.VacuumGroupQty))
            {
                txb.Text = global.leftParameter.InVacuumNum.ToString();
            }
            return;
        }

        /// <summary>
        /// 出料真空组数->数据修改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tb_OutVacuumNum_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!isLoaded) return;
            TextBox txb = sender as TextBox;
            string name = Lang.T("出料真空组数");
            // 出料真空组数可以为零
            if (!global.IsOnLine || !TextChangeJudge(txb, name, 1, global.systemParameter.VacuumGroupQty))
            {
                txb.Text = global.leftParameter.InVacuumNum.ToString();
            }
            return;
        }

        /// <summary>
        /// 数据修改判断
        /// </summary>
        /// <param name="txb"></param>
        /// <param name="name"></param>
        /// <param name="lowVal"></param>
        /// <param name="upVal"></param>
        /// <returns></returns>
        private bool TextChangeJudge(TextBox txb, string name, int lowVal, int upVal)
        {
            int val = 0;
            if (!int.TryParse(txb.Text, out val))
            {
                MessageBox.Show($"{name}{Lang.T("输入数值无效")}");
                return false;
            }
            if (val < lowVal || val > upVal)
            {
                MessageBox.Show($"{name}{Lang.T("输入数值无效")}[{lowVal}-{upVal}]");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 出料位置设定->NG->鼠标双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NGGetMaterialDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            GetMaterialDataGridDoubleClick(NGGetMaterialDataGrid, DATAGRID_TYPE.DG_PUT_MATERIAL_NG, e.GetPosition(this));
            //int row = NGGetMaterialDataGrid.SelectedIndex;
            //if (row == -1) return;
            //DataGridCellInfo cellInfo = NGGetMaterialDataGrid.SelectedCells[0];
            //string selectedColumnName = cellInfo.Column.Header.ToString().Trim();

            //var formData = NGGetMaterialDataGrid.SelectedItem as DischargingFormData;
            //if (selectedColumnName == Application.Current.Resources["VACUUM"].ToString())
            //{
            //    // 真空列,没有打开显示
            //    if (!DischargeMaterialPopup1.IsOpen)
            //    {
            //        DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
            //        DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
            //        System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
            //        DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
            //        DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
            //        DischargeMaterialPopup1.IsOpen = true;
            //        Rb_Default.IsChecked = true;
            //    }
            //    RefreshCurVacuumData();
            //}
            //else if (selectedColumnName == "X")
            //{
            //    Tb_Coord.Text = formData.X;
            //    DisplayCoordInfo(e.GetPosition(this));
            //}
            //else if (selectedColumnName == "Y")
            //{
            //    Tb_Coord.Text = formData.Y;
            //    DisplayCoordInfo(e.GetPosition(this));
            //}
            //else if (selectedColumnName == "Z") 
            //{
            //    Tb_Coord.Text = formData.Z;
            //    DisplayCoordInfo(e.GetPosition(this));
            //}
            //else if (selectedColumnName == "θ")
            //{
            //    Tb_Coord.Text = formData.θ;
            //    DisplayCoordInfo(e.GetPosition(this));
            //}
        }

        /// <summary>
        /// 出料位置设定->OK->鼠标双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OKGetMaterialDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            GetMaterialDataGridDoubleClick(OKGetMaterialDataGrid, DATAGRID_TYPE.DG_PUT_MATERIAL_OK, e.GetPosition(this));
        }

        /// <summary>
        ///显示坐标信息窗口
        /// </summary>
        private void DisplayCoordInfo(Point pt)
        {
            System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);

            CoordChangePopup.HorizontalOffset = pt.X;
            CoordChangePopup.VerticalOffset = pt.Y + CoordChangePopupGrid.Height;
            CoordChangePopup.IsOpen = true;
            DischargeMaterialPopup1.IsOpen = false;
        }

        /// <summary>
        /// 获取物料双击处理
        /// </summary>
        private void GetMaterialDataGridDoubleClick(DataGrid dataGrid, DATAGRID_TYPE type, Point pos)
        {
            int row = dataGrid.SelectedIndex;
            if (row == -1) return;

            string selectedColumnName = dataGrid.CurrentCell.Column.Header.ToString().Trim();
            //   Console.WriteLine(selectedColumnName);
            dgSelectedColumn = selectedColumnName;
            selectDataGridType = type;//DATAGRID_TYPE.DG_PUT_MATERIAL_OK;
            var formData = dataGrid.SelectedItem as DischargingFormData;
            if (selectedColumnName == Lang.T("真空"))
            {
                // 真空列,没有打开,则显示
                if (!DischargeMaterialPopup1.IsOpen)
                {
                    DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                    DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                    System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                    DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
                    DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
                    UpdateVacuumDisplayState();
                    DischargeMaterialPopup1.IsOpen = true;

                    DischargingFormData curData = GetCurrDischargingFormData();
                    string defaultVal = Lang.T("预设值");
                    bool isDefault = defaultVal.Equals(curData.Vacuum);
                    Rb_Default.IsChecked = isDefault;
                    Rb_Custom.IsChecked = !isDefault;
                }
                RefreshCurVacuumData();
            }
            else if (selectedColumnName == "X")
            {
                Tb_Coord.Text = formData.X;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "Y")
            {
                Tb_Coord.Text = formData.Y;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "Z")
            {
                Tb_Coord.Text = formData.Z;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "θ")
            {
                Tb_Coord.Text = formData.θ;
                DisplayCoordInfo(pos);
            }
        }

        private void PlaceMaterialDataGridDoubleClick(DataGrid dataGrid, DATAGRID_TYPE type, Point pos)
        {
            int row = dataGrid.SelectedIndex;
            if (row == -1) return;

            string selectedColumnName = dataGrid.CurrentCell.Column.Header.ToString().Trim();
            //   Console.WriteLine(selectedColumnName);
            dgSelectedColumn = selectedColumnName;
            selectDataGridType = type;//DATAGRID_TYPE.DG_PUT_MATERIAL_OK;
            var formData = dataGrid.SelectedItem as PlaceMaterialFormData;
            if (selectedColumnName == Lang.T("真空"))
            {
                // 真空列,没有打开显示
                if (!DischargeMaterialPopup1.IsOpen)
                {
                    DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
                    DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
                    System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                    DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
                    DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
                    UpdateVacuumDisplayState();
                    DischargeMaterialPopup1.IsOpen = true;
                    Rb_Default.IsChecked = true;
                }
                RefreshCurVacuumData();
            }
            else if (selectedColumnName == "X1")
            {
                Tb_Coord.Text = formData.X1;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "Y1")
            {
                Tb_Coord.Text = formData.Y1;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "Z1")
            {
                Tb_Coord.Text = formData.Z1;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "θ1")
            {
                Tb_Coord.Text = formData.θ1;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "X2")
            {
                Tb_Coord.Text = formData.X2;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "Y2")
            {
                Tb_Coord.Text = formData.Y2;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "Z2")
            {
                Tb_Coord.Text = formData.Z2;
                DisplayCoordInfo(pos);
            }
            else if (selectedColumnName == "θ2")
            {
                Tb_Coord.Text = formData.θ2;
                DisplayCoordInfo(pos);
            }
        }

        /// <summary>
        /// 取料位置设定->鼠标双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GetMaterialDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            PlaceMaterialDataGridDoubleClick(GetMaterialDataGrid, DATAGRID_TYPE.DG_TAKE_MATERIAL, e.GetPosition(this));
        }

        /// <summary>
        /// 置料位置设定->鼠标双击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PlaceMaterialDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            PlaceMaterialDataGridDoubleClick(PlaceMaterialDataGrid, DATAGRID_TYPE.DG_PLACE_MATERIAL, e.GetPosition(this));
        }

        /// <summary>
        /// 坐标修改
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CoordChangeOk_Click(object sender, RoutedEventArgs e)
        {
            // 读取坐标数据
            double coordTmp = 0d;
            if (!double.TryParse(Tb_Coord.Text, out coordTmp))
            {
                MessageBox.Show(Lang.T("坐标数值有误"));
                return;
            }
            // 修改内存数据
            DataGrid dataGrid = GetCurrentDataGrid();
            if (dataGrid == null)
            {
                MessageBox.Show(Lang.T("界面已切换,数据保存无效"));
                CoordChangePopup.IsOpen = false;
                return;
            }
            int row = dataGrid.SelectedIndex;
            if (row == -1)
            {
                MessageBox.Show(Lang.T("请选择一行数据"));
                CoordChangePopup.IsOpen = false;
                return;
            }
            DataGridCellInfo cellInfo = dataGrid.SelectedCells[0];
            string selectedColumnName = dgSelectedColumn;// dataGrid.CurrentColumn.Header.ToString().Trim();

            if (selectDataGridType == DATAGRID_TYPE.DG_PUT_MATERIAL_OK ||
                selectDataGridType == DATAGRID_TYPE.DG_PUT_MATERIAL_NG)
            {
                var formData = dataGrid.SelectedItem as DischargingFormData;
                if (selectedColumnName == "X")
                {
                    formData.X = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "Y")
                {
                    formData.Y = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "Z")
                {
                    formData.Z = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "θ")
                {
                    formData.θ = coordTmp.ToString("F3");
                }
                else
                {
                    MessageBox.Show(Lang.T("请选择一行坐标列"));
                    CoordChangePopup.IsOpen = false;
                    return;
                }
                if (OKAreaTabItem.IsSelected)
                {
                    OKMaterialFormDatas[row] = formData;
                }
                else
                {
                    NGMaterialFormDatas[row] = formData;
                }
            }
            else
            {
                var formData = dataGrid.SelectedItem as PlaceMaterialFormData;
                if (selectedColumnName == "X1")
                {
                    formData.X1 = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "Y1")
                {
                    formData.Y1 = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "Z1")
                {
                    formData.Z1 = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "θ1")
                {
                    formData.θ1 = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "X2")
                {
                    formData.X2 = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "Y2")
                {
                    formData.Y2 = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "Z2")
                {
                    formData.Z2 = coordTmp.ToString("F3");
                }
                else if (selectedColumnName == "θ2")
                {
                    formData.θ2 = coordTmp.ToString("F3");
                }
                else
                {
                    MessageBox.Show(Lang.T("请选择一行坐标列"));
                    CoordChangePopup.IsOpen = false;
                    return;
                }
                if (TakeMaterial.IsSelected)
                {
                    getMaterialFormDatas[row] = formData;
                }
                else
                {
                    placeMaterialFormDatas[row] = formData;
                }
            }

            CoordChangePopup.IsOpen = false;
            RefreshCurPageDataGrid();
        }

        /// <summary>
        /// 坐标修改取消
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CoordChangeCancel_Click(object sender, RoutedEventArgs e)
        {
            CoordChangePopup.IsOpen = false;
            RefreshCurPageDataGrid();
        }

        /// <summary>
        /// 获取当前选中的DataGrid
        /// </summary>
        /// <returns></returns>
        private DataGrid GetCurrentDataGrid()
        {
            if (PlaceMaterial.IsSelected || selectDataGridType == DATAGRID_TYPE.DG_PLACE_MATERIAL) return PlaceMaterialDataGrid;
            if (TakeMaterial.IsSealed || selectDataGridType == DATAGRID_TYPE.DG_TAKE_MATERIAL) return GetMaterialDataGrid;
            if (PutMaterial.IsSealed)
            {
                if (OKAreaTabItem.IsSealed) return OKGetMaterialDataGrid;
                if (NGAreaTabItem.IsSealed) return NGGetMaterialDataGrid;
            }
            if (selectDataGridType == DATAGRID_TYPE.DG_PUT_MATERIAL_OK) return OKGetMaterialDataGrid;
            if (selectDataGridType == DATAGRID_TYPE.DG_PUT_MATERIAL_NG) return NGGetMaterialDataGrid;
            return null;
        }

        private void TransferTab_Selected(object sender, RoutedEventArgs e)
        {
            if (!(CoordChangePopup?.IsOpen ?? false)) return;
            CoordChangePopup.IsOpen = false;
            selectDataGridType = DATAGRID_TYPE.NONE;
            //if (TransferTab.SelectedIndex == 2)
            //{
            //    selectDataGridType = DATAGRID_TYPE.DG_PLACE_MATERIAL;
            //}
            //else if (TransferTab.SelectedIndex == 3)
            //{
            //    selectDataGridType = DATAGRID_TYPE.DG_TAKE_MATERIAL;
            //}
            //else if (TransferTab.SelectedIndex == 4)
            //{
            //    selectDataGridType = DATAGRID_TYPE.DG_PUT_MATERIAL_OK;
            //}
            //else {
            //    selectDataGridType = DATAGRID_TYPE.NONE;
            //}
        }

        private void OKNGTabControl_Selected(object sender, RoutedEventArgs e)
        {
            if (!(CoordChangePopup?.IsOpen ?? false)) return;
            CoordChangePopup.IsOpen = false;
            selectDataGridType = DATAGRID_TYPE.NONE;
            //if (OKNGTabControl.SelectedIndex == 0)
            //{
            //    selectDataGridType = DATAGRID_TYPE.DG_PUT_MATERIAL_OK;
            //}
            //else if (OKNGTabControl.SelectedIndex == 1)
            //{
            //    selectDataGridType = DATAGRID_TYPE.DG_PUT_MATERIAL_NG;
            //}
        }

        private void ApplyLinkOperationFunc()
        {
            // 是否需要操作 基板板宽
            if (CheckApplyLinkIsNeedOperation(APPLY_LINK_BASE_BOARD_WIDTH))
            {
                Btn_FeedTrackWidth.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            applyLinkOperation = 0;
        }

        /// <summary>
        /// 检查套用联动是否需要操作
        /// </summary>
        /// <param name="opera"></param>
        /// <returns></returns>
        private bool CheckApplyLinkIsNeedOperation(int opera)
        {
            return (applyLinkOperation & opera) > 0;
        }

        /// <summary>
        /// 更新真空界面状态
        /// </summary>
        private void UpdateVacuumDisplayState()
        {
            Button[] btnArray = { Btn_vacuum1, Btn_vacuum2, Btn_vacuum3, Btn_vacuum4, Btn_vacuum5, Btn_vacuum6, Btn_vacuum7 };
            CheckBox[] ckbArray = { Cb_vacuum1, Cb_vacuum2, Cb_vacuum3, Cb_vacuum4, Cb_vacuum5, Cb_vacuum6, Cb_vacuum7 };

            for (int i = 0; i < btnArray.Length; i++)
            {
                btnArray[i].IsEnabled = i < global.leftParameter.OutVacuumNum;
                ckbArray[i].IsEnabled = i < global.leftParameter.OutVacuumNum;
                ckbArray[i].Foreground = ckbArray[i].IsEnabled ? Brushes.Black : Brushes.Red;
            }
        }

        /// <summary>
        /// 入料顶板气缸
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FeedCyl_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            bool ret = true;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    uint val = 0;
                    // global.motion.GetInput(global.systemIO.Input.PCB_IN_Cylinder_Up_In.index, ref val, ref err);
                    //global.motion.GetInput(global.systemIO.Input.PCB_IN_Cylinder_Down.index, ref val, ref err);
                    ret = global.motion.GetOutput(global.systemIO.Output.PCB_IN_cylinder.index, ref val, ref err);
                    if(!ret)
                    {
                        MyLog.ErrLog(" ERR:" + err);
                        Common.Common.ShowMessageBox(Lang.T("获取顶升气缸输出状态失败,IO ") + global.systemIO.Output.PCB_IN_cylinder.index
                            + "  ERR码: " + err);
                        return;
                    }
                    if (val == 0)
                    {
                        ret = global.motion.SetOutput(global.systemIO.Output.PCB_IN_cylinder.index, 1, ref err);
                        if (!ret)
                        {
                            MyLog.ErrLog(" ERR:" + err);
                            Common.Common.ShowMessageBox(Lang.T("顶升气缸上升失败,IO ") + global.systemIO.Output.PCB_IN_cylinder.index
                                + "  ERR码: " + err);
                            return;
                        }
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        });
                    }
                    else
                    {
                       ret = global.motion.SetOutput(global.systemIO.Output.PCB_IN_cylinder.index, 0, ref err);
                        if (!ret)
                        {
                            MyLog.ErrLog(" ERR:" + err);
                            Common.Common.ShowMessageBox(Lang.T("顶升气缸下降失败,IO ") + global.systemIO.Output.PCB_IN_cylinder.index
                                + "  ERR码: " + err);
                            return;
                        }

                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                    }
                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

        /// <summary>
        /// 中转台位置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_TransportPos_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;

            TransferTab.SelectedIndex = 0;
            global.palletize.SysLRParam.TransportPos.MX.pos = Convert.ToSingle(Tb_TransportPosMX.Text);
            global.palletize.SysLRParam.TransportPos.MY.pos = Convert.ToSingle(Tb_TransportPosMY.Text);
            global.palletize.SysLRParam.TransportPos.MR.pos = Convert.ToSingle(Tb_TransportPosMR.Text);

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            //预留逻辑 移栽有 Y轴时启用
            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;

            global.posType = PosType.TransportPos;
            Btn_TransportPos.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_FeedPointPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FirstPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatMaterialPlacement.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatGetMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_SecondPlatWasteMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputMaterial.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_FeedTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_OutputTrackWidth.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_UpMZ.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            SetIndex = 1;
            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                ret = global.palletize.MoveToTransport(false, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到来料取料处异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();

        }

        private void Btn_OpenExcelReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 生成CSV文件的路径（桌面路径，方便查看）
                string csvFilePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{Lang.T("精度检验记录表")}-{DateTime.Now:yyyyMMdd-HHmmss}.csv");

                // 调用生成CSV的方法
                GenerateCPKCSV(csvFilePath);

            }
            catch (Exception ex)
            {
                MessageBox.Show(Lang.T("生成CSV文件失败")+ex.ToString());
            }
        }

        /// <summary>
        /// 生成CPK精度检验纪录表的CSV文件
        /// </summary>
        /// <param name="filePath">CSV文件保存路径</param>
        public void GenerateCPKCSV(string filePath)
        {
            string testPlat = dataViewModel.cpkParam.CPK_Left ? Lang.T("左") : Lang.T("右");
            string testMode = dataViewModel.cpkParam.CPK ? "CPK" : "CMK";

            string testType = "";
            if (dataViewModel.cpkParam.EntryFactory)
            {
                testType = Lang.T("入厂");
            }
            else if (dataViewModel.cpkParam.GeneralInvestigation)
            {
                testType = Lang.T("普查");
            }
            else
            {
                testType = Lang.T("维修");
            }
            // 使用UTF-8 with BOM编码，确保Excel打开中文不乱码
            using (StreamWriter sw = new StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                // 1. 写入表头部分
                sw.WriteLine($"{Lang.T("精度检验记录表")}");
                sw.WriteLine($"{Lang.T("公司名称")},{dataViewModel.cpkParam.CompanyName},{Lang.T("部门名称")},{dataViewModel.cpkParam.IndustryTitle}");
                sw.WriteLine($"{Lang.T("批准主管")},{dataViewModel.cpkParam.ApprovingAuthority},{Lang.T("测定人员")},{dataViewModel.cpkParam.MeasurementPersonnel}");
                sw.WriteLine($"{Lang.T("CPK评估标准")},{dataViewModel.cpkParam.CpkAssessmentCriteria},{Lang.T("特性")},{dataViewModel.cpkParam.Character}");
                sw.WriteLine($"{Lang.T("测量次数")},{dataViewModel.cpkParam.MeasureCount},{Lang.T("精度（mm）")}(mm),{dataViewModel.cpkParam.Precision},{Lang.T("取图次数")},{dataViewModel.cpkParam.GrabImageCount},{Lang.T("CCD对位稳定时间(ms)")},{dataViewModel.cpkParam.CCD_Timer}");
                sw.WriteLine($"{Lang.T("测量台板")},{testPlat},{Lang.T("测量方式")},{testMode},{Lang.T("测定类别")},{testType}");

                // 2. 写入测量数据表头及原始数据
                sw.WriteLine("ID,Mark IX,Mark IY,Mark 2X,Mark 2Y,XDistance,YDistance");

                for (int i = 0; i < dataViewModel.CpkSource.Count; i++)
                {
                    string line = dataViewModel.CpkSource[i].ID.ToString() + "," + dataViewModel.CpkSource[i].CurrentX.ToString() + "," + dataViewModel.CpkSource[i].CurrentY.ToString() + "," + dataViewModel.CpkSource[i].BaseX.ToString() + "," + dataViewModel.CpkSource[i].BaseY.ToString() + "," + dataViewModel.CpkSource[i].X_Distance.ToString() + "," + dataViewModel.CpkSource[i].Y_Distance.ToString();
                    sw.WriteLine(line);

                }

                // 空行分隔
                sw.WriteLine(",,,,,,");

                // 3. 写入测试结果数据
                sw.WriteLine("project,XDistance,YDistance,,");
                sw.WriteLine($"{ColIndex[0]},{dataViewModel.cpkParam.MeasureCount},{dataViewModel.cpkParam.MeasureCount},,,");
                sw.WriteLine($"{ColIndex[1]},{dataViewModel.cpkParam.Precision},{dataViewModel.cpkParam.Precision},,,");
                sw.WriteLine($"{ColIndex[2]},0,,,");
                sw.WriteLine($"{ColIndex[3]},-{dataViewModel.cpkParam.Precision},-{dataViewModel.cpkParam.Precision},,,");
                sw.WriteLine($"{ColIndex[4]},{dataViewModel.CpkResult[4].X_Distance},{dataViewModel.CpkResult[4].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[5]},{dataViewModel.CpkResult[5].X_Distance},{dataViewModel.CpkResult[5].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[6]},{dataViewModel.CpkResult[6].X_Distance},{dataViewModel.CpkResult[6].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[7]},{dataViewModel.CpkResult[7].X_Distance},{dataViewModel.CpkResult[7].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[8]},{dataViewModel.CpkResult[8].X_Distance},{dataViewModel.CpkResult[8].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[9]},{dataViewModel.CpkResult[9].X_Distance},{dataViewModel.CpkResult[9].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[10]},{dataViewModel.CpkResult[10].X_Distance},{dataViewModel.CpkResult[10].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[11]},{dataViewModel.CpkResult[11].X_Distance},{dataViewModel.CpkResult[11].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[12]},{dataViewModel.CpkResult[12].X_Distance},{dataViewModel.CpkResult[12].Y_Distance.ToString()},,,");
                sw.WriteLine($"{ColIndex[13]},{dataViewModel.CpkResult[13].X_Distance},{dataViewModel.CpkResult[13].Y_Distance.ToString()},,,");
            }
            MessageBox.Show($"Sucessed to generate the CSV file，Please View Data in {filePath}。");
        }
        public static float ViewWidth = (float)0.0;
        public static float ViewHeight = (float)0.0;
        public static bool MarkRun = true;
        //private int STEP = 0;
        //private int FSTEP = 0;
        private int MSINDEX = 0;

        public bool isEn = false; //软件语言

        public string[] ColIndex;

        public string CCD_Timer1 = "";

        public string GrabImageCount = "";

        public string MeasureCount = "";

        public string Precision = "";

        public int index = 0;

        public List<DataSource> listSource1 = new List<DataSource>();

        public List<DataSource> listSource2 = new List<DataSource>();

        public List<DataResult> listResult = new List<DataResult>();



        public bool CPKTreadFun()
        {
            int err = 0;
            string msg = "";

            double baseX1 = 0;
            double baseY1 = 0;
            double baseX2 = 0;
            double baseY2 = 0;

            List<float> listX_Distance = new List<float>();
            List<float> listY_Distance = new List<float>();
            listSource1.Clear();
            listSource2.Clear();
            listResult.Clear();

            float pos = 0;
            float cameraFocal = 0;
            int Xaxis = 0, Yaxis = 0, Zaxis = 0;
           
            global.LPlat.CurrPlatPos = PlatPos.SafePos;
            global.motion.WaitAxis(global.LPlat.DevParameter.AxisIndex, ref err);
            global.motion.WaitAxis(global.LCut.AxisX, ref err);
            global.motion.WaitAxis(global.LCut.AxisZ, ref err);
            global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
            //if (pos - global.systemParameter.SafeLocationY1 >= 10.1f)
  
                Xaxis = global.LCut.AxisX;
                Yaxis = global.LPlat.DevParameter.AxisIndex;
                Zaxis = global.LCut.AxisZ;
        
                global.LPlat.CurrPlatPos = PlatPos.Workpos;
                global.CurrPlat = global.LPlat;
                global.CurrCut = global.LCut;

                MainWindow.cameraPage.CameraChange(1);
                cameraFocal = global.leftParameter.CameraFocalDistance;
           
           
                if (currPlat == 2 && global.RPlat != null && !global.systemParameter.SinglePlatMode)
                {
                    global.RPlat.CurrPlatPos = PlatPos.SafePos;
                    global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref err);
                    global.motion.WaitAxis(global.RCut.AxisX, ref err);
                    global.motion.WaitAxis(global.RCut.AxisZ, ref err);

                    global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                    //if (pos - global.systemParameter.SafeLocationY2 >= 10.1f)
                    //{
                        Xaxis = global.RCut.AxisX;
                        Yaxis = global.RPlat.DevParameter.AxisIndex;
                        Zaxis = global.RCut.AxisZ;
                        global.RPlat.CurrPlatPos = PlatPos.Workpos;
                        global.CurrPlat = global.RPlat;
                        global.CurrCut = global.RCut;

                        MainWindow.cameraPage.CameraChange(2);
                        cameraFocal = global.rightParameter.CameraFocalDistance;
                    //}
                }
           
            

            bool ret = false;
            int MSINDEX = 0;
            //基准Mark点1和2
            float BaseMarkPointX1;
            float BaseMarkPointY1;
            float BaseMarkPointX2;
            float BaseMarkPointY2;
            if (currPlat == 1)
            {
                BaseMarkPointX1 = global.leftParameter.BaseMarkPoint1[MSINDEX].X;
                BaseMarkPointY1 = global.leftParameter.BaseMarkPoint1[MSINDEX].Y;
                BaseMarkPointX2 = global.leftParameter.BaseMarkPoint2[MSINDEX].X;
                BaseMarkPointY2 = global.leftParameter.BaseMarkPoint2[MSINDEX].Y;
            }
            else
            {
                BaseMarkPointX1 = global.rightParameter.BaseMarkPoint1[MSINDEX].X;
                BaseMarkPointY1 = global.rightParameter.BaseMarkPoint1[MSINDEX].Y;
                BaseMarkPointX2 = global.rightParameter.BaseMarkPoint2[MSINDEX].X;
                BaseMarkPointY2 = global.rightParameter.BaseMarkPoint2[MSINDEX].Y;
            }

            ret = global.CurrPlat.MoveToWork(ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

            int iMeasureCount = int.Parse(MeasureCount);

            System.Drawing.PointF CurMarkPoint1 = new System.Drawing.PointF() { X = 0, Y = 0 };
            System.Drawing.PointF CurMarkPoint2 = new System.Drawing.PointF() { X = 0, Y = 0 };

            for (int i = 0; i < iMeasureCount + 1; i++)  //两个Mark点各测设定次数加1次,其中第一次测试值是基准点
            {
                //移动到Mark 点位
                int[] axislist = { Xaxis, Yaxis };

                float[] poslist = new float[] { BaseMarkPointX1, BaseMarkPointY1 };
                ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //相机移动到焦点位

                ret = global.motion.Move(Zaxis, cameraFocal, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(Zaxis, cameraFocal, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                
                if (currPlat==1)
                {
                    ret = CheckMark(1,1, ref msg);
                    CurMarkPoint1 = global.leftParameter.CurMarkPoint1;
                }
                else
                {
                    ret = CheckMark(1,2, ref msg);
                    CurMarkPoint1 = global.rightParameter.CurMarkPoint1;
                }
                

                float dstX = 0;
                float dstY = 0;
                if (ret)
                {
                    if (i == 0)
                    {
                        baseX1 = Math.Round(CurMarkPoint1.X, 3);
                        baseY1 = Math.Round(CurMarkPoint1.Y, 3);
                    }
                    else
                    {
                        dstX = CurMarkPoint1.X - (float)baseX1;
                        dstY = CurMarkPoint1.Y - (float)baseY1;

                        listX_Distance.Add(dstX);
                        listY_Distance.Add(dstY);
                    }


                    if (i != 0)//第一个查找到的Mark点作为基准点
                    {
                        listSource1.Add(new DataSource
                        {
                            ID = $"Mark1_{i}",
                            CurrentX = Math.Round(CurMarkPoint1.X, 3),
                            CurrentY = Math.Round(CurMarkPoint1.Y, 3),
                            BaseX = baseX1,
                            BaseY = baseY1,

                            X_Distance = Math.Round(dstX, 3),
                            Y_Distance = Math.Round(dstY, 3)
                        });
                    }

                }

                //查找第二组mark 点

                poslist = new float[] { BaseMarkPointX2, BaseMarkPointY2 };
                ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                

                if (currPlat == 1)
                {
                    ret = CheckMark(1,2, ref msg);
                    CurMarkPoint2 = global.leftParameter.CurMarkPoint2;
                }
                else
                {
                    ret = CheckMark(2,2, ref msg);
                    CurMarkPoint2 = global.rightParameter.CurMarkPoint2;
                }
                
                if (!ret)
                {
                    goto ERR;
                }

                if (ret)
                {
                    if (i == 0)
                    {
                        baseX2 = Math.Round(CurMarkPoint2.X, 3);
                        baseY2 = Math.Round(CurMarkPoint2.Y, 3);
                    }
                    else
                    {
                        dstX = CurMarkPoint2.X - (float)baseX2;
                        dstY = CurMarkPoint2.Y - (float)baseY2;

                        listX_Distance.Add(dstX);
                        listY_Distance.Add(dstY);
                    }


                    if (i != 0)
                    {
                        listSource2.Add(new DataSource
                        {
                            ID = $"Mark2_{i}",
                            CurrentX = Math.Round(CurMarkPoint2.X, 3),
                            CurrentY = Math.Round(CurMarkPoint2.Y, 3),
                            BaseX = baseX2,
                            BaseY = baseY2,

                            X_Distance = Math.Round(dstX, 3),
                            Y_Distance = Math.Round(dstY, 3)
                        });
                    }
                }

                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    if (i / float.Parse(MeasureCount) * 100 <= 25)
                    {
                        dataViewModel.cpkParam.ProgressValue = 0;
                        dataViewModel.cpkParam.ProgressNum = $"0/100";
                    }
                    else if (i / float.Parse(MeasureCount) * 100 <= 50 && i / float.Parse(MeasureCount) * 100 > 25)
                    {
                        dataViewModel.cpkParam.ProgressValue = 25;
                        dataViewModel.cpkParam.ProgressNum = $"25/100";
                    }
                    else if (i / float.Parse(MeasureCount) * 100 <= 75 && i / float.Parse(MeasureCount) * 100 > 50)
                    {
                        dataViewModel.cpkParam.ProgressValue = 50;
                        dataViewModel.cpkParam.ProgressNum = $"50/100";
                    }
                    else if (i / float.Parse(MeasureCount) * 100 <100 && i / float.Parse(MeasureCount) * 100 > 75)
                    {
                        dataViewModel.cpkParam.ProgressValue = 75;
                        dataViewModel.cpkParam.ProgressNum = $"75/100";
                    }
                    else if (i / float.Parse(MeasureCount) * 100 >= 100)
                    {
                        dataViewModel.cpkParam.ProgressValue = 100;
                        dataViewModel.cpkParam.ProgressNum = $"100/100";
                    }
                }));

            }

            var cpkX = CpkPro.GetCpkFullData(index,listX_Distance.ToArray(), Convert.ToSingle(Precision), -Convert.ToSingle(Precision));
            var cpkY = CpkPro.GetCpkFullData(index,listY_Distance.ToArray(), Convert.ToSingle(Precision), -Convert.ToSingle(Precision));

            for (int i = 0; i < ColIndex.Length; i++)
            {
                // 添加数据
                listResult.Add(new DataResult
                {
                    Project = ColIndex[i],
                    X_Distance = cpkX[i],
                    Y_Distance = cpkY[i],
                });
            }

            return true;
        ERR:
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            if (string.IsNullOrEmpty(msg))
                msg = Lang.T("查找MARK点出现异常，异常消息：") + EnumTool.GetEnumDescription(e);

            Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);

            return false;
        }
        private bool CheckMark(int platIndex,int markIndex, ref string msg)
        {
            int ShotNum = 0;
        SHORT:
            Thread.Sleep(int.Parse(CCD_Timer1));
            System.Drawing.Bitmap ho_Image = null;
            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

            if (ho_Image == null)
            {
                msg = Lang.T("相机获取图像失败");
                ShotNum++;
                if (ShotNum > int.Parse(dataViewModel.cpkParam.GrabImageCount))
                {
                    return false;
                }
                goto SHORT;
            }

            ThreadParam threadParam = new ThreadParam();
            threadParam.CurMarkIndex = markIndex;
            threadParam.ho_Image = (System.Drawing.Bitmap)ho_Image.Clone();
            if (ho_Image != null)
            {
                ho_Image.Dispose();
            }
            if (platIndex==1)
            {
                if (markIndex == 1)
                {
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        threadParam.rectangleView.X = 0;
                        threadParam.rectangleView.Y = 0;
                        threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                        threadParam.rectangle = global.leftParameter.SearchRectangle1[0];
                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                    }));
                }
                else if (markIndex == 2)
                {
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        threadParam.rectangleView.X = 0;
                        threadParam.rectangleView.Y = 0;
                        threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                        threadParam.rectangle = global.leftParameter.SearchRectangle2[0];
                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                    }));

                }
            }
            else
            {
                if (markIndex == 1)
                {
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        threadParam.rectangleView.X = 0;
                        threadParam.rectangleView.Y = 0;
                        threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                        threadParam.rectangle = global.rightParameter.SearchRectangle1[0];
                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                    }));

                }

                else if (markIndex == 2)
                {
                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        threadParam.rectangleView.X = 0;
                        threadParam.rectangleView.Y = 0;
                        threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                        threadParam.rectangle = global.rightParameter.SearchRectangle2[0];
                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                    }));
                }
            }
            

            if (ho_Image != null)
            {
                ho_Image.Dispose();
            }
            Thread.Sleep(40);

            //bool ret = FindMark(global.CurrPlat.PlatName, MSINDEX, threadParam, ref CurMarkPoint);

            bool ret = Mark.MarkTool.FindMark(platIndex, MSINDEX, threadParam);
            if (!ret)
            {
                if (string.IsNullOrEmpty(msg))
                    msg = Lang.T("Mark1点寻找失败！");
                return false;
            }

            return true;
        }

        //public bool FindMark(int platindex, int MI, object ob, ref System.Drawing.PointF CurMarkPoint)
        //{
        //    int err = 0;
        //    System.Drawing.PointF MarkPoint = new System.Drawing.PointF(0, 0);

        //    System.Drawing.Bitmap ho_ImageMark = null;
        //    float curpos = 0;
        //    int nAxis = 0;
        //    ThreadParam threadParam = ob as ThreadParam;
        //    double minScore = 30;
        //    MyRect rect = new MyRect();
        //    Seprays.Vision.MarkSearchType type = Seprays.Vision.MarkSearchType.Template;
        //    int Template = 5;
        //    int MatchedFilter = 2;
        //    float radius = 0;

        //    MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
        //    {
        //        if (MainWindow.cameraPage.lineA.Visibility == Visibility.Visible)
        //            MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);

        //    }));

        //    float ResolutionX = global.systemParameter.ResolutionX;
        //    float ResolutionY = global.systemParameter.ResolutionY;
        //    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && platindex == 2)
        //    {
        //        ResolutionX = global.systemParameter.ResolutionX2;
        //        ResolutionY = global.systemParameter.ResolutionY2;
        //    }
        //    if (platindex == 1)
        //    {
        //        minScore = global.leftParameter.MinScore;
        //        type = (Seprays.Vision.MarkSearchType)((int)global.leftParameter.markType);
        //        Template = global.leftParameter.TemplateFiltering;
        //        MatchedFilter = global.leftParameter.MatchedFilter;

        //        switch (threadParam.CurMarkIndex)
        //        {
        //            case 1:
        //                if (global.leftParameter.ImageMark1[MI] == null)
        //                {
        //                    return false;
        //                }
        //                ho_ImageMark = (System.Drawing.Bitmap)global.leftParameter.ImageMark1[MI].Clone();
        //                rect = global.leftParameter.SearchRectangle1[MI];
        //                radius = global.leftParameter.CircleRadius1[MI];
        //                break;
        //            case 2:
        //                if (global.leftParameter.ImageMark2[MI] == null)
        //                {
        //                    return false;
        //                }
        //                ho_ImageMark = (System.Drawing.Bitmap)global.leftParameter.ImageMark2[MI].Clone();
        //                rect = global.leftParameter.SearchRectangle2[MI];
        //                radius = global.leftParameter.CircleRadius2[MI];
        //                break;
        //            case 3:
        //                if (global.leftParameter.FoolProofImageMark == null)
        //                {
        //                    return false;
        //                }
        //                ho_ImageMark = (System.Drawing.Bitmap)global.leftParameter.FoolProofImageMark.Clone();
        //                rect = global.leftParameter.SearchRectangle3;
        //                radius = global.leftParameter.CircleRadius3;
        //                break;
        //        }
        //    }
        //    else if (platindex == 2)
        //    {
        //        minScore = global.rightParameter.MinScore;
        //        type = (Seprays.Vision.MarkSearchType)((int)global.rightParameter.markType);
        //        Template = global.rightParameter.TemplateFiltering;
        //        MatchedFilter = global.rightParameter.MatchedFilter;

        //        switch (threadParam.CurMarkIndex)
        //        {
        //            case 1:
        //                if (global.rightParameter.ImageMark1[MI] == null)
        //                {
        //                    return false;
        //                }
        //                ho_ImageMark = (System.Drawing.Bitmap)global.rightParameter.ImageMark1[MI].Clone();
        //                rect = global.rightParameter.SearchRectangle1[MI];
        //                radius = global.rightParameter.CircleRadius1[MI];
        //                break;
        //            case 2:
        //                if (global.rightParameter.ImageMark2[MI] == null)
        //                {
        //                    return false;
        //                }
        //                ho_ImageMark = (System.Drawing.Bitmap)global.rightParameter.ImageMark2[MI].Clone();
        //                rect = global.rightParameter.SearchRectangle2[MI];
        //                radius = global.rightParameter.CircleRadius2[MI];
        //                break;
        //            case 3:
        //                if (global.rightParameter.FoolProofImageMark == null)
        //                {
        //                    return false;
        //                }
        //                ho_ImageMark = (System.Drawing.Bitmap)global.rightParameter.FoolProofImageMark.Clone();
        //                rect = global.rightParameter.SearchRectangle3;
        //                radius = global.rightParameter.CircleRadius3;
        //                break;
        //        }
        //    }

        //    //新的检测方式
        //    MarkParameter parameter = new MarkParameter();
        //    parameter.Image = (System.Drawing.Bitmap)threadParam.ho_Image.Clone();
        //    parameter.Mark = (System.Drawing.Bitmap)ho_ImageMark.Clone();
        //    parameter.ImgRect = threadParam.rectangleView;
        //    parameter.Rectangle = rect;
        //    parameter.radius = radius;
        //    parameter.type = type;//临时固定写法
        //    parameter.Template = Template;
        //    parameter.MachTemplate = MatchedFilter;
        //    //20260525
        //    bool rst = false;
        //    string msg = "";
        //    if (type == Seprays.Vision.MarkSearchType.FinfBoard)
        //    {
        //        PositionOnBoardResult restult = new PositionOnBoardResult();
        //        PositionOnBoard positionOnBoard = new PositionOnBoard();
        //        if (platindex == 1)
        //        {

        //            if (threadParam.CurMarkIndex == 1) restult = positionOnBoard.RunInspection(parameter.Image, global.leftParameter.postitionBoardMark1[MI]);
        //            else if (threadParam.CurMarkIndex == 2) restult = positionOnBoard.RunInspection(parameter.Image, global.leftParameter.postitionBoardMark2[MI]);
        //            MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
        //            {
        //                MainWindow.cameraPage.ShowMarkDoubleLine(restult.LineA, restult.LineB, true);

        //            }));
        //        }
        //        if (platindex == 2)
        //        {

        //            if (threadParam.CurMarkIndex == 1) restult = positionOnBoard.RunInspection(parameter.Image, global.rightParameter.postitionBoardMark1[MI]);
        //            else if (threadParam.CurMarkIndex == 2) restult = positionOnBoard.RunInspection(parameter.Image, global.rightParameter.postitionBoardMark2[MI]);
        //            MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
        //            {
        //                MainWindow.cameraPage.ShowMarkDoubleLine(restult.LineA, restult.LineB, true);
        //            }));
        //        }

        //        rst = restult.Success;
        //        MarkPoint = restult.LineCross; //临时写法
        //    }
        //    else
        //    {
        //        if (type == Seprays.Vision.MarkSearchType.Template || type == Seprays.Vision.MarkSearchType.Template_Circle)
        //        {
        //            FindResult result = new FindResult();
        //            global.vision.FindShape(parameter, ref result);
        //            MarkPoint = result.ModelPoint; //临时写法
        //            MainWindow.mainWindow.MainScore(result.Score);
        //            msg = string.Format(@"Mark Score:{0}  Limit:{1}", (result.Score * 100).ToString("F4"), minScore);
        //            Common.Common.WriteMessage(true, "MarkTool", "FindMark", 0, msg);
        //            rst = (result.Score * 100 > minScore);
        //            result.Dispose();
        //        }
        //        else if (type == Seprays.Vision.MarkSearchType.Template_Mask)
        //        {
        //            MarkLocateResult resultMarkLoc = new MarkLocateResult();

        //            MarkLocatorSdk markJob = new MarkLocatorSdk();
        //            if (threadParam.CurMarkIndex == 1) resultMarkLoc = markJob.RunInspection(parameter.Image, global.leftParameter.VisionMarkJobMark1[MI], true);
        //            else if (threadParam.CurMarkIndex == 2) resultMarkLoc = markJob.RunInspection(parameter.Image, global.leftParameter.VisionMarkJobMark2[MI], true);
        //            MarkPoint = resultMarkLoc.ModelPoint;
        //            MainWindow.mainWindow.MainScore(resultMarkLoc.Score);
        //            msg = string.Format(@"Mark Score:{0}  Limit:{1}", (resultMarkLoc.Score * 100).ToString("F4"), minScore);
        //            Common.Common.WriteMessage(true, "MarkTool", "FindMark", 0, msg);
        //            rst = (resultMarkLoc.Score * 100 > minScore);
        //        }
        //    }

        //    if (rst)
        //    {
        //        if (platindex == 1)
        //        {
        //            switch (threadParam.CurMarkIndex)
        //            {
        //                case 1:
        //                    nAxis = global.LCut.AxisX;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);

        //                    global.leftParameter.CurMarkPoint1.X = Convert.ToSingle((curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
        //                    nAxis = global.LPlat.DevParameter.AxisIndex;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);

        //                    global.leftParameter.CurMarkPoint1.Y = Convert.ToSingle((curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY).ToString("F3"));
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        MainWindow.cameraPage.rect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;

        //                        PointF pointF = new PointF();
        //                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
        //                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);

        //                    }));
        //                    Thread.Sleep(200);
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
        //                    }));
        //                    break;
        //                case 2:
        //                    nAxis = global.LCut.AxisX;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);
        //                    global.leftParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
        //                    nAxis = global.LPlat.DevParameter.AxisIndex;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);
        //                    global.leftParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        MainWindow.cameraPage.rect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
        //                        PointF pointF = new PointF();
        //                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
        //                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
        //                    }));
        //                    Thread.Sleep(200);
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
        //                    }));
        //                    break;

        //                case 3:
        //                    nAxis = global.LCut.AxisX;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);

        //                    global.leftParameter.CurMarkPoint3.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
        //                    nAxis = global.LPlat.DevParameter.AxisIndex;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);
        //                    global.leftParameter.CurMarkPoint3.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        MainWindow.cameraPage.rect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
        //                        PointF pointF = new PointF();
        //                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
        //                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
        //                    }));
        //                    Thread.Sleep(200);
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
        //                    }));
        //                    break;
        //            }
        //        }
        //        else if (platindex == 2)
        //        {
        //            switch (threadParam.CurMarkIndex)
        //            {
        //                case 1:
        //                    nAxis = global.RCut.AxisX;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);
        //                    if (global.systemParameter.DoubleSpindle)
        //                    {
        //                        global.rightParameter.CurMarkPoint1.X = Convert.ToSingle((curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
        //                    }
        //                    else
        //                    {
        //                        global.rightParameter.CurMarkPoint1.X = Convert.ToSingle((curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX).ToString("F3"));
        //                    }
        //                    nAxis = global.RPlat.DevParameter.AxisIndex;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);

        //                    global.rightParameter.CurMarkPoint1.Y = Convert.ToSingle((curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY).ToString("F3"));

        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        MainWindow.cameraPage.rect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
        //                        PointF pointF = new PointF();
        //                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
        //                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
        //                    }));
        //                    Thread.Sleep(200);
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
        //                    }));
        //                    break;
        //                case 2:
        //                    nAxis = global.RCut.AxisX;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);
        //                    if (global.systemParameter.DoubleSpindle)
        //                    {
        //                        global.rightParameter.CurMarkPoint2.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
        //                    }
        //                    else
        //                    {
        //                        global.rightParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
        //                    }
        //                    nAxis = global.RPlat.DevParameter.AxisIndex;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);

        //                    global.rightParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;

        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        MainWindow.cameraPage.rect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
        //                        PointF pointF = new PointF();
        //                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
        //                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
        //                    }));
        //                    Thread.Sleep(200);
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
        //                    }));
        //                    break;


        //                case 3:
        //                    nAxis = global.RCut.AxisX;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);
        //                    if (global.systemParameter.DoubleSpindle)
        //                    {
        //                        global.rightParameter.CurMarkPoint3.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
        //                    }
        //                    else
        //                    {
        //                        global.rightParameter.CurMarkPoint3.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
        //                    }
        //                    nAxis = global.RPlat.DevParameter.AxisIndex;
        //                    global.motion.GetPosition(nAxis, ref curpos, ref err);
        //                    global.rightParameter.CurMarkPoint3.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Width = ho_ImageMark.Width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        MainWindow.cameraPage.rect.Height = ho_ImageMark.Height * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
        //                        PointF pointF = new PointF();
        //                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
        //                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
        //                        Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
        //                        Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
        //                    }));
        //                    Thread.Sleep(200);
        //                    Application.Current.Dispatcher.Invoke(new Action(() =>
        //                    {
        //                        MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
        //                    }));
        //                    break;
        //            }
        //        }
        //        if (ho_ImageMark != null)
        //        {
        //            ho_ImageMark.Dispose();
        //        }
        //        if (threadParam.ho_Image != null)
        //        {
        //            threadParam.ho_Image.Dispose();
        //        }
        //        return true;
        //    }
        //    if (ho_ImageMark != null)
        //    {
        //        ho_ImageMark.Dispose();

        //    }
        //    if (threadParam.ho_Image != null)
        //    {
        //        threadParam.ho_Image.Dispose();
        //    }
        //    return false;
        //}

        public BitmapSource ToBitmapSource(System.Drawing.Bitmap source)
        {
            BitmapSource bitSrc = null;
            try
            {

                var hBitmap = source.GetHbitmap();
                try
                {

                    bitSrc = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                        hBitmap,
                        IntPtr.Zero,
                        Int32Rect.Empty,
                        BitmapSizeOptions.FromEmptyOptions());
                }
                catch (Exception)
                {
                    bitSrc = null;
                }
                finally
                {
                    DeleteObject(hBitmap);
                    source.Dispose();

                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            return bitSrc;
        }

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        private void Btn_CPK_Save_Click(object sender, RoutedEventArgs e)
        {
            EnabelButton(false);
            try
            {
                if ((bool)rb_CPK_Left.IsChecked == true)
                {
                    CpkFlowData(true);
                }
                else
                {
                    CpkFlowData(false);
                }
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);

            }
            catch (Exception ex) 
            {
                MyLog.ErrLog(" ERR:" + ex);
                Common.Common.ShowMessageBox(Lang.T("保存失败"));
            }
            EnabelButton(true);
        }

        public class PlaceMaterialFormData : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;
            private string _index = "";
            private string _x1 = "";
            private string _y1 = "";
            private string _z1 = "";
            private string _r1 = "";
            private string _x2 = "";
            private string _y2 = "";
            private string _z2 = "";
            private string _r2 = "";
            public string Index
            {
                get { return _index; }
                set
                {
                    if (_index != value)
                    {
                        _index = value;
                        OnPropertyChanged(nameof(Index));
                    }
                }
            }
            public string X1
            {
                get { return _x1; }
                set
                {
                    if (_x1 != value)
                    {
                        _x1 = value;
                        OnPropertyChanged(nameof(X1));
                    }
                }
            }
            public string Y1
            {
                get { return _y1; }
                set
                {
                    if (_y1 != value)
                    {
                        _y1 = value;
                        OnPropertyChanged(nameof(Y1));
                    }
                }
            }
            public string Z1
            {
                get { return _z1; }
                set
                {
                    if (_z1 != value)
                    {
                        _z1 = value;
                        OnPropertyChanged(nameof(Z1));
                    }
                }
            }
            public string θ1
            {
                get { return _r1; }
                set
                {
                    if (_r1 != value)
                    {
                        _r1 = value;
                        OnPropertyChanged(nameof(θ1));
                    }
                }
            }
            public string X2
            {
                get { return _x2; }
                set
                {
                    if (_x2 != value)
                    {
                        _x2 = value;
                        OnPropertyChanged(nameof(X2));
                    }
                }
            }
            public string Y2
            {
                get { return _y2; }
                set
                {
                    if (_y2 != value)
                    {
                        _y2 = value;
                        OnPropertyChanged(nameof(Y2));
                    }
                }
            }
            public string Z2
            {
                get { return _z2; }
                set
                {
                    if (_z2 != value)
                    {
                        _z2 = value;
                        OnPropertyChanged(nameof(Z2));
                    }
                }
            }
            public string θ2
            {
                get { return _r2; }
                set
                {
                    if (_r2 != value)
                    {
                        _r2 = value;
                        OnPropertyChanged(nameof(θ2));
                    }
                }
            }
            public Brush CheckBackground { get; set; }

            protected void OnPropertyChanged(string name)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }

        public class DischargingFormData : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;
            private string _index = "";
            private string _x1 = "";
            private string _y1 = "";
            private string _z1 = "";
            private string _r1 = "";
            private string _vacuum = "";
            public string Index
            {
                get { return _index; }
                set
                {
                    if (_index != value)
                    {
                        _index = value;
                        OnPropertyChanged(nameof(Index));
                    }
                }
            }
            public string X
            {
                get { return _x1; }
                set
                {
                    if (_x1 != value)
                    {
                        _x1 = value;
                        OnPropertyChanged(nameof(X));
                    }
                }
            }
            public string Y
            {
                get { return _y1; }
                set
                {
                    if (_y1 != value)
                    {
                        _y1 = value;
                        OnPropertyChanged(nameof(Y));
                    }
                }
            }
            public string Z
            {
                get { return _z1; }
                set
                {
                    if (_z1 != value)
                    {
                        _z1 = value;
                        OnPropertyChanged(nameof(Z));
                    }
                }
            }
            public string θ
            {
                get { return _r1; }
                set
                {
                    if (_r1 != value)
                    {
                        _r1 = value;
                        OnPropertyChanged(nameof(θ));
                    }
                }
            }

            public string Vacuum
            {
                get { return _vacuum; }
                set
                {
                    if (_vacuum != value)
                    {
                        _vacuum = value;
                        OnPropertyChanged(nameof(Vacuum));
                    }
                }
            }
            public Brush CheckBackground { get; set; }

            protected void OnPropertyChanged(string name)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }

        }

        private void Btn_CJForward_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true;
            
                bool runstate = false;
                int nAxis = global.systemParameter.iAxisCJ;
                int dir = 1;
                err = 0;
                ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_StepCJ.Text), false, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("夹爪轴正向运动异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    ret = global.motion.WaitAxis(nAxis, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("夹爪轴正向运动异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                }
            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("夹爪轴异常！\r\n异常信息:"));
            }
        }

        private void Btn_CJNegative_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true;
                
                int nAxis = global.systemParameter.iAxisCJ;
                int dir = -1;
                err = 0;
                bool runstate = false;
                ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_StepCJ.Text), false, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("夹爪轴负向运动异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    ret = global.motion.WaitAxis(nAxis, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("夹爪轴负向运动异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                }
            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("夹爪轴异常！\r\n异常信息:"));
            }
        }

        private void Btn_ClampPosSet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true, axisIsStop = false;
                float curpos = 0;
                int nAxis; 
                // 判断轴是否停止
                if (!global.motion.IsStop(global.systemParameter.iAxisCJ, ref axisIsStop, ref err)) goto ERR;
                if (!axisIsStop)
                {
                    err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                    goto ERR;
                }
                curpos = 0;
                nAxis = global.systemParameter.iAxisCJ;
                ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Tb_TransCJClampPos.Text = curpos.ToString("f3");
            
            }
            catch
            {

            }

            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("轴点设定成功！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

            return;
            ERR:
            string msg = Lang.T("轴点设定异常，异常信息：") + Common.Common.GetErrDescription(err);
            Common.Common.ShowMessageBox(msg);
        }

        private void Btn_LoosenPosSet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true, axisIsStop = false;
                float curpos = 0;
                int nAxis;
                // 判断轴是否停止
                if (!global.motion.IsStop(global.systemParameter.iAxisCJ, ref axisIsStop, ref err)) goto ERR;
                if (!axisIsStop)
                {
                    err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                    goto ERR;
                }
                curpos = 0;
                nAxis = global.systemParameter.iAxisCJ;
                ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                Tb_TransCJLoosenPos.Text = curpos.ToString("f3");

            }
            catch
            {

            }

            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("轴点设定成功！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

            return;
            ERR:
            string msg = Lang.T("轴点设定异常，异常信息：") + Common.Common.GetErrDescription(err);
            Common.Common.ShowMessageBox(msg);
        }

        private void Btn_GoClampPos_Click(object sender, RoutedEventArgs e)
        {

            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            float pos = Convert.ToSingle(Tb_TransCJClampPos.Text);


            Btn_GoClampPos.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Btn_GoLoosenPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                bool ret = global.palletize.CJClampPos(pos, ref err);
                if (!ret)
                {
                    string msg = Lang.T("夹爪轴异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                else
                    global.leftParameter.clampPosTranCJ = pos;
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();
        }

        private void Btn_GoLoosenPos_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == Seprays.Core.TaskState.WORK)
                return;
            float pos = Convert.ToSingle(Tb_TransCJLoosenPos.Text);


            Btn_GoLoosenPos.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_GoClampPos.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Task task = new Task(() =>
            {
                _taskState = Seprays.Core.TaskState.WORK;
                bool ret = global.palletize.CJLoosenPos(pos, ref err);
                if (!ret)
                {
                    string msg = Lang.T("夹爪轴异常！\r\n异常信息:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                else
                    global.leftParameter.loosenPosTranCJ = pos;
                _taskState = Seprays.Core.TaskState.IDEL;
            });
            task.Start();
        }

        private void CameraContainer_LoadCompleted(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            var content = CameraContainer.Content as FrameworkElement;
            cameraPage = (MobileCameraPage)content;
        }
        public void ShowCarmer()
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                CameraBorder.Visibility = Visibility.Visible;
                CameraContainer.Visibility = Visibility.Visible;
                cameraPage.SetrectVisiblity(false);
                cameraPage.Setrect1Visiblity(false);
                cameraPage.rect2.Visibility = Visibility.Hidden;
                cameraPage.ellipse.Visibility = Visibility.Hidden;
                cameraPage.CameraSwitch(true);
                cameraPage.EnvironmentLights(true);
              
            }));
        }

        private void CheckDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void txtCol_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

      
        private void RefreshChkDataGrid()
        {
            CheckDataGrid.ItemsSource = null;
          
                if (global.leftParameter.CarrVisionChkPosList == null)
                {
                    global.leftParameter.CarrVisionChkPosList = new List<CarrVisionChkPar>();
                }

            CheckDataGrid.ItemsSource = global.leftParameter.CarrVisionChkPosList;
          
          
        }

        private void BtnPosAdd_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            //index = CheckDataGrid.Items.Count;
            CarrVisionChkPar addpos = new CarrVisionChkPar();
            CarrVisionChk.GetCurrChkPointInfo(ref addpos);

            if (null == global.leftParameter.CarrVisionChkPosList) global.leftParameter.CarrVisionChkPosList = new List<CarrVisionChkPar>();
            global.leftParameter.CarrVisionChkPosList.Add(addpos);
            global.leftParameter.CarrVisionChkPosList.ForEach(p => p.Index = ind++);

            RefreshChkDataGrid();
        }

        private void BtnPosDelete_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            int index = CheckDataGrid.SelectedIndex;
            if (index < 0) return;
           
                if (index >= (global.leftParameter?.CarrVisionChkPosList?.Count ?? 0)) return;
                global.leftParameter.CarrVisionChkPosList.RemoveAt(index);
                global.leftParameter.CarrVisionChkPosList.ForEach(p => p.Index = ind++);
         
            RefreshChkDataGrid();
        }

        private void BtnPosEdit_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            int index = CheckDataGrid.SelectedIndex;
            if (index < 0) return;
           
                if (index >= (global.leftParameter?.CarrVisionChkPosList?.Count ?? 0)) return;
            CarrVisionChkPar editPoint = new CarrVisionChkPar();
              CarrVisionChk.GetCurrChkPointInfo(ref editPoint);
                 editPoint.Index = index;
                global.leftParameter.CarrVisionChkPosList[index] = editPoint;
                global.leftParameter.CarrVisionChkPosList.ForEach(p => p.Index = ind++);
        

            RefreshChkDataGrid();
        }

        private void BtnPosInsert_Click(object sender, RoutedEventArgs e)
        {
            int ind = 1;
            int index = CheckDataGrid.SelectedIndex;
            if (index < 0) return;
           
                if (index >= (global.leftParameter?.ScanPointList?.Count ?? 0)) return;
            CarrVisionChkPar editPoint = new CarrVisionChkPar();
             CarrVisionChk.GetCurrChkPointInfo(ref editPoint);
            global.leftParameter.CarrVisionChkPosList.Insert(index, editPoint);
                global.leftParameter.ScanPointList.ForEach(p => p.Index = ind++);
          

            RefreshChkDataGrid();
        }

        private void btnArray_Click(object sender, RoutedEventArgs e)
        {
            index = CheckDataGrid.Items.Count;
            if (index < 0)
            {
                Common.Common.ShowMessageBox(Lang.T("请先添加第一点位置"));

            }
            else
            {
                MessageBoxResult result =ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("阵列将清除除第一个基准点数据外的其他位置数据"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);

                if (result == MessageBoxResult.No)
                {
                    return;
                }
                else
                {
                    ArrayChkPos();
                    RefreshChkDataGrid();
                }

            }
        }

        private bool ArrayChkPos()
        {
            int err = 0;
            MotionPointXYZR pt =new MotionPointXYZR();
            bool rst = CarrVisionChk.GetCurrSelectedChkSPoint(0, ref pt, ref err);
            if (!rst) return false;
            global.leftParameter.CarrVisionChkPosList.Clear();
            //CarrVisionChkPar editPoint = CarrVisionChk.GetCurrChkPointInfo();
            //editPoint.checkPos = pt; editPoint.Index = 0; editPoint.bResult = false;
         //   global.leftParameter.CarrVisionChkPosList.Add(editPoint);
            int row = int.Parse(txtRow.Text); int col = int.Parse(txtCol.Text);
            float rowDist = float.Parse(txtRowDist.Text); float colDist = float.Parse(txtColDist.Text);
            int index = 1;
            for (int i= 0;i<row;i++)
            {
                for(int j=0;j<col;j++)
                {
                    //if (i == 0 && j == 0) continue;         //第一个是基准位置
                    CarrVisionChkPar newPoint = new CarrVisionChkPar();
                    CarrVisionChk.GetCurrChkPointInfo(ref newPoint);
                    newPoint.bResult = false; newPoint.Index = index;
                 
                    newPoint.X = pt.X + j * colDist; newPoint.Y = pt.Y + i * rowDist;
                    newPoint.Z = pt.Z; newPoint.R = pt.R;
                    global.leftParameter.CarrVisionChkPosList.Add(newPoint);
                    index++;
                }
                index++;
            }




            return true;
           

        }
        private void CheckDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
               
                if (CheckDataGrid.Items.Count == 0) return;
                int index = CheckDataGrid.SelectedIndex;
                if (index < 0) return;
                // 运动并扫码
              
                if (!CarrVisionChk.MoveToTarget(false, index,  ref err))
                {
                    Common.Common.WriteMessage(false, ThisFile, "ScanDataGrid_MouseDoubleClick", (int)SystemErr.ERR_SCANNER, Lang.T("-->扫码->双击移动到扫码位异常!"));
                }
              

            }
            catch (Exception ex)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("双击移动到扫码位异常，异常详细信息：") + ex.Message, MessageButton.Yes, MessageLevel.Warn);
                return;
            }
        }

        private void BtnVision_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int index = CheckDataGrid.SelectedIndex;
                if (index < 0)  return;
                EdgeInspectionToleranceOptions options = new EdgeInspectionToleranceOptions();
                options.PixelResolutionX = global.systemParameter.ResolutionX;
                options.PixelResolutionY = global.systemParameter.ResolutionY;
                options.BurrToleranceMm = global.systemParameter.CutUpperLimit;
                options.DentToleranceMm = global.systemParameter.CutLowerLimit;
                options.OverEdgeToleranceMm = global.systemParameter.CutUpperLimit;
                options.CopperLeakToleranceMm = global.systemParameter.CutLowerLimit;

                if( global.leftParameter.CarrVisionChkPosList[index].job==null)
                {
                    global.leftParameter.CarrVisionChkPosList[index].job = new EdgeInspectJob();
                }
                      
                    
                        int repet = 0;

                        START:
                System.Drawing.Bitmap bitmap = null;
                   MobileCarrierWindow.cameraPage.GetHobjectImage(0, ref bitmap);
                        if (bitmap == null)
                        {
                            Thread.Sleep(10);
                            if (repet < 5)
                            {
                                repet++;
                                goto START;
                            }
                            else
                           {
                                  ;                //采图发生异常
                                  return;
                                 
                            }
                        }

                EdgeInspectJob jobRst= global.VisionCut.OpenSetupDialog((System.Drawing.Bitmap)bitmap.Clone(), global.leftParameter.CarrVisionChkPosList[index].job, options);
                        if (jobRst != null)
                        {
                            global.leftParameter.CarrVisionChkPosList[index].job= jobRst;
                        }
                      jobRst = null;
                        bitmap.Dispose();
                  
                  
               }
          
        
            catch
            {

            }
        }

        private void Btn_ClampAxis_Set_Click(object sender, RoutedEventArgs e)
        {
            //if (!ClampAxisSetPopup.IsOpen) ClampAxisSetPopup.IsOpen = true;

            if (ClampAxisSetPopup.IsOpen)
            {
                ClampAxisSetPopup.Width = 300;
                ClampAxisSetPopup.Height = 400;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                ClampAxisSetPopup.HorizontalOffset = ClampAxisPopupGrid.ActualWidth + point.X;
                ClampAxisSetPopup.VerticalOffset = ClampAxisSetPopup.Height + point.Y;
                ClampAxisSetPopup.IsOpen = false;
            }
            else
            {
                ClampAxisSetPopup.Width = 300;
                ClampAxisSetPopup.Height = 400;
                System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
                ClampAxisSetPopup.HorizontalOffset = ClampAxisPopupGrid.ActualWidth + point.X;
                ClampAxisSetPopup.VerticalOffset = ClampAxisSetPopup.Height + point.Y;
             
                ClampAxisSetPopup.IsOpen = true;
            }


        }

        private void Button_Click_Close(object sender, RoutedEventArgs e)
        {
            if (ClampAxisSetPopup.IsOpen) ClampAxisSetPopup.IsOpen = false;
        }
    }

}

