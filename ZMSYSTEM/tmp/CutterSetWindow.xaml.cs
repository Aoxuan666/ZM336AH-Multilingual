using Seprays.Model.Localization;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

 

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// CutterSetWindow.xaml 的交互逻辑
    /// </summary>
    public partial class CutterSetWindow : Window
    {
        private const string ThisFile = "CutterSetWindow";
        public CutterSetWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 检查参数设置是否有误
        /// </summary>
        /// <returns></returns>
        private bool CheckData()
        {
            if (Convert.ToSingle(Tb_LeftPcbThickness.Text) < 0.1 || Convert.ToSingle(Tb_LeftPcbThickness.Text) > 4)
            {
                MessageBox.Show(Lang.T("左切割厚度设置有误，请确认！"));
                return false;
            }
            if (Convert.ToSingle(Tb_RightPcbThickness.Text) < 0.1 || Convert.ToSingle(Tb_RightPcbThickness.Text) > 4)
            {
                MessageBox.Show(Lang.T("右切割厚度设置有误，请确认！"));
                return false;
            }

            if (Convert.ToSingle(Tb_CutterDiameter.Text) < 0.5 || Convert.ToSingle(Tb_CutterDiameter.Text) > 3)
            {
                MessageBox.Show(Lang.T("铣刀直径设置有误，请确认！"));
                return false;
            }

            if (Convert.ToSingle(Tb_CutterDiameterR.Text) < 0.5 || Convert.ToSingle(Tb_CutterDiameterR.Text) > 3)
            {
                MessageBox.Show(Lang.T("铣刀直径设置有误，请确认！"));
                return false;
            }

            if (Convert.ToSingle(Tb_CutterDiameterRun.Text) < 0.5 || Convert.ToSingle(Tb_CutterDiameterRun.Text) > 3)
            {
                MessageBox.Show(Lang.T("铣刀直径设置有误，请确认！"));
                return false;
            }

            if (Convert.ToSingle(Tb_SegmentNuber.Text) < 1 || Convert.ToSingle(Tb_SegmentNuber.Text) > 3)
            {
                MessageBox.Show(Lang.T("铣刀段数设置有误，请确认！"));
                return false;
            }

            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                if (Convert.ToSingle(Tb_SegmentNuber2.Text) < 1 || Convert.ToSingle(Tb_SegmentNuber2.Text) > 3)
                {
                    MessageBox.Show(Lang.T("铣刀段数设置有误，请确认！"));
                    return false;
                }

                if (Convert.ToSingle(Tb_RightLifetime.Text) < 0.1 || Convert.ToSingle(Tb_RightLifetime.Text) > 300)
                {
                    MessageBox.Show(Lang.T("铣刀寿命设置有误，请确认！"));
                    return false;
                }
            }

            if (global.systemParameter.spindlesType == SpindlesType.Saw || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {

                if (Convert.ToSingle(Tb_SawLifetime.Text) < 0.1 || Convert.ToSingle(Tb_SawLifetime.Text) > 3000)
                {
                    MessageBox.Show(Lang.T("锯片寿命设置有误，请确认！"));
                    return false;
                }
            }

            if (Convert.ToSingle(Tb_Lifetime.Text) < 0.1 || Convert.ToSingle(Tb_Lifetime.Text) > 300)
            {
                MessageBox.Show(Lang.T("铣刀寿命设置有误，请确认！"));
                return false;
            }


            if (Convert.ToSingle(Tb_LeftUpCutter.Text) < 1 || Convert.ToSingle(Tb_LeftUpCutter.Text) > 45)
            {
                MessageBox.Show(Lang.T("左提刀距离设置有误，请确认！"));
                return false;
            }
            if (Convert.ToSingle(Tb_RightUpCutter.Text) < 1 || Convert.ToSingle(Tb_RightUpCutter.Text) > 45)
            {
                MessageBox.Show(Lang.T("右提刀距离设置有误，请确认！"));
                return false;
            }

            if (Convert.ToSingle(Tb_LeftSpeed.Text) < 1 || Convert.ToSingle(Tb_LeftSpeed.Text) > 160)
            {
                MessageBox.Show(Lang.T("左提刀速度设置有误，请确认！"));
                return false;
            }
            if (Convert.ToSingle(Tb_RightSpeed.Text) < 1 || Convert.ToSingle(Tb_RightSpeed.Text) > 160)
            {
                MessageBox.Show(Lang.T("右提刀速度设置有误，请确认！"));
                return false;
            }
            if (Convert.ToSingle(Tx_CutterLength.Text) < 0 )
            {
                MessageBox.Show(Lang.T("铣刀直径设置有误，请确认！"));
                return false;
            }
            return true;
        }

        /// <summary>
        /// 退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!CheckData())
                    return;
                global.leftParameter.PcbThickness= Common.Common.GetAndWriteParamChangeLog(Tb_LeftPcbThickness, Lang.T("切割板厚左"), global.leftParameter.PcbThickness);
                global.rightParameter.PcbThickness = Common.Common.GetAndWriteParamChangeLog(Tb_RightPcbThickness, Lang.T("切割板厚右"), global.rightParameter.PcbThickness);

                //global.systemParameter.CutterDiameter = Common.Common.GetAndWriteParamChangeLog(Tb_CutterDiameter, System.Windows.Application.Current.Resources["END_MILL_DIAMETER"] as string, global.systemParameter.CutterDiameter);
                global.leftParameter.CutterDiameter = Common.Common.GetAndWriteParamChangeLog(Tb_CutterDiameter, Lang.T("左档案铣刀直径"), global.leftParameter.CutterDiameter);
                global.rightParameter.CutterDiameter = Common.Common.GetAndWriteParamChangeLog(Tb_CutterDiameterR, Lang.T("右档案铣刀直径"), global.rightParameter.CutterDiameter);
                global.systemParameter.CutterDiameter = Common.Common.GetAndWriteParamChangeLog(Tb_CutterDiameterRun, Lang.T("铣刀直径"), global.systemParameter.CutterDiameter);
                MainWindow.mainWindow.SetMainWindowCutterDiameter(global.leftParameter.CutterDiameter, global.rightParameter.CutterDiameter,global.systemParameter.CutterDiameter);
                global.systemParameter.SawThickness = Common.Common.GetAndWriteParamChangeLog(Tb_SawThickness, Lang.T("锯片厚度"), global.systemParameter.SawThickness);
                //MULTI_SEGMENT_MILLING
                global.systemParameter.CutterDeepen = Common.Common.GetAndWriteParamChangeLog(Cb_CutterDeepen, Lang.T("铣刀多段"), global.systemParameter.CutterDeepen);
                global.systemParameter.SegmentNuber = Common.Common.GetAndWriteParamChangeLog(Tb_SegmentNuber, Lang.T("铣刀段数"), global.systemParameter.SegmentNuber);
                global.systemParameter.SegmentNuber2 = Common.Common.GetAndWriteParamChangeLog(Tb_SegmentNuber2, Lang.T("铣刀段数"), global.systemParameter.SegmentNuber2);

                global.systemParameter.Lifetime = Common.Common.GetAndWriteParamChangeLog(Tb_Lifetime, Lang.T("铣刀寿命(0.1~300m)"), global.systemParameter.Lifetime);
                global.systemParameter.SawLifetime = Common.Common.GetAndWriteParamChangeLog(Tb_SawLifetime, Lang.T("锯片寿命(0.1~3000m)"), global.systemParameter.SawLifetime);
                global.systemParameter.Lifetime2 = Common.Common.GetAndWriteParamChangeLog(Tb_RightLifetime, Lang.T("铣刀寿命(0.1~300m)"), global.systemParameter.Lifetime2);



                ////临时写法 当前逻辑不满足 铣刀、锯片一体机
                global.systemParameter.LeftCutSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_LeftSpeed, Lang.T("左切割速度"), global.systemParameter.LeftCutSpeed);
                global.systemParameter.RightCutSpeed = Common.Common.GetAndWriteParamChangeLog(Tb_RightSpeed, Lang.T("左切割速度"), global.systemParameter.RightCutSpeed);
                global.systemParameter.LeftUpCutter = Common.Common.GetAndWriteParamChangeLog(Tb_LeftUpCutter, Lang.T("左提刀"), global.systemParameter.LeftUpCutter);
                global.systemParameter.RightUpCutter = Common.Common.GetAndWriteParamChangeLog(Tb_RightUpCutter, Lang.T("右提刀"), global.systemParameter.RightUpCutter);

                global.systemParameter.SawLifetimeNumber = Common.Common.GetAndWriteParamChangeLog(Tb_SawLifetime_Count, Lang.T("锯片寿命(number)"), global.systemParameter.SawLifetimeNumber);
                global.systemParameter.LifetimeNumber = Common.Common.GetAndWriteParamChangeLog(Tb_Lifetime_Count, Lang.T("铣刀寿命(number)"), global.systemParameter.LifetimeNumber);
                global.systemParameter.LifetimeNumber2 = Common.Common.GetAndWriteParamChangeLog(Tb_Righttime_Count, Lang.T("铣刀寿命(number)"), global.systemParameter.LifetimeNumber2);
                global.systemParameter.CutterLifeDst = Common.Common.GetAndWriteParamChangeLog(Rb_CutDst, Lang.T("切割距离管控"), global.systemParameter.CutterLifeDst);
                global.systemParameter.CutterLifeNumber = Common.Common.GetAndWriteParamChangeLog(Rb_CutNum, Lang.T("切割数量管控"), global.systemParameter.CutterLifeNumber);

                global.systemParameter.MillCutLength = Common.Common.GetAndWriteParamChangeLog(Tx_CutterLength, Lang.T("铣刀长度"), global.systemParameter.MillCutLength.HasValue? global.systemParameter.MillCutLength.Value:20.0f);
               
                MainWindow.mainWindow.InitMainUI();


                //if (global.Machine.currMachineState == MachineState.OPERATE)
                //{
                //    global.Machine.SetMachineState(MachineState.STANDBY);
                //}
            }
            catch { }
            Common.PublicModelMethod.FlushMemory();
            this.Close();
            //CutterFixtureWindow.Btn_CutterFixture3_Press = false;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Tb_Lifetime.Visibility = Visibility.Collapsed;
                Tb_SegmentNuber2.Visibility = Visibility.Collapsed;
                Tb_RightLifetime.Visibility = Visibility.Hidden;
                Tb_RightLifetime.Visibility = Visibility.Hidden;
                Tb_SegmentNuber2.Visibility = Visibility.Hidden;
                Tb_RightLifetime.Visibility = Visibility.Hidden;
                Btn_Cutter2Reset.Visibility = Visibility.Hidden;
                Btn_Reset2CutterNumber.Visibility = Visibility.Hidden;
                Tb_CutterNumber2.Visibility = Visibility.Hidden;
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    Lb_SegmentNuber.Visibility = Visibility.Collapsed;
                    Tb_SegmentNuber.Visibility = Visibility.Collapsed;
                    Cb_CutterDeepen.Visibility = Visibility.Collapsed;
                    Btn_ResetCutterNumber.Visibility = Visibility.Collapsed;
                    Tb_CutterNumber.Visibility = Visibility.Collapsed;
                    Tb_CutterDiameter.Visibility = Visibility.Collapsed;
                    Tb_RightLifetime.Visibility = Visibility.Collapsed;
                    lb_Lifetime.Visibility = Visibility.Collapsed;
                    Tb_CutterNumber2.Visibility = Visibility.Collapsed;
                    lb_CutterPam.Visibility = Visibility.Collapsed;
                    lb_Lifetime_Count.Visibility = Visibility.Collapsed;
                    Tb_Lifetime_Count.Visibility = Visibility.Collapsed;
                    Tb_Righttime_Count.Visibility = Visibility.Collapsed;
                    Btn_CutterReset.Visibility = Visibility.Collapsed;

                    Btn_Cutter2Reset.Visibility = Visibility.Collapsed;
                    Btn_Reset2CutterNumber.Visibility = Visibility.Collapsed;

                    Tb_CutterDiameterR.Visibility = Visibility.Collapsed;
                    lb_CutterPam2.Visibility = Visibility.Collapsed;
                    Tb_CutterDiameterRun.Visibility = Visibility.Collapsed;

                }
                else if (global.systemParameter.spindlesType == SpindlesType.Cutter ||
                         global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    Tb_SawLifetime.Visibility = Visibility.Collapsed;
                    lb_SawLifetime.Visibility = Visibility.Collapsed;
                    Tb_SawThickness.Visibility = Visibility.Collapsed;
                    lb_SawThickness.Visibility = Visibility.Collapsed;
                    Btn_SawCutterReset.Visibility = Visibility.Collapsed;
                    Btn_Cutter2Reset.Visibility = Visibility.Collapsed;
                    Btn_Reset2CutterNumber.Visibility = Visibility.Collapsed;
                    Tb_CutterNumber2.Visibility = Visibility.Collapsed;
                    Tb_RightLifetime.Visibility = Visibility.Collapsed;
                    Tb_Righttime_Count.Visibility = Visibility.Collapsed;
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        Tb_SegmentNuber2.Visibility = Visibility.Visible;
                        Tb_RightLifetime.Visibility = Visibility.Visible;
                        Btn_Cutter2Reset.Visibility = Visibility.Visible;
                        Btn_Reset2CutterNumber.Visibility = Visibility.Visible;
                        Tb_CutterNumber2.Visibility = Visibility.Visible;
                    }
                }
                else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw) 
                {
                    Lb_SegmentNuber.Visibility = Visibility.Visible;
                    Tb_SegmentNuber.Visibility = Visibility.Visible;
                      Cb_CutterDeepen.Visibility = Visibility.Visible;
                    Btn_ResetCutterNumber.Visibility = Visibility.Visible;
                    Tb_CutterNumber.Visibility = Visibility.Visible;
                    Tb_CutterDiameter.Visibility = Visibility.Visible;
                    Tb_RightLifetime.Visibility = Visibility.Collapsed;
                    lb_Lifetime.Visibility = Visibility.Collapsed;
                    Tb_CutterNumber2.Visibility = Visibility.Collapsed;
                    lb_CutterPam.Visibility = Visibility.Visible;
                    lb_Lifetime_Count.Visibility = Visibility.Collapsed;
                    Tb_Lifetime_Count.Visibility = Visibility.Collapsed;
                    Tb_Righttime_Count.Visibility = Visibility.Collapsed;
                    Btn_CutterReset.Visibility = Visibility.Visible;

                    Btn_Cutter2Reset.Visibility = Visibility.Collapsed;
                    Btn_Reset2CutterNumber.Visibility = Visibility.Collapsed;
                }
                //切割寿命管控
                if(global.systemParameter.CutterLifeDst)
                {
                    CutterLifeControl(true);
                }
                else if(global.systemParameter.CutterLifeNumber)
                {
                    CutterLifeControl(false);
                }

                Tb_LeftPcbThickness.Text = global.leftParameter.PcbThickness.ToString("f2");
                Tb_RightPcbThickness.Text = global.rightParameter.PcbThickness.ToString("f2");
                Tb_CutterDiameterRun.Text = global.systemParameter.CutterDiameter.ToString("f2");
                Tb_CutterDiameter.Text = global.leftParameter.CutterDiameter.ToString("f2");
                Tb_CutterDiameterR.Text = global.rightParameter.CutterDiameter.ToString("f2");

                Tb_LeftSpeed.Text = global.systemParameter.LeftCutSpeed.ToString();
                Tb_LeftUpCutter.Text = global.systemParameter.LeftUpCutter.ToString();

                Tb_RightSpeed.Text = global.systemParameter.RightCutSpeed.ToString();
                Tb_RightUpCutter.Text = global.systemParameter.RightUpCutter.ToString();

                Cb_CutterDeepen.IsChecked = global.systemParameter.CutterDeepen;
                Tb_SegmentNuber.Text = global.systemParameter.SegmentNuber.ToString();
                Tb_SegmentNuber2.Text = global.systemParameter.SegmentNuber2.ToString();
                Tb_Lifetime.Text = global.systemParameter.Lifetime.ToString("f2");
                Tb_RightLifetime.Text = global.systemParameter.Lifetime2.ToString("f2");
                Tb_Lifetime_Count.Text = global.systemParameter.LifetimeNumber.ToString();
                Tb_Righttime_Count.Text = global.systemParameter.LifetimeNumber2.ToString();
                Tb_SawThickness.Text = global.systemParameter.SawThickness.ToString("f2");
                Tb_SawLifetime.Text = global.systemParameter.SawLifetime.ToString("f2");
                Tb_SawLifetime_Count.Text = global.systemParameter.SawLifetimeNumber.ToString();
                if (!global.systemParameter.MillCutLength.HasValue)
                {
                    global.systemParameter.MillCutLength = new float();
                    global.systemParameter.MillCutLength = 20;
                }
                   Tx_CutterLength.Text = global.systemParameter.MillCutLength?.ToString("f2");
                
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    Tb_CutterNumber.Text = global.systemParameter.LeftCutterNumber.ToString();
                    Tb_CutterNumber2.Text = global.systemParameter.RightCutterNumber.ToString();
                }
                else
                {
                    Tb_CutterNumber.Text = global.systemParameter.CutterNumber.ToString();
                }
                Rb_CutDst.IsChecked = global.systemParameter.CutterLifeDst;
                Rb_CutNum.IsChecked = global.systemParameter.CutterLifeNumber;

               if( global.RPlat == null|| !global.IsDoublePlat)
                {
                    Tb_RightPcbThickness.Visibility = Visibility.Hidden;
                    Tb_RightSpeed.Visibility = Visibility.Hidden;
                    Tb_RightUpCutter.Visibility = Visibility.Hidden;
                    Tb_SegmentNuber2.Visibility = Visibility.Hidden;
                    Tb_RightLifetime.Visibility = Visibility.Hidden;
                }
            }
            catch { }
        }

        private void Tb_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            textBox.SetValue(InputMethod.IsInputMethodEnabledProperty, false);
            //"^[0-9] + (.[0-9]{0,2})?$"
            //"^[0-9]+(.[0-9]{1,3})?$"
            Regex numbeRegex = new Regex("^[0-9]*([.][0-9]{0,2})*$");
            e.Handled =
                    !numbeRegex.IsMatch(
                        textBox.Text.Insert(
                            textBox.SelectionStart, e.Text));
            //textBox.Text = textBox.Text.Trim();
        }

        private void Tb_PreviewTextInput1(object sender, TextCompositionEventArgs e)
        {
            var textBox = sender as TextBox;
            //这是对中文值的判断
            if (textBox == null) return;
            textBox.SetValue(InputMethod.IsInputMethodEnabledProperty, false);

            Regex numbeRegex = new Regex("^[0-9]*$");
            e.Handled = !Common.RegexMatch.IsNonZeroInt(textBox.Text.Insert(
                             textBox.SelectionStart, e.Text));
            //textBox.Text = textBox.Text.Trim();
        }

        private void Tb_SegmentNuber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Cb_CutterDeepen == null) return;
            if (Cb_CutterDeepen == null) return;
            try
            {
                if (Cb_CutterDeepen.IsChecked == false)
                {
                    Tb_SegmentNuber.Text = "1";
                    if (global.systemParameter.CurSegmentNuber > 1)
                    {
                        global.systemParameter.CurSegmentNuber = 1;
                    }
                    return;
                }
                else
                {
                    if (Convert.ToInt32(Tb_SegmentNuber.Text) < 2)
                    {
                        Tb_SegmentNuber.Text = "2";
                        if (global.systemParameter.CurSegmentNuber > 2)
                        {
                            global.systemParameter.CurSegmentNuber = 2;
                        }
                    }
                    else if (Convert.ToInt32(Tb_SegmentNuber.Text) > 3)
                    {
                        Tb_SegmentNuber.Text = "3";
                    }
                }

            }
            catch { }
            //if (Convert.ToInt32(Tb_SegmentNuber.Text) > 3)
            //{
            //    Tb_SegmentNuber.Text = "3";
            //}
        }

        private void Cb_CutterDeepen_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_CutterDeepen.Focusable)
            {
                Tb_SegmentNuber.IsEnabled = true;
                Tb_SegmentNuber.Text = "2";
                Tb_SegmentNuber2.IsEnabled = true;
                Tb_SegmentNuber2.Text = "2";
                Common.Common.WriteMessage(true, ThisFile, "Cb_CutterDeepen_Checked", (int)SystemErr.Err_None, Lang.T("铣刀多段-打开"));
            }
        }

        private void Cb_CutterDeepen_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_CutterDeepen.Focusable)
            {
                Tb_SegmentNuber.IsEnabled = false;
                Tb_SegmentNuber.Text = "1";
                Tb_SegmentNuber2.IsEnabled = false;
                Tb_SegmentNuber2.Text = "1";
                Common.Common.WriteMessage(true, ThisFile, "Cb_CutterDeepen_Unchecked", (int)SystemErr.Err_None, Lang.T("铣刀多段-关闭"));
            }
        }

        private void Btn_CutterReset_Click(object sender, RoutedEventArgs e)
        {
            global.systemParameter.CutDistance = 0;
            global.systemParameter.CurSegmentNuber = 1;
            global.systemParameter.CutterLength = 0;

            global.systemParameter.CurrCutterNumber = 0;
            Common.Common.WriteMessage(true, ThisFile, "Btn_CutterReset_Click", (int)SystemErr.Err_None, Lang.T("刀具寿命归零钮"));
        }

        private void Btn_ResetCutterNumber_Click(object sender, RoutedEventArgs e)
        {
            if(global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                Tb_CutterNumber.Text = global.systemParameter.platCutterNum.ToString();
                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
            }
            else
            {
                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                Tb_CutterNumber.Text = global.systemParameter.CutterTotalNum.ToString();
                global.systemParameter.LeftCutterNumber = global.systemParameter.platCutterNum;
                if (global.RPlat != null)
                {
                    global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
                }
            }
            Common.Common.WriteMessage(true, ThisFile, "Btn_ResetCutterNumber_Click", (int)SystemErr.Err_None, Lang.T("铣刀库存数重置"));
        }

        private void Tb_LeftPcbThickness_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_LeftPcbThickness.Text) < 0.1)
                {
                    //Tb_LeftPcbThickness.Text = "0.1";
                }
                else if (Convert.ToSingle(Tb_LeftPcbThickness.Text) > 4)
                {
                    Tb_LeftPcbThickness.Text = "4";
                }
            }
            catch { }
        }

        private void Tb_RightPcbThickness_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_RightPcbThickness.Text) < 0.1)
                {
                    //Tb_RightPcbThickness.Text = "0.1";
                }
                else if (Convert.ToSingle(Tb_RightPcbThickness.Text) > 4)
                {
                    Tb_RightPcbThickness.Text = "4";
                }
            }
            catch { }
        }

        private void Tb_CutterDiameter_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_CutterDiameter.Text) < 0.8)
                {
                    //Tb_CutterDiameter.Text = "0.8";
                }
                else if (Convert.ToSingle(Tb_CutterDiameter.Text) > 3)
                {
                    Tb_CutterDiameter.Text = "3";
                }
            }
            catch { }
        }

        private void Tb_CutterDiameterR_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_CutterDiameterR.Text) < 0.8)
                {
                    //Tb_CutterDiameterR.Text = "0.8";
                }
                else if (Convert.ToSingle(Tb_CutterDiameterR.Text) > 3)
                {
                    Tb_CutterDiameterR.Text = "3";
                }
            }
            catch { }
        }

        private void Tb_Lifetime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToSingle(Tb_Lifetime.Text) < 0.1)
                {
                    //Tb_Lifetime.Text = "0.1";
                }
                else if (Convert.ToSingle(Tb_Lifetime.Text) > 300)
                {
                    Tb_Lifetime.Text = "300";
                }


            }
            catch { }
        }

        private void Tb_LeftUpCutter_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_LeftUpCutter.Text) < 1)
                {
                    Tb_LeftUpCutter.Text = "1";
                }
                else if (Convert.ToSingle(Tb_LeftUpCutter.Text) > 45)
                {
                    Tb_LeftUpCutter.Text = "45";
                }
            }
            catch { }
        }

        private void Tb_RightUpCutter_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_RightUpCutter.Text) < 1)
                {
                    Tb_RightUpCutter.Text = "1";
                }
                else if (Convert.ToSingle(Tb_RightUpCutter.Text) > 45)
                {
                    Tb_RightUpCutter.Text = "45";
                }
            }
            catch { }
        }

        private void Tb_LeftSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_LeftSpeed.Text) < 1)
                {
                    Tb_LeftSpeed.Text = "1";
                }
                if (global.Devices == DevicesType.ZM300SV)
                {
                    if (Convert.ToSingle(Tb_LeftSpeed.Text) > 160)
                    {
                        Tb_LeftSpeed.Text = "160";
                    }
                }
                else
                {
                    if (Convert.ToSingle(Tb_LeftSpeed.Text) > 100)
                    {
                        Tb_LeftSpeed.Text = "100";
                    }
                }
            }
            catch { }
        }

        private void Tb_RightSpeed_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_RightSpeed.Text) < 1)
                {
                    Tb_RightSpeed.Text = "1";
                }
                if (global.Devices == DevicesType.ZM300SV)
                {
                    if (Convert.ToSingle(Tb_RightSpeed.Text) > 160)
                    {
                        Tb_RightSpeed.Text = "160";
                    }
                }
                else
                {
                    if (Convert.ToSingle(Tb_RightSpeed.Text) > 100)
                    {
                        Tb_RightSpeed.Text = "100";
                    }
                }
            }
            catch { }
        }

        private void Tb_SawLifetime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToSingle(Tb_SawLifetime.Text) < 0.1)
                {
                    //Tb_Lifetime.Text = "0.1";
                }
                else if (Convert.ToSingle(Tb_SawLifetime.Text) > 3000)
                {
                    Tb_SawLifetime.Text = "3000";
                }


            }
            catch { }
        }

        /// <summary>
        /// 切割距离管控
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_CutDst_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_CutDst.IsFocused)
            {
                CutterLifeControl(true);
                Common.Common.WriteMessage(true, ThisFile, "Rb_CutNum_Checked", (int)SystemErr.Err_None, Lang.T("切割距离管控-打开"));
            }
        }

        /// <summary>
        /// 切割数量管控
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Rb_CutNum_Checked(object sender, RoutedEventArgs e)
        {
            if (Rb_CutNum.IsFocused)
            {
                CutterLifeControl(false);
                Common.Common.WriteMessage(true, ThisFile, "Rb_CutNum_Checked", (int)SystemErr.Err_None, Lang.T("切割数量管控-打开"));
            }
        }


        /// <summary>
        /// 切割寿命类型管控
        /// </summary>
        /// <param name="dst"></param>
        private void CutterLifeControl(bool dst )
        {
            if (global.systemParameter.spindlesType == SpindlesType.Cutter ||
                  global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                lb_Lifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                Tb_Lifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;

                
                lb_Lifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
                Tb_Lifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;

                Tb_SawLifetime_Count.Visibility =  Visibility.Hidden ;
                lb_SawLifetime_Count.Visibility = Visibility.Hidden;
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    Tb_RightLifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                    Tb_Righttime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
                }
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Saw)
            {
                lb_SawLifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                Tb_SawLifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                Tb_RightLifetime.Visibility = Visibility.Hidden;
                Tb_Righttime_Count.Visibility = Visibility.Hidden;
                lb_SawLifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
                Tb_SawLifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
            }
            else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
            {
                lb_Lifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                Tb_Lifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                lb_SawLifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                Tb_SawLifetime.Visibility = dst ? Visibility.Visible : Visibility.Hidden;
                Tb_RightLifetime.Visibility = Visibility.Hidden;
                Tb_Righttime_Count.Visibility = Visibility.Hidden;
                lb_Lifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
                Tb_Lifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
                lb_SawLifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
                Tb_SawLifetime_Count.Visibility = dst ? Visibility.Hidden : Visibility.Visible;
            }
        }

        private void Tb_SawLifetime_Count_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_SawLifetime_Count.Text) < 1)
                {
                    Tb_SawLifetime_Count.Text = "1";
                }

                if (Convert.ToSingle(Tb_SawLifetime_Count.Text) > 10000)
                {
                    Tb_SawLifetime_Count.Text = "10000";
                }
            }
            catch { }
        }

        private void Tb_Lifetime_Count_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_Lifetime_Count.Text) < 1)
                {
                    Tb_Lifetime_Count.Text = "1";
                }

                if (Convert.ToSingle(Tb_Lifetime_Count.Text) > 1500)
                {
                    Tb_Lifetime_Count.Text = "1500";
                }
            }
            catch { }
        }


        private void Tb_RightLifetime_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (Convert.ToSingle(Tb_RightLifetime.Text) < 0.1)
                {
                    //Tb_RightLifetime.Text = "0.1";
                }
                else if (Convert.ToSingle(Tb_RightLifetime.Text) > 300)
                {
                    Tb_RightLifetime.Text = "300";
                }


            }
            catch { }
        }

        private void Tb_SegmentNuber2_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Cb_CutterDeepen == null) return;
            try
            {
                if (Cb_CutterDeepen.IsChecked == false)
 {
                    Tb_SegmentNuber2.Text = "1";
                    if(global.systemParameter.CurSegmentNuber>1)
                    {
                        global.systemParameter.CurSegmentNuber = 1;
                    }                    return;
  }
                else
                {
                    if (Convert.ToInt32(Tb_SegmentNuber2.Text) < 2)
                    {
                        Tb_SegmentNuber2.Text = "2";
                        if (global.systemParameter.CurSegmentNuber > 2)
                        {
                            global.systemParameter.CurSegmentNuber = 2;
                        }
                    }
                    else if (Convert.ToInt32(Tb_SegmentNuber2.Text) > 3)
                    {
                        Tb_SegmentNuber2.Text = "3";
                    }
                }

            }
            catch { }
        }

        private void Btn_SawCutterReset_Click(object sender, RoutedEventArgs e)
        {
            global.systemParameter.SawLength = 0;
            global.systemParameter.SawCutNumber = 0;
            Common.Common.WriteMessage(true, ThisFile, "Btn_SawCutterReset_Click", (int)SystemErr.Err_None, Lang.T("锯片寿命归零钮"));
        }

        private void Btn_CutterReset2_Click(object sender, RoutedEventArgs e)
        {
            global.systemParameter.CutDistance2 = 0;
            global.systemParameter.CurSegmentNuber2 = 1;
            global.systemParameter.CutterLength2 = 0;

            global.systemParameter.CurrCutterNumber2 = 0;
            Common.Common.WriteMessage(true, ThisFile, "Btn_CutterReset2_Click", (int)SystemErr.Err_None, Lang.T("刀具2寿命归零钮"));
        }

        private void Btn_Reset2CutterNumber_Click(object sender, RoutedEventArgs e)
        {
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.systemParameter.CutterNumber = global.systemParameter.CutterTotalNum;
                Tb_CutterNumber2.Text = global.systemParameter.platCutterNum.ToString();
                global.systemParameter.RightCutterNumber = global.systemParameter.platCutterNum;
            }
            Common.Common.WriteMessage(true, ThisFile, "Btn_Reset2CutterNumber_Click", (int)SystemErr.Err_None, Lang.T("铣刀2库存数重置"));
        }

        private void Tb_Righttime_Count_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_Righttime_Count.Text) < 1)
                {
                    Tb_Righttime_Count.Text = "1";
                }

                if (Convert.ToSingle(Tb_Righttime_Count.Text) > 1500)
                {
                    Tb_Righttime_Count.Text = "1500";
                }
            }
            catch { }
        }

        private void Tb_CutterDiameterRun_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Convert.ToSingle(Tb_CutterDiameterRun.Text) < 0.5)
                {
                    //Tb_CutterDiameterRun.Text = "0.5";
                }
                else if (Convert.ToSingle(Tb_CutterDiameterRun.Text) > 3)
                {
                    Tb_CutterDiameterRun.Text = "3";
                }
            }
            catch { }
        }
    }
}
