using Seprays.Model.Localization;
using HalconDotNet;
using IoTClient;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Model;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Windows.Threading;
using ZMSYSTEM.Common;
using ZMSYSTEM.Services;
using ZMSYSTEM.UI;
using Seprays.EdgeFound;
using Seprays.Core.Tools;
using Seprays.MarkVision;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;
namespace ZMSYSTEM.UI.Pages
{
    /// <summary>
    /// ParaPositionWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ParaPositionPage : Page, IPageBase
    {

        /// <summary>
        /// 左Mrak点按钮状态
        /// </summary>
        public static bool LButtonMarkState = false;

        /// <summary>
        /// 右Mrak点按钮状态
        /// </summary>
        public static bool RButtonMarkState = false;

        private int MoErr = 0;
        private const string ThisFile = "ParaPositionPage";
        public delegate void RefreshDataGridHandler();
        public event RefreshDataGridHandler RefreshDataGridFun;
        bool STOP = false;
        private bool Result = true;
        private string markTest = "";
        private System.Windows.Media.Color markColor = System.Windows.Media.Colors.Red;
        private int MarkIndex = 0;
        private int CurMarkIndex = 0;
        private int STEP = 0;
        private int FSTEP = 0;

        public static bool pTRun = true;
        public static bool Shot = false;
        public static bool MarkRun = true;
        public LRParam lParamOrg;
        public LRParam rParamOrg;
        public string msg;
        public PointF EndXMarkPoint = new PointF();
        public PointF EndYMarkPoint = new PointF();
        public int MSINDEX = 0; //mark group select
        public List<DataTable> ds = new List<DataTable>();
        public float TrimSpeed = 0.01f;
        public float ResolutionX;
        public float ResolutionY;
        private bool isAllFixtakingHander = false;
        private bool InitCompleted = false;
        private TaskState state = TaskState.IDEL;
        private bool Run = false;

        public ParaPositionPage()
        {
            InitializeComponent();
          
        }

        private void EnabledUI(int PlatformIndex, bool Enable)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                uint ioValue = 0;
                int err = 0;

                try
                {
                    string name = Lang.T("左");
                    if (PlatformIndex == 1)
                    {
                        //this.Dispatcher.BeginInvoke(new Action(() =>
                        //{
                        Tb_Similarity.IsEnabled = Enable;
                        Tb_Similarity1.IsEnabled = Enable;
                        Btn_FoolProof_Move.IsEnabled = Enable;
                        Btn_FoolProof_Test.IsEnabled = Enable;
                        Bt_FixedPointSet.IsEnabled = Enable;
                        Btn_Fixtaking.IsEnabled = Enable;
                        Btn_All.IsEnabled = Enable;
                        Btn_LeftTarget1.IsEnabled = Enable;
                        Btn_Left1.IsEnabled = Enable;
                        Btn_Left2.IsEnabled = Enable;
                        Cb_MuchMark.IsEnabled = Enable;
                        Btn_FoolProof.IsEnabled = Enable;
                        Cb_MuchMark.IsChecked = global.leftParameter.MuchMark;

                        SingleMarkUIEnabled();

                        //Btn_Alter.IsEnabled = Enable;
                        //Cb_MarkGroupSelect.IsEnabled = Enable;
                        Btn_VisualParameters.IsEnabled = Enable;
                        global.motion.GetInput(global.systemIO.Input.CoverUp.index, ref ioValue, ref err);
                        if (ioValue == 0)
                        {
                            //Btn_MuchMarkMake.IsEnabled = global.leftParameter.MuchMark;
                            Btn_MuchMarkMake.IsEnabled = true;
                        }
                        else
                        {
                            Btn_MuchMarkMake.IsEnabled = false;
                        }

                        //Btn_Left1.Content = "左1";
                        //Btn_Left2.Content = "左2";
                     
                        Btn_LeftTarget1.Content = Lang.T("靶标测试1");
                        Tb_FocalLengthHeight.Text = global.leftParameter.CameraFocalDistance.ToString();
                        //}));
                        if (Enable)
                        {
                            Tb_Similarity.Text = global.leftParameter.MinScore.ToString();
                            Tb_Similarity1.Text = global.leftParameter.FoolMinScore.ToString();
                            global.cameraOne.ExposureTime = global.leftParameter.LightFunction3;
                            global.leftParameter.KeySt = -1;
                            lParamOrg.KeySt = -1;
                            if (global.leftParameter.BaseMarkPoint1[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint1[MSINDEX].Y == 0)
                            {
                                global.leftParameter.BaseMarkPoint1[MSINDEX].X = global.systemParameter.RsLimit_X / 4;
                                global.leftParameter.BaseMarkPoint1[MSINDEX].Y = global.systemParameter.LeftCuttingPosition;
                            }
                            if (global.leftParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.leftParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                            {
                                global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X / 4;
                                global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.LeftCuttingPosition;
                            }
                            //this.Dispatcher.BeginInvoke(new Action(() =>
                            //{
                            if (global.leftParameter.MinScore < 1)
                                global.leftParameter.MinScore = 85;
                            Tb_Similarity.Text = global.leftParameter.MinScore.ToString();
                            Tb_Similarity1.Text = global.leftParameter.FoolMinScore.ToString();
                            Cb_MuchMark.IsChecked = global.leftParameter.MuchMark;
                            if (global.leftParameter.Workpiece == 0)
                                global.leftParameter.Workpiece = 1;
                            Tb_Workpiece.Text = global.leftParameter.Workpiece.ToString();
                            Cb_MarkGroupSelect.Items.Clear();
                            for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                Cb_MarkGroupSelect.Items.Add((i + 1));
                            if (global.leftParameter.MuchMark)
                            {
                                Cb_MarkGroupSelect.Visibility = Visibility.Visible;
                                Cb_MarkGroupSelect.SelectedIndex = 0;
                                Tb_MarkGroupSelect.Visibility = Visibility.Visible;
                            }
                            else
                            {
                                Cb_MarkGroupSelect.Visibility = Visibility.Hidden;
                                Tb_MarkGroupSelect.Visibility = Visibility.Hidden;
                            }

                            int CT = global.leftParameter.Workpiece;

                            myGrid.Height = 600 * CT / 16;
                            if (myGrid.Height < 600 * 5 / 16)
                                myGrid.Height = 600 * 5 / 16;
                            for (int i = 0; i < CT; i++)
                            {
                                var tb = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<TextBlock>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                var btn = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<Button>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                TextBlock t = tb.First();
                                t.Visibility = Visibility.Visible;
                                Button b1 = btn.First();
                                b1.Visibility = Visibility.Visible;
                                b1.Content = Lang.T("左") + ((2 * i) + 1).ToString();
                                if (global.leftParameter.ImageMark1[0] == null)
                                {
                                    b1.IsEnabled = false;
                                }
                                else
                                {
                                    b1.IsEnabled = Enable;
                                }
                                Button b2 = btn.Last();
                                b2.Visibility = Visibility.Visible;
                                b2.Content = Lang.T("左") + ((2 * i) + 2).ToString();
                                if (global.leftParameter.ImageMark1[0] == null)
                                {
                                    b2.IsEnabled = false;
                                }
                                else
                                {
                                    b2.IsEnabled = Enable;
                                }
                                RowDefinition rowDef = myGrid.RowDefinitions[i];
                                rowDef.Height = new GridLength(1, GridUnitType.Star);
                            }

                            for (int i = CT; i < 16; i++)
                            {
                                var tb = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<TextBlock>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                var btn = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<Button>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                TextBlock t = tb.First();
                                t.Visibility = Visibility.Hidden;
                                Button b1 = btn.First();
                                b1.Visibility = Visibility.Hidden;
                                b1.Content = Lang.T("左") + ((2 * i) + 1).ToString();
                                b1.IsEnabled = !Enable;
                                Button b2 = btn.Last();
                                b2.Visibility = Visibility.Hidden;
                                b2.Content = Lang.T("左") + ((2 * i) + 2).ToString();
                                b2.IsEnabled = !Enable;
                                RowDefinition rowDef = myGrid.RowDefinitions[i];
                                rowDef.Height = new GridLength(0, GridUnitType.Star);
                                if (global.leftParameter.ImageMark1 == null)
                                {
                                    global.leftParameter.ImageMark1 = new Bitmap[16];
                                }
                                if (global.leftParameter.ImageMark2 == null)
                                {
                                    global.leftParameter.ImageMark2 = new Bitmap[16];
                                }
                                if (global.leftParameter.ImageMark1[MSINDEX] is null)
                                {
                                    Btn_Fixtaking.IsEnabled = false;
                                    Btn_All.IsEnabled = false;
                                    Btn_LeftTarget1.IsEnabled = false;
                                    //Btn_Left1.IsEnabled = Enable;
                                    //Btn_Left2.IsEnabled = Enable;
                                    //Cb_MuchMark.IsEnabled = false;
                                    Btn_Alter.IsEnabled = false;
                                    Cb_MarkGroupSelect.IsEnabled = false;
                                    Btn_MuchMarkMake.IsEnabled = false;

                                }

                            }
                            //}));
                        }
                        else
                        {
                            Tb_Similarity_LostFocus(null, null);
                            int CT = 16;
                            myGrid.Height = 600 * CT / 16;
                            if (myGrid.Height < 600 * 5 / 16)
                                myGrid.Height = 600 * 5 / 16;
                            for (int i = 0; i < CT; i++)
                            {
                                var tb = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<TextBlock>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                var btn = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<Button>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                TextBlock t = tb.First();
                                t.Visibility = Visibility.Hidden;
                                Button b1 = btn.First();
                                b1.Visibility = Visibility.Hidden;
                                b1.Content = Lang.T("左") + ((2 * i) + 1).ToString();
                                b1.IsEnabled = Enable;
                                Button b2 = btn.Last();
                                b2.Visibility = Visibility.Hidden;
                                b2.Content = Lang.T("左") + ((2 * i) + 2).ToString();
                                b2.IsEnabled = Enable;
                                RowDefinition rowDef = myGrid.RowDefinitions[i];
                                rowDef.Height = new GridLength(1, GridUnitType.Star);
                            }

                        }
                    }
                    else if (PlatformIndex == 2)
                    {
                        name = Lang.T("右");
                        //this.Dispatcher.BeginInvoke(new Action(() =>
                        //{
                        Tb_Similarity.IsEnabled = Enable;
                        Tb_Similarity1.IsEnabled = Enable;
                        Btn_FoolProof_Move.IsEnabled = Enable;
                        Btn_FoolProof_Test.IsEnabled = Enable;
                        Bt_FixedPointSet.IsEnabled = Enable;
                        Btn_Fixtaking.IsEnabled = Enable;
                        Btn_All.IsEnabled = Enable;
                        Btn_LeftTarget1.IsEnabled = Enable;
                        Btn_Left1.IsEnabled = Enable;
                        Btn_Left2.IsEnabled = Enable;
                        Cb_MuchMark.IsEnabled = Enable;
                        Btn_Alter.IsEnabled = Enable;
                        Cb_MarkGroupSelect.IsEnabled = Enable;
                        Cb_MuchMark.IsEnabled = Enable;
                        Btn_FoolProof.IsEnabled = Enable;
                        Btn_VisualParameters.IsEnabled = Enable;
                        Cb_MuchMark.IsChecked = global.rightParameter.MuchMark;
                        //Btn_Left1.Content = "右1";
                        //Btn_Left2.Content = "右2";
                       
                        Btn_LeftTarget1.Content = Lang.T("靶标测试1");
                        Tb_FocalLengthHeight.Text = global.rightParameter.CameraFocalDistance.ToString();
                        global.motion.GetInput(global.systemIO.Input.CoverUp2.index, ref ioValue, ref err);
                        if (ioValue == 0)
                        {
                            //Btn_MuchMarkMake.IsEnabled = global.leftParameter.MuchMark;
                            Btn_MuchMarkMake.IsEnabled = true;
                        }
                        else
                        {
                            Btn_MuchMarkMake.IsEnabled = false;
                        }
                        //Btn_MuchMarkMake.IsEnabled = global.rightParameter.MuchMark;
                        //}));
                        if (Enable)
                        {
                            Tb_Similarity.Text = global.rightParameter.MinScore.ToString();
                            Tb_Similarity1.Text = global.rightParameter.FoolMinScore.ToString();
                            global.cameraOne.ExposureTime = global.rightParameter.LightFunction3;
                            global.rightParameter.KeySt = -1;
                            rParamOrg.KeySt = -1;
                            if (global.rightParameter.ImageMark1 == null)
                            {
                                global.rightParameter.ImageMark1 = new Bitmap[16];
                            }
                            if (global.rightParameter.ImageMark2 == null)
                            {
                                global.rightParameter.ImageMark2 = new Bitmap[16];
                            }
                            if (global.rightParameter.BaseMarkPoint1[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint1[MSINDEX].Y == 0)
                            {
                                global.rightParameter.BaseMarkPoint1[MSINDEX].X = global.systemParameter.RsLimit_X * 3 / 4;
                                global.rightParameter.BaseMarkPoint1[MSINDEX].Y = global.systemParameter.RightCuttingPosition;
                            }
                            if (global.rightParameter.BaseMarkPoint2[MSINDEX].X == 0 && global.rightParameter.BaseMarkPoint2[MSINDEX].Y == 0)
                            {
                                global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.systemParameter.RsLimit_X * 3 / 4;
                                global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.systemParameter.RightCuttingPosition;
                            }
                            //this.Dispatcher.Invoke(new Action(() =>
                            //{
                            if (global.rightParameter.MinScore < 1)
                                global.rightParameter.MinScore = 85;
                            Tb_Similarity.Text = global.rightParameter.MinScore.ToString();
                            Tb_Similarity1.Text = global.rightParameter.FoolMinScore.ToString();
                            Cb_MuchMark.IsChecked = global.rightParameter.MuchMark;
                            if (global.rightParameter.Workpiece == 0)
                                global.rightParameter.Workpiece = 1;
                            Tb_Workpiece.Text = global.rightParameter.Workpiece.ToString();
                            Cb_MarkGroupSelect.Items.Clear();
                            for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                Cb_MarkGroupSelect.Items.Add((i + 1));
                            if (global.rightParameter.MuchMark)
                            {
                                Cb_MarkGroupSelect.Visibility = Visibility.Visible;
                                Cb_MarkGroupSelect.SelectedIndex = 0;
                                Tb_MarkGroupSelect.Visibility = Visibility.Visible;
                            }
                            else
                            {
                                Cb_MarkGroupSelect.Visibility = Visibility.Hidden;
                                Tb_MarkGroupSelect.Visibility = Visibility.Hidden;
                            }

                            int CT = global.rightParameter.Workpiece;

                            myGrid.Height = 600 * CT / 16;
                            if (myGrid.Height < 600 * 5 / 16)
                                myGrid.Height = 600 * 5 / 16;
                            for (int i = 0; i < CT; i++)
                            {
                                var tb = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<TextBlock>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                var btn = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<Button>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                TextBlock t = tb.First();
                                t.Visibility = Visibility.Visible;
                                Button b1 = btn.First();
                                b1.Visibility = Visibility.Visible;
                                b1.Content = Lang.T("右") + ((2 * i) + 1).ToString();
                                if (global.rightParameter.ImageMark1[0] == null)
                                {
                                    b1.IsEnabled = false;
                                }
                                else
                                {
                                    b1.IsEnabled = Enable;
                                }
                                Button b2 = btn.Last();
                                b2.Visibility = Visibility.Visible;
                                b2.Content = Lang.T("右") + ((2 * i) + 2).ToString();
                                if (global.rightParameter.ImageMark1[0] == null)
                                {
                                    b2.IsEnabled = false;
                                }
                                else
                                {
                                    b2.IsEnabled = Enable;
                                }
                                RowDefinition rowDef = myGrid.RowDefinitions[i];
                                rowDef.Height = new GridLength(1, GridUnitType.Star);
                            }

                            for (int i = CT; i < 16; i++)
                            {
                                var tb = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<TextBlock>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                var btn = myGrid.Children
                                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                                .OfType<Button>() // and select only Rectangles 
                                .Where(c => Grid.GetRow(c) == i);
                                TextBlock t = tb.First();
                                t.Visibility = Visibility.Hidden;
                                Button b1 = btn.First();
                                b1.Visibility = Visibility.Hidden;
                                b1.Content = Lang.T("右") + ((2 * i) + 1).ToString();
                                b1.IsEnabled = !Enable;
                                Button b2 = btn.Last();
                                b2.Visibility = Visibility.Hidden;
                                b2.Content = Lang.T("右") + ((2 * i) + 2).ToString();
                                b2.IsEnabled = !Enable;
                                RowDefinition rowDef = myGrid.RowDefinitions[i];
                                rowDef.Height = new GridLength(0, GridUnitType.Star);

                                if (global.rightParameter.ImageMark1[MSINDEX] is null)
                                {
                                    Btn_Fixtaking.IsEnabled = false;
                                    Btn_All.IsEnabled = false;
                                    Btn_LeftTarget1.IsEnabled = false;
                                    Btn_Alter.IsEnabled = false;
                                    Cb_MarkGroupSelect.IsEnabled = false;
                                    Btn_MuchMarkMake.IsEnabled = false;
                                }
                            }
                            //}));
                        }

                    }
                    if (!Enable)
                    {
                        //this.Dispatcher.BeginInvoke(new Action(() =>
                        //{
                        Bt_FixedPointSet.IsEnabled = Enable;
                        Tb_Similarity_LostFocus(null, null);
                        Btn_Fixtaking.IsEnabled = Enable;
                        Btn_All.IsEnabled = Enable;
                        Btn_LeftTarget1.IsEnabled = Enable;
                        Btn_Left1.IsEnabled = Enable;
                        Btn_Left2.IsEnabled = Enable;
                        Cb_MuchMark.IsEnabled = Enable;
                        Btn_Alter.IsEnabled = Enable;
                        Cb_MarkGroupSelect.IsEnabled = Enable;
                                SingleMarkUIEnabled();
                        Btn_MuchMarkMake.IsEnabled = Enable;
                        Tb_Similarity.IsEnabled = Enable;
                        Tb_Similarity1.IsEnabled = Enable;
                        Btn_FoolProof_Move.IsEnabled = Enable;
                        Btn_FoolProof_Test.IsEnabled = Enable;
                        //Btn_Left1.Content = "";
                        //Btn_Left2.Content = "";
                        Btn_LeftTarget1.Content = "";
                        Tb_Similarity.Text = global.CurrPlat.PlatName == 1 ? global.leftParameter.MinScore.ToString() : (global.CurrPlat.PlatName == 2) ? global.rightParameter.MinScore.ToString() : "85";
                        Tb_Similarity1.Text = global.CurrPlat.PlatName == 1 ? global.leftParameter.FoolMinScore.ToString() : (global.CurrPlat.PlatName == 2) ? global.rightParameter.MinScore.ToString() : "85";
                        if (global.rightParameter.Workpiece == 0)
                            global.rightParameter.Workpiece = 1;
                        int CT = global.rightParameter.Workpiece;

                        myGrid.Height = 600 * CT / 16;
                        if (myGrid.Height < 600 * 5 / 16)
                            myGrid.Height = 600 * 5 / 16;
                        for (int i = 0; i < CT; i++)
                        {
                            var tb = myGrid.Children
                            .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                            .OfType<TextBlock>() // and select only Rectangles 
                            .Where(c => Grid.GetRow(c) == i);
                            var btn = myGrid.Children
                            .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                            .OfType<Button>() // and select only Rectangles 
                            .Where(c => Grid.GetRow(c) == i);
                            TextBlock t = tb.First();
                            t.Visibility = Visibility.Visible;
                            Button b1 = btn.First();
                            b1.Visibility = Visibility.Visible;
                            b1.Content = name + ((2 * i) + 1).ToString();
                            b1.IsEnabled = Enable;
                            Button b2 = btn.Last();
                            b2.Visibility = Visibility.Visible;
                            b2.Content = name + ((2 * i) + 2).ToString();
                            b2.IsEnabled = Enable;
                            RowDefinition rowDef = myGrid.RowDefinitions[i];
                            rowDef.Height = new GridLength(1, GridUnitType.Star);
                        }

                        for (int i = CT; i < 16; i++)
                        {
                            var tb = myGrid.Children
                            .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                            .OfType<TextBlock>() // and select only Rectangles 
                            .Where(c => Grid.GetRow(c) == i);
                            var btn = myGrid.Children
                            .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                            .OfType<Button>() // and select only Rectangles 
                            .Where(c => Grid.GetRow(c) == i);
                            TextBlock t = tb.First();
                            t.Visibility = Visibility.Hidden;
                            Button b1 = btn.First();
                            b1.Visibility = Visibility.Hidden;
                            b1.Content = name + ((2 * i) + 1).ToString();
                            b1.IsEnabled = Enable;
                            Button b2 = btn.Last();
                            b2.Visibility = Visibility.Hidden;
                            b2.Content = name + ((2 * i) + 2).ToString();
                            b2.IsEnabled = Enable;
                            RowDefinition rowDef = myGrid.RowDefinitions[i];
                            rowDef.Height = new GridLength(0, GridUnitType.Star);
                        }
                        //}));
                    }
                }
                catch (Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                }
            }));
        }

        /// <summary>
        /// 退出按钮
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {    //退出按钮
            if (Run) return;
            //退出按钮            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Visible;
            int value = 0;
            double value1 = 0.0;
            MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
            {

                MainWindow.cameraPage.ShowEdgeLine(new PointF(0, 0), new PointF(0, 0), false);
                MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);

            }));

            if (isAllFixtakingHander)
            {
                MessageBox.Show(Lang.T("定点修正中...不允许关闭!"));
                return;
            }
            if (global.CurrPlat == null)
            {
                STOP = true;
                pTRun = false;
                MarkRun = false;
                Shot = false;
                MainWindow.mainWindow.ShowMainMenu();
                return;
            }

            STOP = true;
            pTRun = false;
            //pLRun = false;
            MarkRun = false;
            Shot = false;
            global.cameraOne.UserSetSave();

            global.leftParameter.BtSt = -1;
            global.leftParameter.KeySt = -1;
            global.leftParameter.BaseMarkPoint1St = false;
            global.leftParameter.BaseMarkPoint2St = false;
            global.rightParameter.BtSt = -1;
            global.rightParameter.KeySt = -1;
            global.rightParameter.BaseMarkPoint1St = false;
            global.rightParameter.BaseMarkPoint2St = false;
            MainWindow.cameraPage.CameraPopup.IsOpen = false;
            try
            {

                //if (!CompareObj(lParamOrg, global.leftParameter) ||
                //    (global.RPlat != null  && !CompareObj(rParamOrg, global.rightParameter)))
                //{
                if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(Tb_Similarity.Text))
                            {
                                if (int.TryParse(Tb_Similarity.Text, out value))
                                {
                                    global.leftParameter.MinScore = value;
                                }
                                else
                                {
                                    global.leftParameter.MinScore = 80;
                                } }
                            if (!string.IsNullOrEmpty(Tb_Similarity1.Text))
                            {
                                if (int.TryParse(Tb_Similarity1.Text, out value))
                                {
                                    global.leftParameter.FoolMinScore = value;
                                }
                                else
                                {
                                    global.leftParameter.FoolMinScore = 80;
                                } }
                            global.leftParameter.MuchMark = (bool)Cb_MuchMark.IsChecked;


                            global.cameraOne.UserSetSave();


                            //mark类型
                        
                            //global.leftParameter.markType = (Seprays.Model.MarkSearchType)Enum.Parse(typeof(Seprays.Model.MarkSearchType), Com_MarkType.SelectedItem.ToString(), false);
                            global.leftParameter.markType = Common.Common.GetAndWriteParamChangeLog(Com_MarkType, "MarkType", global.leftParameter.markType);
                            //限定区域
                            if (int.TryParse(TB_RestrictedArea.Text, out value))
                            {
                                global.leftParameter.RestrictedArea = value;
                            }
                            else
                            {
                                global.leftParameter.RestrictedArea = 200;
                            }
                            //自动阈值
                            global.leftParameter.AutomaticThreshold = Convert.ToBoolean(TB_AutomaticThreshold.IsChecked);
                            //边缘阈值
                            if (double.TryParse(TB_EdgeThreshold.Text, out value1))
                            {
                                global.leftParameter.EdgeThreshold = value1;
                            }
                            else
                            {
                                global.leftParameter.EdgeThreshold = 200;
                            }
                            //模板滤波
                            if (int.TryParse(TB_TemplateFiltering.Text, out value))
                            {
                                global.leftParameter.TemplateFiltering = value;
                            }
                            else
                            {
                                global.leftParameter.TemplateFiltering = 0;
                            }
                            //匹配滤波
                            if (int.TryParse(TB_MatchedFilter.Text, out value))
                            {
                                global.leftParameter.MatchedFilter = value;
                            }
                            else
                            {
                                global.leftParameter.MatchedFilter = 0;
                            }
                            //匹配个数
                            if (int.TryParse(TB_Number.Text, out value))
                            {
                                global.leftParameter.Number = value;
                            }
                            else
                            {
                                global.leftParameter.Number = 1;
                            }


                        }
                        catch (Exception ex)
                        {
                            Common.Common.WriteMessage(false, ThisFile, "Button_Click", (int)SystemErr.Err_Camera_Save_Failed, Lang.T("操作:") + Lang.T("UserSetSave左台版保存相机参数失败") + ex);

                        }
                        if (!Directory.Exists(global.systemParameter.LeftProjPath))
                        {
                            Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                        }
                        Common.Common.SaveProductData(true);
                    }

                    if (global.CurrPlat.PlatName == 2 && global.RPlat != null)
                    {
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            global.cameraTwo.UserSetSave();
                        }
                        else
                        {
                            global.cameraOne.UserSetSave();
                        }

                        if (!string.IsNullOrEmpty(Tb_Similarity.Text))
                        {
                            if (int.TryParse(Tb_Similarity.Text, out value))
                            {
                                global.leftParameter.MinScore = value;
                            }
                            else
                            {
                                global.leftParameter.MinScore = 80;
                            } }
                        if (!string.IsNullOrEmpty(Tb_Similarity1.Text))
                        {
                            if (int.TryParse(Tb_Similarity1.Text, out value))
                            {
                                global.leftParameter.FoolMinScore = value;
                            }
                            else
                            {
                                global.leftParameter.FoolMinScore = 80;
                            } }
                        global.rightParameter.MuchMark = (bool)Cb_MuchMark.IsChecked;


                        //mark类型
                        //  global.rightParameter.markType = (Seprays.Model.MarkSearchType)Enum.Parse(typeof(Seprays.Model.MarkSearchType), Com_MarkType.SelectedItem.ToString(), false);
                        global.rightParameter.markType = Common.Common.GetAndWriteParamChangeLog(Com_MarkType, "MarkTyp", global.rightParameter.markType);
                        //限定区域
                        if (int.TryParse(TB_RestrictedArea.Text, out value))
                        {
                            global.leftParameter.RestrictedArea = value;
                        }
                        else
                        {
                            global.leftParameter.RestrictedArea = 200;
                        }                        //自动阈值
                        global.rightParameter.AutomaticThreshold = Convert.ToBoolean(TB_AutomaticThreshold.IsChecked);
                        //边缘阈值
                        if (double.TryParse(TB_EdgeThreshold.Text, out value1))
                        {
                            global.leftParameter.EdgeThreshold = value1;
                        }
                        else
                        {
                            global.leftParameter.EdgeThreshold = 200;
                        }
                        //模板滤波
                        if (int.TryParse(TB_TemplateFiltering.Text, out value))
                        {
                            global.leftParameter.TemplateFiltering = value;
                        }
                        else
                        {
                            global.leftParameter.TemplateFiltering = 0;
                        }                        //匹配滤波
                        if (int.TryParse(TB_MatchedFilter.Text, out value))
                        {
                            global.leftParameter.MatchedFilter = value;
                        }
                        else
                        {
                            global.leftParameter.MatchedFilter = 0;
                        }
                        //匹配个数
                        if (int.TryParse(TB_Number.Text, out value))
                        {
                            global.leftParameter.Number = value;
                        }
                        else
                        {
                            global.leftParameter.Number = 1;
                        }


                        if (!Directory.Exists(global.systemParameter.RightProjPath))
                        {
                            Directory.CreateDirectory(global.systemParameter.RightProjPath);
                        }
                        Common.Common.SaveProductData(false);
                    }

                    RefreshDataGridFun();



                }
                else
                {
                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    if (global.RPlat != null)
                    {
                        BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                        global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                    }
                }
                //}
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }

         

            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;

            global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
            Common.Common.MoveRToSafe(ref MoErr);
            MainWindow.mainWindow.ShowMainMenu();
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                MainWindow.mainWindow.sidePanel.Visibility = Visibility.Visible;
                MainWindow.cameraPage.canvas.IsEnabled = true;
            }));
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
        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            STOP = true;
            MarkRun = false;
            if (global.LPlat != null)
            {
                global.LPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            if (global.RPlat != null)
            {
                global.RPlat.RecvEvent -= CurrPlat_RecvEvent;
            }
            global.CameraCanvasClick = false;
            Common.Common.WriteMessage(true, ThisFile, "Page_Unloaded", (int)SystemErr.Err_None, Lang.T("对位界面退出完成"));
            Common.PublicModelMethod.FlushMemory();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // 设定相机亮度
            //bool ret = false;
            Common.Common.WriteMessage(true, ThisFile, "Page_Loaded", (int)SystemErr.Err_None, Lang.T("对位界面加载完成"));
            global.Machine.SetMachineState(MachineState.OPERATE);

            global.currentPage = CurrentPage.ParaPositionPage;
            Rb_1Plate.Visibility = Visibility.Hidden;
            Rb_2Plate.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.canvas.IsEnabled = false;
            MainWindow.mainWindow.sidePanel.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Btn_CameraFocalDistance.Visibility = Visibility.Visible;
            MainWindow.cameraPage.Cb_EnableCursor.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.Cb_MillingCutterMarkLine.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;

            if (global.curUserAccount.UserName != "Developer")
            {
                MainWindow.cameraPage.Btn_Grage.Visibility = Visibility.Hidden;
            }
            global.cutterType = CutterType.Milling;
            BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
            global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
            if (global.leftParameter == null)
                global.leftParameter = new LRParam();
            if (lParamOrg == null)
            {
                lParamOrg = global.leftParameter;
            }
            if (global.RPlat != null)
            {
                BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                if (global.rightParameter == null)
                    global.rightParameter = new LRParam();
                if (rParamOrg == null)
                {
                    rParamOrg = global.rightParameter;
                }
            }

            global.cameraOne.ExposureTime = global.leftParameter.LightFunction3;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.cameraTwo.ExposureTime = global.rightParameter.LightFunction3;
            }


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
                //自动对位
                global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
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
                    EnabledUI(global.RPlat.PlatName, true);
                    MainWindow.cameraPage.canvas.IsEnabled = true;

                    global.RPlat.CurrPlatPos = PlatPos.Workpos;
                    global.CurrCut = global.RCut;
                    MainWindow.cameraPage.CameraChange(2);
                    //自动对位
                    global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                }
            }
            SetCameraCont();
            MainWindow.cameraPage.rect2.Visibility = Visibility.Hidden;
            MainWindow.cameraPage.ellipse.Visibility = Visibility.Hidden;
            if (global.systemParameter.FoolProof)
            {
                Btn_FoolProof.Visibility = Visibility.Visible;
                Btn_FoolProof_Move.Visibility = Visibility.Visible;
                Btn_FoolProof_Test.Visibility = Visibility.Visible;
                FoolSocre.Visibility = Visibility.Visible;
            }
            else
            {
                Btn_FoolProof.Visibility = Visibility.Hidden;
                Btn_FoolProof_Move.Visibility = Visibility.Hidden;
                Btn_FoolProof_Test.Visibility = Visibility.Hidden;
                FoolSocre.Visibility = Visibility.Hidden;
            }
            ResolutionX = global.systemParameter.ResolutionX;
            ResolutionY = global.systemParameter.ResolutionY;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter && global.CurrPlat.PlatName == 2)
            {
                ResolutionX = global.systemParameter.ResolutionX2;
                ResolutionY = global.systemParameter.ResolutionY2;
            }

            if (global.leftParameter.RestrictedArea == 0)
            {
                global.leftParameter.markType = Seprays.Model.MarkSearchType.Template_Circle;
                global.leftParameter.RestrictedArea = 200;
                global.leftParameter.MatchedFilter = 2;
                global.leftParameter.TemplateFiltering = 5;
                global.leftParameter.AutomaticThreshold = true;
                global.leftParameter.EdgeThreshold = 30;
                global.leftParameter.Number = 1;
                Common.Common.SaveProductData(true);
            }
            if (global.rightParameter != null && global.rightParameter.RestrictedArea == 0)
            {
                global.rightParameter.markType = Seprays.Model.MarkSearchType.Template_Circle;
                global.rightParameter.RestrictedArea = 200;
                global.rightParameter.MatchedFilter = 2;
                global.rightParameter.TemplateFiltering = 5;
                global.rightParameter.AutomaticThreshold = true;
                global.rightParameter.EdgeThreshold = 30;
                global.rightParameter.Number = 1;
                Common.Common.SaveProductData(false);
            }
            SingleMarkUIEnabled();
            VisualParametersLoaded(global.CurrPlat.PlatName);
        }
        private void VisualParametersLoaded(int platIndex)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                if (global.curUserAccount.UserName == "Developer" ||
                  global.curUserAccount.Grade == "最高权限")
                {
                    //算法类型
                    Lb_AlgorithmType.Visibility = Visibility.Visible;
                    Com_AlgorithmType.Visibility = Visibility.Visible;
                    //模板滤波
                    Lb_TemplateFiltering.Visibility = Visibility.Visible;
                    TB_TemplateFiltering.Visibility = Visibility.Visible;
                    //匹配滤波
                    Lb_MatchedFilter.Visibility = Visibility.Visible;
                    TB_MatchedFilter.Visibility = Visibility.Visible;
                    //匹配个数
                    Lb_Number.Visibility = Visibility.Visible;
                    TB_Number.Visibility = Visibility.Visible;
                }
                else
                {
                    Lb_AlgorithmType.Visibility = Visibility.Hidden;
                    Com_AlgorithmType.Visibility = Visibility.Hidden;
                    Lb_TemplateFiltering.Visibility = Visibility.Hidden;
                    TB_TemplateFiltering.Visibility = Visibility.Hidden;
                    Lb_MatchedFilter.Visibility = Visibility.Hidden;
                    TB_MatchedFilter.Visibility = Visibility.Hidden;
                    Lb_Number.Visibility = Visibility.Hidden;
                    TB_Number.Visibility = Visibility.Hidden;
                }
                //左档案
                if (platIndex == 1)
                {
                    //有档案
                    //视觉库;
                    Com_AlgorithmType.SelectedValue = global.Management.visionType;
                    //mark点类型
                    Com_MarkType.SelectedIndex = (int)global.leftParameter.markType;
                    //限定区域
                    TB_RestrictedArea.Text = global.leftParameter.RestrictedArea.ToString();
                    //自动阈值
                    TB_AutomaticThreshold.IsChecked = global.leftParameter.AutomaticThreshold;
                    //边缘阈值
                    TB_EdgeThreshold.Text = global.leftParameter.EdgeThreshold.ToString();
                    //模板滤波
                    TB_TemplateFiltering.Text = global.leftParameter.TemplateFiltering.ToString();
                    //匹配滤波
                    TB_MatchedFilter.Text = global.leftParameter.MatchedFilter.ToString();
                    //匹配个数
                    TB_Number.Text = global.leftParameter.Number.ToString();

                }
                else if (platIndex == 2)
                {
                    //视觉库
                    Com_AlgorithmType.SelectedValue = global.Management.visionType;
                    //mark点类型
                    Com_MarkType.SelectedIndex = (int)global.rightParameter.markType;
                    //限定区域
                    TB_RestrictedArea.Text = global.rightParameter.RestrictedArea.ToString();
                    //自动阈值
                    TB_AutomaticThreshold.IsChecked = global.rightParameter.AutomaticThreshold;
                    //边缘阈值
                    TB_EdgeThreshold.Text = global.rightParameter.EdgeThreshold.ToString();
                    //模板滤波
                    TB_TemplateFiltering.Text = global.rightParameter.TemplateFiltering.ToString();
                    //匹配滤波
                    TB_MatchedFilter.Text = global.rightParameter.MatchedFilter.ToString();
                    //匹配个数
                    TB_Number.Text = global.rightParameter.Number.ToString();
                }

                if (Com_MarkType.SelectedIndex == 0)
                {
                    Lb_Edge_Offset.Visibility = Visibility.Visible;
                    TB_Edge_Offset.Visibility = Visibility.Visible;
                    lb_Unit.Visibility = Visibility.Visible;
                    Btn_PosOnBoardPar.Visibility = Visibility.Visible;
                }
                else
                {
                    Lb_Edge_Offset.Visibility = Visibility.Hidden;
                    TB_Edge_Offset.Visibility = Visibility.Hidden;
                    lb_Unit.Visibility = Visibility.Hidden;
                    Btn_PosOnBoardPar.Visibility = Visibility.Hidden;
                }
            });

        }
        private void SingleMarkUIEnabled()
        {
            if (global.leftParameter.Workpiece == 1)
            {
                Btn_Alter.IsEnabled = false;
                Tb_MarkGroupSelect.Visibility = Visibility.Hidden;
                Cb_MarkGroupSelect.Visibility = Visibility.Hidden;
            }
        }


        private void SaveParam(int platName)
        {
            int value = 0; double value1 = 0.0;
            if (MessageBox.Show(Lang.T("是否保存程序"), Lang.T("提示"), MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                if (platName == global.LPlat.PlatName)
                {
                    try
                    {
                        global.leftParameter.MinScore = Convert.ToInt32(Tb_Similarity.Text);
                        global.leftParameter.FoolMinScore = Convert.ToInt32(Tb_Similarity1.Text);
                        global.leftParameter.MuchMark = (bool)Cb_MuchMark.IsChecked;


                        global.cameraOne.UserSetSave();


                        //mark类型
                        //  global.leftParameter.markType = (Seprays.Model.MarkSearchType)Enum.Parse(typeof(Seprays.Model.MarkSearchType), Com_MarkType.SelectedItem.ToString(), false);
                        global.leftParameter.markType = Common.Common.GetAndWriteParamChangeLog(Com_MarkType, "MarkType", global.leftParameter.markType);
                        //限定区域
                        if (int.TryParse(TB_RestrictedArea.Text, out value))
                        {
                            global.leftParameter.RestrictedArea = value;
                        }
                        else
                        {
                            global.leftParameter.RestrictedArea = 200;
                        }                        //自动阈值
                        global.leftParameter.AutomaticThreshold = Convert.ToBoolean(TB_AutomaticThreshold.IsChecked);
                        //边缘阈值
                        if (double.TryParse(TB_EdgeThreshold.Text, out value1))
                        {
                            global.leftParameter.EdgeThreshold = value1;
                        }
                        else
                        {
                            global.leftParameter.EdgeThreshold = 200;
                        }
                        //模板滤波
                        if (int.TryParse(TB_TemplateFiltering.Text, out value))
                        {
                            global.leftParameter.TemplateFiltering = value;
                        }
                        else
                        {
                            global.leftParameter.TemplateFiltering = 0;
                        }
                        //匹配滤波
                        if (int.TryParse(TB_MatchedFilter.Text, out value))
                        {
                            global.leftParameter.MatchedFilter = value;
                        }
                        else
                        {
                            global.leftParameter.MatchedFilter = 0;
                        }
                        //匹配个数
                        if (int.TryParse(TB_Number.Text, out value))
                        {
                            global.leftParameter.Number = value;
                        }
                        else
                        {
                            global.leftParameter.Number = 1;
                        }

                    }
                    catch (Exception ex)
                    {
                        Common.Common.WriteMessage(false, ThisFile, "Button_Click", (int)SystemErr.Err_Camera_Save_Failed, Lang.T("操作:") + Lang.T("UserSetSave左台版保存相机参数失败") + ex);

                    }
                    if (!Directory.Exists(global.systemParameter.LeftProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.LeftProjPath);
                    }
                    Common.Common.SaveProductData(true);
                }

                if (global.RPlat != null && platName == global.RPlat.PlatName)
                {
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        global.cameraTwo.UserSetSave();
                    }
                    else
                    {
                        global.cameraOne.UserSetSave();
                    }

                    global.rightParameter.MinScore = Convert.ToInt32(Tb_Similarity.Text);
                    global.rightParameter.FoolMinScore = Convert.ToInt32(Tb_Similarity1.Text);
                    global.rightParameter.MuchMark = (bool)Cb_MuchMark.IsChecked;


                    //mark类型
                    global.rightParameter.markType = Common.Common.GetAndWriteParamChangeLog(Com_MarkType, "MarkTyp", global.rightParameter.markType);
                    //  global.rightParameter.markType = (Seprays.Model.MarkSearchType)Enum.Parse(typeof(Seprays.Model.MarkSearchType), Com_MarkType.SelectedItem.ToString(), false);
                    //限定区域
                    if (int.TryParse(TB_RestrictedArea.Text, out value))
                    {
                        global.rightParameter.RestrictedArea = value;
                    }
                    else
                    {
                        global.rightParameter.RestrictedArea = 200;
                    }                    //自动阈值
                    global.rightParameter.AutomaticThreshold = Convert.ToBoolean(TB_AutomaticThreshold.IsChecked);
                    //边缘阈值
                    if (double.TryParse(TB_EdgeThreshold.Text, out value1))
                    {
                        global.rightParameter.EdgeThreshold = value1;
                    }
                    else
                    {
                        global.rightParameter.EdgeThreshold = 200;
                    }
                    //模板滤波
                    if (int.TryParse(TB_TemplateFiltering.Text, out value))
                    {
                        global.rightParameter.TemplateFiltering = value;
                    }
                    else
                    {
                        global.rightParameter.TemplateFiltering = 0;
                    }
                    //匹配滤波
                    if (int.TryParse(TB_MatchedFilter.Text, out value))
                    {
                        global.rightParameter.MatchedFilter = value;
                    }
                    else
                    {
                        global.rightParameter.MatchedFilter = 0;
                    }
                    //匹配个数
                    if (int.TryParse(TB_Number.Text, out value))
                    {
                        global.rightParameter.Number = value;
                    }
                    else
                    {
                        global.rightParameter.Number = 1;
                    }



                    if (!Directory.Exists(global.systemParameter.RightProjPath))
                    {
                        Directory.CreateDirectory(global.systemParameter.RightProjPath);
                    }
                    Common.Common.SaveProductData(false);
                }
            }
            else
            {
                if (platName == global.LPlat.PlatName)
                {
                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                    global.leftParameter = BinaryFormatterClass.Deserialize() as LRParam;
                }
                else if (global.RPlat != null && platName == global.RPlat.PlatName)
                {
                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                    global.rightParameter = BinaryFormatterClass.Deserialize() as LRParam;
                }
            }
        }
        private void SetCameraCont()
        {
            MainWindow.cameraPage.lineV.Visibility = System.Windows.Visibility.Visible;
            MainWindow.cameraPage.lineH.Visibility = System.Windows.Visibility.Visible;
            //MainWindow.cameraPage.lineD.Visibility = System.Windows.Visibility.Visible;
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
        }

        private object _obj = new object();
        private void CurrPlat_RecvEvent(string sType, int flag)
        {
            bool ret = true;
            int err = 0;
            if (InitCompleted) return;
            if (Run) return;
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
                        ResolutionX = global.systemParameter.ResolutionX;
                        ResolutionY = global.systemParameter.ResolutionY;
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
                                    MainWindow.cameraPage.SetCursor(0);
                                }));
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret= global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                VisualParametersLoaded(global.LPlat.PlatName);
                                EnabledUI(global.LPlat.PlatName, true);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.canvas.IsEnabled = true;
                                    VisualParametersLoaded(global.LPlat.PlatName);
                                }));
                            }
                            break;
                        case "PlatDoubleClick":
                            if (global.LPlat.CurrPlatPos == PlatPos.Workpos)
                            {
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    EnabledUI(global.LPlat.PlatName, false);
                                    SaveParam(global.LPlat.PlatName);
                                });
                                ret = global.CurrCut.MoveToCameraFocalDistance(false, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret= global.CurrCut.MoveToSafePos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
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
                        ResolutionX = global.systemParameter.ResolutionX;
                        ResolutionY = global.systemParameter.ResolutionY;
                        ResolutionX = global.systemParameter.ResolutionX2;
                        ResolutionY = global.systemParameter.ResolutionY2;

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
                                    MainWindow.cameraPage.SetCursor(0);
                                }));
                                ret = global.CurrCut.MoveInWorkPos(ref err);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                ret= global.CurrCut.MoveToCameraFocalDistance(true, false, ref MoErr);
                                if (!ret)
                                {
                                    goto ERR;
                                }
                                VisualParametersLoaded(global.RPlat.PlatName);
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
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    EnabledUI(global.RPlat.PlatName, false);
                                    SaveParam(global.RPlat.PlatName);
                                });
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
                Enum e = EnumTool.GetEnumByValue(typeof(SystemErr), err.ToString());
                if (string.IsNullOrEmpty(msg))
                    msg = EnumTool.GetEnumDescription(e);
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
        }

        /// <summary>
        /// 创建MARK点样式 这里的基础mark点样式待完善 目前是halcon  
        /// </summary>
        /// <param name="ob"></param>
        private void ThreadFun(object ob)
        {
            int err = 0;
            ThreadParam threadParam = ob as ThreadParam;
            PointF BaseMarkPoint;
            double Score;
            Bitmap ho_ImageMark = null;
            FindResult result = null;
            try
            {
                HObject hImage;
                HOperatorSet.GenEmptyObj(out hImage);
                ////设定标靶 设定MARK点
                //global.vision.DealShapeModel(threadParam.ho_Image, threadParam.rectangleView, threadParam.rectangle, out BaseMarkPoint, out Score, out ho_ImageMark);
                //新的检测方式
                MarkParameter parameter = new MarkParameter();
                parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
                parameter.ImgRect = threadParam.rectangleView;
                parameter.Rectangle = threadParam.rectangle;
                parameter.Template = 5;
                result = new FindResult();
                //20260525
                PositionOnBoardResult rest = new PositionOnBoardResult();
                PositionOnBoard positionOnBoard = new PositionOnBoard();
                PositionOnBoardPar par = new PositionOnBoardPar();
                //20260815
                MarkLocateJob markLocateJob = new MarkLocateJob();
                MarkLocateResult MarkLocrst = new MarkLocateResult();
                MarkLocatorSdk markLocatorSdk = new MarkLocatorSdk();


                bool bFinfBoard = false;
                bool bTemplateMask = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    bFinfBoard = ((int)global.leftParameter.markType == (int)Seprays.Vision.MarkSearchType.FinfBoard);
                    bTemplateMask = ((int)global.leftParameter.markType == (int)Seprays.Vision.MarkSearchType.Template_Mask);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    bFinfBoard = ((int)global.rightParameter.markType == (int)Seprays.Vision.MarkSearchType.FinfBoard/*) || ((int)global.rightParameter.markType == (int)Seprays.Vision.MarkSearchType.FinfBoard*/);
                    bTemplateMask = ((int)global.rightParameter.markType == (int)Seprays.Vision.MarkSearchType.Template_Mask);
                }
                else bFinfBoard = false;
                if (bFinfBoard)
                {

                    // rest =positionOnBoard.RunInspection(parameter.Image, par);
                    rest = positionOnBoard.OpenSetupDialog(parameter.Image, ref par);
                    BaseMarkPoint = rest.LineCross;
                    System.Drawing.RectangleF cropArea = new System.Drawing.RectangleF(parameter.Rectangle.X, parameter.Rectangle.Y, parameter.Rectangle.Width, parameter.Rectangle.Height);
                    ho_ImageMark = (Bitmap)threadParam.ho_Image.Clone(cropArea, parameter.Image.PixelFormat);
                    if (rest.Success)
                    {
                        Score = 100;
                        //    double xof = global.CameraView_Width / (float)MainWindow.cameraPage.Width; double yof = global.CameraView_Height / (float)MainWindow.cameraPage.canvas.Height;
                        MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MainWindow.cameraPage.ShowMarkDoubleLine(rest.LineA, rest.LineB, true);
                        }));
                    }
                    else Score = 0;

                }
                else if(bTemplateMask)
                {
                    markLocateJob = markLocatorSdk.OpenSetupDialog(parameter.Image, markLocateJob);
                    if (markLocateJob != null)
                    {
                        MarkLocrst = markLocatorSdk.RunInspection(parameter.Image, markLocateJob, false);
                    }

                    Score = MarkLocrst.Score; BaseMarkPoint = MarkLocrst.ModelPoint; MainWindow.mainWindow.MainScore(Score);
                    RectangleF tempRect = markLocateJob.TemplateRoi;
                    System.Drawing.RectangleF cropArea = new System.Drawing.RectangleF(tempRect.X, tempRect.Y, tempRect.Width, tempRect.Height);
                    ho_ImageMark = (Bitmap)threadParam.ho_Image.Clone(cropArea, parameter.Image.PixelFormat);

                }
                else
                {
                    global.vision.DealShapeModel(parameter, ref result);
                    Score = result.Score;
                    ho_ImageMark = (Bitmap)result.ImageMark.Clone();
                    BaseMarkPoint = result.ModelPoint;
                    MainWindow.mainWindow.MainScore(Score);
                }

                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.systemParameter.BaskMarkStyle1)
                    {
                        if (File.Exists(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm"))
                        {
                            HTuple model_0;
                            HOperatorSet.ReadShapeModel(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm", out model_0);
                            Common.Common.Bitmap24ToHobject(ho_ImageMark, out hImage);
                            HImage imageGray = (new HImage(hImage)).Rgb1ToGray();
                            //image.FindShapeModel(model_0, -0.39, 0.79, 0.6, 1, 0, "least_squares", 0, 0.9, out RowCheck, out ColumnCheck, out AngleCheck, out Score);
                            HOperatorSet.FindShapeModels(imageGray, model_0, -0.39, 0.79, 0.6, 1, 0, "least_squares", 0, 0.9, out HTuple RowCheck, out HTuple ColumnCheck, out HTuple AngleCheck, out HTuple BaseScore, out HTuple ModelInx);
                            BaseScore = BaseScore * 100;
                            if (BaseScore < global.systemParameter.BaskMarkStyleScore1)
                            {
                                Result = false;
                                var timerT1 = new System.Timers.Timer(500);
                                timerT1.AutoReset = false;
                                timerT1.Elapsed += OnTimedEvent;
                                timerT1.Start();
                                return;
                            }
                        }
                        else
                        {
                            // 错误码待定
                            Common.Common.WriteMessage(false, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("-->基础样式模板文件不存在"));
                            return;
                        }
                    }

                    MainWindow.mainWindow.MainScore(Score);
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (!string.IsNullOrEmpty(Tb_Similarity.Text) && Score * 100 > Convert.ToDouble(Tb_Similarity.Text))
                        {
                            if (!global.leftParameter.BaseMarkPoint1St && !global.leftParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.leftParameter.BaseMarkPoint1St = true;
                                global.leftParameter.CurMarkPoint1 = BaseMarkPoint;
                                global.leftParameter.Score1 = Score;
                                global.leftParameter.ImageMark1[MSINDEX] = (Bitmap)ho_ImageMark.Clone();
                                if (global.leftParameter.postitionBoardMark1 == null) global.leftParameter.postitionBoardMark1 = new PositionOnBoardPar[16];
                                global.leftParameter.postitionBoardMark1[MSINDEX] = par;
                                if (global.leftParameter.VisionMarkJobMark1 == null) global.leftParameter.VisionMarkJobMark1 = new MarkLocateJob[16];
                                global.leftParameter.VisionMarkJobMark1[MSINDEX] = markLocateJob;
                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);


                                global.leftParameter.CurMarkPoint1.X = curpos + (global.leftParameter.CurMarkPoint1.X - global.CameraView_Width / 2) * ResolutionX;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                global.leftParameter.CurMarkPoint1.Y = curpos + (global.leftParameter.CurMarkPoint1.Y - global.CameraView_Height / 2) * ResolutionY;

                                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->左平台-->信息：Mark1设置成功 X:") + global.leftParameter.CurMarkPoint1.X.ToString("f3") + " Y:" + global.leftParameter.CurMarkPoint1.Y.ToString("f3"));
                            }
                            else if (global.leftParameter.BaseMarkPoint1St && !global.leftParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.leftParameter.BaseMarkPoint2St = true;
                                global.leftParameter.CurMarkPoint2 = BaseMarkPoint;
                                global.leftParameter.Score2 = Score;
                                if (global.leftParameter.postitionBoardMark2 == null) global.leftParameter.postitionBoardMark2 = new PositionOnBoardPar[16];
                                global.leftParameter.ImageMark2[MSINDEX] = (Bitmap)ho_ImageMark.Clone();
                                global.leftParameter.postitionBoardMark2[MSINDEX] = par;
                                if (global.leftParameter.VisionMarkJobMark2 == null) global.leftParameter.VisionMarkJobMark2 = new MarkLocateJob[16];
                                global.leftParameter.VisionMarkJobMark2[MSINDEX] = markLocateJob;
                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.leftParameter.BaseMarkPoint2[0].X = curpos - (global.leftParameter.BaseMarkPoint2[0].X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                                global.leftParameter.CurMarkPoint2.X = curpos + (global.leftParameter.CurMarkPoint2.X - global.CameraView_Width / 2) * ResolutionX;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.leftParameter.BaseMarkPoint2[0].Y = curpos + (global.leftParameter.BaseMarkPoint2[0].Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                                global.leftParameter.CurMarkPoint2.Y = curpos + (global.leftParameter.CurMarkPoint2.Y - global.CameraView_Height / 2) * ResolutionY;
                                ds.Clear();
                                DataTable dataTable = new DataTable();
                                dataTable = global.leftParameter.dt.Clone();
                                for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                {
                                    dataTable = new DataTable();
                                    dataTable = global.leftParameter.dt.Clone();
                                    ds.Add(dataTable);
                                }
                                dataTable = new DataTable();
                                dataTable = global.leftParameter.dt.Clone();
                                int MI = 1;
                                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                                    {
                                        case 7:
                                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                                            {
                                                ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                MI++;
                                            }
                                            dataTable = new DataTable();
                                            dataTable = global.leftParameter.dt.Clone();
                                            break;
                                        default:
                                            dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                                            break;
                                    }
                                }
                                ds[MI - 1] = dataTable.Copy();
                                for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                {
                                    PointF pointF0 = new PointF();
                                    PointF pointF1 = new PointF();
                                    PointF pointF2 = new PointF();
                                    PointF curPointF0 = new PointF();
                                    PointF curPointF1 = new PointF();
                                    PointF curPointF2 = new PointF();
                                    switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 32:
                                        case 63:
                                        case 62:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        //case 32:
                                        //case 63:
                                        //case 62:
                                        //    try
                                        //    {
                                        //        pointF1.X = Convert.ToSingle(global.leftParameter.dt.Rows[i][7].ToString());
                                        //        pointF1.Y = Convert.ToSingle(global.leftParameter.dt.Rows[i][8].ToString());
                                        //        curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        //        global.leftParameter.dt.Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                        //        global.leftParameter.dt.Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                        //    }
                                        //    catch { }
                                        //    break;
                                        case 2:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);

                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 4:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 5:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                    }
                                }
                                global.leftParameter.BaseMarkPoint1[MSINDEX].X = global.leftParameter.CurMarkPoint1.X;
                                global.leftParameter.BaseMarkPoint1[MSINDEX].Y = global.leftParameter.CurMarkPoint1.Y;
                                global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.leftParameter.CurMarkPoint2.X;
                                global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.leftParameter.CurMarkPoint2.Y;
                                if (ds.Count == 1)
                                {
                                    global.leftParameter.dt.Rows.Clear();
                                    global.leftParameter.dt = ds[0].Copy();
                                }
                                else
                                {
                                    global.leftParameter.dt.Rows.Clear();
                                    for (int i = 0; i < ds.Count; i++)
                                    {
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.leftParameter.BaseMarkPoint1[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.leftParameter.BaseMarkPoint2[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                        global.leftParameter.dt.Merge(ds[i]);
                                    }
                                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                    {
                                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                                    }
                                }
                                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->左平台-->信息：Mark2设置成功 X:") + global.leftParameter.CurMarkPoint2.X.ToString("f3") + " Y:" + global.leftParameter.CurMarkPoint2.Y.ToString("f3"));

                                this.Dispatcher.Invoke(() =>
                                {
                                    RefreshDataGridFun();
                                });
                                Bt_FixedPointSet_Click(null, null);
                                var timer1 = new System.Timers.Timer(1200);
                                timer1.AutoReset = false;
                                timer1.Elapsed += OnTimedEvent1;
                                timer1.Start();
                            }

                        }
                        else
                        {
                            Result = false;
                        }
                        if (ho_ImageMark != null)
                        {
                            ho_ImageMark.Dispose();
                        }
                    }));
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.systemParameter.BaskMarkStyle1)
                    {
                        if (File.Exists(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm"))
                        {
                            HTuple model_0;
                            HOperatorSet.ReadShapeModel(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm", out model_0);
                            Common.Common.Bitmap24ToHobject(ho_ImageMark, out hImage);
                            HImage imageGray = (new HImage(hImage)).Rgb1ToGray();

                            HOperatorSet.FindShapeModels(imageGray, model_0, -0.39, 0.79, 0.6, 1, 0, "least_squares", 0, 0.9, out HTuple RowCheck, out HTuple ColumnCheck, out HTuple AngleCheck, out HTuple BaseScore, out HTuple ModelInx);
                            BaseScore = BaseScore * 100;
                            if (BaseScore < global.systemParameter.BaskMarkStyleScore1)
                            {
                                Result = false;
                                var timerT1 = new System.Timers.Timer(500);
                                timerT1.AutoReset = false;
                                timerT1.Elapsed += OnTimedEvent;
                                timerT1.Start();
                                return;
                            }
                        }
                        else
                        {
                            // 错误码待定
                            Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("-->基础样式模板文件不存在"));
                            return;
                        }

                    }
                    MainWindow.mainWindow.MainScore(Score);
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {

                        if (!string.IsNullOrEmpty(Tb_Similarity.Text) && Score * 100 > Convert.ToDouble(Tb_Similarity.Text))
                        {
                            if (!global.rightParameter.BaseMarkPoint1St && !global.rightParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.rightParameter.BaseMarkPoint1St = true;
                                global.rightParameter.CurMarkPoint1 = BaseMarkPoint;
                                global.rightParameter.Score1 = Score;
                                //if (!bFinfBoard)
                                global.rightParameter.ImageMark1[MSINDEX] = (Bitmap)ho_ImageMark.Clone();
                                if (global.rightParameter.postitionBoardMark1 == null) global.rightParameter.postitionBoardMark1 = new PositionOnBoardPar[16];
                                global.rightParameter.postitionBoardMark1[MSINDEX] = par;
                                if (global.leftParameter.VisionMarkJobMark1 == null) global.leftParameter.VisionMarkJobMark1 = new MarkLocateJob[16];
                                global.leftParameter.VisionMarkJobMark1[MSINDEX] = markLocateJob;

                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint1[0].X = curpos - (global.rightParameter.BaseMarkPoint1[0].X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                                if (global.systemParameter.DoubleSpindle)
                                {
                                    global.rightParameter.CurMarkPoint1.X = curpos - (global.rightParameter.CurMarkPoint1.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                else
                                {
                                    global.rightParameter.CurMarkPoint1.X = curpos + (global.rightParameter.CurMarkPoint1.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint1[0].Y = curpos + (global.rightParameter.BaseMarkPoint1[0].Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                                global.rightParameter.CurMarkPoint1.Y = curpos + (global.rightParameter.CurMarkPoint1.Y - global.CameraView_Height / 2) * ResolutionY;
                                //MainWindow.logger.Info(System.Windows.Application.Current.Resources["TARGET_MARK1_SET_RIGHT"] as string + global.rightParameter.CurMarkPoint1.X.ToString("f3") + " Y:" + global.rightParameter.CurMarkPoint1.Y.ToString("f3"));
                                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->右平台-->信息：Mark1设置成功 X:") + global.rightParameter.CurMarkPoint1.X.ToString("f3") + " Y:" + global.rightParameter.CurMarkPoint1.Y.ToString("f3"));
                            }
                            else if (global.rightParameter.BaseMarkPoint1St && !global.rightParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.rightParameter.BaseMarkPoint2St = true;
                                global.rightParameter.CurMarkPoint2 = BaseMarkPoint;
                                //if (!bFinfBoard)
                                global.rightParameter.ImageMark2[MSINDEX] = (Bitmap)ho_ImageMark.Clone();
                                if (global.rightParameter.postitionBoardMark2 == null) global.rightParameter.postitionBoardMark2 = new PositionOnBoardPar[16];
                                global.rightParameter.postitionBoardMark2[MSINDEX] = par;
                                if (global.rightParameter.VisionMarkJobMark2 == null) global.rightParameter.VisionMarkJobMark2 = new MarkLocateJob[16];
                                global.rightParameter.VisionMarkJobMark2[MSINDEX] = markLocateJob;
                                global.rightParameter.Score2 = Score;
                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint2[0].X = curpos - (global.rightParameter.BaseMarkPoint2[0].X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                                if (global.systemParameter.DoubleSpindle)
                                {
                                    global.rightParameter.CurMarkPoint2.X = curpos - (global.rightParameter.CurMarkPoint2.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                else
                                {
                                    global.rightParameter.CurMarkPoint2.X = curpos + (global.rightParameter.CurMarkPoint2.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint2[0].Y = curpos + (global.rightParameter.BaseMarkPoint2[0].Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                                global.rightParameter.CurMarkPoint2.Y = curpos + (global.rightParameter.CurMarkPoint2.Y - global.CameraView_Height / 2) * ResolutionY;
                                ds.Clear();
                                DataTable dataTable = new DataTable();
                                dataTable = global.rightParameter.dt.Clone();
                                for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                {
                                    dataTable = new DataTable();
                                    dataTable = global.rightParameter.dt.Clone();
                                    ds.Add(dataTable);
                                }
                                dataTable = new DataTable();
                                dataTable = global.rightParameter.dt.Clone();
                                int MI = 1;
                                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                                    {
                                        case 7:
                                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                                            {
                                                ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                MI++;
                                            }
                                            dataTable = new DataTable();
                                            dataTable = global.rightParameter.dt.Clone();
                                            break;
                                        default:
                                            dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                                            break;
                                    }
                                }
                                ds[MI - 1] = dataTable.Copy();
                                for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                {
                                    PointF pointF0 = new PointF();
                                    PointF pointF1 = new PointF();
                                    PointF pointF2 = new PointF();
                                    PointF curPointF0 = new PointF();
                                    PointF curPointF1 = new PointF();
                                    PointF curPointF2 = new PointF();
                                    switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 32:
                                        case 63:
                                        case 62:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 2:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);

                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 4:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 5:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                    }
                                }
                                global.rightParameter.BaseMarkPoint1[MSINDEX].X = global.rightParameter.CurMarkPoint1.X;
                                global.rightParameter.BaseMarkPoint1[MSINDEX].Y = global.rightParameter.CurMarkPoint1.Y;
                                global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.rightParameter.CurMarkPoint2.X;
                                global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.rightParameter.CurMarkPoint2.Y;
                                if (ds.Count == 1)
                                {
                                    global.rightParameter.dt.Rows.Clear();
                                    global.rightParameter.dt = ds[0].Copy();
                                }
                                else
                                {
                                    global.rightParameter.dt.Rows.Clear();
                                    for (int i = 0; i < ds.Count; i++)
                                    {
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.rightParameter.BaseMarkPoint1[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.rightParameter.BaseMarkPoint2[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                        global.rightParameter.dt.Merge(ds[i]);
                                    }
                                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                    {
                                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                                    }
                                }
                                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->右平台-->信息：Mark2设置成功 X:") + global.rightParameter.CurMarkPoint2.X.ToString("f3") + " Y:" + global.rightParameter.CurMarkPoint2.Y.ToString("f3"));

                                this.Dispatcher.Invoke(() =>
                                {
                                    RefreshDataGridFun();
                                });
                                Bt_FixedPointSet_Click(null, null);
                                var timer1 = new System.Timers.Timer(1200);
                                timer1.AutoReset = false;
                                timer1.Elapsed += OnTimedEvent1;
                                timer1.Start();
                            }
                        }
                        else
                        {
                            Result = false;
                            Common.Common.WriteMessage(false, ThisFile, "ThreadFun", (int)SystemErr.Err_SYSTEM_SET_MARK_FAIL, Lang.T("操作:") + Lang.T("靶标/定点设定右平台信息：Mark设置失败"));
                        }

                        if (ho_ImageMark != null)
                        {
                            ho_ImageMark.Dispose();
                        }
                    }));


                }
            }

            catch (Exception ep)
            {
                // 错误码待定
                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, "-->" + ep.Message);

                Result = false;
                var timerT1 = new System.Timers.Timer(500);
                timerT1.AutoReset = false;
                timerT1.Elapsed += OnTimedEvent;
                timerT1.Start();
                return;
            }
            finally
            {
                result?.Dispose();
                threadParam.ho_Image.Dispose();
            }
            //result.Dispose();

            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += OnTimedEvent;
            timer.Start();
        }

        /// <summary>
        /// 防呆mark设定
        /// </summary>
        /// <param name="ob"></param>
        private void ThreadFunFool(object ob)
        {
            int err = 0;
            ThreadParam threadParam = ob as ThreadParam;
            PointF BaseMarkPoint;
            double Score;
            Bitmap ho_ImageMark = null;

            try
            {
                // global.vision.DealShapeModel(threadParam.ho_Image, threadParam.rectangleView, threadParam.rectangle, out BaseMarkPoint, out Score, out ho_ImageMark);

                //新的检测方式
                MarkParameter parameter = new MarkParameter();
                parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
                parameter.ImgRect = threadParam.rectangleView;
                parameter.Rectangle = threadParam.rectangle;
                parameter.Template = 5;
                FindResult result = new FindResult();
                global.vision.DealShapeModel(parameter, ref result);
                Score = result.Score;
                if (result == null)
                {
                    Score = 0;
                }
                else
                {
                    Score = result.Score;
                } ho_ImageMark = (Bitmap)result.ImageMark.Clone();
                BaseMarkPoint = result.ModelPoint;
                MainWindow.mainWindow.MainScore(Score);
                if (global.CurrPlat.PlatName == 1)
                {

                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (!string.IsNullOrEmpty(Tb_Similarity.Text) && Score * 100 > Convert.ToDouble(Tb_Similarity.Text))
                        {

                            Result = true;
                            global.leftParameter.FoolProofImageMark = (Bitmap)ho_ImageMark.Clone();
                            global.leftParameter.FoolProofPoint = BaseMarkPoint;
                            global.leftParameter.Score3 = Score;


                            float curpos = 0;
                            int nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.FoolProofPoint.X = curpos + (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.FoolProofPoint.Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                            Common.Common.WriteMessage(true, ThisFile, "ThreadFunFool", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("防呆MARK设定-->左平台-->信息：防呆Mark设置成功 X:") + global.leftParameter.FoolProofPoint.X.ToString("f3") + " Y:" + global.leftParameter.FoolProofPoint.Y.ToString("f3"));
                        }
                        else
                        {
                            Result = false;
                        }
                    }));
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (!string.IsNullOrEmpty(Tb_Similarity.Text) && Score * 100 > Convert.ToDouble(Tb_Similarity.Text))
                        {

                            Result = true;
                            global.rightParameter.FoolProofImageMark = (Bitmap)ho_ImageMark.Clone();
                            global.rightParameter.FoolProofPoint = BaseMarkPoint;
                            global.rightParameter.Score3 = Score;


                            float curpos = 0;
                            int nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.FoolProofPoint.X = curpos - (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            else
                            {
                                global.rightParameter.FoolProofPoint.X = curpos + (BaseMarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.rightParameter.FoolProofPoint.Y = curpos + (BaseMarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                            Common.Common.WriteMessage(true, ThisFile, "ThreadFunFool", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("防呆MARK设定-->右平台-->信息：防呆Mark设置成功 X:") + global.rightParameter.FoolProofPoint.X.ToString("f3") + " Y:" + global.rightParameter.FoolProofPoint.Y.ToString("f3"));
                        }
                        else
                        {
                            Result = false;
                        }
                    }));
                }
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Btn_FoolProof_Click(null, null);
                }));
                result.Dispose();
            }
            catch (Exception ep)
            {
                // 错误码待定
                Common.Common.WriteMessage(true, ThisFile, "ThreadFunFool", (int)SystemErr.Err_None, "-->" + ep.Message);
                Result = false;
                var timerT1 = new System.Timers.Timer(500);
                timerT1.AutoReset = false;
                timerT1.Elapsed += OnTimedEvent;
                timerT1.Start();
                this.Dispatcher.Invoke(new Action(() =>
                {
                    Btn_FoolProof_Click(null, null);
                }));
                return;
            }

            var timer = new System.Timers.Timer(500);
            timer.AutoReset = false;
            timer.Elapsed += OnTimedEvent;
            timer.Start();
        }

        private void OnTimedEvent(Object source, System.Timers.ElapsedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                InfoWindow infoWindow = new InfoWindow(Result);
                MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0));
                infoWindow.Left = 150;//MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).X + (MainWindow.cameraPage.Width / 2);
                infoWindow.Top = 150;//MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).X + (MainWindow.cameraPage.Height / 2);
                infoWindow.ShowDialog();
            }));
        }

        private void OnTimedEventMark(Object source, System.Timers.ElapsedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                InfoWindow infoWindow = new InfoWindow(markTest, markColor);
                MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0));
                infoWindow.Left = 150;//MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).X + (MainWindow.cameraPage.Width / 2);
                infoWindow.Top = 150;//MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).X + (MainWindow.cameraPage.Height / 2);
                infoWindow.ShowDialog();
            }));
        }

        private void OnTimedEvent1(Object source, System.Timers.ElapsedEventArgs e)
        {
            Thread markTestTread = new Thread(MarkTestTreadFun);
            markTestTread.IsBackground = true;
            markTestTread.Start();
        }

        private void ThreadStatusFun(object ob)
        {
            this.Dispatcher.BeginInvoke(new Action(() =>
            {
                MarkStatusWindow markStatusWindow = new MarkStatusWindow();
                // markStatusWindow.Left = MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).X + (MainWindow.cameraPage.ActualWidth  / 2);
                // markStatusWindow.Top = MainWindow.cameraPage.TransformToAncestor(MainWindow.mainWindow).Transform(new System.Windows.Point(0, 0)).X + (MainWindow.cameraPage.ActualHeight / 2);
                markStatusWindow.Left = 100;
                markStatusWindow.Top = 100;

                markStatusWindow.ShowDialog();
            }));
        }

        /// <summary>
        /// mark点测试
        /// </summary>
        /// <param name="ob"></param>
        private void MarkTestTreadFun(object ob)
        {
            MarkRun = true;
            STEP = 0;
            float curpos = 0;
            bool runstate = false;
            int nAxis = 0;
            string msg = "";
            int OSTEP = 0;
            int ShotNum = 0;
            int err = 0;
            int width = 0;
            int heigth = 0;
            Bitmap ho_ImageMark = null;

            while (MarkRun)
            {
                switch (STEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true,ref MoErr);
                        if (MoErr != 0)
                            goto ERR;
                        STEP = 1;
                        break;
                    case 1:
                        nAxis = global.CurrCut.AxisZ;

                        curpos = 0;
                        global.motion.IsStop(nAxis, ref runstate, ref err);
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        if (runstate)
                        {
                            float dst = 0;
                            if (global.CurrPlat.PlatName == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (global.CurrPlat.PlatName == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                STEP = 2;
                            }
                            else
                            {
                                msg = Lang.T("Z轴没有移动到焦点位置！");
                                OSTEP = STEP;
                                STEP = 100;
                            }
                        }
                        break;
                    case 2:
                        if (global.CurrPlat.PlatName == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {

                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                float[] poslist = { global.leftParameter.BaseMarkPoint1[MSINDEX].X, global.leftParameter.BaseMarkPoint1[MSINDEX].Y };
                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                if (MoErr != 0)
                                    goto ERR;
                            }
                            else
                            {
                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                OSTEP = STEP;
                                STEP = 100;
                            }
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {

                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                float[] poslist = { global.rightParameter.BaseMarkPoint1[MSINDEX].X, global.rightParameter.BaseMarkPoint1[MSINDEX].Y };
                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                if (MoErr != 0)
                                    goto ERR;
                            }
                            else
                            {
                                //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                OSTEP = STEP;
                                STEP = 100;
                            }
                        }
                        STEP = 3;
                        break;
                    case 3:
                        bool runstateX3 = false;
                        bool runstateY3 = false;
                        global.motion.IsStop(global.CurrCut.AxisX, ref runstateX3, ref err);
                        global.motion.IsStop(global.CurrPlat.DevParameter.AxisIndex, ref runstateY3, ref err);
                        runstate = runstateX3 && runstateY3;
                        if (runstate)
                        {
                            float[] curpos3 = new float[2];
                            global.motion.GetPosition(global.CurrCut.AxisX, ref curpos3[0], ref err);

                            if (global.CurrPlat.PlatName == 1)
                            {
                                global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos3[1], ref err);

                                if (curpos3[0] > global.leftParameter.BaseMarkPoint1[MSINDEX].X - 0.02 && curpos3[0] < global.leftParameter.BaseMarkPoint1[MSINDEX].X + 0.02 && curpos3[1] > global.leftParameter.BaseMarkPoint1[MSINDEX].Y - 0.02 && curpos3[1] < global.leftParameter.BaseMarkPoint1[MSINDEX].Y + 0.02)
                                {
                                    Bitmap mark1Img = (global.leftParameter.ImageMark1 != null && global.leftParameter.ImageMark1[MSINDEX] != null)
                                        ? global.leftParameter.ImageMark1[MSINDEX]
                                        : global.leftParameter.ImageMark1?[0];
                                    if (mark1Img == null)
                                    {
                                        msg = Lang.T("请先设置做标靶设定");
                                        OSTEP = STEP;
                                        STEP = 100;
                                        break;
                                    }
                                    ho_ImageMark?.Dispose();
                                    ho_ImageMark = (Bitmap)mark1Img.Clone();
                                    width = ho_ImageMark.Width;
                                    heigth = ho_ImageMark.Height;
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        double canvasW = MainWindow.cameraPage.canvas.Width;
                                        double canvasH = MainWindow.cameraPage.canvas.Height;
                                        MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                                        if (global.leftParameter.SearchRectangle1 != null && MSINDEX < global.leftParameter.SearchRectangle1.Length && global.leftParameter.SearchRectangle1[MSINDEX] != null && global.leftParameter.SearchRectangle1[MSINDEX].Width > 0 && global.leftParameter.SearchRectangle1[MSINDEX].Height > 0)
                                        {
                                            MainWindow.cameraPage.rect1.Width = global.leftParameter.SearchRectangle1[MSINDEX].Width;
                                            MainWindow.cameraPage.rect1.Height = global.leftParameter.SearchRectangle1[MSINDEX].Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect1, global.leftParameter.SearchRectangle1[MSINDEX].X);
                                            Canvas.SetTop(MainWindow.cameraPage.rect1, global.leftParameter.SearchRectangle1[MSINDEX].Y);
                                        }
                                        else
                                        {
                                            Canvas.SetLeft(MainWindow.cameraPage.rect1, canvasW / 2 - MainWindow.cameraPage.rect1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect1, canvasH / 2 - MainWindow.cameraPage.rect1.Height / 2);
                                        }
                                        MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;
                                        MainWindow.cameraPage.rect.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                        MainWindow.cameraPage.rect.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                        Canvas.SetLeft(MainWindow.cameraPage.rect, canvasW / 2 - MainWindow.cameraPage.rect.Width / 2);
                                        Canvas.SetTop(MainWindow.cameraPage.rect, canvasH / 2 - MainWindow.cameraPage.rect.Height / 2);
                                        MainWindow.cameraPage.ellipse1.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                        MainWindow.cameraPage.ellipse1.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                        Canvas.SetLeft(MainWindow.cameraPage.ellipse1, canvasW / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                        Canvas.SetTop(MainWindow.cameraPage.ellipse1, canvasH / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                        MainWindow.cameraPage.ellipse1.Visibility = (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle) ? Visibility.Visible : Visibility.Hidden;
                                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                    }));
                                    STEP = 4;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    OSTEP = STEP;
                                    STEP = 100;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos3[1], ref err);
                                if (curpos3[0] > global.rightParameter.BaseMarkPoint1[MSINDEX].X - 0.02 && curpos3[0] < global.rightParameter.BaseMarkPoint1[MSINDEX].X + 0.02 && curpos3[1] > global.rightParameter.BaseMarkPoint1[MSINDEX].Y - 0.02 && curpos3[1] < global.rightParameter.BaseMarkPoint1[MSINDEX].Y + 0.02)
                                {
                                    Bitmap mark1Img = (global.rightParameter.ImageMark1 != null && global.rightParameter.ImageMark1[MSINDEX] != null)
                                        ? global.rightParameter.ImageMark1[MSINDEX]
                                        : global.rightParameter.ImageMark1?[0];
                                    if (mark1Img == null)
                                    {
                                        msg = Lang.T("请先设置做标靶设定");
                                        OSTEP = STEP;
                                        STEP = 100;
                                        break;
                                    }
                                    ho_ImageMark?.Dispose();
                                    ho_ImageMark = (Bitmap)mark1Img.Clone();
                                    width = ho_ImageMark.Width;
                                    heigth = ho_ImageMark.Height;
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        double canvasW = MainWindow.cameraPage.canvas.Width;
                                        double canvasH = MainWindow.cameraPage.canvas.Height;
                                        MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                                        if (global.rightParameter.SearchRectangle1 != null && MSINDEX < global.rightParameter.SearchRectangle1.Length && global.rightParameter.SearchRectangle1[MSINDEX] != null && global.rightParameter.SearchRectangle1[MSINDEX].Width > 0 && global.rightParameter.SearchRectangle1[MSINDEX].Height > 0)
                                        {
                                            MainWindow.cameraPage.rect1.Width = global.rightParameter.SearchRectangle1[MSINDEX].Width;
                                            MainWindow.cameraPage.rect1.Height = global.rightParameter.SearchRectangle1[MSINDEX].Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect1, global.rightParameter.SearchRectangle1[MSINDEX].X);
                                            Canvas.SetTop(MainWindow.cameraPage.rect1, global.rightParameter.SearchRectangle1[MSINDEX].Y);
                                        }
                                        else
                                        {
                                            Canvas.SetLeft(MainWindow.cameraPage.rect1, canvasW / 2 - MainWindow.cameraPage.rect1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect1, canvasH / 2 - MainWindow.cameraPage.rect1.Height / 2);
                                        }
                                        MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;
                                        MainWindow.cameraPage.rect.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                        MainWindow.cameraPage.rect.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                        Canvas.SetLeft(MainWindow.cameraPage.rect, canvasW / 2 - MainWindow.cameraPage.rect.Width / 2);
                                        Canvas.SetTop(MainWindow.cameraPage.rect, canvasH / 2 - MainWindow.cameraPage.rect.Height / 2);
                                        MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                        MainWindow.cameraPage.ellipse1.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                        MainWindow.cameraPage.ellipse1.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                        Canvas.SetLeft(MainWindow.cameraPage.ellipse1, canvasW / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                        Canvas.SetTop(MainWindow.cameraPage.ellipse1, canvasH / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                        MainWindow.cameraPage.ellipse1.Visibility = (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle) ? Visibility.Visible : Visibility.Hidden;
                                    }));
                                    STEP = 4;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    OSTEP = STEP;
                                    STEP = 100;
                                }
                            }
                        }
                        break;
                    case 4:
                        try
                        {
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();

                            }

                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                //控件容器大小
                                threadParam.rectangleView.X = 0;
                                threadParam.rectangleView.Y = 0;
                                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                //图片相对容器坐标
                                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                //搜索区域
                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                threadParam.CurMarkIndex = 1;
                            }));

                            if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                            {
                                PointF baseM1 = (global.CurrPlat.PlatName == 1)
                                    ? global.leftParameter.BaseMarkPoint1[MSINDEX]
                                    : global.rightParameter.BaseMarkPoint1[MSINDEX];
                                PointF curM1 = (global.CurrPlat.PlatName == 1)
                                    ? global.leftParameter.CurMarkPoint1
                                    : global.rightParameter.CurMarkPoint1;
                                float dstX = curM1.X - baseM1.X;
                                float dstY = curM1.Y - baseM1.Y;
                                float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                                bool withinLimit = dst <= global.systemParameter.MarkDeviationUpperLimit;
                                string platNameStr = (global.CurrPlat.PlatName == 1) ? "左平台" : "右平台";
                                Common.Common.WriteMessage(
                                    withinLimit,
                                    ThisFile,
                                    "MarkTestTreadFun",
                                    withinLimit ? (int)SystemErr.Err_None : (int)SystemErr.Err_CutTask_FIND_MARK_FAIL,
                                    string.Format("-->[{0}][组{1}] 标靶测试 Mark1{2} | 当前坐标(X:{3:F3}, Y:{4:F3}) | 原始坐标(X:{5:F3}, Y:{6:F3}) | 对比差值(ΔX:{7:+0.000;-0.000;0.000}, ΔY:{8:+0.000;-0.000;0.000}, 距离:{9:F3}mm, 上限:{10:F3}mm)",
                                        platNameStr, MSINDEX + 1, withinLimit ? "成功" : "偏差超限",
                                        curM1.X, curM1.Y, baseM1.X, baseM1.Y,
                                        dstX, dstY, dst, global.systemParameter.MarkDeviationUpperLimit));
                                if (withinLimit)
                                {
                                    markTest = Lang.T("MARK测试成功");

                                    System.Drawing.Color colorSelect = ColorTranslator.FromHtml("#FF056064");
                                    markColor = System.Windows.Media.Color.FromArgb(colorSelect.A, colorSelect.R, colorSelect.G, colorSelect.B);
                                    var timerT1 = new System.Timers.Timer(500);
                                    timerT1.AutoReset = false;
                                    timerT1.Elapsed += OnTimedEventMark;
                                    timerT1.Start();
                                    STEP = 5;
                                }
                                else
                                {
                                    msg = Lang.T("Mark1点偏差值大于设定上限！");
                                    OSTEP = STEP;
                                    STEP = 100;
                                }
                            }
                            else
                            {
                                msg = Lang.T("Mark1点寻找失败！");
                                OSTEP = STEP;
                                STEP = 100;
                                if (threadParam.ho_Image != null)
                                {
                                    threadParam.ho_Image.Dispose();

                                }
                            }

                        }
                        catch (Exception ex) 
                        {
                            MyLog.ErrLog(" ERR:" + ex);
                        }
                        break;
                    case 5:
                        if (global.CurrPlat.PlatName == 1)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {
                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                float[] poslist = { global.leftParameter.BaseMarkPoint2[MSINDEX].X, global.leftParameter.BaseMarkPoint2[MSINDEX].Y };
                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                if (MoErr != 0)
                                    goto ERR;
                            }
                            else
                            {
                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                OSTEP = STEP;
                                STEP = 100;
                            }
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            if (global.motion.Handle != (IntPtr)0)
                            {

                                int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                float[] poslist = { global.rightParameter.BaseMarkPoint2[MSINDEX].X, global.rightParameter.BaseMarkPoint2[MSINDEX].Y };
                                global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                if (MoErr != 0)
                                    goto ERR;
                            }
                            else
                            {
                                msg = Lang.T("控制器链接失败，请检测IP地址!");
                                OSTEP = STEP;
                                STEP = 100;
                            }
                        }
                        STEP = 6;
                        break;
                    case 6:
                        bool runstateX6 = false;
                        bool runstateY6 = false;
                        global.motion.IsStop(global.CurrCut.AxisX, ref runstateX6, ref err);
                        global.motion.IsStop(global.CurrPlat.DevParameter.AxisIndex, ref runstateY6, ref err);
                        runstate = runstateX6 && runstateY6;

                        if (runstate)
                        {
                            float[] curpos6 = new float[2];
                            global.motion.GetPosition(global.CurrCut.AxisX, ref curpos6[0], ref err);

                            if (global.CurrPlat.PlatName == 1)
                            {
                                global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos6[1], ref err);

                                if (curpos6[0] > global.leftParameter.BaseMarkPoint2[MSINDEX].X - 0.02 && curpos6[0] < global.leftParameter.BaseMarkPoint2[MSINDEX].X + 0.02 && curpos6[1] > global.leftParameter.BaseMarkPoint2[MSINDEX].Y - 0.02 && curpos6[1] < global.leftParameter.BaseMarkPoint2[MSINDEX].Y + 0.02)
                                {
                                    Bitmap mark2Img = (global.leftParameter.ImageMark2 != null && global.leftParameter.ImageMark2[MSINDEX] != null)
                                        ? global.leftParameter.ImageMark2[MSINDEX]
                                        : global.leftParameter.ImageMark2?[0];
                                    if (mark2Img != null)
                                    {
                                        ho_ImageMark?.Dispose();
                                        ho_ImageMark = (Bitmap)mark2Img.Clone();
                                        width = ho_ImageMark.Width;
                                        heigth = ho_ImageMark.Height;
                                        this.Dispatcher.Invoke(new Action(() =>
                                        {
                                            double canvasW = MainWindow.cameraPage.canvas.Width;
                                            double canvasH = MainWindow.cameraPage.canvas.Height;
                                            MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                                            if (global.leftParameter.SearchRectangle2 != null && MSINDEX < global.leftParameter.SearchRectangle2.Length && global.leftParameter.SearchRectangle2[MSINDEX] != null && global.leftParameter.SearchRectangle2[MSINDEX].Width > 0 && global.leftParameter.SearchRectangle2[MSINDEX].Height > 0)
                                            {
                                                MainWindow.cameraPage.rect1.Width = global.leftParameter.SearchRectangle2[MSINDEX].Width;
                                                MainWindow.cameraPage.rect1.Height = global.leftParameter.SearchRectangle2[MSINDEX].Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.rect1, global.leftParameter.SearchRectangle2[MSINDEX].X);
                                                Canvas.SetTop(MainWindow.cameraPage.rect1, global.leftParameter.SearchRectangle2[MSINDEX].Y);
                                            }
                                            else
                                            {
                                                Canvas.SetLeft(MainWindow.cameraPage.rect1, canvasW / 2 - MainWindow.cameraPage.rect1.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.rect1, canvasH / 2 - MainWindow.cameraPage.rect1.Height / 2);
                                            }
                                            MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;
                                            MainWindow.cameraPage.rect.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.rect.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect, canvasW / 2 - MainWindow.cameraPage.rect.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect, canvasH / 2 - MainWindow.cameraPage.rect.Height / 2);
                                            MainWindow.cameraPage.ellipse1.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.ellipse1.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.ellipse1, canvasW / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.ellipse1, canvasH / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                            MainWindow.cameraPage.ellipse1.Visibility = (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle) ? Visibility.Visible : Visibility.Hidden;
                                            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                        }));
                                    }
                                    STEP = 7;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    OSTEP = STEP;
                                    STEP = 100;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos6[1], ref err);

                                if (curpos6[0] > global.rightParameter.BaseMarkPoint2[MSINDEX].X - 0.02 && curpos6[0] < global.rightParameter.BaseMarkPoint2[MSINDEX].X + 0.02 && curpos6[1] > global.rightParameter.BaseMarkPoint2[MSINDEX].Y - 0.02 && curpos6[1] < global.rightParameter.BaseMarkPoint2[MSINDEX].Y + 0.02)
                                {
                                    Bitmap mark2Img = (global.rightParameter.ImageMark2 != null && global.rightParameter.ImageMark2[MSINDEX] != null)
                                        ? global.rightParameter.ImageMark2[MSINDEX]
                                        : global.rightParameter.ImageMark2?[0];
                                    if (mark2Img != null)
                                    {
                                        ho_ImageMark?.Dispose();
                                        ho_ImageMark = (Bitmap)mark2Img.Clone();
                                        width = ho_ImageMark.Width;
                                        heigth = ho_ImageMark.Height;
                                        this.Dispatcher.Invoke(new Action(() =>
                                        {
                                            double canvasW = MainWindow.cameraPage.canvas.Width;
                                            double canvasH = MainWindow.cameraPage.canvas.Height;
                                            MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                                            if (global.rightParameter.SearchRectangle2 != null && MSINDEX < global.rightParameter.SearchRectangle2.Length && global.rightParameter.SearchRectangle2[MSINDEX] != null && global.rightParameter.SearchRectangle2[MSINDEX].Width > 0 && global.rightParameter.SearchRectangle2[MSINDEX].Height > 0)
                                            {
                                                MainWindow.cameraPage.rect1.Width = global.rightParameter.SearchRectangle2[MSINDEX].Width;
                                                MainWindow.cameraPage.rect1.Height = global.rightParameter.SearchRectangle2[MSINDEX].Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.rect1, global.rightParameter.SearchRectangle2[MSINDEX].X);
                                                Canvas.SetTop(MainWindow.cameraPage.rect1, global.rightParameter.SearchRectangle2[MSINDEX].Y);
                                            }
                                            else
                                            {
                                                Canvas.SetLeft(MainWindow.cameraPage.rect1, canvasW / 2 - MainWindow.cameraPage.rect1.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.rect1, canvasH / 2 - MainWindow.cameraPage.rect1.Height / 2);
                                            }
                                            MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;
                                            MainWindow.cameraPage.rect.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.rect.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect, canvasW / 2 - MainWindow.cameraPage.rect.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect, canvasH / 2 - MainWindow.cameraPage.rect.Height / 2);
                                            MainWindow.cameraPage.ellipse1.Width = width * (float)canvasW / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.ellipse1.Height = heigth * (float)canvasH / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.ellipse1, canvasW / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.ellipse1, canvasH / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                            MainWindow.cameraPage.ellipse1.Visibility = (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle) ? Visibility.Visible : Visibility.Hidden;
                                            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                        }));
                                    }
                                    STEP = 7;
                                    ShotNum = 0;
                                }
                                else
                                {
                                    OSTEP = STEP;
                                    STEP = 100;
                                }
                            }
                        }
                        break;
                    case 7:
                        try
                        {
                            Bitmap ho_Image = null;
                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

                            ThreadParam threadParam = new ThreadParam();
                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                            if (ho_Image != null)
                            {
                                ho_Image.Dispose();

                            }

                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                //控件容器大小
                                threadParam.rectangleView.X = 0;
                                threadParam.rectangleView.Y = 0;
                                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                //图片相对容器坐标
                                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                //搜索区域
                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                threadParam.CurMarkIndex = 2;
                            }));

                            if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                            {
                                PointF baseM2 = (global.CurrPlat.PlatName == 1)
                                    ? global.leftParameter.BaseMarkPoint2[MSINDEX]
                                    : global.rightParameter.BaseMarkPoint2[MSINDEX];
                                PointF curM2 = (global.CurrPlat.PlatName == 1)
                                    ? global.leftParameter.CurMarkPoint2
                                    : global.rightParameter.CurMarkPoint2;
                                float dstX = curM2.X - baseM2.X;
                                float dstY = curM2.Y - baseM2.Y;
                                float dst = (float)Math.Sqrt(dstX * dstX + dstY * dstY);
                                bool withinLimit = dst <= global.systemParameter.MarkDeviationUpperLimit;
                                string platNameStr = (global.CurrPlat.PlatName == 1) ? "左平台" : "右平台";
                                Common.Common.WriteMessage(
                                    withinLimit,
                                    ThisFile,
                                    "MarkTestTreadFun",
                                    withinLimit ? (int)SystemErr.Err_None : (int)SystemErr.Err_CutTask_FIND_MARK_FAIL,
                                    string.Format("-->[{0}][组{1}] 标靶测试 Mark2{2} | 当前坐标(X:{3:F3}, Y:{4:F3}) | 原始坐标(X:{5:F3}, Y:{6:F3}) | 对比差值(ΔX:{7:+0.000;-0.000;0.000}, ΔY:{8:+0.000;-0.000;0.000}, 距离:{9:F3}mm, 上限:{10:F3}mm)",
                                        platNameStr, MSINDEX + 1, withinLimit ? "成功" : "偏差超限",
                                        curM2.X, curM2.Y, baseM2.X, baseM2.Y,
                                        dstX, dstY, dst, global.systemParameter.MarkDeviationUpperLimit));
                                if (withinLimit)
                                {
                                    markTest = Lang.T("MARK测试成功");

                                    System.Drawing.Color colorSelect = ColorTranslator.FromHtml("#FF056064");
                                    markColor = System.Windows.Media.Color.FromArgb(colorSelect.A, colorSelect.R, colorSelect.G, colorSelect.B);
                                    var timerT1 = new System.Timers.Timer(500);
                                    timerT1.AutoReset = false;
                                    timerT1.Elapsed += OnTimedEventMark;
                                    timerT1.Start();
                                    STEP = 90;
                                }
                                else
                                {
                                    msg = Lang.T("Mark2点偏差值大于设定上限！");
                                    OSTEP = STEP;
                                    STEP = 100;
                                }
                            }
                            else
                            {
                                msg = Lang.T("Mark2点寻找失败！");
                                OSTEP = STEP;
                                STEP = 100;
                                if (threadParam.ho_Image != null)
                                {
                                    threadParam.ho_Image.Dispose();

                                }
                            }

                        }
                        catch { }
                        break;
                    case 90:
                        Thread.Sleep(1000);
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                            MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                            MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                        }));

                        STEP = 200;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Btn_Fixtaking.IsEnabled = true;
                            Btn_LeftTarget1.IsEnabled = true;
                            Bt_FixedPointSet.IsEnabled = true;
                            Btn_Left1.IsEnabled = true;
                            Btn_Left2.IsEnabled = true;
                            Btn_All.IsEnabled = true;
                            Btn_VisualParameters.IsEnabled = true;
                            Btn_FoolProof_Test.IsEnabled = true;
                            Btn_FoolProof_Move.IsEnabled = true;
                            Btn_Alter.IsEnabled = true;
                            Cb_MuchMark.IsEnabled = true;
                            Btn_MuchMarkMake.IsEnabled = true;
                            Btn_LeftTarget1.Focusable = false;
                            Btn_FoolProof.IsEnabled = true;
                            Cb_MarkGroupSelect.IsEnabled = true;
                            Btn_Left3.IsEnabled = true;
                            Btn_Left4.IsEnabled = true;
                            Btn_Left5.IsEnabled = true;
                            Btn_Left6.IsEnabled = true;
                            Btn_Left7.IsEnabled = true;
                            Btn_Left8.IsEnabled = true;
                            Btn_Left9.IsEnabled = true;
                            Btn_Left10.IsEnabled = true;
                            Btn_Left11.IsEnabled = true;
                            Btn_Left12.IsEnabled = true;
                            Btn_Left13.IsEnabled = true;
                            Btn_Left14.IsEnabled = true;
                            Btn_Left15.IsEnabled = true;
                            Btn_Left16.IsEnabled = true;
                            Btn_Left17.IsEnabled = true;
                            Btn_Left18.IsEnabled = true;
                            Btn_Left19.IsEnabled = true;
                            Btn_Left20.IsEnabled = true;
                            Btn_Left21.IsEnabled = true;
                            Btn_Left22.IsEnabled = true;
                            Btn_Left23.IsEnabled = true;
                            Btn_Left24.IsEnabled = true;
                            Btn_Left25.IsEnabled = true;
                            Btn_Left26.IsEnabled = true;
                            Btn_Left27.IsEnabled = true;
                            Btn_Left28.IsEnabled = true;
                            Btn_Left29.IsEnabled = true;
                            Btn_Left30.IsEnabled = true;
                            Btn_Left31.IsEnabled = true;
                            Btn_Left32.IsEnabled = true;
                        }));
                        MarkRun = false;

                        break;
                    case 100:
                        STEP = 200;
                        MarkRun = false;
                        this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                            MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                            MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                            MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);
                        }));
                        if (!string.IsNullOrEmpty(msg))
                        {
                            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        }
                            this.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            Btn_Alter.IsEnabled = true;
                            Cb_MuchMark.IsEnabled = true;
                            Btn_MuchMarkMake.IsEnabled = true;
                            Btn_LeftTarget1.Focusable = false;
                            Btn_LeftTarget1.IsEnabled = true;
                            Btn_Fixtaking.IsEnabled = true;
                            Bt_FixedPointSet.IsEnabled = true;
                            Btn_Left1.IsEnabled = true;
                            Btn_Left2.IsEnabled = true;
                            Btn_All.IsEnabled = true;
                            Btn_FoolProof.IsEnabled = true;
                            MarkIndex = 0;
                            CurMarkIndex = 0;
                            Btn_VisualParameters.IsEnabled = true;
                            Cb_MarkGroupSelect.IsEnabled = true;
                            Btn_Left3.IsEnabled = true;
                            Btn_Left4.IsEnabled = true;
                            Btn_Left5.IsEnabled = true;
                            Btn_Left6.IsEnabled = true;
                            Btn_Left7.IsEnabled = true;
                            Btn_Left8.IsEnabled = true;
                            Btn_Left9.IsEnabled = true;
                            Btn_Left10.IsEnabled = true;
                            Btn_Left11.IsEnabled = true;
                            Btn_Left12.IsEnabled = true;
                            Btn_Left13.IsEnabled = true;
                            Btn_Left14.IsEnabled = true;
                            Btn_Left15.IsEnabled = true;
                            Btn_Left16.IsEnabled = true;
                            Btn_Left17.IsEnabled = true;
                            Btn_Left18.IsEnabled = true;
                            Btn_Left19.IsEnabled = true;
                            Btn_Left20.IsEnabled = true;
                            Btn_Left21.IsEnabled = true;
                            Btn_Left22.IsEnabled = true;
                            Btn_Left23.IsEnabled = true;
                            Btn_Left24.IsEnabled = true;
                            Btn_Left25.IsEnabled = true;
                            Btn_Left26.IsEnabled = true;
                            Btn_Left27.IsEnabled = true;
                            Btn_Left28.IsEnabled = true;
                            Btn_Left29.IsEnabled = true;
                            Btn_Left30.IsEnabled = true;
                            Btn_Left31.IsEnabled = true;
                            Btn_Left32.IsEnabled = true;
                        }));
                        if (global.CurrPlat.PlatName == 1)
                            Common.Common.WriteMessage(false, ThisFile, "MarkTestTreadFun", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, Lang.T("操作:") + Lang.T("寻找MARK点左平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);

                        else if (global.CurrPlat.PlatName == 2)
                            Common.Common.WriteMessage(false, ThisFile, "MarkTestTreadFun", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, Lang.T("操作:") + Lang.T("寻找MARK点右平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);


                        break;
                }
                Thread.Sleep(100);
            }
            bkeyIsEnable = true;
            //global.isKeyUnEnable = false;
            if (ho_ImageMark != null)
            {
                ho_ImageMark.Dispose();

            }
            Run = false;

            return;
        ERR:
            Run = false;
            msg = Common.Common.GetErrDescription(MoErr);
            if (!string.IsNullOrEmpty(msg))
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
        }


        int status1 = 1;
        /// <summary>
        ///20260525 板边定位功能
        /// </summary>
        private void PositionOnBoardEdge_Debug()
        {
            Bitmap bmp = null;
            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref bmp);

            PositionOnBoard SearchBoard = new PositionOnBoard();
            //测试
            //CustormFileDialog openFileDialog = new CustormFileDialog(FileDlgType.OpenFileDlg);
            //if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            //{
            //    bmp = new Bitmap(openFileDialog.FileName.ToString());

            //}
            //
            PositionOnBoardPar positionOnBoardPar = new PositionOnBoardPar();
            Bitmap testbmp = (Bitmap)bmp.Clone();
            PositionOnBoardResult res = new PositionOnBoardResult();
            res = SearchBoard.OpenSetupDialog(testbmp, ref positionOnBoardPar);
            if (res.Success)
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.leftParameter.postitionBoardMark1 == null) global.leftParameter.postitionBoardMark1 = new PositionOnBoardPar[16];
                    //if (global.leftParameter.postitionBoardMark1[0] == null) global.leftParameter.postitionBoardMark1[0] = new PositionOnBoardPar();
                    if (!global.leftParameter.BaseMarkPoint1St && !global.leftParameter.BaseMarkPoint2St)
                        global.leftParameter.postitionBoardMark1[MSINDEX] = positionOnBoardPar.Clone();
                    else
                        global.leftParameter.postitionBoardMark2[MSINDEX] = positionOnBoardPar.Clone();
                }
                else
                {
                    if (global.rightParameter.postitionBoardMark1 == null) global.rightParameter.postitionBoardMark1 = new PositionOnBoardPar[16];
                    //if (global.leftParameter.postitionBoardMark1[0] == null) global.leftParameter.postitionBoardMark1[0] = new PositionOnBoardPar();
                    if (!global.rightParameter.BaseMarkPoint1St && !global.rightParameter.BaseMarkPoint2St)
                        global.rightParameter.postitionBoardMark1[MSINDEX] = positionOnBoardPar.Clone();
                    else
                        global.rightParameter.postitionBoardMark2[MSINDEX] = positionOnBoardPar.Clone();
                }



            }
            RunPositionOnBoard(positionOnBoardPar, bmp);


        }

        private void RunPositionOnBoard(object par, Bitmap bmp)
        {
            PositionOnBoardPar threadParam = par as PositionOnBoardPar;
            PointF BaseMarkPoint;
            int err = 0;

            //    MarkParameter parameter = new MarkParameter();
            PositionOnBoardResult result = new PositionOnBoardResult();
            PositionOnBoard positionOnBoard = new PositionOnBoard();
            result = positionOnBoard.RunInspection(bmp, threadParam);

            try
            {
                if (global.CurrPlat.PlatName == 1)
                {


                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (result.Success)
                        {
                            BaseMarkPoint = result.LineCross;
                            if (!global.leftParameter.BaseMarkPoint1St && !global.leftParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.leftParameter.BaseMarkPoint1St = true;
                                global.leftParameter.CurMarkPoint1 = BaseMarkPoint;


                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);


                                global.leftParameter.CurMarkPoint1.X = curpos + (global.leftParameter.CurMarkPoint1.X - global.CameraView_Width / 2) * ResolutionX;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                global.leftParameter.CurMarkPoint1.Y = curpos + (global.leftParameter.CurMarkPoint1.Y - global.CameraView_Height / 2) * ResolutionY;

                                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->左平台-->信息：Mark1设置成功 X:") + global.leftParameter.CurMarkPoint1.X.ToString("f3") + " Y:" + global.leftParameter.CurMarkPoint1.Y.ToString("f3"));
                            }
                            else if (global.leftParameter.BaseMarkPoint1St && !global.leftParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.leftParameter.BaseMarkPoint2St = true;
                                global.leftParameter.CurMarkPoint2 = BaseMarkPoint;
                                //global.leftParameter.Score2 = Score;
                                //global.leftParameter.ImageMark2[MSINDEX] = (Bitmap)ho_ImageMark.Clone();
                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.leftParameter.BaseMarkPoint2[0].X = curpos - (global.leftParameter.BaseMarkPoint2[0].X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                                global.leftParameter.CurMarkPoint2.X = curpos + (global.leftParameter.CurMarkPoint2.X - global.CameraView_Width / 2) * ResolutionX;
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.leftParameter.BaseMarkPoint2[0].Y = curpos + (global.leftParameter.BaseMarkPoint2[0].Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                                global.leftParameter.CurMarkPoint2.Y = curpos + (global.leftParameter.CurMarkPoint2.Y - global.CameraView_Height / 2) * ResolutionY;
                                ds.Clear();
                                DataTable dataTable = new DataTable();
                                dataTable = global.leftParameter.dt.Clone();
                                for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                {
                                    dataTable = new DataTable();
                                    dataTable = global.leftParameter.dt.Clone();
                                    ds.Add(dataTable);
                                }
                                dataTable = new DataTable();
                                dataTable = global.leftParameter.dt.Clone();
                                int MI = 1;
                                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                {
                                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                                    {
                                        case 7:
                                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                                            {
                                                ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                MI++;
                                            }
                                            dataTable = new DataTable();
                                            dataTable = global.leftParameter.dt.Clone();
                                            break;
                                        default:
                                            dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                                            break;
                                    }
                                }
                                ds[MI - 1] = dataTable.Copy();
                                for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                {
                                    PointF pointF0 = new PointF();
                                    PointF pointF1 = new PointF();
                                    PointF pointF2 = new PointF();
                                    PointF curPointF0 = new PointF();
                                    PointF curPointF1 = new PointF();
                                    PointF curPointF2 = new PointF();
                                    switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 32:
                                        case 63:
                                        case 62:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        //case 32:
                                        //case 63:
                                        //case 62:
                                        //    try
                                        //    {
                                        //        pointF1.X = Convert.ToSingle(global.leftParameter.dt.Rows[i][7].ToString());
                                        //        pointF1.Y = Convert.ToSingle(global.leftParameter.dt.Rows[i][8].ToString());
                                        //        curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                        //        global.leftParameter.dt.Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                        //        global.leftParameter.dt.Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                        //    }
                                        //    catch { }
                                        //    break;
                                        case 2:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);

                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 4:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 5:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                    }
                                }
                                global.leftParameter.BaseMarkPoint1[MSINDEX].X = global.leftParameter.CurMarkPoint1.X;
                                global.leftParameter.BaseMarkPoint1[MSINDEX].Y = global.leftParameter.CurMarkPoint1.Y;
                                global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.leftParameter.CurMarkPoint2.X;
                                global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.leftParameter.CurMarkPoint2.Y;
                                if (ds.Count == 1)
                                {
                                    global.leftParameter.dt.Rows.Clear();
                                    global.leftParameter.dt = ds[0].Copy();
                                }
                                else
                                {
                                    global.leftParameter.dt.Rows.Clear();
                                    for (int i = 0; i < ds.Count; i++)
                                    {
                                        global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.leftParameter.BaseMarkPoint1[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.leftParameter.BaseMarkPoint2[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                        global.leftParameter.dt.Merge(ds[i]);
                                    }
                                    for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                    {
                                        global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                                    }
                                }
                                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->左平台-->信息：Mark2设置成功 X:") + global.leftParameter.CurMarkPoint2.X.ToString("f3") + " Y:" + global.leftParameter.CurMarkPoint2.Y.ToString("f3"));

                                this.Dispatcher.Invoke(() =>
                                {
                                    RefreshDataGridFun();
                                });
                                Bt_FixedPointSet_Click(null, null);
                                var timer1 = new System.Timers.Timer(1200);
                                timer1.AutoReset = false;
                                timer1.Elapsed += OnTimedEvent1;
                                timer1.Start();
                            }

                        }
                        else
                        {
                            Result = false;
                        }

                    }));
                }
                else if (global.CurrPlat.PlatName == 2)
                {

                    this.Dispatcher.BeginInvoke(new Action(() =>
                    {

                        if (result.Success)
                        {
                            BaseMarkPoint = result.LineCross;
                            if (!global.rightParameter.BaseMarkPoint1St && !global.rightParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.rightParameter.BaseMarkPoint1St = true;
                                global.rightParameter.CurMarkPoint1 = BaseMarkPoint;
                                //global.rightParameter.Score1 = Score;
                                //global.rightParameter.ImageMark1[MSINDEX] = (Bitmap)ho_ImageMark.Clone();
                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint1[0].X = curpos - (global.rightParameter.BaseMarkPoint1[0].X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                                if (global.systemParameter.DoubleSpindle)
                                {
                                    global.rightParameter.CurMarkPoint1.X = curpos - (global.rightParameter.CurMarkPoint1.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                else
                                {
                                    global.rightParameter.CurMarkPoint1.X = curpos + (global.rightParameter.CurMarkPoint1.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint1[0].Y = curpos + (global.rightParameter.BaseMarkPoint1[0].Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                                global.rightParameter.CurMarkPoint1.Y = curpos + (global.rightParameter.CurMarkPoint1.Y - global.CameraView_Height / 2) * ResolutionY;
                                //MainWindow.logger.Info(System.Windows.Application.Current.Resources["TARGET_MARK1_SET_RIGHT"] as string + global.rightParameter.CurMarkPoint1.X.ToString("f3") + " Y:" + global.rightParameter.CurMarkPoint1.Y.ToString("f3"));
                                Common.Common.WriteMessage(true, ThisFile, "ThreadFun", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->右平台-->信息：Mark1设置成功 X:") + global.rightParameter.CurMarkPoint1.X.ToString("f3") + " Y:" + global.rightParameter.CurMarkPoint1.Y.ToString("f3"));
                            }
                            else if (global.rightParameter.BaseMarkPoint1St && !global.rightParameter.BaseMarkPoint2St)
                            {
                                Result = true;
                                global.rightParameter.BaseMarkPoint2St = true;
                                global.rightParameter.CurMarkPoint2 = BaseMarkPoint;
                                //global.rightParameter.ImageMark2[MSINDEX] = (Bitmap)ho_ImageMark.Clone();
                                //global.rightParameter.Score2 = Score;
                                float curpos = 0;
                                int nAxis = global.CurrCut.AxisX;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint2[0].X = curpos - (global.rightParameter.BaseMarkPoint2[0].X - global.CameraView_Width / 2) * MainWindow.CameraView_ActualWidth / global.CameraView_Width;
                                if (global.systemParameter.DoubleSpindle)
                                {
                                    global.rightParameter.CurMarkPoint2.X = curpos - (global.rightParameter.CurMarkPoint2.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                else
                                {
                                    global.rightParameter.CurMarkPoint2.X = curpos + (global.rightParameter.CurMarkPoint2.X - global.CameraView_Width / 2) * ResolutionX;
                                }
                                nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                global.motion.GetPosition(nAxis, ref curpos, ref err);

                                //global.rightParameter.BaseMarkPoint2[0].Y = curpos + (global.rightParameter.BaseMarkPoint2[0].Y - global.CameraView_Height / 2) * MainWindow.CameraView_ActualHeight / global.CameraView_Height;
                                global.rightParameter.CurMarkPoint2.Y = curpos + (global.rightParameter.CurMarkPoint2.Y - global.CameraView_Height / 2) * ResolutionY;
                                ds.Clear();
                                DataTable dataTable = new DataTable();
                                dataTable = global.rightParameter.dt.Clone();
                                for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                {
                                    dataTable = new DataTable();
                                    dataTable = global.rightParameter.dt.Clone();
                                    ds.Add(dataTable);
                                }
                                dataTable = new DataTable();
                                dataTable = global.rightParameter.dt.Clone();
                                int MI = 1;
                                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                {
                                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                                    {
                                        case 7:
                                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                                            {
                                                ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                MI++;
                                            }
                                            dataTable = new DataTable();
                                            dataTable = global.rightParameter.dt.Clone();
                                            break;
                                        default:
                                            dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                                            break;
                                    }
                                }
                                ds[MI - 1] = dataTable.Copy();
                                for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                {
                                    PointF pointF0 = new PointF();
                                    PointF pointF1 = new PointF();
                                    PointF pointF2 = new PointF();
                                    PointF curPointF0 = new PointF();
                                    PointF curPointF1 = new PointF();
                                    PointF curPointF2 = new PointF();
                                    switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                    {
                                        case 1:
                                        case 31:
                                        case 61:
                                        case 32:
                                        case 63:
                                        case 62:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 2:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);

                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 4:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                        case 5:
                                            try
                                            {
                                                pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                            }
                                            catch { }
                                            break;
                                    }
                                }
                                global.rightParameter.BaseMarkPoint1[MSINDEX].X = global.rightParameter.CurMarkPoint1.X;
                                global.rightParameter.BaseMarkPoint1[MSINDEX].Y = global.rightParameter.CurMarkPoint1.Y;
                                global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.rightParameter.CurMarkPoint2.X;
                                global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.rightParameter.CurMarkPoint2.Y;
                                if (ds.Count == 1)
                                {
                                    global.rightParameter.dt.Rows.Clear();
                                    global.rightParameter.dt = ds[0].Copy();
                                }
                                else
                                {
                                    global.rightParameter.dt.Rows.Clear();
                                    for (int i = 0; i < ds.Count; i++)
                                    {
                                        global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.rightParameter.BaseMarkPoint1[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.rightParameter.BaseMarkPoint2[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                        global.rightParameter.dt.Merge(ds[i]);
                                    }
                                    for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                    {
                                        global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                                    }
                                }
                                Common.Common.WriteMessage(true, ThisFile, "Seach edge on board", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定-->右平台-->信息：Mark2设置成功 X:") + global.rightParameter.CurMarkPoint2.X.ToString("f3") + " Y:" + global.rightParameter.CurMarkPoint2.Y.ToString("f3"));

                                this.Dispatcher.Invoke(() =>
                                {
                                    RefreshDataGridFun();
                                });
                                Bt_FixedPointSet_Click(null, null);

                            }
                        }
                        else
                        {
                            Result = false;
                            Common.Common.WriteMessage(false, ThisFile, "Seach edge on board", (int)SystemErr.Err_SYSTEM_SET_MARK_FAIL, Lang.T("操作:") + Lang.T("靶标/定点设定右平台信息：Mark设置失败"));
                        }


                    }));


                }
            }
            catch (Exception ep)
            {
                // 错误码待定
                Common.Common.WriteMessage(true, ThisFile, "Seach edge on board", (int)SystemErr.Err_None, "-->" + ep.Message);

                Result = false;

                return;
            }
            finally
            {


            }
            //result.Dispose();


        }



        /// <summary>
        /// 标靶设置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_FixedPointSet_Click(object sender, RoutedEventArgs e)
        {
            Bt_FixedPointSet.Focusable = true;
            Tb_Similarity.Focusable = false;
            Bt_FixedPointSet.Focusable = false;
            VisualParametersPopup.IsOpen = false;

            MainWindow.cameraPage.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (MainWindow.cameraPage.lineA.Visibility == Visibility.Visible)
                    MainWindow.cameraPage.ShowMarkDoubleLine(null, null, false);

            }));
            if (status1 == 2)
            {
                status1 = 1;
                Bt_FixedPointSet.Style = FindResource("ButtonStyle9") as Style;
                MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_TopAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_TopReduce.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_ButtonAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_ButtonReduce.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_LeftAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_LeftReduce.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_RightAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_RightReduce.Visibility = Visibility.Hidden;
                Btn_VisualParameters.IsEnabled = true;
                global.leftParameter.BtSt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                global.rightParameter.BtSt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;

                Btn_Fixtaking.IsEnabled = true;
                Btn_LeftTarget1.IsEnabled = true;
                Btn_FoolProof.IsEnabled = true;
                Btn_All.IsEnabled = true;
                Btn_Alter.IsEnabled = true;
                //单mark点时变更按钮置灰,且mark组选择隐藏
                if ((global.CurrPlat.PlatName == 1&& global.leftParameter.Workpiece == 1)||
                    (global.CurrPlat.PlatName == 2 && global.rightParameter.Workpiece == 1))
                {
                    Btn_Alter.IsEnabled = false;
                    Tb_MarkGroupSelect.Visibility = Visibility.Hidden;
                    Cb_MarkGroupSelect.Visibility = Visibility.Hidden;
                }

                //Btn_Alter.IsEnabled = true;                Cb_MuchMark.IsEnabled = true;
                Btn_MuchMarkMake.IsEnabled = true;
                Btn_MuchMarkMake.IsEnabled = true;
                //Cb_MarkGroupSelect.IsEnabled = true;
                myGrid.IsEnabled = true; if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定左平台信息：松开"));

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定右平台信息：松开"));

                STOP = true;
                //    PositionOnBoardEdge_Debug();


            }
            else
            {
                status1 = 2;
                Bt_FixedPointSet.Style = FindResource("ButtonStyle15") as Style;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.BtSt = 1;
                    global.leftParameter.BaseMarkPoint1St = false;
                    global.leftParameter.BaseMarkPoint2St = false;
                    global.leftParameter.KeySt = -1;
                    if (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                    {
                        MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                    }
                    //if (global.leftParameter.markType == Seprays.Model.MarkSearchType.FinfBoard)
                    //{
                    //    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;

                    //}

                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.BtSt = 1;
                    global.rightParameter.BaseMarkPoint1St = false;
                    global.rightParameter.BaseMarkPoint2St = false;
                    global.rightParameter.KeySt = -1;
                    if (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                    {
                        MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                    }
                }
                Btn_Fixtaking.IsEnabled = false;
                Btn_LeftTarget1.IsEnabled = false;
                Btn_All.IsEnabled = false;
                Btn_FoolProof.IsEnabled = false;
                Btn_VisualParameters.IsEnabled = false;
                Btn_Alter.IsEnabled = false;
                Cb_MuchMark.IsEnabled = false;
                Btn_MuchMarkMake.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                myGrid.IsEnabled = false;
                if (global.CurrPlat.PlatName == 1)
                {
                    MainWindow.cameraPage.rect1.Width = global.leftParameter.RestrictedArea;
                    MainWindow.cameraPage.rect1.Height = global.leftParameter.RestrictedArea;
                }
                else
                {
                    MainWindow.cameraPage.rect1.Width = global.rightParameter.RestrictedArea;
                    MainWindow.cameraPage.rect1.Height = global.rightParameter.RestrictedArea;
                }

                MainWindow.cameraPage.rect.Width = MainWindow.cameraPage.rect1.Width - 80;
                MainWindow.cameraPage.rect.Height = MainWindow.cameraPage.rect1.Height - 80;
                MainWindow.cameraPage.ellipse1.Width = MainWindow.cameraPage.rect1.Width - 80;
                MainWindow.cameraPage.ellipse1.Height = MainWindow.cameraPage.rect1.Height - 80;
                if (global.leftParameter.markType == Seprays.Model.MarkSearchType.FinfBoard)
                {
                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                    MainWindow.cameraPage.SetrectVisiblity(false);
                    MainWindow.cameraPage.Setrect1Visiblity(false);
                }
                else
                {
                    MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                    MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;
                    MainWindow.cameraPage.SetrectVisiblity(true);

                    MainWindow.cameraPage.Setrect1Visiblity(true);
                }

                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);

                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;




                Canvas.SetLeft(MainWindow.cameraPage.Bt_TopAdd, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopAdd.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_TopAdd, 0);
                MainWindow.cameraPage.Bt_TopAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_TopReduce, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopReduce.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_TopReduce, MainWindow.cameraPage.Bt_TopAdd.Height);
                MainWindow.cameraPage.Bt_TopReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_ButtonAdd, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopAdd.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_ButtonAdd, MainWindow.cameraPage.canvas.Height - MainWindow.cameraPage.Bt_ButtonAdd.Height);
                MainWindow.cameraPage.Bt_ButtonAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_ButtonReduce, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopReduce.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_ButtonReduce, MainWindow.cameraPage.canvas.Height - MainWindow.cameraPage.Bt_ButtonAdd.Height - MainWindow.cameraPage.Bt_ButtonReduce.Height);
                MainWindow.cameraPage.Bt_ButtonReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_LeftAdd, 0);
                Canvas.SetTop(MainWindow.cameraPage.Bt_LeftAdd, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_LeftAdd.Height / 2);
                MainWindow.cameraPage.Bt_LeftAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_LeftReduce, MainWindow.cameraPage.Bt_LeftReduce.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_LeftReduce, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_LeftReduce.Height / 2);
                MainWindow.cameraPage.Bt_LeftReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_RightAdd, MainWindow.cameraPage.canvas.Width - MainWindow.cameraPage.Bt_RightAdd.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_RightAdd, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_RightAdd.Height / 2);
                MainWindow.cameraPage.Bt_RightAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_RightReduce, MainWindow.cameraPage.canvas.Width - MainWindow.cameraPage.Bt_RightAdd.Width - MainWindow.cameraPage.Bt_RightReduce.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_RightReduce, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_RightReduce.Height / 2);
                MainWindow.cameraPage.Bt_RightReduce.Visibility = Visibility.Visible;

                STOP = false;
                Thread Camera1Thread = new Thread(new ThreadStart(GetImageThreadFun));
                Camera1Thread.IsBackground = true;
                Camera1Thread.Start();

                this.Dispatcher.BeginInvoke(new Action(() =>
                {
                    MainWindow.cameraPage.canvas.Focusable = true;
                    Keyboard.Focus(MainWindow.cameraPage.canvas);
                }),DispatcherPriority.Input);

                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定左平台信息：松开"));

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定右平台信息：松开"));

            }
        }
        public void GetImageThreadFun()
        {
            while (!STOP)
            {
                Bitmap ho_Image = null;
                try
                {
                    //Thread.Sleep(SystemCofigXml.findMarkWait);
                    MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                    if (global.CurrPlat.PlatName == 1)
                    {
                        switch (global.leftParameter.BtSt)
                        {
                            case 1:
                                if (global.leftParameter.KeySt == 1)
                                {
                                    global.leftParameter.KeySt = -1;

                                    if (!global.leftParameter.BaseMarkPoint1St && !global.leftParameter.BaseMarkPoint2St)
                                    {
                                        ThreadParam threadParam = new ThreadParam();
                                        //图片 
                                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            //控件容器大小
                                            threadParam.rectangleView.X = 0;
                                            threadParam.rectangleView.Y = 0;
                                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                            //图片相对容器坐标
                                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                            //搜索区域
                                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;
                                            global.leftParameter.BaseMarkRect1[MSINDEX] = threadParam.rectangle;
                                            if (global.leftParameter.SearchRectangle1 == null)
                                            {
                                                global.leftParameter.SearchRectangle1 = new MyRect[16];
                                            }
                                            global.leftParameter.SearchRectangle1[MSINDEX] = threadParam.SerachRectangle;
                                            if (global.leftParameter.CircleRadius1 == null)
                                            {
                                                global.leftParameter.CircleRadius1 = new float[16];
                                            }
                                            global.leftParameter.CircleRadius1[MSINDEX] = threadParam.rectangle.Width / 2;

                                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                            Thread thread = new Thread(ThreadFun);
                                            thread.IsBackground = true;
                                            thread.Start(threadParam);
                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                        }));

                                    }
                                    else if (global.leftParameter.BaseMarkPoint1St && !global.leftParameter.BaseMarkPoint2St)
                                    {
                                        ThreadParam threadParam = new ThreadParam();
                                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            threadParam.rectangleView.X = 0;
                                            threadParam.rectangleView.Y = 0;
                                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                            //截取区域
                                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                            //搜索区域
                                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;
                                            if (global.leftParameter.SearchRectangle2 == null)
                                            {
                                                global.leftParameter.SearchRectangle2 = new MyRect[16];
                                            }
                                            global.leftParameter.SearchRectangle2[MSINDEX] = threadParam.SerachRectangle;
                                            if (global.leftParameter.CircleRadius2 == null)
                                            {
                                                global.leftParameter.CircleRadius2 = new float[16];
                                            }
                                            global.leftParameter.CircleRadius2[MSINDEX] = threadParam.rectangle.Width / 2;
                                            global.leftParameter.BaseMarkRect2[MSINDEX] = threadParam.rectangle;
                                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                            Thread thread = new Thread(ThreadFun);
                                            thread.IsBackground = true;
                                            thread.Start(threadParam);
                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                        }));

                                    }
                                }
                                break;
                            case 5:
                                if (global.leftParameter.KeySt == 1)
                                {
                                    global.leftParameter.KeySt = -1;
                                    ThreadParam threadParam = new ThreadParam();
                                    threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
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
                                        if (global.leftParameter.SearchRectangle3 == null)
                                        {
                                            global.leftParameter.SearchRectangle3 = new MyRect();
                                        }
                                        global.leftParameter.SearchRectangle3 = threadParam.SerachRectangle;
                                        global.leftParameter.CircleRadius3 = threadParam.rectangle.Width / 2;
                                        global.leftParameter.FoolMarkRect = threadParam.rectangle;
                                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                        Thread thread = new Thread(ThreadFunFool);
                                        thread.IsBackground = true;
                                        thread.Start(threadParam);
                                        Thread threadStatus = new Thread(ThreadStatusFun);
                                        threadStatus.IsBackground = true;
                                        threadStatus.Start();
                                    }));

                                }
                                break;
                        }
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        switch (global.rightParameter.BtSt)
                        {
                            case 1:
                                if (global.rightParameter.KeySt == 1)
                                {
                                    global.rightParameter.KeySt = -1;
                                    if (!global.rightParameter.BaseMarkPoint1St && !global.rightParameter.BaseMarkPoint2St)
                                    {
                                        ThreadParam threadParam = new ThreadParam();
                                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            threadParam.rectangleView.X = 0;
                                            threadParam.rectangleView.Y = 0;
                                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                            //mark点截取区域
                                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                            //搜索区域
                                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;
                                            global.rightParameter.BaseMarkRect1[MSINDEX] = threadParam.rectangle;
                                            if (global.rightParameter.SearchRectangle1 == null)
                                            {
                                                global.rightParameter.SearchRectangle1 = new MyRect[16];
                                            }
                                            global.rightParameter.SearchRectangle1[MSINDEX] = threadParam.SerachRectangle;
                                            if (global.rightParameter.CircleRadius1 == null)
                                            {
                                                global.rightParameter.CircleRadius1 = new float[16];
                                            }
                                            global.rightParameter.CircleRadius1[MSINDEX] = threadParam.rectangle.Width / 2;
                                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                            Thread thread = new Thread(ThreadFun);
                                            thread.IsBackground = true;
                                            thread.Start(threadParam);
                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                        }));
                                    }
                                    else if (global.rightParameter.BaseMarkPoint1St && !global.rightParameter.BaseMarkPoint2St)
                                    {
                                        ThreadParam threadParam = new ThreadParam();
                                        threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            //图片控件容器大小
                                            threadParam.rectangleView.X = 0;
                                            threadParam.rectangleView.Y = 0;
                                            threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                            //mark点截取区域
                                            threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                            threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                            //搜索区域
                                            threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                            threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                            threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                            threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                            if (global.rightParameter.SearchRectangle2 == null)
                                            {
                                                global.rightParameter.SearchRectangle2 = new MyRect[16];
                                            }
                                            if (global.rightParameter.CircleRadius2 == null)
                                            {
                                                global.rightParameter.CircleRadius2 = new float[16];
                                            }

                                            global.rightParameter.BaseMarkRect2[MSINDEX] = threadParam.rectangle;
                                            global.rightParameter.SearchRectangle2[MSINDEX] = threadParam.SerachRectangle;
                                            global.rightParameter.CircleRadius2[MSINDEX] = threadParam.rectangle.Width / 2;

                                            threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                            threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                            Thread thread = new Thread(ThreadFun);
                                            thread.IsBackground = true;
                                            thread.Start(threadParam);
                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                        }));

                                    }
                                }
                                break;

                            case 5:
                                if (global.rightParameter.KeySt == 1)
                                {
                                    global.rightParameter.KeySt = -1;
                                    ThreadParam threadParam = new ThreadParam();
                                    threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                    this.Dispatcher.BeginInvoke(new Action(() =>
                                    {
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
                                        if (global.rightParameter.SearchRectangle3 == null)
                                        {
                                            global.rightParameter.SearchRectangle3 = new MyRect();
                                        }
                                        global.rightParameter.SearchRectangle3 = threadParam.SerachRectangle;
                                        global.rightParameter.CircleRadius3 = threadParam.rectangle.Width / 2;
                                        global.rightParameter.FoolMarkRect = threadParam.rectangle;
                                        global.rightParameter.FoolMarkRect = threadParam.rectangle;
                                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                        Thread thread = new Thread(ThreadFunFool);
                                        thread.IsBackground = true;
                                        thread.Start(threadParam);
                                        Thread threadStatus = new Thread(ThreadStatusFun);
                                        threadStatus.IsBackground = true;
                                        threadStatus.Start();
                                    }));

                                }
                                break;
                        }
                    }

                    //if (ho_Image != null)
                    //{
                    //    ho_Image.Dispose();
                    //}
                    //Thread.Sleep(40);
                }
                catch (Exception ex)
                {
                    MyLog.ErrLog(" ERR:" + ex);
                    Thread.Sleep(200);
                }
                finally
                {
                    ho_Image?.Dispose();
                }
                Thread.Sleep(40);

            }
        }

        private void Tb_Similarity_PreviewTextInput(object sender, TextCompositionEventArgs e)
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

        private void Tb_Similarity_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Tb_Similarity.Focusable = true;
        }

        private void border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Tb_Similarity.Focusable = false;
        }

        private bool MoveToCameraFocalDistance(bool status ,ref int MoErr)
        {
            try
            {

                global.CurrCut.MoveToCameraFocalDistance(status, false, ref MoErr);
                if (MoErr != 0)
                    return false;
                return true;
            }
            catch
            {
                MessageBox.Show(Lang.T("Z轴异常！\r\n请检查参数。"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return false;
        }

        //检查是否需要抬升Z轴
        private void IsUpZAxis()
        {
            //移动XY前先抬升Z轴到对焦位，Z2轴到安全位
            float cameraFocalDistance = 0;
            float pos = 0;
            float pos2 = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                cameraFocalDistance = global.leftParameter.CameraFocalDistance;
            }
            else
            {
                cameraFocalDistance = global.rightParameter.CameraFocalDistance;
            }

            global.motion.GetPosition(global.CurrCut.AxisZ, ref pos, ref MoErr);
            if (global.CurrCut.AxisZ2 != -1)
            {
                global.motion.GetPosition(global.CurrCut.AxisZ2, ref pos2, ref MoErr);
            }

            if (Math.Abs(pos - cameraFocalDistance) > 0.1f)
            {
                global.motion.Move(global.CurrCut.AxisZ, cameraFocalDistance, true, ref MoErr);
                global.motion.WaitAxis(global.CurrCut.AxisZ, cameraFocalDistance, 0.1f, ref MoErr);
            }
            if (global.CurrCut.AxisZ2 != -1 && Math.Abs(pos2 - global.systemParameter.SafeZ2) > 0.1f)
            {
                global.motion.Move(global.CurrCut.AxisZ2, global.systemParameter.SafeZ2, true, ref MoErr);
                global.motion.WaitAxis(global.CurrCut.AxisZ2, global.systemParameter.SafeZ2, 0.1f, ref MoErr);
            }
        }

        private void Btn_Left1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IsUpZAxis();
                Button Btn_Left = sender as Button;
                Btn_Left.Focusable = false;
                string[] name = Btn_Left.Name.Split(new string[] { "Left" }, StringSplitOptions.RemoveEmptyEntries);
                int index = Convert.ToInt32(name[1]);
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.leftParameter.BaseMarkPoint1[index / 2].X == 0)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    }
                    else
                    {
                        if (global.motion.Handle != (IntPtr)0)
                        {

                            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist = { global.leftParameter.BaseMarkPoint1[index / 2].X, global.leftParameter.BaseMarkPoint1[index / 2].Y };
                            global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                            if(MoErr !=0) goto ERR;

                        }
                        else
                        {
                            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.rightParameter.BaseMarkPoint1[index / 2].X == 0)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    }
                    else
                    {
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist = { global.rightParameter.BaseMarkPoint1[index / 2].X, global.rightParameter.BaseMarkPoint1[index / 2].Y };
                            global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                            if (MoErr != 0) goto ERR;

                        }
                        else
                        {
                            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                        }
                    }
                }
                if (Cb_MarkGroupSelect.SelectedIndex != (index / 2))
                {
                    Cb_MarkGroupSelect.SelectedIndex = (index / 2);
                }
                return;
                ERR:
                msg = Common.Common.GetErrDescription(MoErr);
                if (!string.IsNullOrEmpty(msg))
                    Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
            catch
            { }

        }

        private void Btn_Left2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IsUpZAxis();
                Button Btn_Left = sender as Button;
                Btn_Left.Focusable = false;
                string[] name = Btn_Left.Name.Split(new string[] { "Left" }, StringSplitOptions.RemoveEmptyEntries);
                int index = Convert.ToInt32(name[1]);
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.leftParameter.BaseMarkPoint2[index / 2 - 1].X == 0)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    }
                    else
                    {
                        if (global.motion.Handle != (IntPtr)0)
                        {
                            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist = { global.leftParameter.BaseMarkPoint2[index / 2 - 1].X, global.leftParameter.BaseMarkPoint2[index / 2 - 1].Y };
                            global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                            if (MoErr != 0) goto ERR;
                        }
                        else
                        {
                            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                        }
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (global.rightParameter.BaseMarkPoint2[index / 2 - 1].X == 0)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    }
                    else
                    {
                        if (global.motion.Handle != (IntPtr)0)
                        {

                            int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                            float[] poslist = { global.rightParameter.BaseMarkPoint2[index / 2 - 1].X, global.rightParameter.BaseMarkPoint2[index / 2 - 1].Y };

                            global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                            if (MoErr != 0) goto ERR;
                        }
                        else
                        {
                            MessageBox.Show(Lang.T("控制器链接失败，请检测IP地址!"), Lang.T("警告"));
                        }
                    }
                }
                if (Cb_MarkGroupSelect.SelectedIndex != ((index / 2) - 1))
                {
                    Cb_MarkGroupSelect.SelectedIndex = ((index / 2) - 1);
                }
                return;
            ERR:
                msg = Common.Common.GetErrDescription(MoErr);
                if (!string.IsNullOrEmpty(msg))
                    Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
            catch { }
        }
        //是否启用键盘方向键
        bool bkeyIsEnable = true;
        /// <summary>
        /// 标靶测试
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_LeftTarget1_Click(object sender, RoutedEventArgs e)
        {
            VisualParametersPopup.IsOpen = false;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.ImageMark1 == null || global.leftParameter.ImageMark1[MSINDEX] == null ||
                    global.leftParameter.ImageMark2 == null || global.leftParameter.ImageMark2[MSINDEX] == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }
            else
            {
                if (global.rightParameter.ImageMark1 == null || global.rightParameter.ImageMark1[MSINDEX] == null ||
                   global.rightParameter.ImageMark2 == null || global.rightParameter.ImageMark2[MSINDEX] == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }
            Run = true;
            bkeyIsEnable = false;
            //global.isKeyUnEnable = true;
            Btn_LeftTarget1.Focusable = false;
            Btn_LeftTarget1.IsEnabled = false;
            Btn_Fixtaking.IsEnabled = false;
            Bt_FixedPointSet.IsEnabled = false;
            Btn_Left1.IsEnabled = false;
            Btn_Left2.IsEnabled = false;
            Btn_All.IsEnabled = false;
            Btn_FoolProof.IsEnabled = false;
            Btn_VisualParameters.IsEnabled = false;
            Cb_MarkGroupSelect.IsEnabled = false;

            Btn_Alter.IsEnabled = false;
            Cb_MuchMark.IsEnabled = false;
            Btn_MuchMarkMake.IsEnabled = false; Btn_Left3.IsEnabled = false;
            Btn_Left4.IsEnabled = false;
            Btn_Left5.IsEnabled = false;
            Btn_Left6.IsEnabled = false;
            Btn_Left7.IsEnabled = false;
            Btn_Left8.IsEnabled = false;
            Btn_Left9.IsEnabled = false;
            Btn_Left10.IsEnabled = false;
            Btn_Left11.IsEnabled = false;
            Btn_Left12.IsEnabled = false;
            Btn_Left13.IsEnabled = false;
            Btn_Left14.IsEnabled = false;
            Btn_Left15.IsEnabled = false;
            Btn_Left16.IsEnabled = false;
            Btn_Left17.IsEnabled = false;
            Btn_Left18.IsEnabled = false;
            Btn_Left19.IsEnabled = false;
            Btn_Left20.IsEnabled = false;
            Btn_Left21.IsEnabled = false;
            Btn_Left22.IsEnabled = false;
            Btn_Left23.IsEnabled = false;
            Btn_Left24.IsEnabled = false;
            Btn_Left25.IsEnabled = false;
            Btn_Left26.IsEnabled = false;
            Btn_Left27.IsEnabled = false;
            Btn_Left28.IsEnabled = false;
            Btn_Left29.IsEnabled = false;
            Btn_Left30.IsEnabled = false;
            Btn_Left31.IsEnabled = false;
            Btn_Left32.IsEnabled = false;
            Btn_FoolProof_Test.IsEnabled = false;
            Btn_FoolProof_Move.IsEnabled = false;
            MarkIndex = 0;
            CurMarkIndex = 0;
            Thread markTestTread = new Thread(MarkTestTreadFun);
            markTestTread.IsBackground = true;
            markTestTread.Start();
        }

        int status2 = 1;
        /// <summary>
        /// 定点修正
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_Fixtaking_Click(object sender, RoutedEventArgs e)
        {
            Tb_Similarity.Focusable = false;
            Btn_Fixtaking.Focusable = false;
            VisualParametersPopup.IsOpen = false;
            if (status2 == 2)
            {
                status2 = 1;
                Shot = false;
                FSTEP = 200;
                MarkRun = false;

                MainWindow.cameraPage.SetDirecBtnVisual(false);
                global.leftParameter.BtSt = -1;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
                global.rightParameter.BtSt = -1;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;

                Btn_Fixtaking.Focusable = true;
                Tb_Similarity.Focusable = true;
                Btn_VisualParameters.IsEnabled = true;
                Btn_Fixtaking.IsEnabled = true;
                Btn_LeftTarget1.IsEnabled = true;
                Bt_FixedPointSet.IsEnabled = true;
                Btn_Left1.IsEnabled = true;
                Btn_Left2.IsEnabled = true;
                Btn_All.IsEnabled = true;
                Btn_Alter.IsEnabled = true;
                SingleMarkUIEnabled();
                Btn_FoolProof.IsEnabled = true;
                Btn_MuchMarkMake.IsEnabled = true;
                Cb_MuchMark.IsEnabled = true;
                Btn_FoolProof_Move.IsEnabled = true;
                Btn_FoolProof_Test.IsEnabled = true;
                Cb_MarkGroupSelect.IsEnabled = true;
                myGrid.IsEnabled = true;
                bkeyIsEnable = true;
                //global.isKeyUnEnable = false;
                Run = false;
                MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;

                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("定点设定左平台信息：松开"));

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("定点设定右平台信息：松开"));
            }
            else
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    if (global.leftParameter.ImageMark1 == null || global.leftParameter.ImageMark1[MSINDEX] == null ||
                        global.leftParameter.ImageMark2 == null || global.leftParameter.ImageMark2[MSINDEX] == null)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                        return;
                    }
                }
                else
                {
                    if (global.rightParameter.ImageMark1 == null || global.rightParameter.ImageMark1[MSINDEX] == null ||
                       global.rightParameter.ImageMark2 == null || global.rightParameter.ImageMark2[MSINDEX] == null)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                        return;
                    }
                }
                status2 = 2;
                Run = true;
                Btn_VisualParameters.IsEnabled = false;
                Btn_Fixtaking.Focusable = false;
                Btn_LeftTarget1.IsEnabled = false;
                Bt_FixedPointSet.IsEnabled = false;
                Btn_Left1.IsEnabled = false;
                Btn_Left2.IsEnabled = false;
                Btn_All.IsEnabled = false;
                Btn_Alter.IsEnabled = false;
                Btn_MuchMarkMake.IsEnabled = false;
                Btn_FoolProof.IsEnabled = false;
                Cb_MuchMark.IsEnabled = false;
                Btn_FoolProof_Move.IsEnabled = false;
                Btn_FoolProof_Test.IsEnabled = false;
                Cb_MarkGroupSelect.IsEnabled = false;
                myGrid.IsEnabled = false;
                MarkIndex = 0;
                CurMarkIndex = 0;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.BtSt = 2;
                    global.leftParameter.BaseMarkPoint1St = false;
                    global.leftParameter.BaseMarkPoint2St = false;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.BtSt = 2;
                    global.rightParameter.BaseMarkPoint1St = false;
                    global.rightParameter.BaseMarkPoint2St = false;
                }
                MainWindow.cameraPage.SetrectVisiblity(true);
                MainWindow.cameraPage.Setrect1Visiblity(true);
                MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_TopAdd, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopAdd.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_TopAdd, 0);
                MainWindow.cameraPage.Bt_TopAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_TopReduce, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopReduce.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_TopReduce, MainWindow.cameraPage.Bt_TopAdd.Height);
                MainWindow.cameraPage.Bt_TopReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_ButtonAdd, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopAdd.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_ButtonAdd, MainWindow.cameraPage.canvas.Height - MainWindow.cameraPage.Bt_ButtonAdd.Height);
                MainWindow.cameraPage.Bt_ButtonAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_ButtonReduce, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopReduce.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_ButtonReduce, MainWindow.cameraPage.canvas.Height - MainWindow.cameraPage.Bt_ButtonAdd.Height - MainWindow.cameraPage.Bt_ButtonReduce.Height);
                MainWindow.cameraPage.Bt_ButtonReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_LeftAdd, 0);
                Canvas.SetTop(MainWindow.cameraPage.Bt_LeftAdd, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_LeftAdd.Height / 2);
                MainWindow.cameraPage.Bt_LeftAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_LeftReduce, MainWindow.cameraPage.Bt_LeftReduce.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_LeftReduce, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_LeftReduce.Height / 2);
                MainWindow.cameraPage.Bt_LeftReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_RightAdd, MainWindow.cameraPage.canvas.Width - MainWindow.cameraPage.Bt_RightAdd.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_RightAdd, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_RightAdd.Height / 2);
                MainWindow.cameraPage.Bt_RightAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_RightReduce, MainWindow.cameraPage.canvas.Width - MainWindow.cameraPage.Bt_RightAdd.Width - MainWindow.cameraPage.Bt_RightReduce.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_RightReduce, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_RightReduce.Height / 2);
                MainWindow.cameraPage.Bt_RightReduce.Visibility = Visibility.Visible;

                Thread FixtakingTread = new Thread(FixtakingTreadFun);
                FixtakingTread.IsBackground = true;
                FixtakingTread.Start();
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("定点设定左平台信息：松开"));

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("定点设定右平台信息：松开"));
            }
        }
        /// <summary>
        /// 定点修正逻辑
        /// </summary>
        /// <param name="ob"></param>
        private void FixtakingTreadFun(object ob)
        {
            int nAxis = 0;
            MarkRun = true;
            FSTEP = 0;
            bool runstate = false;
            string msg = "";
            float curpos = 0;
            int OSTEP = 0;
            int err = 0;
            int width = 0;
            int heigth = 0;
            Bitmap ho_ImageMark = null;
            try
            {
                while (MarkRun)
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        Cb_MarkGroupSelect.SelectedIndex = MSINDEX;
                    });
                    Thread.Sleep(80);


                    switch (FSTEP)
                    {
                        case 0:
                            MoveToCameraFocalDistance(true,ref MoErr);
                            if (MoErr != 0)
                                goto ERR;
                            FSTEP = 1;
                            break;
                        case 1:
                            nAxis = global.CurrCut.AxisZ;
                            runstate = false;
                            curpos = 0;
                            global.motion.IsStop(nAxis, ref runstate, ref err);
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
                            if (runstate)
                            {
                                float dst = 0;
                                if (global.CurrPlat.PlatName == 1)
                                    dst = global.leftParameter.CameraFocalDistance;
                                else if (global.CurrPlat.PlatName == 2)
                                    dst = global.rightParameter.CameraFocalDistance;
                                if (curpos > dst - 0.1 && curpos < dst + 0.1)
                                {
                                    FSTEP = 2;
                                }
                                else
                                {
                                    msg = Lang.T("Z轴没有移动到焦点位置！");
                                    OSTEP = FSTEP;
                                    FSTEP = 100;
                                }
                            }
                            break;
                        case 2:
                            if (global.CurrPlat.PlatName == 1)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                    float[] poslist = { global.leftParameter.BaseMarkPoint1[MSINDEX].X, global.leftParameter.BaseMarkPoint1[MSINDEX].Y };

                                    global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                    if (MoErr != 0)
                                        goto ERR;
                                }
                                else
                                {
                                    //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                    msg = Lang.T("控制器链接失败，请检测IP地址!");
                                    OSTEP = FSTEP;
                                    FSTEP = 100;
                                    break;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {

                                    int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                    float[] poslist = { global.rightParameter.BaseMarkPoint1[MSINDEX].X, global.rightParameter.BaseMarkPoint1[MSINDEX].Y };
                                    global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                    if (MoErr != 0)
                                        goto ERR;
                                }
                                else
                                {
                                    //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                    msg = Lang.T("控制器链接失败，请检测IP地址!");
                                    OSTEP = FSTEP;
                                    FSTEP = 100;
                                    break;
                                }
                            }
                            FSTEP = 3;
                            break;
                        case 3:
                            runstate = false;
                            global.motion.IsStop(global.CurrCut.AxisX, ref runstate, ref err);
                            if (runstate)
                            {
                                float[] curpos3 = new float[2];
                                global.motion.GetPosition(global.CurrCut.AxisX, ref curpos3[0], ref err);

                                if (global.CurrPlat.PlatName == 1)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos3[1], ref err);

                                    if (curpos3[0] > global.leftParameter.BaseMarkPoint1[MSINDEX].X - 0.1 && curpos3[0] < global.leftParameter.BaseMarkPoint1[MSINDEX].X + 0.1 && curpos3[1] > global.leftParameter.BaseMarkPoint1[MSINDEX].Y - 0.1 && curpos3[1] < global.leftParameter.BaseMarkPoint1[MSINDEX].Y + 0.1)
                                    {
                                        ho_ImageMark = (Bitmap)global.leftParameter.ImageMark1[MSINDEX].Clone();
                                        width = ho_ImageMark.Width;
                                        heigth = ho_ImageMark.Height;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                            MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                            if (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                            {
                                                MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                            }
                                        }));
                                        FSTEP = 4;
                                    }
                                    else
                                    {
                                        msg = Lang.T("X轴Y1轴移动不到位，请尝试复归操作");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos3[1], ref err);

                                    if (curpos3[0] > global.rightParameter.BaseMarkPoint1[MSINDEX].X - 0.1 && curpos3[0] < global.rightParameter.BaseMarkPoint1[MSINDEX].X + 0.1 && curpos3[1] > global.rightParameter.BaseMarkPoint1[MSINDEX].Y - 0.1 && curpos3[1] < global.rightParameter.BaseMarkPoint1[MSINDEX].Y + 0.1)
                                    {
                                        ho_ImageMark = (Bitmap)global.rightParameter.ImageMark1[MSINDEX].Clone();
                                        width = ho_ImageMark.Width;
                                        heigth = ho_ImageMark.Height;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                            MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                            if (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                            {
                                                MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                            }
                                        }));
                                        FSTEP = 4;
                                    }
                                    else
                                    {
                                        msg = Lang.T("X轴Y2轴移动不到位，请尝试复归操作");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                            }
                            break;
                        case 4:
                            if (global.leftParameter.KeySt == 1)
                            {
                                global.leftParameter.KeySt = -1;
                                switch (global.leftParameter.BtSt)
                                {
                                    case 2:

                                        try
                                        {
                                            Bitmap ho_Image = null;
                                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                                            ThreadParam threadParam = new ThreadParam();
                                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                            if (ho_Image != null)
                                            {
                                                ho_Image.Dispose();

                                            }

                                            this.Dispatcher.Invoke(new Action(() =>
                                            {
                                                //控件容器大小
                                                threadParam.rectangleView.X = 0;
                                                threadParam.rectangleView.Y = 0;
                                                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                                //图片相对容器坐标
                                                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                                //搜索区域
                                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                                threadParam.CurMarkIndex = 1;
                                            }));
                                            if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                                            {
                                                FSTEP = 5;
                                            }
                                            else
                                            {
                                                msg = Lang.T("Mark点寻找失败！");
                                                OSTEP = FSTEP;
                                                MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                                                FSTEP = 4;
                                                if (threadParam.ho_Image != null)
                                                {
                                                    threadParam.ho_Image.Dispose();

                                                }
                                                break;
                                            }

                                        }
                                        catch { }
                                        Thread threadStatus = new Thread(ThreadStatusFun);
                                        threadStatus.IsBackground = true;
                                        threadStatus.Start();
                                        Result = true;
                                        var timer = new System.Timers.Timer(500);
                                        timer.AutoReset = false;
                                        timer.Elapsed += OnTimedEvent;
                                        timer.Start();
                                        //Shot = false;
                                        //CurMarkIndex = 0;
                                        Thread.Sleep(600);
                                        FSTEP = 5;
                                        break;
                                }
                            }
                            else if (global.rightParameter.KeySt == 1)
                            {
                                global.rightParameter.KeySt = -1;
                                switch (global.rightParameter.BtSt)
                                {
                                    case 2:
                                        try
                                        {

                                            Bitmap ho_Image = null;
                                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                                            ThreadParam threadParam = new ThreadParam();
                                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                            if (ho_Image != null)
                                            {
                                                ho_Image.Dispose();

                                            }
                                            this.Dispatcher.Invoke(new Action(() =>
                                            {
                                                //控件容器大小
                                                threadParam.rectangleView.X = 0;
                                                threadParam.rectangleView.Y = 0;
                                                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                                //图片相对容器坐标
                                                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                                //搜索区域
                                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                                threadParam.CurMarkIndex = 1;
                                            }));
                                            if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                                            {
                                                FSTEP = 5;
                                            }
                                            else
                                            {
                                                msg = Lang.T("Mark点寻找失败！");
                                                OSTEP = FSTEP;
                                                MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                                                FSTEP = 4;
                                                if (threadParam.ho_Image != null)
                                                {
                                                    threadParam.ho_Image.Dispose();

                                                }
                                                break;
                                            }

                                        }
                                        catch { }
                                        Thread threadStatus = new Thread(ThreadStatusFun);
                                        threadStatus.IsBackground = true;
                                        threadStatus.Start();
                                        Result = true;
                                        var timer = new System.Timers.Timer(500);
                                        timer.AutoReset = false;
                                        timer.Elapsed += OnTimedEvent;
                                        timer.Start();

                                        Thread.Sleep(600);
                                        FSTEP = 5;
                                        break;
                                }
                            }
                            break;
                        case 5:
                            if (global.CurrPlat.PlatName == 1)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {

                                    int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                    float[] poslist = { global.leftParameter.BaseMarkPoint2[MSINDEX].X, global.leftParameter.BaseMarkPoint2[MSINDEX].Y };

                                    global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                    if (MoErr != 0)
                                        goto ERR;
                                }
                                else
                                {
                                    //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                    msg = Lang.T("控制器链接失败，请检测IP地址!");
                                    OSTEP = FSTEP;
                                    FSTEP = 100;
                                    break;
                                }
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                if (global.motion.Handle != (IntPtr)0)
                                {
                                    int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                    float[] poslist = { global.rightParameter.BaseMarkPoint2[MSINDEX].X, global.rightParameter.BaseMarkPoint2[MSINDEX].Y };

                                    global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                    if (MoErr != 0)
                                        goto ERR;
                                }
                                else
                                {
                                    msg = Lang.T("控制器链接失败，请检测IP地址!");
                                    OSTEP = FSTEP;
                                    FSTEP = 100;
                                    break;
                                }
                            }
                            FSTEP = 6;
                            break;
                        case 6:
                            runstate = false;
                            global.motion.IsStop(global.CurrCut.AxisX, ref runstate, ref err);
                            if (runstate)
                            {
                                float[] curpos6 = new float[2];
                                global.motion.GetPosition(global.CurrCut.AxisX, ref curpos6[0], ref err);

                                if (global.CurrPlat.PlatName == 1)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos6[1], ref err);

                                    if (curpos6[0] > global.leftParameter.BaseMarkPoint2[MSINDEX].X - 0.1 && curpos6[0] < global.leftParameter.BaseMarkPoint2[MSINDEX].X + 0.1 && curpos6[1] > global.leftParameter.BaseMarkPoint2[MSINDEX].Y - 0.1 && curpos6[1] < global.leftParameter.BaseMarkPoint2[MSINDEX].Y + 0.1)
                                    {
                                        ho_ImageMark = (Bitmap)global.leftParameter.ImageMark2[MSINDEX].Clone();
                                        width = ho_ImageMark.Width;
                                        heigth = ho_ImageMark.Height;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                            MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                            if (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                            {
                                                MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                            }
                                        }));
                                        FSTEP = 7;
                                        //MarkRun = false;
                                    }
                                    else
                                    {
                                        msg = Lang.T("X轴Y1轴移动不到位，请尝试复归操作");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos6[1], ref err);

                                    if (curpos6[0] > global.rightParameter.BaseMarkPoint2[MSINDEX].X - 0.1 && curpos6[0] < global.rightParameter.BaseMarkPoint2[MSINDEX].X + 0.1 && curpos6[1] > global.rightParameter.BaseMarkPoint2[MSINDEX].Y - 0.1 && curpos6[1] < global.rightParameter.BaseMarkPoint2[MSINDEX].Y + 0.1)
                                    {
                                        ho_ImageMark = (Bitmap)global.rightParameter.ImageMark2[MSINDEX].Clone();
                                        width = ho_ImageMark.Width;
                                        heigth = ho_ImageMark.Height;
                                        this.Dispatcher.BeginInvoke(new Action(() =>
                                        {
                                            MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                            MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                            MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                            Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                            Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                            if (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                            {
                                                MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                            }
                                        }));
                                        FSTEP = 7;
                                    }
                                    else
                                    {
                                        msg = Lang.T("X轴Y2轴移动不到位，请尝试复归操作");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                            }
                            break;
                        case 7:

                            if (global.leftParameter.KeySt == 1)
                            {
                                global.leftParameter.KeySt = -1;
                                switch (global.leftParameter.BtSt)
                                {
                                    case 2://如果是定点修正按钮按下，
                                        try
                                        {
                                            Bitmap ho_Image = null;
                                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                                            ThreadParam threadParam = new ThreadParam();
                                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                            if (ho_Image != null)
                                            {
                                                ho_Image.Dispose();

                                            }
                                            this.Dispatcher.Invoke(new Action(() =>
                                            {
                                                //控件容器大小
                                                threadParam.rectangleView.X = 0;
                                                threadParam.rectangleView.Y = 0;
                                                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                                //图片相对容器坐标
                                                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                                //搜索区域
                                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                                threadParam.CurMarkIndex = 2;
                                            }));
                                            if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                                            {
                                                FSTEP = 5;
                                            }
                                            else
                                            {
                                                msg = Lang.T("Mark点寻找失败！");
                                                MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                                                FSTEP = 7;
                                                if (threadParam.ho_Image != null)
                                                {
                                                    threadParam.ho_Image.Dispose();

                                                }
                                                break;
                                            }

                                        }
                                        catch { }
                                        ds.Clear();
                                        DataTable dataTable = new DataTable();
                                        dataTable = global.leftParameter.dt.Clone();
                                        for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                        {
                                            dataTable = new DataTable();
                                            dataTable = global.leftParameter.dt.Clone();
                                            ds.Add(dataTable);
                                        }
                                        dataTable = new DataTable();
                                        dataTable = global.leftParameter.dt.Clone();
                                        int MI = 1;
                                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                        {
                                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                                            {
                                                case 7:
                                                    if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                                                    {
                                                        ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                        MI++;
                                                    }
                                                    dataTable = new DataTable();
                                                    dataTable = global.leftParameter.dt.Clone();
                                                    break;
                                                default:
                                                    dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                                                    break;
                                            }
                                        }
                                        ds[MI - 1] = dataTable.Copy();
                                        for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                        {
                                            PointF pointF0 = new PointF();
                                            PointF pointF1 = new PointF();
                                            PointF pointF2 = new PointF();
                                            PointF curPointF0 = new PointF();
                                            PointF curPointF1 = new PointF();
                                            PointF curPointF2 = new PointF();
                                            switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                            {
                                                case 1:
                                                case 31:
                                                case 61:
                                                case 32:
                                                case 63:
                                                case 62:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                        pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                        curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;
                                                case 2:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);

                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;
                                                case 4:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                        pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                        pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                        pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                        curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;
                                                case 5:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                        pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                        pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                        pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                        curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;
                                            }
                                        }
                                        Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("左平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK1-->") + "X:" + global.leftParameter.BaseMarkPoint1[MSINDEX].X + " Y:" + global.leftParameter.BaseMarkPoint1[MSINDEX].Y +
                                       Lang.T("变更为 X:") + global.leftParameter.CurMarkPoint1.X + " Y:" + global.leftParameter.CurMarkPoint1.Y);
                                        Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("左平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK2-->") + "X:" + global.leftParameter.BaseMarkPoint2[MSINDEX].X + " Y:" + global.leftParameter.BaseMarkPoint2[MSINDEX].Y +
                                                Lang.T("变更为 X:") + global.leftParameter.CurMarkPoint2.X + " Y:" + global.leftParameter.CurMarkPoint2.Y);

                                        global.leftParameter.BaseMarkPoint1[MSINDEX].X = global.leftParameter.CurMarkPoint1.X;
                                        global.leftParameter.BaseMarkPoint1[MSINDEX].Y = global.leftParameter.CurMarkPoint1.Y;
                                        global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.leftParameter.CurMarkPoint2.X;
                                        global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.leftParameter.CurMarkPoint2.Y;
                                        if (ds.Count == 1)
                                        {
                                            global.leftParameter.dt.Rows.Clear();
                                            global.leftParameter.dt = ds[0].Copy();
                                        }
                                        else
                                        {
                                            global.leftParameter.dt.Rows.Clear();
                                            for (int i = 0; i < ds.Count; i++)
                                            {
                                                global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.leftParameter.BaseMarkPoint1[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.leftParameter.BaseMarkPoint2[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                                global.leftParameter.dt.Merge(ds[i]);
                                            }
                                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                            {
                                                global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                                            }
                                        }

                                        this.Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));

                                        Thread threadStatus = new Thread(ThreadStatusFun);
                                        threadStatus.IsBackground = true;
                                        threadStatus.Start();
                                        Result = true;
                                        var timer = new System.Timers.Timer(500);
                                        timer.AutoReset = false;
                                        timer.Elapsed += OnTimedEvent;
                                        timer.Start();
                                        FSTEP = 90;
                                        break;
                                }
                            }
                            else if (global.rightParameter.KeySt == 1)
                            {
                                global.rightParameter.KeySt = -1;
                                switch (global.rightParameter.BtSt)
                                {
                                    case 2:
                                        try
                                        {
                                            Bitmap ho_Image = null;
                                            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                                            ThreadParam threadParam = new ThreadParam();
                                            threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                            if (ho_Image != null)
                                            {
                                                ho_Image.Dispose();

                                            }

                                            this.Dispatcher.Invoke(new Action(() =>
                                            {
                                                //控件容器大小
                                                threadParam.rectangleView.X = 0;
                                                threadParam.rectangleView.Y = 0;
                                                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                                //图片相对容器坐标
                                                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                                //搜索区域
                                                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                                threadParam.CurMarkIndex = 2;
                                            }));
                                            Thread.Sleep(150);
                                            if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                                            {
                                                FSTEP = 5;
                                            }
                                            else
                                            {
                                                msg = Lang.T("Mark点寻找失败！");
                                                MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                                                FSTEP = 7;
                                                if (threadParam.ho_Image != null)
                                                {
                                                    threadParam.ho_Image.Dispose();

                                                }
                                                break;
                                            }

                                        }
                                        catch { }
                                        ds.Clear();
                                        DataTable dataTable = new DataTable();
                                        dataTable = global.rightParameter.dt.Clone();
                                        for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                        {
                                            dataTable = new DataTable();
                                            dataTable = global.rightParameter.dt.Clone();
                                            ds.Add(dataTable);
                                        }
                                        dataTable = new DataTable();
                                        dataTable = global.rightParameter.dt.Clone();
                                        int MI = 1;
                                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                        {
                                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                                            {
                                                case 7:
                                                    if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                                                    {
                                                        ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                        MI++;
                                                    }
                                                    dataTable = new DataTable();
                                                    dataTable = global.rightParameter.dt.Clone();
                                                    break;
                                                default:
                                                    dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                                                    break;
                                            }
                                        }
                                        ds[MI - 1] = dataTable.Copy();
                                        for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                        {
                                            PointF pointF0 = new PointF();
                                            PointF pointF1 = new PointF();
                                            PointF pointF2 = new PointF();
                                            PointF curPointF0 = new PointF();
                                            PointF curPointF1 = new PointF();
                                            PointF curPointF2 = new PointF();
                                            switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                            {
                                                case 1:
                                                case 31:
                                                case 61:
                                                case 32:
                                                case 63:
                                                case 62:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                        pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                        curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;

                                                case 2:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);

                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;
                                                case 4:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                        pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                        pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                        pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                        curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;
                                                case 5:
                                                    try
                                                    {
                                                        pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                        pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                        pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                        pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                        pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                        pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                        curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                        ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                        ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                    }
                                                    catch { }
                                                    break;
                                            }
                                        }
                                        Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("右平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK1-->") + "X:" + global.rightParameter.BaseMarkPoint1[MSINDEX].X + " Y:" + global.rightParameter.BaseMarkPoint1[MSINDEX].Y +
                                                Lang.T("变更为 X:") + global.rightParameter.CurMarkPoint1.X + " Y:" + global.rightParameter.CurMarkPoint1.Y);
                                        Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("右平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK2-->") + "X:" + global.rightParameter.BaseMarkPoint2[MSINDEX].X + " Y:" + global.rightParameter.BaseMarkPoint2[MSINDEX].Y +
                                                Lang.T("变更为 X:") + global.rightParameter.CurMarkPoint2.X + " Y:" + global.rightParameter.CurMarkPoint2.Y);

                                        global.rightParameter.BaseMarkPoint1[MSINDEX].X = global.rightParameter.CurMarkPoint1.X;
                                        global.rightParameter.BaseMarkPoint1[MSINDEX].Y = global.rightParameter.CurMarkPoint1.Y;
                                        global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.rightParameter.CurMarkPoint2.X;
                                        global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.rightParameter.CurMarkPoint2.Y;

                                        if (ds.Count == 1)
                                        {
                                            global.rightParameter.dt.Rows.Clear();
                                            global.rightParameter.dt = ds[0].Copy();
                                        }
                                        else
                                        {
                                            global.rightParameter.dt.Rows.Clear();
                                            for (int i = 0; i < ds.Count; i++)
                                            {
                                                global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.rightParameter.BaseMarkPoint1[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.rightParameter.BaseMarkPoint2[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                                global.rightParameter.dt.Merge(ds[i]);
                                            }
                                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                            {
                                                global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                                            }
                                        }

                                        this.Dispatcher.Invoke(new Action(() =>
                                        {
                                            RefreshDataGridFun();
                                        }));

                                        Thread threadStatus = new Thread(ThreadStatusFun);
                                        threadStatus.IsBackground = true;
                                        threadStatus.Start();
                                        Result = true;
                                        var timer = new System.Timers.Timer(500);
                                        timer.AutoReset = false;
                                        timer.Elapsed += OnTimedEvent;
                                        timer.Start();
                                        FSTEP = 90;

                                        break;
                                }
                            }
                            break;
                        case 90:
                            if (ho_ImageMark != null)
                            {
                                ho_ImageMark.Dispose();
                            }

                            if (MSINDEX < Cb_MarkGroupSelect.Items.Count - 1)
                            {
                                MSINDEX++;
                                FSTEP = 0;
                            }
                            else
                            {
                                MSINDEX = 0;
                            }
                            if (MSINDEX == 0)
                            {
                                Dispatcher.Invoke(new Action(() =>
                                {
                                    Btn_Fixtaking_Click(null, null);
                                }));
                                FSTEP = 90;
                            }

                            break;
                        case 100:
                            if (ho_ImageMark != null)
                            {
                                ho_ImageMark.Dispose();

                            }
                            Dispatcher.Invoke(new Action(() =>
                            {
                                Btn_Fixtaking_Click(null, null);
                            }));
                            MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                            if (global.CurrPlat.PlatName == 1)
                                Common.Common.WriteMessage(false, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_SYSTEM_Fixtaking_FAIL, Lang.T("操作:") + Lang.T("定点修正左平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);

                            else if (global.CurrPlat.PlatName == 2)
                                Common.Common.WriteMessage(false, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_SYSTEM_Fixtaking_FAIL, Lang.T("操作:") + Lang.T("定点修正右平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);

                            break;
                    }
                    Thread.Sleep(40);

                }

                Thread.Sleep(100);
                Thread markTestTread = new Thread(MarkTestTreadFun);
                markTestTread.IsBackground = true;
                markTestTread.Start();
                return;
            ERR:
                msg = Common.Common.GetErrDescription(MoErr);
                if (!string.IsNullOrEmpty(msg))
                    Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
            catch
            {
                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();

                }
            }
        }

        /// <summary>
        /// 创建mark模板 当前逻辑待完善 目前绑定了Halcon 写法
        /// </summary>
        /// <param name="ob"></param>
        /// <returns></returns>
        private bool CreateMark(object ob)
        {
            PointF MarkPoint = new PointF();
            //double Score = 0;
            Bitmap ho_ImageMark = null;
            float curpos = 0;
            int nAxis = 0;
            int err = 0;
            int width = 0;
            int heigth = 0;
            HObject hImage;
            HOperatorSet.GenEmptyObj(out hImage);
            Seprays.Vision.MarkSearchType type = Seprays.Vision.MarkSearchType.Template;
            int template = 5;
            int MatchedFilter = 5;
            ThreadParam threadParam = ob as ThreadParam;
            MyRect rect = new MyRect();
            float radius = 0;
            double minScore = 30;


            if (global.CurrPlat.PlatName == 1)
            {
                minScore = global.leftParameter.MinScore;
                type = (Seprays.Vision.MarkSearchType)((int)global.leftParameter.markType);
                template = global.leftParameter.TemplateFiltering;
                MatchedFilter = global.leftParameter.MatchedFilter;
                if (threadParam.CurMarkIndex == 1)
                {
                    rect = global.leftParameter.SearchRectangle1[MSINDEX];
                    radius = global.leftParameter.CircleRadius1[MSINDEX];
                }
                else if (threadParam.CurMarkIndex == 2)
                {
                    rect = global.leftParameter.SearchRectangle2[MSINDEX];
                    radius = global.leftParameter.CircleRadius2[MSINDEX];
                }
                else if (threadParam.CurMarkIndex == 3)
                {

                }
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                minScore = global.rightParameter.MinScore;
                type = (Seprays.Vision.MarkSearchType)((int)global.rightParameter.markType);
                template = global.rightParameter.TemplateFiltering;
                MatchedFilter = global.rightParameter.MatchedFilter;
                if (threadParam.CurMarkIndex == 1)
                {
                    rect = global.rightParameter.SearchRectangle1[MSINDEX];
                    radius = global.rightParameter.CircleRadius1[MSINDEX];
                }
                else if (threadParam.CurMarkIndex == 2)
                {
                    rect = global.rightParameter.SearchRectangle2[MSINDEX];
                    radius = global.rightParameter.CircleRadius2[MSINDEX];
                }
                else if (threadParam.CurMarkIndex == 3)
                {

                }
            }

            //global.vision.DealShapeModel(threadParam.ho_Image, threadParam.rectangleView, threadParam.rectangle, out MarkPoint, out Score, out ho_ImageMark);
            //新的检测方式
            MarkParameter parameter = new MarkParameter();
            parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
            parameter.ImgRect = threadParam.rectangleView;
            parameter.Rectangle = threadParam.rectangle;
            parameter.Template = template;
            FindResult result = new FindResult();
            global.vision.DealShapeModel(parameter, ref result);
            ho_ImageMark = (Bitmap)result.ImageMark.Clone();
            result.Dispose();



            parameter = new MarkParameter();
            parameter.Image = (Bitmap)threadParam.ho_Image.Clone();
            parameter.Mark = (Bitmap)ho_ImageMark.Clone();
            parameter.ImgRect = threadParam.rectangleView;
            parameter.Rectangle = rect;
            parameter.radius = radius;
            parameter.type = type;//临时固定写法
            parameter.Template = template;
            parameter.MachTemplate = MatchedFilter;
            result = new FindResult();
            global.vision.FindShape(parameter, ref result);
            MarkPoint = result.ModelPoint; //临时写法

            MainWindow.mainWindow.MainScore(result.Score);
            if (result == null)
            {
                return false;
            } if (result.Score == 0.0 || ho_ImageMark == null)
            {
                return false;
            }
            //if (global.systemParameter.BaskMarkStyle1)
            //{
            //    if (File.Exists(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm"))
            //    {
            //        HTuple model_0;
            //        HOperatorSet.ReadShapeModel(Directory.GetCurrentDirectory() + @"/MagnetModel_0.shm", out model_0);
            //        Bitmap ImageMark = (Bitmap)ho_ImageMark.Clone();
            //        Common.Common.Bitmap24ToHobject(ImageMark, out hImage);
            //        if (ImageMark != null)
            //        {
            //            ImageMark.Dispose();
            //           
            //        }
            //        HImage imageGray = (new HImage(hImage)).Rgb1ToGray();
            //        HOperatorSet.FindShapeModels(imageGray, model_0, -0.39, 0.79, 0.6, 1, 0, "least_squares", 0, 0.9, out HTuple RowCheck, out HTuple ColumnCheck, out HTuple AngleCheck, out HTuple BaseScore, out HTuple ModelInx);
            //        BaseScore = BaseScore * 100;
            //        if (BaseScore < global.systemParameter.BaskMarkStyleScore1)
            //        {
            //            Result = false;
            //            var timerT1 = new System.Timers.Timer(500);
            //            timerT1.AutoReset = false;
            //            timerT1.Elapsed += OnTimedEvent;
            //            timerT1.Start();
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        // 错误码待定
            //        Common.Common.WriteMessage(true, ThisFile, "CreatMark", (int)SystemErr.Err_None, System.Windows.Application.Current.Resources["BASIC_TEMPLATE_MISSING"] as string);

            //        return false;
            //    }
            //}
            //MainWindow.mainWindow.MainScore(Score);

            if (result.Score * 100 > minScore)
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.CurMarkPoint1.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.CurMarkPoint1.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                            //ho_CurMark1 = ho_ImageMark;
                            width = ho_ImageMark.Width;
                            heigth = ho_ImageMark.Height;
                            this.Dispatcher.Invoke(new Action(() =>
                            {
                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;

                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                if (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                {
                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                }
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, pointF.X - MainWindow.cameraPage.ellipse1.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, pointF.Y - MainWindow.cameraPage.ellipse1.Height / 2);

                            }));
                            break;
                        case 2:
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.CurMarkPoint2.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            global.leftParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;
                            //ho_CurMark2 = ho_ImageMark;
                            width = ho_ImageMark.Width;
                            heigth = ho_ImageMark.Height;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                if (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                {
                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                }
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, pointF.X - MainWindow.cameraPage.ellipse1.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, pointF.Y - MainWindow.cameraPage.ellipse1.Height / 2);
                            }));

                            break;
                    }
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    switch (threadParam.CurMarkIndex)
                    {
                        case 1:
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);

                            if (global.systemParameter.DoubleSpindle)
                            {
                                global.rightParameter.CurMarkPoint1.X = curpos - (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }
                            else
                            {
                                global.rightParameter.CurMarkPoint1.X = curpos + (MarkPoint.X - global.CameraView_Width / 2) * ResolutionX;
                            }

                            nAxis = global.CurrPlat.DevParameter.AxisIndex;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);


                            global.rightParameter.CurMarkPoint1.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;

                            //ho_CurMark1 = ho_ImageMark;
                            width = ho_ImageMark.Width;
                            heigth = ho_ImageMark.Height;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                if (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                {
                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                }
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, pointF.X - MainWindow.cameraPage.ellipse1.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, pointF.Y - MainWindow.cameraPage.ellipse1.Height / 2);
                            }));
                            break;
                        case 2:
                            nAxis = global.CurrCut.AxisX;
                            global.motion.GetPosition(nAxis, ref curpos, ref err);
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

                            global.rightParameter.CurMarkPoint2.Y = curpos + (MarkPoint.Y - global.CameraView_Height / 2) * ResolutionY;

                            //ho_CurMark2 = ho_ImageMark;
                            width = ho_ImageMark.Width;
                            heigth = ho_ImageMark.Height;
                            this.Dispatcher.BeginInvoke(new Action(() =>
                            {
                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                if (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                {
                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                }
                                PointF pointF = new PointF();
                                pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                Canvas.SetLeft(MainWindow.cameraPage.rect, pointF.X - MainWindow.cameraPage.rect.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.rect, pointF.Y - MainWindow.cameraPage.rect.Height / 2);
                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, pointF.X - MainWindow.cameraPage.ellipse1.Width / 2);
                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, pointF.Y - MainWindow.cameraPage.ellipse1.Height / 2);
                            }));
                            break;
                    }
                }
                if (threadParam.ho_Image != null)
                {
                    threadParam.ho_Image.Dispose();

                }
                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();

                }
                if (result != null)
                {
                    result.Dispose();
                }
                return true;
            }
            if (threadParam.ho_Image != null)
            {
                threadParam.ho_Image.Dispose();

            }
            if (ho_ImageMark != null)
            {
                ho_ImageMark.Dispose();

            }
            if (result != null)
            {
                result.Dispose();
            }
            return false;
        }



        private PointF CalibratedCoordinate(PointF pointF, PointF baseMarkPointF1, PointF baseMarkPointF2, PointF curMarkPointF1, PointF curMarkPointF2)
        {
            return CutTool.CalibratedCoordinate(pointF, baseMarkPointF1, baseMarkPointF2, curMarkPointF1, curMarkPointF2);
        }

        private void Btn_All_Click(object sender, RoutedEventArgs e)
        {
            VisualParametersPopup.IsOpen = false;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.ImageMark1 == null || global.leftParameter.ImageMark1[MSINDEX] == null ||
                    global.leftParameter.ImageMark2 == null || global.leftParameter.ImageMark2[MSINDEX] == null)
                {
                    //20260525
                    bool bFinfBoard = ((int)global.leftParameter.markType == (int)Seprays.Vision.MarkSearchType.FinfBoard);
                    if (!bFinfBoard)
                    {
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                        return;
                    }
                }
            }
            else
            {
                if (global.rightParameter.ImageMark1 == null || global.rightParameter.ImageMark1[MSINDEX] == null ||
                   global.rightParameter.ImageMark2 == null || global.rightParameter.ImageMark2[MSINDEX] == null)
                {  //20260525
                    bool bFinfBoard = ((int)global.rightParameter.markType == (int)Seprays.Vision.MarkSearchType.FinfBoard);
                    if (!bFinfBoard)
                    {

                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                        return;
                    }
                }
            }
               Run = true;
            //global.isKeyUnEnable = true;
            bkeyIsEnable = false;
            Btn_Fixtaking.Focusable = false;
            Btn_Fixtaking.IsEnabled = false;
            Btn_LeftTarget1.IsEnabled = false;
            Bt_FixedPointSet.IsEnabled = false;
            Btn_Left1.IsEnabled = false;
            Btn_Left2.IsEnabled = false;
            Btn_Left3.IsEnabled = false;
            Btn_Left4.IsEnabled = false;
            Btn_Left5.IsEnabled = false;
            Btn_Left6.IsEnabled = false;
            Btn_Left7.IsEnabled = false;
            Btn_Left8.IsEnabled = false;
            Btn_Left9.IsEnabled = false;
            Btn_Left10.IsEnabled = false;
            Btn_Left11.IsEnabled = false;
            Btn_Left12.IsEnabled = false;
            Btn_Left13.IsEnabled = false;
            Btn_Left14.IsEnabled = false;
            Btn_Left15.IsEnabled = false;
            Btn_Left16.IsEnabled = false;
            Btn_Left17.IsEnabled = false;
            Btn_Left18.IsEnabled = false;
            Btn_Left19.IsEnabled = false;
            Btn_Left20.IsEnabled = false;
            Btn_Left21.IsEnabled = false;
            Btn_Left22.IsEnabled = false;
            Btn_Left23.IsEnabled = false;
            Btn_Left24.IsEnabled = false;
            Btn_Left25.IsEnabled = false;
            Btn_Left26.IsEnabled = false;
            Btn_Left27.IsEnabled = false;
            Btn_Left28.IsEnabled = false;
            Btn_Left29.IsEnabled = false;
            Btn_Left30.IsEnabled = false;
            Btn_Left31.IsEnabled = false;
            Btn_Left32.IsEnabled = false;
            Btn_All.IsEnabled = false;
            Btn_All.IsEnabled = false;
            Cb_MarkGroupSelect.IsEnabled = false;
            Btn_VisualParameters.IsEnabled = false;
            Btn_FoolProof.IsEnabled = false;
            Cb_MuchMark.IsEnabled = false;
            Btn_Alter.IsEnabled = false;
            Btn_MuchMarkMake.IsEnabled = false; MarkIndex = 0;
            CurMarkIndex = 0;
            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.BtSt = 3;
                global.leftParameter.BaseMarkPoint1St = false;
                global.leftParameter.BaseMarkPoint2St = false;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.rightParameter.BtSt = 3;
                global.rightParameter.BaseMarkPoint1St = false;
                global.rightParameter.BaseMarkPoint2St = false;
            }

            if (global.CurrPlat.PlatName == 1)
                Common.Common.WriteMessage(true, ThisFile, "Btn_All_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("自动定点修正左平台信息：按下"));

            else if (global.CurrPlat.PlatName == 2)
                Common.Common.WriteMessage(true, ThisFile, "Btn_All_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("自动定点修正右平台信息：按下"));


            Thread AllFixtakingTread = new Thread(AllFixtakingTreadFun);
            AllFixtakingTread.IsBackground = true;
            AllFixtakingTread.Start();
        }

        /// <summary>
        /// 定点修正全部
        /// </summary>
        /// <param name="ob"></param>
        private void AllFixtakingTreadFun(object ob)
        {
            try
            {
                isAllFixtakingHander = true;
                int selectIndex = MSINDEX;
                Bitmap ho_ImageMark = null;
                bool runstate = false;
                string msg = "";
                float curpos = 0;
                int OSTEP = 0;
                int ShotNum = 0;
                int err = 0;
                for (int index = 0; index < Cb_MarkGroupSelect.Items.Count; index++)
                {
                    this.Dispatcher.Invoke(() =>
                    {
                        Cb_MarkGroupSelect.SelectedIndex = index;
                    });
                    Thread.Sleep(80);

                    int nAxis = 0;
                    MarkRun = true;
                    FSTEP = 0;

                    while (MarkRun)
                    {
                        switch (FSTEP)
                        {
                            case 0:
                                MoveToCameraFocalDistance(true,ref MoErr);
                                if (MoErr != 0) goto ERR;
                                FSTEP = 1;
                                break;
                            case 1:
                                nAxis = global.CurrCut.AxisZ;
                                runstate = false;
                                curpos = 0;
                                global.motion.IsStop(nAxis, ref runstate, ref err);
                                global.motion.GetPosition(nAxis, ref curpos, ref err);
                                if (runstate)
                                {
                                    float dst = 0;
                                    if (global.CurrPlat.PlatName == 1)
                                        dst = global.leftParameter.CameraFocalDistance;
                                    else if (global.CurrPlat.PlatName == 2)
                                        dst = global.rightParameter.CameraFocalDistance;
                                    if (curpos > dst - 0.1 && curpos < dst + 0.1)
                                    {
                                        FSTEP = 2;
                                    }
                                    else
                                    {
                                        msg = Lang.T("Z轴没有移动到焦点位置！");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                    }
                                }
                                break;
                            case 2:
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    if (global.motion.Handle != (IntPtr)0)
                                    {
                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        float[] poslist = { global.leftParameter.BaseMarkPoint1[MSINDEX].X, global.leftParameter.BaseMarkPoint1[MSINDEX].Y };
                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0) goto ERR;
                                    }
                                    else
                                    {
                                        //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                        msg = Lang.T("控制器链接失败，请检测IP地址!");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    if (global.motion.Handle != (IntPtr)0)
                                    {
                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        float[] poslist = { global.rightParameter.BaseMarkPoint1[MSINDEX].X, global.rightParameter.BaseMarkPoint1[MSINDEX].Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0) goto ERR;
                                    }
                                    else
                                    {
                                        //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                        msg = Lang.T("控制器链接失败，请检测IP地址!");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                                FSTEP = 3;
                                break;
                            case 3:
                                runstate = false;
                                nAxis = global.CurrCut.AxisX;
                                global.motion.IsStop(nAxis, ref runstate, ref err);
                                if (runstate)
                                {
    
                                    float[] curpos3 = new float[2];
                                    global.motion.GetPosition(global.CurrCut.AxisX, ref curpos3[0], ref err);
                                    if (global.CurrPlat.PlatName == 1)
                                    {
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                        global.motion.GetPosition(nAxis, ref curpos3[1], ref err);

                                        if (curpos3[0] > global.leftParameter.BaseMarkPoint1[MSINDEX].X - 0.1 && curpos3[0] < global.leftParameter.BaseMarkPoint1[MSINDEX].X + 0.1 && curpos3[1] > global.leftParameter.BaseMarkPoint1[MSINDEX].Y - 0.1 && curpos3[1] < global.leftParameter.BaseMarkPoint1[MSINDEX].Y + 0.1)
                                        {
                                            ho_ImageMark = (Bitmap)global.leftParameter.ImageMark1[MSINDEX].Clone();
                                            int width = ho_ImageMark.Width;
                                            int heigth = ho_ImageMark.Height;
                                            this.Dispatcher.BeginInvoke(new Action(() =>
                                            {
                                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;

                                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                                if (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                                {
                                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                                }
                                            }));
                                            FSTEP = 4;
                                            ShotNum = 0;
                                        }
                                        else
                                        {
                                            msg = Lang.T("XY1移动不到位，请尝试复归操作");
                                            OSTEP = FSTEP;
                                            FSTEP = 100;
                                            break;
                                        }
                                    }
                                    else if (global.CurrPlat.PlatName == 2)
                                    {
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                        global.motion.GetPosition(nAxis, ref curpos3[1], ref err);
                                        if (curpos3[0] > global.rightParameter.BaseMarkPoint1[MSINDEX].X - 0.1 && curpos3[0] < global.rightParameter.BaseMarkPoint1[MSINDEX].X + 0.1 && curpos3[1] > global.rightParameter.BaseMarkPoint1[MSINDEX].Y - 0.1 && curpos3[1] < global.rightParameter.BaseMarkPoint1[MSINDEX].Y + 0.1)
                                        {
                                            ho_ImageMark = (Bitmap)global.rightParameter.ImageMark1[MSINDEX].Clone();
                                            int width = ho_ImageMark.Width;
                                            int heigth = ho_ImageMark.Height;
                                            this.Dispatcher.BeginInvoke(new Action(() =>
                                            {
                                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                                if (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                                {
                                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                                }
                                            }));
                                            FSTEP = 4;
                                            ShotNum = 0;
                                        }
                                        else
                                        {
                                            msg = Lang.T("XY2移动不到位，请尝试复归操作");
                                            OSTEP = FSTEP;
                                            FSTEP = 100;
                                            break;
                                        }
                                    }
                                }
                                break;
                            case 4:
                                ThreadParam threadParam = new ThreadParam();
                                ThreadParam threadParamC = new ThreadParam();
                                try
                                {
                                    Bitmap ho_Image = null;
                                    MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                                    threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                                    threadParamC.ho_Image = (Bitmap)ho_Image.Clone();
                                    if (ho_Image != null)
                                    {
                                        ho_Image.Dispose();

                                    }

                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        //控件容器大小
                                        threadParam.rectangleView.X = 0;
                                        threadParam.rectangleView.Y = 0;
                                        threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                        //图片相对容器坐标
                                        threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                        threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                        threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                        threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                        //搜索区域
                                        threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                        threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                        threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                        threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                        threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                        threadParam.CurMarkIndex = 1;
                                    }));
                                    Thread.Sleep(150);
                                    if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                                    {
                                        //FSTEP = 3;
                                    }
                                    else
                                    {
                                        msg = Lang.T("Mark点寻找失败！");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        if (threadParam.ho_Image != null)
                                        {
                                            threadParam.ho_Image.Dispose();
                                        }
                                        break;
                                    }
                                }
                                catch (Exception ex) 
                                {
                                    MyLog.ErrLog(" ERR:" + ex);
                                }
                                try
                                {
                                    int width = 0;
                                    int heigth = 0;
                                    float curpos00 = 0;
                                    PointF MarkPoint = new PointF();
                                    if (global.CurrPlat.PlatName == 1)
                                    {
                                        nAxis = global.CurrCut.AxisX;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);

                                        MarkPoint.X = (global.leftParameter.CurMarkPoint1.X - curpos00) / ResolutionX + global.CameraView_Width / 2;
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);

                                        MarkPoint.Y = (global.leftParameter.CurMarkPoint1.Y - curpos00) / ResolutionY + global.CameraView_Height / 2;
                                        width = global.leftParameter.ImageMark1[MSINDEX].Width;
                                        heigth = global.leftParameter.ImageMark1[MSINDEX].Height;
                                    }
                                    else if (global.CurrPlat.PlatName == 2)
                                    {
                                        nAxis = global.CurrCut.AxisX;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);

                                        if (global.systemParameter.DoubleSpindle)
                                        {
                                            MarkPoint.X = (curpos00 - global.rightParameter.CurMarkPoint1.X) / ResolutionX + global.CameraView_Width / 2;
                                        }
                                        else
                                        {
                                            MarkPoint.X = (global.rightParameter.CurMarkPoint1.X - curpos00) / ResolutionX + global.CameraView_Width / 2;
                                        }
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);

                                        MarkPoint.Y = (global.rightParameter.CurMarkPoint1.Y - curpos00) / ResolutionY + global.CameraView_Height / 2;
                                        width = global.rightParameter.ImageMark1[MSINDEX].Width;
                                        heigth = global.rightParameter.ImageMark1[MSINDEX].Height;
                                    }
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        threadParamC.rectangleView.X = 0;
                                        threadParamC.rectangleView.Y = 0;
                                        threadParamC.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParamC.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;

                                        double Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                        double Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                        PointF pointF = new PointF();
                                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                        threadParamC.rectangle.X = (float)(pointF.X - Width / 2);
                                        threadParamC.rectangle.Y = (float)(pointF.Y - Height / 2);
                                        //threadParamC.rectangle.Width = (float)Width;
                                        //threadParamC.rectangle.Height = (float)Height;
                                        threadParamC.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                        threadParamC.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                                        threadParamC.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParamC.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                        threadParamC.CurMarkIndex = 1;
                                        MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                                    }));
                                    Thread.Sleep(150);
                                    //if (CreateMark(threadParamC))
                                    //{
                                    //    //FSTEP = 5;
                                    //}
                                    //else
                                    //{
                                    //    msg = System.Windows.Application.Current.Resources["MARK_SEARCH_FAIL"] as string;
                                    //    OSTEP = FSTEP;
                                    //    //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                                    //    FSTEP = 100;
                                    //    if (threadParamC.ho_Image != null)
                                    //    {
                                    //        threadParamC.ho_Image.Dispose();

                                    //    }
                                    //    break;
                                    //}

                                }
                                catch { }

                                if (global.CurrPlat.PlatName == 1)
                                {
                                    //global.leftParameter.KeySt = -1;
                                    switch (global.leftParameter.BtSt)
                                    {
                                        case 3:

                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                            Result = true;
                                            var timer = new System.Timers.Timer(600);
                                            timer.AutoReset = false;
                                            timer.Elapsed += OnTimedEvent;
                                            timer.Start();
                                            Shot = false;
                                            //CurMarkIndex = 0;
                                            Thread.Sleep(1000);
                                            FSTEP = 5;
                                            break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    //global.rightParameter.KeySt = -1;
                                    switch (global.rightParameter.BtSt)
                                    {
                                        case 3:
                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                            Result = true;
                                            var timer = new System.Timers.Timer(600);
                                            timer.AutoReset = false;
                                            timer.Elapsed += OnTimedEvent;
                                            timer.Start();
                                            Shot = false;
                                            //CurMarkIndex = 0;
                                            Thread.Sleep(1000);
                                            FSTEP = 5;
                                            break;
                                    }
                                }
                                break;
                            case 5:
                                if (global.CurrPlat.PlatName == 1)
                                {
                                    if (global.motion.Handle != (IntPtr)0)
                                    {
                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        float[] poslist = { global.leftParameter.BaseMarkPoint2[MSINDEX].X, global.leftParameter.BaseMarkPoint2[MSINDEX].Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0) goto ERR;

                                    }
                                    else
                                    {
                                        //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                        msg = Lang.T("控制器链接失败，请检测IP地址!");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    if (global.motion.Handle != (IntPtr)0)
                                    {

                                        int[] axislist = { global.CurrCut.AxisX, global.CurrPlat.DevParameter.AxisIndex };
                                        float[] poslist = { global.rightParameter.BaseMarkPoint2[MSINDEX].X, global.rightParameter.BaseMarkPoint2[MSINDEX].Y };

                                        global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref MoErr);
                                        if (MoErr != 0) goto ERR;

                                    }
                                    else
                                    {
                                        //MessageBox.Show(System.Windows.Application.Current.Resources["CONTROLLER_CONNECT_FAIL"] as string, System.Windows.Application.Current.Resources["WARNING"] as string);
                                        msg = Lang.T("控制器链接失败，请检测IP地址!");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        break;
                                    }
                                }
                                FSTEP = 6;
                                break;
                            case 6:
                                runstate = false;
                                global.motion.IsStop(global.CurrCut.AxisX, ref runstate, ref err);
                                if (runstate)
                                {
              
                                    float[] curpos6 = new float[2];
                                    global.motion.GetPosition(global.CurrCut.AxisX, ref curpos6[0], ref err);
                                    if (global.CurrPlat.PlatName == 1)
                                    {
                                        global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos6[1], ref err);
                                        if (curpos6[0] > global.leftParameter.BaseMarkPoint2[MSINDEX].X - 0.1 && curpos6[0] < global.leftParameter.BaseMarkPoint2[MSINDEX].X + 0.1 && curpos6[1] > global.leftParameter.BaseMarkPoint2[MSINDEX].Y - 0.1 && curpos6[1] < global.leftParameter.BaseMarkPoint2[MSINDEX].Y + 0.1)
                                        {
                                            ho_ImageMark = (Bitmap)global.leftParameter.ImageMark2[MSINDEX].Clone();
                                            int width = ho_ImageMark.Width;
                                            int heigth = ho_ImageMark.Height;
                                            this.Dispatcher.BeginInvoke(new Action(() =>
                                            {
                                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                                if (global.leftParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                                {
                                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                                }
                                            }));

                                            FSTEP = 7;
                                            ShotNum = 0;

                                        }
                                        else
                                        {
                                            msg = Lang.T("XY1移动不到位，请尝试复归操作");
                                            OSTEP = FSTEP;
                                            FSTEP = 100;
                                            break;
                                        }
                                    }
                                    else if (global.CurrPlat.PlatName == 2)
                                    {
                                        global.motion.GetPosition(global.CurrPlat.DevParameter.AxisIndex, ref curpos6[1], ref err);
                                        if (curpos6[0] > global.rightParameter.BaseMarkPoint2[MSINDEX].X - 0.1 && curpos6[0] < global.rightParameter.BaseMarkPoint2[MSINDEX].X + 0.1 && curpos6[1] > global.rightParameter.BaseMarkPoint2[MSINDEX].Y - 0.1 && curpos6[1] < global.rightParameter.BaseMarkPoint2[MSINDEX].Y + 0.1)
                                        {
                                            ho_ImageMark = (Bitmap)global.rightParameter.ImageMark2[MSINDEX].Clone();
                                            int width = ho_ImageMark.Width;
                                            int heigth = ho_ImageMark.Height;
                                            this.Dispatcher.BeginInvoke(new Action(() =>
                                            {
                                                MainWindow.cameraPage.rect.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.rect.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                                                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                                                MainWindow.cameraPage.ellipse1.Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                                MainWindow.cameraPage.ellipse1.Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                                Canvas.SetLeft(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.ellipse1.Width / 2);
                                                Canvas.SetTop(MainWindow.cameraPage.ellipse1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.ellipse1.Height / 2);
                                                if (global.rightParameter.markType == Seprays.Model.MarkSearchType.Template_Circle)
                                                {
                                                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Visible;
                                                }
                                            }));

                                            FSTEP = 7;
                                            ShotNum = 0;

                                        }
                                        else
                                        {
                                            msg = Lang.T("XY2移动不到位，请尝试复归操作");
                                            OSTEP = FSTEP;
                                            FSTEP = 100;
                                            break;
                                        }
                                    }
                                }
                                break;
                            case 7:
                                ThreadParam threadParam1 = new ThreadParam();
                                ThreadParam threadParamC1 = new ThreadParam();
                                try
                                {
                                    Bitmap ho_Image = null;
                                    MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);

                                    threadParam1.ho_Image = (Bitmap)ho_Image.Clone();
                                    threadParamC1.ho_Image = (Bitmap)ho_Image.Clone();
                                    if (ho_Image != null)
                                    {
                                        ho_Image.Dispose();

                                    }
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {
                                        //控件容器大小
                                        threadParam1.rectangleView.X = 0;
                                        threadParam1.rectangleView.Y = 0;
                                        threadParam1.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParam1.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                                        //图片相对容器坐标
                                        threadParam1.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                        threadParam1.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                        threadParam1.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                        threadParam1.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                                        //搜索区域
                                        threadParam1.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                                        threadParam1.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                                        threadParam1.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                                        threadParam1.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                                        threadParam1.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParam1.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                        threadParam1.CurMarkIndex = 2;
                                    }));
                                    Thread.Sleep(150);
                                    if (Mark.MarkTool.AutoFindMark(threadParam1, MSINDEX, ref err))
                                    {
                                        //STEP = 5;
                                    }
                                    else
                                    {
                                        msg = Lang.T("Mark点寻找失败！");
                                        OSTEP = FSTEP;
                                        FSTEP = 100;
                                        if (threadParam1.ho_Image != null)
                                        {
                                            threadParam1.ho_Image.Dispose();

                                        }
                                    }

                                }
                                catch { }
                                try
                                {

                                    int width = 0;
                                    int heigth = 0;
                                    float curpos00 = 0;
                                    PointF MarkPoint = new PointF();
                                    if (global.CurrPlat.PlatName == 1)
                                    {
                                        nAxis = global.CurrCut.AxisX;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);
                                        MarkPoint.X = (global.leftParameter.CurMarkPoint2.X - curpos00) / ResolutionX + global.CameraView_Width / 2;
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);
                                        MarkPoint.Y = (global.leftParameter.CurMarkPoint2.Y - curpos00) / ResolutionY + global.CameraView_Height / 2;
                                        width = global.leftParameter.ImageMark2[MSINDEX].Width;
                                        heigth = global.leftParameter.ImageMark2[MSINDEX].Height;
                                    }
                                    else if (global.CurrPlat.PlatName == 2)
                                    {
                                        nAxis = global.CurrCut.AxisX;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);
                                        if (global.systemParameter.DoubleSpindle)
                                        {
                                            MarkPoint.X = (curpos00 - global.rightParameter.CurMarkPoint2.X) / ResolutionX + global.CameraView_Width / 2;
                                        }
                                        else
                                        {
                                            MarkPoint.X = (global.rightParameter.CurMarkPoint2.X - curpos00) / ResolutionX + global.CameraView_Width / 2;
                                        }
                                        nAxis = global.CurrPlat.DevParameter.AxisIndex;
                                        global.motion.GetPosition(nAxis, ref curpos00, ref err);
                                        MarkPoint.Y = (global.rightParameter.CurMarkPoint2.Y - curpos00) / ResolutionY + global.CameraView_Height / 2;
                                        width = global.rightParameter.ImageMark2[MSINDEX].Width;
                                        heigth = global.rightParameter.ImageMark2[MSINDEX].Height;
                                    }
                                    this.Dispatcher.Invoke(new Action(() =>
                                    {

                                        threadParamC1.rectangleView.X = 0;
                                        threadParamC1.rectangleView.Y = 0;
                                        threadParamC1.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParamC1.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;

                                        double Width = width * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                        double Height = heigth * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;
                                        PointF pointF = new PointF();
                                        pointF.X = MarkPoint.X * (float)MainWindow.cameraPage.canvas.Width / (float)global.CameraView_Width;
                                        pointF.Y = MarkPoint.Y * (float)MainWindow.cameraPage.canvas.Height / (float)global.CameraView_Height;

                                        threadParamC1.rectangle.X = (float)(pointF.X - Width / 2);
                                        threadParamC1.rectangle.Y = (float)(pointF.Y - Height / 2);
                                        //threadParamC.rectangle.Width = (float)Width;
                                        //threadParamC.rectangle.Height = (float)Height;
                                        threadParamC1.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                                        threadParamC1.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;

                                        threadParamC1.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                                        threadParamC1.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                                        threadParamC1.CurMarkIndex = 2;
                                        MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;
                                    }));
                                    Thread.Sleep(150);
                                    //if (CreateMark(threadParamC1))
                                    //{
                                    //    //FSTEP = 5;
                                    //}
                                    //else
                                    //{
                                    //    msg = System.Windows.Application.Current.Resources["MARK_SEARCH_FAIL"] as string;
                                    //    OSTEP = FSTEP;
                                    //    //MessageBox.Show(msg, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                                    //    FSTEP = 100;
                                    //    if (threadParamC1.ho_Image != null)
                                    //    {
                                    //        threadParamC1.ho_Image.Dispose();

                                    //    }
                                    //    break;
                                    //}

                                }
                                catch { }
                                if (global.CurrPlat.PlatName == 1)
                                {

                                    switch (global.leftParameter.BtSt)
                                    {
                                        case 3:
                                            ds.Clear();
                                            DataTable dataTable = new DataTable();
                                            dataTable = global.leftParameter.dt.Clone();
                                            for (int i = 0; i < global.leftParameter.Workpiece; i++)
                                            {
                                                dataTable = new DataTable();
                                                dataTable = global.leftParameter.dt.Clone();
                                                ds.Add(dataTable);
                                            }
                                            dataTable = new DataTable();
                                            dataTable = global.leftParameter.dt.Clone();
                                            int MI = 1;
                                            for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                            {
                                                switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                                                {
                                                    case 7:
                                                        if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                                                        {
                                                            ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                            MI++;
                                                        }
                                                        dataTable = new DataTable();
                                                        dataTable = global.leftParameter.dt.Clone();
                                                        break;
                                                    default:
                                                        dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                                                        break;
                                                }
                                            }
                                            ds[MI - 1] = dataTable.Copy();
                                            for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                            {
                                                PointF pointF0 = new PointF();
                                                PointF pointF1 = new PointF();
                                                PointF pointF2 = new PointF();
                                                PointF curPointF0 = new PointF();
                                                PointF curPointF1 = new PointF();
                                                PointF curPointF2 = new PointF();
                                                switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                                {
                                                    case 1:
                                                    case 31:
                                                    case 61:
                                                    case 32:
                                                    case 63:
                                                    case 62:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                            pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                            curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                    case 2:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[0], global.leftParameter.BaseMarkPoint2[0], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);

                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                    case 4:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                            pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                            pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                            pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                            curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                    case 5:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                            pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                            pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                            pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                            curPointF0 = CalibratedCoordinate(pointF0, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            curPointF1 = CalibratedCoordinate(pointF1, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            curPointF2 = CalibratedCoordinate(pointF2, global.leftParameter.BaseMarkPoint1[MSINDEX], global.leftParameter.BaseMarkPoint2[MSINDEX], global.leftParameter.CurMarkPoint1, global.leftParameter.CurMarkPoint2);
                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.leftParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.leftParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                }
                                            }
                                            Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("右平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK1-->") + "X:" + global.leftParameter.BaseMarkPoint1[MSINDEX].X + " Y:" + global.leftParameter.BaseMarkPoint1[MSINDEX].Y +
                                                     Lang.T("变更为 X:") + global.leftParameter.CurMarkPoint1.X + " Y:" + global.leftParameter.CurMarkPoint1.Y);
                                            Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("右平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK2-->") + "X:" + global.leftParameter.BaseMarkPoint2[MSINDEX].X + " Y:" + global.leftParameter.BaseMarkPoint2[MSINDEX].Y +
                                                    Lang.T("变更为 X:") + global.leftParameter.CurMarkPoint2.X + " Y:" + global.leftParameter.CurMarkPoint2.Y);

                                            global.leftParameter.BaseMarkPoint1[MSINDEX].X = global.leftParameter.CurMarkPoint1.X;
                                            global.leftParameter.BaseMarkPoint1[MSINDEX].Y = global.leftParameter.CurMarkPoint1.Y;
                                            global.leftParameter.BaseMarkPoint2[MSINDEX].X = global.leftParameter.CurMarkPoint2.X;
                                            global.leftParameter.BaseMarkPoint2[MSINDEX].Y = global.leftParameter.CurMarkPoint2.Y;

                                            if (ds.Count == 1)
                                            {
                                                global.leftParameter.dt.Rows.Clear();
                                                global.leftParameter.dt = ds[0].Copy();
                                            }
                                            else
                                            {
                                                global.leftParameter.dt.Rows.Clear();
                                                for (int i = 0; i < ds.Count; i++)
                                                {
                                                    global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.leftParameter.BaseMarkPoint1[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.leftParameter.BaseMarkPoint2[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                                    global.leftParameter.dt.Merge(ds[i]);
                                                }
                                                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                                                {
                                                    global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                                                }
                                            }

                                            this.Dispatcher.Invoke(new Action(() =>
                                            {
                                                RefreshDataGridFun();
                                            }));

                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                            Result = true;
                                            var timer = new System.Timers.Timer(500);
                                            timer.AutoReset = false;
                                            timer.Elapsed += OnTimedEvent;
                                            timer.Start();
                                            //MarkIndex = 0;
                                            //CurMarkIndex = 5;
                                            Shot = false;
                                            FSTEP = 90;
                                            break;
                                    }
                                }
                                else if (global.CurrPlat.PlatName == 2)
                                {
                                    switch (global.rightParameter.BtSt)
                                    {
                                        case 3:
                                            ds.Clear();
                                            DataTable dataTable = new DataTable();
                                            dataTable = global.rightParameter.dt.Clone();
                                            for (int i = 0; i < global.rightParameter.Workpiece; i++)
                                            {
                                                dataTable = new DataTable();
                                                dataTable = global.rightParameter.dt.Clone();
                                                ds.Add(dataTable);
                                            }
                                            dataTable = new DataTable();
                                            dataTable = global.rightParameter.dt.Clone();
                                            int MI = 1;
                                            for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                            {
                                                switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                                                {
                                                    case 7:
                                                        if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                                                        {
                                                            ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                                            MI++;
                                                        }
                                                        dataTable = new DataTable();
                                                        dataTable = global.rightParameter.dt.Clone();
                                                        break;
                                                    default:
                                                        dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                                                        break;
                                                }
                                            }
                                            ds[MI - 1] = dataTable.Copy();
                                            for (int i = 0; i < ds[MSINDEX].Rows.Count; i++)
                                            {
                                                PointF pointF0 = new PointF();
                                                PointF pointF1 = new PointF();
                                                PointF pointF2 = new PointF();
                                                PointF curPointF0 = new PointF();
                                                PointF curPointF1 = new PointF();
                                                PointF curPointF2 = new PointF();
                                                switch (Convert.ToInt32(ds[MSINDEX].Rows[i][11].ToString()))
                                                {
                                                    case 1:
                                                    case 31:
                                                    case 61:
                                                    case 32:
                                                    case 63:
                                                    case 62:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                            pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());
                                                            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                    case 2:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);

                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                    case 4:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                            pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                            pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                            pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                    case 5:
                                                        try
                                                        {
                                                            pointF0.X = Convert.ToSingle(ds[MSINDEX].Rows[i][3].ToString());
                                                            pointF0.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][4].ToString());

                                                            pointF1.X = Convert.ToSingle(ds[MSINDEX].Rows[i][5].ToString());
                                                            pointF1.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][6].ToString());

                                                            pointF2.X = Convert.ToSingle(ds[MSINDEX].Rows[i][7].ToString());
                                                            pointF2.Y = Convert.ToSingle(ds[MSINDEX].Rows[i][8].ToString());

                                                            curPointF0 = CalibratedCoordinate(pointF0, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            curPointF1 = CalibratedCoordinate(pointF1, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            curPointF2 = CalibratedCoordinate(pointF2, global.rightParameter.BaseMarkPoint1[MSINDEX], global.rightParameter.BaseMarkPoint2[MSINDEX], global.rightParameter.CurMarkPoint1, global.rightParameter.CurMarkPoint2);
                                                            ds[MSINDEX].Rows[i][3] = (float)Math.Round((double)curPointF0.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][4] = (float)Math.Round((double)curPointF0.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][5] = (float)Math.Round((double)curPointF1.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][6] = (float)Math.Round((double)curPointF1.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                            ds[MSINDEX].Rows[i][7] = (float)Math.Round((double)curPointF2.X - global.rightParameter.CurMarkPoint1.X, 3);
                                                            ds[MSINDEX].Rows[i][8] = (float)Math.Round((double)curPointF2.Y - global.rightParameter.CurMarkPoint1.Y, 3);
                                                        }
                                                        catch { }
                                                        break;
                                                }
                                            }
                                            Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("右平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK1-->") + "X:" + global.rightParameter.BaseMarkPoint1[MSINDEX].X + " Y:" + global.rightParameter.BaseMarkPoint1[MSINDEX].Y +
                                                    Lang.T("变更为 X:") + global.rightParameter.CurMarkPoint1.X + " Y:" + global.rightParameter.CurMarkPoint1.Y);
                                            Common.Common.WriteMessage(true, ThisFile, "FixtakingTreadFun", (int)SystemErr.Err_None, Lang.T("右平台MARK点修正: 第") + MSINDEX + 1 + Lang.T("组 MARK2-->") + "X:" + global.rightParameter.BaseMarkPoint2[MSINDEX].X + " Y:" + global.rightParameter.BaseMarkPoint2[MSINDEX].Y +
                                                    Lang.T("变更为 X:") + global.rightParameter.CurMarkPoint2.X + " Y:" + global.rightParameter.CurMarkPoint2.Y);

                                            global.rightParameter.BaseMarkPoint1[MSINDEX].X = global.rightParameter.CurMarkPoint1.X;
                                            global.rightParameter.BaseMarkPoint1[MSINDEX].Y = global.rightParameter.CurMarkPoint1.Y;
                                            global.rightParameter.BaseMarkPoint2[MSINDEX].X = global.rightParameter.CurMarkPoint2.X;
                                            global.rightParameter.BaseMarkPoint2[MSINDEX].Y = global.rightParameter.CurMarkPoint2.Y;

                                            if (ds.Count == 1)
                                            {
                                                global.rightParameter.dt.Rows.Clear();
                                                global.rightParameter.dt = ds[0].Copy();
                                            }
                                            else
                                            {
                                                global.rightParameter.dt.Rows.Clear();
                                                for (int i = 0; i < ds.Count; i++)
                                                {
                                                    global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.rightParameter.BaseMarkPoint1[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.rightParameter.BaseMarkPoint2[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                                                    global.rightParameter.dt.Merge(ds[i]);
                                                }
                                                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                                                {
                                                    global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                                                }
                                            }

                                            this.Dispatcher.Invoke(new Action(() =>
                                            {
                                                RefreshDataGridFun();
                                            }));

                                            Thread threadStatus = new Thread(ThreadStatusFun);
                                            threadStatus.IsBackground = true;
                                            threadStatus.Start();
                                            Result = true;
                                            var timer = new System.Timers.Timer(500);
                                            timer.AutoReset = false;
                                            timer.Elapsed += OnTimedEvent;
                                            timer.Start();

                                            Shot = false;
                                            FSTEP = 90;

                                            break;
                                    }
                                }
                                break;
                            case 90:
                                Thread.Sleep(1000);
                                this.Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    MainWindow.cameraPage.curRect.Visibility = Visibility.Hidden;

                                }));

                                FSTEP = 200;

                                MarkRun = false;
                                //}
                                break;
                            case 100:
                                FSTEP = 200;
                                MarkRun = false;

                                MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);

                                if (global.CurrPlat.PlatName == 1)
                                    Common.Common.WriteMessage(false, ThisFile, "AllFixtaking", (int)SystemErr.Err_SYSTEM_Fixtaking_FAIL, Lang.T("操作:") + Lang.T("自动定点修正左平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);

                                else if (global.CurrPlat.PlatName == 2)
                                    Common.Common.WriteMessage(false, ThisFile, "AllFixtaking", (int)SystemErr.Err_SYSTEM_Fixtaking_FAIL, Lang.T("操作:") + Lang.T("自动定点修正右平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);



                                break;
                        }
                        Thread.Sleep(40);
                    }
                }

                bkeyIsEnable = true;
                //global.isKeyUnEnable = false;
                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();

                }
                isAllFixtakingHander = false;
                Run = false;
                this.Dispatcher.Invoke(() =>
                {
                    Cb_MarkGroupSelect.SelectedIndex = selectIndex;
                    Btn_Fixtaking.IsEnabled = true;
                    Btn_LeftTarget1.IsEnabled = true;
                    Bt_FixedPointSet.IsEnabled = true;
                    Btn_Left1.IsEnabled = true;
                    Btn_Left2.IsEnabled = true;
                    Btn_Left3.IsEnabled = true;
                    Btn_Left4.IsEnabled = true;
                    Btn_Left5.IsEnabled = true;
                    Btn_Left6.IsEnabled = true;
                    Btn_Left7.IsEnabled = true;
                    Btn_Left8.IsEnabled = true;
                    Btn_Left9.IsEnabled = true;
                    Btn_Left10.IsEnabled = true;
                    Btn_Left11.IsEnabled = true;
                    Btn_Left12.IsEnabled = true;
                    Btn_Left13.IsEnabled = true;
                    Btn_Left14.IsEnabled = true;
                    Btn_Left15.IsEnabled = true;
                    Btn_Left16.IsEnabled = true;
                    Btn_Left17.IsEnabled = true;
                    Btn_Left18.IsEnabled = true;
                    Btn_Left19.IsEnabled = true;
                    Btn_Left20.IsEnabled = true;
                    Btn_Left21.IsEnabled = true;
                    Btn_Left22.IsEnabled = true;
                    Btn_Left23.IsEnabled = true;
                    Btn_Left24.IsEnabled = true;
                    Btn_Left25.IsEnabled = true;
                    Btn_Left26.IsEnabled = true;
                    Btn_Left27.IsEnabled = true;
                    Btn_Left28.IsEnabled = true;
                    Btn_Left29.IsEnabled = true;
                    Btn_Left30.IsEnabled = true;
                    Btn_Left31.IsEnabled = true;
                    Btn_Left32.IsEnabled = true;
                    Cb_MuchMark.IsEnabled = true;
                    if (Convert.ToInt32(Tb_Workpiece.Text) > 1)
                    {
                        Btn_Alter.IsEnabled = true;
                    }
                    Btn_MuchMarkMake.IsEnabled = true; Btn_All.IsEnabled = true;
                    Btn_VisualParameters.IsEnabled = true;
                    Btn_FoolProof.IsEnabled = true;
                    Cb_MarkGroupSelect.IsEnabled = true;

                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                });
                isAllFixtakingHander = false;
                Run = false;
                return;
            ERR:
                isAllFixtakingHander = false;
                Run = false;
                msg = Common.Common.GetErrDescription(MoErr);
                if (MoErr != 0)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
                }
                bkeyIsEnable = true;
                //global.isKeyUnEnable = false;
                if (ho_ImageMark != null)
                {
                    ho_ImageMark.Dispose();

                }
                this.Dispatcher.Invoke(() =>
                {
                    Cb_MarkGroupSelect.SelectedIndex = selectIndex;
                    Btn_Fixtaking.IsEnabled = true;
                    Btn_LeftTarget1.IsEnabled = true;
                    Bt_FixedPointSet.IsEnabled = true;
                    Btn_Left1.IsEnabled = true;
                    Btn_Left2.IsEnabled = true;
                    Btn_Left3.IsEnabled = true;
                    Btn_Left4.IsEnabled = true;
                    Btn_Left5.IsEnabled = true;
                    Btn_Left6.IsEnabled = true;
                    Btn_Left7.IsEnabled = true;
                    Btn_Left8.IsEnabled = true;
                    Btn_Left9.IsEnabled = true;
                    Btn_Left10.IsEnabled = true;
                    Btn_Left11.IsEnabled = true;
                    Btn_Left12.IsEnabled = true;
                    Btn_Left13.IsEnabled = true;
                    Btn_Left14.IsEnabled = true;
                    Btn_Left15.IsEnabled = true;
                    Btn_Left16.IsEnabled = true;
                    Btn_Left17.IsEnabled = true;
                    Btn_Left18.IsEnabled = true;
                    Btn_Left19.IsEnabled = true;
                    Btn_Left20.IsEnabled = true;
                    Btn_Left21.IsEnabled = true;
                    Btn_Left22.IsEnabled = true;
                    Btn_Left23.IsEnabled = true;
                    Btn_Left24.IsEnabled = true;
                    Btn_Left25.IsEnabled = true;
                    Btn_Left26.IsEnabled = true;
                    Btn_Left27.IsEnabled = true;
                    Btn_Left28.IsEnabled = true;
                    Btn_Left29.IsEnabled = true;
                    Btn_Left30.IsEnabled = true;
                    Btn_Left31.IsEnabled = true;
                    Btn_Left32.IsEnabled = true;
                    Cb_MuchMark.IsEnabled = true;
                    if (Convert.ToInt32(Tb_Workpiece.Text) > 1)
                    {
                        Btn_Alter.IsEnabled = true;
                    }
                    Btn_MuchMarkMake.IsEnabled = true; Btn_All.IsEnabled = true;
                    Btn_VisualParameters.IsEnabled = true;
                    Btn_FoolProof.IsEnabled = true;
                    Cb_MarkGroupSelect.IsEnabled = true;

                    MainWindow.cameraPage.ellipse1.Visibility = Visibility.Hidden;
                });
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
            }
            isAllFixtakingHander = false;
            Run = false;
        }

        private bool[] KEYPRESS = new bool[8] { true, true, true, true, true, true, true, true };
        private bool[] CTIME = new bool[8] { true, true, true, true, true, true, true, true };
        //DateTime dt1 = DateTime.Now;
        private DateTime[] dtPress = new DateTime[8];

        private void Btn_Alter_Click(object sender, RoutedEventArgs e)
        {
            Cb_MarkGroupSelect.Items.Clear();
            VisualParametersPopup.IsOpen = false;
            MessageBoxResult result = MessageBox.Show(Lang.T("即将变更工件数，请确认！"), Lang.T("消息提示"), MessageBoxButton.OKCancel);
            if (result == MessageBoxResult.OK)
            {
                try
                {
                    Cb_MarkGroupSelect.Items.Clear();
                    Cb_MuchMark.IsChecked = false;

                    Tb_MarkGroupSelect.Visibility = Visibility.Visible;
                    Cb_MarkGroupSelect.Visibility = Visibility.Hidden;
                    MSINDEX = 0;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        Btn_MuchMarkMake.IsEnabled = true;
                        ds.Clear();
                        DataTable dataTable = new DataTable();
                        dataTable = global.leftParameter.dt.Clone();
                        for (int i = 0; i < global.leftParameter.Workpiece; i++)
                        {
                            dataTable = new DataTable();
                            dataTable = global.leftParameter.dt.Clone();
                            ds.Add(dataTable);
                        }
                        dataTable = new DataTable();
                        dataTable = global.leftParameter.dt.Clone();
                        int MI = 1;
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                        {
                            switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                            {
                                case 7:
                                    if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                                    {
                                        //这里逻辑判定有问题 
                                        if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2 < ds.Count() - 1)
                                        {
                                            ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                            MI++;
                                        }
                                    }
                                    dataTable = new DataTable();
                                    dataTable = global.leftParameter.dt.Clone();
                                    break;
                                default:
                                    dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                                    break;
                            }
                        }
                        ds[MI - 1] = dataTable.Copy();
                        global.leftParameter.dt.Rows.Clear();
                        global.leftParameter.dt = ds[0].Copy();
                        for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                            global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                        global.leftParameter.Workpiece = 1;
                        Tb_Workpiece.Text = "1";
                        MainWindow.mainWindow.SetLeftCutAmount();
                        MainWindow.mainWindow.SetLeftCutAmountUI();
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        Btn_MuchMarkMake.IsEnabled = true;
                        ds.Clear();
                        DataTable dataTable = new DataTable();
                        dataTable = global.rightParameter.dt.Clone();
                        for (int i = 0; i < global.rightParameter.Workpiece; i++)
                        {
                            dataTable = new DataTable();
                            dataTable = global.rightParameter.dt.Clone();
                            ds.Add(dataTable);
                        }
                        dataTable = new DataTable();
                        dataTable = global.rightParameter.dt.Clone();
                        int MI = 1;
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                        {
                            switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                            {
                                case 7:
                                    if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                                    {
                                        //ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                        //MI++;

                                        //这里逻辑判定有问题 
                                        if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2 < ds.Count() - 1)
                                        {
                                            ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                            MI++;
                                        }
                                    }
                                    dataTable = new DataTable();
                                    dataTable = global.rightParameter.dt.Clone();
                                    break;
                                default:
                                    dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                                    break;
                            }
                        }
                        ds[MI - 1] = dataTable.Copy();
                        global.rightParameter.dt.Rows.Clear();
                        global.rightParameter.dt = ds[0].Copy();
                        for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                            global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                        global.rightParameter.Workpiece = 1;
                        Tb_Workpiece.Text = "1";
                        MainWindow.mainWindow.SetRightCutAmount();
                        MainWindow.mainWindow.SetRightCutAmountUI();
                    }
                    RefreshDataGridFun();
                    int CT = 1;
                    if (global.CurrPlat.PlatName == 1)
                    {
                        CT = global.leftParameter.Workpiece;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        CT = global.rightParameter.Workpiece;
                    }


                    myGrid.Height = 600 * CT / 16;
                    if (myGrid.Height < 600 * 5 / 16)
                        myGrid.Height = 600 * 5 / 16;
                    for (int i = 0; i < CT; i++)
                    {
                        var tb = myGrid.Children
                        .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                        .OfType<TextBlock>() // and select only Rectangles 
                        .Where(c => Grid.GetRow(c) == i);
                        var btn = myGrid.Children
                        .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                        .OfType<Button>() // and select only Rectangles 
                        .Where(c => Grid.GetRow(c) == i);
                        TextBlock t = tb.First();
                        t.Visibility = Visibility.Visible;
                        Button b1 = btn.First();
                        b1.Visibility = Visibility.Visible;
                        b1.IsEnabled = true;
                        Button b2 = btn.Last();
                        b2.Visibility = Visibility.Visible;
                        b2.IsEnabled = true;
                        RowDefinition rowDef = myGrid.RowDefinitions[i];
                        rowDef.Height = new GridLength(1, GridUnitType.Star);
                    }

                    for (int i = CT; i < 16; i++)
                    {
                        var tb = myGrid.Children
                        .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                        .OfType<TextBlock>() // and select only Rectangles 
                        .Where(c => Grid.GetRow(c) == i);
                        var btn = myGrid.Children
                        .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                        .OfType<Button>() // and select only Rectangles 
                        .Where(c => Grid.GetRow(c) == i);
                        TextBlock t = tb.First();
                        t.Visibility = Visibility.Hidden;
                        Button b1 = btn.First();
                        b1.Visibility = Visibility.Hidden;
                        b1.IsEnabled = false;
                        Button b2 = btn.Last();
                        b2.Visibility = Visibility.Hidden;
                        b2.IsEnabled = false;
                        RowDefinition rowDef = myGrid.RowDefinitions[i];
                        rowDef.Height = new GridLength(0, GridUnitType.Star);
                    }

                    if (global.CurrPlat.PlatName == 1)
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Alter_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("变更左平台信息：按下"));

                    else if (global.CurrPlat.PlatName == 2)
                        Common.Common.WriteMessage(true, ThisFile, "Btn_Alter_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("变更右平台信息：按下"));

                }
                catch (Exception ex)
                {
                    if (global.CurrPlat.PlatName == 1)
                        Common.Common.WriteMessage(false, ThisFile, "Btn_Alter_Click", (int)SystemErr.Err_SYSTEM_Alter_FAIL, Lang.T("操作:") + Lang.T("变更左平台信息：按下异常") + ex);

                    else if (global.CurrPlat.PlatName == 2)
                        Common.Common.WriteMessage(false, ThisFile, "Btn_Alter_Click", (int)SystemErr.Err_SYSTEM_Alter_FAIL, Lang.T("操作:") + Lang.T("变更右平台信息：按下异常") + ex);

                }
            }
        }

        private void Cb_MuchMark_Checked(object sender, RoutedEventArgs e)
        {
            if (Cb_MuchMark.IsFocused)
            {
                //global.rightParameter.Workpiece = 6;
                Tb_MarkGroupSelect.Visibility = Visibility.Visible;
                Cb_MarkGroupSelect.Visibility = Visibility.Visible;
                Cb_MarkGroupSelect.SelectedIndex = 0;
                Btn_MuchMarkMake.IsEnabled = true;
                int CT = 1;
                if (global.CurrPlat.PlatName == 1)
                {
                    CT = global.leftParameter.Workpiece;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CT = global.rightParameter.Workpiece;
                }
                myGrid.Height = 600 * CT / 16;
                if (myGrid.Height < 600 * 5 / 16)
                    myGrid.Height = 600 * 5 / 16;
                for (int i = 0; i < CT; i++)
                {
                    var tb = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<TextBlock>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    var btn = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<Button>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    TextBlock t = tb.First();
                    t.Visibility = Visibility.Visible;
                    Button b1 = btn.First();
                    b1.Visibility = Visibility.Visible;
                    b1.IsEnabled = true;
                    Button b2 = btn.Last();
                    b2.Visibility = Visibility.Visible;
                    b2.IsEnabled = true;
                    RowDefinition rowDef = myGrid.RowDefinitions[i];
                    rowDef.Height = new GridLength(1, GridUnitType.Star);
                }

                for (int i = CT; i < 16; i++)
                {
                    var tb = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<TextBlock>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    var btn = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<Button>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    TextBlock t = tb.First();
                    t.Visibility = Visibility.Hidden;
                    Button b1 = btn.First();
                    b1.Visibility = Visibility.Hidden;
                    b1.IsEnabled = false;
                    Button b2 = btn.Last();
                    b2.Visibility = Visibility.Hidden;
                    b2.IsEnabled = false;
                    RowDefinition rowDef = myGrid.RowDefinitions[i];
                    rowDef.Height = new GridLength(0, GridUnitType.Star);
                }
            }
        }

        private void Cb_MuchMark_Unchecked(object sender, RoutedEventArgs e)
        {
            if (Cb_MuchMark.IsFocused)
            {
                //global.rightParameter.Workpiece = 6;
                Tb_MarkGroupSelect.Visibility = Visibility.Hidden;
                Cb_MarkGroupSelect.Visibility = Visibility.Hidden;
                Btn_MuchMarkMake.IsEnabled = true;
                int CT = 1;
                if (global.CurrPlat.PlatName == 1)
                {
                    CT = global.leftParameter.Workpiece;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    CT = global.rightParameter.Workpiece;
                }
                myGrid.Height = 600 * CT / 16;
                if (myGrid.Height < 600 * 5 / 16)
                    myGrid.Height = 600 * 5 / 16;
                for (int i = 0; i < CT; i++)
                {
                    var tb = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<TextBlock>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    var btn = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<Button>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    TextBlock t = tb.First();
                    t.Visibility = Visibility.Visible;
                    Button b1 = btn.First();
                    b1.Visibility = Visibility.Visible;
                    b1.IsEnabled = true;
                    Button b2 = btn.Last();
                    b2.Visibility = Visibility.Visible;
                    b2.IsEnabled = true;
                    RowDefinition rowDef = myGrid.RowDefinitions[i];
                    rowDef.Height = new GridLength(1, GridUnitType.Star);
                }

                for (int i = CT; i < 16; i++)
                {
                    var tb = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<TextBlock>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    var btn = myGrid.Children
                    .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                    .OfType<Button>() // and select only Rectangles 
                    .Where(c => Grid.GetRow(c) == i);
                    TextBlock t = tb.First();
                    t.Visibility = Visibility.Hidden;
                    Button b1 = btn.First();
                    b1.Visibility = Visibility.Hidden;
                    b1.IsEnabled = false;
                    Button b2 = btn.Last();
                    b2.Visibility = Visibility.Hidden;
                    b2.IsEnabled = false;
                    RowDefinition rowDef = myGrid.RowDefinitions[i];
                    rowDef.Height = new GridLength(0, GridUnitType.Star);
                }
            }
        }

        private void Btn_MuchMarkMake_Click(object sender, RoutedEventArgs e)
        {
            VisualParametersPopup.IsOpen = false;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.ImageMark1 == null || global.leftParameter.ImageMark1[MSINDEX] == null ||
                    global.leftParameter.ImageMark2 == null || global.leftParameter.ImageMark2[MSINDEX] == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }
            else
            {
                if (global.rightParameter.ImageMark1 == null || global.rightParameter.ImageMark1[MSINDEX] == null ||
                   global.rightParameter.ImageMark2 == null || global.rightParameter.ImageMark2[MSINDEX] == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }

            if ((bool)Cb_MuchMark.IsChecked)
            {

                MuchMarkMakePopup5.VerticalOffset = -MuchMarkMakePopup1Grid.Height - 40;
                MuchMarkMakePopup5.HorizontalOffset = MainWindow.cameraPage.canvas.Width;
                MuchMarkMakePopup5.IsOpen = true;
            }
            else
            {
                MuchMarkMakePopup1.VerticalOffset = -MuchMarkMakePopup1Grid.Height - 40;
                MuchMarkMakePopup1.HorizontalOffset = MainWindow.cameraPage.canvas.Width;
                MuchMarkMakePopup1.IsOpen = true;
            }

            Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
            Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
            Canvas.SetLeft(MainWindow.cameraPage.rect1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect1.Width / 2);
            Canvas.SetTop(MainWindow.cameraPage.rect1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect1.Height / 2);
            MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
            MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;

            if (global.CurrPlat.PlatName == 1)
                Common.Common.WriteMessage(true, ThisFile, "Btn_MuchMarkMake_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("多MARK点制作左平台信息：按下"));

            else if (global.CurrPlat.PlatName == 2)
                Common.Common.WriteMessage(true, ThisFile, "Btn_MuchMarkMake_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("多MARK点制作右平台信息：按下"));

        }

        private void OnTimedEvent2(Object source, System.Timers.ElapsedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                MuchMarkInfoPopup.IsOpen = false;
            }));
        }

        private void Btn_MuchMarkOk_Click(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(Tb_MuchMarkX.Text) < 1 || Convert.ToInt32(Tb_MuchMarkY.Text) < 1
            || (Convert.ToInt32(Tb_MuchMarkX.Text) == 1 && Convert.ToInt32(Tb_MuchMarkY.Text) == 1) ||
            (Convert.ToInt32(Tb_MuchMarkX.Text) * Convert.ToInt32(Tb_MuchMarkY.Text)) > 16)
            {
                Tb_MuchMarkInfo.Text = Lang.T("数量须大于1小于等于16，请重新输入！");
                MuchMarkInfoPopup.VerticalOffset = MainWindow.cameraPage.canvas.Height / 2;
                MuchMarkInfoPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width * 1.3 / 3;
                MuchMarkInfoPopup.IsOpen = true;
                var timer1 = new System.Timers.Timer(2000);
                timer1.AutoReset = false;
                timer1.Elapsed += OnTimedEvent2;
                timer1.Start();
                return;
            }
            MuchMarkMakePopup1.IsOpen = false;
            Thread muchMarkVisionThread = new Thread(MuchMarkVisionThreadFun);
            muchMarkVisionThread.IsBackground = true;
            muchMarkVisionThread.Start();
        }

        private void Btn_MuchMarkCancel_Click(object sender, RoutedEventArgs e)
        {
            MarkRun = false;
            STEP = 200;
            MuchMarkMakePopup1.IsOpen = false;
            Bt_FixedPointSet.IsEnabled = true;
            Btn_Fixtaking.IsEnabled = true;
            Btn_All.IsEnabled = true;
            Btn_LeftTarget1.IsEnabled = true;
            Btn_Alter.IsEnabled = true;
            Cb_MuchMark.IsEnabled = true;
            Cb_MarkGroupSelect.IsEnabled = true;
            Btn_MuchMarkMake.IsEnabled = true;
            myGrid.IsEnabled = true;
        }

        private void MuchMarkVisionThreadFun()
        {
            int nAxis = 0;
            bool runstate = false;
            float curpos = 0;
            //float curpos1 = 0;
            msg = "";
            int err = 0;
            //PointF curPointF0 = new PointF();
            //PointF curPointF1 = new PointF();
            //PointF curPointF = new PointF();
            MarkRun = true;
            STEP = 0;
            int OSTEP = 0;
            while (MarkRun)
            {
                switch (STEP)
                {
                    case 0:
                        MoveToCameraFocalDistance(true,ref MoErr);
                        if (MoErr != 0) goto ERR;
                        STEP = 1;
                        break;
                    case 1:
                        nAxis = global.CurrCut.AxisZ;
                        runstate = false;
                        curpos = 0;
                        global.motion.IsStop(nAxis, ref runstate, ref err);
                        global.motion.GetPosition(nAxis, ref curpos, ref err);
                        if (runstate)
                        {
                            float dst = 0;
                            if (global.CurrPlat.PlatName == 1)
                                dst = global.leftParameter.CameraFocalDistance;
                            else if (global.CurrPlat.PlatName == 2)
                                dst = global.rightParameter.CameraFocalDistance;
                            if (curpos > dst - 0.1 && curpos < dst + 0.1)
                            {
                                STEP = 2;
                            }
                            else
                            {
                                msg = Lang.T("Z轴没有移动到焦点位置！");
                                OSTEP = STEP;
                                STEP = 100;
                            }
                        }
                        break;
                    case 2:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                if (Convert.ToInt32(Tb_MuchMarkX.Text) > 1)
                                {
                                    MuchMarkMakePopup1.IsOpen = false;

                                    MuchMarkMakePopup2.VerticalOffset = -MuchMarkMakePopup2Grid.Height - 40;
                                    MuchMarkMakePopup2.HorizontalOffset = MainWindow.cameraPage.canvas.Width;
                                    MuchMarkMakePopup2.IsOpen = true;
                                    STEP = 300;
                                }
                                else
                                {
                                    MuchMarkMakePopup1.IsOpen = false;
                                    //Bb_CopyVisionStart.Text = System.Windows.Application.Current.Resources["CURRENT_SETTING_VERTICAL_Y_COPY_ARRAY_OPTICAL"] as string;
                                    MuchMarkMakePopup3.VerticalOffset = -MuchMarkMakePopup3Grid.Height - 40;
                                    MuchMarkMakePopup3.HorizontalOffset = MainWindow.cameraPage.canvas.Width;
                                    MuchMarkMakePopup3.IsOpen = true;
                                    STEP = 301;
                                }
                            }));
                        }
                        catch { }
                        break;
                    case 3:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MuchMarkMakePopup1.IsOpen = false;
                                MuchMarkMakePopup2.IsOpen = false;
                                MuchMarkMakePopup3.VerticalOffset = -MuchMarkMakePopup3Grid.Height - 40;
                                MuchMarkMakePopup3.HorizontalOffset = MainWindow.cameraPage.canvas.Width;
                                MuchMarkMakePopup3.IsOpen = true;
                                STEP = 302;
                            }));
                        }
                        catch { }
                        break;
                    case 4:
                        try
                        {
                            Dispatcher.Invoke(new Action(() =>
                            {
                                MuchMarkMakePopup1.IsOpen = false;
                                MuchMarkMakePopup2.IsOpen = false;
                                MuchMarkMakePopup3.IsOpen = false;
                                MuchMarkMakePopup4.VerticalOffset = -MuchMarkMakePopup4Grid.Height - 40;
                                MuchMarkMakePopup4.HorizontalOffset = MainWindow.cameraPage.canvas.Width;
                                MuchMarkMakePopup4.IsOpen = true;
                                STEP = 303;
                            }));
                        }
                        catch { }
                        break;
                    case 100:
                        STEP = 200;
                        MarkRun = false;
                        MessageBox.Show(msg, Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);


                        if (global.CurrPlat.PlatName == 1)
                            Common.Common.WriteMessage(false, ThisFile, "MuchMarkVisionThreadFun", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("左平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);

                        else if (global.CurrPlat.PlatName == 2)
                            Common.Common.WriteMessage(false, ThisFile, "MuchMarkVisionThreadFun", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("右平台当前步数:") + OSTEP.ToString() + Lang.T("信息：") + msg);

                        break;
                }
                Thread.Sleep(30);
            }
            return;
        ERR:
            msg = Common.Common.GetErrDescription(MoErr);
            if (MoErr != 0)
            {
                Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Error);
            }
        }

        private void Btn_MuchMarkXOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int err = 0;
                Thread.Sleep(global.systemParameter.MarkDelay);
                global.Shot = true;
                Thread.Sleep(30);
                Bitmap ho_Image = null;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                if (ho_Image == null)
                {
                    msg = Lang.T("相机获取图像失败");
                    STEP = 100;
                    //Shot = false;
                    return;
                }
                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();

                }
                global.Shot = false;

                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;

                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                //搜索区域
                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;


                threadParam.CurMarkIndex = 1;

                if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        EndXMarkPoint.X = global.leftParameter.CurMarkPoint1.X;
                        EndXMarkPoint.Y = global.leftParameter.CurMarkPoint1.Y;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        EndXMarkPoint.X = global.rightParameter.CurMarkPoint1.X;
                        EndXMarkPoint.Y = global.rightParameter.CurMarkPoint1.Y;
                    }
                    int ctY = Convert.ToInt32(Tb_MuchMarkY.Text);
                    if (ctY > 1)
                    {
                        STEP = 3;
                    }
                    else
                    {
                        STEP = 4;
                    }

                }
                else
                {
                    if (threadParam.ho_Image != null)
                    {
                        threadParam.ho_Image.Dispose();

                    }
                    Tb_MuchMarkInfo.Text = Lang.T("Mark获取失败，请重新输入！");
                    MuchMarkInfoPopup.VerticalOffset = MainWindow.cameraPage.canvas.Height / 2;
                    MuchMarkInfoPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width * 1.3 / 3;
                    MuchMarkInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent2;
                    timer1.Start();
                }

            }
            catch (Exception ex)
            {

                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(false, ThisFile, "Btn_MuchMarkXOk_Click", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("左平台信息:") + ex.Message);

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(false, ThisFile, "Btn_MuchMarkXOk_Click", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("右平台信息:") + ex.Message);
            }
        }

        private void Btn_MuchMarkXCancel_Click(object sender, RoutedEventArgs e)
        {
            MarkRun = false;
            STEP = 200;
            MuchMarkMakePopup2.IsOpen = false;
            Bt_FixedPointSet.IsEnabled = true;
            Btn_Fixtaking.IsEnabled = true;
            Btn_All.IsEnabled = true;
            Btn_LeftTarget1.IsEnabled = true;
            //Btn_Alter.IsEnabled = true;
            SingleMarkUIEnabled();
            Cb_MuchMark.IsEnabled = true;
            // Cb_MarkGroupSelect.IsEnabled = true;
            Btn_MuchMarkMake.IsEnabled = true;
            myGrid.IsEnabled = true;
        }

        private void Btn_MuchMarkYOk_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Thread.Sleep(global.systemParameter.MarkDelay);
                global.Shot = true;
                Thread.Sleep(30);
                Bitmap ho_Image = null;
                int err = 0;
                MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
                if (ho_Image == null)
                {
                    msg = Lang.T("相机获取图像失败");
                    STEP = 100;
                    //Shot = false;
                    return;
                }
                ThreadParam threadParam = new ThreadParam();
                threadParam.ho_Image = (Bitmap)ho_Image.Clone();
                if (ho_Image != null)
                {
                    ho_Image.Dispose();

                }
                global.Shot = false;

                //控件容器大小
                threadParam.rectangleView.X = 0;
                threadParam.rectangleView.Y = 0;
                threadParam.rectangleView.Width = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.rectangleView.Height = (float)MainWindow.cameraPage.canvas.Height;
                //图片相对容器坐标
                threadParam.rectangle.X = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.rectangle.Y = (float)(MainWindow.cameraPage.rect.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.rectangle.Width = (float)MainWindow.cameraPage.rect.Width;
                threadParam.rectangle.Height = (float)MainWindow.cameraPage.rect.Height;
                //搜索区域
                threadParam.SerachRectangle.X = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).X;
                threadParam.SerachRectangle.Y = (float)(MainWindow.cameraPage.rect1.TransformToAncestor(MainWindow.cameraPage.canvas).Transform(new System.Windows.Point(0, 0))).Y;
                threadParam.SerachRectangle.Width = (float)MainWindow.cameraPage.rect1.Width;
                threadParam.SerachRectangle.Height = (float)MainWindow.cameraPage.rect1.Height;

                threadParam.ViewWidth = (float)MainWindow.cameraPage.canvas.Width;
                threadParam.ViewHeight = (float)MainWindow.cameraPage.canvas.Height;
                threadParam.CurMarkIndex = 1;

                if (Mark.MarkTool.AutoFindMark(threadParam, MSINDEX, ref err))
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        EndYMarkPoint.X = global.leftParameter.CurMarkPoint1.X;
                        EndYMarkPoint.Y = global.leftParameter.CurMarkPoint1.Y;
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        EndYMarkPoint.X = global.rightParameter.CurMarkPoint1.X;
                        EndYMarkPoint.Y = global.rightParameter.CurMarkPoint1.Y;
                    }
                    STEP = 4;
                }
                else
                {
                    if (threadParam.ho_Image != null)
                    {
                        threadParam.ho_Image.Dispose();

                    }
                    Tb_MuchMarkInfo.Text = Lang.T("Mark获取失败，请重新输入！");
                    MuchMarkInfoPopup.VerticalOffset = MainWindow.cameraPage.canvas.Height / 2;
                    MuchMarkInfoPopup.HorizontalOffset = MainWindow.cameraPage.canvas.Width * 1.3 / 3;
                    MuchMarkInfoPopup.IsOpen = true;
                    var timer1 = new System.Timers.Timer(2000);
                    timer1.AutoReset = false;
                    timer1.Elapsed += OnTimedEvent2;
                    timer1.Start();
                }

            }
            catch (Exception ex)
            {
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(false, ThisFile, "Btn_MuchMarkYOk", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("左平台信息:") + ex.Message);

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(false, ThisFile, "Btn_MuchMarkYOk", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("右平台信息:") + ex.Message);
            }
        }

        private void Btn_MuchMarkYCancel_Click(object sender, RoutedEventArgs e)
        {
            MarkRun = false;
            STEP = 200;
            MuchMarkMakePopup3.IsOpen = false;
            Bt_FixedPointSet.IsEnabled = true;
            Btn_Fixtaking.IsEnabled = true;
            Btn_All.IsEnabled = true;
            Btn_LeftTarget1.IsEnabled = true;
            //Btn_Alter.IsEnabled = true;
            SingleMarkUIEnabled();
            Cb_MuchMark.IsEnabled = true;
            // Cb_MarkGroupSelect.IsEnabled = true;
            Btn_MuchMarkMake.IsEnabled = true;
            myGrid.IsEnabled = true;
        }

        /// <summary>
        /// 多mark点设置完成
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_MuchMarkEndOk_Click(object sender, RoutedEventArgs e)
        {
            ThreadMuchMarkMakeFun();
            MuchMarkMakePopup4.IsOpen = false;
            myGrid.IsEnabled = true;
            Bt_FixedPointSet.IsEnabled = true;
            Btn_Fixtaking.IsEnabled = true;
            Btn_All.IsEnabled = true;
            Btn_LeftTarget1.IsEnabled = true;
            Btn_Alter.IsEnabled = true;
            Cb_MuchMark.IsEnabled = true;
            Cb_MarkGroupSelect.IsEnabled = true;
            Btn_MuchMarkMake.IsEnabled = true;
            myGrid.IsEnabled = true;
            if (global.CurrPlat.PlatName == 1)
            {
                ds.Clear();
                DataTable dataTable = new DataTable();
                dataTable = global.leftParameter.dt.Clone();
                for (int i = 0; i < global.leftParameter.Workpiece; i++)
                {
                    dataTable = new DataTable();
                    dataTable = global.leftParameter.dt.Clone();
                    ds.Add(dataTable);
                }
                dataTable = new DataTable();
                dataTable = global.leftParameter.dt.Clone();
                int MI = 1;
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                {
                    if (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()) == 7)
                    {
                        int index = Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2;
                        if (index >= global.leftParameter.Workpiece - 1) break;
                    }

                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                            {

                                ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                MI++;
                            }
                            dataTable = new DataTable();
                            dataTable = global.leftParameter.dt.Clone();
                            break;
                        default:
                            dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                            break;
                    }
                }
                ds[MI - 1] = dataTable.Copy();
                global.leftParameter.dt.Rows.Clear();
                //global.leftParameter.dt = ds[0].Copy();
                for (int i = 0; i < global.leftParameter.Workpiece; i++)
                {
                    global.leftParameter.dt.Rows.Add((global.leftParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.leftParameter.BaseMarkPoint1[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.leftParameter.BaseMarkPoint2[i].X.ToString("f3"), global.leftParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                    global.leftParameter.dt.Merge(ds[i]);
                }
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                    global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                //global.leftParameter.Workpiece = 1;
                //Tb_Workpiece.Text = "1";
                MainWindow.mainWindow.SetLeftCutAmount();
                MainWindow.mainWindow.SetLeftCutAmountUI();
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                ds.Clear();
                DataTable dataTable = new DataTable();
                dataTable = global.rightParameter.dt.Clone();
                for (int i = 0; i < global.rightParameter.Workpiece; i++)
                {
                    dataTable = new DataTable();
                    dataTable = global.rightParameter.dt.Clone();
                    ds.Add(dataTable);
                }
                dataTable = new DataTable();
                dataTable = global.rightParameter.dt.Clone();
                int MI = 1;
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                {


                    if (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()) == 7)
                    {
                        int index = Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2;
                        if (index >= global.rightParameter.Workpiece - 1)
                        {
                            break;
                        }
                    }
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                            {

                                ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                MI++;
                            }
                            dataTable = new DataTable();
                            dataTable = global.rightParameter.dt.Clone();
                            break;
                        default:
                            dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                            break;
                    }
                }
                ds[MI - 1] = dataTable.Copy();
                global.rightParameter.dt.Rows.Clear();
                for (int i = 0; i < global.rightParameter.Workpiece; i++)
                {
                    global.rightParameter.dt.Rows.Add((global.rightParameter.dt.Rows.Count + 1).ToString(), "M", (i + 1).ToString(), global.rightParameter.BaseMarkPoint1[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint1[i].Y.ToString("f3"), "", "", global.rightParameter.BaseMarkPoint2[i].X.ToString("f3"), global.rightParameter.BaseMarkPoint2[i].Y.ToString("f3"), "10", "20", 7);
                    global.rightParameter.dt.Merge(ds[i]);
                }
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                    global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                //global.rightParameter.Workpiece = 1;
                //Tb_Workpiece.Text = "1";
                MainWindow.mainWindow.SetRightCutAmount();
                MainWindow.mainWindow.SetRightCutAmountUI();
            }
            RefreshDataGridFun();
            int CT = 1;
            if (global.CurrPlat.PlatName == 1)
            {
                CT = global.leftParameter.Workpiece;
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                CT = global.rightParameter.Workpiece;
            }
            myGrid.Height = 600 * CT / 16;
            if (myGrid.Height < 600 * 5 / 16)
                myGrid.Height = 600 * 5 / 16;
            for (int i = 0; i < CT; i++)
            {
                var tb = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<TextBlock>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                var btn = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<Button>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                TextBlock t = tb.First();
                t.Visibility = Visibility.Visible;
                Button b1 = btn.First();
                b1.Visibility = Visibility.Visible;
                b1.IsEnabled = true;
                Button b2 = btn.Last();
                b2.Visibility = Visibility.Visible;
                b2.IsEnabled = true;
                RowDefinition rowDef = myGrid.RowDefinitions[i];
                rowDef.Height = new GridLength(1, GridUnitType.Star);
            }

            for (int i = CT; i < 16; i++)
            {
                var tb = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<TextBlock>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                var btn = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<Button>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                TextBlock t = tb.First();
                t.Visibility = Visibility.Hidden;
                Button b1 = btn.First();
                b1.Visibility = Visibility.Hidden;
                b1.IsEnabled = false;
                Button b2 = btn.Last();
                b2.Visibility = Visibility.Hidden;
                b2.IsEnabled = false;
                RowDefinition rowDef = myGrid.RowDefinitions[i];
                rowDef.Height = new GridLength(0, GridUnitType.Star);
            }
        }

        private void Btn_MuchMarkEndCancel_Click(object sender, RoutedEventArgs e)
        {
            MarkRun = false;
            STEP = 200;
            MuchMarkMakePopup4.IsOpen = false;
            Bt_FixedPointSet.IsEnabled = true;
            Btn_Fixtaking.IsEnabled = true;
            Btn_All.IsEnabled = true;
            Btn_LeftTarget1.IsEnabled = true;
            //  Btn_Alter.IsEnabled = true;
            SingleMarkUIEnabled();
            Cb_MuchMark.IsEnabled = true;
            // Cb_MarkGroupSelect.IsEnabled = true;
            Btn_MuchMarkMake.IsEnabled = true;
            myGrid.IsEnabled = true;
        }

        private void ThreadMuchMarkMakeFun()
        {
            try
            {
                float dstX1 = 0;
                float dstY1 = 0;
                int ctX = 1;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    ctX = Convert.ToInt32(Tb_MuchMarkX.Text);
                }));
                if (ctX > 1)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        dstX1 = (EndXMarkPoint.X - global.leftParameter.BaseMarkPoint1[0].X) / (ctX - 1);
                        dstY1 = (EndXMarkPoint.Y - global.leftParameter.BaseMarkPoint1[0].Y) / (ctX - 1);
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        dstX1 = (EndXMarkPoint.X - global.rightParameter.BaseMarkPoint1[0].X) / (ctX - 1);
                        dstY1 = (EndXMarkPoint.Y - global.rightParameter.BaseMarkPoint1[0].Y) / (ctX - 1);
                    }
                }
                float dstX2 = 0;
                float dstY2 = 0;
                int ctY = 1;
                this.Dispatcher.Invoke(new Action(() =>
                {
                    ctY = Convert.ToInt32(Tb_MuchMarkY.Text);
                    Cb_MarkGroupSelect.Items.Clear();
                    for (int i = 0; i < ctX * ctY; i++)
                        Cb_MarkGroupSelect.Items.Add((i + 1));
                    Cb_MarkGroupSelect.SelectedIndex = 0;
                    Tb_Workpiece.Text = (ctX * ctY).ToString();
                }));
                if (ctY > 1)
                {
                    if (global.CurrPlat.PlatName == 1)
                    {
                        dstX2 = (EndYMarkPoint.X - global.leftParameter.BaseMarkPoint1[0].X) / (ctY - 1);
                        dstY2 = (EndYMarkPoint.Y - global.leftParameter.BaseMarkPoint1[0].Y) / (ctY - 1);
                    }
                    else if (global.CurrPlat.PlatName == 2)
                    {
                        dstX2 = (EndYMarkPoint.X - global.rightParameter.BaseMarkPoint1[0].X) / (ctY - 1);
                        dstY2 = (EndYMarkPoint.Y - global.rightParameter.BaseMarkPoint1[0].Y) / (ctY - 1);
                    }
                }
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.Workpiece = ctX * ctY;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.Workpiece = ctX * ctY;
                }
                if (ctX > 1 && ctY > 1)
                {
                    for (int i = 0; i < ctY; i++)
                    {
                        for (int j = 0; j < ctX; j++)
                        {
                            if (i == 0 && j == 0)
                            {
                                //j++;
                                continue;
                            }
                            if (global.CurrPlat.PlatName == 1)
                            {

                                global.leftParameter.BaseMarkPoint1[i * ctX + j].X = global.leftParameter.BaseMarkPoint1[0].X + dstX1 * j + dstX2 * i;
                                global.leftParameter.BaseMarkPoint1[i * ctX + j].Y = global.leftParameter.BaseMarkPoint1[0].Y + dstY1 * j + dstY2 * i;
                                global.leftParameter.BaseMarkPoint2[i * ctX + j].X = global.leftParameter.BaseMarkPoint2[0].X + dstX1 * j + dstX2 * i;
                                global.leftParameter.BaseMarkPoint2[i * ctX + j].Y = global.leftParameter.BaseMarkPoint2[0].Y + dstY1 * j + dstY2 * i;
                                global.leftParameter.ImageMark1[i * ctX + j] = (Bitmap)global.leftParameter.ImageMark1[0].Clone();
                                global.leftParameter.ImageMark2[i * ctX + j] = (Bitmap)global.leftParameter.ImageMark2[0].Clone();
                                global.leftParameter.SearchRectangle1[i * ctX + j] = global.leftParameter.SearchRectangle1[0];
                                global.leftParameter.CircleRadius1[i * ctX + j] = global.leftParameter.CircleRadius1[0];
                                global.leftParameter.SearchRectangle2[i * ctX + j] = global.leftParameter.SearchRectangle2[0];
                                global.leftParameter.CircleRadius2[i * ctX + j] = global.leftParameter.CircleRadius2[0];
                            }
                            else if (global.CurrPlat.PlatName == 2)
                            {
                                global.rightParameter.BaseMarkPoint1[i * ctX + j].X = global.rightParameter.BaseMarkPoint1[0].X + dstX1 * j + dstX2 * i;
                                global.rightParameter.BaseMarkPoint1[i * ctX + j].Y = global.rightParameter.BaseMarkPoint1[0].Y + dstY1 * j + dstY2 * i;
                                global.rightParameter.BaseMarkPoint2[i * ctX + j].X = global.rightParameter.BaseMarkPoint2[0].X + dstX1 * j + dstX2 * i;
                                global.rightParameter.BaseMarkPoint2[i * ctX + j].Y = global.rightParameter.BaseMarkPoint2[0].Y + dstY1 * j + dstY2 * i;
                                global.rightParameter.ImageMark1[i * ctX + j] = (Bitmap)global.rightParameter.ImageMark1[0].Clone();
                                global.rightParameter.ImageMark2[i * ctX + j] = (Bitmap)global.rightParameter.ImageMark2[0].Clone();
                                global.rightParameter.SearchRectangle1[i * ctX + j] = global.rightParameter.SearchRectangle1[0];
                                global.rightParameter.CircleRadius1[i * ctX + j] = global.rightParameter.CircleRadius1[0];
                                global.rightParameter.SearchRectangle2[i * ctX + j] = global.rightParameter.SearchRectangle2[0];
                                global.rightParameter.CircleRadius2[i * ctX + j] = global.rightParameter.CircleRadius2[0];
                            }
                        }
                    }
                }
                else if (ctX > 1)
                {
                    for (int j = 1; j < ctX; j++)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.BaseMarkPoint1[j].X = global.leftParameter.BaseMarkPoint1[0].X + dstX1 * j;
                            global.leftParameter.BaseMarkPoint1[j].Y = global.leftParameter.BaseMarkPoint1[0].Y + dstY1 * j;
                            global.leftParameter.BaseMarkPoint2[j].X = global.leftParameter.BaseMarkPoint2[0].X + dstX1 * j;
                            global.leftParameter.BaseMarkPoint2[j].Y = global.leftParameter.BaseMarkPoint2[0].Y + dstY1 * j;
                            global.leftParameter.ImageMark1[j] = (Bitmap)global.leftParameter.ImageMark1[0].Clone();
                            global.leftParameter.ImageMark2[j] = (Bitmap)global.leftParameter.ImageMark2[0].Clone();
                            global.leftParameter.SearchRectangle1[j] = global.leftParameter.SearchRectangle1[0];
                            global.leftParameter.CircleRadius1[j] = global.leftParameter.CircleRadius1[0];
                            global.leftParameter.SearchRectangle2[j] = global.leftParameter.SearchRectangle2[0];
                            global.leftParameter.CircleRadius2[j] = global.leftParameter.CircleRadius2[0];

                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.BaseMarkPoint1[j].X = global.rightParameter.BaseMarkPoint1[0].X + dstX1 * j;
                            global.rightParameter.BaseMarkPoint1[j].Y = global.rightParameter.BaseMarkPoint1[0].Y + dstY1 * j;
                            global.rightParameter.BaseMarkPoint2[j].X = global.rightParameter.BaseMarkPoint2[0].X + dstX1 * j;
                            global.rightParameter.BaseMarkPoint2[j].Y = global.rightParameter.BaseMarkPoint2[0].Y + dstY1 * j;
                            global.rightParameter.ImageMark1[j] = (Bitmap)global.rightParameter.ImageMark1[0].Clone();
                            global.rightParameter.ImageMark2[j] = (Bitmap)global.rightParameter.ImageMark2[0].Clone();
                            global.rightParameter.SearchRectangle1[j] = global.rightParameter.SearchRectangle1[0];
                            global.rightParameter.CircleRadius1[j] = global.rightParameter.CircleRadius1[0];
                            global.rightParameter.SearchRectangle2[j] = global.rightParameter.SearchRectangle2[0];
                            global.rightParameter.CircleRadius2[j] = global.rightParameter.CircleRadius2[0];
                        }
                    }
                }
                else if (ctY > 1)
                {
                    for (int i = 1; i < ctY; i++)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            global.leftParameter.BaseMarkPoint1[i].X = global.leftParameter.BaseMarkPoint1[0].X + dstX2 * i;
                            global.leftParameter.BaseMarkPoint1[i].Y = global.leftParameter.BaseMarkPoint1[0].Y + dstY2 * i;
                            global.leftParameter.BaseMarkPoint2[i].X = global.leftParameter.BaseMarkPoint2[0].X + dstX2 * i;
                            global.leftParameter.BaseMarkPoint2[i].Y = global.leftParameter.BaseMarkPoint2[0].Y + dstY2 * i;
                            global.leftParameter.ImageMark1[i] = (Bitmap)global.leftParameter.ImageMark1[0].Clone();
                            global.leftParameter.ImageMark2[i] = (Bitmap)global.leftParameter.ImageMark2[0].Clone();
                            global.leftParameter.SearchRectangle1[i] = global.leftParameter.SearchRectangle1[0];
                            global.leftParameter.CircleRadius1[i] = global.leftParameter.CircleRadius1[0];
                            global.leftParameter.SearchRectangle2[i] = global.leftParameter.SearchRectangle2[0];
                            global.leftParameter.CircleRadius2[i] = global.leftParameter.CircleRadius2[0];

                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            global.rightParameter.BaseMarkPoint1[i].X = global.rightParameter.BaseMarkPoint1[0].X + dstX2 * i;
                            global.rightParameter.BaseMarkPoint1[i].Y = global.rightParameter.BaseMarkPoint1[0].Y + dstY2 * i;
                            global.rightParameter.BaseMarkPoint2[i].X = global.rightParameter.BaseMarkPoint2[0].X + dstX2 * i;
                            global.rightParameter.BaseMarkPoint2[i].Y = global.rightParameter.BaseMarkPoint2[0].Y + dstY2 * i;
                            global.rightParameter.ImageMark1[i] = (Bitmap)global.rightParameter.ImageMark1[0].Clone();
                            global.rightParameter.ImageMark2[i] = (Bitmap)global.rightParameter.ImageMark2[0].Clone();
                            global.rightParameter.SearchRectangle1[i] = global.rightParameter.SearchRectangle1[0];
                            global.rightParameter.CircleRadius1[i] = global.rightParameter.CircleRadius1[0];
                            global.rightParameter.SearchRectangle2[i] = global.rightParameter.SearchRectangle2[0];
                            global.rightParameter.CircleRadius2[i] = global.rightParameter.CircleRadius2[0];

                        }
                    }

                }
                MarkRun = false;
                STEP = 200;

            }
            catch (Exception ex)
            {
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(false, ThisFile, "ThreadMuchMarkMakeFun", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("左平台信息:") + ex.Message);

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(false, ThisFile, "ThreadMuchMarkMakeFun", (int)SystemErr.Err_SYSTEM_MuchMark_FAIL, Lang.T("操作:") + Lang.T("右平台信息:") + ex.Message);
            }
        }

        private void Cb_MarkGroupSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (Cb_MarkGroupSelect.Focusable)
                {
                    if (myGrid == null) return;
                    MSINDEX = Cb_MarkGroupSelect.SelectedIndex;
                    if (MSINDEX == -1)
                        MSINDEX = 0;
                    int CT = 1;
                    if (global.CurrPlat != null)
                    {
                        if (global.CurrPlat.PlatName == 1)
                        {
                            CT = global.leftParameter.Workpiece;
                            Btn_LeftTarget1.Content = Lang.T("靶标测试") + (MSINDEX + 1).ToString();
                        }
                        else if (global.CurrPlat.PlatName == 2)
                        {
                            CT = global.rightParameter.Workpiece;
                            Btn_LeftTarget1.Content = Lang.T("靶标测试") + (MSINDEX + 1).ToString();
                        }
                    }
                    myGrid.Height = 600 * CT / 16;
                    if (myGrid.Height < 600 * 5 / 16)
                        myGrid.Height = 600 * 5 / 16;
                    for (int i = 0; i < CT; i++)
                    {
                        var tb = myGrid.Children
                        .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                        .OfType<TextBlock>() // and select only Rectangles 
                        .Where(c => Grid.GetRow(c) == i);
                        TextBlock t = tb.First();
                        t.Visibility = Visibility.Visible;
                        if (i == MSINDEX)
                            t.Foreground = new SolidColorBrush(Colors.Red);
                        else
                            t.Foreground = new SolidColorBrush(Colors.White);
                        RowDefinition rowDef = myGrid.RowDefinitions[i];
                        rowDef.Height = new GridLength(1, GridUnitType.Star);
                    }
                }
            }
            catch (Exception ex)
            {
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(false, ThisFile, "Cb_MarkGroupSelect_SelectionChanged", (int)SystemErr.Err_SYSTEM_MarkGroupSelect_FAIL, Lang.T("操作:") + Lang.T("左平台信息:") + ex.Message);

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(false, ThisFile, "Cb_MarkGroupSelect_SelectionChanged", (int)SystemErr.Err_SYSTEM_MarkGroupSelect_FAIL, Lang.T("操作:") + Lang.T("右平台信息:") + ex.Message);
            }
        }

        private void Tb_Similarity_TextChanged(object sender, TextChangedEventArgs e)
        {
            //try
            //{
            //    if (global.CurrPlat.PlatName == 1)
            //    {
            //        global.leftParameter.MinScore = Convert.ToInt32(Tb_Similarity.Text);
            //    }
            //    else if (global.CurrPlat.PlatName == 2)
            //    {
            //        global.rightParameter.MinScore = Convert.ToInt32(Tb_Similarity.Text);
            //    }
            //}
            //catch { }
        }

        private void Tb_Similarity_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(Tb_Similarity.Text)) return;
                int temp = Convert.ToInt32(Tb_Similarity.Text);
                if (temp < 40 || temp > 90)
                {
                    MessageBox.Show(Lang.T("修改视觉相似度失败!数据范围需在40-90之间!"));
                    Tb_Similarity.Text = global.CurrPlat.PlatName == 1 ? global.leftParameter.MinScore.ToString() : (global.CurrPlat.PlatName == 2) ? global.rightParameter.MinScore.ToString() : "85";
                    return;
                }

                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.MinScore = Convert.ToInt32(Tb_Similarity.Text);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.MinScore = Convert.ToInt32(Tb_Similarity.Text);
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                MessageBox.Show(Lang.T("修改视觉相似度失败!{ex.Message}"));
                Tb_Similarity.Text = global.CurrPlat.PlatName == 1 ? global.leftParameter.MinScore.ToString() : (global.CurrPlat.PlatName == 2) ? global.rightParameter.MinScore.ToString() : "85";
            }
        }

        private void Cb_1Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.LPlat;
            global.CurrCut = global.LCut;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;
        }

        private void Cb_2Plate_Checked(object sender, RoutedEventArgs e)
        {
            global.CurrPlat.RecvEvent -= CurrPlat_RecvEvent;
            global.CurrPlat = global.RPlat;
            global.CurrCut = global.RCut;
            global.CurrPlat.RecvEvent += CurrPlat_RecvEvent;

        }
        public void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
            //global.isKeyPressing = true;
            global.CameraCanvasClick = true;
            Btn_VisualParameters.Focusable = false;
            MainWindow.cameraPage.DisableCameraPopup();
            int err = 0;
            if (e.Key == Key.LWin)
            {
                e.Handled = true;
            }
            if (e.Key == Key.Space)
            {
                //STOP = true;
                //   PositionOnBoardEdge_Debug();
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                //if (global.isKeyUnEnable)
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                //if (global.isKeyUnEnable)
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                //if (global.isKeyUnEnable)
                if (!bkeyIsEnable)
                {
                    return;
                }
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
                //if (global.isKeyUnEnable)
                if (!bkeyIsEnable)
                {
                    return;
                }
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

            #region 注释的代码
            //else if (e.Key == Key.Left)
            //{
            //    e.Handled = true;
            //    if (CTIME[4])
            //    {
            //        dt1 = DateTime.Now;
            //        CTIME[4] = false;
            //    }
            //    DateTime dt2 = DateTime.Now;
            //    TimeSpan ts = dt2.Subtract(dt1);
            //    if (ts.TotalMilliseconds > 800)
            //    {
            //        KEYPRESS[4] = false;

            //        if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
            //        {
            //            try
            //            {
            //                int nAxis = global.CurrCut.AxisX;
            //                if (global.motion.Handle != (IntPtr)0)
            //                {
            //                    AxisParameter parameter = new AxisParameter();
            //                    parameter.speed = 0.5f;
            //                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);
            //                }
            //                else
            //                {
            //                    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //                }
            //            }
            //            catch
            //            {
            //                MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //            }
            //        }
            //    }
            //}
            //else if (e.Key == Key.Right)
            //{
            //    e.Handled = true;
            //    if (CTIME[5])
            //    {
            //        dt1 = DateTime.Now;
            //        CTIME[5] = false;
            //    }
            //    DateTime dt2 = DateTime.Now;
            //    TimeSpan ts = dt2.Subtract(dt1);
            //    if (ts.TotalMilliseconds > 800)
            //    {
            //        KEYPRESS[5] = false;

            //        if (global.CurrPlat.PlatName == 1 || global.CurrPlat.PlatName == 2)
            //        {
            //            try
            //            {
            //                int nAxis = global.CurrCut.AxisX;
            //                if (global.motion.Handle != (IntPtr)0)
            //                {
            //                    AxisParameter parameter = new AxisParameter();
            //                    parameter.speed = 0.5f;
            //                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);
            //                }
            //                else
            //                {
            //                    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //                }
            //            }
            //            catch
            //            {
            //                MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //            }
            //        }
            //    }
            //}
            //else if (e.Key == Key.Up)
            //{
            //    e.Handled = true;
            //    if (CTIME[6])
            //    {
            //        dt1 = DateTime.Now;
            //        CTIME[6] = false;
            //    }
            //    DateTime dt2 = DateTime.Now;
            //    TimeSpan ts = dt2.Subtract(dt1);
            //    if (ts.TotalMilliseconds > 800)
            //    {
            //        KEYPRESS[6] = false;

            //        if (global.CurrPlat.PlatName == 1)
            //        {
            //            try
            //            {
            //                int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            //                if (global.motion.Handle != (IntPtr)0)
            //                {
            //                    AxisParameter parameter = new AxisParameter();
            //                    parameter.speed = 0.5f;
            //                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

            //                }
            //                else
            //                {
            //                    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //                }
            //            }
            //            catch
            //            {
            //                MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //            }
            //        }
            //        else if (global.CurrPlat.PlatName == 2)
            //        {
            //            try
            //            {
            //                int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            //                if (global.motion.Handle != (IntPtr)0)
            //                {
            //                    AxisParameter parameter = new AxisParameter();
            //                    parameter.speed = 0.5f;
            //                    global.motion.Move(nAxis, parameter, MotionDirection.Decrement, ref err);

            //                }
            //                else
            //                {
            //                    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //                }
            //            }
            //            catch
            //            {
            //                MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //            }
            //        }
            //    }
            //}
            //else if (e.Key == Key.Down)
            //{
            //    e.Handled = true;
            //    if (CTIME[7])
            //    {
            //        dt1 = DateTime.Now;
            //        CTIME[7] = false;
            //    }
            //    DateTime dt2 = DateTime.Now;
            //    TimeSpan ts = dt2.Subtract(dt1);
            //    if (ts.TotalMilliseconds > 800)
            //    {
            //        KEYPRESS[7] = false;

            //        if (global.CurrPlat.PlatName == 1)
            //        {
            //            try
            //            {
            //                int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            //                if (global.motion.Handle != (IntPtr)0)
            //                {

            //                    AxisParameter parameter = new AxisParameter();
            //                    parameter.speed = 0.5f;
            //                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

            //                }
            //                else
            //                {
            //                    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //                }
            //            }
            //            catch
            //            {
            //                MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //            }
            //        }
            //        else if (global.CurrPlat.PlatName == 2)
            //        {
            //            try
            //            {
            //                int nAxis = global.CurrPlat.DevParameter.AxisIndex;
            //                int dir = 1;
            //                if (global.motion.Handle != (IntPtr)0)
            //                {
            //                    AxisParameter parameter = new AxisParameter();
            //                    parameter.speed = 0.5f;
            //                    global.motion.Move(nAxis, parameter, MotionDirection.Increment, ref err);

            //                }
            //                else
            //                {
            //                    MessageBox.Show(System.Windows.Application.Current.Resources["PLC_CNTR_ERR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //                }
            //            }
            //            catch
            //            {
            //                MessageBox.Show(System.Windows.Application.Current.Resources["Z_AXIS_ERROR"] as string, Application.Current.Resources["CONFIRM"] as string, MessageBoxButton.OK, MessageBoxImage.Error);
            //            }
            //        }
            //    }
            //}
            #endregion
        }

        private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            //if (global.isMouseMoving)
            //{
            //    return;
            //}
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
            else if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Shift/* && !KEYPRESS[1]*/)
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

        int status5 = 1;
        /// <summary>
        /// 防呆Mark设定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FoolProof_Click(object sender, RoutedEventArgs e)
        {
            VisualParametersPopup.IsOpen = false;
            Tb_Similarity.Focusable = false;
            Btn_FoolProof.Focusable = false;
            if (status5 == 2)
            {
                status5 = 1;
                MainWindow.cameraPage.rect.Visibility = Visibility.Hidden;

                MainWindow.cameraPage.rect1.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_TopAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_TopReduce.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_ButtonAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_ButtonReduce.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_LeftAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_LeftReduce.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_RightAdd.Visibility = Visibility.Hidden;
                MainWindow.cameraPage.Bt_RightReduce.Visibility = Visibility.Hidden;
                global.leftParameter.BtSt = -1;
                global.rightParameter.BtSt = -1;


                Bt_FixedPointSet.IsEnabled = true;
                Btn_Fixtaking.IsEnabled = true;
                Btn_LeftTarget1.IsEnabled = true;
                Btn_All.IsEnabled = true;
                //  Btn_Alter.IsEnabled = true;
                SingleMarkUIEnabled();
                myGrid.IsEnabled = true;
                Cb_MuchMark.IsEnabled = true;
                Btn_MuchMarkMake.IsEnabled = true;
                Btn_FoolProof_Move.IsEnabled = true;
                Btn_FoolProof_Test.IsEnabled = true;
                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定左平台信息：松开"));

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Bt_FixedPointSet_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("靶标/定点设定右平台信息：松开"));

                STOP = true;
            }
            else
            {
                status5 = 2;
                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.BtSt = 5;
                    global.leftParameter.KeySt = -1;

                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.BtSt = 5;
                    global.rightParameter.KeySt = -1;
                }
                Bt_FixedPointSet.IsEnabled = false;
                Btn_Fixtaking.IsEnabled = false;
                Btn_LeftTarget1.IsEnabled = false;
                Btn_All.IsEnabled = false;
                Btn_Alter.IsEnabled = false;
                Cb_MuchMark.IsEnabled = false;
                Btn_MuchMarkMake.IsEnabled = false;
                Btn_FoolProof_Move.IsEnabled = false;
                Btn_FoolProof_Test.IsEnabled = false;
                myGrid.IsEnabled = false;
                Canvas.SetLeft(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.rect, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect.Height / 2);
                Canvas.SetLeft(MainWindow.cameraPage.rect1, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.rect1.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.rect1, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.rect1.Height / 2);
                MainWindow.cameraPage.rect.Visibility = Visibility.Visible;
                MainWindow.cameraPage.rect1.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_TopAdd, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopAdd.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_TopAdd, 0);
                MainWindow.cameraPage.Bt_TopAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_TopReduce, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopReduce.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_TopReduce, MainWindow.cameraPage.Bt_TopAdd.Height);
                MainWindow.cameraPage.Bt_TopReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_ButtonAdd, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopAdd.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_ButtonAdd, MainWindow.cameraPage.canvas.Height - MainWindow.cameraPage.Bt_ButtonAdd.Height);
                MainWindow.cameraPage.Bt_ButtonAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_ButtonReduce, MainWindow.cameraPage.canvas.Width / 2 - MainWindow.cameraPage.Bt_TopReduce.Width / 2);
                Canvas.SetTop(MainWindow.cameraPage.Bt_ButtonReduce, MainWindow.cameraPage.canvas.Height - MainWindow.cameraPage.Bt_ButtonAdd.Height - MainWindow.cameraPage.Bt_ButtonReduce.Height);
                MainWindow.cameraPage.Bt_ButtonReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_LeftAdd, 0);
                Canvas.SetTop(MainWindow.cameraPage.Bt_LeftAdd, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_LeftAdd.Height / 2);
                MainWindow.cameraPage.Bt_LeftAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_LeftReduce, MainWindow.cameraPage.Bt_LeftReduce.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_LeftReduce, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_LeftReduce.Height / 2);
                MainWindow.cameraPage.Bt_LeftReduce.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_RightAdd, MainWindow.cameraPage.canvas.Width - MainWindow.cameraPage.Bt_RightAdd.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_RightAdd, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_RightAdd.Height / 2);
                MainWindow.cameraPage.Bt_RightAdd.Visibility = Visibility.Visible;

                Canvas.SetLeft(MainWindow.cameraPage.Bt_RightReduce, MainWindow.cameraPage.canvas.Width - MainWindow.cameraPage.Bt_RightAdd.Width - MainWindow.cameraPage.Bt_RightReduce.Width);
                Canvas.SetTop(MainWindow.cameraPage.Bt_RightReduce, MainWindow.cameraPage.canvas.Height / 2 - MainWindow.cameraPage.Bt_RightReduce.Height / 2);
                MainWindow.cameraPage.Bt_RightReduce.Visibility = Visibility.Visible;

                STOP = false;
                Thread Camera1Thread = new Thread(new ThreadStart(GetImageThreadFun));
                Camera1Thread.IsBackground = true;
                Camera1Thread.Start();

                if (global.CurrPlat.PlatName == 1)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_FoolProof_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("防呆MARK设定左平台信息：松开"));

                else if (global.CurrPlat.PlatName == 2)
                    Common.Common.WriteMessage(true, ThisFile, "Btn_FoolProof_Click", (int)SystemErr.Err_None, Lang.T("操作:") + Lang.T("防呆MARK设定右平台信息：松开"));

            }
        }

        /// <summary>
        /// 防呆MARK测试
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btn_FoolProof_Test_Click(object sender, RoutedEventArgs e)
        {
            if (state == TaskState.WORK) return;
            VisualParametersPopup.IsOpen = false;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.FoolProofImageMark == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }
            else
            {
                if (global.rightParameter.FoolProofImageMark == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }
            Btn_Fixtaking.IsEnabled = false;
            Btn_LeftTarget1.IsEnabled = false;
            Bt_FixedPointSet.IsEnabled = false;
            Btn_Left1.IsEnabled = false;
            Btn_Left2.IsEnabled = false;
            Btn_All.IsEnabled = false;
            Btn_Alter.IsEnabled = false;
            Btn_MuchMarkMake.IsEnabled = false;
            Btn_FoolProof.IsEnabled = false;
            Btn_FoolProof_Move.IsEnabled = false;
            Tb_Similarity1.IsEnabled = false;
            myGrid.IsEnabled = false;
            Tb_Similarity.IsEnabled = false;
            int err = 0;
            Task task = new Task(() =>
            {
                state = TaskState.WORK;
                bool ret = true;
                bool moveZ = false;
                float posZ = 0;
                ret = global.motion.GetPosition(global.CurrCut.AxisZ, ref posZ, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (global.CurrPlat.PlatName == 1)
                {
                    if (posZ > global.leftParameter.CameraFocalDistance)
                        moveZ = true;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (posZ > global.rightParameter.CameraFocalDistance)
                        moveZ = true;
                }
                if (moveZ)
                {
                    ret = global.CurrCut.MoveZToSafe(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                int[] axislist = { global.CurrCut.AxisX, global.CurrCut.AxisY };
                float[] poslist = new float[] { global.leftParameter.FoolProofPoint.X, global.leftParameter.FoolProofPoint.Y };
                if (global.CurrPlat.PlatName == 2)
                {
                    poslist = new float[] { global.rightParameter.FoolProofPoint.X, global.rightParameter.FoolProofPoint.Y };
                }
                ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                string PlatMsg = null;
                global.LCut.MarkSearch = Mark.MarkTool.MarkPointSearch(global.CurrPlat.PlatName, 3, 1, ref PlatMsg);
                if (!global.LCut.MarkSearch)
                {
                    Common.Common.WriteMessage(false, ThisFile, "Btn_FoolProof_Test_Click", (int)SystemErr.Err_CutTask_FIND_MARK_FAIL, Lang.T("-->防呆mark测试:-->MARK点查找失败"));
                }
                else
                {
                    markTest = Lang.T("MARK测试成功");

                    System.Drawing.Color colorSelect = ColorTranslator.FromHtml("#FF056064");
                    markColor = System.Windows.Media.Color.FromArgb(colorSelect.A, colorSelect.R, colorSelect.G, colorSelect.B);
                    var timerT1 = new System.Timers.Timer(500);
                    timerT1.AutoReset = false;
                    timerT1.Elapsed += OnTimedEventMark;
                    timerT1.Start();
                }

                ERR:
                state = TaskState.IDEL;
                if (err != 0)
                {
                    MessageBox.Show(Lang.T("防呆MARK测试失败，异常原因:") + Common.Common.GetErrDescription(err));
                }

                this.Dispatcher.Invoke(() =>
                {
                    Btn_Fixtaking.IsEnabled = true;
                    Btn_LeftTarget1.IsEnabled = true;
                    Bt_FixedPointSet.IsEnabled = true;
                    Btn_Left1.IsEnabled = true;
                    Btn_Left2.IsEnabled = true;
                    Btn_All.IsEnabled = true;
                    //Btn_Alter.IsEnabled = true;
                    SingleMarkUIEnabled();
                    Btn_MuchMarkMake.IsEnabled = true;
                    Btn_FoolProof.IsEnabled = true;
                    Btn_FoolProof_Move.IsEnabled = true;
                    Tb_Similarity1.IsEnabled = true;
                    Tb_Similarity.IsEnabled = true;
                    myGrid.IsEnabled = true;
                });

            });
            task.Start();
        }

        private void Btn_FoolProof_Move_Click(object sender, RoutedEventArgs e)
        {
            if (state == TaskState.WORK) return;
            VisualParametersPopup.IsOpen = false;
            if (global.CurrPlat.PlatName == 1)
            {
                if (global.leftParameter.FoolProofImageMark == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }
            else
            {
                if (global.rightParameter.FoolProofImageMark == null)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先设置做标靶设定"), Seprays.Core.Control.MessageButton.Yes);
                    return;
                }
            }

            Btn_Fixtaking.IsEnabled = false;
            Btn_LeftTarget1.IsEnabled = false;
            Bt_FixedPointSet.IsEnabled = false;
            Btn_Left1.IsEnabled = false;
            Btn_Left2.IsEnabled = false;
            Btn_All.IsEnabled = false;
            Btn_Alter.IsEnabled = false;
            Btn_MuchMarkMake.IsEnabled = false;
            Btn_FoolProof.IsEnabled = false;
            Btn_FoolProof_Test.IsEnabled = false;
            Tb_Similarity1.IsEnabled = false;
            Tb_Similarity.IsEnabled = false;
            myGrid.IsEnabled = false;
            int err = 0;
            Task task = new Task(() =>
            {
                state = TaskState.WORK;
                //判断当前是否组要上升Z轴
                bool ret = true;
                bool moveZ = false;
                float posZ = 0;
                ret = global.motion.GetPosition(global.CurrCut.AxisZ, ref posZ, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                if (global.CurrPlat.PlatName == 1)
                {
                    if (posZ > global.leftParameter.CameraFocalDistance)
                        moveZ = true;
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    if (posZ > global.rightParameter.CameraFocalDistance)
                        moveZ = true;
                }
                if (moveZ)
                {
                    ret = global.CurrCut.MoveZToSafe(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                }

                int[] axislist = { global.CurrCut.AxisX, global.CurrCut.AxisY };
                float[] poslist = new float[] { global.leftParameter.FoolProofPoint.X, global.leftParameter.FoolProofPoint.Y };
                if (global.CurrPlat.PlatName == 2)
                {
                    poslist = new float[] { global.rightParameter.FoolProofPoint.X, global.rightParameter.FoolProofPoint.Y };
                }
                ret = global.motion.InterpolationMove(axislist.Length, axislist, poslist, true, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.motion.WaitAxis(axislist, poslist, 0.1f, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                ret = global.CurrCut.MoveToCameraFocalDistance(true, false, ref err);
               if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                ERR:
                state = TaskState.IDEL;
                if (err != 0)
                {
                    MessageBox.Show(Lang.T("移动到防呆MARK点失败，异常原因:") + Common.Common.GetErrDescription(err));
                }

                this.Dispatcher.Invoke(() =>
                {
                    Btn_Fixtaking.IsEnabled = true;
                    Btn_LeftTarget1.IsEnabled = true;
                    Bt_FixedPointSet.IsEnabled = true;
                    Btn_Left1.IsEnabled = true;
                    Btn_Left2.IsEnabled = true;
                    Btn_All.IsEnabled = true;
                    //Btn_Alter.IsEnabled = true;
                    SingleMarkUIEnabled();
                    Btn_MuchMarkMake.IsEnabled = true;
                    Btn_FoolProof.IsEnabled = true;
                    Btn_FoolProof_Test.IsEnabled = true;
                    Tb_Similarity1.IsEnabled = true;
                    Tb_Similarity.IsEnabled = true;
                    myGrid.IsEnabled = true;
                });

            });
            task.Start();


        }


        private void Tb_Similarity1_LostFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(Tb_Similarity1.Text)) return;
                int temp = Convert.ToInt32(Tb_Similarity1.Text);
                if (temp < 40 || temp > 90)
                {
                    MessageBox.Show(Lang.T("修改防呆视觉相似度失败!数据范围需在40-90之间!"));
                    Tb_Similarity1.Text = global.CurrPlat.PlatName == 1 ? global.leftParameter.FoolMinScore.ToString() : (global.CurrPlat.PlatName == 2) ? global.rightParameter.MinScore.ToString() : "85";
                    return;
                }

                if (global.CurrPlat.PlatName == 1)
                {
                    global.leftParameter.FoolMinScore = Convert.ToInt32(Tb_Similarity1.Text);
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    global.rightParameter.FoolMinScore = Convert.ToInt32(Tb_Similarity1.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{Lang.T("修改防呆视觉相似度失败!")}{ex.Message}");
                Tb_Similarity1.Text = global.CurrPlat.PlatName == 1 ? global.leftParameter.FoolMinScore.ToString() : (global.CurrPlat.PlatName == 2) ? global.rightParameter.MinScore.ToString() : "85";
            }
        }

        private void Tb_Similarity1_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Tb_Similarity1_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Tb_Similarity1.Focusable = true;
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            string Value = GroupComboBox.Text;
            int CT = int.Parse(Value);


            if (global.CurrPlat.PlatName == 1)
            {
                global.leftParameter.Workpiece = CT;
                ds.Clear();
                DataTable dataTable = new DataTable();
                dataTable = global.leftParameter.dt.Clone();
                for (int i = 0; i < global.leftParameter.Workpiece; i++)
                {
                    dataTable = new DataTable();
                    dataTable = global.leftParameter.dt.Clone();
                    ds.Add(dataTable);
                }
                dataTable = new DataTable();
                dataTable = global.leftParameter.dt.Clone();
                int MI = 1;
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            if (Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) > 1)
                            {
                                ds[Convert.ToInt32(global.leftParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                MI++;
                            }
                            dataTable = new DataTable();
                            dataTable = global.leftParameter.dt.Clone();
                            break;
                        default:
                            dataTable.ImportRow(global.leftParameter.dt.Rows[i]);
                            break;
                    }
                }
                ds[0] = dataTable.Copy();
                global.leftParameter.dt.Rows.Clear();
                global.leftParameter.dt = ds[0].Copy();
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                    global.leftParameter.dt.Rows[i][0] = (i + 1).ToString();
                //global.leftParameter.Workpiece = 1;
                Tb_Workpiece.Text = global.leftParameter.Workpiece.ToString();
                if (global.leftParameter.Workpiece > 1)
                {
                    Btn_Alter.IsEnabled = true;
                }
                MainWindow.mainWindow.SetLeftCutAmount();
                MainWindow.mainWindow.SetLeftCutAmountUI();
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                global.rightParameter.Workpiece = CT;
                ds.Clear();
                DataTable dataTable = new DataTable();
                dataTable = global.rightParameter.dt.Clone();
                for (int i = 0; i < global.rightParameter.Workpiece; i++)
                {
                    dataTable = new DataTable();
                    dataTable = global.rightParameter.dt.Clone();
                    ds.Add(dataTable);
                }
                dataTable = new DataTable();
                dataTable = global.rightParameter.dt.Clone();
                int MI = 1;
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            if (Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) > 1)
                            {
                                ds[Convert.ToInt32(global.rightParameter.dt.Rows[i][2].ToString()) - 2] = dataTable.Copy();
                                MI++;
                            }
                            dataTable = new DataTable();
                            dataTable = global.rightParameter.dt.Clone();
                            break;
                        default:
                            dataTable.ImportRow(global.rightParameter.dt.Rows[i]);
                            break;
                    }
                }
                //ds[MI - 1] = dataTable.Copy();
                global.rightParameter.dt.Rows.Clear();
                global.rightParameter.dt = ds[0].Copy();
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                    global.rightParameter.dt.Rows[i][0] = (i + 1).ToString();
                //global.rightParameter.Workpiece = 1;
                Tb_Workpiece.Text = global.rightParameter.Workpiece.ToString();
                if (global.rightParameter.Workpiece > 1)
                {
                    Btn_Alter.IsEnabled = true;
                }
                MainWindow.mainWindow.SetRightCutAmount();
                MainWindow.mainWindow.SetRightCutAmountUI();
            }

            myGrid.Height = 600 * CT / 16;
            if (myGrid.Height < 600 * 5 / 16)
                myGrid.Height = 600 * 5 / 16;
            Cb_MarkGroupSelect.Items.Clear();
            for (int i = 0; i < CT; i++)
            {
                var tb = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<TextBlock>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                var btn = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<Button>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                TextBlock t = tb.First();
                t.Visibility = Visibility.Visible;
                Button b1 = btn.First();
                b1.Visibility = Visibility.Visible;
                b1.IsEnabled = true;
                Button b2 = btn.Last();
                b2.Visibility = Visibility.Visible;
                b2.IsEnabled = true;
                RowDefinition rowDef = myGrid.RowDefinitions[i];
                rowDef.Height = new GridLength(1, GridUnitType.Star);
                Cb_MarkGroupSelect.Items.Add((i + 1));
            }

            for (int i = CT; i < 16; i++)
            {
                var tb = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<TextBlock>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                var btn = myGrid.Children
                .Cast<UIElement>() // make it into IEnumerable<UIElement> 
                .OfType<Button>() // and select only Rectangles 
                .Where(c => Grid.GetRow(c) == i);
                TextBlock t = tb.First();
                t.Visibility = Visibility.Hidden;
                Button b1 = btn.First();
                b1.Visibility = Visibility.Hidden;
                b1.IsEnabled = false;
                Button b2 = btn.Last();
                b2.Visibility = Visibility.Hidden;
                b2.IsEnabled = false;
                RowDefinition rowDef = myGrid.RowDefinitions[i];
                rowDef.Height = new GridLength(0, GridUnitType.Star);
            }
            MuchMarkMakePopup5.IsOpen = false;
            Cb_MarkGroupSelect.SelectedIndex = 0;
            Cb_MarkGroupSelect.IsEnabled = true;
        }


        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public RECT(Int32 left, Int32 top, Int32 right, Int32 bottom)
            {
                Left = left;
                Top = top;
                Right = right;
                Bottom = bottom;
            }
        }

        private void TB_EdgeThreshold_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TB_EdgeThreshold.Focusable)
            {
                try
                {
                    if (Convert.ToInt32(TB_EdgeThreshold.Text) < 100)
                    {
                        TB_EdgeThreshold.Text = "200";
                    }
                }
                catch
                {

                }
            }
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            MuchMarkMakePopup5.IsOpen = false;
        }

        /// <summary>
        /// 视觉参数退出
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_VisualParametersExit_Click(object sender, RoutedEventArgs e)
        {
            int value = 0; double value1 = 0.0;
            //VisualParametersPopup.IsOpen = false;
            //if (global.curUserAccount.UserName == "Developer")
            //{
                VisionType visionType = (VisionType)Enum.Parse(typeof(VisionType), Com_AlgorithmType.SelectedValue.ToString(), false);
                global.vision = null;
                global.vision = VisionFactory.CreateInstance(visionType);
            //}
            if (global.CurrPlat.PlatName == 1)
            {
                //mark类型
                //  global.leftParameter.markType = (Seprays.Model.MarkSearchType)Enum.Parse(typeof(Seprays.Model.MarkSearchType), "Template", false);
                global.leftParameter.markType = Common.Common.GetAndWriteParamChangeLog(Com_MarkType, "MarkTyp", global.leftParameter.markType);
                //限定区域
                if (int.TryParse(TB_RestrictedArea.Text, out value))
                {
                    global.leftParameter.RestrictedArea = value;
                }
                else
                {
                    global.leftParameter.RestrictedArea = 200;
                }
                //自动阈值
                global.leftParameter.AutomaticThreshold = Convert.ToBoolean(TB_AutomaticThreshold.IsChecked);
                //边缘阈值
                if (double.TryParse(TB_EdgeThreshold.Text, out value1))
                {
                    global.leftParameter.EdgeThreshold = value1;
                }
                else
                {
                    global.leftParameter.EdgeThreshold = 200;
                }
                //模板滤波
                if (int.TryParse(TB_TemplateFiltering.Text, out value))
                {
                    global.leftParameter.TemplateFiltering = value;
                }
                else
                {
                    global.leftParameter.TemplateFiltering = 0;
                }
                //匹配滤波
                if (int.TryParse(TB_MatchedFilter.Text, out value))
                {
                    global.leftParameter.MatchedFilter = value;
                }
                else
                {
                    global.leftParameter.MatchedFilter = 0;
                }
                //匹配个数
                if (int.TryParse(TB_Number.Text, out value))
                {
                    global.leftParameter.Number = value;
                }
                else
                {
                    global.leftParameter.Number = 1;
                }
                Common.Common.SaveProductData(true);
            }
            else if (global.CurrPlat.PlatName == 2)
            {
                //mark类型
              //  global.rightParameter.markType = (Seprays.Model.MarkSearchType)Enum.Parse(typeof(Seprays.Model.MarkSearchType), "Template", false);
                global.rightParameter.markType = Common.Common.GetAndWriteParamChangeLog(Com_MarkType, "MarkTyp", global.rightParameter.markType);
                //限定区域
                if (int.TryParse(TB_RestrictedArea.Text, out value))
                {
                    global.rightParameter.RestrictedArea = value;
                }
                else
                {
                    global.rightParameter.RestrictedArea = 200;
                }
                //自动阈值
                global.rightParameter.AutomaticThreshold = Convert.ToBoolean(TB_AutomaticThreshold.IsChecked);
                //边缘阈值
                if (double.TryParse(TB_EdgeThreshold.Text, out value1))
                {
                    global.rightParameter.EdgeThreshold = value1;
                }
                else
                {
                    global.rightParameter.EdgeThreshold = 200;
                }
                //模板滤波
                if (int.TryParse(TB_TemplateFiltering.Text, out value))
                {
                    global.rightParameter.TemplateFiltering = value;
                }
                else
                {
                    global.rightParameter.TemplateFiltering = 0;
                }
                //匹配滤波
                if (int.TryParse(TB_MatchedFilter.Text, out value))
                {
                    global.rightParameter.MatchedFilter = value;
                }
                else
                {
                    global.rightParameter.MatchedFilter = 0;
                }
                //匹配个数
                if (int.TryParse(TB_Number.Text, out value))
                {
                    global.rightParameter.Number = value;
                }
                else
                {
                    global.rightParameter.Number = 1;
                }

                Common.Common.SaveProductData(false);
            }
        }

        private void Btn_VisualParameters_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (!VisualParametersPopup.IsOpen)
                {
                    VisualParametersLoaded(global.CurrPlat.PlatName);
                }
                if (VisualParametersPopup.IsOpen)
                {
                    Button_VisualParametersExit_Click(null, null);
                }
                VisualParametersPopup.IsOpen = !VisualParametersPopup.IsOpen;

                /*if (VisualParametersPopup.IsOpen)
                {
                    double horizontalOffset = (border.ActualWidth - VisualParametersPopup.ActualWidth) / 2-50;
                    VisualParametersPopup.HorizontalOffset = Math.Max(0, horizontalOffset);
                }*/
                CloseOtherPopups();
            }
            catch (Exception ex)
            {
                Common.Common.WriteMessage(false, ThisFile, "Btn_VisualParameters_Click", (int)SystemErr.Err_None, Lang.T("弹窗显示失败") + ex.Message);
            }
        }
        private void CloseOtherPopups()
        {
            MuchMarkMakePopup1.IsOpen = false;
            MuchMarkMakePopup2.IsOpen = false;
            MuchMarkMakePopup3.IsOpen = false;
            MuchMarkMakePopup4.IsOpen = false;
            MuchMarkMakePopup5.IsOpen = false;
            MuchMarkInfoPopup.IsOpen = false;
        }

        private void Btn_PosOnBoardPar_Click(object sender, RoutedEventArgs e)
        {
            PositionOnBoardEdge_Debug();
        }

        private void Com_MarkType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Com_MarkType.Focusable)
            {
                if (Com_MarkType.SelectedIndex == 0)
                {
                    if (Lb_Edge_Offset != null)
                        Lb_Edge_Offset.Visibility = Visibility.Visible;
                    if (TB_Edge_Offset != null)
                        TB_Edge_Offset.Visibility = Visibility.Visible;
                    if (lb_Unit != null)
                        lb_Unit.Visibility = Visibility.Visible;
                    if (Btn_PosOnBoardPar != null)
                        Btn_PosOnBoardPar.Visibility = Visibility.Visible;
                }
                else
                {
                    if (Lb_Edge_Offset != null)
                        Lb_Edge_Offset.Visibility = Visibility.Hidden;
                    if (TB_Edge_Offset != null)
                        TB_Edge_Offset.Visibility = Visibility.Hidden;
                    if (lb_Unit != null)
                        lb_Unit.Visibility = Visibility.Hidden;
                    if (Btn_PosOnBoardPar != null)
                        Btn_PosOnBoardPar.Visibility = Visibility.Hidden;
                }
            }
        }
    }
}
