using Seprays.Model.Localization;
using libzkfpcsharp;
using Seprays.Apparatus.ZKFinger;
using System;
using System.Collections.Generic;
using System.Drawing;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

 

namespace ZMSYSTEM.UI
{
    /// <summary>
    /// FingerPage.xaml 的交互逻辑
    /// </summary>
    public partial class FingerPage : Page
    {
        public IntPtr mDevHandle = MainWindow.mDevHandle;
        public IntPtr mDBHandle = MainWindow.mDBHandle;
        public bool bIsTimeToDie = true;
        public int cbCapTmp = 2048;
        byte[] FPBuffer;
        byte[][] FPTmps = new byte[3][];
        byte[][] RegTmps = new byte[3][];
        byte[] CapTmp = new byte[2048];
        byte[] RegTmp = new byte[2048];
        int RegisterCount = 0;
        bool ReginsterFinish = false;
        private int mfpWidth = 0;
        private int mfpHeight = 0;
        int cbRegTmp = 0;
        public FingerPage()
        {
            InitializeComponent();
        }

        private void Btn_SaveFinger_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ReginsterFinish)
                {

                    string fpBuffer1 = Convert.ToBase64String(FPTmps[0]);
                    string fpBuffer2 = Convert.ToBase64String(FPTmps[1]);
                    string fpBuffer3 = Convert.ToBase64String(FPTmps[2]);
                    bool ret = Finger.DBMerge(RegTmps[0], RegTmps[1], RegTmps[2], RegTmp, ref cbRegTmp);

                    if (ret)
                    {
                        string mRegTmp = Convert.ToBase64String(RegTmp);

                        ret = global.store.UpdateUserFP(SetLoginWindow.curSelectUserAccount.UserName, fpBuffer1, fpBuffer2, fpBuffer3, mfpWidth, mfpHeight, mRegTmp);
                        if (ret)
                        {
                            MessageBox.Show(Lang.T("保存成功！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        }
                        else
                        {
                            MessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                        }
                    }
                    else
                    {
                        MessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                    }
                }
                else
                {
                    MessageBox.Show(Lang.T("请录入完3次再保存！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                }
            }
            catch
            {
                MessageBox.Show(Lang.T("保存失败！ 提示"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
            }
        }

        private void DoCapture()
        {
            while (!bIsTimeToDie)
            {
                try
                {
                    cbCapTmp = 2048;
                    bool ret = Finger.AcquireFingerprint(FPBuffer, CapTmp, ref cbCapTmp);
                    if (ret)
                    {
                        MemoryStream ms = new MemoryStream();
                        BitmapFormat.GetBitmap(FPBuffer, mfpWidth, mfpHeight, ref ms);
                        Bitmap bmp = new Bitmap(ms);
                        this.Dispatcher.Invoke(new Action(() =>
                        {
                            if (RegisterCount == 0)
                            {
                                ReginsterFinish = false;
                                img1.Source = ToBitmapSource(bmp);
                                border1.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(4, 251, 139));
                                border2.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(206, 4, 251));
                                border3.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(4, 251, 139));
                                Array.Copy(FPBuffer, FPTmps[RegisterCount], mfpWidth * mfpHeight);
                                Array.Copy(CapTmp, RegTmps[RegisterCount], cbCapTmp);
                            }
                            else if (RegisterCount == 1)
                            {
                                ReginsterFinish = false;
                                img2.Source = ToBitmapSource(bmp);
                                border1.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(4, 251, 139));
                                border2.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(4, 251, 139));
                                border3.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(206, 4, 251));
                                Array.Copy(FPBuffer, FPTmps[RegisterCount], mfpWidth * mfpHeight);
                                Array.Copy(CapTmp, RegTmps[RegisterCount], cbCapTmp);
                            }
                            else if (RegisterCount == 2)
                            {
                                img3.Source = ToBitmapSource(bmp);
                                border1.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(206, 4, 251));
                                border2.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(4, 251, 139));
                                border3.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(4, 251, 139));
                                Array.Copy(FPBuffer, FPTmps[RegisterCount], mfpWidth * mfpHeight);
                                Array.Copy(CapTmp, RegTmps[RegisterCount], cbCapTmp);
                                ReginsterFinish = true;
                            }
                        }));
                        RegisterCount++;
                        if (RegisterCount > 2)
                            RegisterCount = 0;
                    }
                }
                catch { }
                Thread.Sleep(200);
            }
        }

        public BitmapSource ToBitmapSource(System.Drawing.Bitmap source)
        {
            BitmapSource bitSrc = null;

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

            return bitSrc;
        }

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                try
                {
                    byte[] bf1 = Convert.FromBase64String(SetLoginWindow.curSelectUserAccount.FPBuffer1);
                    byte[] bf2 = Convert.FromBase64String(SetLoginWindow.curSelectUserAccount.FPBuffer2);
                    byte[] bf3 = Convert.FromBase64String(SetLoginWindow.curSelectUserAccount.FPBuffer3);

                    MemoryStream ms1 = new MemoryStream();
                    BitmapFormat.GetBitmap(bf1, SetLoginWindow.curSelectUserAccount.FPWidth, SetLoginWindow.curSelectUserAccount.FPHeight, ref ms1);
                    Bitmap bmp1 = new Bitmap(ms1);
                    img1.Source = ToBitmapSource(bmp1);
                    ms1.Dispose();
                    bmp1.Dispose();
                    MemoryStream ms2 = new MemoryStream();
                    BitmapFormat.GetBitmap(bf2, SetLoginWindow.curSelectUserAccount.FPWidth, SetLoginWindow.curSelectUserAccount.FPHeight, ref ms2);
                    Bitmap bmp2 = new Bitmap(ms2);
                    img2.Source = ToBitmapSource(bmp2);
                    ms2.Dispose();
                    bmp2.Dispose();
                    MemoryStream ms3 = new MemoryStream();
                    BitmapFormat.GetBitmap(bf3, SetLoginWindow.curSelectUserAccount.FPWidth, SetLoginWindow.curSelectUserAccount.FPHeight, ref ms3);
                    Bitmap bmp3 = new Bitmap(ms3);
                    img3.Source = ToBitmapSource(bmp3);
                    ms3.Dispose();
                    bmp3.Dispose();
                }
                catch { }

                FPBuffer = Finger.GetFPData(mDevHandle,mDBHandle,ref mfpWidth,ref mfpHeight);
                for (int i = 0; i < 3; i++)
                {
                    RegTmps[i] = new byte[2048];
                    FPTmps[i] = new byte[mfpWidth * mfpHeight];
                }
            }
            catch { }
            bIsTimeToDie = false;
            Thread captureThread = new Thread(new ThreadStart(DoCapture));
            captureThread.IsBackground = true;
            captureThread.Start();
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            bIsTimeToDie = true;
        }
    }
}
