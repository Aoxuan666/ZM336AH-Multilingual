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
    /// 主轴型号
    /// </summary>
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum SpindleModel
    {
        [Description("4033-AC-01")]
        AC_01,
        [Description("4033-AC-02")]
        AC_02,
        [Description("4033-DC-02")]
        DC_02,
        [Description("4033-DC-02_NT")]
        DC_02_NT,
        [Description("6045-DC-03")]
        DC_03,
        [Description("4041-AC-01")]
        AC_4041_01,
    }
}
