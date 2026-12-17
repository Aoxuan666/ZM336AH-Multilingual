using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Data;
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



namespace ZMSYSTEM.UI
{
    /// <summary>
    /// InsertWindow.xaml 的交互逻辑
    /// </summary>
    public partial class InsertWindow : Window
    {
        public delegate void RefreshInserHandler();
        public event RefreshInserHandler RefreshInserFun;
        public int PathType;
        public InsertWindow()
        {
            InitializeComponent();
        }

        private void Btn_Ok_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (global.CurrPlat.PlatName == 1)
                {
                    int InsertPos = Convert.ToInt32(Tb_Number.Text);

                    if (Convert.ToInt32(global.leftParameter.dt.Rows[InsertPos - 1][11]) == 32)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.leftParameter.dt.Rows[InsertPos - 1][11]) == 62)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.leftParameter.dt.Rows[InsertPos - 1][11]) == 63)
                    {
                        InsertPos -= 2;
                    }
                    switch (PathType)
                    {
                        case 1:
                            DataRow dr = global.leftParameter.dt.NewRow();
                            dr[0] = InsertPos;
                            dr[1] = Lang.T("线");
                            dr[2] = "00";
                            dr[9] = "10";
                            dr[10] = "20";
                            dr[11] = PathType;
                            global.leftParameter.dt.Rows.InsertAt(dr, InsertPos - 1);
                            break;
                        case 2:
                            DataRow dr2 = global.leftParameter.dt.NewRow();
                            dr2[0] = InsertPos;
                            dr2[1] = Lang.T("点");
                            dr2[2] = "00";
                            dr2[9] = "10";
                            dr2[10] = "20";
                            dr2[11] = PathType;
                            global.leftParameter.dt.Rows.InsertAt(dr2, InsertPos - 1);
                            break;
                        case 4:
                            DataRow dr4 = global.leftParameter.dt.NewRow();
                            dr4[0] = InsertPos;
                            dr4[1] = Lang.T("弧");
                            dr4[2] = "00";
                            dr4[9] = "10";
                            dr4[10] = "20";
                            dr4[11] = PathType;
                            global.leftParameter.dt.Rows.InsertAt(dr4, InsertPos - 1);
                            break;
                        case 5:
                            DataRow dr5 = global.leftParameter.dt.NewRow();
                            dr5[0] = InsertPos;
                            dr5[1] = Lang.T("圆");
                            dr5[2] = "00";
                            dr5[9] = "10";
                            dr5[10] = "20";
                            dr5[11] = PathType;
                            global.leftParameter.dt.Rows.InsertAt(dr5, InsertPos - 1);
                            break;
                        case 3:
                            DataRow dr31 = global.leftParameter.dt.NewRow();
                            dr31[0] = InsertPos;
                            dr31[1] = Lang.T("L型1");
                            dr31[2] = "00";
                            dr31[9] = "10";
                            dr31[10] = "20";
                            dr31[11] = 31;
                            global.leftParameter.dt.Rows.InsertAt(dr31, InsertPos - 1);
                            DataRow dr32 = global.leftParameter.dt.NewRow();
                            dr32[0] = InsertPos;
                            dr32[1] = Lang.T("L型2");
                            dr32[2] = "00";
                            dr32[9] = "10";
                            dr32[10] = "20";
                            dr32[11] = 32;
                            global.leftParameter.dt.Rows.InsertAt(dr32, InsertPos);
                            break;
                        case 6:
                            DataRow dr61 = global.leftParameter.dt.NewRow();
                            dr61[0] = InsertPos;
                            dr61[1] = Lang.T("⨆型1");
                            dr61[2] = "00";
                            dr61[9] = "10";
                            dr61[10] = "20";
                            dr61[11] = 61;
                            global.leftParameter.dt.Rows.InsertAt(dr61, InsertPos - 1);
                            DataRow dr62 = global.leftParameter.dt.NewRow();
                            dr62[0] = InsertPos;
                            dr62[1] = Lang.T("⨆型2");
                            dr62[2] = "00";
                            dr62[9] = "10";
                            dr62[10] = "20";
                            dr62[11] = 62;
                            global.leftParameter.dt.Rows.InsertAt(dr62, InsertPos);

                            DataRow dr63 = global.leftParameter.dt.NewRow();
                            dr63[0] = InsertPos;
                            dr63[1] = Lang.T("⨆型3");
                            dr63[2] = "00";
                            dr63[9] = "10";
                            dr63[10] = "20";
                            dr63[11] = 63;
                            global.leftParameter.dt.Rows.InsertAt(dr63, InsertPos + 1);
                            break;
                    }

                    RefreshInserFun();
                }
                else if (global.CurrPlat.PlatName == 2)
                {
                    int InsertPos = Convert.ToInt32(Tb_Number.Text);

                    if (Convert.ToInt32(global.rightParameter.dt.Rows[InsertPos - 1][11]) == 32)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.rightParameter.dt.Rows[InsertPos - 1][11]) == 62)
                    {
                        InsertPos -= 1;
                    }
                    else if (Convert.ToInt32(global.rightParameter.dt.Rows[InsertPos - 1][11]) == 63)
                    {
                        InsertPos -= 2;
                    }
                    switch (PathType)
                    {
                        case 1:
                            DataRow dr = global.rightParameter.dt.NewRow();
                            dr[0] = InsertPos;
                            dr[1] = Lang.T("线");
                            dr[2] = "00";
                            dr[9] = "10";
                            dr[10] = "20";
                            dr[11] = PathType;
                            global.rightParameter.dt.Rows.InsertAt(dr, InsertPos - 1);
                            break;
                        case 2:
                            DataRow dr2 = global.rightParameter.dt.NewRow();
                            dr2[0] = InsertPos;
                            dr2[1] = Lang.T("点");
                            dr2[2] = "00";
                            dr2[9] = "10";
                            dr2[10] = "20";
                            dr2[11] = PathType;
                            global.rightParameter.dt.Rows.InsertAt(dr2, InsertPos - 1);
                            break;
                        case 4:
                            DataRow dr4 = global.rightParameter.dt.NewRow();
                            dr4[0] = InsertPos;
                            dr4[1] = Lang.T("弧");
                            dr4[2] = "00";
                            dr4[9] = "10";
                            dr4[10] = "20";
                            dr4[11] = PathType;
                            global.rightParameter.dt.Rows.InsertAt(dr4, InsertPos - 1);
                            break;
                        case 5:
                            DataRow dr5 = global.rightParameter.dt.NewRow();
                            dr5[0] = InsertPos;
                            dr5[1] = Lang.T("圆");
                            dr5[2] = "00";
                            dr5[9] = "10";
                            dr5[10] = "20";
                            dr5[11] = PathType;
                            global.rightParameter.dt.Rows.InsertAt(dr5, InsertPos - 1);
                            break;
                        case 3:
                            DataRow dr31 = global.rightParameter.dt.NewRow();
                            dr31[0] = InsertPos;
                            dr31[1] = Lang.T("L型1");
                            dr31[2] = "00";
                            dr31[9] = "10";
                            dr31[10] = "20";
                            dr31[11] = 31;
                            global.rightParameter.dt.Rows.InsertAt(dr31, InsertPos - 1);
                            DataRow dr32 = global.rightParameter.dt.NewRow();
                            dr32[0] = InsertPos;
                            dr32[1] = Lang.T("L型2");
                            dr32[2] = "00";
                            dr32[9] = "10";
                            dr32[10] = "20";
                            dr32[11] = 32;
                            global.rightParameter.dt.Rows.InsertAt(dr32, InsertPos);
                            break;
                        case 6:
                            DataRow dr61 = global.rightParameter.dt.NewRow();
                            dr61[0] = InsertPos;
                            dr61[1] = Lang.T("⨆型1");
                            dr61[2] = "00";
                            dr61[9] = "10";
                            dr61[10] = "20";
                            dr61[11] = 61;
                            global.rightParameter.dt.Rows.InsertAt(dr61, InsertPos - 1);
                            DataRow dr62 = global.rightParameter.dt.NewRow();
                            dr62[0] = InsertPos;
                            dr62[1] = Lang.T("⨆型2");
                            dr62[2] = "00";
                            dr62[9] = "10";
                            dr62[10] = "20";
                            dr62[11] = 62;
                            global.rightParameter.dt.Rows.InsertAt(dr62, InsertPos);

                            DataRow dr63 = global.rightParameter.dt.NewRow();
                            dr63[0] = InsertPos;
                            dr63[1] = Lang.T("⨆型3");
                            dr63[2] = "00";
                            dr63[9] = "10";
                            dr63[10] = "20";
                            dr63[11] = 63;
                            global.rightParameter.dt.Rows.InsertAt(dr63, InsertPos + 1);
                            break;
                    }
                    RefreshInserFun();
                }
            }
            catch
            {

            }
            this.Close();
        }

        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Tb_Number_PreviewTextInput(object sender, TextCompositionEventArgs e)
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

    }
}
