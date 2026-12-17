using Seprays.Model.Localization;
using Seprays.Core;
using Seprays.Cutting;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ZMSYSTEM.Control
{
    /// <summary>
    /// ManualWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ManualWindow : Window
    {
        private ICut _cut ;
        private CutterType cutterType;
        public ManualWindow(ICut cutter, CutterType type )
        {
            InitializeComponent();
            _cut = cutter;
            cutterType = type;
            if (type == CutterType.Milling)
            {
                if(global.systemParameter.DropKnife)
                {
                    No_Button.Visibility = Visibility.Collapsed;
                }
                else
                {
                    Yes_Button.IsEnabled = false;
                    int err = 0;
                    if (_cut.CutIndex == 1)
                    {
                        Common.Common.SwitchToolChange(1, true, ref err);
                        if (global.systemIO.Output.ToolChange.enable)
                        {
                            Yes_Button.IsEnabled = true;
                        }
                    }
                    else
                    {
                        Common.Common.SwitchToolChange(2, true, ref err);
                        if (global.systemIO.Output.ToolChange2.enable)
                        {
                            Yes_Button.IsEnabled = true;
                        }
                    }
                }

            }
            else if(type == CutterType.Saw)
            {
                //判断当前主轴控制类型是否为伺服电机
                //if(global.systemParameter.SawController == SpindleController.Servo)
                //{
                //    int err = 0;
                //    global.motion.SetOutput(global.systemIO.Output.EnableSawSpindle.index,0,ref err );
                //}
                No_Button.Visibility = Visibility.Hidden;
                TB_Context.Text = Lang.T("请手动更换锯片，更换完成后请点击 完成换刀");
            }
        }

        private int ChiefClamp = 1;
        /// <summary>
        /// 主套筒夹
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void No_Button_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            if (ChiefClamp == 0)
            {
                _cut.SetChiefAxisclamp(true, ref err);
                ChiefClamp = 1;
                Yes_Button.IsEnabled = false;
                No_Button.Content = No_Button.Content = Lang.T("主套筒紧"); ;
            }
            else
            {
                _cut.SetChiefAxisclamp(false, ref err);
                Yes_Button.IsEnabled = true;
                ChiefClamp = 0;
                No_Button.Content = Lang.T("主套筒松");
            }

        }

        /// <summary>
        /// 完成换刀
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Yes_Button_Click(object sender, RoutedEventArgs e)
        {
            int err = 0;
            //if (global.IsStart)
            //{
                //_cut.ChiefAxisStart(cutterType, ref err);
                //_cut.SwitchChiefAxisSpeed(cutterType, false, ref err);
            //}
            if (_cut.CutIndex == 1)
            {
                if (cutterType == CutterType.Milling)
                {
                    global.systemParameter.CutDistance = 0;
                    global.systemParameter.CurSegmentNuber = 1;
                    global.systemParameter.CutterLength = 0;
                }
                else if (cutterType == CutterType.Saw)
                {
                    global.systemParameter.SawLength = 0;
                }
                else if (cutterType == CutterType.Cutter_Saw)
                {
                    global.systemParameter.CutDistance = 0;
                    global.systemParameter.CurSegmentNuber = 1;
                    global.systemParameter.CutterLength = 0;
                    global.systemParameter.SawLength = 0;
                }
                Common.Common.SwitchToolChange(1, false, ref err);
            }
            else
            {
                if(global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.systemParameter.CutDistance2 = 0;
                    global.systemParameter.CurSegmentNuber2 = 1;
                    global.systemParameter.CutterLength2 = 0;
                }
                else 
                {
                    if(cutterType == CutterType.Milling)
                    {
                        global.systemParameter.CutDistance = 0;
                        global.systemParameter.CurSegmentNuber = 1;
                        global.systemParameter.CutterLength = 0;
                    }
                    else if(cutterType == CutterType.Saw)
                    {
                        global.systemParameter.SawLength = 0;
                    }
                    else if ( cutterType == CutterType.Cutter_Saw)
                    {
                        global.systemParameter.CutDistance = 0;
                        global.systemParameter.CurSegmentNuber = 1;
                        global.systemParameter.CutterLength = 0;
                        global.systemParameter.SawLength = 0;
                    }
                }
                Common.Common.SwitchToolChange(2, false, ref err);
            }
            ////判断当前主轴控制类型是否为伺服电机
            //if (cutterType == CutterType.Saw && global.systemParameter.SawController == SpindleController.Servo)
            //{
            //    global.motion.SetOutput(global.systemIO.Output.EnableSawSpindle.index, 1, ref err);
            //}
            this.Close();
        }
    }
}
