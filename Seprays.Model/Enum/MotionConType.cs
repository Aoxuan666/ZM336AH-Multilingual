using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum
{
    /// <summary>
    /// 控制卡类型
    /// </summary>
    public enum MotionConType
    {
        /// <summary>
        /// 总线
        /// </summary>
        EtherCAT,
        /// <summary>
        /// 脉冲
        /// </summary>
        Pulse,
        /// <summary>
        /// PCI
        /// </summary>
        PCI,
    }
}
