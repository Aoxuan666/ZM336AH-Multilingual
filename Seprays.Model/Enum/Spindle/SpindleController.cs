using Seprays.Apparatus;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    /// <summary>
    /// 主轴控制器类型
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum SpindleController
    {
        [Description("SycoTec")]
        Original,
        [Description("Seprays")]
        Seprays,
        //[Description("Servo")]
        //Servo,
        //[Description("Adlee4426")]
        //Adlee4426,
        [Description("Sycotec4330")]
        Sycotec4330,
        //[Description("Seprays3030T")]
        //Seprays3030T,
        //[Description("SepraysAnalog")]
        //SepraysAnalog,
        [Description("SepraysBD50")]
        SepraysBD50,
        [Description("SepraysKM14")]
        SepraysKM14,
    }
}
