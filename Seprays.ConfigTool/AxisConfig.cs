using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BlankApp1
{
    public static class GetID
    {
        /// <summary>
        /// 获取一个ID
        /// </summary>
        /// <returns></returns>
        public static string NewGuid()
        {
            return Guid.NewGuid().ToString().Replace("-", "").ToUpper();
        }
    }

    /// <summary>
    /// 基本属性
    /// </summary>
    public class AxisBasics
    {
        /// <summary>
        /// 轴配置
        /// int key 全局唯一主键
        /// string[] value 0：轴与控制器SDK对应的序号；1：轴名称；
        /// </summary>
        static public List<string> Axis_Items = new List<string>()
        {
           {"副X轴"},
           {"副Y轴"},
           {"副Z轴"},
           {"主X轴"},
           {"主Y轴"},
           {"主Z轴"},
           {"皮带线"}
        };

        /// <summary>
        /// 限位模式：0：正负限位都无效； 1: 正限位无效，负限位有效；  2：正限位有效，负限位无效；  3:正负限位都有效；
        /// </summary>
        /// <summary>
        /// 轴配置
        /// int key 全局唯一主键
        /// string[] value 0：轴与控制器SDK对应的序号；1：轴名称；
        /// </summary>
        static public List<string> LimitMode_Item = new List<string>()
        {
           {"正负限位都有效"},
           {"正负限位都无效"},
           {"负限位无效"},
           {"正负限位都无效"},
           {"主Y轴"},
           {"主Z轴"},
           {"皮带线"}
        };
      
    }

    /// <summary>
    /// 轴配置
    /// </summary>
    public class Axis1Config: BindableBase
    {
        private int m_RowIndex;
        /// <summary>
        /// 序号
        /// </summary>
        public int RowIndex
        {
            get { return this.m_RowIndex; }
            set { SetProperty(ref this.m_RowIndex, value); }
        }

        private bool m_Isenable;
        public bool Isenable
        {
            get { return this.m_Isenable; }
            set { SetProperty(ref this.m_Isenable, value); }
        }

        private string m_ID;
        /// <summary>
        /// 轴主键
        /// </summary>
        public string ID
        {
            get { return this.m_ID; }
            set { SetProperty(ref this.m_ID, value); }
        }

        //private int m_AxisKey;
        ///// <summary>
        ///// 轴选项对应的字典
        ///// </summary>
        //public int AxisKey
        //{
        //    get { return this.m_AxisKey; }
        //    set { SetProperty(ref this.m_AxisKey, value); }
        //}

        private short m_AxisIndex;
        /// <summary>
        /// 轴编号用于与控制交互
        /// </summary>
        public short AxisIndex
        {
            get { return this.m_AxisIndex; }
            set { SetProperty(ref this.m_AxisIndex, value); }
        }
        private string m_AxisName;
        /// <summary>
        /// 轴名称
        /// </summary>
        public string AxisName
        {
            get { return this.m_AxisName; }
            set { SetProperty(ref this.m_AxisName, value); }
        }
        private double m_AxisPulse;
        /// <summary>
        /// 轴脉冲 脉冲/毫米
        /// </summary>
        public double AxisPulse
        {
            get { return this.m_AxisPulse; }
            set { SetProperty(ref this.m_AxisPulse, value); }
        }
        private double m_AxisPositiveLimit;
        /// <summary>
        /// 正极限
        /// </summary>
        public double AxisPositiveLimit
        {
            get { return this.m_AxisPositiveLimit; }
            set { SetProperty(ref this.m_AxisPositiveLimit, value); }
        }
        private double m_AxisNegativeLimit;
        /// <summary>
        /// 负极限
        /// </summary>
        public double AxisNegativeLimit
        {
            get { return this.m_AxisNegativeLimit; }
            set { SetProperty(ref this.m_AxisNegativeLimit, value); }
        }
        private bool m_IsDisplayMainPos;
        /// <summary>
        /// 是否在主页显示坐标：true-启用；false-关闭；
        /// </summary>
        public bool IsDisplayMainPos
        {
            get { return this.m_IsDisplayMainPos; }
            set { SetProperty(ref this.m_IsDisplayMainPos, value); }
        }
        private int m_LimitMode;
        /// <summary>
        /// 限位模式：0：正负限位都无效； 1: 正限位无效，负限位有效；  2：正限位有效，负限位无效；  3:正负限位都有效；
        /// </summary>
        public int LimitMode
        {
            get { return this.m_LimitMode; }
            set { SetProperty(ref this.m_LimitMode, value); }
        }
        private bool m_IsEnableMotorReverse;
        /// <summary>
        /// 是否启用电机反向：true-启用；false-关闭；
        /// </summary>
        public bool IsEnableMotorReverse
        {
            get { return this.m_IsEnableMotorReverse; }
            set { SetProperty(ref this.m_IsEnableMotorReverse, value); }
        }
        private bool m_IsEnableEncoderReverse;
        /// <summary>
        /// 是否启用编码器取反：true-启用；false-关闭；
        /// </summary>
        public bool IsEnableEncoderReverse
        {
            get { return this.m_IsEnableEncoderReverse; }
            set { SetProperty(ref this.m_IsEnableEncoderReverse, value); }
        }
        private bool m_IsEnableAlarmEnable;
        /// <summary>
        /// 是否启用报警使能：true-启用；false-关闭；
        /// </summary>
        public bool IsEnableAlarmEnable
        {
            get { return this.m_IsEnableAlarmEnable; }
            set { SetProperty(ref this.m_IsEnableAlarmEnable, value); }
        }
        private bool m_IsEnableServoEnable;
        /// <summary>
        /// 是否启用伺服使能：true-启用；false-关闭；
        /// </summary>
        public bool IsEnableServoEnable
        {
            get { return this.m_IsEnableServoEnable; }
            set { SetProperty(ref this.m_IsEnableServoEnable, value); }
        }
        private int m_OriginEffectiveLevel=1;
        /// <summary>
        /// 原点有效电平：1-高电平；2-低电平；
        /// </summary>
        public int OriginEffectiveLevel
        {
            get { return this.m_OriginEffectiveLevel; }
            set { SetProperty(ref this.m_OriginEffectiveLevel, value); }
        }
        private int m_PositiveLimitEffectiveLevel=1;
        /// <summary>
        /// 正限位有效电平：1-高电平；2-低电平；
        /// </summary>
        public int PositiveLimitEffectiveLevel
        {
            get { return this.m_PositiveLimitEffectiveLevel; }
            set { SetProperty(ref this.m_PositiveLimitEffectiveLevel, value); }
        }
        private int m_NegativeLimitEffectiveLevel=1;
        /// <summary>
        /// 负限位有效电平：1-高电平；2-低电平；
        /// </summary>
        public int NegativeLimitEffectiveLevel
        {
            get { return this.m_NegativeLimitEffectiveLevel; }
            set { SetProperty(ref this.m_NegativeLimitEffectiveLevel, value); }
        }
        private int m_AlarmEffectiveLevel=1;
        /// <summary>
        /// 报警信号有效电平：1-高电平；2-低电平；
        /// </summary>
        public int AlarmEffectiveLevel
        {
            get { return this.m_AlarmEffectiveLevel; }
            set { SetProperty(ref this.m_AlarmEffectiveLevel, value); }
        }
        private int m_ServoEffectiveLevel=1;
        /// <summary>
        /// 伺服使能有效电平：1-高电平；2-低电平；
        /// </summary>
        public int ServoEffectiveLevel
        {
            get { return this.m_ServoEffectiveLevel; }
            set { SetProperty(ref this.m_ServoEffectiveLevel, value); }
        }

        private AxisParameter m_AxisParameter;
        /// <summary>
        /// 轴参数
        /// </summary>
        public AxisParameter AxisParameter
        {
            get { return this.m_AxisParameter; }
            set { SetProperty(ref this.m_AxisParameter, value); }
        }
    }

    /// <summary>
    /// 轴参数
    /// </summary>
    [Serializable]
    public class AxisParameter
    {
        /// <summary>
        /// 轴编号用于与控制交互
        /// </summary>
        public short AxisIndex { get; set; }

        /// <summary>
        /// 轴名称
        /// </summary>
        public string AxisName { get; set; }

        /// <summary>
        /// 最大归零速度
        /// </summary>
        public double MaxHomeSpeed { get; set; }

        /// <summary>
        /// 归零加速度
        /// </summary>
        public double HomeAccSpeed { get; set; }

        /// <summary>
        /// 平滑时间ms
        /// </summary>
        public short SmoothTime { get; set; }

        /// <summary>
        /// 平滑系数。取值范围：[0, 1)。
        /// </summary>
        public double Smooth { get; set; }

        /// <summary>
        /// 起始速度
        /// </summary>
        public double StartSpeed { get; set; }

        /// <summary>
        /// 最大速度
        /// </summary>
        public double MaxSpeed { get; set; }

        /// <summary>
        /// 加速度
        /// </summary>
        public double AccSpeed { get; set; }

        /// <summary>
        /// 减速度
        /// </summary>
        public double DeceSpeed { get; set; }

        /// <summary>
        /// Joe运行速度
        /// </summary>
        public double JoeSpeed { get; set; }

        /// <summary>
        /// 加速度
        /// </summary>
        public double JoeAccSpeed { get; set; }

        /// <summary>
        /// 减速度
        /// </summary>
        public double JoeDeceSpeed { get; set; }

        /// <summary>
        /// 直线插补速度
        /// </summary>
        public double LineRuninSpeed { get; set; }

        /// <summary>
        /// 直线插补加速度
        /// </summary>
        public double LineRuninAccSpeed { get; set; }

        /// <summary>
        /// 直线插补最大速度
        /// </summary>
        public double LineRuninMaxSpeed { get; set; }

        /// <summary>
        /// 圆弧插补速度
        /// </summary>
        public double ArcRuninSpeed { get; set; }

        /// <summary>
        /// 圆弧插补加速度
        /// </summary>
        public double ArcRuninAccSpeed { get; set; }

        /// <summary>
        /// 圆弧插补最大速度
        /// </summary>
        public double ArcRuninMaxSpeed { get; set; }

        /// <summary>
        /// 原点IO
        /// </summary>
        public int OriginIOKey { get; set; } = 0;

        /// <summary>
        /// 正极限IO
        /// </summary>
        public int FwdInIOKey { get; set; } = 0;

        /// <summary>
        /// 负极限IO
        /// </summary>
        public int RevInIOKey { get; set; } = 0;

        /// <summary>
        /// 报警IO
        /// </summary>
        public int AlmInIOKey { get; set; }

        /// <summary>
        /// 使能IO
        /// </summary>
        public int EnableIOKey { get; set; }

    }
}
