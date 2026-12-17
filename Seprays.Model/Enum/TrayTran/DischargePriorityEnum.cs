using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum.TrayTran
{
    /// <summary>
    /// 出料优先级
    /// </summary>
    public enum DischargePriorityEnum : int
    {
        /// <summary>
        /// 出料优先
        /// </summary>
        DISCHARGE_FIRST = 0,
        /// <summary>
        /// 废料优先
        /// </summary>
        WASTE_FIRST = 1
    }
}
