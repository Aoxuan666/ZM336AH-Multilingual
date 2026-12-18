using Seprays.Model.Localization;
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
using System.Windows.Shapes;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;
using Seprays.Apparatus.Model;
using Seprays.Apparatus.Enum;
using ZMSYSTEM.Scan.CCD;
using System.ComponentModel;
using ZMSYSTEM.UI;

namespace ZMSYSTEM.Control
{
    /// <summary>
    /// QRWindow.xaml 的交互逻辑
    /// </summary>
    public partial class QRWindow : Window, IDisposable
    {
        private bool _disposed = false;
        private QRModel QR = new QRModel();
        private Bitmap pic = null;
        public QRWindow()
        {
            InitializeComponent();
            QR.DecodeNum = 1;
            QR.CodeMaxWidth = 700;
            QR.SignPolarity = PolarityType.AnyPolarity;
            QRmodeSet.Init(QR);
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    if (pic != null)
                    {
                        pic.Dispose();
                        pic = null;
                    }
                }
                _disposed = true;
            }
        }
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            Dispose();
        }
        /// <summary>
        /// 加载图片
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        //private void Btn_LoadImg_Click(object sender, RoutedEventArgs e)
        //{


        //    OpenFileDialog dlg = new OpenFileDialog();
        //    dlg.InitialDirectory = "c:\\";
        //    dlg.Filter = "Image files (*.bmp)|*.bmp|All Files (*.*)|*.*";
        //    dlg.RestoreDirectory = true;
        //    if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        //    {
        //        string selectedFileName = dlg.FileName;
        //        BitmapImage bitmap = new BitmapImage();
        //        bitmap.BeginInit();
        //        bitmap.UriSource = new Uri(selectedFileName);
        //        bitmap.EndInit();
        //        img.Source = bitmap;
        //        pic = System.Drawing.Image.FromFile(selectedFileName) as Bitmap;
        //    }
        //}
        public void Btn_LoadImg_Click(object sender, RoutedEventArgs e)
        {
            // 从相机抓取图片
            Bitmap ho_Image = null;
            //global.cameraOne.GrabOneImage(out ho_Image);
            MainWindow.cameraPage.GetHobjectImage(global.CurrPlat.PlatName, ref ho_Image);
            img.Source = null;
            if (ho_Image != null)
            {
                if (pic != null)
                {
                    pic.Dispose();
                    pic = null;
                }
                BitmapSource bitmapSource = ConvertBitmapToBitmapSource(ho_Image);
                img.Source = bitmapSource;
                pic = ho_Image;
            }
            else
            {
                img.Source = null;
                pic = null;
                //Common.Common.WriteMessage(false, ThisFile, "Btn_LoadImg_Click", (int)SystemErr.ERR_CAMERA, "相机抓取图片失败");
            }
        }
        public static BitmapSource ConvertBitmapToBitmapSource(Bitmap bitmap)
        {
            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
            {
                // 将 Bitmap 保存到内存流
                bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                ms.Position = 0;

                // 从内存流创建 BitmapImage
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = ms;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();

                return bitmapImage;
            }
        }

        private void Btn_Decode_Click(object sender, RoutedEventArgs e)
        {

            MVPDecodecs dec = new MVPDecodecs();
            Bitmap bitmap = (Bitmap)pic.Clone();
            string code =  dec.DecQRCode(bitmap, QR);
            //Common.Common.ShowMessageBox("二维码解析结果："+code);
            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("二维码解析结果：")+ code.ToString(), Lang.T("提示"), MessageBoxButton.OK,MessageBoxImage.Information, MessageBoxResult.OK,System.Windows.MessageBoxOptions.DefaultDesktopOnly);

        }
        public static Bitmap BitmapSourceToBitmap(BitmapSource source)
        {
            using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
            {
                BitmapEncoder encoder = new BmpBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(source));
                encoder.Save(ms);
                return new System.Drawing.Bitmap(ms);
            }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Btn_LoadImg_Click(null,null);
        }


    }
}
