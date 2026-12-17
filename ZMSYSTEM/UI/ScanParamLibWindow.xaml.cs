using Seprays.Model.Localization;
using Newtonsoft.Json.Linq;
using Seprays.Apparatus;
using Seprays.Apparatus.Model;
using Seprays.Core;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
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

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// ScanParamLibWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ScanParamLibWindow : Window
    {
        private const string ThisFile = "ScanParamLib";

        /// <summary>
        /// 加载数据的定时器
        /// </summary>
        System.Threading.Timer loadDataTimer;

        private string[][] dgDataSource = new string[4][];

        public ScanParamLibWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < dgDataSource.Length; i++) {
                dgDataSource[i] = new string[11];
                for (int j = 0; j < 11; j++) {
                    dgDataSource[i][j] = "-";
                }
            }
            dgDataSource[0][0] = Lang.T("交替");
            dgDataSource[1][0] = Lang.T("条码类型");
            dgDataSource[2][0] = Lang.T("曝光时间(us)");
            dgDataSource[3][0] = Lang.T("解码区");

            dgScanParamLib.ItemsSource = dgDataSource;
           // global.scanner.UpdateParameter("COM3");
            loadDataTimer = new System.Threading.Timer(new TimerCallback(loadDataTimer_OnTime), null, 0, Timeout.Infinite);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Common.PublicModelMethod.FlushMemory();
        }


        private void loadDataTimer_OnTime(object state)
        {
            ReadScanAreaList();
        }

        private List<ScanParamModel> ReadScanAreaList()
        {
            List<ScanParamModel> result = new List<ScanParamModel>();
            try
            {
                int err = 0;
                for (int i = 0; i < 10; i++)
                {
                    ScanParamModel scanParam = global.scanner.ReadParamLib(i + 1, ref err);
                    dgDataSource[0][i + 1] = scanParam.IsAlternateMode ? Lang.T("启动") : Lang.T("关闭");
                    FieldInfo fieldInfo = typeof(BarcodeTypeEnum).GetField(scanParam.BarcodeType.ToString());
                    try
                    {
                        dgDataSource[1][i + 1] = fieldInfo.GetCustomAttribute<DescriptionAttribute>().Description;
                    }
                    catch { }
                    dgDataSource[2][i + 1] = scanParam.ExposureTime.ToString();
                    dgDataSource[3][i + 1] = scanParam.ScanArea.ToString();

                    this.Dispatcher.Invoke(() =>
                    {
                        dgScanParamLib.ItemsSource = null;
                        dgScanParamLib.ItemsSource = dgDataSource;
                        pbLoadProgress.Value = i * 10 + 10;
                    });
                    result.Add(scanParam);
                }
                return result;
            }
            catch (Exception ex) {
                Common.Common.WriteMessage(false, ThisFile, "Window_Loaded", (int)SystemErr.ERR_SCANNER, $"{Lang.T("-->加载扫描枪参数库")},{ex}");
            }
            return result;
        }

        

    }
}
