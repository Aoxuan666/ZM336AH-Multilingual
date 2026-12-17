using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Project
{
    public struct CPKParam
    {
        /// <summary>
        /// 左边测量次数
        /// </summary>
        public string MeasureCount;

        /// <summary>
        /// 左边精度
        /// </summary>
        public string Precision;

        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName;

        /// <summary>
        /// CPK评估标准
        /// </summary>
        public string CpkAssessmentCriteria;

        /// <summary>
        /// 左边取图次数
        /// </summary>
        public string GrayImageCount;

        /// <summary>
        /// CCD稳定时间
        /// </summary>
        public string CCD_Timer;

        /// <summary>
        /// 特性
        /// </summary>
        public string Character;

        /// <summary>
        /// 部门名称
        /// </summary>
        public string IndustryTitle;

        /// <summary>
        /// 批准主管
        /// </summary>
        public string ApprovingAuthority;

        /// <summary>
        /// 测定人员
        /// </summary>
        public string MeasurementPersonnel;




        /// <summary>
        /// 选中左边
        /// </summary>
        public bool CPK_Left;

        /// <summary>
        /// 选中右边
        /// </summary>
        public bool CPK_Right;

        /// <summary>
        /// 选中CPK
        /// </summary>
        public bool CPK;

        /// <summary>
        /// 选中CMK
        /// </summary>
        public bool CMK;

        /// <summary>
        /// 选中入厂
        /// </summary>
        public bool EntryFactory;
        /// <summary>
        /// 选中普查
        /// </summary>
        public bool GeneralInvestigation;

        /// <summary>
        /// 选中维修
        /// </summary>
        public bool Maintain;
    }
}
