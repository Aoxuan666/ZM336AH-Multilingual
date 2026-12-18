using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

using ZMSYSTEM.Services;
using Seprays.Motion;
using Seprays.Core;
using Seprays.Platform;

using ZMSYSTEM.Common;
using ZMSYSTEM.UI.Pages;
using System.Net;
using Seprays.Model;
using System.Collections.ObjectModel;
using Seprays.Core.ThreadManage;
using HalconDotNet;
using Seprays.Vision;
using System.Windows.Markup;
using System.Text.RegularExpressions;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using System.Reflection;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI
{


    /// <summary>
    /// MobileCarrierWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ZM340Window : Window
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
        /// <summary>
        /// CPK结果
        /// </summary>
        public ObservableCollection<CpkResult> cpkResult { get; set; } = new ObservableCollection<CpkResult>();
        private ParaPositionPage paraPositionPage = null;
        private CpkPointTest cpkPointTest = new CpkPointTest();
        /// <summary>
        /// PLC运动锁
        /// </summary>
        public object plcMoveLock = new object();
        public TaskState _taskState = TaskState.IDEL;

        /// <summary>
        /// cpk原始数据
        /// </summary>
        public ObservableCollection<CpkResult> cpkSource { get; set; } = new ObservableCollection<CpkResult>();
        /// <summary>
        /// cpk列索引
        /// </summary>
        private string[] Zh_CnColIndex = new string[] { "总样本数", "上规格", "标准值", "下规格", "平均值", "最大值",
            "最小值", "+3Sigma", "-3Sigma", "STDEV", "CPK", "CP", "CPU", "CPL" };
        private string[] EnColIndex = new string[] { "Total sample size", "Upper specification", "Standard values", "Lower specification", "Mean value", "Maximum",
            "Least value", "+3Sigma", "-3Sigma", "STDEV", "CPK", "CP", "CPU", "CPL" };

        /// <summary>
        /// 选中的tab页类型
        /// </summary>
        private DATAGRID_TYPE selectDataGridType = DATAGRID_TYPE.NONE;
        private string dgSelectedColumn = string.Empty;
        /// <summary>
        /// 是否加载完成
        /// </summary>
        private bool isLoaded = false;

        //按键状态记忆
        public ZM340Window()
        {
            InitializeComponent();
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
                TransferOnline.Visibility = Visibility.Collapsed;
                Btn_OutputTrackWidth.Visibility = Visibility.Hidden;

                Btn_RightPlaten.Visibility = Visibility.Visible;
                Btn_RightPlatenUp.Visibility = Visibility.Visible;
                Btn_RightPlatenDown.Visibility = Visibility.Visible;
                Btn_RightPlatenIn.Visibility = Visibility.Visible;
                Btn_RightPlatenOut.Visibility = Visibility.Visible;

                B360AT1.Visibility = Visibility.Hidden;
     
            }
            else if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Suction || global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
            {
                Btn_RightPlaten.Visibility = Visibility.Hidden;
                Btn_RightPlatenUp.Visibility = Visibility.Hidden;
                Btn_RightPlatenDown.Visibility = Visibility.Hidden;
                //Btn_RightPlatenIn.Visibility = Visibility.Hidden;
                //Btn_RightPlatenOut.Visibility = Visibility.Hidden;

                B360AT1.Visibility = Visibility.Visible;
             
            }

            if (!global.IsOnLine || global.systemParameter.ManualMode)
            {
                border1.Visibility = Visibility.Hidden;
                border2.Visibility = Visibility.Hidden;
                border3.Visibility = Visibility.Hidden;
                border4.Visibility = Visibility.Hidden;
                border5.Visibility = Visibility.Hidden;

                IOFarceSet.Visibility = Visibility.Hidden;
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
            global.Machine.SetMachineState(MachineState.OPERATE);

            DataContext = this;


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
        private void Dptimer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!global.IsOnLine) return;
                //入料检知
                ContentControlDisplay(Bd_FeedInStatus, global.systemIO.Input.FeedingTrackInIo.index);
                ContentControlDisplay(Bd_FeedInStatus1, global.systemIO.Input.FeedingTrackInIo2.index);
                //入料输送停止检知
                ContentControlDisplay(Bd_FeedStopStatus, global.systemIO.Input.FeedingTrackOutIoDoubleIn.index);
                ContentControlDisplay(Bd_FeedStopStatus2, global.systemIO.Input.FeedingTrackOutIo.index);
                //出料通知
                ContentControlDisplay(Bd_OutputMaterialOutStatus, global.systemIO.Input.OutTrackInIo.index);
                ContentControlDisplay(Bd_OutputMaterialStopStatus, global.systemIO.Input.OutTrackOutIo.index);
                //出料允许
                ContentControlDisplay(bt_AllowOutDownstream1ManualSwitch, global.systemIO.Input.PushAllow.index);

                //ContentControlDisplay(bt_AllowOutDownstream1ManualSwitch, global.systemIO.Input.AllowOutDownstream1.address);
                //ContentControlDisplay(bt_AllowOutDownstream2ManualSwitch, global.systemIO.Input.AllowOutDownstream2.address);
                CheckVacuumStatus(global.systemParameter.VacuumGroupQty, true, false);
                CheckVacuumStatus(global.systemParameter.OutVacuumGroupQty, false, false);

                float curpos = 0;
                int nAxis = global.systemParameter.iAxisMX;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MX.Text = curpos.ToString("f3");

                nAxis = global.systemParameter.iAxisMZ;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MZ.Text = curpos.ToString("f3");

                nAxis = global.systemParameter.iAxisMX2;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MX2.Text = curpos.ToString("f3");

                nAxis = global.systemParameter.iAxisMZ2;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_MZ2.Text = curpos.ToString("f3");

                nAxis = global.systemParameter.iAxisY1;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_Y1.Text = curpos.ToString("f3");

                nAxis = global.systemParameter.iAxisY2;
                curpos = 0;
                global.motion.GetPosition(nAxis, ref curpos, ref err);
                Tb_Curpos_Y2.Text = curpos.ToString("f3");


                uint iostate = 0;
                uint iostate1 = 0;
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
     
                nAxis = global.systemParameter.iAxisIX;
                curpos = 0;
                if (global.Management.EnablePLC)
                {
                    global.plc.GetPosition(nAxis, ref curpos, ref err);
                }
                else
                {
                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                }
                if (curpos > 20000)
                {
                    global.plc.SetPosition(nAxis, 0f, ref err);
                }

                nAxis = global.systemParameter.iAxisOX;
                curpos = 0;
                if (global.Management.EnablePLC)
                {
                    global.plc.GetPosition(nAxis, ref curpos, ref err);
                }
                else
                {
                    global.motion.GetPosition(nAxis, ref curpos, ref err);
                }
                if (curpos > 20000)
                {
                    global.plc.SetPosition(nAxis, 0f, ref err);
                }
            }
            catch { }
        }
        /// <summary>
        /// 设置控件UI
        /// </summary>
        /// <param name="isAllValid"></param>
        /// <param name="textBox"></param>
        private void UpdateVacuumStatusUI(bool isAllValid,bool  feed)
        {
            Color targetColor = isAllValid ? Color.FromRgb(255, 255, 0) : Color.FromRgb(120, 120, 120);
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
        /// <summary>
        /// 监控信号
        /// </summary>
        /// <param name="num">数量</param>
        /// <param name="textBox">控件</param>
        /// <param name="flag">是否待废料</param>
        private void CheckVacuumStatus(int num,bool feed,bool flag)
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
            if (flag)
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
            UpdateVacuumStatusUI(allValid,feed);
        }


        private void Btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            bool isWithMaterial = false;
            // 检测真空是否吸咐,有吸咐报警Err_Palletize_VacuumFeeding_Failed，无吸咐则关真空
            if (!global.palletize.CheckVacuumIsWithMaterial(ref isWithMaterial, ref err)) return;
            // 带料 并且 非测试模式
            if (isWithMaterial && !global.systemParameter.TestMode)
            {
                // 关真空
                err = (int)SystemErr.Err_Palletize_VacuumFeeding_Failed;
                string msg = Lang.T("保存移栽档案数据异常，请确认！") + Common.Common.GetErrDescription(err);
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                return;
            }
            if (!global.palletize.CheckVacuumIsWithMaterial(ref isWithMaterial, ref err,true)) return;
            if (isWithMaterial && !global.systemParameter.TestMode)
            {
                // 关真空
                err = (int)SystemErr.Err_Palletize_VacuumPush_Failed;
                string msg = Lang.T("保存移栽档案数据异常，请确认！") + Common.Common.GetErrDescription(err);
                ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                return;
            }
            // 关真空
            //global.palletize.CloseVacuum(ref err);

            if (global.IsOnLine)
            {
                if (global.Management.EnablePLC)
                {
                    //复位入料顶升气缸
                    //global.plc.SetOutput(global.systemIO.Output.PCB_IN_cylinder_Up_Out.index, 0, ref err);
                    //global.plc.SetOutput(global.systemIO.Output.PCB_IN_cylinder_Down_Out.index, 1, ref err);
                }
                else
                {
                    global.motion.SetOutput(global.systemIO.Output.PCB_IN_cylinder.index, 1, ref err);
                    
                }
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
                        ret = global.palletize.FeedTrackWidth(global.leftParameter.PCBWidth, ref err);
                    }
                    catch
                    {
                        Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
                    }
                    global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);//臨時注釋
                }
                if (global.systemParameter.iAxisMZ2 != -1)
                {
                    //Z轴上升
                    global.motion.Move(global.systemParameter.iAxisMZ2, 0, true, ref err);
                    global.motion.WaitAxis(global.systemParameter.iAxisMZ2, ref err);//臨時注釋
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
            this.Close();
        }

        /// <summary>
        /// 加载
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Top = 0;
            this.Left = (System.Windows.SystemParameters.PrimaryScreenWidth - this.ActualWidth) / 2;
            try
            {
                BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                if (global.leftParameter == null)
                {
                    return;
                }
                lrParamOrg = BinaryFormatterClass.Deserialize() as LRParam;
                global.leftParameter.KeySt = -1;
                lrParamOrg.KeySt = -1;
                global.posType = PosType.FeedPointPos;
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



                //入料位置
                Tb_FeedPointPosMX.Text = global.leftParameter.PosIn.MX.pos.ToString("f3");
                Tb_FeedPointPosMZ.Text = global.leftParameter.PosIn.MZ.pos.ToString("f3");
                //if (global.leftParameter.LeftPlaInPos == null)
                //{
                //    Common.Common.InitPalletizeLRParam(global.Devices);
                //}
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
                if (global.RPlat != null)
                {
                    Tb_SecondPlatMaterialPlacementMX.Text = "0";
                    Tb_SecondPlatMaterialPlacementMZ.Text = "0";
                    Tb_SecondPlatMaterialPlacementY.Text = "0";
                    Tb_SecondPlatGetMaterialMX.Text = "0";
                    Tb_SecondPlatGetMaterialMZ.Text = "0";
                    Tb_SecondPlatGetMaterialY.Text = "0";

                    if (global.rightParameter.RightPlaInPos.Count > 0)
                    {
                        Tb_SecondPlatMaterialPlacementMX.Text = global.rightParameter.RightPlaInPos[0].MX.pos.ToString("f3");
                        Tb_SecondPlatMaterialPlacementMZ.Text = global.rightParameter.RightPlaInPos[0].MZ.pos.ToString("f3");
                        Tb_SecondPlatMaterialPlacementY.Text = global.rightParameter.RightPlaInPos[0].Y.pos.ToString("f3");
                    }
                    if (global.rightParameter.RightPlaOutPos.Count > 0)
                    {
                        Tb_SecondPlatGetMaterialMX.Text = global.rightParameter.RightPlaOutPos[0].MX.pos.ToString("f3");
                        Tb_SecondPlatGetMaterialMZ.Text = global.rightParameter.RightPlaOutPos[0].MZ.pos.ToString("f3");
                        Tb_SecondPlatGetMaterialY.Text = global.rightParameter.RightPlaOutPos[0].Y.pos.ToString("f3");
                    }
                    //待补充第二废料区位置

                    //待补充第二出料区位置

                }
                else
                {
                    Tb_SecondPlatMaterialPlacementMX.Visibility = Visibility.Hidden;
                    Tb_SecondPlatMaterialPlacementMZ.Visibility = Visibility.Hidden;
                    Tb_SecondPlatMaterialPlacementY.Visibility = Visibility.Hidden;
                    Tb_SecondPlatGetMaterialMX.Visibility = Visibility.Hidden;
                    Tb_SecondPlatGetMaterialMZ.Visibility = Visibility.Hidden;
                    Tb_SecondPlatGetMaterialY.Visibility = Visibility.Hidden;

                    lb_SecondPlatMaterialPlacementMX.Visibility = Visibility.Hidden;
                    lb_SecondPlatGetMaterialMX.Visibility = Visibility.Hidden;
                    lb_SecondPlatWasteMaterialMX.Visibility = Visibility.Hidden;
                    lb_SecondPlatMaterialPlacementMZ.Visibility = Visibility.Hidden;
                    lb_SecondPlatGetMaterialMZ.Visibility = Visibility.Hidden;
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


                if (global.systemIO.Input.PCB_IN_Cylinder_Up.enable)
                {
                    uint val = 0;
                    global.motion.GetInput(global.systemIO.Input.PCB_IN_Cylinder_Up.index, ref val, ref err);
                    if (val == 0)
                    {
                        Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                    }
                    else
                    {
                        Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    }
                }
                //if (global.systemParameter.FeedCylinder)
                //{
                //    Btn_FeedCyl.Visibility = Visibility.Visible;
                //}
                //else
                //{
                //    Btn_FeedCyl.Visibility = Visibility.Hidden;
                //}
                InitCoverPlatState();
                if(global.systemParameter.iAxisMY ==-1)
                {
                    Btn_YForward.Visibility = Visibility.Hidden;
                    Btn_YNegative.Visibility = Visibility.Hidden;
                }
                if (global.systemParameter.iAxisOY == -1)
                {
                    Btn_OutPutLeanAgainst.Visibility = Visibility.Hidden;
                    Lb_OutPCBWidth.Visibility = Visibility.Hidden;
                    Tb_OutPCBWidth.Visibility = Visibility.Hidden;
                    Lb_OutPCBWidth_unit.Visibility = Visibility.Hidden;
                }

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



        private void RefreshCurPageDataGrid()
        {
          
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

            //if (OKNGTabControl.SelectedIndex == 0)
            //{
            //    var i = OKGetMaterialDataGrid.SelectedItem as DischargingFormData;
            //    if (i != null)
            //    {
            //        i.Vacuum = VacuumGroup;
            //        OKGetMaterialDataGrid.UpdateLayout();
            //        OKGetMaterialDataGrid.Items.Refresh();
            //    }

            //}
            //else
            //{
            //    var i = NGGetMaterialDataGrid.SelectedItem as DischargingFormData;
            //    if (i != null)
            //    {
            //        i.Vacuum = VacuumGroup;
            //        NGGetMaterialDataGrid.UpdateLayout();
            //        NGGetMaterialDataGrid.Items.Refresh();
            //    }
            //}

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
            if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
            {
                //这里待完善
                MXAxis = global.systemParameter.iAxisMX2;
                MYAxis = global.systemParameter.iAxisMY;
                MZAxis = global.systemParameter.iAxisMZ2;
                MRAxis = global.systemParameter.iAxisMR;
            }
            else
            {
                MXAxis = global.systemParameter.iAxisMX;
                MYAxis = global.systemParameter.iAxisMY;
                MZAxis = global.systemParameter.iAxisMZ;
                MRAxis = global.systemParameter.iAxisMR;
            }
            if (MXAxis != -1)
            {
                ret = global.motion.GetPosition(MXAxis, ref MXPos, ref err);
            }
            if (MYAxis != -1)
            {
                ret = global.motion.GetPosition(MYAxis, ref MYPos, ref err);
            }
            if (MZAxis != -1)
            {
                ret = global.motion.GetPosition(MZAxis, ref MZPos, ref err);
            }
            if (MRAxis != -1)
            {
                ret = global.motion.GetPosition(MRAxis, ref MRPos, ref err);
            }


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
                bool runstate = false;
                switch (global.posType)
                {
                    case PosType.TransportPos:
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.OutputMaterial://出料区位置
                        nAxis = global.systemParameter.iAxisMY; //进出料轨道轴
                        dir = 1;
                        ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.FeedTrackWidth://入料轨道宽度
                        nAxis = global.systemParameter.iAxisIY; //进出料轨道轴
                        dir = 1;
                        if (global.Management.EnablePLC)
                        {
                            ret = global.plc.IsStop(nAxis, ref runstate, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else
                        {
                            ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (runstate)
                        {
                            lock (plcMoveLock)
                            {
                                if (global.Management.EnablePLC)
                                {

                                    ret = global.plc.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    ret = global.plc.WaitAxis(nAxis, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                                else
                                {
                                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    ret = global.motion.WaitAxis(nAxis, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                            }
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
                        ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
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
                        ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;


                    case PosType.OutputTrackWidth:
                        nAxis = global.systemParameter.iAxisOY;
                        dir = 1;
                        ret = global.plc.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            lock (plcMoveLock)
                            {
                                ret = global.plc.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = global.plc.WaitAxis(nAxis, ref err);
                               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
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

        //Y-
        private void Btn_YNegative_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int nAxis = 0;
                int dir = -1;
                bool runstate = false;
                bool ret = true;
                if (Convert.ToSingle(Cb_Step.Text) > 5)
                {
                    ret = CheckCylinderState();
                    if (!ret) return;
                }

                err = 0;
                switch (global.posType)
                {
                    case PosType.TransportPos:
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.OutputMaterial://出料区位置
                        nAxis = global.systemParameter.iAxisMY; //进出料轨道轴
                        dir = -1;
                        ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;
                    case PosType.FeedTrackWidth://入料轨道宽度
                        nAxis = global.systemParameter.iAxisIY; //进出料轨道轴
                        dir = -1;
                        if (global.Management.EnablePLC)
                        {
                            ret = global.plc.IsStop(nAxis, ref runstate, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else
                        {
                            ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (runstate)
                        {
                            lock (plcMoveLock)
                            {
                                if (global.Management.EnablePLC)
                                {
                                    ret = global.plc.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    ret = global.plc.WaitAxis(nAxis, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                                else
                                {
                                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                    ret = global.motion.WaitAxis(nAxis, ref err);
                                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                }
                            }
                        }
                        break;
                    case PosType.FirstPlatMaterialPlacement: //第一台板置料
                    case PosType.FirstPlatGetMaterial://第一台板取料
                    case PosType.FirstPlatWasteMaterial://第一台板取料
                        nAxis = global.systemParameter.iAxisMY;
                        if (nAxis < 0)
                            nAxis = global.systemParameter.iAxisY1;
                        dir = -1;
                        ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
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
                        ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(nAxis, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        break;


                    case PosType.OutputTrackWidth:
                        nAxis = global.systemParameter.iAxisOY;
                        dir = -1;
                        ret = global.plc.IsStop(nAxis, ref runstate, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (runstate)
                        {
                            lock (plcMoveLock)
                            {
                                ret = global.plc.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
                               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                                ret = global.plc.WaitAxis(nAxis, ref err);
                               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            }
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


        //X+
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
                int nAxis  = global.systemParameter.iAxisMX;
                switch (global.posType)
                {
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.FirstPlatMaterialPlacement: //第一台板置料
                    case PosType.SecondPlatMaterialPlacement://第二台板置料
                        nAxis = global.systemParameter.iAxisMX; //进出料轨道轴
                        break;
                    case PosType.OutputMaterial://出料区位置
                    case PosType.SecondPlatGetMaterial://第二台板取料
                    case PosType.SecondPlatWasteMaterial:
                    case PosType.FirstPlatGetMaterial://第一台板取料
                    case PosType.FirstPlatWasteMaterial://第一台板取料
                        nAxis = global.systemParameter.iAxisMX2;
                       
                        break;

                }
                int dir = 1;
                err = 0;
                ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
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
                switch (global.posType)
                {
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.FirstPlatMaterialPlacement: //第一台板置料
                    case PosType.SecondPlatMaterialPlacement://第二台板置料
                        nAxis = global.systemParameter.iAxisMX; //进出料轨道轴
                        break;
                    case PosType.OutputMaterial://出料区位置
                    case PosType.SecondPlatGetMaterial://第二台板取料
                    case PosType.SecondPlatWasteMaterial:
                    case PosType.FirstPlatGetMaterial://第一台板取料
                    case PosType.FirstPlatWasteMaterial://第一台板取料
                        nAxis = global.systemParameter.iAxisMX2;

                        break;

                }
                int dir = -1;
                err = 0;
                bool runstate = false;
                ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_Step.Text), false, ref err);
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

        private void Btn_MZForward_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int nAxis = global.systemParameter.iAxisMZ;
                switch (global.posType)
                {
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.FirstPlatMaterialPlacement: //第一台板置料
                    case PosType.SecondPlatMaterialPlacement://第二台板置料
                        nAxis = global.systemParameter.iAxisMZ; //进出料轨道轴
                        break;
                    case PosType.OutputMaterial://出料区位置
                    case PosType.SecondPlatGetMaterial://第二台板取料
                    case PosType.SecondPlatWasteMaterial:
                    case PosType.FirstPlatGetMaterial://第一台板取料
                    case PosType.FirstPlatWasteMaterial://第一台板取料
                        nAxis = global.systemParameter.iAxisMZ2;

                        break;

                }
                int dir = 1;
                err = 0;
                bool runstate = false;
                bool ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_StepZ.Text), false, ref err);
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

        private void Btn_MZNegative_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int nAxis = global.systemParameter.iAxisMZ;
                switch (global.posType)
                {
                    case PosType.FeedPointPos: //入料点位置
                    case PosType.FirstPlatMaterialPlacement: //第一台板置料
                    case PosType.SecondPlatMaterialPlacement://第二台板置料
                        nAxis = global.systemParameter.iAxisMZ; //进出料轨道轴
                        break;
                    case PosType.OutputMaterial://出料区位置
                    case PosType.SecondPlatGetMaterial://第二台板取料
                    case PosType.SecondPlatWasteMaterial:
                    case PosType.FirstPlatGetMaterial://第一台板取料
                    case PosType.FirstPlatWasteMaterial://第一台板取料
                        nAxis = global.systemParameter.iAxisMZ2;

                        break;

                }
                int dir = -1;
                bool runstate = false;
                bool ret = global.motion.IsStop(nAxis, ref runstate, ref err);
                if (runstate)
                {
                    ret = global.motion.Move(nAxis, dir * Convert.ToSingle(Cb_StepZ.Text), false, ref err);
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


        #endregion
        //入料点位置
        private void Btn_FeedPointPos_Click(object sender, RoutedEventArgs e)
        {
            if (state == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;


            global.palletize.SysLRParam.PosIn.MX.pos = Convert.ToSingle(Tb_FeedPointPosMX.Text);

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            //预留逻辑 移栽有 Y轴时启用
            if (global.systemParameter.iAxisMY != -1)
            {
                Btn_YForward.Visibility = Visibility.Visible;
                Btn_YNegative.Visibility = Visibility.Visible;

            }
            else
            {
                Btn_YForward.Visibility = Visibility.Hidden;
                Btn_YNegative.Visibility = Visibility.Hidden;
            }

            global.posType = PosType.FeedPointPos;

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
                state = TaskState.WORK;
                ret = global.palletize.X2AxisSafeFun(ref err);
                ret = global.palletize.X2AxisSafeWait(ref err);

                ret = global.palletize.MoveToPcbaIn(ref err);
                    //bool ret = global.palletize.PcbaIn(0,ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到来料取料处异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                state = TaskState.IDEL;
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
            if (state == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            int Seti = 0;

            CoordSystem coord = global.palletize.SysLRParam.LeftPlaInPos[0];
            coord.MX.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMX.Text);
            if (global.systemParameter.iAxisMY == -1)
            {
                coord.MY.num = global.systemParameter.iAxisMY;
                coord.MY.pos = 0;
                coord.MY.enable = false;

                coord.Y.num = global.systemParameter.iAxisY1;
                coord.Y.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                coord.Y.enable = true;
            }
            else
            {
                coord.MY.num = global.systemParameter.iAxisMY;
                coord.MY.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                coord.MY.enable = true;

                coord.Y.num = global.systemParameter.iAxisY1;
                coord.Y.pos = 0;
                coord.Y.enable = false;
            }
            global.palletize.SysLRParam.LeftPlaInPos[0] = coord;

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_YForward.Visibility = Visibility.Visible;



            global.posType = PosType.FirstPlatMaterialPlacement;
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
                    state = TaskState.WORK;
                    ret = global.palletize.MoveToLeftPlatformIn(Seti, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第一台板置料异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    state = TaskState.IDEL;
                });
                task.Start();
            }
            else if(global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
            {
                Task task = new Task(() =>
                {
                    state = TaskState.WORK;
                    ret = global.palletize.X2AxisSafeFun(ref err);
                    ret = global.palletize.X2AxisSafeWait(ref err);

                    ret = global.palletize.MoveToLeftPlatformIn(0, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第一台板置料异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    state = TaskState.IDEL;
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
            if (state == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            //int Seti = 0;



            CoordSystem coord = global.palletize.SysLRParam.LeftPlaOutPos[0];
            coord.MX.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMX.Text);
            coord.MZ.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);

            //需修改
            if (global.systemParameter.iAxisMY == -1)
            {
                coord.MY.num = global.systemParameter.iAxisMY;
                coord.MY.pos = 0;
                coord.MY.enable = false;

                coord.Y.num = global.systemParameter.iAxisY1;
                coord.Y.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                coord.Y.enable = true;
            }
            else
            {
                coord.MY.num = global.systemParameter.iAxisMY;
                coord.MY.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                coord.MY.enable = true;

                coord.Y.num = global.systemParameter.iAxisY1;
                coord.Y.pos = 0;
                coord.Y.enable = false;
            }

            global.palletize.SysLRParam.LeftPlaOutPos[0] = coord;



            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;

            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;



            global.posType = PosType.FirstPlatGetMaterial;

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
                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                {
                    state = TaskState.WORK;
                    ret = global.palletize.XAxisSafeFun(ref err);
                    ret = global.palletize.XAxisSafeWait(ref err);

                    ret = global.palletize.MoveToLeftPlatformOut(0, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第一台板取料异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    state = TaskState.IDEL;
                }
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

            if (state == Seprays.Core.TaskState.WORK)
                return;

            bool ret = CheckCylinderState();
            if (!ret) return;

            global.palletize.SysLRParam.LeftDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
            global.palletize.SysLRParam.LeftDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
            global.palletize.SysLRParam.LeftDropPos.Y.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterial.Text);


            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;

            Btn_YForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;


            global.posType = PosType.FirstPlatWasteMaterial;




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
                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                {
                    state = TaskState.WORK;
                    ret = global.palletize.XAxisSafeFun(ref err);
                    ret = global.palletize.XAxisSafeWait(ref err);
                    ret = global.palletize.MoveToLeftDrop(ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第一台板废料区异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    state = TaskState.IDEL;
                }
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

            if (state == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            //int Seti = 0;

            CoordSystem coord = global.palletize.SysLRParam.RightPlaInPos[0];
            coord.MX.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMX.Text);
            coord.MZ.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMZ.Text);
            coord.MY.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
            global.palletize.SysLRParam.RightPlaInPos[0] = coord;

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_YForward.Visibility = Visibility.Visible;
            global.posType = PosType.SecondPlatMaterialPlacement;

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
                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                {
                    state = TaskState.WORK;
                    ret = global.palletize.X2AxisSafeFun(ref err);
                    ret = global.palletize.X2AxisSafeWait(ref err);
                    ret = global.palletize.MoveToRightPlatformIn(0, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第二台板置料异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    state = TaskState.IDEL;
                }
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
            if (state == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            //int Seti = 0;
            CoordSystem coord = global.palletize.SysLRParam.RightPlaOutPos[0];
            coord.MX.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMX.Text);
            coord.MY.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
            global.palletize.SysLRParam.RightPlaOutPos[0] = coord;

            Btn_MXNegative.Visibility = Visibility.Visible;
            Btn_MXForward.Visibility = Visibility.Visible;
            Btn_YNegative.Visibility = Visibility.Visible;
            Btn_YForward.Visibility = Visibility.Visible;
            global.posType = PosType.SecondPlatGetMaterial;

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
                if (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize)
                {
                    state = TaskState.WORK;
                    ret = global.palletize.XAxisSafeFun(ref err);
                    ret = global.palletize.XAxisSafeWait(ref err);
                    ret = global.palletize.MoveToRightPlatformOut(0, ref err);
                    if (!ret)
                    {
                        string msg = Lang.T("移动到第二台板取料异常，异常原因:") + Common.Common.GetErrDescription(err);
                        Common.Common.ShowMessageBox(msg);
                    }
                    state = TaskState.IDEL;
                }
            });
            task.Start();
        }

        //第二台板废料区
        private void Btn_SecondPlatWasteMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (state == Seprays.Core.TaskState.WORK)
                return;

            bool ret = CheckCylinderState();
            if (!ret) return;

                global.rightParameter.LeftDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                global.rightParameter.LeftDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                global.rightParameter.LeftDropPos.MY.pos = global.systemParameter.RightCuttingPosition;
                Btn_MXNegative.Visibility = Visibility.Visible;
                Btn_MXForward.Visibility = Visibility.Visible;
            

            global.posType = PosType.SecondPlatWasteMaterial;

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
                state = TaskState.WORK;
                ret = global.palletize.XAxisSafeFun(ref err);
                ret = global.palletize.XAxisSafeWait(ref err);
                ret = global.palletize.MoveToRightDrop(ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到第二台板废料区异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                state = TaskState.IDEL;
            });
            task.Start();
        }

        //出料区位置
        private void Btn_OutputMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (state == Seprays.Core.TaskState.WORK)
                return;
            bool ret = CheckCylinderState();
            if (!ret) return;
            int Seti = 0; bool IsOKNG = true;



                CoordSystem coord = global.palletize.SysLRParam.LeftOutPos[0];
                coord.MX.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                global.palletize.SysLRParam.LeftOutPos[0] = coord;

                Btn_MXNegative.Visibility = Visibility.Visible;
                Btn_MXForward.Visibility = Visibility.Visible;
            //预留逻辑 移栽有 Y轴时启用
            if (global.systemParameter.iAxisMY != -1)
            {
                Btn_YForward.Visibility = Visibility.Visible;
                Btn_YNegative.Visibility = Visibility.Visible;
            }
            else
            {
                Btn_YForward.Visibility = Visibility.Hidden;
                Btn_YNegative.Visibility = Visibility.Hidden;
            }
      


          

            global.posType = PosType.OutputMaterial;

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
                state = TaskState.WORK;
                ret = global.palletize.MoveToPcbaOut(Seti, ref err, IsOKNG);
                //bool ret = global.palletize.PcbaOut(0, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移动到出料区位置异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                state = TaskState.IDEL;
            });
            task.Start();

        }


        //入料轨道宽度
        private void Btn_FeedTrackWidth_Click(object sender, RoutedEventArgs e)
        {
            if (state == Seprays.Core.TaskState.WORK)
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
                state = TaskState.WORK;
                ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
       
                ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, 0, 0.1f, ref err);
      
                ret = global.palletize.FeedTrackWidth(width, ref err);
                if (!ret)
                {
                    string msg = Lang.T("入料调宽移动异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                state = TaskState.IDEL;
            });
            task.Start();
        }

        //出料轨道宽度
        private void Btn_OutputTrackWidth_Click(object sender, RoutedEventArgs e)
        {
            if (state == Seprays.Core.TaskState.WORK)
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
                ret = global.palletize.OutputTrackWidth(width_Out, ref err);
                if (!ret)
                {
                    string msg = Lang.T("出料调宽移动异常，异常原因:") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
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
                default:
                    return "0";
            }
        }

        private void EnabelButton(bool isEnabel)
        {
            Btn_Save.IsEnabled = isEnabel;
            Btn_SaveDefault.IsEnabled = isEnabel;
            Btn_Exit.IsEnabled = isEnabel;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Save_Click(object sender, RoutedEventArgs e)
        {
            EnabelButton(false);
            try
            {
                bool ret = true;
                if ((bool)rb_CPK_Left.IsChecked == true)
                {
                    CpkFlowData(true);
                }
                else
                {
                    CpkFlowData(false);
                }

    

                    //检测基板板宽、出板板宽、靠板距离
                    float width = Convert.ToSingle(Tb_PCBWidth.Text);
                    float width_Out = Convert.ToSingle(Tb_OutPCBWidth.Text);
                    float LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);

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
                    if (LeanAgainstDst < 0)
                    {
                        string msg = Lang.T("靠板距离不能小于0,请确认！");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }

                    if (Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text) > global.systemParameter.LeftCoverSafePos && global.systemParameter.CoverPlate)
                    {
                        string msg = Lang.T("第一台板置料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    if (Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text) > global.systemParameter.LeftCoverSafePos && global.systemParameter.CoverPlate)
                    {
                        string msg = Lang.T("第一台板取料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    if (global.RPlat != null)
                    {
                        if (Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text) > global.systemParameter.RightCoverSafePos && global.systemParameter.CoverPlate)
                        {
                            string msg = Lang.T("第二台板置料位置台板Y轴坐标设置有误，请确认。");
                            Common.Common.ShowMessageBox(msg);
                            return;
                        }
                        if (Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text) > global.systemParameter.RightCoverSafePos && global.systemParameter.CoverPlate)
                        {
                            string msg = Lang.T("第二台板取料位置台板Y轴坐标设置有误，请确认。");
                            Common.Common.ShowMessageBox(msg);
                            return;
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



                    //bool ret = global.palletize.SetPcbWith(global.leftParameter.PcbSpeed, global.leftParameter.SlowSpeed, global.leftParameter.DecTime, global.leftParameter.SlowTime,
                    //    global.leftParameter.PCBWidth, global.leftParameter.OutPCBWidth, global.leftParameter.LeanAgainstDst, ref err);
                    //if (!ret)
                    //{
                    //    Common.Common.ShowMessageBox(System.Windows.Application.Current.Resources["CONVEYOR_DATA_SAVE_ERR"] as string);
                    //    return;
                    //}

                    //入料点位置
                    CoordSystem coord = new CoordSystem();
                    AxisPos axis = new AxisPos();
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

                    coord.vacuumNum = GetVacuumList(global.systemParameter.VacuumGroupQty);
                    global.leftParameter.PosIn = coord;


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
                        coord.vacuumNum = GetVacuumList(global.systemParameter.VacuumGroupQty);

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
                        axis.num = global.systemParameter.iAxisMX2;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMX.Text);
                        axis.enable = true;
                        coord.MX = axis;
                        axis.num = global.systemParameter.iAxisMZ2;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;
                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                        axis.enable = true;
                        coord.Y = axis;
                        coord.vacuumNum = GetVacuumList(global.systemParameter.OutVacuumGroupQty);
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
                        axis.num = global.systemParameter.iAxisMX2;
                        axis.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMZ2;
                        axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = global.systemParameter.LeftCuttingPosition;
                        axis.enable = true;
                        coord.Y = axis;

                        coord.vacuumNum = "1";
                        global.leftParameter.LeftDropPos = coord;
                    }

                    //出料位置 LeftOutPos
                    {
                        axis.num = global.systemParameter.iAxisMX2;
                        axis.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                        axis.enable = true;
                        coord.MX = axis;

                        axis.num = global.systemParameter.iAxisMZ2;
                        axis.pos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                        axis.enable = true;
                        coord.MZ = axis;

                        axis.num = global.systemParameter.iAxisY1;
                        axis.pos = 0;
                        axis.enable = false;
                        coord.Y = axis;


                        coord.vacuumNum = GetVacuumList(global.systemParameter.OutVacuumGroupQty);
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
                    global.leftParameter.PCBWidth = Convert.ToSingle(Tb_PCBWidth.Text);
                    global.leftParameter.LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);
                    global.leftParameter.OutPCBWidth = Convert.ToSingle(Tb_OutPCBWidth.Text);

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
                            coord.vacuumNum = GetVacuumList(global.systemParameter.VacuumGroupQty);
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
                            axis.num = global.systemParameter.iAxisMX2;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMX.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMZ2;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMZ.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisY2;
                            axis.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                            axis.enable = true;
                            coord.Y = axis;
                            coord.vacuumNum = GetVacuumList(global.systemParameter.OutVacuumGroupQty);
                        if (global.leftParameter.RightPlaOutPos == null || global.leftParameter.RightPlaOutPos.Count == 0)
                            {
                                global.leftParameter.RightPlaOutPos.Add(coord);
                            }
                            else if (global.leftParameter.RightPlaOutPos.Count > 0)
                            {
                                global.leftParameter.RightPlaOutPos[0] = coord;
                            }

                        }
                        //第一台板废料
                        {
                            axis.num = global.systemParameter.iAxisMX2;
                            axis.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMZ2;
                            axis.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisY2;
                            axis.pos = global.systemParameter.RightCuttingPosition;
                            axis.enable = true;
                            coord.Y = axis;
                            coord.vacuumNum = "1";
                            global.leftParameter.RightDropPos = coord;

                        }
                        //出料位置 LeftOutPos
                        {
                            axis.num = global.systemParameter.iAxisMX2;
                            axis.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                            axis.enable = true;
                            coord.MX = axis;

                            axis.num = global.systemParameter.iAxisMZ2;
                            axis.pos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                            axis.enable = true;
                            coord.MZ = axis;

                            axis.num = global.systemParameter.iAxisY2;
                            axis.pos = 0;
                            axis.enable = false;
                            coord.Y = axis;
                            coord.vacuumNum = GetVacuumList(global.systemParameter.OutVacuumGroupQty);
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

                    global.palletize.FeedTrackWidth(width, ref err);
                    global.palletize.OutputTrackWidth(width_Out, ref err);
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

                    Common.Common.SaveProductData(true);
                    if (global.Machine.currMachineState == MachineState.OPERATE)
                    {
                        global.Machine.SetMachineState(MachineState.STANDBY);
                    }
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("保存成功"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                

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

        private void CpkFlowData(bool IsLeft)
        {
            if (IsLeft)
            {

                global.systemParameter.LMeasureCount = tx_MeasureCount.Text;
                global.systemParameter.LPrecision = tx_Precision.Text;
                global.systemParameter.CompanyName = tx_CompanyName.Text;
                global.systemParameter.LCpkAssessmentCriteria = tx_CpkAssessmentCriteria.Text;
                global.systemParameter.LGrayImageCount = tx_GrayImageCount.Text;
                global.systemParameter.LCCD_Timer = CCD_Timer.Text;
                global.systemParameter.Character = tx_Character.Text;
                global.systemParameter.IndustryTitle = tx_IndustryTitle.Text;
                global.systemParameter.ApprovingAuthority = tx_ApprovingAuthority.Text;
                global.systemParameter.MeasurementPersonnel = tx_MeasurementPersonnel.Text;


            }
            else
            {
                //global.systemParameter.RPckParam.MeasureCount = tx_MeasureCount.Text;
                //global.systemParameter.RPckParam.Precision = tx_Precision.Text;
                //global.systemParameter.RPckParam.CompanyName = tx_CompanyName.Text;
                //global.systemParameter.RPckParam.CpkAssessmentCriteria = tx_CpkAssessmentCriteria.Text;
                //global.systemParameter.RPckParam.GrayImageCount = tx_GrayImageCount.Text;
                //global.systemParameter.RPckParam.CCD_Timer = CCD_Timer.Text;
                //global.systemParameter.RPckParam.Character = tx_Character.Text;
                //global.systemParameter.RPckParam.IndustryTitle = tx_IndustryTitle.Text;
                //global.systemParameter.RPckParam.ApprovingAuthority = tx_ApprovingAuthority.Text;
                //global.systemParameter.RPckParam.MeasurementPersonnel = tx_MeasurementPersonnel.Text;

                global.systemParameter.RMeasureCount = tx_MeasureCount.Text;
                global.systemParameter.RPrecision = tx_Precision.Text;
                global.systemParameter.CompanyName = tx_CompanyName.Text;
                global.systemParameter.RCpkAssessmentCriteria = tx_CpkAssessmentCriteria.Text;
                global.systemParameter.RGrayImageCount = tx_GrayImageCount.Text;
                global.systemParameter.RCCD_Timer = CCD_Timer.Text;
                global.systemParameter.Character = tx_Character.Text;
                global.systemParameter.IndustryTitle = tx_IndustryTitle.Text;
                global.systemParameter.ApprovingAuthority = tx_ApprovingAuthority.Text;
                global.systemParameter.MeasurementPersonnel = tx_MeasurementPersonnel.Text;

            }

            Common.Common.SaveSystemData();
        }
        /// <summary>
        /// 真空列表转换
        /// </summary>
        /// <param name="vacuum"></param>
        /// <returns></returns>
        private string GetVacuumList (int vacuum)
        {
            string list = string.Empty;
            for(int i=0;i< vacuum;i++)
            {
                if (i == vacuum - 1)
                {
                    list += (i + 1).ToString() ;
                }
                else
                {
                    list += (i + 1).ToString() + ",";
                }
            }
            return list;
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
                CoordSystem coord;
                int[] axisArr = new int[2];
                switch (global.posType)
                {
                    
                    //入料点
                    case PosType.FeedPointPos:
           
                            if (!global.motion.IsStop(global.systemParameter.iAxisMX, ref axisIsStop, ref err)) goto ERR;
                            if (!axisIsStop)
                            {
                                err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                                goto ERR;
                            }
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FeedPointPosMX.Text = curpos.ToString("f3");
                            //  global.palletize.SysLRParam.PosIn.MX.pos = Convert.ToSingle(Tb_FeedPointPosMX.Text);
                        
                        break;
                    ///第一置料点
                    case PosType.FirstPlatMaterialPlacement:
       
                             axisArr = new int[] { global.systemParameter.iAxisMX, global.systemParameter.iAxisY1 };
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
                            if (global.systemParameter.iAxisMY == -1)
                            {
                                coord.MY.num = global.systemParameter.iAxisMY;
                                coord.MY.pos = 0;
                                coord.MY.enable = false;

                                coord.Y.num = global.systemParameter.iAxisY1;
                                coord.Y.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                                coord.Y.enable = true;
                            }
                            else
                            {
                                coord.MY.num = global.systemParameter.iAxisMY;
                                coord.MY.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                                coord.MY.enable = true;

                                coord.Y.num = global.systemParameter.iAxisY1;
                                coord.Y.pos = 0;
                                coord.Y.enable = false;
                            }
                            // global.palletize.SysLRParam.LeftPlaInPos[0] = coord;
                        
                        break;
                    ///第一取料位
                    case PosType.FirstPlatGetMaterial:
             
                            axisArr =new int[] { global.systemParameter.iAxisMX2, global.systemParameter.iAxisY1 };
                            if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                            if (!axisIsStop)
                            {
                                err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                                goto ERR;
                            }
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX2;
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

                            //coord.MY.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);

                            if (global.systemParameter.iAxisMY == -1)
                            {
                                coord.MY.num = global.systemParameter.iAxisMY;
                                coord.MY.pos = 0;
                                coord.MY.enable = false;
                                //判定平台最大位置

                                coord.Y.num = global.systemParameter.iAxisY1;
                                coord.Y.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                                coord.Y.enable = true;
                            }
                            else
                            {
                                coord.MY.num = global.systemParameter.iAxisMY;
                                coord.MY.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                                coord.MY.enable = true;

                                coord.Y.num = global.systemParameter.iAxisY1;
                                coord.Y.pos = 0;
                                coord.Y.enable = false;
                            }


                            //    global.palletize.SysLRParam.LeftPlaOutPos[0] = coord;
                        
                        break;
                    ///第一废料点
                    case PosType.FirstPlatWasteMaterial:
                       
                            if (!global.motion.IsStop(global.systemParameter.iAxisMX2, ref axisIsStop, ref err)) goto ERR;
                            if (!axisIsStop)
                            {
                                err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                                goto ERR;
                            }
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX2;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_FirstPlatWasteMaterialMX.Text = curpos.ToString("f3");
                            //   global.palletize.SysLRParam.LeftDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                            if (global.palletize.SysLRParam.LeftDropPos.MY.enable)
                            {
                                //global.palletize.SysLRParam.LeftDropPos.MY.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMY.Text);
                            }

                            //  global.palletize.SysLRParam.LeftDropPos.Y.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterial.Text);
                        

                        break;
                    ///第二置料位
                    case PosType.SecondPlatMaterialPlacement:
                       
                             axisArr = new int[] { global.systemParameter.iAxisMX, global.systemParameter.iAxisY2, };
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
                            //  global.palletize.SysLRParam.RightPlaInPos[0] = coord;
                        

                        break;
                    ///第二取料点
                    case PosType.SecondPlatGetMaterial:
                       
                             axisArr = new int[] { global.systemParameter.iAxisMX2, global.systemParameter.iAxisY2 };
                            if (!Common.Common.AxisIsStop(axisArr, ref axisIsStop, ref err)) goto ERR;
                            if (!axisIsStop)
                            {
                                err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                                goto ERR;
                            }
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX2;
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
                            //   global.palletize.SysLRParam.RightPlaOutPos[0] = coord;
                        

                        break;
                    /////第二废料点
                    //case PosType.SecondPlatWasteMaterial:
                        
                    //        if (!global.motion.IsStop(global.systemParameter.iAxisMX, ref axisIsStop, ref err)) goto ERR;
                    //        if (!axisIsStop)
                    //        {
                    //            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                    //            goto ERR;
                    //        }
                    //        curpos = 0;
                    //        nAxis = global.systemParameter.iAxisMX;
                    //        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                    //       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //        Tb_SecondPlatWasteMaterialMX.Text = curpos.ToString("f3");
                    //        //global.palletize.SysLRParam.RightDropPos.MX.pos = Convert.ToSingle(Tb_SecondPlatWasteMaterialMX.Text);

                    //        //global.palletize.SysLRParam.RightDropPos.Y.pos = Convert.ToSingle(Tb_SecondPlatWasteMaterial.Text);
                        

                    //    break;
                    ///出料位置
                    case PosType.OutputMaterial:
                        
                            if (!global.motion.IsStop(global.systemParameter.iAxisMX2, ref axisIsStop, ref err)) goto ERR;
                            if (!axisIsStop)
                            {
                                err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                                goto ERR;
                            }
                            curpos = 0;
                            nAxis = global.systemParameter.iAxisMX2;
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            Tb_OutputMaterialMX.Text = curpos.ToString("f3");
                            coord = global.palletize.SysLRParam.LeftOutPos[0];
                            coord.MX.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                            //   global.palletize.SysLRParam.LeftOutPos[0] = coord;
                        

                        break;
                    //入料轨道宽度
                    case PosType.FeedTrackWidth:
                        if (global.Management.EnablePLC)
                        {
                            if (!global.plc.IsStop(global.systemParameter.iAxisIY, ref axisIsStop, ref err)) goto ERR;
                        }
                        else
                        {
                            if (!global.motion.IsStop(global.systemParameter.iAxisIY, ref axisIsStop, ref err)) goto ERR;
                        }
                        if (!axisIsStop)
                        {
                            err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                            goto ERR;
                        }
                        curpos = 0;
                        nAxis = global.systemParameter.iAxisIY;
                        if (global.Management.EnablePLC)
                        {
                            ret = global.plc.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            Tb_PCBWidth.Text = curpos.ToString("f3");
                        }
                        else
                        {
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                            Tb_PCBWidth.Text = (curpos + global.systemParameter.HomeOffset_IY).ToString("f3") ;
                        }
                 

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
                        if (global.Management.EnablePLC)
                        {
                            ret = global.plc.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        else
                        {
                            ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        Tb_OutPCBWidth.Text = curpos.ToString("f3");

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

        private void Btn_AxisZSet_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ret = true, axisIsStop = false;
                float curpos = 0;
                int nAxis; CoordSystem coord;
                // 判断轴是否停止
                if (!global.motion.IsStop(global.systemParameter.iAxisMZ, ref axisIsStop, ref err)) goto ERR;
                if (!axisIsStop)
                {
                    err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                    goto ERR;
                }
                if(global.systemParameter.iAxisMZ2!=-1)
                {
                    if (!global.motion.IsStop(global.systemParameter.iAxisMZ2, ref axisIsStop, ref err)) goto ERR;
                    if (!axisIsStop)
                    {
                        err = (int)SystemErr.Err_Palletize_SetAxisPos_Failed;
                        goto ERR;
                    }
                }

                switch (global.posType)
                {
                    case PosType.TransportPos:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_FeedPointPosMZ.Text = curpos.ToString("f3");
                        //    global.palletize.SysLRParam.PosIn.MZ.pos = Convert.ToSingle(Tb_FeedPointPosMZ.Text);
                        break;

                    case PosType.FeedPointPos:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_FeedPointPosMZ.Text = curpos.ToString("f3");
                        //    global.palletize.SysLRParam.PosIn.MZ.pos = Convert.ToSingle(Tb_FeedPointPosMZ.Text);
                        break;

                    ///第一置料位置
                    case PosType.FirstPlatMaterialPlacement:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_FirstPlatMaterialPlacementMZ.Text = curpos.ToString("f3");
                        coord = global.palletize.SysLRParam.LeftPlaInPos[0];
                        coord.MX.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMX.Text);
                        coord.MZ.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMZ.Text);
                        if (coord.MY.enable)
                        {
                            coord.MY.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                        }
                        else
                        {
                            coord.Y.pos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                        }
                        //    global.palletize.SysLRParam.LeftPlaInPos[0] = coord;



                        break;
                    //第一取料位置
                    case PosType.FirstPlatGetMaterial:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ2;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_FirstPlatGetMaterialMZ.Text = curpos.ToString("f3");
                        coord = global.palletize.SysLRParam.LeftPlaOutPos[0];
                        coord.MX.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMX.Text);
                        coord.MZ.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);
                        if (coord.MY.enable)
                        {
                            coord.MY.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                        }
                        else
                        {
                            coord.Y.pos = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                        }

                        //    global.palletize.SysLRParam.LeftPlaOutPos[0] = coord;


                        break;
                    ///第一废料位置
                    case PosType.FirstPlatWasteMaterial:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ2;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_PlatWasteMaterialMZ.Text = curpos.ToString("f3");
                        //global.palletize.SysLRParam.LeftDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                        //global.palletize.SysLRParam.LeftDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                        //global.palletize.SysLRParam.LeftDropPos.Y.pos = global.systemParameter.LeftCuttingPosition;


                        break;
                    ///第二置料位置
                    case PosType.SecondPlatMaterialPlacement:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_SecondPlatMaterialPlacementMZ.Text = curpos.ToString("f3");

                        coord = global.palletize.SysLRParam.RightPlaInPos[0];
                        coord.MX.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMX.Text);
                        coord.MZ.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMZ.Text);
                        if (coord.MY.enable)
                        {
                            coord.MY.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
                        }
                        else
                        {
                            coord.Y.pos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
                        }
                        //    global.palletize.SysLRParam.RightPlaInPos[0] = coord;


                        break;
                    ///第二取料位置
                    case PosType.SecondPlatGetMaterial:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ2;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_SecondPlatGetMaterialMZ.Text = curpos.ToString("f3");
                        coord = global.palletize.SysLRParam.RightPlaOutPos[0];
                        coord.MX.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMX.Text);
                        coord.MZ.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialMZ.Text);
                        if (coord.MY.enable)
                        {
                            coord.MY.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                        }
                        else
                        {
                            coord.Y.pos = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                        }
                        //   global.palletize.SysLRParam.RightPlaOutPos[0] = coord;


                        break;
                    //第二废料位置
                    case PosType.SecondPlatWasteMaterial:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ2;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_PlatWasteMaterialMZ.Text = curpos.ToString("f3");
                        //global.palletize.SysLRParam.RightDropPos.MX.pos = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                        //global.palletize.SysLRParam.RightDropPos.MZ.pos = Convert.ToSingle(Tb_PlatWasteMaterialMZ.Text);
                        //global.palletize.SysLRParam.RightDropPos.MY.pos = global.systemParameter.RightCuttingPosition;


                        break;
                    ///出料位置
                    case PosType.OutputMaterial:

                        curpos = 0;
                        nAxis = global.systemParameter.iAxisMZ2;
                        ret = global.motion.GetPosition(nAxis, ref curpos, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        Tb_OutputMaterialMZ.Text = curpos.ToString("f3");
                        coord = global.palletize.SysLRParam.LeftOutPos[0];
                        coord.MX.pos = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                        coord.MZ.pos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                        //    global.palletize.SysLRParam.LeftOutPos[0] = coord;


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


            return Convert.ToSingle((isFirst ? Tb_FirstPlatMaterialPlacementMZ : Tb_SecondPlatMaterialPlacementMZ).Text);

        }

        /// <summary>
        /// 获取当前取料Z轴位置
        /// </summary>
        /// <param name="isFirst">是否第一台板</param>
        /// <returns></returns>
        private float GetGetMaterialMzPos(bool isFirst)
        {

            return Convert.ToSingle((isFirst ? Tb_FirstPlatGetMaterialMZ : Tb_SecondPlatGetMaterialMZ).Text);

        }

        /// <summary>
        /// 获取出料Z轴位置
        /// </summary>
        /// <returns></returns>
        private float GetOutputTrackWidth()
        {

            return Convert.ToSingle(Tb_OutputMaterialMZ.Text);

        }
        /// <summary>
        /// 获取对应类型Z轴坐标
        /// </summary>
        /// <param name="pos"></param>
        /// <returns></returns>
        private void GetMZPos(PosType type ,ref float pos,ref float decPos)
        {
            pos = 0;
            decPos = 0;
            try
            {
                switch (type)
                {
                    case PosType.FeedPointPos:
                        pos = Convert.ToSingle( Tb_FeedPointPosMZ.Text);
                        decPos = global.systemParameter.PcbUpDecPos_MZ;
                        break;
                    case PosType.FirstPlatMaterialPlacement:
                        pos = GetMaterialPlacementMZPos(true);
                        decPos = global.systemParameter.PcbPutDecPos_MZ;
                        //curpos = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMZ.Text);
                        break;
                    case PosType.FirstPlatGetMaterial:
                        pos = GetGetMaterialMzPos(true);
                        decPos = global.systemParameter.PcbTakeDecPos_MZ;
                        //curpos = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);
                        break;
                    case PosType.FirstPlatWasteMaterial:
                        pos = Convert.ToSingle( Tb_PlatWasteMaterialMZ.Text);
                        decPos = pos;
                        break;
                    case PosType.SecondPlatMaterialPlacement:
                        pos = GetMaterialPlacementMZPos(false);
                        decPos = global.systemParameter.PcbPutDecPos_MZ;
                        // curpos = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMZ.Text);
                        break;
                    case PosType.SecondPlatGetMaterial:
                        pos = GetGetMaterialMzPos(false);
                        decPos = global.systemParameter.PcbTakeDecPos_MZ;
                        break;
                    case PosType.SecondPlatWasteMaterial:
                        pos = Convert.ToSingle( Tb_PlatWasteMaterialMZ.Text);
                        decPos = pos;
                        break;
                    case PosType.OutputMaterial:
                        pos = GetOutputTrackWidth();
                        decPos = global.systemParameter.PcbDownDecPos_MZ;
                        // curpos = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                        break;
                    default:
                        break;
                }
            }
            catch { }

            return ;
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

        //移栽Z轴上升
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


        //移栽Z轴下降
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
                GetMZPos(global.posType,ref curpos,ref decPos);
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
        bool FeedMaterialFlag = false;
        bool flag = false;
        private void Btn_FeedVacuumAdsorption_Click(object sender, RoutedEventArgs e)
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
                    Btn_FeedVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            

        }


        //废料吸附
        int WasteMaterialVacuumAdsorptionStatus = 1;
        private void Btn_WasteMaterialVacuumAdsorption_Click(object sender, RoutedEventArgs e)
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

        //基板吸附
        int OutputMaterialVacuumAdsorptionStatus = 1;
        bool OutputMaterialFlag = false;
        private void Btn_OutputMaterialVacuumAdsorption_Click(object sender, RoutedEventArgs e)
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
                    Btn_OutputMaterialVacuumAdsorption.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                }
            

        }

        //入料传送
        int FeedTurnStatus = 1;
        private void Btn_FeedTurn_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        int nAxis = global.systemParameter.iAxisIX;
                        FeedTurnStatus = 2;
                        Btn_FeedTurn.IsEnabled = false;
                        Btn_FeedTurn.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        global.palletize.MoveFeedingTrack(true, ref err);
                        Btn_FeedTurn.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        Btn_FeedTurn.IsEnabled = true;
                        FeedLeanAgainstStatus = 2;
                        Btn_FeedLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                    });
                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Z轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

        //出料输送
        int OutputMaterialTurnStatus = 1;
        private void Btn_OutputMaterialTurn_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    this.Dispatcher.Invoke(() =>
                    {
                            int nAxis = global.systemParameter.iAxisOX;
                            if (OutputMaterialTurnStatus == 1)
                            {
                                OutputMaterialTurnStatus = 2;
                                Btn_OutputMaterialTurn.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                                global.palletize.MoveOutTrack(true, ref err);
                            }
                            else
                            {
                                OutputMaterialTurnStatus = 1;
                                Btn_OutputMaterialTurn.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                                global.palletize.MoveOutTrack(false, ref err);
                            }
                        });
                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Z轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

        int FeedLeanAgainstStatus = 1;

        //入料整料靠板  夹紧动作 放松动作
        private void Btn_FeedLeanAgainst_Click(object sender, RoutedEventArgs e)
        {
            if (_taskState == TaskState.WORK) return;
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    float pcbWidth = 0f;
                    //float pcbWidth = global.systemParameter.PCBWidth;
                    float value = 0f;
                    this.Dispatcher.Invoke(() =>
                    {
                        pcbWidth = Convert.ToSingle(Tb_PCBWidth.Text);
                        value = Convert.ToSingle(Tb_LeanAgainstDst.Text);
                    });

                    if (FeedLeanAgainstStatus == 1)
                    {
                        FeedLeanAgainstStatus = 2;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                        });
                        err = 0;
                       bool ret =  global.palletize. FeedLeanAgainst( true, ref  err);
                    }
                    else
                    {
                        FeedLeanAgainstStatus = 1;
                        this.Dispatcher.Invoke(() =>
                        {
                            Btn_FeedLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        });
                        err = 0;
                        bool ret = global.palletize.FeedLeanAgainst(false, ref err);
                    }

                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

        //左压板上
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
            Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                global.LPlat.CoverUp(ref err);
            });
            task.Start();
        }

        //左压板下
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
            Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                global.LPlat.CoverDown(ref err);
            });
            task.Start();

        }

        //左压板  开关盖板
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
            float pos = 0f;
            if (global.systemIO.Axis.iAxisY1.Index != -1)
            {
                global.motion.GetPosition(global.systemIO.Axis.iAxisY1.Index, ref pos, ref err);
                if (pos > global.systemParameter.LeftCoverSafePos) 
                {
                    MessageBox.Show(Lang.T("平台Y轴没在安全位,不能打开盖板"));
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
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    if (global.LPlat.CoverClose(ref err))
                    {
                        global.LPlat.CoverDown(ref err);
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
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    if (global.LPlat.CoverUp(ref err))
                    {
                        global.LPlat.CoverOpen(ref err);
                    }
                });
                task.Start();
            }
        }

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
            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                //判断右台板状态
                if (global.RPlat != null && global.RPlat.CurrPlatPos == PlatPos.SafePos)
                {
                    global.LPlat.MoveToWork(ref err);
                    //平台状态设置 必须
                    global.CurrPlat = global.LPlat;

                }
            });
            task.Start();
        }

        private void Btn_PlatenOut_Click(object sender, RoutedEventArgs e)
        {
            if (global.LPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
            {
                return;
            }
            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                global.LPlat.MoveToSafe(false, ref err);

            });
            task.Start();
            Btn_LeftPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_LeftPlaten.Tag = 1;
            Btn_LeftPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 120));
            Btn_LeftPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
        }


        //右压板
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
            float pos = 0f;
            if (global.systemIO.Axis.iAxisY2.Index != -1)
            {
                global.motion.GetPosition(global.systemIO.Axis.iAxisY2.Index, ref pos, ref err);
                if (pos > global.systemParameter.RightCoverSafePos)
                {
                    MessageBox.Show(Lang.T("平台Y轴没在安全位,不能打开盖板"));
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
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    if (global.RPlat.CoverClose(ref err))
                    {
                        global.RPlat.CoverDown(ref err);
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
                    if (!LiftMZAndCylindersSync(ref err)) return;
                    if (global.RPlat.CoverUp(ref err))
                    {
                        global.RPlat.CoverOpen(ref err);
                    }
                });
                task.Start();
            }
        }

        //右压板上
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
            Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                global.RPlat.CoverUp(ref err);
            });
            task.Start();
        }

        //右压板下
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
            Btn_RightPlaten.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                global.RPlat.CoverDown(ref err);
            });
            task.Start();
        }
        //右压板出料 移动到等待位
        private void Btn_RightPlatenOut_Click(object sender, RoutedEventArgs e)
        {
            if (global.RPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (global.RPlat.CurrPlatPos == PlatPos.SafePos)
            {
                Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                return;
            }
            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                global.RPlat.MoveToSafe(false,ref err);
            });
            task.Start();
            Btn_RightPlatenUp.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            Btn_RightPlatenDown.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));

        }

        //右压板入料
        private void Btn_RightPlatenIn_Click(object sender, RoutedEventArgs e)
        {
            if (global.RPlat.DevParameter.State == TaskState.WORK)
            {
                return;
            }
            if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
            {
                return;
            }


            Task task = new Task(() =>
            {
                if (!LiftMZAndCylindersSync(ref err)) return;
                if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                {
                    global.RPlat.MoveToWork(ref err);
                    //平台状态设置 必须
                    global.CurrPlat = global.RPlat;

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

        //入料气缸下降
        private void Btn_PcbInDown_Click(object sender, RoutedEventArgs e)
        {
            //判断移载Z轴当前位置
            float pos = Convert.ToSingle(Tb_Curpos_MZ.Text);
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

        //出料下降
        private void Btn_PcbOutDown_Click(object sender, RoutedEventArgs e)
        {
            //判断移载Z轴当前位置（双移载模式检查MZ2，单移载检查MZ）
            float pos = (global.PType == Seprays.Model.Enum.PalletizeType.Double_Palletize && global.systemParameter.iAxisMZ2 != -1)
                ? Convert.ToSingle(Tb_Curpos_MZ2.Text)
                : Convert.ToSingle(Tb_Curpos_MZ.Text);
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
        /// 出料吸附测试
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.DialogResult dialog = System.Windows.Forms.MessageBox.Show(Lang.T("请确认是否进行出料清料动作"), Lang.T("清料提示"), System.Windows.Forms.MessageBoxButtons.OKCancel);
            if (dialog == System.Windows.Forms.DialogResult.OK)
            {
                bool ret = global.palletize.PcbaOutTask(0,0,false, ref err);
                if (!ret)
                {
                    string msg = Lang.T("移载出料清料失败,异常信息：") + Common.Common.GetErrDescription(err);
                    ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg);
                    return;
                }
            }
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


        private void SavePcbWidth() {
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
                //检测靠板距离
                //float width = Convert.ToSingle(Tb_PCBWidth.Text);
                //float width_Out = Convert.ToSingle(Tb_OutPCBWidth.Text);
                float LeanAgainstDst = Convert.ToSingle(Tb_LeanAgainstDst.Text);

                
                if (LeanAgainstDst < 0)
                {
                    string msg = Lang.T("靠板距离不能小于0,请确认！");
                    Common.Common.ShowMessageBox(msg);
                    return;
                }

           
                    if (Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text) > global.systemParameter.LeftCoverSafePos && global.systemParameter.CoverPlate)
                    {
                        string msg = Lang.T("第一台板置料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }
                    if (Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text) > global.systemParameter.LeftCoverSafePos && global.systemParameter.CoverPlate)
                    {
                        string msg = Lang.T("第一台板取料位置台板Y轴坐标设置有误，请确认。");
                        Common.Common.ShowMessageBox(msg);
                        return;
                    }

                    if (global.RPlat != null)
                    {
                        if (Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text) > global.systemParameter.RightCoverSafePos && global.systemParameter.CoverPlate)
                        {
                            string msg = Lang.T("第二台板置料位置台板Y轴坐标设置有误，请确认。");
                            Common.Common.ShowMessageBox(msg);
                            return;
                        }
                        if (Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text) > global.systemParameter.RightCoverSafePos && global.systemParameter.CoverPlate)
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
                    //global.systemParameter.WorkPos_MX = Convert.ToSingle(Tb_FeedPointPosMX.Text);
                    global.systemParameter.PcbInPos_MX = Convert.ToSingle(Tb_FeedPointPosMX.Text);
                    global.systemParameter.PcbPutPos_MX = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMX.Text);
                    global.systemParameter.PcbTakePos_MX = Convert.ToSingle(Tb_FirstPlatGetMaterialMX.Text);
                    global.systemParameter.PcbPutPos2_MX = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMX.Text);
                    global.systemParameter.PcbTakePos2_MX = Convert.ToSingle(Tb_SecondPlatGetMaterialMX.Text);
                    global.systemParameter.WastePos_MX = Convert.ToSingle(Tb_FirstPlatWasteMaterialMX.Text);
                    global.systemParameter.PcbOutPos_MX = Convert.ToSingle(Tb_OutputMaterialMX.Text);
                    //global.systemParameter.PcbOutCompensate_MX = Convert.ToSingle(Tbx_PcbOutCompensate_MX.Text);

                    //移栽Y   待定
                    global.systemParameter.PcbPutPos_MY = Convert.ToSingle(Tb_FirstPlatMaterialPlacementY.Text);
                    global.systemParameter.PcbTakePos_MY = Convert.ToSingle(Tb_FirstPlatGetMaterialY.Text);
                    global.systemParameter.PcbPutPos2_MY = Convert.ToSingle(Tb_SecondPlatMaterialPlacementY.Text);
                    global.systemParameter.PcbTakePos2_MY = Convert.ToSingle(Tb_SecondPlatGetMaterialY.Text);
                    global.systemParameter.WastePos_MY = Convert.ToSingle(Tb_FirstPlatWasteMaterial.Text);

                    //移栽Z
                    //global.systemParameter.WorkPos_MZ = Convert.ToSingle(Tbx_WorkPos_MZ.Text);
                    global.systemParameter.PcbInPos_MZ = Convert.ToSingle(Tb_FeedPointPosMZ.Text);
                //第一台板置料
                    global.systemParameter.PcbPutPos_MZ = Convert.ToSingle(Tb_FirstPlatMaterialPlacementMZ.Text);
                global.systemParameter.PcbPutPos2_MZ = Convert.ToSingle(Tb_SecondPlatMaterialPlacementMZ.Text);  

                global.systemParameter.PcbTakePos_MZ = Convert.ToSingle(Tb_FirstPlatGetMaterialMZ.Text);
                global.systemParameter.PcbTakePos2_MZ = Convert.ToSingle(Tb_SecondPlatGetMaterialMZ.Text);
                global.systemParameter.PcbOutPos_MZ = Convert.ToSingle(Tb_OutputMaterialMZ.Text);
                    //global.systemParameter.PcbDownDecPos_MZ = Convert.ToSingle(Tbx_PcbDownDecPos_MZ.Text);
                    //global.systemParameter.PcbUpDecPos_MZ = Convert.ToSingle(Tbx_PcbUpDecPos_MZ.Text);
                    //global.systemParameter.PcbPutDecPos_MZ = Convert.ToSingle(Tbx_PcbPutDecPos_MZ.Text);
                    //global.systemParameter.PcbTakeDecPos_MZ = Convert.ToSingle(Tbx_PcbTakeDecPos_MZ.Text);

                    //移栽R
                    //global.systemParameter.WorkPos_MR = Convert.ToSingle(Tbx_WorkPos_MR.Text);
                    //global.systemParameter.PcbInPos_MR = Convert.ToSingle(Tbx_PcbInPos_MR.Text);
                    //global.systemParameter.PcbPutPos_MR = Convert.ToSingle(Tbx_PcbPutPos_MR.Text);
                    //global.systemParameter.PcbTakePos_MR = Convert.ToSingle(Tbx_PcbTakePos_MR.Text);
                    //global.systemParameter.PcbPutPos2_MR = Convert.ToSingle(Tbx_PcbPutPos2_MR.Text);
                    //global.systemParameter.PcbTakePos2_MR = Convert.ToSingle(Tbx_PcbTakePos2_MR.Text);
                    //global.systemParameter.WastePos_MR = Convert.ToSingle(Tbx_WastePos_MR.Text);
                    //global.systemParameter.PcbOutPos_MR = Convert.ToSingle(Tbx_PcbOutPos_MR.Text);
                    //global.systemParameter.SafeLimitPos_MR = Convert.ToSingle(Tbx_SafeLimitPos_MR.Text);

                    //入料轨道X
                    //global.systemParameter.WorkPos_IX = Convert.ToSingle(Tbx_WorkPos_IX.Text);
                    //global.systemParameter.WorkPos2_IX = Convert.ToSingle(Tbx_WorkPos2_IX.Text);
                    //global.systemParameter.WorkPos3_IX = Convert.ToSingle(Tbx_WorkPos3_IX.Text);
                    //global.systemParameter.TransportSpeed_IX = Convert.ToSingle(Tbx_TransportSpeed_IX.Text);
                    //global.systemParameter.DoubleSubstrate_IX = Convert.ToInt32(Tbx_DoubleSubstrate_IX.Text);
                    //global.systemParameter.BackEnable_IX = Convert.ToInt32(Tbx_DoubleSubstrate_IX.Text);
                    //global.systemParameter.OutFirst_IX = Convert.ToInt32(Tbx_OutFirst_IX.Text);


                    global.systemParameter.WorkPos_IY = Convert.ToSingle(Tb_PCBWidth.Text);
                    global.systemParameter.PcbClampPos_IY = Convert.ToSingle(Tb_PCBWidth.Text) - Convert.ToSingle(Tb_LeanAgainstDst.Text);
                    //global.systemParameter.HomeOffset_IY = Convert.ToSingle(Tbx_HomeOffset_IY.Text);


                    global.systemParameter.WorkPos_OY = Convert.ToSingle(Tb_OutPCBWidth.Text);
                    global.systemParameter.PcbClampPos_OY = Convert.ToSingle(Tb_OutPCBWidth.Text) - Convert.ToSingle(Tb_LeanAgainstDst.Text);
                    //global.systemParameter.HomeOffset_OY = Convert.ToSingle(Tbx_HomeOffset_OY.Text);


                    //global.systemParameter.TransportLength_OX = Convert.ToSingle(Tbx_TransportLength_OX.Text);
                    //global.systemParameter.TransportInterval_OX = Convert.ToSingle(Tbx_TransportInterval_OX.Text);
                    //global.systemParameter.TransportSpeed_OX = Convert.ToSingle(Tbx_TransportSpeed_OX.Text);
                
                //    global.systemParameter.Speed_IX = Convert.ToSingle(Tb_PcbSpeed.Text);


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

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }



        /// <summary>
        /// 旋转回零
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_MRGoHome_Click(object sender, RoutedEventArgs e)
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
            //Z轴上升
            global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
            global.motion.WaitAxis(global.systemParameter.iAxisMZ, ref err);

            global.palletize.RAxisSafeHome(ref err);

            MRun = false;
        }

        int OutputLeanAgainstStatus = 1;
        private void Btn_OutPutLeanAgainst_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                lock (plcMoveLock)
                {
                    float value = Convert.ToSingle(Tb_LeanAgainstDst.Text);

                    if (OutputLeanAgainstStatus == 1)
                    {
                        OutputLeanAgainstStatus = 2;
                        Btn_OutPutLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));

                        int dir = -1;
                        if (global.Management.EnablePLC)
                        {
                            global.plc.Move(global.systemParameter.iAxisOY, dir * value, false, ref err);

                            global.plc.WaitAxis(global.systemParameter.iAxisOY, ref err);
                        }
                        //global.plc.Move(nAxis, dir * value, false, ref err);
                    }
                    else
                    {
                        OutputLeanAgainstStatus = 1;
                        Btn_OutPutLeanAgainst.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                        int dir = 1;
                        global.plc.Move(global.systemParameter.iAxisOY, dir * value, false, ref err);

                        global.plc.WaitAxis(global.systemParameter.iAxisOY, ref err);
                    }
                }
            }
            catch
            {
                Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        bool SetPlcIO(string address, Button button)
        {
            return true;
            //SolidColorBrush brush = (SolidColorBrush)button.Background;
            //Color color = (Color)ColorConverter.ConvertFromString(brush.ToString());

            //if (color != Colors.Gray)
            //{
            //    //((DeltaMontion)global.plc).SetOutput(address, 0, ref err);
            //    global.palletize.FeedAllowance(false,ref err);
            //}
            //else
            //{
            //    //((DeltaMontion)global.plc).SetOutput(address, 1, ref err);
            //    global.palletize.FeedAllowance(true, ref err);
            //}
            //return true;
        }

        /// <summary>
        /// 通知入料
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_UpstreamRequestSignalManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            // SetPlcIO(global.systemIO.Output.UpstreamRequestSignalManualSwitch.address, bt_UpstreamRequestSignalManualSwitch);

            SolidColorBrush brush = (SolidColorBrush)bt_UpstreamRequestSignalManualSwitch.Background;
            Color color = (Color)ColorConverter.ConvertFromString(brush.ToString());

            if (color == Color.FromRgb(120, 120, 120))
            {
                //((DeltaMontion)global.plc).SetOutput(address, 0, ref err);
                global.palletize.FeedAllowance(true, ref err);
                bt_UpstreamRequestSignalManualSwitch.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            }
            else
            {
                //((DeltaMontion)global.plc).SetOutput(address, 1, ref err);
                global.palletize.FeedAllowance(false, ref err);
                bt_UpstreamRequestSignalManualSwitch.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            }

        }
        /// <summary>
        /// 出料通知
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_DownstreamOutNotification1ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            //SetPlcIO(global.systemIO.Output.DownstreamOutNotification1ManualSwitch.address, bt_DownstreamOutNotification1ManualSwitch);
            SolidColorBrush brush = (SolidColorBrush)bt_DownstreamOutNotification1ManualSwitch.Background;
            Color color = (Color)ColorConverter.ConvertFromString(brush.ToString());

            if (color == Color.FromRgb(120, 120, 120))
            {
                //((DeltaMontion)global.plc).SetOutput(address, 0, ref err);
               global.motion.SetOutput(global.systemIO.Output.PushOut1.index, 0, ref err);
                bt_DownstreamOutNotification1ManualSwitch.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            }
            else
            {
                //((DeltaMontion)global.plc).SetOutput(address, 1, ref err);
                global.motion.SetOutput(global.systemIO.Output.PushOut1.index, 1, ref err);
                bt_DownstreamOutNotification1ManualSwitch.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            }
         
        }

        private void bt_DownstreamPushNotification1ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            // SetPlcIO(global.systemIO.Output.DownstreamPushNotification1ManualSwitch.address, bt_DownstreamPushNotification1ManualSwitch);

            //((DeltaMontion)global.plc).SetOutput(address, 0, ref err);
            uint io = 0;
                //global.motion.GetOutput(global.systemIO.Input.allowOut1.index, ref io, ref err);
            if(io ==0 )
            {
                bt_DownstreamPushNotification1ManualSwitch.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
            }
            else
            {
                bt_DownstreamPushNotification1ManualSwitch.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
            }
  

            

        }

        private void bt_AllowOutDownstream1ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetPlcIO(global.systemIO.Output.AllowOutDownstream1ManualSwitch.address, bt_AllowOutDownstream1ManualSwitch);
        }

        private void bt_DownstreamOutNotification2ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetPlcIO(global.systemIO.Output.DownstreamOutNotification2ManualSwitch.address, bt_DownstreamOutNotification2ManualSwitch);
        }

        private void bt_DownstreamPushNotification2ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetPlcIO(global.systemIO.Output.DownstreamPushNotification2ManualSwitch.address, bt_DownstreamPushNotification2ManualSwitch);
        }

        private void bt_AllowOutDownstream2ManualSwitch_Click(object sender, RoutedEventArgs e)
        {
            SetPlcIO(global.systemIO.Output.AllowOutDownstream2ManualSwitch.address, bt_AllowOutDownstream2ManualSwitch);
        }

        private void Btn_Test_Click(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// cpk界面初始化
        /// </summary>
        private void CpkData_Initialize()
        {
            bool IsEn = false;
            cpkResult.Clear();

            var resourceDictionaries = Application.Current.Resources.MergedDictionaries;

            foreach (var dict in resourceDictionaries)
            {
                if (dict.Source != null)
                {
                    string path = dict.Source.OriginalString;
                    if (path.Contains("en.xaml"))
                    {
                        IsEn = true;
                    }
                    else if (path.Contains("zh-CN.xaml"))
                    {
                        IsEn = false;
                    }
                }
            }

            if (IsEn)
            {
                for (int i = 0; i < EnColIndex.Length; i++)
                {
                    CpkResult newCpk_Result = new CpkResult
                    {

                        Cpk_RProject = EnColIndex[i],
                        Mark1_X = 0.0,
                        Mark1_Y = 0.0,
                        Mark2_X = 0.0,
                        Mark2_Y = 0.0,
                        X_Distance = 0.0,
                        Y_Distance = 0.0
                    };
                    cpkResult.Add(newCpk_Result);
                }
            }
            else
            {
                for (int i = 0; i < Zh_CnColIndex.Length; i++)
                {
                    CpkResult newCpk_Result = new CpkResult
                    {

                        Cpk_RProject = Zh_CnColIndex[i],
                        Mark1_X = 0.0,
                        Mark1_Y = 0.0,
                        Mark2_X = 0.0,
                        Mark2_Y = 0.0,
                        X_Distance = 0.0,
                        Y_Distance = 0.0
                    };
                    cpkResult.Add(newCpk_Result);
                }
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TabControl tabControl = (TabControl)sender;
            if (tabControl.SelectedIndex == 1)
            {
                if (DataG_Cpk_Result.Items.Count > 1)
                {
                    cpkResult.Clear();
                }
                CpkData_Initialize();
                Rb_CPK_Left_Checked(null, null);
            }
        }

        private void Rb_CPK_Left_Unchecked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TabFlow.SelectedIndex == 1)
                {

                    tx_MeasureCount.Text = global.systemParameter.RMeasureCount;
                    tx_Precision.Text = global.systemParameter.RPrecision;
                    tx_CompanyName.Text = global.systemParameter.CompanyName;
                    tx_CpkAssessmentCriteria.Text = global.systemParameter.RCpkAssessmentCriteria;
                    tx_GrayImageCount.Text = global.systemParameter.RGrayImageCount;
                    CCD_Timer.Text = global.systemParameter.RCCD_Timer;
                    tx_Character.Text = global.systemParameter.Character;
                    tx_IndustryTitle.Text = global.systemParameter.IndustryTitle;
                    tx_ApprovingAuthority.Text = global.systemParameter.ApprovingAuthority;
                    tx_MeasurementPersonnel.Text = global.systemParameter.MeasurementPersonnel;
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

                    tx_MeasureCount.Text = global.systemParameter.LMeasureCount;
                    tx_Precision.Text = global.systemParameter.LPrecision;
                    tx_CompanyName.Text = global.systemParameter.CompanyName;
                    tx_CpkAssessmentCriteria.Text = global.systemParameter.LCpkAssessmentCriteria;
                    tx_GrayImageCount.Text = global.systemParameter.LGrayImageCount;
                    CCD_Timer.Text = global.systemParameter.LCCD_Timer;
                    tx_Character.Text = global.systemParameter.Character;
                    tx_IndustryTitle.Text = global.systemParameter.IndustryTitle;
                    tx_ApprovingAuthority.Text = global.systemParameter.ApprovingAuthority;
                    tx_MeasurementPersonnel.Text = global.systemParameter.MeasurementPersonnel;



                }
            }
            catch (Exception)
            {

            }

        }
        private TaskServiceManager Cpk = new TaskServiceManager();
        private void bt_CpkTest_Click(object sender, RoutedEventArgs e)
        {

            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.BtSt = 3;

            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.rightParameter.BtSt = 3;

            }
            if (rb_CPK_Left.IsChecked == true)
            {
                Cpk.CreateTask(Lang.T("Cpk 测量"), Left_Cpk_Thread);
                Cpk.StartTask();
            }
            else
            {
                Cpk.CreateTask(Lang.T("Cpk 测量"), Right_Cpk_Thread);
                Cpk.StartTask();
            }
        }

        private void Left_Cpk_Thread()
        {

            bool ret = false;
            string msg;
            //int MoErr = 0;
            Common.Common.EnvironmentLights(global.CurrPlat.PlatName, true);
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

   


        }

        private void Right_Cpk_Thread()
        {

            Console.WriteLine("1");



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
            //int startNo = 0, endNo = 0;
            //if (!int.TryParse(Tb_BatchDelStart.Text, out startNo) || startNo < 1)
            //{
            //    MessageBox.Show(Application.Current.Resources["BATCH_DEL_START_ERR"] as string);
            //    return;
            //}
            //if (!int.TryParse(Tb_BatchDelEnd.Text, out endNo) || endNo < 1)
            //{
            //    MessageBox.Show(Application.Current.Resources["BATCH_DEL_END_ERR"] as string);
            //    return;
            //}
            //if (startNo > endNo)
            //{
            //    MessageBox.Show(Application.Current.Resources["BATCH_DEL_END_ERR"] as string);
            //    return;
            //}
            //for (int i = endNo - 1; i >= startNo - 1; i--)
            //{
            //    if (PlaceMaterial.IsSelected && placeMaterialFormDatas.Count > i)
            //    {
            //        // 置料位置设定
            //        placeMaterialFormDatas.RemoveAt(i);
            //    }
            //    else if (TakeMaterial.IsSelected && getMaterialFormDatas.Count > i)
            //    {
            //        // 取料位置设定
            //        getMaterialFormDatas.RemoveAt(i);
            //    }
            //    else if (PutMaterial.IsSelected)
            //    {
            //        // 出料位置设定
            //        if (OKAreaTabItem.IsSelected && OKMaterialFormDatas.Count > i)
            //        {
            //            // OK页
            //            OKMaterialFormDatas.RemoveAt(i);
            //        }
            //        else if (NGAreaTabItem.IsSelected && NGMaterialFormDatas.Count > i)
            //        {
            //            // NG页
            //            NGMaterialFormDatas.RemoveAt(i);
            //        }
            //    }
            //}
            //if (PlaceMaterial.IsSelected)
            //{
            //    ResetPlaceMaterialFormDataNo(ref placeMaterialFormDatas);
            //}
            //else if (TakeMaterial.IsSelected)
            //{
            //    ResetPlaceMaterialFormDataNo(ref getMaterialFormDatas);
            //}
            //else if (PutMaterial.IsSelected)
            //{
            //    if (NGAreaTabItem.IsSelected)
            //    {
            //        ResetDischargingFormDataNo(ref NGMaterialFormDatas);
            //    }
            //    else
            //    {
            //        ResetDischargingFormDataNo(ref OKMaterialFormDatas);
            //    }
            //}
            //DeletePopup.IsOpen = false;
            //RefreshCurPageDataGrid();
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
            //if (GetMaterialDataGrid.SelectedIndex == -1) GetMaterialDataGrid.SelectedIndex = GetMaterialDataGrid.Items.Count - 1;
            //PlaceMaterialFormData data = getMaterialFormDatas[GetMaterialDataGrid.SelectedIndex];

            //for (int i = 0; i < row; i++)
            //{
            //    for (int j = 0; j < col; j++)
            //    {
            //        if (i == 0 && j == 0) continue;
            //        PlaceMaterialFormData tmp = new PlaceMaterialFormData
            //        {
            //            Index = (getMaterialFormDatas.Count + 1).ToString(),
            //            X1 = (double.Parse(data.X1) + j * spaceX).ToString("F3"),
            //            X2 = (double.Parse(data.X2) + j * spaceX).ToString("F3"),
            //            Y1 = (double.Parse(data.Y1) + i * spaceY).ToString("F3"),
            //            Y2 = (double.Parse(data.Y2) + i * spaceY).ToString("F3"),
            //            Z1 = data.Z1,
            //            Z2 = data.Z2,
            //            θ1 = data.θ1,
            //            θ2 = data.θ2,
            //        };
            //        getMaterialFormDatas.Add(tmp);
            //    }
            //}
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
            //int index = 0;
            //DischargingFormData curData = null;
            //if (OKNGTabControl.SelectedIndex == 0)
            //{
            //    if (OKGetMaterialDataGrid.SelectedIndex == -1) OKGetMaterialDataGrid.SelectedIndex = OKGetMaterialDataGrid.Items.Count - 1;
            //    curData = OKMaterialFormDatas[OKGetMaterialDataGrid.SelectedIndex];
            //    index = OKMaterialFormDatas.Count;
            //}
            //else
            //{
            //    if (NGGetMaterialDataGrid.SelectedIndex == -1) NGGetMaterialDataGrid.SelectedIndex = NGGetMaterialDataGrid.Items.Count - 1;
            //    curData = NGMaterialFormDatas[NGGetMaterialDataGrid.SelectedIndex];
            //    index = NGMaterialFormDatas.Count;
            //}
            //// 阵列列表
            //List<DischargingFormData> arrayList = new List<DischargingFormData>();
            //for (int i = 0; i < row; i++)
            //{
            //    for (int j = 0; j < col; j++, index++)
            //    {
            //        if (i == 0 && j == 0) continue;
            //        DischargingFormData tmp = new DischargingFormData
            //        {
            //            Index = index.ToString(),
            //            X = (double.Parse(curData.X) + j * spaceX).ToString("F3"),
            //            Y = (double.Parse(curData.Y) + i * spaceY).ToString("F3"),
            //            Vacuum = curData.Vacuum,
            //            Z = curData.Z,
            //            θ = curData.θ
            //        };
            //        arrayList.Add(tmp);
            //    }
            //}
            //// 添加到对应列表中
            //if (OKNGTabControl.SelectedIndex == 0)
            //{
            //    OKMaterialFormDatas.AddRange(arrayList);
            //}
            //else
            //{
            //    NGMaterialFormDatas.AddRange(arrayList);
            //}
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
            Button[] btnArray = { Btn_vacuum1, Btn_vacuum2, Btn_vacuum3, Btn_vacuum4 };
            CheckBox[] ckbArray = { Cb_vacuum1, Cb_vacuum2, Cb_vacuum3, Cb_vacuum4 };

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
            return curData;
        }

        /// <summary>
        /// 刷新真空数据
        /// </summary>
        private void RefreshCurVacuumData()
        {
            Button[] btnArray = { Btn_vacuum1, Btn_vacuum2, Btn_vacuum3, Btn_vacuum4 };
            CheckBox[] ckbArray = { Cb_vacuum1, Cb_vacuum2, Cb_vacuum3, Cb_vacuum4 };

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
                list = new string[4];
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
            //if (PlaceMaterial.IsSelected || selectDataGridType == DATAGRID_TYPE.DG_PLACE_MATERIAL) return PlaceMaterialDataGrid;
            //if (TakeMaterial.IsSealed || selectDataGridType == DATAGRID_TYPE.DG_TAKE_MATERIAL) return GetMaterialDataGrid;
            //if (PutMaterial.IsSealed)
            //{
            //    if (OKAreaTabItem.IsSealed) return OKGetMaterialDataGrid;
            //    if (NGAreaTabItem.IsSealed) return NGGetMaterialDataGrid;
            //}
            //if (selectDataGridType == DATAGRID_TYPE.DG_PUT_MATERIAL_OK) return OKGetMaterialDataGrid;
            //if (selectDataGridType == DATAGRID_TYPE.DG_PUT_MATERIAL_NG) return NGGetMaterialDataGrid;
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
            Button[] btnArray = { Btn_vacuum1, Btn_vacuum2, Btn_vacuum3, Btn_vacuum4 };
            CheckBox[] ckbArray = { Cb_vacuum1, Cb_vacuum2, Cb_vacuum3, Cb_vacuum4 };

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
            _taskState = TaskState.WORK;
            Task.Run(() =>
            {
                try
                {
                    uint val = 0;
                    // global.plc.GetInput(global.systemIO.Input.PCB_IN_Cylinder_Up_In.index, ref val, ref err);
                    if (global.systemIO.Input.PCB_IN_Cylinder_Down.enable)
                    {
                        global.motion.GetInput(global.systemIO.Input.PCB_IN_Cylinder_Down.index, ref val, ref err);
                        if (val == 1)
                        {
                            global.motion.SetOutput(global.systemIO.Output.PCB_IN_cylinder.index, 1, ref err);
                            this.Dispatcher.Invoke(() =>
                            {
                                Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(255, 255, 0));
                            });
                        }
                        else
                        {
                            global.motion.SetOutput(global.systemIO.Output.PCB_IN_cylinder.index, 0, ref err);
                            this.Dispatcher.Invoke(() =>
                            {
                                Btn_FeedCyl.Background = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                            });
                        }
                    }
                }
                catch
                {
                    Common.Common.ShowMessageBox(Lang.T("Y1轴异常！\r\n请检查参数。"));
                }
                _taskState = TaskState.IDEL;
            });
        }

    }

    public class CpkResult
    {
        public string Cpk_RProject { get; set; }
        public double Mark1_X { get; set; }
        public double Mark1_Y { get; set; }
        public double Mark2_X { get; set; }
        public double Mark2_Y { get; set; }
        public double X_Distance { get; set; }
        public double Y_Distance { get; set; }
    }


    public class CpkPointTest
    {

        public static float ViewWidth = (float)0.0;
        public static float ViewHeight = (float)0.0;
        public static bool MarkRun = true;
        //private int STEP = 0;
        //private int FSTEP = 0;
        //private int MSINDEX = 0;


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

}
