using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Seprays.Model.Language;
namespace Seprays.Cutting.Interface
{
    public enum CutTaskState
    {
        /// <summary>
        /// 待命中
        /// </summary>
        [Description("待命中")]
        [DescriptionEn("Ready")]
        IDEL,

        /// <summary>
        /// 切割前(扫码、测高等)
        /// </summary>
        [Description("切割前")]
        [DescriptionEn("BeforeCutting")]
        BEFORERUN,

        /// <summary>
        /// 切割中
        /// </summary>
        [Description("切割中")]
        [DescriptionEn("Cutting")]
        RUN,

        /// <summary>
        /// MARK点查找中
        /// </summary>
        [Description("MARK点查找中")]
        [DescriptionEn("MARK Searching..")]
        MARK,

        /// <summary>
        /// 断刀检测中
        /// </summary>
        [Description("断刀检测中")]
        [DescriptionEn("knife break detecting ")]
        DETECTING,

        /// <summary>
        /// 切割完成
        /// </summary>
        [Description("切割完成")]
        [DescriptionEn("cut finish")]
        COMPLETED,

        /// <summary>
        /// 断刀检测中
        /// </summary>
        [Description("断刀检测中")]
        [DescriptionEn("knife break detecting ")]
        CHECKING,

        /// <summary>
        /// 断刀检测完成
        /// </summary>
        [Description("断刀检测完成")]
        [DescriptionEn("knife break detect finish ")]
        CHECKD,

        /// <summary>
        /// 开始换刀
        /// </summary>
        [Description("开始换刀")]
        [DescriptionEn("start change knife  ")]
        CHANGSTART,

        /// <summary>
        /// 换刀中
        /// </summary>
        [Description("换刀中")]
        [DescriptionEn("changing knife  ")]
        CHANGING,

        /// <summary>
        /// 换刀完成
        /// </summary>
        [Description("换刀完成")]
        [DescriptionEn("change knife finish ")]
        CHANG_COMPLETED,

        /// <summary>
        ///异常中
        /// </summary>
        [Description("异常中")]
        [DescriptionEn("In Abnormal Conditions ")]
        ERR,
    }
}
