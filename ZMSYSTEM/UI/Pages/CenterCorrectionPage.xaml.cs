using Seprays.Model.Localization;
using ZMSYSTEM.Common;
using Seprays.Motion;
using Seprays.Platform;
using System;
using System.Collections.Generic;
using System.Drawing;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Seprays.Core;
using System.Diagnostics;
using Seprays.Core.Tools;
using Seprays.Model;
using Seprays.Core.Control;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// CenterCorrectionPage.xaml 的交互逻辑
    /// </summary>
    public partial class CenterCorrectionPage : Page, IPageBase
    {
        private const string ThisFile = "CenterCorrectionPage";
        private int Xaxis = 100;
        private int Yaxis = 100;
        private int Zaxis = 100;
        private int Raxis = 100;
        private int err = 0;
        private bool drillHoleRun = false;
        private PointF orgPointF = new PointF();
        private PointF drillHolePointF = new PointF();
        private float angleR = 0;
        private float angleCCDR = 0;
        private bool drillHoleBtnUp = false;
        private bool DrillHoleDown = false;
        private TaskState state = TaskState.IDEL;
        private PointF xyPonit = new PointF(0, 0);
        private PointF start = new PointF(0, 0);
        public CenterCorrectionPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_DrillHole_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            drillHoleBtnUp = true;
            DrillHoleDown = false;
            global.CameraCanvasClick = false;
        }

        //
        private void Btn_DrillHole_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            Btn_DrillHole.Focusable = false;
            if (DrillHoleDown )
                return;
            if (drillHoleRun)
                return;
            DrillHoleDown = true;
            drillHoleBtnUp = false;
            Btn_Correction.IsEnabled = false;
            float curpos = 0;
            int err = 0;
            string msg = "";
            bool ret = global.motion.GetPosition(Xaxis, ref curpos, ref err);
            if (!ret)
            {
                DrillHoleDown = false;
                msg = Common.Common.GetErrDescription(err);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("获取X轴坐标异常: {0}", msg), MessageButton.Yes, MessageLevel.Error);
                return;
            }
            orgPointF.X = curpos;
            drillHolePointF.X = curpos;
            curpos = 0;
            ret = global.motion.GetPosition(Yaxis, ref curpos, ref err);
            if (!ret)
            {
                DrillHoleDown = false;
                msg = Common.Common.GetErrDescription(err);
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.F("获取Y轴坐标异常: {0}", msg), MessageButton.Yes, MessageLevel.Error);
                return;
            }
            orgPointF.Y = curpos;
            drillHolePointF.Y = curpos;
            Thread drillHoleThread = new Thread(drillHoleThreadFun);
            drillHoleThread.IsBackground = true;
            drillHoleThread.Start();
        }
        private void drillHoleThreadFun()
        {
            drillHoleRun = true;
            float curpos = 0;
            string msg = "";
            bool drillHoleComplete = false;
            int err = 0;
            bool ret;

            if (drillHoleBtnUp)
            {
                drillHoleRun = false;
                return;
            }

            if (global.cutterType == CutterType.Milling)
            {
                ret = global.CurrCut.ChiefAxisStart(global.cutterType, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else if (global.cutterType == CutterType.Saw)
            {
                ret = global.CurrCut.ChiefAxisStart(global.cutterType, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            //钻孔前检查主轴是否达到转速
            bool arrive = false;
            if (global.CurrPlat.PlatName == 2 && global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.RightSpindle != null)
            {
                ret = global.RightSpindle.CheckSpeed(ref arrive, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (!arrive) { err = (int)SystemErr.Sig_Spindle1_SpeedCheck; MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            else
            {
                ret = global.LeftSpindle.CheckSpeed(ref arrive, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (!arrive) { err = (int)SystemErr.Sig_Spindle1_SpeedCheck; MyLog.ErrLog(" ERR:" + err); goto ERR; }
            }
            //待确认IO选项
            Thread.Sleep(1000);
            if (drillHoleBtnUp) goto DRILL;
            //移动到相机位
            float dst = 0;
            if (global.CurrPlat.PlatName == 1)
                dst = global.leftParameter.CameraFocalDistance;
            else if (global.CurrPlat.PlatName == 2)
                dst = global.rightParameter.CameraFocalDistance;
            ret = global.motion.Move(Zaxis, dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (drillHoleBtnUp) goto DRILL;
            ret = global.motion.WaitAxis(Zaxis, dst, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //移动到校正位
            int[] axislist = { Xaxis, Yaxis };
            //这里要改成绝对位置
            float[] poslist = { orgPointF.X + global.systemParameter.deviationXY.X, orgPointF.Y + global.systemParameter.deviationXY.Y };
            //刀头与相机镜头中心点实际坐标偏离值（校正值）
            if(global.systemParameter.spindlesType == SpindlesType.DoubleCutter &&  global.CurrPlat.PlatName ==2 )
            {
                poslist =new float[] { orgPointF.X + global.systemParameter.deviationXY2.X, orgPointF.Y + global.systemParameter.deviationXY2.Y };
            }
            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (drillHoleBtnUp) goto DRILL;
            ret = global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);//收紧校正钻孔定位容差至0.01mm
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (drillHoleBtnUp) goto DRILL;

            //下降到慢速距离
            if (global.CurrPlat.PlatName == 1)
                dst = global.leftParameter.WorkingHeight - global.systemParameter.SlowDownDistance;
            else if (global.CurrPlat.PlatName == 2)
                dst = global.rightParameter.WorkingHeight - global.systemParameter.SlowDownDistance;
            AxisParameter parameter = new AxisParameter();
            parameter.speed = 20;

            ret = global.motion.Move(Zaxis, parameter,dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (drillHoleBtnUp) goto DRILL;
            ret = global.motion.WaitAxis(Zaxis, dst, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            if (drillHoleBtnUp) goto DRILL;
            //下降Z轴到钻孔高度
            if (global.CurrPlat.PlatName == 1)
                dst = global.leftParameter.WorkingHeight + global.systemParameter.DeepenDistance + global.leftParameter.PcbThickness;
            else if (global.CurrPlat.PlatName == 2)
                dst = global.rightParameter.WorkingHeight + global.systemParameter.DeepenDistance + global.rightParameter.PcbThickness;
            parameter = new AxisParameter();
            parameter.speed = 2;
            ret = global.motion.Move(Zaxis, parameter, dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            bool stop = false;
            while (drillHoleRun)
            {
                if (drillHoleBtnUp)
                {
                    drillHoleRun = false;
                    goto DRILL;
                }
                curpos = 0;
                ret = global.motion.IsStop(Zaxis, ref stop, ref err);
                if (!ret)
                {
                    drillHoleRun = false;
                    goto ERR;
                }
                ret = global.motion.GetPosition(Zaxis, ref curpos, ref err);
                if (!ret)
                {
                    drillHoleRun = false;
                    goto ERR;
                }
                float dsp = 25;
                if (global.CurrPlat.PlatName == 1)
                {
                    float totalTravel = Math.Abs(global.leftParameter.WorkingHeight + global.systemParameter.DeepenDistance + global.leftParameter.PcbThickness - global.leftParameter.CameraFocalDistance);
                    dsp = totalTravel > 0.001f
                        ? 25 - (25 - 5) * Math.Abs(curpos - global.leftParameter.CameraFocalDistance) / totalTravel
                        : 5f;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    float totalTravel = Math.Abs(global.rightParameter.WorkingHeight + global.systemParameter.DeepenDistance + global.rightParameter.PcbThickness - global.rightParameter.CameraFocalDistance);
                    dsp = totalTravel > 0.001f
                        ? 25 - (25 - 5) * Math.Abs(curpos - global.rightParameter.CameraFocalDistance) / totalTravel
                        : 5f;
                }
                if (dsp < 2f) dsp = 2f;
                if (dsp > 25f) dsp = 25f;
                ret = global.motion.SetSpeed(Zaxis, dsp, ref err);
                Debug.Write("8" + dsp + "\r\n");
                if (!ret)
                {
                    drillHoleRun = false;
                    goto ERR;
                }

                if (stop)
                {
                    dst = 0;
                    if (global.CurrPlat.PlatName == 1)
                        dst = global.leftParameter.WorkingHeight + global.systemParameter.DeepenDistance + global.leftParameter.PcbThickness;
                    else if (global.CurrPlat.PlatName == 2)
                        dst = global.rightParameter.WorkingHeight + global.systemParameter.DeepenDistance + global.rightParameter.PcbThickness;
                    if (curpos > dst - 0.1 && curpos < dst + 0.1)
                    {
                        drillHoleComplete = true;
                        drillHoleRun = false;
                    }
                    else
                    {
                        msg = Lang.T("Z轴移动不到位，请尝试复归操作");
                        drillHoleRun = false;
                        goto ERR;
                    }

                }
                Thread.Sleep(50);
            }
        DRILL:
            drillHoleRun = false;
            dst = 0;
            ret = global.motion.StopAll(ref err, 2);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            Thread.Sleep(100);
            //移动相机到焦点位
            axislist = new int[2] { Xaxis, Yaxis };
            dst = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                dst = global.leftParameter.CameraFocalDistance;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                dst = global.rightParameter.CameraFocalDistance;
            }
            ret = global.motion.Move(Zaxis, dst, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(Zaxis, dst, 0.1f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            //
            poslist = new float[] { orgPointF.X, orgPointF.Y };
            ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            ret = global.motion.WaitAxis(axislist, poslist, 0.01f, ref err);
           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
            global.CurrCut.ChiefAxisStop(ref err);

            if (drillHoleComplete)
            {
                Thread.Sleep(500);// 给电机停止一点缓冲时间
                SetBtnCorrectionEnabled(true);
            }
            return;

        ERR:
            drillHoleRun = false;
            if (string.IsNullOrEmpty(msg))
            {
                msg = Common.Common.GetErrDescription(err);
            }

            global.CurrCut.ChiefAxisStop(ref err);
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            global.CurrCut.MoveZToSafe(ref err);
            //if (drillHoleComplete)
            //{
            //    Thread.Sleep(500);// 给电机停止一点缓冲时间
            //    SetBtnCorrectionEnabled(true);
            //}
            return;
        }
        private void SetBtnCorrectionEnabled(bool isEnabled)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                Btn_Correction.IsEnabled = isEnabled;
            }));
        }

        private void SetBtnCCDEnabled(bool isEnabled)
        {
            this.Dispatcher.Invoke(new Action(() =>
            {
                Btn_CCDPos.IsEnabled = isEnabled;
            }));
        }
        /// <summary>
        /// 校正
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Correction_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Btn_Correction.Focusable = false;
                float curpos = 0;
                bool ret = global.motion.GetPosition(Xaxis, ref curpos, ref err);
                orgPointF.X = curpos;
                curpos = 0;
                ret = global.motion.GetPosition(Yaxis, ref curpos, ref err);
                orgPointF.Y = curpos;
                float dx = 0;
                float dy = 0;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
                {
                    dx = drillHolePointF.X - orgPointF.X + global.systemParameter.deviationXY2.X;
                    dy = drillHolePointF.Y - orgPointF.Y + global.systemParameter.deviationXY2.Y;
                }
                else
                {
                    if ((bool)Rb_1Mill.IsChecked)
                    {
                        dx = drillHolePointF.X - orgPointF.X + global.systemParameter.deviationXY.X;
                        dy = drillHolePointF.Y - orgPointF.Y + global.systemParameter.deviationXY.Y;
                    }
                    else if ((bool)Rb_2Saw.IsChecked)
                    {
                        dx = drillHolePointF.X - orgPointF.X ;
                        dy = drillHolePointF.Y - orgPointF.Y ;
                    }
       
                }

                if((bool)Rb_1Mill.IsChecked )
                {
                  
                    if(global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Lang.T("相机偏离值X:") + global.systemParameter.deviationXY.X.ToString("f4") + "->" + dx.ToString("f4"));
                            Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Lang.T("相机偏离值Y:") + global.systemParameter.deviationXY.Y.ToString("f4") + "->" + dy.ToString("f4"));
                            global.systemParameter.deviationXY.X = dx;
                            global.systemParameter.deviationXY.Y = dy;
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Lang.T("相机偏离值X:") + global.systemParameter.deviationXY2.X.ToString("f4") + "->" + dx.ToString("f4"));
                            Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Lang.T("相机偏离值Y:") + global.systemParameter.deviationXY2.Y.ToString("f4") + "->" + dy.ToString("f4"));
                            global.systemParameter.deviationXY2.X = dx;
                            global.systemParameter.deviationXY2.Y = dy;
                        }
                    }
                    else
                    {
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Lang.T("相机偏离值X:") + global.systemParameter.deviationXY.X.ToString("f4") + "->" + dx.ToString("f4"));
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Lang.T("相机偏离值Y:") + global.systemParameter.deviationXY.Y.ToString("f4") + "->" + dy.ToString("f4"));
                        global.systemParameter.deviationXY.X = dx;
                        global.systemParameter.deviationXY.Y = dy;
                    }

                }
                if((bool)Rb_2Saw.IsChecked)
                {
                    string angle = Cb_AngleSelect.Text;
                    if (angle == "0")
                    {
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("相机偏离值X") + global.systemParameter.deviationXYR.X.ToString("f4") + "->" + dx.ToString("f4"));
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("相机偏离值Y") + global.systemParameter.deviationXYR.Y.ToString("f4") + "->" + dy.ToString("f4"));
                        global.systemParameter.deviationXYR.X = dx;
                        global.systemParameter.deviationXYR.Y = dy;
                    }
                    else
                    {
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("相机偏离值X") + global.systemParameter.deviationXYN.X.ToString("f4") + "->" + dx.ToString("f4"));
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Correction_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("相机偏离值Y") + global.systemParameter.deviationXYN.Y.ToString("f4") + "->" + dy.ToString("f4"));
                        global.systemParameter.deviationXYN.X = dx;
                        global.systemParameter.deviationXYN.Y = dy;
                    }
                }
                

                //global.systemParameter.CompensateCCD_R = dr;
                Common.Common.SaveSystemData();
                MessageBox.Show(Lang.T("校正成功！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch
            {
                MessageBox.Show(Lang.T("校正失败！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }

            Btn_Correction.IsEnabled = false;
            Btn_CCDPos.IsEnabled = false;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //int MoErr = 0;
            // 设定相机亮度
            //bool ret = false;
            global.Machine.SetMachineState(MachineState.OPERATE);
            Common.Common.WriteMessage(true, ThisFile, "Page_Loaded", (int)SystemErr.Err_None, Lang.T("T中心校正界面加载完成"));
            global.cameraOne.ExposureTime = global.leftParameter.LightFunction7;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.cameraTwo.ExposureTime = global.rightParameter.LightFunction7;
            }
            global.currentPage = CurrentPage.CenterCorrectionPage;
            global.Machine.SetMachineState(MachineState.OPERATE);
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Hidden;
            if (global.curUserAccount.UserName != "Developer")
            {
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
            }
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Hidden;
            Btn_DrillHole.IsEnabled = false;
            Btn_SawPos.IsEnabled = false;
            Btn_CCDPos.IsEnabled = false;
            Btn_Correction.IsEnabled = false;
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
            global.motion.WaitAxis(global.LPlat.DevParameter.AxisIndex, ref err);
            global.motion.WaitAxis(global.LCut.AxisX, ref err);
            global.motion.WaitAxis(global.LCut.AxisZ, ref err);
            Xaxis = global.LCut.AxisX;
            Yaxis = global.LPlat.DevParameter.AxisIndex;
            Zaxis = global.LCut.AxisZ;
            Raxis = global.LCut.AxisR;
            global.motion.GetPosition(global.LPlat.DevParameter.AxisIndex, ref pos, ref err);
            if (pos - global.systemParameter.SafeLocationY1 >= 50.1f)
            {
                MainWindow.cameraPage.canvas.IsEnabled = true;
                Btn_DrillHole.IsEnabled = true;
                Btn_SawPos.IsEnabled = true;
                global.LPlat.CurrPlatPos = PlatPos.Workpos;
                global.CurrCut = global.LCut;
                MainWindow.cameraPage.CameraChange(1);
                ////自动对位
                //global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
            }
            if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
            {
                global.RPlat.CurrPlatPos = PlatPos.SafePos;
                global.motion.WaitAxis(global.RPlat.DevParameter.AxisIndex, ref err);
                global.motion.WaitAxis(global.RCut.AxisX, ref err);
                global.motion.WaitAxis(global.RCut.AxisZ, ref err);

                global.motion.GetPosition(global.RPlat.DevParameter.AxisIndex, ref pos, ref err);
                if (pos - global.systemParameter.SafeLocationY2 >= 50.1f)
                {
                    Xaxis = global.RCut.AxisX;
                    Yaxis = global.RPlat.DevParameter.AxisIndex;
                    Zaxis = global.RCut.AxisZ;
                    Raxis = global.RCut.AxisR;
                    MainWindow.cameraPage.canvas.IsEnabled = true;
                    Btn_DrillHole.IsEnabled = true;
                    Btn_SawPos.IsEnabled = true;
                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrCut = global.RCut;
                    MainWindow.cameraPage.CameraChange(2);
                    ////自动对位
                    //global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                }
            }

            SetCameraCont();
            global.cutterType = CutterType.Milling;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                Btn_SawPos.Visibility = Visibility.Visible;
                Btn_CCDPos.Visibility = Visibility.Visible;
                Btn_DrillHole.Visibility = Visibility.Hidden;
                Lable2.Text = Lang.T("1.移动CCD至PCB板无用处，点击锯片坐标，然后勾选主轴运转。");
                Lable3.Text = Lang.T("2.手动下降Z轴切割PCB板然后点击采集锯片坐标。");
                Lable4.Text = Lang.T("3.移动CCD到切割处，旋转R轴根据十字坐标对准切割处。");
                Lable5.Text = Lang.T("4.点击采集CCD坐标，然后点击校正按钮完成对位工作。");

                Rb_1Mill.Visibility = Visibility.Hidden;
                Rb_1Mill.IsChecked = false;
                Rb_2Saw.Visibility = Visibility.Visible;
                Rb_2Saw.IsChecked = true;
                Cb_AngleSelect.Visibility = Visibility.Visible;
                Btn_Angle.Visibility = Visibility.Visible;
                global.cutterType = CutterType.Saw;
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter || global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                Btn_SawPos.Visibility = Visibility.Hidden;
                Btn_CCDPos.Visibility = Visibility.Hidden;
                Btn_DrillHole.Visibility = Visibility.Visible;
                Rb_1Mill.Visibility = Visibility.Visible;
                Rb_1Mill.IsChecked = true;
                Rb_2Saw.Visibility = Visibility.Hidden;
                Rb_2Saw.IsChecked = false;
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.Visibility = Visibility.Visible;
                Rb_1Mill.IsChecked = true;
                Rb_2Saw.Visibility = Visibility.Visible;
                Rb_2Saw.IsChecked = false;

                Btn_SawPos.Visibility = Visibility.Hidden;
                Btn_CCDPos.Visibility = Visibility.Hidden;
                Btn_DrillHole.Visibility = Visibility.Visible;
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
            }


            Thread RotateTread = new Thread(RotateTreadFun);
            RotateTread.IsBackground = true;
            RotateTread.Start();

        }
        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.SetrectVisiblity(true);
            MainWindow.cameraPage.SetrectVisiblity(false);
            MainWindow.cameraPage.Setrect1Visiblity(true);
            MainWindow.cameraPage.SetDirecBtnVisual(false);
            MainWindow.cameraPage.rect2.Visibility = Visibility.Visible;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Visible;
            if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
            }
            MainWindow.cameraPage.Btn_CameraFocalDistance.Visibility =  Visibility.Hidden;
        }
        private object _obj = new object();
        private bool InitCompleted = false;
        private void CurrPlat_RecvEvent(string sType, int flag)
        {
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
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        MainWindow.cameraPage.CameraChange(1);
                    }
                    switch (sType)
                    {
                        case "PlatClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.SafePos)
                            {
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    global.MouseWidth = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Width / (global.systemParameter.ResolutionX * global.CameraView_Width);
                                    global.MouseHeight = global.leftParameter.CutterDiameter * MainWindow.mainWindow.CameraBorder.Height / (global.systemParameter.ResolutionY * global.CameraView_Height);
                                    MainWindow.cameraPage.SetCursor(1);
                                }));
                                Xaxis = global.CurrCut.AxisX;
                                Yaxis = global.LPlat.DevParameter.AxisIndex;
                                Zaxis = global.CurrCut.AxisZ;
                                Raxis = global.LCut.AxisR;
                                ret = global.CurrCut.MoveInWorkPos(ref err);  
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Btn_DrillHole.IsEnabled = true;
                                    Btn_SawPos.IsEnabled = true;
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Btn_DrillHole.IsEnabled = false;
                                    Btn_SawPos.IsEnabled = false;
                                    Btn_CCDPos.IsEnabled = false;
                                    Btn_Correction.IsEnabled = false;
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
                                    MainWindow.cameraPage.SetCursor(1);
                                }));

                                Xaxis = global.CurrCut.AxisX;
                                Yaxis = global.CurrPlat.DevParameter.AxisIndex;
                                Zaxis = global.CurrCut.AxisZ;
                                Raxis = global.RCut.AxisR;
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Btn_DrillHole.IsEnabled = true;
                                    Btn_SawPos.IsEnabled = true;
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.RPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    Btn_DrillHole.IsEnabled = false;
                                    Btn_Correction.IsEnabled = false;
                                    Btn_SawPos.IsEnabled = false;
                                    Btn_CCDPos.IsEnabled = false;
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
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            global.CameraCanvasClick = false;
            Common.Common.WriteMessage(true, ThisFile, "Page_Unloaded", (int)SystemErr.Err_None, Lang.T("中心校正界面退出完成"));
        }

        private void RotateTreadFun()
        {
            //当前逻辑实际存在问题 如果是铣刀锯片一体机 需要单独处理逻辑
            if (global.systemParameter.spindlesType == SpindlesType.Saw || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                bool ret = global.CurrCut.MoveZToSafe(ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                //旋转R轴
                ret = global.CurrCut.AxisRRotateForUI(true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                this.Dispatcher.Invoke(new Action(() =>
                {
                    //double imgWidth = MainWindow.cameraPage.img.Width;
                    //double imgHeight = MainWindow.cameraPage.img.Height;
                    //MainWindow.cameraPage.rotateLeft.CenterX = MainWindow.cameraPage.img.ActualWidth / 2;
                    //MainWindow.cameraPage.rotateLeft.CenterY = MainWindow.cameraPage.img.ActualHeight / 2;
                    //global.IsRotateAngle = false;
                    //MainWindow.cameraPage.rotateLeft.Angle = 0;
                    Cb_AngleSelect.SelectedIndex = 1;
                }));
            }
            return ;
        ERR:

            this.Dispatcher.Invoke(new Action(() =>
            {
                MainWindow.cameraPage.canvas.IsEnabled = false;
            }));
            Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
            string msg = EnumTool.GetEnumDescription(e);
            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //if (MainWindow.RESET)
                //{
                //    bool[] Enable = new bool[15] { true, global.curUserAccount.Right1, global.curUserAccount.Right2, global.curUserAccount.Right3, global.curUserAccount.Right4, global.curUserAccount.Right5, global.curUserAccount.Right6, global.curUserAccount.Right7, true, true, true, true, global.curUserAccount.Right8, global.curUserAccount.Right10, global.curUserAccount.Right11 };
                //    MainWindow.mainWindow.MainControlEnable(Enable);
                //}
                //else
                //{
                //    bool[] Enable = new bool[15] { true, false, false, false, false, false, false, true, true, false, false, false, false, false, false };
                //    MainWindow.mainWindow.MainControlEnable(Enable);
                //}
                //try
                //{
                //    MainWindow.cameraMVS.UserSetSave();

                //}
                //catch (Exception ex)
                //{
                //    MainWindow.logger.Info(System.Windows.Application.Current.Resources["USER_SET_SAVE_LEFT_FAILED_2"] as string + ex);
                //}
                //STOP = true;
                //pTRun = false;
                //pLRun = false;
                drillHoleRun = false;
                //this.Close();
                //MainWindow.centerCorrectionWindow = null;
            }
            catch { }
            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible; 
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
            MainWindow.mainWindow.ShowMainMenu();
            global.LCut.ChiefAxisStop(ref err);
            //global.LCut.SetChiefAxisCooling(false, ref err);
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.RCut.ChiefAxisStop(ref err);
                //global.RCut.SetChiefAxisCooling(false, ref err);
            }
            MainWindow.cameraPage.CameraPopup.IsOpen = false;
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
            global.CurrCut.MoveToCameraFocalDistance(false, false, ref err);
            Common.Common.MoveRToSafe(ref err);
            if (global.Machine.currMachineState == MachineState.OPERATE)
            {
                global.Machine.SetMachineState(MachineState.STANDBY);
            }
            MainWindow.cameraPage.SaveLight();
            Common.Common.CloseAllLed();
            //global.isKeyPressing = false;
            //global.isMouseMoving = false;
            //global.isKeyUnEnable = false;
        }

        private void border_MouseDown(object sender, MouseButtonEventArgs e)
        {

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
            global.CameraCanvasClick = true;
            e.Handled = true;
            MainWindow.cameraPage.DisableCameraPopup();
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

                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.KeySt = 1;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.KeySt = 1;
                }
                global.CameraCanvasClick = false;
            }
            else if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Shift)
            {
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
                    int nAxis = global.CurrCut.AxisX;
                    if (global.motion.Handle != (IntPtr)0)
                    {
                        //zmcaux.ZAux_Direct_Single_Cancel(global.motion.Handle, nAxis, 2);
                        global.motion.Stop(nAxis, ref err, 2);
                    }
                }
            }
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift /*&& !KEYPRESS[1]*/)
            {
                //TrimSpeed = 0.01f;
                KEYPRESS[1] = true;
                CTIME[1] = true;
                if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
                {
                    int nAxis = global.CurrCut.AxisX;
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
                    int nAxis = global.CurrCut.AxisX;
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
                    int nAxis = global.CurrCut.AxisX;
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
            else if (e.Key == Key.Down /*&& !KEYPRESS[7]*/)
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

        private void Cb_PrincipalAxis_Checked(object sender, RoutedEventArgs e)
        {
            if (!global.motion.Opened)
            {
                MessageBox.Show(Lang.T("未链接到控制器!"), Lang.T("提示"));
                return;
            }
            try
            {
                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    int err = 0;
                    if ((bool)Rb_1Mill.IsChecked)
                    {
                        //global.CurrCut.SetChiefAxisCooling(true, ref err);
                        global.CurrCut.ChiefAxisStart(CutterType.Milling, ref err);
                    }
                    else if ((bool)Rb_2Saw.IsChecked)
                    {
                        global.CurrCut.ChiefAxisStart(CutterType.Saw, ref err);
                    }
                }));
            }
            catch { }
        }

        private void Cb_PrincipalAxis_Unchecked(object sender, RoutedEventArgs e)
        {
            if (!global.motion.Opened)
            {
                MessageBox.Show(Lang.T("未链接到控制器!"), Lang.T("提示"));
                return;
            }
            try
            {
                int err = 0;
                global.CurrCut.ChiefAxisStop(ref err);
                //global.CurrCut.SetChiefAxisCooling(false, ref err);
            }
            catch { }
        }

        /// <summary>
        /// 采集锯片坐标
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_SawPos_Click(object sender, RoutedEventArgs e)
        {
            Btn_Close.IsEnabled = false;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.cameraPage.CameraPopup.IsOpen = false;
            Btn_Close.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 180));
            Btn_SawPos.IsEnabled = false;
            Button btn = sender as Button;
            PosCheckPopup.VerticalOffset = 20;
            PosCheckPopup.HorizontalOffset = 5;
            PosCheckPopup.IsOpen = true;
            MoveToCutterHeadPos();
            Btn_CCDPos.IsEnabled = true;
        }
        /// <summary>
        /// 根据圆心查找旋转坐标
        /// </summary>
        /// <param name="center">圆心坐标</param>
        /// <param name="ARotate">旋转角度</param>
        /// <param name="before">当前坐标</param>
        /// <returns>旋转后的坐标</returns>
        public PointF RotateAngle(PointF center, double ARotate, PointF before)
        {
            try
            {
                PointF After = new PointF();
                double Rad = 0;
                Rad = ARotate * Math.Acos(-1) / 180;
                After.X = (float)((before.X - center.X) * Math.Cos(Rad) - (before.Y - center.Y) * Math.Sin(Rad) + center.X);
                After.Y = (float)((before.Y - center.Y) * Math.Cos(Rad) + (before.X - center.X) * Math.Sin(Rad) + center.Y);

                After.X = before.X - After.X;
                After.Y = before.Y - After.Y;
                return After;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void MoveToCutterHeadPos()
        {
            int err = 0;
            if ((bool)Rb_2Saw.IsChecked)
            {
                //先计算角度差异 默认当前处于垂直状态
                float x = 0;
                float y = 0;
                float r = 0;
                global.motion.GetPosition(global.CurrCut.AxisX, ref x, ref err);
                global.motion.GetPosition(global.CurrCut.AxisY, ref y, ref err);
                global.motion.GetPosition(global.CurrCut.AxisR, ref r, ref err);

                global.CurrCut.MoveZToSafe(ref err);
                start = new PointF(x, y);
                PointF center = new PointF();
                center.X = x;
                center.Y = y + global.systemParameter.SawDistance;
                xyPonit = RotateAngle(center, global.systemParameter.CompensateCCD_R, start);

                global.CurrCut.AxisRRotate(global.systemParameter.CompensateCCD_R, ref err);

                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                float[] poslist = { global.systemParameter.deviationXYN.X + xyPonit.X, global.systemParameter.deviationXYN.Y + xyPonit.Y };
                if (Cb_AngleSelect.SelectedIndex == 0)
                {
                    poslist = new float[] { global.systemParameter.deviationXYR.X + xyPonit.X, global.systemParameter.deviationXYR.Y + xyPonit.Y };
                }
                global.motion.InterpolationMove(2, axislist, poslist, false, ref err);
            }
            else
            {
                global.CurrCut.MoveZToSafe(ref err);
                if (global.motion.Handle != (IntPtr)0)
                {
                    int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                    float[] poslist = { global.systemParameter.deviationXY.X, global.systemParameter.deviationXY.Y };
                    global.motion.InterpolationMove(2, axislist, poslist, false, ref err);
                }
                else
                {
                    MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                }
            }
        }
        /// <summary>
        /// 采集CCD 坐标
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_CCDPos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                float curpos = 0;
                bool ret = global.motion.GetPosition(Xaxis, ref curpos, ref err);
                orgPointF.X = curpos;
                curpos = 0;
                ret = global.motion.GetPosition(Yaxis, ref curpos, ref err);
                orgPointF.Y = curpos;

                ret = global.motion.GetPosition(Raxis, ref curpos, ref err);
                angleCCDR = curpos;

                Common.Common.WriteMessage(true, ThisFile, "Btn_SawPos_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("CCD坐标X:") + orgPointF.X.ToString("f4"));
                Common.Common.WriteMessage(true, ThisFile, "Btn_SawPos_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("CCD坐标Y:") + orgPointF.Y.ToString("f4"));
                //Common.Common.WriteMessage(true, ThisFile, "Btn_SawPos_Click", 0, System.Windows.Application.Current.Resources["CENTER_CALIBRATION_2"] as string + "-->CCD坐标R:" + angleCCDR.ToString("f4"));
                MessageBox.Show(Lang.T("采集成功！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
                SetBtnCorrectionEnabled(true);
            }
            catch
            {
                MessageBox.Show(Lang.T("校正失败！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Btn_Correction.IsEnabled = true;
        }

        private void Cb_AngleSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //切换时将Z轴升起
            int err = 0;
            bool ret = global.CurrCut.MoveZToSafe(ref err);
            if (!ret)
            {
               
                //Enum em = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                MessageBox.Show(Lang.T("Z轴上升到安全位异常，异常消息：") + Common.Common.GetErrDescription(err)/*EnumTool.GetEnumDescription(em)*/);
              
            }
        }
        /// <summary>
        /// R轴旋转逻辑 待封装
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Angle_Click(object sender, RoutedEventArgs e)
        {
            if (state == TaskState.WORK) return;
            bool value = true;
            if (Cb_AngleSelect.Text == "0")
            {
                value = false;
            }
            Task task = new Task(() =>
            {
                state = TaskState.WORK;
                MainWindow.cameraPage.SetCursor(true, value);
                bool ret = global.CurrCut.AxisRRotateForUI(value, ref err);
                if (!ret)
                {
                    string msg = Lang.T("R轴旋转异常，异常详细信息：") + Common.Common.GetErrDescription(err);
                    Common.Common.ShowMessageBox(msg);
                }
                state = TaskState.IDEL;
                //if (global.systemParameter.spindlesType == SpindlesType.Saw)
                //{
                //    this.Dispatcher.Invoke(new Action(() =>
                //{
                //    double imgWidth = MainWindow.cameraPage.img.Width;
                //    double imgHeight = MainWindow.cameraPage.img.Height;
                //    MainWindow.cameraPage.rotateLeft.CenterX = MainWindow.cameraPage.img.ActualWidth / 2;
                //    MainWindow.cameraPage.rotateLeft.CenterY = MainWindow.cameraPage.img.ActualHeight / 2;
                //    if (value)
                //    {
                //        global.IsRotateAngle = false;
                //        MainWindow.cameraPage.rotateLeft.Angle = 0;
                //        //global.cameraOne.IsRotate = false;
                //    }
                //    else
                //    {
                //        global.IsRotateAngle = true;
                //        MainWindow.cameraPage.rotateLeft.Angle = 90;

                //    }
                //}));
                //}

            });
            task.Start();

        }

        private void Rb_1Mill_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_2Saw.IsChecked = false;
                global.cutterType = CutterType.Milling;
                Btn_DrillHole.Visibility = Visibility.Visible;
                Btn_SawPos.Visibility = Visibility.Hidden;
                Btn_CCDPos.Visibility = Visibility.Hidden;
                Lable2.Text = Lang.T("1.将CCD对焦移至PCB板无用处。");
                Lable3.Text = Lang.T("2.按住钻孔按钮，令铣刀进行钻孔。");
                Lable4.Text = Lang.T("3.滑鼠右键修正钻孔点至十字架中心。");
                Lable5.Text = Lang.T("4.点按校正钮，取得中心校正值。");
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                Btn_Correction.IsEnabled = false;
            }
            MainWindow.cameraPage.SetCursor(false);
        }

        private void Rb_1Mill_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_1Mill.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_2Saw.IsChecked = true;
                global.cutterType = CutterType.Saw;
                Btn_SawPos.Visibility = Visibility.Visible;
                Btn_CCDPos.Visibility = Visibility.Visible;
                Btn_DrillHole.Visibility = Visibility.Hidden;
                Lable2.Text = Lang.T("1.移动CCD至PCB板无用处，点击锯片坐标，然后勾选主轴运转。");
                Lable3.Text = Lang.T("2.手动下降Z轴切割PCB板然后点击采集锯片坐标。");
                Lable4.Text = Lang.T("3.移动CCD到切割处，旋转R轴根据十字坐标对准切割处。");
                Lable5.Text = Lang.T("4.点击采集CCD坐标，然后点击校正按钮完成对位工作。");
                Cb_AngleSelect.Visibility = Visibility.Visible;
                Btn_Angle.Visibility = Visibility.Visible;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
            }
        }

        private void Rb_2Saw_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.IsChecked = false;
                global.cutterType = CutterType.Saw;
                Btn_SawPos.Visibility = Visibility.Visible;
                Btn_CCDPos.Visibility = Visibility.Visible;
                Btn_DrillHole.Visibility = Visibility.Hidden;
                Lable2.Text = Lang.T("1.移动CCD至PCB板无用处，点击锯片坐标，然后勾选主轴运转。");
                Lable3.Text = Lang.T("2.手动下降Z轴切割PCB板然后点击采集锯片坐标。");
                Lable4.Text = Lang.T("3.移动CCD到切割处，旋转R轴根据十字坐标对准切割处。");
                Lable5.Text = Lang.T("4.点击采集CCD坐标，然后点击校正按钮完成对位工作。");
                Cb_AngleSelect.Visibility = Visibility.Visible;
                Btn_Angle.Visibility = Visibility.Visible;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
                Btn_Correction.IsEnabled = false;
                Btn_CCDPos.IsEnabled = false;
            }
            MainWindow.cameraPage.SetCursor(true, true);
        }

        private void Rb_2Saw_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Rb_2Saw.IsFocused && global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                Rb_1Mill.IsChecked = true;
                global.cutterType = CutterType.Milling;
                Btn_DrillHole.Visibility = Visibility.Visible;
                Btn_SawPos.Visibility = Visibility.Hidden;
                Btn_CCDPos.Visibility = Visibility.Hidden;
                Lable2.Text = Lang.T("1.将CCD对焦移至PCB板无用处。");
                Lable3.Text = Lang.T("2.按住钻孔按钮，令铣刀进行钻孔。");
                Lable4.Text = Lang.T("3.滑鼠右键修正钻孔点至十字架中心。");
                Lable5.Text = Lang.T("4.点按校正钮，取得中心校正值。");
                Cb_AngleSelect.Visibility = Visibility.Hidden;
                Btn_Angle.Visibility = Visibility.Hidden;
                int err = 0;
                global.LCut.MoveZToSafe(ref err);
            }
        }

        private void Bt_ZUp_PosCheck_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            try
            {
                int dir = -1;
                err = 0;
                AxisParameter ap = new AxisParameter();
                ap.speed = Convert.ToSingle(Cb_Step_PosCheck.Text);
                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if ((bool)Rb_1Mill.IsChecked)
                    {
                        global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref err);
                    }
                    else if ((bool)Rb_2Saw.IsChecked)
                    {
                        global.motion.Move(global.CurrCut.AxisZ2, ap, (MotionDirection)dir, ref err);
                    }
                }
                else
                {
                    global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref err);
                }

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZUp_PosCheck_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            err = 0;
            global.motion.Stop(global.CurrCut.AxisZ, ref err, 2);
            if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                global.motion.Stop(global.CurrCut.AxisZ2, ref err, 2);
            }
            global.CameraCanvasClick = false;
        }

        private void Bt_ZDown_PosCheck_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            global.CameraCanvasClick = true;
            try
            {
                int dir = 1;

                AxisParameter ap = new AxisParameter();
                ap.speed = Convert.ToSingle(Cb_Step_PosCheck.Text);
                if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if ((bool)Rb_1Mill.IsChecked)
                    {
                        global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref err);
                    }
                    else if ((bool)Rb_2Saw.IsChecked)
                    {
                        global.motion.Move(global.CurrCut.AxisZ2, ap, (MotionDirection)dir, ref err);
                    }
                }
                else
                {
                    global.motion.Move(global.CurrCut.AxisZ, ap, (MotionDirection)dir, ref err);
                }

            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Bt_ZDown_PosCheck_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            global.motion.Stop(global.CurrCut.AxisZ, ref err, 2);
            if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                global.motion.Stop(global.CurrCut.AxisZ2, ref err, 2);
            }
            global.CameraCanvasClick = false;
        }


        private void Btn_GetSawPos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                float curpos = 0;
                bool ret = global.motion.GetPosition(Xaxis, ref curpos, ref err);
                drillHolePointF.X = curpos;
                curpos = 0;
                ret = global.motion.GetPosition(Yaxis, ref curpos, ref err);
                drillHolePointF.Y = curpos;

                ret = global.motion.GetPosition(Raxis, ref curpos, ref err);
                angleR = curpos;

                Common.Common.WriteMessage(true, ThisFile, "Btn_SawPos_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("锯片坐标X:") + drillHolePointF.X.ToString("f4"));
                Common.Common.WriteMessage(true, ThisFile, "Btn_SawPos_Click", 0, Lang.T("中心校正:") + Cb_AngleSelect.Text + Lang.T("锯片坐标Y:") + drillHolePointF.Y.ToString("f4"));
                //Common.Common.WriteMessage(true, ThisFile, "Btn_SawPos_Click", 0, System.Windows.Application.Current.Resources["CENTER_CALIBRATION_2"] as string + "-->锯片坐标R:" + angleR.ToString("f4"));
                MessageBox.Show(Lang.T("采集成功！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information);
                SetBtnCCDEnabled(true);
                Btn_Close.IsEnabled = true;
                Btn_Close.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
                Btn_SawPos.IsEnabled = true;
                PosCheckPopup.IsOpen = false;
                Thread backCameraPosThread = new Thread(BackCameraPosThreadFun);
                backCameraPosThread.IsBackground = true;
                backCameraPosThread.Start();
                MainWindow.cameraPage.canvas.IsEnabled = true;
            }
            catch
            {
                MessageBox.Show(Lang.T("校正失败！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Btn_PosCheckPopupClose_Click(object sender, RoutedEventArgs e)
        {
            Btn_Close.IsEnabled = true;
            Btn_Close.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
            Btn_SawPos.IsEnabled = true;
            PosCheckPopup.IsOpen = false;
            MainWindow.cameraPage.canvas.IsEnabled = true;
            Thread backCameraPosThread = new Thread(BackCameraPosThreadFun);
            backCameraPosThread.IsBackground = true;
            backCameraPosThread.Start();
        }

        private void BackCameraPosThreadFun()
        {
            int err = 0;
            string msg = "";
            bool Re = global.CurrCut.MoveZToSafe(ref err);
            if (!Re)
            {
                msg = Lang.T("Z轴没有移动到原点位置！");
                MessageBox.Show(msg);
                return;
            }

            if (global.systemParameter.spindlesType == SpindlesType.Saw || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                if (!global.CurrCut.AxisRRotate(-global.systemParameter.CompensateCCD_R, ref err))
                {
                    msg = Common.Common.GetErrDescription(err);
                    if (!string.IsNullOrEmpty(msg)) MessageBox.Show(msg);
                    return;
                }
            }

            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
            float[] poslist = { start.X, start.Y };
            global.motion.InterpolationMove(2, axislist, poslist, true, ref err);

            global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);

        }
    }
}
