using Seprays.Model.Localization;
using HalconDotNet;
using Seprays.Core;
using Seprays.Core.Control;
using Seprays.Core.Tools;
using Seprays.Cutting.Interface;
using Seprays.Cutting.Spindle;
using Seprays.Model;
using Seprays.Motion;
using Seprays.Platform;
using Seprays.Vision;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ZMSYSTEM.UI;
using Seprays.EdgeFound;
using GdiPixelFormat = System.Drawing.Imaging.PixelFormat;   // enum：GDI+ 位图像素格式
using WpfPixelFormat = System.Windows.Media.PixelFormat;      // struct：WPF 位图像素格式
using EdgeAlignInspect;
using ZMSYSTEM.Control;
using System.Windows.Input;
using MessageBox = ZMSYSTEM.Localization.LocalizedMessageBox;

namespace ZMSYSTEM.Common
{
    class Common
    {
        [DllImport("user32.dll")]
        public static extern bool ClipCursor(IntPtr lpRect);
        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9;

        /// <summary>
        /// 蜂鸣器持继响
        /// </summary>
        private static bool _Buzzer = false;
        //private static PointF BaseMarkPoint;
        //private static double Score;
        private const string ThisFile = "Common";
        public const int CARR_NAME = 9;   //移栽平台序列，区分左右平台的PlatName
        /// <summary>
        /// 蜂鸣次数
        /// </summary>
        private static int buzzerCnt = 0;
        /// <summary>
        /// 蜂鸣定时器
        /// </summary>
        private static Timer buzzerTimer = new Timer(BuzzerHandlerFunc);
        public static bool Buzzer
        {
            get
            {
                return _Buzzer;
            }
        }
        public static int[] GetHisogram(Bitmap img)
        {

            BitmapData data = img.LockBits(new System.Drawing.Rectangle(0, 0, img.Width, img.Height), ImageLockMode.ReadWrite, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            int[] histogram = new int[256];

            //unsafe
            //{

            //    byte* ptr = (byte*)data.Scan0;

            //    int remain = data.Stride - data.Width * 3;

            //    for (int i = 0; i < histogram.Length; i++)

            //        histogram[i] = 0;

            //    for (int i = 0; i < data.Height; i++)
            //    {

            //        for (int j = 0; j < data.Width; j++)
            //        {

            //            int mean = ptr[0] + ptr[1] + ptr[2];

            //            mean /= 3;

            //            histogram[mean]++;

            //            ptr += 3;

            //        }

            //        ptr += remain;

            //    }

            //}

            //img.UnlockBits(data);

            return histogram;

        }
        private static float GetAbs(int firstNum, int secondNum)
        {

            float abs = Math.Abs((float)firstNum - (float)secondNum);

            float result = Math.Max(firstNum, secondNum);

            if (result == 0)

                result = 1;

            return abs / result;

        }
        public static float GetResult(int[] firstNum, int[] scondNum)
        {

            if (firstNum.Length != scondNum.Length)
            {

                return 0;

            }

            else
            {

                float result = 0;

                int j = firstNum.Length;

                for (int i = 0; i < j; i++)
                {

                    result += 1 - GetAbs(firstNum[i], scondNum[i]);

                    Console.WriteLine(i + "----" + result);

                }

                return result / j;

            }

        }


        #region 公共方法

        public static bool SwitchToolChange(int platIndex, bool state, ref int err)
        {
            bool ret = true;
            uint ioValue = 0;
            ioValue = state == true ? (uint)1 : 0;
            if (platIndex == 1)
            {
                if (global.systemIO.Output.ToolChange.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.ToolChange.index, ioValue, ref err);
                }
            }
            else if (platIndex == 2)
            {
                if (global.systemIO.Output.ToolChange2.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.ToolChange2.index, ioValue, ref err);
                }
            }
            return ret;
        }

        /// <summary>
        /// 关闭盖板
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool CloseCover(ref string msg)
        {
            bool ret = true;
            int err = 0;
            msg = "";
            if (global.systemParameter.CoverPlate)
            {
                ret = global.LPlat.CoverCloseTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台盖板关闭异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }
                if (global.RPlat != null)
                {
                    ret = global.RPlat.CoverCloseTask(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("右平台盖板关闭异常，异常信息:");
                        MyLog.ErrLog(" ERR:" + msg);
                        goto ERR;
                    }
                }
                //等待
                ret = global.LPlat.WaitCoverCloseTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("等待左平台盖板下降到位异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }

                ret = global.LPlat.CoverDownTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台盖板下降异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }
                if (global.RPlat != null)
                {
                    ret = global.RPlat.WaitCoverCloseTask(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("等待右平台盖板关闭到位异常，异常信息:");
                        MyLog.ErrLog(" ERR:" + msg);
                        goto ERR;
                    }
                    ret = global.RPlat.CoverDown(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("右平台盖板下降异常，异常信息:");
                        MyLog.ErrLog(" ERR:" + msg);
                        goto ERR;
                    }
                }

                ret = global.LPlat.WaitCoverDownTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台等待盖板下降到位异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }

                return ret;
                ERR:
                msg += GetErrDescription(err);
                return false;

            }
            return ret;
        }

        /// <summary>
        /// 打开盖板
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static bool OpenCover(ref string msg)
        {
            bool ret = true;
            int err = 0;
            msg = "";
            if (global.systemParameter.CoverPlate && !global.systemParameter.SinglePlatMode)
            {
                ret = global.LPlat.CoverUpTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台盖板上升异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }

                if (global.RPlat != null)
                {
                    ret = global.RPlat.CoverUpTask(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("右平台盖板上升异常，异常信息:");
                        MyLog.ErrLog(" ERR:" + msg);
                        goto ERR;
                    }

                }
                ret = global.LPlat.WaitCoverUpTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("等待左平台盖板上升异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }

                ret = global.LPlat.CoverOpenTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台盖板打开异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }

                if (global.RPlat != null)
                {
                    ret = global.RPlat.WaitCoverUpTask(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("等待右平台盖板上升异常，异常信息:");
                        MyLog.ErrLog(" ERR:" + msg);
                        goto ERR;
                    }
                    ret = global.RPlat.CoverOpen(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("右平台盖板打开异常，异常信息:");
                        MyLog.ErrLog(" ERR:" + msg);
                        goto ERR;
                    }
                }

                ret = global.LPlat.WaitCoverOpenTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("等待左平台盖板打开到位异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }
            }
            else if (global.systemParameter.EnableFixUpDnCylinder)
            {
                ret = global.LPlat.CoverUpTask(ref err);
                if (!ret)
                {
                    msg = Lang.T("左平台盖板上升异常，异常信息:");
                    MyLog.ErrLog(" ERR:" + msg);
                    goto ERR;
                }

                if (global.RPlat != null)
                {
                    ret = global.RPlat.CoverUpTask(ref err);
                    if (!ret)
                    {
                        msg = Lang.T("右平台盖板上升异常，异常信息:");
                        MyLog.ErrLog(" ERR:" + msg);
                        goto ERR;
                    }


                }
                return ret;
            }

            return ret;
                ERR:
                msg += GetErrDescription(err);
                return false;
            }
      

        #region 日志管理

        /// <summary>
        /// 日志信息
        /// </summary>
        /// <param name="value">是否是异常消息 false 异常 true 正常</param>
        /// <param name="sFile">类名</param>
        /// <param name="sMethod">方法名</param>
        /// <param name="nEcode"></param>
        /// <param name="megbody"></param>
        public static void WriteMessage(bool value, string sFile, string sMethod, int nEcode, string megbody)
        {
            if (value)
            {
                //正常
                Application.Current.Dispatcher?.BeginInvoke(new Action(() =>
                {
                    if (MainWindow.mainWindow.ListBox_Message.Items.Count > 100)
                    {
                        for (int i = 0; i < 50; i++)
                        {
                            MainWindow.mainWindow.ListBox_Message.Items.RemoveAt(0);
                        }
                    }
                    ListBoxItem listBoxItem = new ListBoxItem();
                    listBoxItem.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(65, 140, 240));
                    listBoxItem.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + megbody;
                    MainWindow.mainWindow.ListBox_Message.Items.Add(listBoxItem);
                    MainWindow.mainWindow.ListBox_Message.ScrollIntoView(MainWindow.mainWindow.ListBox_Message.Items[MainWindow.mainWindow.ListBox_Message.Items.Count - 1]);
                }));
            }
            else
            {
                //红色
                Application.Current.Dispatcher?.BeginInvoke(new Action(() =>
                {
                    if (MainWindow.mainWindow.ListBox_Message.Items.Count > 100)
                    {
                        for (int i = 0; i < 50; i++)
                        {
                            MainWindow.mainWindow.ListBox_Message.Items.RemoveAt(0);
                        }
                    }
                    ListBoxItem listBoxItem = new ListBoxItem();
                    listBoxItem.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 0, 0));
                    listBoxItem.Content = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + megbody;
                    MainWindow.mainWindow.ListBox_Message.Items.Add(listBoxItem);
                    MainWindow.mainWindow.ListBox_Message.ScrollIntoView(MainWindow.mainWindow.ListBox_Message.Items[MainWindow.mainWindow.ListBox_Message.Items.Count - 1]);
                }));
            }
            string megTitle = "";
            Enum e = EnumTool.GetEnumByValue(typeof(MachineState), ((int)global.Machine.currMachineState).ToString());
            megTitle = EnumTool.GetEnumDescription(e);
            MyLog.TLog(sFile, sMethod, nEcode, megTitle + "|" + megbody);
        }



        /// <summary>
        /// 获取输入框数据,并判定新数据是否大于差异值,大于差异值则修改并写参数修改日志
        /// </summary>
        /// <param name="txb">输入框</param>
        /// <param name="desc">参数描述</param>
        /// <param name="oldVal">参数原值</param>
        /// <param name="difference">差异值</param>
        /// <returns></returns>
        public static float GetAndWriteParamChangeLog(TextBox txb, string desc, float oldVal, float difference = 0.000001f)
        {
            float switchValue;
            if (!float.TryParse(txb.Text, out switchValue)) switchValue = oldVal;
            // 值发生了变化,写日志
            if (Math.Abs(switchValue - oldVal) > difference)
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" + oldVal.ToString("f4") + "->" + switchValue.ToString("f4"));
            }
            return switchValue;
        }

        /// <summary>
        /// 获取输入框数据,并判定新数据是否大于差异值,大于差异值则修改并写参数修改日志
        /// </summary>
        /// <param name="txb">输入框</param>
        /// <param name="desc">参数描述</param>
        /// <param name="oldVal">参数原值</param>
        /// <param name="difference">差异值</param>
        /// <returns></returns>
        public static int GetAndWriteParamChangeLog(TextBox txb, string desc, int oldVal)
        {
            int switchValue;
            if (!int.TryParse(txb.Text, out switchValue)) switchValue = oldVal;
            // 值发生了变化,写日志
            if (switchValue != oldVal)
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" + oldVal.ToString("f4") + "->" + switchValue.ToString("f4"));
            }
            return switchValue;
        }

        /// <summary>
        /// 获取输入框数据,并判定新数据是否大于差异值,大于差异值则修改并写参数修改日志
        /// </summary>
        /// <param name="txb">输入框</param>
        /// <param name="desc">参数描述</param>
        /// <param name="oldVal">参数原值</param>
        /// <param name="difference">差异值</param>
        /// <returns></returns>
        public static string GetAndWriteParamChangeLog(TextBox txb, string desc, string oldVal)
        {
            // 值发生了变化,写日志
            if (txb.Text != oldVal)
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" + oldVal + "->" + txb.Text);
            }
            return txb.Text;
        }
        /// <summary>
        /// 获取输入框数据,并判定新旧数据是否不同,不同则修改并写参数修改日志
        /// </summary>
        /// <param name="ckb">选择框</param>
        /// <param name="desc">参数描述</param>
        /// <param name="oldVal">参数原值</param>
        /// <returns></returns>
        public static bool GetAndWriteParamChangeLog(CheckBox ckb, string desc, bool oldVal)
        {
            bool switchValue = ckb.IsChecked ?? oldVal;
            // 值发生了变化,写日志 OPEN
            if (switchValue != oldVal)
            {
                if (switchValue)
                {
                    WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" +
                        Lang.T("关闭") + "->" + 
                        Lang.T("打开"));
                }
                else
                {
                    WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" +
                    Lang.T("打开") + "->" + 
                    Lang.T("关闭"));
                }

            }
            return switchValue;
        }

        /// <summary>
        /// 获取输入框数据,并判定新旧数据是否不同,不同则修改并写参数修改日志
        /// </summary>
        /// <param name="ckb">选择框</param>
        /// <param name="desc">参数描述</param>
        /// <param name="oldVal">参数原值</param>
        /// <returns></returns>
        public static bool GetAndWriteParamChangeLog(RadioButton ckb, string desc, bool oldVal)
        {
            bool switchValue = ckb.IsChecked ?? oldVal;
            // 值发生了变化,写日志
            if (switchValue)
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" +
                    Lang.T("关闭") + "->" +
                    Lang.T("打开"));
            }
            else
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" +
                Lang.T("打开") + "->" +
                Lang.T("关闭"));
            }
            return switchValue;
        }

        /// <summary>
        /// 获取输入框数据,并判定新旧数据是否不同,不同则修改并写参数修改日志
        /// </summary>
        /// <param name="ckb">选择框</param>
        /// <param name="desc">参数描述</param>
        /// <param name="oldVal">参数原值</param>
        /// <returns></returns>
        public static string GetAndWriteParamChangeLog(ComboBox ckb, string desc, string oldVal)
        {
            string switchValue = ckb.Text;
            // 值发生了变化,写日志
            if (switchValue != oldVal)
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" + oldVal + "->" + switchValue);
            }
            return switchValue;
        }

        /// <summary>
        /// 获取输入框数据,并判定新旧数据是否不同,不同则修改并写参数修改日志
        /// </summary>
        /// <param name="ckb">选择框</param>
        /// <param name="desc">参数描述</param>
        /// <param name="oldVal">参数原值</param>
        /// <returns></returns>
        public static T GetAndWriteParamChangeLog<T>(ComboBox ckb, string desc, T oldVal) where T : Enum
        {
            string switchValue = "NULL", strOldVal = "NULL";
            if (ckb.SelectedIndex != -1)
            {
                switchValue = ((ComboBoxItem)ckb.SelectedItem)?.Content?.ToString();
            }
            if (oldVal != null)
            {
                if (CanConvertEnumToInt<T>())
                {
                    int index = -1;
                    if (!int.TryParse(((object)oldVal).ToString(), out index)) index = -1;
                    //int index = Convert.ToInt32();
                    if (index > -1)
                    {
                        strOldVal = ((ComboBoxItem)ckb.Items[index]).Content.ToString();
                    }
                }
                else
                {
                    strOldVal = oldVal.ToString();
                }
            }

            // 值发生了变化,写日志
            if (switchValue != strOldVal)
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" + strOldVal + "->" + switchValue);
            }
            if (CanConvertEnumToInt<T>())
            {
                return (T)(object)ckb.SelectedIndex;
            }
            else 
            {
                return (T)(object)switchValue;
            }
        }

        /// <summary>
        /// 特殊枚举类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ckb"></param>
        /// <param name="desc"></param>
        /// <param name="oldVal"></param>
        /// <returns></returns>
        public static int GetAndWriteComboxChangeLog(ComboBox ckb,int old, string desc, string oldVal) 
        {
            string switchValue = "NULL", strOldVal = "NULL";
            if (ckb.SelectedIndex != -1)
            {
                switchValue = ((ComboBoxItem)ckb.SelectedItem)?.Content?.ToString();
            }
            // 值发生了变化,写日志
            if (ckb.SelectedIndex != old)
            {
                WriteMessage(true, ThisFile, "Btn_Ok_Click", (int)SystemErr.Err_None, Lang.T("参数") + $"-->{desc}:" + strOldVal + "->" + switchValue);
            }
            return ckb.SelectedIndex;
        }
        public static bool CanConvertEnumToInt<T>() where T : Enum
        {
            // 获取枚举的基础类型
            Type underlyingType = Enum.GetUnderlyingType(typeof(T));

            // 判断基础类型是否是 int 或兼容类型
            return underlyingType == typeof(int) ||
                   underlyingType == typeof(sbyte) ||
                   underlyingType == typeof(byte) ||
                   underlyingType == typeof(short) ||
                   underlyingType == typeof(ushort);
        }


        #endregion

        #region 机械手模式

        /// <summary>
        /// 允许机械手取料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ExtramanMaterial(int index, bool state, ref int err)
        {
            err = 0;
            bool ret = true;
            if(global.systemParameter.ExtramanpModel)
            {
                int ioValue = state ? 1 : 0;
                if(index ==1)
                {
                    if(global.systemIO.Output.ExtramanMaterialLeft.enable)
                    {
                        ret = global.motion.SetOutput(global.systemIO.Output.ExtramanMaterialLeft.index,(uint)ioValue,ref err);
                    }
                }
                else
                {
                    if (global.systemIO.Output.ExtramanMaterialRight.enable)
                    {
                        ret = global.motion.SetOutput(global.systemIO.Output.ExtramanMaterialRight.index, (uint)ioValue, ref err);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 允许机械手入料
        /// </summary>
        /// <param name="index"></param>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ExtramanFeed(int index, bool state, ref int err)
        {
            err = 0;
            bool ret = true;
            if (global.systemParameter.ExtramanpModel)
            {
                int ioValue = state ? 1 : 0;
                if (index == 1)
                {
                    if (global.systemIO.Output.ExtramanFeedLeft.enable)
                    {
                        ret = global.motion.SetOutput(global.systemIO.Output.ExtramanFeedLeft.index, (uint)ioValue, ref err);
                    }
                }
                else
                {
                    if (global.systemIO.Output.ExtramanFeedRight.enable)
                    {
                        ret = global.motion.SetOutput(global.systemIO.Output.ExtramanFeedRight.index, (uint)ioValue, ref err);
                    }
                }
            }

            return ret;
        }

        /// <summary>
        /// 机械手NG取料信号
        /// </summary>
        /// <param name="index"></param>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool ExtramanNg(int index, bool state, ref int err)
        {
            err = 0;
            bool ret = true;
            if (global.systemParameter.ExtramanpModel)
            {
                int ioValue = state ? 1 : 0;
                if (index == 1)
                {
                    if (global.systemIO.Output.ExtramanNgLeft.enable)
                    {
                        ret = global.motion.SetOutput(global.systemIO.Output.ExtramanNgLeft.index, (uint)ioValue, ref err);

                    }
                }
                else
                {
                    if (global.systemIO.Output.ExtramanNgRight.enable)
                    {
                        ret = global.motion.SetOutput(global.systemIO.Output.ExtramanNgRight.index, (uint)ioValue, ref err);
                        if (state)
                        {
                            ExtramanMaterial(global.LPlat.PlatName, false, ref err);
                            if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                            {
                                ExtramanMaterial(global.RPlat.PlatName, false, ref err);
                            }
                        }
                    }
                }
            }

            return ret;
        }



        /// <summary>
        /// 机械手报警信号
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool SwitchExtramanAlarm( bool state, ref int err)
        {
            err = 0;
            bool ret = true;
            if (global.systemParameter.ExtramanpModel)
            {
                int ioValue = state ? 1 : 0;

                if (global.systemIO.Output.ExtramanAlarm.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.ExtramanAlarm.index, (uint)ioValue, ref err);
                    if (state)
                    {
                        ExtramanMaterial(global.LPlat.PlatName, false, ref err);
                        if (global.RPlat != null && !global.systemParameter.SinglePlatMode)
                        {
                            ExtramanMaterial(global.RPlat.PlatName, false, ref err);
                        }
                    }
                }

            }

            return ret;
        }

        #endregion
        public static void LoadLanguageFile(string languagefileName)
        {
            if (string.IsNullOrWhiteSpace(languagefileName)) return;
            string code = Path.GetFileNameWithoutExtension(languagefileName);
            Lang.Switch(code);
        }

        public static string LocalStr(string sKey)
        {
            return Lang.T(sKey);
        }

        public static void LightingControlAndBuzzer(bool y, bool g, bool r, int b)
        {
            int err = 0;
            LightingControlAndBuzzer(y, g, r, b, ref err);
        }

        /// <summary>
        /// 三色灯控制与蜂鸣器
        /// </summary>
        /// <param name="y">黄灯</param>
        /// <param name="g">绿灯</param>
        /// <param name="r">红灯</param>
        /// <param name="b">b=0无声、b=1 短、b=2 长</param>
        /// <param name="err"></param>
        public static void LightingControlAndBuzzer(bool y, bool g, bool r, int b, ref int err)//b=0无声，b=1 短 , b=2 长
        {
            if (y)
            {
                global.motion.SetOutput(global.systemIO.Output.YellowLight.index, 1, ref err); //三色灯黄灯
            }
            else
            {
                global.motion.SetOutput(global.systemIO.Output.YellowLight.index, 0, ref err); //三色灯黄灯
            }

            if (g)
            {
                global.motion.SetOutput(global.systemIO.Output.GreenLight.index, 1, ref err); //三色灯绿灯
            }
            else
            {
                global.motion.SetOutput(global.systemIO.Output.GreenLight.index, 0, ref err); //三色灯绿灯
            }

            if (r)
            {
                global.motion.SetOutput(global.systemIO.Output.RedLight.index, 1, ref err); //三色灯红灯
            }
            else
            {
                global.motion.SetOutput(global.systemIO.Output.RedLight.index, 0, ref err); //三色灯红灯
            }

            if (b == 0)
            {
                _Buzzer = false;
                global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 0, ref err);//蜂鸣器
            }

            if (b == 1)
            {
                _Buzzer = false;
                SetBuzzer(1);//蜂鸣器
            }

            if (b == 2)
            {
                _Buzzer = false;
                Thread.Sleep(100);
                _Buzzer = true;
                LoopBuzzer();//蜂鸣器 待修改完善
            }
        }

        private static void BuzzerHandlerFunc(object arg)
        {
            try
            {
                // 不蜂鸣 并且 次数小于1
                if (!_Buzzer && buzzerCnt < 1)
                {
                    buzzerTimer.Change(-1, -1);// 终止
                    return;
                }

                int err = 0;
                _ = global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 1, ref err);//蜂鸣器
                Thread.Sleep(800);
                _ = global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 0, ref err);//蜂鸣器
                Thread.Sleep(800);
                if (buzzerCnt > 0) buzzerCnt--;
            }
            catch
            {

            }
            // Thread.Sleep(500);
            // buzzerTimer.Change(-1, -1);
        }

        /// <summary>
        /// 蜂鸣器响
        /// </summary>      
        private static void SetBuzzer(int count)
        {
            buzzerCnt = count;
            buzzerTimer.Change(0, 1800);
            //new Thread(() =>
            //{
            //    do
            //    {
            //        buzzerTimer.Change(0, Timeout.Infinite);
            //        //_ = global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 1, ref err);//蜂鸣器
            //        //Thread.Sleep(800);
            //        //_ = global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 0, ref err);//蜂鸣器
            //        Thread.Sleep(500);
            //        count--;
            //    } while (count > 0);
            //}).Start();
        }

        /// <summary>
        /// 蜂鸣长响
        /// </summary>
        private static void LoopBuzzer()
        {
            //int err = 0;

            buzzerTimer.Change(0, 1800);
            //new Thread(() =>
            //{
            //    do
            //    {
            //        buzzerTimer.Change(0, Timeout.Infinite);
            //        //_ = global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 1, ref err);//蜂鸣器
            //        //Thread.Sleep(500);
            //        //_ = global.motion.SetOutput(global.systemIO.Output.Buzzer.index, 0, ref err);//蜂鸣器   
            //        Thread.Sleep(500);
            //    } while (_Buzzer);
            //}).Start();
        }

        public static void CloseBuzzer()
        {
            _Buzzer = false;
        }
        /// <summary>
        /// 关闭所有光源
        /// </summary>
        public static void CloseAllLed()
        {
            int MoErr = 0;
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                if (global.systemParameter.EnableRingLightLeft)
                {
                    if (global.systemIO.Output.Light?.enable!=null)
                    {
                       if( global.systemIO.Output.Light.enable) global.motion.SetOutput(global.systemIO.Output.Light.index, 0, ref MoErr);
                    }
                }
                if (global.systemParameter.EnableCoaxialLightLeft)
                {
                    if (global.systemIO.Output.Light3?.enable!=null)
                    {
                        if (global.systemIO.Output.Light3.enable)
                        global.motion.SetOutput(global.systemIO.Output.Light3.index, 0, ref MoErr);
                    }
                }


                if (global.systemParameter.EnableRingLightRight)
                {
                    if (global.systemIO.Output.Light2?.enable!=null)
                    {
                        if (global.systemIO.Output.Light2.enable)
                            global.motion.SetOutput(global.systemIO.Output.Light2.index, 0, ref MoErr);
                    }
                }
                if (global.systemParameter.EnableCoaxialLightRight)
                {
                    if (global.systemIO.Output.Light4?.enable!=null)
                    {
                        if (global.systemIO.Output.Light4.enable)
                            global.motion.SetOutput(global.systemIO.Output.Light4.index, 0, ref MoErr);
                    }
                }

            }
            else
            {
                if (global.systemParameter.EnableRingLightLeft)
                {
                    if (global.systemIO.Output.Light?.enable!=null)
                    {
                        if (global.systemIO.Output.Light.enable)
                            global.motion.SetOutput(global.systemIO.Output.Light.index, 0, ref MoErr);
                    }
                }
                if (global.systemParameter.EnableCoaxialLightLeft)
                {
                    if (global.systemIO.Output.Light3?.enable!=null)
                    {
                        if (global.systemIO.Output.Light3.enable)
                            global.motion.SetOutput(global.systemIO.Output.Light3.index, 0, ref MoErr);
                    }
                }
            }

        }
        /// <summary>
        /// 双主轴光源开启
        /// </summary>
        /// <param name="status"></param>
        public static void EnvironmentLightsByDouble()
        {
            int err = 0;
            if (global.systemParameter.EnableRingLightLeft)
            {
                if (global.systemIO.Output.Light?.enable != null)
                {
                    if (global.systemIO.Output.Light.enable)
                        global.motion.SetOutput(global.systemIO.Output.Light.index, 1, ref err);
                }
            }
            if (global.systemParameter.EnableCoaxialLightLeft)
            {
                if (global.systemIO.Output.Light3?.enable != null)
                {
                    if (global.systemIO.Output.Light3.enable)
                        global.motion.SetOutput(global.systemIO.Output.Light3.index, 1, ref err);
                }
            }


            if (global.systemParameter.EnableRingLightRight)
            {
                if (global.systemIO.Output.Light2?.enable != null)
                {
                    if (global.systemIO.Output.Light2.enable)
                        global.motion.SetOutput(global.systemIO.Output.Light2.index, 1, ref err);
                }
            }
            if (global.systemParameter.EnableCoaxialLightRight)
            {
                if (global.systemIO.Output.Light4?.enable != null)
                {
                    if (global.systemIO.Output.Light4.enable)
                        global.motion.SetOutput(global.systemIO.Output.Light4.index, 1, ref err);
                }
            }
        }

        /// <summary>
        /// 照明灯
        /// </summary>      
        public static void EnvironmentLights(int index, bool status, bool colseAll = false)
        {
            if (colseAll)
            {
                CloseAllLed();
                return;
            }
            int MoErr = 0;
            if (index == global.LPlat.PlatName)
            {
                if (global.systemParameter.EnableRingLightLeft)
                {
                    if (global.systemIO.Output.Light?.enable != null)
                    {
                        if (global.systemIO.Output.Light.enable)
                        {
                            if (status)
                                global.motion.SetOutput(global.systemIO.Output.Light.index, 1, ref MoErr);
                            else
                                global.motion.SetOutput(global.systemIO.Output.Light.index, 0, ref MoErr);
                        }
                    }
                }
                if (global.systemParameter.EnableCoaxialLightLeft)
                {
                    if (global.systemIO.Output.Light3?.enable != null)
                    {
                        if (global.systemIO.Output.Light3.enable)
                        {
                            if (status)
                                global.motion.SetOutput(global.systemIO.Output.Light3.index, 1, ref MoErr);
                            else
                                global.motion.SetOutput(global.systemIO.Output.Light3.index, 0, ref MoErr);
                        }
                    }
                }
            }
            else if (index == global.RPlat.PlatName)
            {
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {

                    if (global.systemParameter.EnableRingLightRight)
                    {
                        if (global.systemIO.Output.Light2?.enable != null)
                        {
                            if (global.systemIO.Output.Light2.enable)
                            {
                                if (status)
                                    global.motion.SetOutput(global.systemIO.Output.Light2.index, 1, ref MoErr);
                                else
                                    global.motion.SetOutput(global.systemIO.Output.Light2.index, 0, ref MoErr);
                            }
                        }
                    }
                    if (global.systemParameter.EnableCoaxialLightRight)
                    {
                        if (global.systemIO.Output.Light4?.enable != null)
                        {
                            if (global.systemIO.Output.Light4.enable)
                            {
                                if (status)
                                    global.motion.SetOutput(global.systemIO.Output.Light4.index, 1, ref MoErr);
                                else
                                    global.motion.SetOutput(global.systemIO.Output.Light4.index, 0, ref MoErr);
                            }
                        }
                    }

                }
                else
                {
                    if (global.systemParameter.EnableRingLightLeft)
                    {
                        if (global.systemIO.Output.Light?.enable != null)
                        {
                            if (global.systemIO.Output.Light.enable)
                            {
                                if (status)
                                    global.motion.SetOutput(global.systemIO.Output.Light.index, 1, ref MoErr);
                                else
                                    global.motion.SetOutput(global.systemIO.Output.Light.index, 0, ref MoErr);
                            }
                        }
                    }
                    if (global.systemParameter.EnableCoaxialLightLeft)
                    {
                        if (global.systemIO.Output.Light3?.enable != null)
                        {
                            if (global.systemIO.Output.Light3.enable)
                            {
                                if (status)
                                    global.motion.SetOutput(global.systemIO.Output.Light3.index, 1, ref MoErr);
                                else
                                    global.motion.SetOutput(global.systemIO.Output.Light3.index, 0, ref MoErr);
                            }
                        }
                    }
                }
            }
            else if (index == CARR_NAME)
            {
                if (global.systemIO.Output.Light5?.enable != null)
                {
                    if (global.systemIO.Output.Light5.enable)
                    {
                        if (status)
                            global.motion.SetOutput(global.systemIO.Output.Light5.index, 1, ref MoErr);
                        else
                            global.motion.SetOutput(global.systemIO.Output.Light5.index, 0, ref MoErr);
                    }

                }
            }
        }
        /// <summary>

        /// <summary>
        /// 集尘器
        /// </summary>      
        public static void DustCollector(bool left, bool DustCollectFlag, bool delay)
        {
            int MoErr = 0;
            if (global.IsDoubleSpindles|| (global.systemIO.Output.DustControl2.enable && global.systemParameter.DustModel == DustType.UP_DOWN))
            {
                if (left)
                {
                    if (global.systemIO.Output.DustControl.enable)
                    {
                        if (DustCollectFlag)
                        {
                            global.motion.SetOutput(global.systemIO.Output.DustControl.index, 1, ref MoErr);
                            if (delay)
                            {
                                Thread.Sleep(global.systemParameter.DustStartDelay * 60000);
                            }
                        }
                        else
                        {

                            if (delay)
                            {
                                Thread.Sleep(global.systemParameter.DustStopDelay * 60000);

                            }
                            global.motion.SetOutput(global.systemIO.Output.DustControl.index, 0, ref MoErr);
                        }
                    }
                }
                else
                {
                    if (global.systemIO.Output.DustControl2.enable)
                    {
                        if (DustCollectFlag)
                        {
                            global.motion.SetOutput(global.systemIO.Output.DustControl2.index, 1, ref MoErr);
                        }
                        else
                        {
                            global.motion.SetOutput(global.systemIO.Output.DustControl2.index, 0, ref MoErr);
                        }
                    }
                }

            }
            else
            {
                if (global.systemIO.Output.DustControl.enable)
                {
                    if (DustCollectFlag)
                    {
                        global.motion.SetOutput(global.systemIO.Output.DustControl.index, 1, ref MoErr);
                        if (delay)
                        {
                            Thread.Sleep(global.systemParameter.DustStartDelay * 60000);
                        }
                    }
                    else
                    {

                        if (delay)
                        {
                            Thread.Sleep(global.systemParameter.DustStopDelay * 60000);

                        }
                        global.motion.SetOutput(global.systemIO.Output.DustControl.index, 0, ref MoErr);
                    }
                }
            }


        }

        /// <summary>
        /// 获取切割模式
        /// </summary>
        /// <param name="plunge">慢下刀</param>
        /// <param name="back">缓收刀</param>
        /// <param name="return1">回刀</param>
        /// <param name="again">重刀</param>
        /// <returns></returns>
        public static string GetPatternType(bool plunge, bool back, bool return1, bool again, bool vision)
        {
            //((int)type).ToString("X"); 
            if (vision)
            {
                return "100";
            }
            if (!plunge && !back && !return1 && !again)
            {
                return ((int)PatiernType.None).ToString("X2");
            }
            else if (plunge && !back && !return1 && !again)
            {
                return ((int)PatiernType.Plunge).ToString("X2");
            }
            else if (!plunge && back && !return1 && !again)
            {
                return ((int)PatiernType.Back).ToString("X2");
            }
            else if (plunge && back && !return1 && !again)
            {
                return ((int)PatiernType.Back_Plunge).ToString("X2");
            }
            else if (!plunge && !back && return1 && !again)
            {
                return ((int)PatiernType.Return).ToString("X2");
            }
            else if (!plunge && !back && !return1 && again)
            {
                return ((int)PatiernType.Again).ToString("X2");
            }
            else if (!plunge && !back && return1 && again)
            {
                return ((int)PatiernType.Again_Return).ToString("X2");
            }
            else if (plunge && !back && return1 && !again)
            {
                return ((int)PatiernType.Plunge_Return).ToString("X2");
            }
            else if (plunge && !back && !return1 && again)
            {
                return ((int)PatiernType.Plunge_Again).ToString("X2");
            }
            else if (plunge && !back && return1 && again)
            {
                return ((int)PatiernType.Plunge_Again_Return).ToString("X2");
            }
            else if (!plunge && back && return1 && !again)
            {
                return ((int)PatiernType.Back_Return).ToString("X2");
            }
            else if (!plunge && back && !return1 && again)
            {
                return ((int)PatiernType.Back_Again).ToString("X2");
            }
            else if (!plunge && back && return1 && again)
            {
                return ((int)PatiernType.Back_Again_Return).ToString("X2");
            }
            else if (plunge && back && return1 && !again)
            {
                return ((int)PatiernType.Back_Plunge_Return).ToString("X2");
            }
            else if (plunge && back && !return1 && again)
            {
                return ((int)PatiernType.Back_Plunge_Again).ToString("X2");
            }
            else if (plunge && back && return1 && again)
            {
                return ((int)PatiernType.ALL).ToString("X2");
            }
            else
            {
                return "00";
            }
        }

        /// <summary>
        /// 根据切割模式判定勾选
        /// </summary>
        /// <param name="plunge">慢下刀</param>
        /// <param name="back">缓收刀</param>
        /// <param name="return1">回刀</param>
        /// <param name="again">重刀</param>
        /// <returns></returns>
        public static void GetPatternTypeCheck(PatiernType patiern, ref bool plunge, ref bool back, ref bool return1, ref bool again)
        {
            switch (patiern)
            {
                case PatiernType.None:
                    plunge = false;
                    back = false;
                    return1 = false;
                    again = false;
                    break;
                case PatiernType.Plunge:
                    plunge = true;
                    back = false;
                    return1 = false;
                    again = false;
                    break;
                case PatiernType.Back:
                    plunge = false;
                    back = true;
                    return1 = false;
                    again = false;
                    break;
                case PatiernType.Back_Plunge:
                    plunge = true;
                    back = true;
                    return1 = false;
                    again = false;
                    break;
                case PatiernType.Return:
                    plunge = false;
                    back = false;
                    return1 = true;
                    again = false;
                    break;
                case PatiernType.Again:
                    plunge = false;
                    back = false;
                    return1 = false;
                    again = true;
                    break;
                case PatiernType.Again_Return:
                    plunge = false;
                    back = false;
                    return1 = true;
                    again = true;
                    break;
                case PatiernType.Plunge_Return:
                    plunge = true;
                    back = false;
                    return1 = true;
                    again = false;
                    break;
                case PatiernType.Plunge_Again:
                    plunge = true;
                    back = false;
                    return1 = false;
                    again = true;
                    break;
                case PatiernType.Plunge_Again_Return:
                    plunge = true;
                    back = false;
                    return1 = true;
                    again = true;
                    break;
                case PatiernType.Back_Return:
                    plunge = false;
                    back = true;
                    return1 = true;
                    again = false;
                    break;
                case PatiernType.Back_Again:
                    plunge = false;
                    back = true;
                    return1 = false;
                    again = true;
                    break;
                case PatiernType.Back_Again_Return:
                    plunge = false;
                    back = true;
                    return1 = true;
                    again = true;
                    break;
                case PatiernType.Back_Plunge_Return:
                    plunge = true;
                    back = true;
                    return1 = true;
                    again = false;
                    break;
                case PatiernType.Back_Plunge_Again:
                    plunge = true;
                    back = true;
                    return1 = false;
                    again = true;
                    break;
                case PatiernType.ALL:
                    plunge = true;
                    back = true;
                    return1 = true;
                    again = true;
                    break;
                default:
                    plunge = false;
                    back = false;
                    return1 = false;
                    again = false;
                    break;
            };
        }

        /// <summary>
        /// 检测模形路径
        /// </summary>      
        public static bool CheckPathData(int PlatType)
        {
            int PlatIndex = PlatType;
            if (PlatIndex == 1)
            {
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            break;
                        case 1:
                        case 31:
                        case 61:
                        case 32:
                        case 62:
                        case 63:
                            try
                            {
                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 31)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 32)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }
                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 61)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 62)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 62)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 63)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 2:
                            try
                            {
                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 4:
                        case 5:
                            try
                            {
                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][6].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                    }
                }

            }
            else if (PlatIndex == 2)
            {
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            break;
                        case 1:
                        case 31:

                        case 61:
                        case 32:
                        case 62:
                        case 63:
                            try
                            {
                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 31)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 32)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }
                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 61)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 62)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 62)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 63)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 2:
                            try
                            {
                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 4:
                        case 5:
                            try
                            {
                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][6].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 检测模形路径
        /// </summary>      
        public static bool CheckPathDataAndDelete(int PlatType)
        {
            int PlatIndex = PlatType;
            if (PlatIndex == 1)
            {
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            break;
                        case 1:
                        case 31:
                        case 61:
                        case 32:
                        case 62:
                        case 63:
                            try
                            {
                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 31)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 32)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }
                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 61)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 62)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 62)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 63)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 2:
                            try
                            {
                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 4:
                        case 5:
                            try
                            {
                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][6].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                    }
                }

            }
            else if (PlatIndex == 2)
            {
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            break;
                        case 1:
                        case 31:

                        case 61:
                        case 32:
                        case 62:
                        case 63:
                            try
                            {
                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 31)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 32)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }
                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 61)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 62)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 62)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 63)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                        }));
                                        return false;
                                    }
                                }

                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 2:
                            try
                            {
                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 4:
                        case 5:
                            try
                            {
                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][6].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathData", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("切削笔记录数据不完整"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据. 或使用鼠标右键\r\n单击下方表格对应的切削记录，选择修改信息"), Lang.T("信息"));
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                    }
                }
            }
            return true;
        }
        /// <summary>
        /// 比较对象是否一致
        /// </summary>  
        [HandleProcessCorruptedStateExceptions]
        [SecurityCritical]
        public static bool CompareObj(LRParam obj1, LRParam obj2)
        {
            if (obj1 == null || obj2 == null || obj1.GetType() != obj2.GetType())
            {
                return false;
            }

            try
            {
                // Compare objects using byte arrays...
                using (MemoryStream memStream = new MemoryStream())
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.Clone));

                    // Get byte array of"this" object...
                    binaryFormatter.Serialize(memStream, obj1);
                    byte[] b1 = memStream.ToArray();

                    // Get byte array of object to be compared...
                    memStream.SetLength(0);
                    binaryFormatter.Serialize(memStream, obj2);
                    byte[] b2 = memStream.ToArray();

                    // Compare array sizes. If equal, no further comparisons are necessary...
                    if (b1.Length != b2.Length)
                        return false;

                    // If sizes are equal, compare each byte while inequality is not found...
                    for (int i = 0; i < b1.Length; i++)
                    {
                        if (b1[i] != b2[i])
                            return false;
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 比较对象是否一致
        /// </summary> 
        [HandleProcessCorruptedStateExceptions]
        [SecurityCritical]
        public static bool CompareObj(SystemParam obj1, SystemParam obj2)
        {
            // If comparison object is null or is a different type, no further comparisons are necessary...
            if (obj1 == null || obj2 == null || obj1.GetType() != obj2.GetType())
            {
                return false;
            }
            try
            {

                // Compare objects using byte arrays...
                using (MemoryStream memStream = new MemoryStream())
                {
                    BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.Clone));

                    // Get byte array of"this" object...
                    binaryFormatter.Serialize(memStream, obj1);
                    byte[] b1 = memStream.ToArray();

                    // Get byte array of object to be compared...
                    memStream.SetLength(0);
                    binaryFormatter.Serialize(memStream, obj2);
                    byte[] b2 = memStream.ToArray();

                    // Compare array sizes. If equal, no further comparisons are necessary...
                    if (b1.Length != b2.Length)
                        return false;

                    // If sizes are equal, compare each byte while inequality is not found...
                    for (int i = 0; i < b1.Length; i++)
                    {
                        if (b1[i] != b2[i])
                            return false;
                    }
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        #region 系统初始化管理
        public static void InitDevicesParam()
        {
            int err = 0;
            switch (global.Management.deviceType.ToString())
            {
                case "ZM300N":
                    global.Devices = DevicesType.ZM300N;
                    global.systemParameter.Devices = DevicesType.ZM300N;
                    global.IsOnLine = false;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    global.systemParameter.spindlesType = SpindlesType.Cutter;
                    global.systemParameter.ManualMode = true;
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.PType = Seprays.Model.Enum.PalletizeType.None;
                    break;
                case "ZM310L":
                    global.Devices = DevicesType.ZM310L;
                    global.systemParameter.Devices = DevicesType.ZM310L;
                    global.IsOnLine = false;
                    global.IsDoublePlat = false;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    global.systemParameter.spindlesType = SpindlesType.Cutter;
                    global.systemParameter.ManualMode = true;
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.PType = Seprays.Model.Enum.PalletizeType.None;
                    //单平台
                    global.systemParameter.SinglePlatMode = true;
                    break;
                case "ZM300H":
                    global.Devices = DevicesType.ZM300H;
                    global.IsOnLine = false;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    global.systemParameter.spindlesType = SpindlesType.Cutter_Saw;
                    global.systemParameter.Devices = DevicesType.ZM300H;
                    global.systemParameter.ManualMode = true;
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.PType = Seprays.Model.Enum.PalletizeType.None;
                    break;
                case "ZM300SV":
                    global.Devices = DevicesType.ZM300SV;
                    global.IsOnLine = false;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    global.systemParameter.spindlesType = SpindlesType.Saw;
                    global.systemParameter.Devices = DevicesType.ZM300SV;
                    global.systemParameter.ManualMode = true;
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.PType = Seprays.Model.Enum.PalletizeType.None;
                    break;
                case "ZM360AT":
                    global.Devices = DevicesType.ZM360AT;
                    global.systemParameter.Devices = DevicesType.ZM360AT;
                    global.IsOnLine = true;
                    global.IsDoubleSpindles = false;
                    global.IsDoublePlat = false;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.systemParameter.DoubleSpindle = false;
                    global.systemParameter.spindlesType = SpindlesType.Cutter;
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.PType = Seprays.Model.Enum.PalletizeType.Double_Suction;
                    break;
                case "ZM336AT":
                    global.Devices = DevicesType.ZM336AT;
                    global.systemParameter.Devices = DevicesType.ZM336AT;
                    global.IsOnLine = true;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.systemParameter.spindlesType = SpindlesType.Cutter;
                    global.PType = Seprays.Model.Enum.PalletizeType.Single_Suction;
                    break;
                case "ZM336ASV":
                    global.Devices = DevicesType.ZM336ASV;
                    global.systemParameter.Devices = DevicesType.ZM336ASV;
                    global.IsOnLine = true;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.systemParameter.spindlesType = SpindlesType.Saw;
                    global.PType = Seprays.Model.Enum.PalletizeType.Single_Suction;
                    break;
                case "ZM340AH":
                    global.Devices = DevicesType.ZM340AH;
                    global.systemParameter.Devices = DevicesType.ZM340AH;
                    global.IsOnLine = true;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.systemParameter.spindlesType = SpindlesType.Cutter_Saw;
                    global.PType = Seprays.Model.Enum.PalletizeType.Double_Palletize;
                    break;
                case "ZM336AH":
                    global.Devices = DevicesType.ZM336AH;
                    global.systemParameter.Devices = DevicesType.ZM336AH;
                    global.IsOnLine = true;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = false;
                    global.systemParameter.DoubleSpindle = false;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.systemParameter.spindlesType = SpindlesType.Cutter_Saw;
                    global.PType = Seprays.Model.Enum.PalletizeType.Single_Suction;
                    break;
                case "ZM336AD":
                    global.Devices = DevicesType.ZM336AD;
                    global.systemParameter.Devices = DevicesType.ZM336AD;
                    global.IsOnLine = true;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = true;
                    global.systemParameter.DoubleSpindle = true;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.cameraTwo.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraTwo.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.systemParameter.spindlesType = SpindlesType.DoubleCutter;
                    global.PType = Seprays.Model.Enum.PalletizeType.Single_Suction;
                    break;
                case "ZM300ND":
                    global.Devices = DevicesType.ZM300ND;
                    global.systemParameter.Devices = DevicesType.ZM300ND;
                    global.IsOnLine = false;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = true;
                    global.systemParameter.DoubleSpindle = true;
                    global.systemParameter.ManualMode = true;
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.cameraTwo.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraTwo.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.systemParameter.spindlesType = SpindlesType.DoubleCutter;
                    global.PType = Seprays.Model.Enum.PalletizeType.None;
                    break;
                case "ZM330AD":
                    global.Devices = DevicesType.ZM330AD;
                    global.systemParameter.Devices = DevicesType.ZM330AD;
                    global.IsOnLine = true;
                    global.IsDoublePlat = true;
                    global.IsDoubleSpindles = true;
                    global.systemParameter.DoubleSpindle = true;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.cameraOne.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraOne.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.cameraTwo.SetReverseX(global.systemParameter.CameraReverseX, ref err);
                    global.cameraTwo.SetReverseY(global.systemParameter.CameraReverseY, ref err);
                    global.systemParameter.spindlesType = SpindlesType.DoubleCutter;
                    global.PType = Seprays.Model.Enum.PalletizeType.Double_Suction;
                    break;
                default:
                    global.Devices = DevicesType.ZM336AT;
                    global.IsOnLine = true;
                    global.IsDoublePlat = true;
                    if (!global.systemParameter.ManualMode)
                    {
                        global.systemParameter.LRConsistency = true;
                    }
                    global.systemParameter.spindlesType = SpindlesType.Cutter;
                    global.PType = Seprays.Model.Enum.PalletizeType.Single_Suction;
                    break;
            }
        }
        /// <summary>
        /// 初始化轴
        /// </summary>
        /// <returns></returns>
        public static bool InitSystemAxisNo()
        {
            if (global.systemIO == null || global.systemIO.Axis == null) return false;

            if (global.systemIO.Axis.iAxisX.Enable)
            {
                global.systemParameter.iAxisX = global.systemIO.Axis.iAxisX.Index;
            }
            else
            {
                global.systemParameter.iAxisX = -1;
            }

            if (global.systemIO.Axis.iAxisY1.Enable)
            {
                global.systemParameter.iAxisY1 = global.systemIO.Axis.iAxisY1.Index;
            }
            else
            {
                global.systemParameter.iAxisY1 = -1;
            }

            if (global.systemIO.Axis.iAxisY2.Enable)
            {
                global.systemParameter.iAxisY2 = global.systemIO.Axis.iAxisY2.Index;
            }
            else
            {
                global.systemParameter.iAxisY2 = -1;
            }

            if (global.systemIO.Axis.iAxisZ.Enable)
            {
                global.systemParameter.iAxisZ = global.systemIO.Axis.iAxisZ.Index;
            }
            else
            {
                global.systemParameter.iAxisZ = -1;
            }

            if (global.systemIO.Axis.iAxisX2.Enable)
            {
                global.systemParameter.iAxisX2 = global.systemIO.Axis.iAxisX2.Index;
            }
            else
            {
                global.systemParameter.iAxisX2 = -1;
            }

            if (global.systemIO.Axis.iAxisZ2.Enable)
            {
                global.systemParameter.iAxisZ2 = global.systemIO.Axis.iAxisZ2.Index;
            }
            else
            {
                global.systemParameter.iAxisZ2 = -1;
            }

            if (global.systemIO.Axis.iAxisR.Enable)
            {
                global.systemParameter.iAxisR = global.systemIO.Axis.iAxisR.Index;
            }
            else
            {
                global.systemParameter.iAxisR = -1;
            }

            if (global.systemIO.Axis.iAxisMX.Enable)
            {
                global.systemParameter.iAxisMX = global.systemIO.Axis.iAxisMX.Index;
            }
            else
            {
                global.systemParameter.iAxisMX = -1;
            }

            if (global.systemIO.Axis.iAxisMX2.Enable)
            {
                global.systemParameter.iAxisMX2 = global.systemIO.Axis.iAxisMX2.Index;
            }
            else
            {
                global.systemParameter.iAxisMX2 = -1;
            }
            if (global.systemIO.Axis.iAxisMY.Enable)
            {
                global.systemParameter.iAxisMY = global.systemIO.Axis.iAxisMY.Index;
            }
            else
            {
                global.systemParameter.iAxisMY = -1;
            }

            if (global.systemIO.Axis.iAxisMZ.Enable)
            {
                global.systemParameter.iAxisMZ = global.systemIO.Axis.iAxisMZ.Index;
            }
            else
            {
                global.systemParameter.iAxisMZ = -1;
            }

            if (global.systemIO.Axis.iAxisMZ2.Enable)
            {
                global.systemParameter.iAxisMZ2 = global.systemIO.Axis.iAxisMZ2.Index;
            }
            else
            {
                global.systemParameter.iAxisMZ2 = -1;
            }
            if (global.systemIO.Axis.iAxisMR.Enable)
            {
                global.systemParameter.iAxisMR = global.systemIO.Axis.iAxisMR.Index;
            }
            else
            {
                global.systemParameter.iAxisMR = -1;
            }

            if (global.systemIO.Axis.iAxisCJ.Enable)
            {
                global.systemParameter.iAxisCJ = global.systemIO.Axis.iAxisCJ.Index;
            }
            else
            {
                global.systemParameter.iAxisCJ = -1;
            }

            if (global.systemIO.Axis.iAxisIX.Enable)
            {
                global.systemParameter.iAxisIX = global.systemIO.Axis.iAxisIX.Index;
            }
            else
            {
                global.systemParameter.iAxisIX = -1;
            }
            if (global.systemIO.Axis.iAxisIX2.Enable)
            {
                global.systemParameter.iAxisIX2 = global.systemIO.Axis.iAxisIX2.Index;
            }
            else
            {
                global.systemParameter.iAxisIX2 = -1;
            }
            if (global.systemIO.Axis.iAxisIY.Enable)
            {
                global.systemParameter.iAxisIY = global.systemIO.Axis.iAxisIY.Index;
            }
            else
            {
                global.systemParameter.iAxisIY = -1;
            }

            if (global.systemIO.Axis.iAxisOX.Enable)
            {
                global.systemParameter.iAxisOX = global.systemIO.Axis.iAxisOX.Index;
            }
            else
            {
                global.systemParameter.iAxisOX = -1;
            }

            if (global.systemIO.Axis.iAxisOY.Enable)
            {
                global.systemParameter.iAxisOY = global.systemIO.Axis.iAxisOY.Index;
            }
            else
            {
                global.systemParameter.iAxisOY = -1;
            }

            if (global.systemIO.Axis.iAxisNG.Enable)
            {
                global.systemParameter.iAxisNG = global.systemIO.Axis.iAxisNG.Index;
            }
            else
            {
                global.systemParameter.iAxisNG = -1;
            }

            if (global.systemIO.Axis.iAxisWX.Enable)
            {
                global.systemParameter.iAxisWX = global.systemIO.Axis.iAxisWX.Index;
            }
            else
            {
                global.systemParameter.iAxisWX = -1;
            }
            if (global.systemIO.Axis.iAxisRF.Enable)
            {
                global.systemParameter.iAxisRF = global.systemIO.Axis.iAxisRF.Index;
            }
            else
            {
                global.systemParameter.iAxisRF = -1;
            }
            if (global.systemIO.Axis.iAxisS.Enable)
            {
                global.systemParameter.iAxisS = global.systemIO.Axis.iAxisS.Index;
            }
            else
            {
                global.systemParameter.iAxisS = -1;
            }
            if (global.systemIO.Axis.iAxisOP.Enable)
            {
                global.systemParameter.iAxisOP = global.systemIO.Axis.iAxisOP.Index;
            }
            else
            {
                global.systemParameter.iAxisOP = -1;
            }
            return true;
        }

        /// <summary>
        /// 初始化运动控制卡轴参数
        /// </summary>
        /// <param name="axisNo"></param>
        /// <returns></returns>
        public static AxisParameter InitializationController(int axisNo)
        {
            AxisParameter axisItem;

            if (axisNo == global.systemParameter.iAxisX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisX;
                axisItem.name = global.systemIO.Axis.iAxisX.Name; //global.systemParameter.iAxisX.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisX.Type;
                axisItem.units = global.systemParameter.Units_X;
                axisItem.lsSpeed = global.systemParameter.Lspeed_X;
                axisItem.speed = global.systemParameter.Speed_X;
                axisItem.acc = global.systemParameter.Accel_X;
                axisItem.dec = global.systemParameter.Decel_X;
                axisItem.creep = global.systemParameter.Decel_X;
                axisItem.sramp = global.systemParameter.Sramp_X;
                axisItem.datumIn = global.systemIO.Input.DatumInX.index;
                if (global.systemIO.Input.FwdInX.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInX.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInX.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInX.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_X;
                axisItem.rsLimit = global.systemParameter.RsLimit_X;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_X;
                xhp.acc = global.systemParameter.AccelH_X;
                xhp.dec = global.systemParameter.DecelH_X;
                xhp.lsSpeed = global.systemParameter.LspeedH_X;
                xhp.speed = global.systemParameter.SpeedH_X;
                xhp.creep = global.systemParameter.CreepH_X;
                xhp.homeMode = global.systemIO.Axis.iAxisX.HomeModel;
                axisItem.home = xhp;
                //判断字典是否存在 
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisX))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisX] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisX, axisItem);
                }


                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisX2)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisX2;
                axisItem.name = global.systemIO.Axis.iAxisX2.Name;// global.systemParameter.iAxisX2.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisX2.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisX2.Type;
                axisItem.units = global.systemParameter.Units_X2;
                axisItem.lsSpeed = global.systemParameter.Lspeed_X2;
                axisItem.speed = global.systemParameter.Speed_X2;
                axisItem.acc = global.systemParameter.Accel_X2;
                axisItem.dec = global.systemParameter.Decel_X2;
                axisItem.creep = global.systemParameter.Decel_X2;
                axisItem.sramp = global.systemParameter.Sramp_X2;
                axisItem.datumIn = global.systemIO.Input.DatumInX2.index;
                if (global.systemIO.Input.FwdInX2.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInX2.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInX2.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInX2.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_X2;
                axisItem.rsLimit = global.systemParameter.RsLimit_X2;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_X2;
                xhp.acc = global.systemParameter.AccelH_X2;
                xhp.dec = global.systemParameter.DecelH_X2;
                xhp.lsSpeed = global.systemParameter.LspeedH_X2;
                xhp.speed = global.systemParameter.SpeedH_X2;
                xhp.creep = global.systemParameter.CreepH_X2;
                xhp.homeMode = global.systemIO.Axis.iAxisX2.HomeModel;
                axisItem.home = xhp;
                //判断字典是否存在 
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisX2))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisX2] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisX2, axisItem);
                }


                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisY1)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisY1;
                axisItem.name = global.systemIO.Axis.iAxisY1.Name; //global.systemParameter.iAxisY1.ToString();
                //axisItem.pulseMode = SystemCofigXml.axispulseMode4;
                //axisItem.axisType = SystemCofigXml.axisType4;
                axisItem.pulseMode = global.systemIO.Axis.iAxisY1.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisY1.Type;
                axisItem.units = global.systemParameter.Units_Y1;
                axisItem.lsSpeed = global.systemParameter.Lspeed_Y1;
                axisItem.speed = global.systemParameter.Speed_Y1;
                axisItem.acc = global.systemParameter.Accel_Y1;
                axisItem.dec = global.systemParameter.Decel_Y1;
                axisItem.creep = global.systemParameter.Decel_Y1;
                axisItem.sramp = global.systemParameter.Sramp_Y1;
                axisItem.datumIn = global.systemIO.Input.DatumInY1.index;

                if (global.systemIO.Input.FwdInY1.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInY1.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInY1.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInY1.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_Y1;
                axisItem.rsLimit = global.systemParameter.RsLimit_Y1;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_Y1;
                xhp.acc = global.systemParameter.AccelH_Y1;
                xhp.dec = global.systemParameter.DecelH_Y1;
                xhp.lsSpeed = global.systemParameter.LspeedH_Y1;
                xhp.speed = global.systemParameter.SpeedH_Y1;
                xhp.creep = global.systemParameter.CreepH_Y1;
                xhp.homeMode = global.systemIO.Axis.iAxisY1.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisY1))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisY1] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisY1, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisY2)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisY2;
                axisItem.name = global.systemIO.Axis.iAxisY2.Name;//global.systemParameter.iAxisY2.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisY2.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisY2.Type;
                axisItem.units = global.systemParameter.Units_Y2;
                axisItem.lsSpeed = global.systemParameter.Lspeed_Y2;
                axisItem.speed = global.systemParameter.Speed_Y2;
                axisItem.acc = global.systemParameter.Accel_Y2;
                axisItem.dec = global.systemParameter.Decel_Y2;
                axisItem.creep = global.systemParameter.Decel_Y2;
                axisItem.sramp = global.systemParameter.Sramp_Y2;
                axisItem.datumIn = global.systemIO.Input.DatumInY2.index;
                if (global.systemIO.Input.FwdInY2.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInY2.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInY2.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInY2.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_Y2;
                axisItem.rsLimit = global.systemParameter.RsLimit_Y2;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_Y2;
                xhp.acc = global.systemParameter.AccelH_Y2;
                xhp.dec = global.systemParameter.DecelH_Y2;
                xhp.lsSpeed = global.systemParameter.LspeedH_Y2;
                xhp.speed = global.systemParameter.SpeedH_Y2;
                xhp.creep = global.systemParameter.CreepH_Y2;
                xhp.homeMode = global.systemIO.Axis.iAxisY2.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisY2))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisY2] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisY2, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisZ)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisZ;
                axisItem.name = global.systemIO.Axis.iAxisZ.Name;//global.systemParameter.iAxisZ.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisZ.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisZ.Type;
                axisItem.units = global.systemParameter.Units_Z;
                axisItem.lsSpeed = global.systemParameter.Lspeed_Z;
                axisItem.speed = global.systemParameter.Speed_Z;
                axisItem.acc = global.systemParameter.Accel_Z;
                axisItem.dec = global.systemParameter.Decel_Z;
                axisItem.creep = global.systemParameter.Decel_Z;
                axisItem.sramp = global.systemParameter.Sramp_Z;
                axisItem.datumIn = global.systemIO.Input.DatumInZ.index;

                if (global.systemIO.Input.FwdInZ.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInZ.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInZ.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInZ.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_Z;
                axisItem.rsLimit = global.systemParameter.RsLimit_Z;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_Z;
                xhp.acc = global.systemParameter.AccelH_Z;
                xhp.dec = global.systemParameter.DecelH_Z;
                xhp.lsSpeed = global.systemParameter.LspeedH_Z;
                xhp.speed = global.systemParameter.SpeedH_Z;
                xhp.creep = global.systemParameter.CreepH_Z;
                xhp.homeMode = global.systemIO.Axis.iAxisZ.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisZ))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisZ] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisZ, axisItem);
                }
                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisZ2)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisZ2;
                axisItem.name = global.systemIO.Axis.iAxisZ2.Name;//global.systemParameter.iAxisZ2.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisZ2.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisZ2.Type;
                axisItem.units = global.systemParameter.Units_Z2;
                axisItem.lsSpeed = global.systemParameter.Lspeed_Z2;
                axisItem.speed = global.systemParameter.Speed_Z2;
                axisItem.acc = global.systemParameter.Accel_Z2;
                axisItem.dec = global.systemParameter.Decel_Z2;
                axisItem.creep = global.systemParameter.Decel_Z2;
                axisItem.sramp = global.systemParameter.Sramp_Z2;
                axisItem.datumIn = global.systemIO.Input.DatumInZ2.index;
                if (global.systemIO.Input.FwdInZ2.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInZ2.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInZ2.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInZ2.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_Z2;
                axisItem.rsLimit = global.systemParameter.RsLimit_Z2;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_Z2;
                xhp.acc = global.systemParameter.AccelH_Z2;
                xhp.dec = global.systemParameter.DecelH_Z2;
                xhp.lsSpeed = global.systemParameter.LspeedH_Z2;
                xhp.speed = global.systemParameter.SpeedH_Z2;
                xhp.creep = global.systemParameter.CreepH_Z2;
                xhp.homeMode = global.systemIO.Axis.iAxisZ2.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisZ2))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisZ2] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisZ2, axisItem);
                }
                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisR)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisR;
                axisItem.name = global.systemIO.Axis.iAxisR.Name; //global.systemParameter.iAxisR.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisR.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisR.Type;
                axisItem.units = global.systemParameter.Units_R;
                axisItem.lsSpeed = global.systemParameter.Lspeed_R;
                axisItem.speed = global.systemParameter.Speed_R;
                axisItem.acc = global.systemParameter.Accel_R;
                axisItem.dec = global.systemParameter.Decel_R;
                axisItem.creep = global.systemParameter.Decel_R;
                axisItem.sramp = global.systemParameter.Sramp_R;
                axisItem.datumIn = global.systemIO.Input.DatumInR.index;
                axisItem.fwdIn = global.systemIO.Input.FwdInR.index;
                axisItem.revIn = global.systemIO.Input.RevInR.index;
                axisItem.fsLimit = global.systemParameter.FsLimit_R;
                axisItem.rsLimit = global.systemParameter.RsLimit_R;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_R;
                xhp.acc = global.systemParameter.AccelH_R;
                xhp.dec = global.systemParameter.DecelH_R;
                xhp.lsSpeed = global.systemParameter.LspeedH_R;
                xhp.speed = global.systemParameter.SpeedH_R;
                xhp.creep = global.systemParameter.CreepH_R;
                xhp.homeMode = global.systemIO.Axis.iAxisR.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisR))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisR] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisR, axisItem);
                }
                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisS)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisS;
                axisItem.name = global.systemIO.Axis.iAxisS.Name; //global.systemParameter.iAxisR.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisS.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisS.Type;
                axisItem.units = global.systemParameter.Units_S;
                axisItem.lsSpeed = global.systemParameter.Lspeed_S;
                axisItem.speed = global.systemParameter.Speed_S;
                axisItem.acc = global.systemParameter.Accel_S;
                axisItem.dec = global.systemParameter.Decel_S;
                axisItem.creep = global.systemParameter.Decel_S;
                axisItem.sramp = global.systemParameter.Sramp_S;
                axisItem.datumIn = -1;
                axisItem.fwdIn = -1;
                axisItem.revIn = -1;
                axisItem.fsLimit = 200000000;
                axisItem.rsLimit = -200000000;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_S;
                xhp.acc = global.systemParameter.AccelH_S;
                xhp.dec = global.systemParameter.DecelH_S;
                xhp.lsSpeed = global.systemParameter.LspeedH_S;
                xhp.speed = global.systemParameter.SpeedH_S;
                xhp.creep = global.systemParameter.CreepH_S;
                xhp.homeMode = global.systemIO.Axis.iAxisS.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisS))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisS] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisS, axisItem);
                }
                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisMX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisMX;
                axisItem.name = global.systemIO.Axis.iAxisMX.Name;//global.systemParameter.iAxisMX.ToString();
                //axisItem.pulseMode = SystemCofigXml.axispulseMode2;
                //axisItem.axisType = SystemCofigXml.axisType2;
                axisItem.pulseMode = global.systemIO.Axis.iAxisMX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisMX.Type;
                axisItem.units = global.systemParameter.Units_MX;
                axisItem.lsSpeed = global.systemParameter.Lspeed_MX;
                axisItem.speed = global.systemParameter.Speed_MX;
                axisItem.acc = global.systemParameter.Accel_MX;
                axisItem.dec = global.systemParameter.Decel_MX;
                axisItem.creep = global.systemParameter.Decel_MX;
                axisItem.sramp = global.systemParameter.Sramp_MX;
                axisItem.datumIn = global.systemIO.Input.DatumInMX.index;
                if (global.systemIO.Input.FwdInMX.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInMX.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInMX.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInMX.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_MX;
                axisItem.rsLimit = global.systemParameter.RsLimit_MX;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_MX;
                xhp.acc = global.systemParameter.AccelH_MX;
                xhp.dec = global.systemParameter.DecelH_MX;
                xhp.lsSpeed = global.systemParameter.LspeedH_MX;
                xhp.speed = global.systemParameter.SpeedH_MX;
                xhp.creep = global.systemParameter.CreepH_MX;
                xhp.homeMode = global.systemIO.Axis.iAxisMX.HomeModel;
                axisItem.home = xhp;
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisMX))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisMX] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisMX, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisMY)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisMY;
                axisItem.name = global.systemIO.Axis.iAxisMY.Name;//global.systemParameter.iAxisMY.ToString();
                //axisItem.pulseMode = SystemCofigXml.axispulseMode2;
                //axisItem.axisType = SystemCofigXml.axisType2;
                axisItem.pulseMode = global.systemIO.Axis.iAxisMY.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisMY.Type;
                axisItem.units = global.systemParameter.Units_MY;
                axisItem.lsSpeed = global.systemParameter.Lspeed_MY;
                axisItem.speed = global.systemParameter.Speed_MY;
                axisItem.acc = global.systemParameter.Accel_MY;
                axisItem.dec = global.systemParameter.Decel_MY;
                axisItem.creep = global.systemParameter.Decel_MY;
                axisItem.sramp = global.systemParameter.Sramp_MY;
                axisItem.datumIn = global.systemIO.Input.DatumInMY.index;

                if (global.systemIO.Input.FwdInMY.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInMY.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInMY.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInMY.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_MY;
                axisItem.rsLimit = global.systemParameter.RsLimit_MY;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_MY;
                xhp.acc = global.systemParameter.AccelH_MY;
                xhp.dec = global.systemParameter.DecelH_MY;
                xhp.lsSpeed = global.systemParameter.LspeedH_MY;
                xhp.speed = global.systemParameter.SpeedH_MY;
                xhp.creep = global.systemParameter.CreepH_MY;
                xhp.homeMode = global.systemIO.Axis.iAxisMY.HomeModel;
                axisItem.home = xhp;
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisMY))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisMY] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisMY, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisMZ)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisMZ;
                axisItem.name = global.systemIO.Axis.iAxisMZ.Name; //global.systemParameter.iAxisMZ.ToString();
                //axisItem.pulseMode = SystemCofigXml.axispulseMode3;
                //axisItem.axisType = SystemCofigXml.axisType3;
                axisItem.pulseMode = global.systemIO.Axis.iAxisMZ.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisMZ.Type;
                axisItem.units = global.systemParameter.Units_MZ;
                axisItem.lsSpeed = global.systemParameter.Lspeed_MZ;
                axisItem.speed = global.systemParameter.Speed_MZ;
                axisItem.acc = global.systemParameter.Accel_MZ;
                axisItem.dec = global.systemParameter.Decel_MZ;
                axisItem.creep = global.systemParameter.Decel_MZ;
                axisItem.sramp = global.systemParameter.Sramp_MZ;
                axisItem.datumIn = global.systemIO.Input.DatumInMZ.index;

                if (global.systemIO.Input.FwdInMZ.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInMZ.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInMZ.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInMZ.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_MZ;
                axisItem.rsLimit = global.systemParameter.RsLimit_MZ;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_MZ;
                xhp.acc = global.systemParameter.AccelH_MZ;
                xhp.dec = global.systemParameter.DecelH_MZ;
                xhp.lsSpeed = global.systemParameter.LspeedH_MZ;
                xhp.speed = global.systemParameter.SpeedH_MZ;
                xhp.creep = global.systemParameter.CreepH_MZ;
                xhp.homeMode = global.systemIO.Axis.iAxisMZ.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisMZ))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisMZ] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisMZ, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisMR)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisMR;
                axisItem.name = global.systemIO.Axis.iAxisMR.Name; //global.systemParameter.iAxisMR.ToString();
                //axisItem.pulseMode = 0;
                //axisItem.axisType = SystemCofigXml.axisType2;
                axisItem.pulseMode = global.systemIO.Axis.iAxisMR.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisMR.Type;
                axisItem.units = global.systemParameter.Units_MR;
                axisItem.lsSpeed = global.systemParameter.Lspeed_MR;
                axisItem.speed = global.systemParameter.Speed_MR;
                axisItem.acc = global.systemParameter.Accel_MR;
                axisItem.dec = global.systemParameter.Decel_MR;
                axisItem.creep = global.systemParameter.Decel_MR;
                axisItem.sramp = global.systemParameter.Sramp_MR;
                axisItem.datumIn = global.systemIO.Input.DatumInMR.index;

                axisItem.fwdIn = -1;
                axisItem.revIn = -1;
                axisItem.fsLimit = global.systemParameter.FsLimit_MR;
                axisItem.rsLimit = global.systemParameter.RsLimit_MR;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_MR;
                xhp.acc = global.systemParameter.AccelH_MR;
                xhp.dec = global.systemParameter.DecelH_MR;
                xhp.lsSpeed = global.systemParameter.LspeedH_MR;
                xhp.speed = global.systemParameter.SpeedH_MR;
                xhp.creep = global.systemParameter.CreepH_MR;
                xhp.homeMode = global.systemIO.Axis.iAxisMR.HomeModel;
                axisItem.home = xhp;
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisMR))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisMR] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisMR, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisMX2)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisMX2;
                axisItem.name = global.systemIO.Axis.iAxisMX2.Name;//global.systemParameter.iAxisMX.ToString();
                //axisItem.pulseMode = SystemCofigXml.axispulseMode2;
                //axisItem.axisType = SystemCofigXml.axisType2;
                axisItem.pulseMode = global.systemIO.Axis.iAxisMX2.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisMX2.Type;
                axisItem.units = global.systemParameter.Units_MX2;
                axisItem.lsSpeed = global.systemParameter.Lspeed_MX2;
                axisItem.speed = global.systemParameter.Speed_MX2;
                axisItem.acc = global.systemParameter.Accel_MX2;
                axisItem.dec = global.systemParameter.Decel_MX2;
                axisItem.creep = global.systemParameter.Decel_MX2;
                axisItem.sramp = global.systemParameter.Sramp_MX2;
                axisItem.datumIn = global.systemIO.Input.DatumInMX2.index;
                if (global.systemIO.Input.FwdInMX2.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInMX2.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInMX2.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInMX2.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_MX2;
                axisItem.rsLimit = global.systemParameter.RsLimit_MX2;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_MX2;
                xhp.acc = global.systemParameter.AccelH_MX2;
                xhp.dec = global.systemParameter.DecelH_MX2;
                xhp.lsSpeed = global.systemParameter.LspeedH_MX2;
                xhp.speed = global.systemParameter.SpeedH_MX2;
                xhp.creep = global.systemParameter.CreepH_MX2;
                xhp.homeMode = global.systemIO.Axis.iAxisMX2.HomeModel;
                axisItem.home = xhp;
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisMX2))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisMX2] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisMX2, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisMZ2)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisMZ2;
                axisItem.name = global.systemIO.Axis.iAxisMZ2.Name; //global.systemParameter.iAxisMZ.ToString();
                //axisItem.pulseMode = SystemCofigXml.axispulseMode3;
                //axisItem.axisType = SystemCofigXml.axisType3;
                axisItem.pulseMode = global.systemIO.Axis.iAxisMZ2.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisMZ2.Type;
                axisItem.units = global.systemParameter.Units_MZ2;
                axisItem.lsSpeed = global.systemParameter.Lspeed_MZ2;
                axisItem.speed = global.systemParameter.Speed_MZ2;
                axisItem.acc = global.systemParameter.Accel_MZ2;
                axisItem.dec = global.systemParameter.Decel_MZ2;
                axisItem.creep = global.systemParameter.Decel_MZ2;
                axisItem.sramp = global.systemParameter.Sramp_MZ2;
                axisItem.datumIn = global.systemIO.Input.DatumInMZ2.index;

                if (global.systemIO.Input.FwdInMZ2.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInMZ2.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInMZ2.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInMZ2.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_MZ2;
                axisItem.rsLimit = global.systemParameter.RsLimit_MZ2;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_MZ2;
                xhp.acc = global.systemParameter.AccelH_MZ2;
                xhp.dec = global.systemParameter.DecelH_MZ2;
                xhp.lsSpeed = global.systemParameter.LspeedH_MZ2;
                xhp.speed = global.systemParameter.SpeedH_MZ2;
                xhp.creep = global.systemParameter.CreepH_MZ2;
                xhp.homeMode = global.systemIO.Axis.iAxisMZ2.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisMZ2))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisMZ2] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisMZ2, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisCJ)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisCJ;
                axisItem.name = global.systemIO.Axis.iAxisCJ.Name; //global.systemParameter.iAxisCJ.ToString();
                //axisItem.pulseMode = 0;
                //axisItem.axisType = SystemCofigXml.axisType2;
                axisItem.pulseMode = global.systemIO.Axis.iAxisCJ.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisCJ.Type;
                axisItem.units = global.systemParameter.Units_CJ;
                axisItem.lsSpeed = global.systemParameter.Lspeed_WCJ;
                axisItem.speed = global.systemParameter.Speed_CJ;
                axisItem.acc = global.systemParameter.Accel_CJ;
                axisItem.dec = global.systemParameter.Decel_CJ;
                axisItem.creep = global.systemParameter.Decel_CJ;
                axisItem.sramp = global.systemParameter.Sramp_CJ;
                axisItem.datumIn = global.systemIO.Input.DatumInCJ.index;

                axisItem.fwdIn = -1;
                axisItem.revIn = -1;
                axisItem.fsLimit = global.systemParameter.FsLimit_CJ;
                axisItem.rsLimit = global.systemParameter.RsLimit_CJ;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_CJ;
                xhp.acc = global.systemParameter.AccelH_CJ;
                xhp.dec = global.systemParameter.DecelH_CJ;
                xhp.lsSpeed = global.systemParameter.LspeedH_CJ;
                xhp.speed = global.systemParameter.SpeedH_CJ;
                xhp.creep = global.systemParameter.CreepH_CJ;
                xhp.homeMode = global.systemIO.Axis.iAxisCJ.HomeModel;
                axisItem.home = xhp;
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisCJ))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisCJ] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisCJ, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisIX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisIX;
                axisItem.name = global.systemParameter.iAxisIX.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisIX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisIX.Type;
                axisItem.units = global.systemParameter.Units_IX;
                axisItem.lsSpeed = global.systemParameter.Lspeed_IX;
                axisItem.speed = global.systemParameter.Speed_IX;
                axisItem.acc = global.systemParameter.Accel_IX;
                axisItem.dec = global.systemParameter.Decel_IX;
                axisItem.creep = global.systemParameter.Decel_IX;
                axisItem.sramp = global.systemParameter.Sramp_IX;
                axisItem.datumIn = global.systemIO.Input.DatumInIX.index;
                if (global.systemIO.Input.FwdInIX.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInIX.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInIX.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInIX.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }


                axisItem.fsLimit = global.systemParameter.FsLimit_IX;
                axisItem.rsLimit = global.systemParameter.RsLimit_IX;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_IX;
                xhp.acc = global.systemParameter.AccelH_IX;
                xhp.dec = global.systemParameter.DecelH_IX;
                xhp.lsSpeed = global.systemParameter.LspeedH_IX;
                xhp.speed = global.systemParameter.SpeedH_IX;
                xhp.creep = global.systemParameter.CreepH_IX;
                xhp.homeMode = global.systemIO.Axis.iAxisIX.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisIX))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisIX] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisIX, axisItem);
                }
                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisIX2)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisIX2;
                axisItem.name = global.systemParameter.iAxisIX2.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisIX2.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisIX2.Type;
                axisItem.units = global.systemParameter.Units_IX2;
                axisItem.lsSpeed = global.systemParameter.Lspeed_IX2;
                axisItem.speed = global.systemParameter.Speed_IX2;
                axisItem.acc = global.systemParameter.Accel_IX2;
                axisItem.dec = global.systemParameter.Decel_IX2;
                axisItem.creep = global.systemParameter.Decel_IX2;
                axisItem.sramp = global.systemParameter.Sramp_IX2;
                axisItem.datumIn = global.systemIO.Input.DatumInIX2.index;
                if (global.systemIO.Input.FwdInIX2.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInIX2.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInIX2.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInIX2.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_IX2;
                axisItem.rsLimit = global.systemParameter.RsLimit_IX2;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_IX2;
                xhp.acc = global.systemParameter.AccelH_IX2;
                xhp.dec = global.systemParameter.DecelH_IX2;
                xhp.lsSpeed = global.systemParameter.LspeedH_IX2;
                xhp.speed = global.systemParameter.SpeedH_IX2;
                xhp.creep = global.systemParameter.CreepH_IX2;
                xhp.homeMode = global.systemIO.Axis.iAxisIX2.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisIX2))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisIX2] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisIX2, axisItem);
                }
                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisOX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisOX;
                axisItem.name = global.systemParameter.iAxisOX.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisOX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisOX.Type;
                axisItem.units = global.systemParameter.Units_OX;
                axisItem.lsSpeed = global.systemParameter.Lspeed_OX;
                axisItem.speed = global.systemParameter.Speed_OX;
                axisItem.acc = global.systemParameter.Accel_OX;
                axisItem.dec = global.systemParameter.Decel_OX;
                axisItem.creep = global.systemParameter.Decel_OX;
                axisItem.sramp = global.systemParameter.Sramp_OX;
                axisItem.datumIn = global.systemIO.Input.DatumInOX.index;
                if (global.systemIO.Input.FwdInOX.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInOX.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInOX.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInOX.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_OX;
                axisItem.rsLimit = global.systemParameter.RsLimit_OX;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_OX;
                xhp.acc = global.systemParameter.AccelH_OX;
                xhp.dec = global.systemParameter.DecelH_OX;
                xhp.lsSpeed = global.systemParameter.LspeedH_OX;
                xhp.speed = global.systemParameter.SpeedH_OX;
                xhp.creep = global.systemParameter.CreepH_OX;
                xhp.homeMode = global.systemIO.Axis.iAxisOX.HomeModel;
                axisItem.home = xhp;
                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisOX))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisOX] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisOX, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisIY)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisIY;
                axisItem.name = global.systemParameter.iAxisIY.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisIY.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisIY.Type;
                axisItem.units = global.systemParameter.Units_IY;
                axisItem.lsSpeed = global.systemParameter.Lspeed_IY;
                axisItem.speed = global.systemParameter.Speed_IY;
                axisItem.acc = global.systemParameter.Accel_IY;
                axisItem.dec = global.systemParameter.Decel_IY;
                axisItem.creep = global.systemParameter.Decel_IY;
                axisItem.sramp = global.systemParameter.Sramp_IY;
                axisItem.datumIn = global.systemIO.Input.DatumInIY.index;

                if (global.systemIO.Input.FwdInIY.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInIY.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInIY.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInIY.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_IY;
                axisItem.rsLimit = global.systemParameter.RsLimit_IY;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_IY;
                xhp.acc = global.systemParameter.AccelH_IY;
                xhp.dec = global.systemParameter.DecelH_IY;
                xhp.lsSpeed = global.systemParameter.LspeedH_IY;
                xhp.speed = global.systemParameter.SpeedH_IY;
                xhp.creep = global.systemParameter.CreepH_IY;
                xhp.homeMode = global.systemIO.Axis.iAxisIY.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisIY))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisIY] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisIY, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisOY)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisOY;
                axisItem.name = global.systemParameter.iAxisOY.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisOY.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisOY.Type;
                axisItem.units = global.systemParameter.Units_OY;
                axisItem.lsSpeed = global.systemParameter.Lspeed_OY;
                axisItem.speed = global.systemParameter.Speed_OY;
                axisItem.acc = global.systemParameter.Accel_OY;
                axisItem.dec = global.systemParameter.Decel_OY;
                axisItem.creep = global.systemParameter.Decel_OY;
                axisItem.sramp = global.systemParameter.Sramp_OY;
                axisItem.datumIn = global.systemIO.Input.DatumInOY.index;
                if (global.systemIO.Input.FwdInOY.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInOY.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInOY.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInOY.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }

                axisItem.fsLimit = global.systemParameter.FsLimit_OY;
                axisItem.rsLimit = global.systemParameter.RsLimit_OY;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_OY;
                xhp.acc = global.systemParameter.AccelH_OY;
                xhp.dec = global.systemParameter.DecelH_OY;
                xhp.lsSpeed = global.systemParameter.LspeedH_OY;
                xhp.speed = global.systemParameter.SpeedH_OY;
                xhp.creep = global.systemParameter.CreepH_OY;
                xhp.homeMode = global.systemIO.Axis.iAxisOY.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisOY))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisOY] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisOY, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisWX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisWX;
                axisItem.name = global.systemParameter.iAxisWX.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisWX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisWX.Type;
                axisItem.units = global.systemParameter.Units_WX;
                axisItem.lsSpeed = global.systemParameter.Lspeed_WX;
                axisItem.speed = global.systemParameter.Speed_WX;
                axisItem.acc = global.systemParameter.Accel_WX;
                axisItem.dec = global.systemParameter.Decel_WX;
                axisItem.creep = global.systemParameter.Decel_WX;
                axisItem.sramp = global.systemParameter.Sramp_WX;
                axisItem.datumIn = global.systemIO.Input.DatumInWX.index;
                if (global.systemIO.Input.FwdInWX.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInWX.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInWX.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInWX.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_WX;
                axisItem.rsLimit = global.systemParameter.RsLimit_WX;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_WX;
                xhp.acc = global.systemParameter.AccelH_WX;
                xhp.dec = global.systemParameter.DecelH_WX;
                xhp.lsSpeed = global.systemParameter.LspeedH_WX;
                xhp.speed = global.systemParameter.SpeedH_WX;
                xhp.creep = global.systemParameter.CreepH_WX;
                xhp.homeMode = global.systemIO.Axis.iAxisWX.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisWX))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisWX] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisWX, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisRF)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisRF;
                axisItem.name = global.systemParameter.iAxisRF.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisRF.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisRF.Type;
                axisItem.units = global.systemParameter.Units_RF;
                axisItem.lsSpeed = global.systemParameter.Lspeed_RF;
                axisItem.speed = global.systemParameter.Speed_RF;
                axisItem.acc = global.systemParameter.Accel_RF;
                axisItem.dec = global.systemParameter.Decel_RF;
                axisItem.creep = global.systemParameter.Decel_RF;
                axisItem.sramp = global.systemParameter.Sramp_RF;
                axisItem.datumIn = global.systemIO.Input.DatumInRF.index;
                if (global.systemIO.Input.FwdInRF.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInRF.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInRF.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInRF.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_RF;
                axisItem.rsLimit = global.systemParameter.RsLimit_RF;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_RF;
                xhp.acc = global.systemParameter.AccelH_RF;
                xhp.dec = global.systemParameter.DecelH_RF;
                xhp.lsSpeed = global.systemParameter.LspeedH_RF;
                xhp.speed = global.systemParameter.SpeedH_RF;
                xhp.creep = global.systemParameter.CreepH_RF;
                xhp.homeMode = global.systemIO.Axis.iAxisRF.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisRF))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisRF] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisRF, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisOP)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisOP;
                axisItem.name = global.systemParameter.iAxisOP.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisOP.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisOP.Type;
                axisItem.units = global.systemParameter.Units_OP;
                axisItem.lsSpeed = global.systemParameter.Lspeed_OP;
                axisItem.speed = global.systemParameter.Speed_OP;
                axisItem.acc = global.systemParameter.Accel_OP;
                axisItem.dec = global.systemParameter.Decel_OP;
                axisItem.creep = global.systemParameter.Decel_OP;
                axisItem.sramp = global.systemParameter.Sramp_OP;
                axisItem.datumIn = global.systemIO.Input.DatumInOP.index;
                if (global.systemIO.Input.FwdInOP.enable)
                {
                    axisItem.fwdIn = global.systemIO.Input.FwdInOP.index;
                }
                else
                {
                    axisItem.fwdIn = -1;
                }
                if (global.systemIO.Input.RevInOP.enable)
                {
                    axisItem.revIn = global.systemIO.Input.RevInOP.index;
                }
                else
                {
                    axisItem.revIn = -1;
                }
                axisItem.fsLimit = global.systemParameter.FsLimit_OP;
                axisItem.rsLimit = global.systemParameter.RsLimit_OP;
                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_OP;
                xhp.acc = global.systemParameter.AccelH_OP;
                xhp.dec = global.systemParameter.DecelH_OP;
                xhp.lsSpeed = global.systemParameter.LspeedH_OP;
                xhp.speed = global.systemParameter.SpeedH_OP;
                xhp.creep = global.systemParameter.CreepH_OP;
                xhp.homeMode = global.systemIO.Axis.iAxisOP.HomeModel;
                axisItem.home = xhp;

                if (global.SystemAxisParamList.ContainsKey(global.systemParameter.iAxisOP))
                {
                    global.SystemAxisParamList[global.systemParameter.iAxisOP] = axisItem;
                }
                else
                {
                    global.SystemAxisParamList.Add(global.systemParameter.iAxisOP, axisItem);
                }

                return axisItem;
            }
            return new AxisParameter();
        }
        /// <summary>
        /// 初始化PLC轴参数信息
        /// </summary>
        /// <param name="axisNo"></param>
        /// <returns></returns>
        public static AxisParameter InitPLCAxis(int axisNo)
        {
            AxisParameter axisItem;

            if (axisNo == global.systemParameter.iAxisIX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisIX;
                axisItem.name = global.systemParameter.iAxisIX.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisIX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisIX.Type;
                axisItem.units = global.systemParameter.Units_IX;
                axisItem.lsSpeed = global.systemParameter.Lspeed_IX;
                axisItem.speed = global.systemParameter.Speed_IX;
                axisItem.acc = global.systemParameter.Accel_IX;
                axisItem.dec = global.systemParameter.Decel_IX;
                axisItem.creep = global.systemParameter.Decel_IX;
                axisItem.sramp = global.systemParameter.Sramp_IX;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_IX;
                xhp.acc = global.systemParameter.AccelH_IX;
                xhp.dec = global.systemParameter.DecelH_IX;
                xhp.lsSpeed = global.systemParameter.LspeedH_IX;
                xhp.speed = global.systemParameter.SpeedH_IX;
                xhp.creep = global.systemParameter.CreepH_IX;
                xhp.homeMode = global.systemIO.Axis.iAxisIX.HomeModel;
                axisItem.home = xhp;
                //判断字典是否存在 
                if (global.PLCAxisParamList.ContainsKey(global.systemParameter.iAxisIX))
                {
                    global.PLCAxisParamList[global.systemParameter.iAxisIX] = axisItem;
                }
                else
                {
                    global.PLCAxisParamList.Add(global.systemParameter.iAxisIX, axisItem);
                }


                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisOX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisOX;
                axisItem.name = global.systemParameter.iAxisOX.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisOX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisOX.Type;
                axisItem.units = global.systemParameter.Units_OX;
                axisItem.lsSpeed = global.systemParameter.Lspeed_OX;
                axisItem.speed = global.systemParameter.Speed_OX;
                axisItem.acc = global.systemParameter.Accel_OX;
                axisItem.dec = global.systemParameter.Decel_OX;
                axisItem.creep = global.systemParameter.Decel_OX;
                axisItem.sramp = global.systemParameter.Sramp_OX;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_OX;
                xhp.acc = global.systemParameter.AccelH_OX;
                xhp.dec = global.systemParameter.DecelH_OX;
                xhp.lsSpeed = global.systemParameter.LspeedH_OX;
                xhp.speed = global.systemParameter.SpeedH_OX;
                xhp.creep = global.systemParameter.CreepH_OX;
                xhp.homeMode = global.systemIO.Axis.iAxisOX.HomeModel;
                axisItem.home = xhp;
                if (global.PLCAxisParamList.ContainsKey(global.systemParameter.iAxisOX))
                {
                    global.PLCAxisParamList[global.systemParameter.iAxisOX] = axisItem;
                }
                else
                {
                    global.PLCAxisParamList.Add(global.systemParameter.iAxisOX, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisIY)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisIY;
                axisItem.name = global.systemParameter.iAxisIY.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisIY.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisIY.Type;
                axisItem.units = global.systemParameter.Units_IY;
                axisItem.lsSpeed = global.systemParameter.Lspeed_IY;
                axisItem.speed = global.systemParameter.Speed_IY;
                axisItem.acc = global.systemParameter.Accel_IY;
                axisItem.dec = global.systemParameter.Decel_IY;
                axisItem.creep = global.systemParameter.Decel_IY;
                axisItem.sramp = global.systemParameter.Sramp_IY;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_IY;
                xhp.acc = global.systemParameter.AccelH_IY;
                xhp.dec = global.systemParameter.DecelH_IY;
                xhp.lsSpeed = global.systemParameter.LspeedH_IY;
                xhp.speed = global.systemParameter.SpeedH_IY;
                xhp.creep = global.systemParameter.CreepH_IY;
                xhp.homeMode = global.systemIO.Axis.iAxisIY.HomeModel;
                axisItem.home = xhp;

                if (global.PLCAxisParamList.ContainsKey(global.systemParameter.iAxisIY))
                {
                    global.PLCAxisParamList[global.systemParameter.iAxisIY] = axisItem;
                }
                else
                {
                    global.PLCAxisParamList.Add(global.systemParameter.iAxisIY, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisOY)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisOY;
                axisItem.name = global.systemParameter.iAxisOY.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisOY.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisOY.Type;
                axisItem.units = global.systemParameter.Units_OY;
                axisItem.lsSpeed = global.systemParameter.Lspeed_OY;
                axisItem.speed = global.systemParameter.Speed_OY;
                axisItem.acc = global.systemParameter.Accel_OY;
                axisItem.dec = global.systemParameter.Decel_OY;
                axisItem.creep = global.systemParameter.Decel_OY;
                axisItem.sramp = global.systemParameter.Sramp_OY;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_OY;
                xhp.acc = global.systemParameter.AccelH_OY;
                xhp.dec = global.systemParameter.DecelH_OY;
                xhp.lsSpeed = global.systemParameter.LspeedH_OY;
                xhp.speed = global.systemParameter.SpeedH_OY;
                xhp.creep = global.systemParameter.CreepH_OY;
                xhp.homeMode = global.systemIO.Axis.iAxisOY.HomeModel;
                axisItem.home = xhp;

                if (global.PLCAxisParamList.ContainsKey(global.systemParameter.iAxisOY))
                {
                    global.PLCAxisParamList[global.systemParameter.iAxisOY] = axisItem;
                }
                else
                {
                    global.PLCAxisParamList.Add(global.systemParameter.iAxisOY, axisItem);
                }

                return axisItem;
            }
            else if (axisNo == global.systemParameter.iAxisWX)
            {
                axisItem = new AxisParameter();
                axisItem.index = global.systemParameter.iAxisWX;
                axisItem.name = global.systemParameter.iAxisWX.ToString();
                axisItem.pulseMode = global.systemIO.Axis.iAxisWX.PulseMode;
                axisItem.axisType = global.systemIO.Axis.iAxisWX.Type;
                axisItem.units = global.systemParameter.Units_WX;
                axisItem.lsSpeed = global.systemParameter.Lspeed_WX;
                axisItem.speed = global.systemParameter.Speed_WX;
                axisItem.acc = global.systemParameter.Accel_WX;
                axisItem.dec = global.systemParameter.Decel_WX;
                axisItem.creep = global.systemParameter.Decel_WX;
                axisItem.sramp = global.systemParameter.Sramp_WX;

                HomeParameter xhp = new HomeParameter();
                xhp.units = global.systemParameter.UnitsH_WX;
                xhp.acc = global.systemParameter.AccelH_WX;
                xhp.dec = global.systemParameter.DecelH_WX;
                xhp.lsSpeed = global.systemParameter.LspeedH_WX;
                xhp.speed = global.systemParameter.SpeedH_WX;
                xhp.creep = global.systemParameter.CreepH_WX;
                xhp.homeMode = global.systemIO.Axis.iAxisWX.HomeModel;
                axisItem.home = xhp;

                if (global.PLCAxisParamList.ContainsKey(global.systemParameter.iAxisWX))
                {
                    global.PLCAxisParamList[global.systemParameter.iAxisWX] = axisItem;
                }
                else
                {
                    global.PLCAxisParamList.Add(global.systemParameter.iAxisWX, axisItem);
                }

                return axisItem;
            }
            return new AxisParameter();
        }

        /// <summary>
        /// 检查总线轴使能
        /// </summary>
        public static bool CheckAxisEnable(ref int err)
        {
            err = 0;
            int rpt = 0;
            bool enable = false;
            bool ret = true;
        START:
            if (rpt != 0)
            {
                Thread.Sleep(1000);
            }
            foreach (int key in global.SystemAxisParamList.Keys)
            {
                ret = global.motion.GetAxisEnable(key, ref enable, ref err);
                if (!ret)
                {
                    MyLog.ErrLog(" ERR:" + err);
                    return false;
                }
                if (!enable)
                {
                    rpt++;
                    if (rpt > 31)
                    {
                        MyLog.ErrLog(" ERR:" + "监控控制卡轴使能超时");
                        return false;
                    }
                    else
                    {
                        goto START;
                    }
                }
            }
            return true;
        }

        #endregion
        public static string GetErrDescription(int err)
        {
            return Lang.Error(err);
        }


        public static void ShowMessageBox(int err)
        {
            ZMSYSTEM.Localization.LocalizedMessageBox.Show(GetErrDescription(err), Lang.T("错误"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
        }
        public static void ShowMessageBox(string msg)
        {
            ZMSYSTEM.Localization.LocalizedMessageBox.Show(msg, Lang.T("错误"), MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
        }


        public static string GetActualTypeName(IPageBase obj)
        {
            if (obj != null)
            {
                return obj.GetType().Name;
            }
            else
            {
                return "";
            }
        }


        /// <summary>
        /// 判断指定数据是否存在
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="columnName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsValueInDataTable(DataTable dt, string columnName, string value)
        {
            if (dt == null)
                return false;

            DataRow[] rows = dt.Select($"{columnName} = '{value}'");
            return rows.Length > 0;
        }

        /// <summary>
        /// 检查工作高度是否正确
        /// </summary>
        /// <param name="platName"></param>
        /// <returns></returns>
        public static bool CheckWorkHeight(int platName)
        {
            if (platName == 1)
            {
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    if (Math.Abs(global.leftParameter.WorkingHeight2 - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                }
                else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if (Math.Abs(global.leftParameter.WorkingHeight - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                    if (Math.Abs(global.leftParameter.WorkingHeight2 - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                }
                else
                {
                    if (Math.Abs(global.leftParameter.WorkingHeight - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                }
            }
            else
            {
                if (global.systemParameter.spindlesType == SpindlesType.Saw)
                {
                    if (Math.Abs(global.rightParameter.WorkingHeight2 - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                }
                else if (global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    if (Math.Abs(global.rightParameter.WorkingHeight - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                    if (Math.Abs(global.rightParameter.WorkingHeight2 - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                }
                else
                {
                    if (Math.Abs(global.rightParameter.WorkingHeight - 0.0f) < 0.01f)
                    {
                        return false;
                    }
                }
            }

            return true;
        }


        /// <summary>
        /// 检查切割笔画是否正确
        /// </summary>
        /// <param name="PlatType"></param>
        /// <returns></returns>
        public static bool CheckPathDataOnlyPrompt(int PlatType)
        {
            int PlatIndex = PlatType;
            if (PlatIndex == 1)
            {
                for (int i = 0; i < global.leftParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.leftParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            break;
                        case 1:
                        case 31:
                        case 61:
                        case 32:
                        case 62:
                        case 63:
                            try
                            {
                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 31)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 32)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                }
                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 61)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 62)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                }

                                if (Convert.ToInt32((global.leftParameter.dt.Rows[i][11])) == 62)
                                {
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i][0])) == global.leftParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.leftParameter.dt.Rows[i + 1][11])) != 63)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                }

                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 2:
                            try
                            {
                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 4:
                        case 5:
                            try
                            {
                                if (string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][6].ToString())
                                    || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.leftParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.leftParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                    }
                }

            }
            else if (PlatIndex == 2)
            {
                for (int i = 0; i < global.rightParameter.dt.Rows.Count; i++)
                {
                    switch (Convert.ToInt32(global.rightParameter.dt.Rows[i][11].ToString()))
                    {
                        case 7:
                            break;
                        case 1:
                        case 31:

                        case 61:
                        case 32:
                        case 62:
                        case 63:
                            try
                            {
                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 31)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 32)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                }
                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 61)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 62)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                }

                                if (Convert.ToInt32((global.rightParameter.dt.Rows[i][11])) == 62)
                                {
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i][0])) == global.rightParameter.dt.Rows.Count)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                    if (Convert.ToInt32((global.rightParameter.dt.Rows[i + 1][11])) != 63)
                                    {
                                        Application.Current.Dispatcher.Invoke(new Action(() =>
                                        {
                                            WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                            ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                        }));
                                        return false;
                                    }
                                }

                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 2:
                            try
                            {
                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                        case 4:
                        case 5:
                            try
                            {
                                if (string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][3].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][4].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][5].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][6].ToString())
                                    || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][7].ToString()) || string.IsNullOrEmpty(global.rightParameter.dt.Rows[i][8].ToString()))
                                {
                                    Application.Current.Dispatcher.Invoke(new Action(() =>
                                    {
                                        WriteMessage(false, ThisFile, "CheckPathDataOnlyPrompt", (int)SystemErr.Err_OPERATE_SPATH_FAIL, Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"));
                                        ZMSYSTEM.Localization.LocalizedMessageBox.Show(Lang.T("编号:") + global.rightParameter.dt.Rows[i][0].ToString() + Lang.T("请完善切削笔记录数据"), Lang.T("信息"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error, System.Windows.MessageBoxResult.OK, System.Windows.MessageBoxOptions.DefaultDesktopOnly);
                                    }));
                                    return false;
                                }
                            }
                            catch
                            { }
                            break;
                    }
                }
            }
            return true;
        }

        public static void InitPalletizeLRParam(DevicesType devices)
        {
            CoordSystem coord = new CoordSystem();
            AxisPos axis = new AxisPos();
            axis.num = global.systemParameter.iAxisMX;
            axis.pos = 0;
            axis.enable = true;
            coord.MX = axis;
            axis.num = -1;
            axis.pos = 0;
            axis.enable = false;
            coord.MY = axis;
            axis.num = global.systemParameter.iAxisMZ;
            axis.pos = 0;
            axis.enable = true;
            coord.MZ = axis;
            axis.num = -1;
            axis.pos = 0;
            axis.enable = false;
            coord.MR = axis;
            global.leftParameter.PosIn = coord;
            global.leftParameter.LeftDropPos = coord;
            global.leftParameter.LeftPlaInPos = new List<CoordSystem>();
            global.leftParameter.LeftPlaInPos.Add(coord);

            global.leftParameter.LeftPlaOutPos = new List<CoordSystem>();
            global.leftParameter.LeftPlaOutPos.Add(coord);

            global.leftParameter.LeftOutPos = new List<CoordSystem>();
            global.leftParameter.LeftOutPos.Add(coord);

            global.leftParameter.NGPos = new List<CoordSystem>();
            global.leftParameter.NGPos.Add(coord);
            if (global.rightParameter != null)
            {
                global.rightParameter.PosIn = coord;
                global.rightParameter.RightDropPos = coord;
                global.rightParameter.LeftPlaInPos = new List<CoordSystem>();
                global.rightParameter.LeftPlaInPos.Add(coord);

                global.rightParameter.LeftPlaOutPos = new List<CoordSystem>();
                global.rightParameter.LeftPlaOutPos.Add(coord);

                global.rightParameter.LeftOutPos = new List<CoordSystem>();
                global.rightParameter.LeftOutPos.Add(coord);
            }
            InitPalletize();

        }

        public static void InitPalletize()
        {
            LRParam param = new LRParam();
            if (!global.leftParameter.SafePos.MX.enable)
            {
                CoordSystem coord = new CoordSystem();
                AxisPos axis = new AxisPos();

                axis.num = global.systemParameter.iAxisMX;
                axis.pos = 0;
                axis.enable = true;
                coord.MX = axis;

                axis.num = global.systemParameter.iAxisMY;
                axis.pos = 0;
                axis.enable = axis.num == -1 ? false : true;
                coord.MY = axis;

                axis.num = global.systemParameter.iAxisMZ;
                axis.pos = 0;
                axis.enable = axis.num == -1 ? false : true;
                coord.MZ = axis;

                axis.num = global.systemParameter.iAxisMR;
                axis.pos = 0;
                axis.enable = axis.num == -1 ? false : true;
                coord.MR = axis;

                axis.num = global.systemParameter.iAxisY1;
                axis.pos = global.systemParameter.LeftCuttingPosition;
                axis.enable = false;
                coord.Y = axis;

                global.leftParameter.SafePos = coord;
                global.leftParameter.PosIn = coord;
                global.leftParameter.LeftDropPos = coord;
                global.leftParameter.StandbyPos = coord;
                global.leftParameter.SafePosMY = 10;
                global.leftParameter.LeftPlaInPos.Add(coord);
                global.leftParameter.LeftPlaOutPos.Add(coord);
                global.leftParameter.NGPos.Add(coord);
                global.leftParameter.LeftOutPos.Add(coord);

                if (global.RPlat != null)
                {
                    axis.num = global.systemParameter.iAxisY2;
                    axis.pos = global.systemParameter.LeftCuttingPosition;
                    axis.enable = false;
                    coord.Y = axis;

                    global.rightParameter.RightDropPos = coord;
                    global.rightParameter.RightPlaInPos.Add(coord);
                    global.rightParameter.RightPlaOutPos.Add(coord);
                    global.rightParameter.RightOutPos.Add(coord);
                }

            }
            param.SafePos = global.leftParameter.SafePos;
            param.SafePosMY = global.leftParameter.SafePosMY;
            param.PosIn = global.leftParameter.PosIn;
            param.LeftPlaInPos = global.leftParameter.LeftPlaInPos;
            param.LeftPlaOutPos = global.leftParameter.LeftPlaOutPos;
            param.LeftDropPos = global.leftParameter.LeftDropPos;
            param.LeftOutPos = global.leftParameter.LeftOutPos;
            param.NGPos = global.leftParameter.NGPos;
            param.StandbyPos = global.leftParameter.StandbyPos;
            if (global.RPlat != null)
            {
                param.RightPlaInPos = global.rightParameter.RightPlaInPos;
                param.RightPlaOutPos = global.rightParameter.RightPlaOutPos;
                param.RightDropPos = global.rightParameter.RightDropPos;
                param.RightOutPos = global.rightParameter.RightOutPos;
            }
            //global.palletize.Init(param, global.motion, global.plc);   
        }
        /// <summary>
        /// 使指定的窗口显示在最前面(包括最小化的情况)
        /// </summary>
        /// <param name="windowTitle">窗口的标题</param>
        public static bool BringWindowToFront(string windowTitle)
        {
            IntPtr hWnd = FindWindow(null, windowTitle);

            if (hWnd != IntPtr.Zero)
            {
                ShowWindow(hWnd, SW_RESTORE);

                SetForegroundWindow(hWnd);
                return true;
            }
            else
            {
                return false;
            }

        }

        /// <summary>
        /// 获取轴当前位置
        /// </summary>
        /// <param name="axisNo"></param>
        /// <param name="pos"></param>
        /// <returns></returns>
        public static bool GetAxisCurrentPos(int axisNo, ref float pos)
        {
            bool runState = false;
            int err = 0;
            global.motion.IsStop(axisNo, ref runState, ref err);
            if (!runState)
            {
                MessageBox.Show(Lang.T("当前轴未停止，请在轴停止后操作！"), Lang.T("提示"), MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            global.motion.GetPosition(axisNo, ref pos, ref err);
            return true;
        }

        #region 主轴管理
        /// <summary>
        /// 初始化主轴--目前逻辑比较混乱 考虑后续重组一下
        /// </summary>
        /// <returns></returns>
        public static bool InitSpindle()
        {
            try
            {
                bool ret = true;
                if (global.systemParameter.spindlesType == SpindlesType.Cutter
                    || global.systemParameter.spindlesType == SpindlesType.DoubleCutter
                    || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    //初始化主轴 -目前对应的是铣刀主轴
                    global.LeftSpindle = SpindleFactory.CreateInstance(global.systemParameter.SpindleController);
                    global.LeftSpindle.RunSpeed = global.systemParameter.SpindleSpeed;
                    global.LeftSpindle.SpeedRatio = global.systemParameter.SpeedRatio;
                    if (global.systemParameter.DoubleSpindle)
                    {
                        global.RightSpindle = SpindleFactory.CreateInstance(global.systemParameter.SpindleController);
                        global.RightSpindle.RunSpeed = global.systemParameter.SpindleSpeed2;
                        global.RightSpindle.SpeedRatio = global.systemParameter.SpeedRatio;
                    }
                    else
                    {
                        global.RightSpindle = global.LeftSpindle;
                    }
                    if (global.systemParameter.SpindleController == SpindleController.Original)
                    {
                        SpindleParameter spindleParameter = new SpindleParameter();
                        spindleParameter.motion = global.motion;
                        spindleParameter.SpindleStart = global.systemIO.Output.SpindleStart.index;
                        spindleParameter.SpindleSpeed1 = global.systemIO.Output.SpindleSpeed1.index;
                        spindleParameter.SpindleSpeed2 = global.systemIO.Output.SpindleSpeed2.index;
                        spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling.index;
                        spindleParameter.SpindleHome = global.systemIO.Output.SpindleHome.index;
                        spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm.index;
                        spindleParameter.SpindleCheck = global.systemIO.Input.SpindleCheck.index;
                        spindleParameter.SpindleClamp = global.systemIO.Output.SpindleClamp.enable ? global.systemIO.Output.SpindleClamp.index : -1;

                        ret = global.LeftSpindle.Connect(spindleParameter);
                        if (!ret) { MyLog.ErrLog(" ERR:" + "左主轴连接失败"); return false; }
                        if (global.IsDoubleSpindles)
                        {
                            //待完善双主轴逻辑
                            spindleParameter = new SpindleParameter();
                            spindleParameter.motion = global.motion;
                            spindleParameter.SpindleStart = global.systemIO.Output.SpindleStart2.index;
                            spindleParameter.SpindleSpeed1 = global.systemIO.Output.Spindle2Speed1.index;
                            spindleParameter.SpindleSpeed2 = global.systemIO.Output.Spindle2Speed2.index;
                            spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling2.index;
                            spindleParameter.SpindleHome = global.systemIO.Output.SpindleHome2.index;
                            spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm2.index;
                            spindleParameter.SpindleCheck = global.systemIO.Input.SpindleCheck2.index;
                            spindleParameter.SpindleClamp = global.systemIO.Output.SpindleClamp2.enable ? global.systemIO.Output.SpindleClamp2.index : -1;
                            ret = global.RightSpindle.Connect(spindleParameter);
                            if (!ret) { MyLog.ErrLog(" ERR:" + "右主轴连接失败"); return false; }
                        }

                    }
                    else if (global.systemParameter.SpindleController == SpindleController.Seprays)
                    {
                        SpindleParameter spindleParameter = new SpindleParameter();
                        spindleParameter.motion = global.motion;
                        spindleParameter.Com = global.systemParameter.SpindleCom;
                        spindleParameter.SpindleStart = global.systemIO.Output.SpindleStart.index;
                        spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling.index;
                        spindleParameter.SpindleHome = global.systemIO.Output.SpindleHome.index;
                        spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm.index;
                        spindleParameter.SpindleCheck = global.systemIO.Input.SpindleCheck.index;
                        spindleParameter.SpindleClamp = global.systemIO.Output.SpindleClamp.enable ? global.systemIO.Output.SpindleClamp.index : -1;
                        ret = global.LeftSpindle.Connect(spindleParameter);
                        if (!ret) { MyLog.ErrLog(" ERR:" + "左主轴连接失败"); return false; }
                        if (global.IsDoubleSpindles)
                        {
                            //待完善双主轴逻辑
                            spindleParameter = new SpindleParameter();
                            spindleParameter.motion = global.motion;
                            spindleParameter.SpindleStart = global.systemIO.Output.SpindleStart2.index;
                            spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling2.index;
                            spindleParameter.SpindleHome = global.systemIO.Output.SpindleHome2.index;
                            spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm2.index;
                            spindleParameter.SpindleCheck = global.systemIO.Input.SpindleCheck2.index;
                            spindleParameter.SpindleClamp = global.systemIO.Output.SpindleClamp2.enable ? global.systemIO.Output.SpindleClamp2.index : -1;
                            ret = global.RightSpindle.Connect(spindleParameter);
                            if (!ret) { MyLog.ErrLog(" ERR:" + "右主轴连接失败"); return false; }
                        }

                    }
                    else if (global.systemParameter.SpindleController == SpindleController.Sycotec4330)
                    {
                        SpindleParameter spindleParameter = new SpindleParameter();
                        spindleParameter.motion = global.motion;
                        spindleParameter.Com = global.systemParameter.SpindleCom;
                        spindleParameter.SpindleStart = global.systemIO.Output.SpindleStart.index;
                        spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling.index;
                        spindleParameter.SpindleHome = global.systemIO.Output.SpindleHome.index;
                        spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm.index;
                        spindleParameter.SpindleCheck = global.systemIO.Input.SpindleCheck.index;
                        spindleParameter.SpindleSpeedCheck = global.systemIO.Input.SpindleSpeedCheck1.index;
                        spindleParameter.SpindleClamp = global.systemIO.Output.SpindleClamp.enable ? global.systemIO.Output.SpindleClamp.index : -1;
                        ret = global.LeftSpindle.Connect(spindleParameter);
                        if (!ret) { MyLog.ErrLog(" ERR:" + "左主轴连接失败"); return false; }
                        if (global.IsDoubleSpindles)
                        {
                            spindleParameter = new SpindleParameter();
                            spindleParameter.motion = global.motion;
                            spindleParameter.Com = global.systemParameter.SpindleCom2;
                            spindleParameter.SpindleStart = global.systemIO.Output.SpindleStart2.index;
                            spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling2.index;
                            spindleParameter.SpindleHome = global.systemIO.Output.SpindleHome2.index;
                            spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm2.index;
                            spindleParameter.SpindleCheck = global.systemIO.Input.SpindleCheck2.index;
                            spindleParameter.SpindleSpeedCheck = global.systemIO.Input.SpindleSpeedCheck2.index;
                            spindleParameter.SpindleClamp = global.systemIO.Output.SpindleClamp2.enable ? global.systemIO.Output.SpindleClamp2.index : -1;
                            ret = global.RightSpindle.Connect(spindleParameter);
                            if (!ret) { MyLog.ErrLog(" ERR:" + "右主轴连接失败"); return false; }
                        }

                    }
                    else if (global.systemParameter.SpindleController == SpindleController.SepraysKM14)
                    {
                        SpindleParameter spindleParameter = new SpindleParameter();
                        spindleParameter.motion = global.motion;
                        spindleParameter.IP = global.systemParameter.SpindleIP;
                        spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling.index;
                        spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm.index;
                        ret = global.LeftSpindle.Connect(spindleParameter);
                        if (!ret) { MyLog.ErrLog(" ERR:" + "左主轴连接失败"); return false; }
                        if (global.IsDoubleSpindles)
                        {
                            //spindleParameter.motion = global.motion;
                            //spindleParameter.Com = global.systemParameter.SpindleCom2;
                            //spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm2.index;
                            //ret = global.RightSpindle.Connect(spindleParameter);
                            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    else
                    {
                        //其他类型待完善
                    }

                }

                if (global.systemParameter.spindlesType == SpindlesType.Saw || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                {
                    global.LeftSawSpindle = SpindleFactory.CreateInstance(global.systemParameter.SawController);
                    global.LeftSawSpindle.RunSpeed = global.systemParameter.SawSpeed;
                    global.LeftSawSpindle.SpeedRatio = global.systemParameter.SawSpeedRatio;
                    if (global.systemParameter.DoubleSaw)
                    {
                        global.RightSawSpindle = SpindleFactory.CreateInstance(global.systemParameter.SawController);
                        global.RightSawSpindle.RunSpeed = global.systemParameter.SawSpeed2;
                        global.RightSawSpindle.SpeedRatio = global.systemParameter.SawSpeedRatio;
                    }
                    else
                    {
                        global.RightSawSpindle = global.LeftSawSpindle;
                    }

                    if (global.systemParameter.SawController == SpindleController.Original)
                    {
                        SpindleParameter spindleParameter = new SpindleParameter();
                        spindleParameter.motion = global.motion;
                        spindleParameter.SpindleStart = global.systemIO.Output.SpindleStart.index;
                        spindleParameter.SpindleSpeed1 = global.systemIO.Output.SpindleSpeed1.index;
                        spindleParameter.SpindleSpeed2 = global.systemIO.Output.SpindleSpeed2.index;
                        spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling.index;
                        spindleParameter.SpindleHome = global.systemIO.Output.SpindleHome.index;
                        spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm.index;
                        spindleParameter.SpindleCheck = global.systemIO.Input.SpindleCheck.index;
                        spindleParameter.SpindleClamp = global.systemIO.Output.SpindleClamp.enable ? global.systemIO.Output.SpindleClamp.index : -1;
                        ret = global.LeftSawSpindle.Connect(spindleParameter);
                        if (!ret) { MyLog.ErrLog(" ERR:" + "左锯片主轴连接失败"); return false; }
                        if (global.systemParameter.DoubleSaw)
                        {
                            //待完善双主轴逻辑
                        }

                    }
                    else if (global.systemParameter.SawController == SpindleController.SepraysBD50)
                    {
                        SpindleParameter spindleParameter = new SpindleParameter();
                        spindleParameter.Com = global.systemParameter.SawCom;
                        spindleParameter.motion = global.motion;
                        spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling2.index;
                        spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm2.index;
                        ret = global.LeftSawSpindle.Connect(spindleParameter);
                        if (!ret) { MyLog.ErrLog(" ERR:" + "左锯片主轴连接失败"); return false; }
                        if (global.IsDoubleSpindles)
                        {
                            //待完善双主轴逻辑
                        }

                    }
                    else if (global.systemParameter.SpindleController == SpindleController.SepraysKM14)
                    {
                        SpindleParameter spindleParameter = new SpindleParameter();
                        spindleParameter.motion = global.motion;
                        spindleParameter.IP = global.systemParameter.SpindleIP;
                        spindleParameter.SpindleCooling = global.systemIO.Output.SpindleCooling.index;
                        spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm.index;
                        ret = global.LeftSawSpindle.Connect(spindleParameter);
                        if (!ret) { MyLog.ErrLog(" ERR:" + "左锯片主轴连接失败"); return false; }
                        if (global.IsDoubleSpindles)
                        {
                            //spindleParameter.motion = global.motion;
                            //spindleParameter.Com = global.systemParameter.SpindleCom2;
                            //spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm2.index;
                            //ret = global.RightSpindle.Connect(spindleParameter);
                            //if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                        }
                    }
                    //else if (global.systemParameter.SawController == SpindleController.Seprays || global.systemParameter.SpindleController == SpindleController.Seprays3030T)
                    //{
                    //    ret = global.LeftSpindle.Connect(global.systemParameter.SawCom);
                    //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //}
                    //else if (global.systemParameter.SawController == SpindleController.Servo)
                    //{
                    //    SpindleParameter spindleParameter = new SpindleParameter();
                    //    spindleParameter.motion = global.motion;
                    //    spindleParameter.Axis = global.systemParameter.iAxisS;
                    //    spindleParameter.SpindleAlarm = global.systemIO.Input.SpindleAlarm2.index;
                    //    ret = global.LeftSawSpindle.Connect(spindleParameter);
                    //    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    //    if (global.systemParameter.DoubleSaw)
                    //    {
                    //        //待完善双主轴逻辑
                    //    }

                    //}
                    else
                    {
                        //其他类型待完善
                    }
                }


                return ret;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 档案管理

        private static bool CheckBitmap(Bitmap bitmap)
        {
            try
            {

                Bitmap bm = new Bitmap(bitmap);

                var value = BitmapToBytes(bm).Reverse().Take(2);
                return true;
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                return false;
            }
        }
        public static byte[] BitmapToBytes(Bitmap Bitmap)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    Bitmap.Save(ms, Bitmap.RawFormat);
                    byte[] byteImage = new Byte[ms.Length];
                    byteImage = ms.ToArray();
                    return byteImage;
                }
            }
            catch (Exception ex)
            {
                MyLog.ErrLog(" ERR:" + ex);
                return null;
            }
            finally
            {

            }
        }

        /// <summary>
        /// 保存产品档案参数,区分左右
        /// </summary>
        /// <param name="isLeft">true为左产品，false为右产品</param>
        /// <returns></returns>
        public static bool SaveProductData(bool isLeft)
        {
            try
            {
                if (isLeft)
                {
                    global.leftParameter.CurMarkPoint1.X = global.leftParameter.BaseMarkPoint1[0].X;
                    global.leftParameter.CurMarkPoint1.Y = global.leftParameter.BaseMarkPoint1[0].Y;
                    global.leftParameter.CurMarkPoint2.X = global.leftParameter.BaseMarkPoint2[0].X;
                    global.leftParameter.CurMarkPoint2.Y = global.leftParameter.BaseMarkPoint2[0].Y;
                    //处理档案问题

                    #region debug 临时监控档案序列化问题
                    {
                        //临时逻辑验证

                        string path = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Tmp\\LEFT");
                        if (!Directory.Exists(path))
                        {
                            DirectoryInfo directoryInfo = new DirectoryInfo(path);
                            directoryInfo.Create();
                        }
                        else
                        {
                            // 删除文件夹中的所有文件
                            foreach (string file in Directory.GetFiles(path))
                            {
                                File.Delete(file);
                            }
                        }

                        if (global.leftParameter.ImageMark1 != null)
                        {
                            for (int i = 0; i < global.leftParameter.ImageMark1.Length; i++)
                            {
                                if (global.leftParameter.ImageMark1[i] != null)
                                {
                                    global.leftParameter.ImageMark1[i].Save(System.IO.Path.Combine(path, string.Format(@"Mark1Image{0}.bmp", i + 1)));
                                }
                            }
                        }
                        if (global.leftParameter.ImageMark2 != null)
                        {
                            for (int i = 0; i < global.leftParameter.ImageMark2.Length; i++)
                            {
                                if (global.leftParameter.ImageMark2[i] != null)
                                {
                                    global.leftParameter.ImageMark2[i].Save(System.IO.Path.Combine(path, string.Format(@"Mark2Image{0}.bmp", i + 1)));
                                }
                            }
                        }
                        if (global.leftParameter.FoolProofImageMark != null)
                        {
                            global.leftParameter.FoolProofImageMark.Save(System.IO.Path.Combine(path, "FoolProofImageMark.bmp"));
                        }
                        try
                        {
                            if (global.leftParameter.ho_ImageScan != null)
                            {
                                int h = global.leftParameter.ho_ImageScan.Height;
                            }
                        }
                        catch
                        {
                            ;
                        }
                        if (global.leftParameter.ho_ImageScan != null)
                        {
                            global.leftParameter.ho_ImageScan.Save(System.IO.Path.Combine(path, "ho_ImageScan.bmp"));
                        }

                    }
                    #endregion
                   // WriteMessage(true, ThisFile, "SaveProductData", (int)SystemErr.Err_None, "Save left product file start");
                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
                    BinaryFormatterClass.Serialize(global.leftParameter);
                   // WriteMessage(true, ThisFile, "SaveProductData", (int)SystemErr.Err_None, "Save left product file end");
                }
                else
                {
                    global.rightParameter.CurMarkPoint1.X = global.rightParameter.BaseMarkPoint1[0].X;
                    global.rightParameter.CurMarkPoint1.Y = global.rightParameter.BaseMarkPoint1[0].Y;
                    global.rightParameter.CurMarkPoint2.X = global.rightParameter.BaseMarkPoint2[0].X;
                    global.rightParameter.CurMarkPoint2.Y = global.rightParameter.BaseMarkPoint2[0].Y;
                    #region debug 临时监控档案序列化问题
                    {
                        //临时逻辑验证

                        string path = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Tmp\\Right");
                        if (!Directory.Exists(path))
                        {
                            DirectoryInfo directoryInfo = new DirectoryInfo(path);
                            directoryInfo.Create();
                        }
                        else
                        {
                            // 删除文件夹中的所有文件
                            foreach (string file in Directory.GetFiles(path))
                            {
                                File.Delete(file);
                            }
                        }
                        if (global.rightParameter.ImageMark1 != null)
                        {
                            for (int i = 0; i < global.rightParameter.ImageMark1.Length; i++)
                            {
                                if (global.rightParameter.ImageMark1[i] != null)
                                {
                                    global.rightParameter.ImageMark1[i].Save(System.IO.Path.Combine(path, string.Format(@"Mark1Image{0}.bmp", i + 1)));
                                }
                            }
                        }
                        if (global.rightParameter.ImageMark2 != null)
                        {
                            for (int i = 0; i < global.rightParameter.ImageMark2.Length; i++)
                            {
                                if (global.rightParameter.ImageMark2[i] != null)
                                {
                                    global.rightParameter.ImageMark2[i].Save(System.IO.Path.Combine(path, string.Format(@"Mark2Image{0}.bmp", i + 1)));
                                }
                            }
                        }

                        if (global.rightParameter.FoolProofImageMark != null)
                        {
                            global.rightParameter.FoolProofImageMark.Save(System.IO.Path.Combine(path, "FoolProofImageMark.bmp"));
                        }
                        if (global.rightParameter.ho_ImageScan != null)
                        {
                            global.rightParameter.ho_ImageScan.Save(System.IO.Path.Combine(path, "ho_ImageScan.bmp"));
                        }
                    }
                    #endregion
                 //   WriteMessage(true, ThisFile, "SaveProductData", (int)SystemErr.Err_None, "Save right product file start");
                    BinaryFormatterClass.filename = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
                    BinaryFormatterClass.Serialize(global.rightParameter);
                  //  WriteMessage(true, ThisFile, "SaveProductData", (int)SystemErr.Err_None, "Save right product file end");
                }

                //下放参数到各个模块
                int err = 0;
                //下放参数到各个模块
                //切割模块
                if (global.LCut != null)
                {
                    global.LCut.SysLRParam = global.leftParameter;
                    global.LCut.InitCutTask(global.leftParameter, global.systemParameter, global.systemIO,
                                    global.motion, global.LPlat, global.LeftSpindle, global.LeftSawSpindle, global.IsOnLine, ref err);
                }
                if (global.RCut != null)
                {
                    global.RCut.SysLRParam = global.rightParameter;
                    global.RCut.InitCutTask(global.rightParameter, global.systemParameter, global.systemIO,
                                       global.motion, global.RPlat, global.RightSpindle, global.RightSawSpindle, global.IsOnLine, ref err);
                }
                //平台模块

                //移载模块
                if (global.palletize != null)
                {
                    global.palletize.Init(global.leftParameter, global.systemParameter, global.systemIO, global.motion,
                                      global.plc, global.LPlat, global.RPlat, global.PType, ref err);
                }
                return true;

            }
            catch (Exception ex)
            {
                string productType = isLeft ? Lang.T("左") : Lang.T("右");
                Seprays.Core.Control.MessageWindow.ShowDialog((productType + Lang.T("产品档案数据保存失败,异常信息:") + ex.Message), MessageButton.Yes, MessageLevel.Error);
            }
            return false;
        }

        private static object _systemObj = new object();

        /// <summary>
        /// 保存系统档案参数
        /// </summary>
        /// <returns></returns>
        public static bool SaveSystemData()
        {
            lock (_systemObj)
            {
                try
                {
                    //#region debug
                    ////临时逻辑验证
                    //string path = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Tmp\\System");
                    //if (!Directory.Exists(path))
                    //{
                    //    DirectoryInfo directoryInfo = new DirectoryInfo(path);
                    //    directoryInfo.Create();
                    //}
                    //else
                    //{
                    //    // 删除文件夹中的所有文件
                    //    foreach (string file in Directory.GetFiles(path))
                    //    {
                    //        File.Delete(file);
                    //    }
                    //}
                    //if (global.systemParameter.ImageCutter != null)
                    //{
                    //    for (int i = 0; i < global.systemParameter.ImageCutter.Length; i++)
                    //    {
                    //        if (global.systemParameter.ImageCutter[i] != null)
                    //        {
                    //            global.systemParameter.ImageCutter[i].Save(System.IO.Path.Combine(path, string.Format(@"ImageCutter{0}.bmp", i + 1)));
                    //        }
                    //    }
                    //}

                    //if (global.systemParameter.ho_ImageBaskMarkStyle1 != null)
                    //{
                    //    global.systemParameter.ho_ImageBaskMarkStyle1.Save(System.IO.Path.Combine(path, "MarkStyle.bmp"));
                    //}

                    //#endregion

                  //  WriteMessage(true, ThisFile, "SaveProductData", (int)SystemErr.Err_None, Application.Current.Resources["SAVE_SYSFILE_START"] as string);
                    BinaryFormatterClass.filename = System.Windows.Forms.Application.StartupPath + "\\SysParam.dat";
                    BinaryFormatterClass.Serialize(global.systemParameter);
                   // WriteMessage(true, ThisFile, "SaveProductData", (int)SystemErr.Err_None, Application.Current.Resources["SAVE_SYSFILE_END"] as string);

                    //下放参数到各个模块
                    //切割模块
                    if (global.LCut != null)
                    {
                        global.LCut.SysParam = global.systemParameter;
                    }
                    if (global.RCut != null)
                    {
                        global.RCut.SysParam = global.systemParameter;
                    }
                    //平台模块
                    if (global.LPlat != null)
                        global.LPlat.CurrSysPa = global.systemParameter;
                    if (global.RPlat != null)
                        global.RPlat.CurrSysPa = global.systemParameter;

                    //移载模块
                    return true;
                }
                catch (Exception ex)
                {
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("系统档案数据保存失败,异常信息:") + ex.Message, MessageButton.Yes, MessageLevel.Error);
                }
                return false;
            }
        }

        /// <summary>
        /// 检查档案加载是否正确
        /// </summary>
        /// <param name="left"> true-左档案 false - 右档案 </param>
        /// <returns></returns>
        public static bool CheckProductName(bool left)
        {
            string pathL = System.IO.Path.Combine(global.systemParameter.LeftProjPath, global.systemParameter.LeftProjName);
            string pathR = System.IO.Path.Combine(global.systemParameter.RightProjPath, global.systemParameter.RightProjName);
            if (left)
            {
                if (pathL == pathR)
                {
                    return false;
                }
                if (!pathL.Contains("-L.pro"))
                {
                    return false;
                }
            }
            else
            {
                if (pathL == pathR)
                {
                    return false;
                }
                if (!pathR.Contains("-R.pro"))
                {
                    return false;
                }
            }
            return true;
        }


        #endregion
        #region table 操作
        /// <summary>
        /// datatable 指定起始数据上移到指定行
        /// </summary>
        /// <param name="table"></param>
        /// <param name="startIndex">上移起始索引</param>
        /// <param name="endIndex">上移结束索引</param>
        /// <param name="insertIndex">插入行</param>
        public static void DataTableMoveUp(DataTable table, int startIndex, int endIndex, int insertIndex)
        {
            List<DataRow> rows = new List<DataRow>();
            for (int i = startIndex; i <= endIndex; i++)
            {
                DataRow newdata = table.NewRow();
                newdata.ItemArray = table.Rows[i].ItemArray;
                rows.Add(newdata);
            }
            for (int i = endIndex; i >= startIndex; i--)
            {
                table.Rows.RemoveAt(i);
            }
            for (int i = 0; i < rows.Count; i++)
            {
                table.Rows.InsertAt(rows[i], insertIndex + i);
            }
            for (int i = 0; i < table.Rows.Count; i++)
            {
                table.Rows[i][0] = i + 1;
            }
            table.AcceptChanges();

        }
        /// <summary>
        /// dataTable 指定起始数据下移到指定行
        /// </summary>
        /// <param name="table"></param>
        /// <param name="startIndex"></param>
        /// <param name="endIndex"></param>
        /// <param name="insertIndex"></param>
        public static void DataTableMoveDown(DataTable table, int startIndex, int endIndex, int insertIndex)
        {
            List<DataRow> rows = new List<DataRow>();
            for (int i = startIndex; i <= endIndex; i++)
            {
                DataRow newdata = table.NewRow();
                newdata.ItemArray = table.Rows[i].ItemArray;
                rows.Add(newdata);
            }

            for (int i = 0; i < rows.Count; i++)
            {
                table.Rows.InsertAt(rows[i], insertIndex + i);
            }
            for (int i = endIndex; i >= startIndex; i--)
            {
                table.Rows.RemoveAt(i);
            }
            for (int i = 0; i < table.Rows.Count; i++)
            {
                table.Rows[i][0] = i + 1;
            }
            table.AcceptChanges();

        }
        /// <summary>
        /// 获取插入起始坐标
        /// </summary>
        /// <param name="currType"></param>
        /// <param name="rowIndexM"></param>
        /// <param name="startIndex"></param>
        /// <param name="endIndex"></param>
        public static void GetStartAndEndIndex(int currType, int rowIndexM, ref int startIndex, ref int endIndex)
        {
            switch (currType)
            {
                case 1:
                case 2:
                case 4:
                case 5:
                    startIndex = rowIndexM + 1;
                    endIndex = rowIndexM + 1;
                    break;
                case 31:
                    startIndex = rowIndexM + 1;
                    endIndex = rowIndexM + 2;
                    break;
                case 32:
                    startIndex = rowIndexM;
                    endIndex = rowIndexM + 1;
                    break;
                case 61:
                    startIndex = rowIndexM + 1;
                    endIndex = rowIndexM + 3;
                    break;
                case 62:
                    startIndex = rowIndexM;
                    endIndex = rowIndexM + 2;
                    break;
                case 63:
                    startIndex = rowIndexM - 1;
                    endIndex = rowIndexM + 1;
                    break;
            }
        }
        /// <summary>
        /// 获取要被插入的指定行
        /// </summary>
        /// <param name="table"></param>
        /// <param name="preIndex">上|下 行索引</param>
        /// <param name="preType">上|下 行数据类型</param>
        /// <param name="moveType">1-上移  2-下移</param>
        /// <returns></returns>
        public static int GetInsertIndex(DataTable table, int preIndex, int preType, int moveType)
        {
            int insertIndex = preIndex;
            //上移
            if (moveType == 1)
            {
                //获取插入索引
                switch (preType)
                {
                    case 1:
                    case 2:
                    case 4:
                    case 5:
                        insertIndex = preIndex;
                        break;
                    case 31:
                        insertIndex = preIndex - 1;
                        insertIndex = GetInsertIndex(table, insertIndex, Convert.ToInt32(table.Rows[insertIndex][11]), 1);
                        break;
                    case 32:
                        insertIndex = preIndex - 1;
                        break;
                    case 61:
                        insertIndex = preIndex - 1;
                        insertIndex = GetInsertIndex(table, insertIndex, Convert.ToInt32(table.Rows[insertIndex][11]), 1);
                        break;
                    case 62:
                        insertIndex = preIndex - 2;
                        insertIndex = GetInsertIndex(table, insertIndex, Convert.ToInt32(table.Rows[insertIndex][11]), 1);
                        break;
                    case 63:
                        insertIndex = preIndex - 2;
                        break;
                }
            }
            //下移
            else if (moveType == 2)
            {
                //获取插入索引
                switch (preType)
                {
                    case 1:
                    case 2:
                    case 4:
                    case 5:
                        insertIndex = preIndex + 1;
                        break;
                    case 31:
                        insertIndex = preIndex + 2;
                        break;
                    case 32:
                        insertIndex = preIndex + 1;
                        insertIndex = GetInsertIndex(table, insertIndex, Convert.ToInt32(table.Rows[insertIndex][11]), 2);
                        break;
                    case 61:
                        insertIndex = preIndex + 3;

                        break;
                    case 62:
                        insertIndex = preIndex + 2;
                        insertIndex = GetInsertIndex(table, insertIndex, Convert.ToInt32(table.Rows[insertIndex][11]), 2);
                        break;
                    case 63:
                        insertIndex = preIndex + 1;
                        insertIndex = GetInsertIndex(table, insertIndex, Convert.ToInt32(table.Rows[insertIndex][11]), 2);
                        break;
                }
            }
            return insertIndex;
        }

        #endregion

        /// <summary>
        /// 关闭所有已打开的popup
        /// </summary>
        public static void CloseAllPopups()
        {
            if (null == Application.Current) return;
            if (null == Application.Current.Dispatcher) return;
            Application.Current?.Dispatcher?.Invoke(() =>
            {
                try
                {
                    PresentationSource.CurrentSources.OfType<HwndSource>()
                        .Select(h => h.RootVisual)
                        .OfType<FrameworkElement>()
                        .Select(f => f.Parent)
                        .OfType<Popup>()
                        .Where(popup => popup.IsOpen)
                        .ToList()
                        .ForEach(popup => popup.SetCurrentValue(Popup.IsOpenProperty, false));
                }
                catch
                {
                    Console.WriteLine("CloseAllPopups Error");
                }
            });
        }




        /// <summary>
        /// 旋转R轴到安全位置
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveRToSafe(ref int err)
        {
            //旋转R轴 

            bool ret = global.CurrCut.AxisRRotateForUI(true, ref err);
            if (!ret)
            {
                string msg = Lang.T("R轴旋转异常，异常详细信息：") + GetErrDescription(err);
                ShowMessageBox(msg);
            }
            //if (global.systemParameter.spindlesType == SpindlesType.Saw)
            //{ 
            //    Application.Current.Dispatcher.Invoke(new Action(() =>
            //{
            //    double imgWidth = MainWindow.cameraPage.img.Width;
            //    double imgHeight = MainWindow.cameraPage.img.Height;
            //    MainWindow.cameraPage.rotateLeft.CenterX = MainWindow.cameraPage.img.ActualWidth / 2;
            //    MainWindow.cameraPage.rotateLeft.CenterY = MainWindow.cameraPage.img.ActualHeight / 2;
            //    global.IsRotateAngle = false;
            //    MainWindow.cameraPage.rotateLeft.Angle = 0;
            //}));
            //}
            return ret;
        }

        /// <summary>
        /// 切换安全门锁
        /// </summary>
        /// <param name="value"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool SwitchSafeDoorLock(bool value ,ref int err)
        {
            bool ret = true;
            err = 0;
            if(value)
            {
                if(global.systemIO.Output.SafetyDoorLocked1.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.SafetyDoorLocked1.index,1,ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (global.systemIO.Output.SafetyDoorLocked2.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.SafetyDoorLocked2.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (global.systemIO.Output.SafetyDoorLocked3.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.SafetyDoorLocked3.index, 1, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            else
            {
                if (global.systemIO.Output.SafetyDoorLocked1.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.SafetyDoorLocked1.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (global.systemIO.Output.SafetyDoorLocked2.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.SafetyDoorLocked2.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
                if (global.systemIO.Output.SafetyDoorLocked3.enable)
                {
                    ret = global.motion.SetOutput(global.systemIO.Output.SafetyDoorLocked3.index, 0, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }
            return true;
        }


        #region 图片操作 格式转换

        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);
        public static BitmapSource ToBitmapSource(System.Drawing.Bitmap source)
        {
            BitmapSource bitSrc = null;

            IntPtr hBitmap = IntPtr.Zero;

            try
            {
                hBitmap = source.GetHbitmap();
                bitSrc = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                    hBitmap,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                  BitmapSizeOptions.FromEmptyOptions());
                bitSrc.Freeze();
            }
            catch (Exception)
            {
                bitSrc = null;
            }
            finally
            {
                if (hBitmap != IntPtr.Zero)
                    DeleteObject(hBitmap);
                source.Dispose();
            }

            return bitSrc;
        }
        public static BitmapImage BitmapToImageSource(Bitmap bitmap)
        {
            using (var memory = new MemoryStream())
            {
                //这里需要将原来的bitmap重新复制一份出来使用newBitmap进行Save 否则会报GDI+中出现一般性错误
                Bitmap newBitmap = new Bitmap(bitmap);
                bitmap.Dispose();
                bitmap = null;

                newBitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = memory;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();

                return bitmapImage;
            }
        }
   
        public static BitmapSource ToBitmapSource1(Bitmap source)
        {
            if (source == null)
                throw new ArgumentNullException("source");

            BitmapSource bitSrc = null;

            try
            {
                var bitmapData = source.LockBits(
                    new Rectangle(0, 0, source.Width, source.Height),
                    ImageLockMode.ReadOnly,
                    source.PixelFormat);

                try
                {
                    var pixelFormat = MapPixelFormat(source.PixelFormat);

                    bitSrc = BitmapSource.Create(
                        source.Width,
                        source.Height,
                        source.HorizontalResolution,
                        source.VerticalResolution,
                        pixelFormat,
                        null,
                        bitmapData.Scan0,
                        bitmapData.Stride * bitmapData.Height,
                        bitmapData.Stride);

                    bitSrc.Freeze();
                }
                finally
                {
                    source.UnlockBits(bitmapData);
                }
            }
            catch (Exception)
            {
                bitSrc = null;
            }
            finally
            {
                source.Dispose();
            }

            return bitSrc;
        }
        private static WpfPixelFormat MapPixelFormat(GdiPixelFormat format)
        {
            switch (format)
            {
                case GdiPixelFormat.Format32bppPArgb:
                case GdiPixelFormat.Format32bppArgb:
                    return PixelFormats.Pbgra32;
                case GdiPixelFormat.Format24bppRgb:
                    return PixelFormats.Bgr24;
                case GdiPixelFormat.Format32bppRgb:
                    return PixelFormats.Bgr32;
                case GdiPixelFormat.Format8bppIndexed:
                    return PixelFormats.Gray8;
                case GdiPixelFormat.Format16bppGrayScale:
                    return PixelFormats.Gray16;
                case GdiPixelFormat.Format16bppRgb565:
                    return PixelFormats.Bgr565;
                case GdiPixelFormat.Format16bppRgb555:
                    return PixelFormats.Bgr555;
                case GdiPixelFormat.Format16bppArgb1555:
                    return PixelFormats.Bgr555;
                default:
                    return PixelFormats.Pbgra32;
            }
        }

        /// <summary>
        /// 将 BitmapSource 转化为 Bitmap
        /// </summary>
        /// <param name="source"/>要转换的 BitmapSource
        /// <returns>转化后的 Bitmap</returns>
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

        /// <summary>
        /// bitmap 赋值
        /// </summary>
        /// <param name="bitmap"></param>
        /// <returns></returns>
        public static Bitmap DeepCopyBitmap(Bitmap bitmap)
        {
            try
            {

                Bitmap dstBitmap = null;
                using (MemoryStream ms = new MemoryStream())
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(ms, bitmap);
                    ms.Seek(0, SeekOrigin.Begin);
                    dstBitmap = (Bitmap)bf.Deserialize(ms);
                    ms.Close();
                }
                return dstBitmap;
            }
            catch
            {
                return null;
            }

        }
        public static Bitmap Hobject2Bitmap24(HObject hObject)
        {
            Bitmap result;
            //获取图像尺寸
            //HTuple width0 = new HTuple();
            //HTuple height0 = new HTuple();
            //HTuple Pointer = new HTuple();
            //HTuple type = new HTuple();
            //HTuple width = new HTuple();
            //HTuple height = new HTuple();
            //HObject InterImage = new HObject();
            //HOperatorSet.GetImageSize(hObject, out width0, out height0);
            //HOperatorSet.GetImageSize(hObject, out width0, out height0);
            ////创建交错格式图像
            //HOperatorSet.InterleaveChannels(hObject, out InterImage, "rgb", 4 * width0, 0);
            ////获取交错格式图像指针
            //HOperatorSet.GetImagePointer1(InterImage, out Pointer, out type, out width, out height);
            //IntPtr ptr = Pointer;
            ////构建新Bitmap图像
            //Bitmap bitmap = new Bitmap(width / 4, height, width, System.Drawing.Imaging.PixelFormat.Format24bppRgb, ptr);
            //hObject.Dispose();
            //return bitmap;
            try
            {

                HobjectToBitmap24(hObject, out result);
            }
       
           finally
            {
                hObject?.Dispose();
            }

            return result;


            }
        public static void HobjectToBitmap24(HObject ho_image, out Bitmap res24)
        {
            HTuple type, width, height;
            ////获取图像尺寸
            //HOperatorSet.GetImageSize(ho_image, out width0, out height0);
            //////创建交错格式图像
            //HOperatorSet.InterleaveChannels(ho_image, out HObject InterImage, "argb", "match", 255);  //"rgb", 4 * width0, 0     "argb", "match", 255
            ////获取交错格式图像指针
            //HOperatorSet.GetImagePointer1(InterImage, out HTuple Pointer, out type, out width, out height);
            //IntPtr ptr = Pointer;
            ////构建新Bitmap图像
            //Bitmap res32 = new Bitmap(width / 4, height, width, System.Drawing.Imaging.PixelFormat.Format32bppArgb, ptr);  // Format32bppArgb     Format24bppRgb
            ////32位Bitmap转24位
            //res24 = new Bitmap(res32.Width, res32.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            //Graphics graphics = Graphics.FromImage(res24);
            //graphics.DrawImage(res32, new Rectangle(0, 0, res32.Width, res32.Height));
            //res32.Dispose();
            HObject interImage = null;
            try
            {
                HOperatorSet.InterleaveChannels(ho_image, out interImage, "argb", "match", 255);
                HOperatorSet.GetImagePointer1(interImage, out HTuple Pointer, out type, out width, out height);
                IntPtr ptr = Pointer;
                 using (Bitmap res32 = new Bitmap(width / 4, height, width, System.Drawing.Imaging.PixelFormat.Format32bppArgb, ptr))
                    {
                    res24 = new Bitmap(res32.Width, res32.Height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);
                                      using (Graphics graphics = Graphics.FromImage(res24))
                             {
                                graphics.DrawImage(res32, new Rectangle(0, 0, res32.Width, res32.Height));
                              }
                                }
                       }
           finally
           {
                interImage?.Dispose(); // 必须释放 Halcon 原生交错图像
                }

            }
        /// <summary>
        /// bitmap 转 Hobject
        /// </summary>
        /// <param name="bmp"></param>
        /// <param name="ho_img"></param>
        public static void Bitmap24ToHobject(Bitmap bmp, out HObject ho_img)
        {
            int height = bmp.Height;//图像的高度
            int width = bmp.Width;//图像的宽度

            Rectangle imgRect = new Rectangle(0, 0, width, height);
            BitmapData bitData = bmp.LockBits(imgRect, ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            int stride = bitData.Stride;

            unsafe
            {
                //24位的BitMap每个像素三个字节
                int count = height * width * 3;
                byte[] data = new byte[count];
                byte* bptr = (byte*)bitData.Scan0;
                fixed (byte* pData = data)
                {
                    for (int i = 0; i < height; i++)
                    {
                        for (int j = 0; j < width * 3; j++)
                        {
                            //舍去stride填充的部分
                            data[i * width * 3 + j] = bptr[i * stride + j];
                        }
                    }
                    HOperatorSet.GenImageInterleaved(out ho_img, new IntPtr(pData), "bgr", bmp.Width, bmp.Height, 0, "byte", bmp.Width, bmp.Height, 0, 0, -1, 0);
                }
            }
            bmp.UnlockBits(bitData);
        }


        #endregion

        #region Motion

        /// <summary>
        /// 轴是否停止
        /// </summary>
        /// <param name="axisNoArray"></param>
        /// <returns></returns>
        public static bool AxisIsStop(int[] axisNoArray, ref bool isStop, ref int err)
        {
            bool val = false;
            isStop = true;
            for (int i = 0; i < axisNoArray.Length; i++)
            {
                if (axisNoArray[i] < 0) continue;
                if (!global.motion.IsStop(axisNoArray[i], ref val, ref err)) return false;
                // 非停止
                if (!val)
                {
                    isStop = false;
                }
            }
            return true;
        }

        #endregion Motion

        #endregion

        #region 切割检测
        public static string BuildInspectDebugMessage(EdgeInspectResult r)
        {
            string runInfo = r == null
            ? "本次运行无返回结果"
            : $"结果={(r.Success ? "OK" : "NG")} " +
              $"原因={r.NgReasonText} " +
              $"毛刺={r.BurrCount} " +
              $"凹陷={r.DentCount} " +
              $"超边={r.OverEdgeCount} " +
              $"漏铜={r.CopperLeakCount}";
            return runInfo;
        }
        //private static string BuildLineDebug(string name, EdgeLineFit line)
        //{
        //    if (line == null) return $"{name}: null";

        //    return
        //        $"{name}\r\n" +
        //        $"  Success: {line.Success}\r\n" +
        //        $"  P1: ({line.P1.X:F2}, {line.P1.Y:F2})\r\n" +
        //        $"  P2: ({line.P2.X:F2}, {line.P2.Y:F2})\r\n" +
        //        $"  AngleRad: {line.AngleRad:F6}\r\n" +
        //        $"  MeasurePoints: {(line.MeasurePoints != null ? line.MeasurePoints.Count : 0)}";
        //}

        //20260525
        public static string BuildEdgeOffsetDebugMessage(EdgeSearchResult r, string strExt)
        {
            if (r == null) return "Result is null.";


            string geom = "";
            geom += $"Success: {r.Success}\r\n";
            geom += $"P1: X:{r.P1.X:F3} Y:{r.P1.Y:F3}\r\n";
            geom += $"P2: X:{r.P2.X:F3} Y:{r.P2.Y:F3}\r\n";
            // geom += $"DistancePix: {r.DistancePx:F3}\r\n";
            geom += strExt;


            return geom;

        }



        #endregion


        //判定键盘按钮是否有按下
        public static bool IsAnyControlKeyDown()
        {
            return Keyboard.IsKeyDown(Key.Left) || Keyboard.IsKeyDown(Key.Right)
                || Keyboard.IsKeyDown(Key.Up) || Keyboard.IsKeyDown(Key.Down)
                || Keyboard.IsKeyDown(Key.Space)
                || Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
        }

        //判定键盘按钮是否有按下(无空格键)
        public static bool IsAnyControlKeyDown1()
        {
            return Keyboard.IsKeyDown(Key.Left) || Keyboard.IsKeyDown(Key.Right)
                || Keyboard.IsKeyDown(Key.Up) || Keyboard.IsKeyDown(Key.Down)
                || Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
        }

        #region 运行异常处理

        private static void StopService ()
        {
            //try
            //{
            //    if (global.LeftCutInit && global.RightCutInit)
            //    {
            //        if (!global.systemParameter.PassMode && !global.systemParameter.EnableLeftPlatform)
            //        {
            //            global.leftCroptask.StopTask();
            //        }
            //        if (global.RPlat != null && !global.systemParameter.EnableRightPlatform)
            //        {

            //            if (!global.systemParameter.SinglePlatMode && !global.systemParameter.PassMode)
            //            {
            //                global.rightCroptask?.StopTask();
            //            }
            //        }
            //        if (global.IsOnLine && !global.systemParameter.ManualMode)
            //        {
            //            global.DischargeTask?.StopTask();
            //            global.FeedTask?.StopTask();
            //            global.PalletizeDischargeTask?.StopTask();
            //            global.PalletizeFeedTask?.StopTask();
            //        }
            //        if (!global.systemParameter.PassMode)
            //        {
            //            global.ChangeTask?.StopTask();
            //        }
            //        if (global.systemParameter.spindlesType != SpindlesType.Saw && !global.systemParameter.PassMode)
            //        {
            //            global.SpindlesTask?.StopTask();
            //        }
            //        if (global.systemParameter.TestMode)
            //        {
            //            global.AgingTask?.StopTask();
            //        }
            //        global.motion.ForceStop = true;
            //        Thread.Sleep(1000);

            //        Thread.Sleep(1000);
            //    }

            //}
            //catch (ThreadInterruptedException e)
            //{
            //    Thread.CurrentThread.Interrupt();
            //}
            //catch (Exception ex)
            //{

            //}
        }
        /// <summary>
        /// 异常退出
        /// </summary>
        public static void AbnormalExitThread(string msg)
        {
            int err = 0;
            if (global.RCut != null)
            {
                global.RCut.CutState = CutTaskState.IDEL;
            }
            global.SysArmStop = true;

            global.LCut.CutState = CutTaskState.IDEL;
            SwitchExtramanAlarm(true, ref err);
            //待添加移栽模块异常退出时状态管控

            LightingControlAndBuzzer(false, false, true, 2, ref err);
            //global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
            //Thread.Sleep(1000);
            global.IsChangeing = false;
            Stop();

            WriteMessage(false, ThisFile, "AbnormalExitThread", err, Lang.T("运行:停止运行"));

            bool WindowAlive = false;
            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                WindowAlive = global.Machine.WindowAlive();
            }));

            //当前界面没有报警弹窗再弹窗
            if (!string.IsNullOrEmpty(msg) && !(msg.Contains("无错误") || msg.Contains("No Error"))&&!WindowAlive)
                Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("设备运行异常，异常详细信息：") + msg, MessageButton.Yes, MessageLevel.Warn);
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {

                MainWindow.mainWindow.MainControlEnable();
                MainWindow.mainWindow.ShowMainMenu();
                LightingControlAndBuzzer(true, false, false, 0, ref err);
            }));
        }

        public static void Stop()
        {
            if (!global.isStoping && global.Machine.currMachineState != MachineState.STANDBY)
            {
                global.isStoping = true;//避免多个异常产生同时调用Stop 服务
                global.StopRunTask.CreateTask("停止设备运行", StopThread);
                global.StopRunTask.StartTask();
            }
        }

        /// <summary>
        /// 退出逻辑
        /// </summary>
        private static void StopThread()
        {
            int err = 0;
            try
            {
                global.Machine.SetMachineState(MachineState.STOPPING);
                global.StopRunTask.TokenSource.Token.Register(Thread.CurrentThread.Interrupt);


                bool ret = false;
                string msg = "";
                uint iostate = 0;
                if (!global.systemParameter.ManualMode)
                {
                    if (global.SysArmStop || global.motion.IsPause)
                    {
                        global.RunFlag = false;
                        global.IsNotResetChief = true;
                        global.motion.ForceStop = true;
                        global.palletize.ForceStop(ref err);
                    }
                    else
                    {
                        global.palletize.Stop(ref err);
                    }

                    if (global.motion.IsPause)
                    {
                        global.IsNotResetChief = true;
                        global.RunFlag = false;
                        global.ForcedStop = true;
                        global.LCut.ForceStop(ref err);
                        if (global.RCut != null)
                        {
                            global.RCut.ForceStop(ref err);
                        }
                        global.LPlat.ForceStop(ref err);
                        if (global.RPlat != null)
                        {
                            global.RPlat.ForceStop(ref err);
                        }
                        global.motion.StopAll(ref err, 2);
                        global.Machine.MachineResume(ref err);
                        Thread.Sleep(300);
                    }
                    else
                    {
                        iostate = 0;
                        while (iostate == 0)
                        {
                            if (global.ForcedStop)
                            {
                                global.motion.ForceStop = true;
                                global.palletize.ForceStop(ref err);
                                break;
                            }

                            if (global.SysArmStop)
                            {
                                global.motion.ForceStop = true;
                                global.palletize.ForceStop(ref err);
                                break;
                            }
                            if (global.Management.EnablePLC)
                            {
                                //ret = global.plc.GetInput(global.systemIO.Input.StopComplete_PLC.index, ref iostate, ref err);
                                //if (!ret)
                                //{
                                //    global.RunFlag = false;
                                //    return;
                                //}
                                //if (iostate == 1) break;
                            }
                            else
                            {
                                if (global.palletize.PalletizeState == Seprays.Palletize.PalletizeSignalState.PCB_TASK_CLEAN_COMPLETED) break;
                            }

                            if (global.IsEmerg)
                            {
                                global.RunFlag = false;
                                return;
                            }
                            Thread.Sleep(30);
                        }
                        global.IsNotResetChief = true;
                        global.LPlat.Stop(ref err);
                        if (global.RPlat != null)
                        {
                            global.RPlat.Stop(ref err);
                        }
                        global.RunFlag = false;
                        global.isStoping = false;
                    }

                    Thread.Sleep(2000);
                    global.motion.ForceStop = false;

                    global.LCut.Stop(ref err);
                    if (global.RCut != null)
                    {
                        global.RCut.Stop(ref err);
                    }
                    ret = global.LCut.ChiefAxisStop(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                    {
                        ret = global.RCut.ChiefAxisStop(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }
                    global.palletize.SwitchPalletizeIn(true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    global.palletize.SwitchPalletizeOut(true, ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    //退出逻辑 设备回到待机位
                    if (!global.IsEmerg)
                    {
                        ret = global.motion.StopAll(ref err, 2);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.motion.IsPause)
                        {
                            global.IsNotResetChief = true;
                            ret = global.Machine.MachineResume(ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }


                        Thread.Sleep(30);
                        if (global.systemParameter.iAxisZ != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisZ, 0, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.iAxisMZ != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisMZ, 0, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.iAxisZ2 != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisZ2, 0, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.iAxisMZ2 != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisMZ2, 0, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.iAxisMZ != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ, 0, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.iAxisZ != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisZ, 0, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.iAxisZ2 != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisZ2, 0, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.iAxisMZ2 != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisMZ2, 0, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        //回到待机位

                        ret = global.motion.Move(global.systemParameter.iAxisX, global.systemParameter.SafeLocationX, true, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.systemParameter.iAxisY1 != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisY1, global.systemParameter.SafeLocationY1, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisX2, global.systemParameter.SafeLocationX2, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.RPlat != null && global.systemParameter.iAxisY2 != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisY2, global.systemParameter.SafeLocationY2, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        ret = global.motion.Move(global.systemParameter.iAxisMX, global.systemParameter.WorkPos_MX, true, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.systemParameter.iAxisMX2 != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisMX2, global.systemParameter.PcbOutPos_MX, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        if (global.systemParameter.iAxisMY != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisMY, global.systemParameter.WorkPos_MY, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisMY, global.systemParameter.WorkPos_MY, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        ret = global.motion.WaitAxis(global.systemParameter.iAxisMX, global.systemParameter.WorkPos_MX, 0.1f, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        ret = global.motion.WaitAxis(global.systemParameter.iAxisX, global.systemParameter.SafeLocationX, 0.1f, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.systemParameter.iAxisMX2 != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisMX2, global.systemParameter.PcbOutPos_MX, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        if (global.systemParameter.iAxisMR != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisMR, global.systemParameter.WorkPos_MR, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisMR, global.systemParameter.WorkPos_MR, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        if (global.systemParameter.iAxisY1 != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisY1, global.systemParameter.SafeLocationY1, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisX2, global.systemParameter.SafeLocationX2, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.RPlat != null && global.systemParameter.iAxisY2 != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisY2, global.systemParameter.SafeLocationY2, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        ret = OpenCover(ref msg);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        global.LPlat.CurrPlatSatus = PlatState.Idel;
                        global.LPlat.CurrPlatPos = PlatPos.SafePos;
                        if (global.RPlat != null)
                        {
                            global.RPlat.CurrPlatSatus = PlatState.Idel;
                            global.RPlat.CurrPlatPos = PlatPos.SafePos;
                        }
                        DustCollector(true, false, true);
                        if (global.IsDoubleSpindles|| global.systemIO.Output.DustControl2.enable)
                        {
                            DustCollector(false, false, true);
                        }
                        if (global.systemParameter.AutoPrecipitron)
                        {
                            global.LPlat.DustCollectBogieSwitch(false, ref err);
                            global.RPlat.DustCollectBogieSwitch(false, ref err);
                        }
                        System.Windows.Application.Current.Dispatcher.InvokeAsync(new Action(() =>
                        {
                            MainWindow.mainWindow.ShowMainMenu();
                            if (global.IsEmerg)
                            {
                                global.Machine.SetMachineState(MachineState.EMERG);
                            }
                            else
                            {
                                global.Machine.SetMachineState(MachineState.STANDBY);
                            }
                            global.IsStart = false;

                            MainWindow.mainWindow.MainControlEnable();
                        }));
                    }
                    global.SysArmStop = false;
                    global.Exception = false;
                    global.isStoping = false;
                    global.Exception = false;
                    global.ForcedStop = false;

                    SwitchSafeDoorLock(false, ref err);
                
                    return;
                ERR:
                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        DustCollector(true, false, false);
                        if (global.IsDoubleSpindles || global.systemIO.Output.DustControl2.enable)
                        {
                            DustCollector(false, false, false);
                        }
                        if (global.systemParameter.AutoPrecipitron)
                        {
                            global.LPlat.DustCollectBogieSwitch(false, ref err);
                            global.RPlat.DustCollectBogieSwitch(false, ref err);
                        }
                        MainWindow.mainWindow.ShowMainMenu();
                        if (global.IsEmerg)
                        {
                            global.Machine.SetMachineState(MachineState.EMERG);
                        }
                        else
                        {
                            global.Machine.SetMachineState(MachineState.STANDBY);
                        }
                        global.IsStart = false;

                        MainWindow.mainWindow.MainControlEnable();
                    }));
                    global.LPlat.CurrPlatPos = PlatPos.SafePos;
                    if (global.RPlat != null)
                    {
                        global.RPlat.CurrPlatPos = PlatPos.SafePos;
                    }
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("停止失败，请在退出后进行复位操作"), MessageButton.Yes, MessageLevel.Warn);
                    global.isStoping = false;
                    global.SysArmStop = false;
                    global.isStoping = false;
                    global.Exception = false;
                    global.ForcedStop = false;
                    SwitchSafeDoorLock(false, ref err);
                    return;
                }
                else
                {
                    ExtramanMaterial(1, false, ref err);
                    ExtramanMaterial(2, false, ref err);
                    //停止所有
                    global.IsNotResetChief = true;

                    ret = global.motion.StopAll(ref err, 2);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                    global.motion.ForceStop = true;
                    if (global.IsPause)
                    {
                        ret = global.Machine.MachineResume(ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }

                    ret = global.LCut.ForceStop(ref err);
                   if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    if (global.RCut != null && !global.systemParameter.SinglePlatMode)
                    {
                        ret = global.RCut.ForceStop(ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                    }

                    global.LPlat.Stop(ref err);
                    if (global.RPlat != null)
                    {
                        global.RPlat.Stop(ref err);
                    }

                    global.RunFlag = false;

                    Thread.Sleep(2000);
                    global.motion.ForceStop = false;
                    if (!global.IsEmerg)
                    {
                        //上升Z轴
                        ret = global.LCut.MoveZToSafe(ref err);
                         if (!ret) { MyLog.ErrLog(" ERR:" + err); goto FAIL; }

                        ret = global.LCut.ChiefAxisStop(ref err);
                         if (!ret) { MyLog.ErrLog(" ERR:" + err); goto FAIL; }
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            ret = global.RCut.MoveZToSafe(ref err);
                            if (!ret) { MyLog.ErrLog(" ERR:" + err); goto FAIL; }
                            ret = global.RCut.ChiefAxisStop(ref err);
                             if (!ret) { MyLog.ErrLog(" ERR:" + err); goto FAIL; }
                        }


                        ret = global.motion.Move(global.systemParameter.iAxisX, global.systemParameter.SafeLocationX, true, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        if (global.systemParameter.iAxisY1 != -1)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisY1, global.systemParameter.SafeLocationY1, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisX2, global.systemParameter.SafeLocationX2, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.RPlat != null && global.systemParameter.iAxisY2 != -1 && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.motion.Move(global.systemParameter.iAxisY2, global.systemParameter.SafeLocationY2, true, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }

                        ret = global.motion.WaitAxis(global.systemParameter.iAxisX, global.systemParameter.SafeLocationX, 0.1f, ref err);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        if (global.systemParameter.iAxisY1 != -1)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisY1, global.systemParameter.SafeLocationY1, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisX2, global.systemParameter.SafeLocationX2, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        if (global.RPlat != null && global.systemParameter.iAxisY2 != -1 && !global.systemParameter.SinglePlatMode)
                        {
                            ret = global.motion.WaitAxis(global.systemParameter.iAxisY2, global.systemParameter.SafeLocationY2, 0.1f, ref err);
                           if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }
                        }
                        ret = OpenCover(ref msg);
                       if (!ret) { MyLog.ErrLog(" ERR:" + err); goto ERR; }

                        if (global.systemParameter.spindlesType == SpindlesType.Saw || global.systemParameter.spindlesType == SpindlesType.Cutter_Saw)
                        {
                            MoveRToSafe(ref err);
                        }

                        global.LPlat.CurrPlatSatus = PlatState.Idel;
                        global.LPlat.CurrPlatPos = PlatPos.SafePos;
                        if (global.RPlat != null)
                        {
                            global.RPlat.CurrPlatSatus = PlatState.Idel;
                            global.RPlat.CurrPlatPos = PlatPos.SafePos;
                        }
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MainWindow.mainWindow.ShowMainMenu();
                            if (global.IsEmerg)
                            {
                                global.Machine.SetMachineState(MachineState.EMERG);
                            }
                            else
                            {
                                global.Machine.SetMachineState(MachineState.STANDBY);
                            }
                            global.IsStart = false;

                            MainWindow.mainWindow.MainControlEnable();
                        }));
                        DustCollector(true, false, false);
                        if (global.IsDoubleSpindles || global.systemIO.Output.DustControl2.enable)
                        {
                            DustCollector(false, false, false);
                        }
                        if (global.systemParameter.AutoPrecipitron)
                        {
                            global.LPlat.DustCollectBogieSwitch(false, ref err);
                            global.RPlat.DustCollectBogieSwitch(false, ref err);
                        }
                        global.SysArmStop = false;
                        global.isStoping = false;
                        global.Exception = false;
                        global.ForcedStop = false;
                        SwitchSafeDoorLock(false, ref err);
                        return;
                    FAIL:
                        global.LPlat.CurrPlatSatus = PlatState.Idel;
                        global.LPlat.CurrPlatPos = PlatPos.Unknow;
                        if (global.RPlat != null)
                        {
                            global.RPlat.CurrPlatSatus = PlatState.Idel;
                            global.RPlat.CurrPlatPos = PlatPos.Unknow;
                        }
                        DustCollector(true, false, false);
                        if (global.IsDoubleSpindles || global.systemIO.Output.DustControl2.enable)
                        {
                            DustCollector(false, false, false);
                        }
                        if (global.systemParameter.AutoPrecipitron)
                        {
                            global.LPlat.DustCollectBogieSwitch(false, ref err);
                            global.RPlat.DustCollectBogieSwitch(false, ref err);
                        }
                        System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                        {
                            MainWindow.mainWindow.ShowMainMenu();
                            if (global.IsEmerg)
                            {
                                global.Machine.SetMachineState(MachineState.EMERG);
                            }
                            else
                            {
                                global.Machine.SetMachineState(MachineState.STANDBY);
                            }
                            global.IsStart = false;

                            MainWindow.mainWindow.MainControlEnable();
                        }));
                        Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("停止失败，请在退出后进行复位操作"), MessageButton.Yes, MessageLevel.Warn);
                        global.SysArmStop = false;
                        global.isStoping = false;
                        global.Exception = false;
                        global.ForcedStop = false;
                        SwitchSafeDoorLock(false, ref err);
                        return;
                    }
                ERR:
                    System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        DustCollector(true, false, false);
                        if (global.IsDoubleSpindles || global.systemIO.Output.DustControl2.enable)
                        {
                            DustCollector(false, false, false);
                        }
                        if (global.systemParameter.AutoPrecipitron)
                        {
                            global.LPlat.DustCollectBogieSwitch(false, ref err);
                            global.RPlat.DustCollectBogieSwitch(false, ref err);
                        }
                        MainWindow.mainWindow.ShowMainMenu();
                        if (global.IsEmerg)
                        {
                            global.Machine.SetMachineState(MachineState.EMERG);
                        }
                        else
                        {
                            global.Machine.SetMachineState(MachineState.STANDBY);
                        }
                        global.IsStart = false;

                        MainWindow.mainWindow.MainControlEnable();
                    }));
                    Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("停止失败，请在退出后进行复位操作"), MessageButton.Yes, MessageLevel.Warn);
                    global.SysArmStop = false;
                    global.isStoping = false;
                    global.Exception = false;
                    global.ForcedStop = false;
                    global.LPlat.CurrPlatPos = PlatPos.SafePos;
                    if (global.RPlat != null)
                    {
                        global.RPlat.CurrPlatPos = PlatPos.SafePos;
                    }
                    SwitchSafeDoorLock(false, ref err);
                    return;
                }
            }
            catch
            {
                System.Windows.Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    DustCollector(true, false, false);
                    if (global.IsDoubleSpindles || global.systemIO.Output.DustControl2.enable)
                    {
                        DustCollector(false, false, false);
                    }
                    if (global.systemParameter.AutoPrecipitron)
                    {
                        global.LPlat.DustCollectBogieSwitch(false, ref err);
                        global.RPlat.DustCollectBogieSwitch(false, ref err);
                    }
                    MainWindow.mainWindow.ShowMainMenu();
                    if (global.IsEmerg)
                    {
                        global.Machine.SetMachineState(MachineState.EMERG);
                    }
                    else
                    {
                        global.Machine.SetMachineState(MachineState.STANDBY);
                    }
                    global.IsStart = false;
                    global.IsPause = false;
                    MainWindow.mainWindow.MainControlEnable();
                }));
                global.SysArmStop = false;
                global.isStoping = false;
                global.Exception = false;
                global.ForcedStop = false;
                global.LPlat.CurrPlatPos = PlatPos.SafePos;
                if (global.RPlat != null)
                {
                    global.RPlat.CurrPlatPos = PlatPos.SafePos;
                }
                SwitchSafeDoorLock(false, ref err);

            }
            finally
            {
                global.SysArmStop = false;
                global.Exception = false;
                global.motion.ForceStop = false;
                global.ForcedStop = false;
                LightingControlAndBuzzer(true, false, false, 0, ref err);
                if (global.IsOnLine)
                {
                    global.palletize?.FeedAllowance(false, ref err);
                    global.palletize?.RefluxAllowance(false, ref err);
                }
                global.LCut.ChiefAxisStop(ref err);
                if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
                {
                    global.RCut.ChiefAxisStop(ref err);
                }
            }
        }

        /// <summary>
        /// 异常处理 所有异常统一界面处理 预防异常连续触发造成状态冲突
        /// </summary>
        /// type==0 正常 type==1 带夹爪轴报警 type==2 切割检测异常，后续需要添加的可以累加
        /// <param name="msg"></param>
        public static void ExceptionShow(string msg, int type = 0)
        {
            MessageResult r;
            if (global.Exception)
            {
                for (; ; )
                {
                    Thread.Sleep(100);
                    if (!global.Exception) break;
                }
            }
            int err = 0;
            global.Exception = true;
            global.SafeDoorOpend = false;
            global.Machine.MachinePause(Machine.MachineSigType.PAUSE, (int)SystemErr.Err_Pause, ref err);
            Thread.Sleep(100);
            //再改成 红色报警等 上一步暂停操作会变成黄灯
            LightingControlAndBuzzer(false, false, true, 2, ref err);
           SAFEDOOR:
            if(global.IsEmerg)
            {
                global.SafeDoorOpend = false;
                global.Exception = false;
                return;
            }
            if (global.IsStart)
            {
                if (type==1)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        ManualCJAxis manual = new ManualCJAxis();
                        manual.ShowDialog();
                    });
                    WriteMessage(false, "Run", "", 0,   Lang.T("夹爪轴手动操作"));
                }
                else if(type == 2) //独立个类型，后面添加其他操作方便
                {
                    //弹窗提示 获取异常类型
                    r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                    WriteMessage(false, "Run", "", 0, msg + "  " + r.Type.ToString());
                }
                else if(type ==3) //ngbox full
                {
                    r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                    WriteMessage(false, "Run", "NGBox FULL", 0, msg + "  " + r.Type.ToString());

                }
                else if (type == 4) //激光测高
                {
                    r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.YesNo, MessageLevel.Warn);
                    if(r.Type == ResultType.Yes )
                    {
                        if(msg.Split(':')[0] == "左台板")
                        {
                            global.LeftAltimetryRetry = true;
                        }
                        else if (msg.Split(':')[0] == "右台板")
                        {
                            global.RightAltimetryRetry = true;
                        }
                    }
                    WriteMessage(false, "Run", "激光测高复测", 0, msg + "  " + r.Type.ToString());
                }
                else if (type == 5) //MARK点复测
                {
                    r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.YesNo, MessageLevel.Warn);
                    if (r.Type == ResultType.Yes)
                    {
                        if (msg.Split(':')[0] == "左台板")
                        {
                            global.LeftMarkRetryManual = true;
                        }
                        else if (msg.Split(':')[0] == "右台板")
                        {
                            global.RightMarkRetryManual = true;
                        }
                    }
                    WriteMessage(false, "Run", "MARK点复测", 0, msg + "  " + r.Type.ToString());
                }
                else if (type == 6) //治具平台放平感应复测
                {
                    r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.YesNo, MessageLevel.Warn);
                    if (r.Type == ResultType.Yes)
                    {
                        if (msg.Split(':')[0] == "左台板")
                        {
                            global.LeftMaterialDetector = true;
                        }
                        else if (msg.Split(':')[0] == "右台板")
                        {
                            global.RightMaterialDetector = true;
                        }
                    }
                    WriteMessage(false, "Run", "治具平台放平感应复测", 0, msg + "  " + r.Type.ToString());
                }
                else
                {

                    //弹窗提示 获取异常类型
                     r = Seprays.Core.Control.MessageWindow.ShowDialog(msg, MessageButton.Yes, MessageLevel.Warn);
                    WriteMessage(false, "Run", "", 0, msg + "  " + r.Type.ToString());
                }
                //这里要添加特殊处理  要判定是否打开了安全门
                if (!global.SafeDoorOpend && !global.systemParameter.DoorTestCloseSystem && !global.systemParameter.ManualMode)
                {
                   r =  Seprays.Core.Control.MessageWindow.ShowDialog(Lang.T("请先打开安全门手动处理异常"), MessageButton.Yes, MessageLevel.Warn);
                    WriteMessage(false, "Run", "", 0, Lang.T("请先打开安全门手动处理异常") + "  " + r.Type.ToString());
                    goto SAFEDOOR;
                }
            }
            global.Exception = false;
            global.SafeDoorOpend = false;
            LightingControlAndBuzzer(true, false, false, 0, ref err);
        }

        #endregion



        // 判断是否英文字母（A-Z / a-z）
        public static bool IsEnglish(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

        // 判断是否常用汉字（基本区，覆盖绝大多数场景）
        public static bool IsChinese(char c) => c >= 0x4e00 && c <= 0x9fff;

        public static bool IsAllEnglish(string text) => string.IsNullOrEmpty(text) && text.All(c => IsEnglish(c));

        public static bool IsAllChinese(string text) => !string.IsNullOrEmpty(text) && text.All(c => IsChinese(c));

        public static bool ContainsChinese(string text) => text.Any(c => IsChinese(c));
     





    }
}
