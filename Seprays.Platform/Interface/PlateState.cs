using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Platform
{
    public enum CoverState
    {
        Open,
        Close,
        Unknow,
    }
    public enum PlatPos
    {
        SafePos,
        Workpos,
        ChangeToolPos,
        MaterialPos,
        Unknow,
    }
    public enum PlatState
    {
        /// <summary>
        /// 空闲
        /// </summary>
        Idel,
        /// <summary>
        /// 入料完成
        /// </summary>
        Material,
        /// <summary>
        /// 切割完成
        /// </summary>
        Complete,

        /// <summary>
        /// 运行中
        /// </summary>
        Run,
        HomeRun,
        UnKnow,
        Error,
    }
  
}
