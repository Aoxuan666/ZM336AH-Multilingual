using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum.PcbBoard
{
    /// <summary>
    /// 分板机产品状态枚举
    /// </summary>
    public enum SeparatorProductState
    {
        /// <summary>
        /// 初始状态 / 无状态
        /// </summary>
        NONE = 0,

        /// <summary>
        /// 入料
        /// </summary>
        LOADING = 1,

        /// <summary>
        /// 待取料
        /// </summary>
        WAITING_PICK = 2,

        /// <summary>
        /// 取料
        /// </summary>
        PICKING = 3,

        /// <summary>
        /// 入料待置料（上料完成，等待放置到位）
        /// </summary>
        LOADING_WAIT_PLACE = 4,

        /// <summary>
        /// 入料置料（上料放置完成）
        /// </summary>
        LOADING_PLACED = 5,

        /// <summary>
        /// 待切割
        /// </summary>
        WAITING_CUT = 6,

        /// <summary>
        /// 测高
        /// </summary>
        HEIGHT_MEASURING = 7,

        /// <summary>
        /// 扫码
        /// </summary>
        SCANNING_BARCODE = 8,

        /// <summary>
        /// 切割
        /// </summary>
        CUTTING = 9,

        /// <summary>
        /// 待出料（切割完成后等待出料）
        /// </summary>
        WAITING_UNLOAD_AFTER_CUT = 10,

        /// <summary>
        /// 出料待置料（等待下料放置到位）
        /// </summary>
        UNLOAD_WAIT_PLACE = 11,

        /// <summary>
        /// 出料置料（下料放置完成）
        /// </summary>
        UNLOAD_PLACED = 12,

        /// <summary>
        /// 待出料（置料完成后等待出料）
        /// </summary>
        WAITING_UNLOAD_AFTER_PLACE = 13,

        /// <summary>
        /// 出料
        /// </summary>
        UNLOADED = 14
    }
}
