using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting.Interface
{
    /// <summary>
    /// 目前为换刀时使用 用于中间结束自动换刀
    /// </summary>
    public enum EventReturnType
    {
        True,
        False,
        Turn,
        End,
    }
}
