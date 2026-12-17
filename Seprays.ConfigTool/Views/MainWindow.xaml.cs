using Seprays.Model.Localization;
using System.Globalization;
using System;
using System.Windows;
using System.Windows.Data;
using HandyControl;
using System.Collections.Generic;
using System.Linq;
using static BlankApp1.PulseOutputModeConverter;
using System.Reflection.Emit;

namespace BlankApp1.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : HandyControl.Controls.Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Label_Title.Content = $"Ver:{AssemblyBuilder.GetExecutingAssembly().GetName().Version.ToString()}"  ;
        }

     
    }


}

namespace BlankApp1
{
    public class BoolConverter : IValueConverter
    {
        //源属性传给目标属性时，调用此方法ConvertBack
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int c = System.Convert.ToInt32(parameter);

            if (value == null)
                throw new ArgumentNullException("value can not be null");

            string strBool = string.Empty;

            bool IsBool = (bool)value;
            if (IsBool) strBool = Lang.T("是");
            else strBool = Lang.T("否");


            return strBool;
        }

        //目标属性传给源属性时，调用此方法ConvertBack
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }

    public class EffectiveLevelConverter : IValueConverter
    {
        //源属性传给目标属性时，调用此方法ConvertBack
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int c = System.Convert.ToInt32(parameter);

            if (value == null)
                throw new ArgumentNullException("value can not be null");

            string strEffectiveLevel = string.Empty;

            int EffectiveLevel = (int)value;

            return GlueDictionary.EffectiveLevel_Item.Where(u => u.Value[0] == EffectiveLevel.ToString()).FirstOrDefault().Value[1];
        }

        //目标属性传给源属性时，调用此方法ConvertBack
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }

    public class LimitModeConverter : IValueConverter
    {
        //源属性传给目标属性时，调用此方法ConvertBack
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int c = System.Convert.ToInt32(parameter);

            if (value == null)
                throw new ArgumentNullException("value can not be null");

            //限位模式：0：正负限位都无效； 1: 正限位无效，负限位有效；  2：正限位有效，负限位无效；  3:正负限位都有效；

            string strLimitMode = string.Empty;

            int LimitMode = (int)value;

            return GlueDictionary.LimitMode_Item.Where(u => u.Value[0] == LimitMode.ToString()).FirstOrDefault().Value[1];
        }

        //目标属性传给源属性时，调用此方法ConvertBack
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }

    public class PulseOutputModeConverter : IValueConverter
    {
        //源属性传给目标属性时，调用此方法ConvertBack
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int c = System.Convert.ToInt32(parameter);

            if (value == null)
                throw new ArgumentNullException("value can not be null");

            //脉冲输出模式：1-脉冲加方向；2-双脉冲；

            string strPulseOutputMode = string.Empty;

            int PulseOutputMode = (int)value;

            return GlueDictionary.PulseOutputMode_Item.Where(u => u.Value[0] == PulseOutputMode.ToString()).FirstOrDefault().Value[1];
        }

        //目标属性传给源属性时，调用此方法ConvertBack
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }

    public class GlueDictionary
    {

        /// <summary>
        /// 有效电平
        /// </summary>
        static public Dictionary<int, string[]> EffectiveLevel_Item = new Dictionary<int, string[]>()
        {
            { 4101,new string[]{"1", "高电平" } },
            { 4102,new string[]{"2", "低电平" } },
        };

        /// <summary>
        /// 限位模式：0：正负限位都无效； 1: 正限位无效，负限位有效；  2：正限位有效，负限位无效；  3:正负限位都有效；
        /// </summary>
        static public Dictionary<int, string[]> LimitMode_Item = new Dictionary<int, string[]>()
        {
            { 7101,new string[]{"0", "正负限位都无效" } },
            { 7102,new string[]{"1", "正限位无效" } },
            { 7103,new string[]{"2", "负限位无效" } },
            { 7104,new string[]{"3", "正负限位都有效" } },
        };

        /// <summary>
        /// 脉冲输出模式：1-脉冲加方向；2-双脉冲；
        /// </summary>
        static public Dictionary<int, string[]> PulseOutputMode_Item = new Dictionary<int, string[]>()
        {
            { 8101,new string[]{"1", "脉冲加方向" } },
            { 8102,new string[]{"2", "双脉冲" } },
        };
    }
}
