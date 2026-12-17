using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// MobileCarrierWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MobileCarrierWindow : Window
    {
        public List<PlaceMaterialFormData> placeMaterialFormDatas = new List<PlaceMaterialFormData>();
        public List<PlaceMaterialFormData> getMaterialFormDatas = new List<PlaceMaterialFormData>();
        public MobileCarrierWindow()
        {
            InitializeComponent();
        }

        private void Btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Top = 0;
            this.Left = (System.Windows.SystemParameters.PrimaryScreenWidth - this.ActualWidth) / 2;
        }

        private void Btn_PlaceMaterialAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PlaceMaterialFormData placeMaterialFormData = new PlaceMaterialFormData();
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
                PlaceMaterialDataGrid.ItemsSource = placeMaterialFormDatas;
                PlaceMaterialDataGrid.UpdateLayout();
                PlaceMaterialDataGrid.Items.Refresh();
            }
            catch
            {

            }
        }

        private void Btn_GetMaterialAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PlaceMaterialFormData getMaterialFormData = new PlaceMaterialFormData();
                getMaterialFormData.Index = (getMaterialFormDatas.Count + 1).ToString();
                getMaterialFormData.X1 = "10.303";
                getMaterialFormData.Y1 = "10.303";
                getMaterialFormData.Z1 = "10.303";
                getMaterialFormData.θ1 = "10.303";
                getMaterialFormData.X2 = "10.303";
                getMaterialFormData.Y2 = "10.303";
                getMaterialFormData.Z2 = "10.303";
                getMaterialFormData.θ2 = "10.303";
                getMaterialFormDatas.Add(getMaterialFormData);
                GetMaterialDataGrid.ItemsSource = getMaterialFormDatas;
                GetMaterialDataGrid.UpdateLayout();
                GetMaterialDataGrid.Items.Refresh();
            }
            catch
            {

            }
        }

        private void Btn_GetMaterialCopy1_Click(object sender, RoutedEventArgs e)
        {
            GetMaterialPopupGrid1.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
            GetMaterialPopupGrid1.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
            System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
            GetMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
            GetMaterialPopup1.VerticalOffset = GetMaterialPopupGrid1.Height + point.Y;
            GetMaterialPopup1.IsOpen = true;
        }

        private void Btn_GetMaterialCopy2_Click(object sender, RoutedEventArgs e)
        {
            GetMaterialPopupGrid2.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
            GetMaterialPopupGrid2.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
            System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
            GetMaterialPopup2.HorizontalOffset = border1.ActualWidth + point.X;
            GetMaterialPopup2.VerticalOffset = GetMaterialPopupGrid2.Height + point.Y;
            GetMaterialPopup2.IsOpen = true;
        }

        private void Btn_DischargeMaterialVacuum_Click(object sender, RoutedEventArgs e)
        {
            DischargeMaterialPopupGrid1.Width = 250 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
            DischargeMaterialPopupGrid1.Height = 300 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
            System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
            DischargeMaterialPopup1.HorizontalOffset = border1.ActualWidth + point.X;
            DischargeMaterialPopup1.VerticalOffset = DischargeMaterialPopupGrid1.Height + point.Y;
            DischargeMaterialPopup1.IsOpen = true;
        }

        private void Btn_DischargeMaterialCopy_Click(object sender, RoutedEventArgs e)
        {
            DischargeMaterialPopupGrid2.Width = 500 * System.Windows.SystemParameters.PrimaryScreenHeight * 1300 / 768 / 1300;
            DischargeMaterialPopupGrid2.Height = 440 * System.Windows.SystemParameters.PrimaryScreenHeight / 768;
            System.Windows.Point point = border1.TranslatePoint(new System.Windows.Point(), this);
            DischargeMaterialPopup2.HorizontalOffset = border1.ActualWidth + point.X;
            DischargeMaterialPopup2.VerticalOffset = DischargeMaterialPopupGrid2.Height + point.Y;
            DischargeMaterialPopup2.IsOpen = true;
        }
    }

    public class PlaceMaterialFormData : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public string Index { get; set; }
        public string X1 { get; set; }
        public string Y1 { get; set; }
        public string Z1 { get; set; }
        public string θ1 { get; set; }
        public string X2 { get; set; }
        public string Y2 { get; set; }
        public string Z2 { get; set; }
        public string θ2 { get; set; }
        public Brush CheckBackground { get; set; }
    }
}
