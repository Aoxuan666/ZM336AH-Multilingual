using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.CPK
{
    public class CPKParam: INotifyPropertyChanged
    {
        #region 私有字段（属性的底层存储）
        private string _measureCount;
        private string _precision;
        private string _companyName;
        private string _cpkAssessmentCriteria;
        private string _grabImageCount;
        private string _ccd_Timer;
        private string _character;
        private string _industryTitle;
        private string _approvingAuthority;
        private string _measurementPersonnel;
        private bool _cpk_Left;
        private bool _cpk_Right;
        private bool _cpk;
        private bool _cmk;
        private bool _entryFactory;
        private bool _generalInvestigation;
        private bool _maintain;
        #endregion

        #region 公开属性（带属性变更通知）
        /// <summary>
        /// 测量次数
        /// </summary>
        public string MeasureCount
        {
            get => _measureCount;
            set
            {
                _measureCount = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 精度
        /// </summary>
        public string Precision
        {
            get => _precision;
            set
            {
                _precision = value;
                OnPropertyChanged(); // 通知UI更新
            }
        }

        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName
        {
            get => _companyName;
            set
            {
                _companyName = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// CPK评估标准
        /// </summary>
        public string CpkAssessmentCriteria
        {
            get => _cpkAssessmentCriteria;
            set
            {
                _cpkAssessmentCriteria = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 取图次数
        /// </summary>
        public string GrabImageCount
        {
            get => _grabImageCount;
            set
            {
                _grabImageCount = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// CCD对位稳定时间
        /// </summary>
        public string CCD_Timer
        {
            get => _ccd_Timer;
            set
            {
                _ccd_Timer = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 特性
        /// </summary>
        public string Character
        {
            get => _character;
            set
            {
                _character = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string IndustryTitle
        {
            get => _industryTitle;
            set
            {
                _industryTitle = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 批准主管
        /// </summary>
        public string ApprovingAuthority
        {
            get => _approvingAuthority;
            set
            {
                _approvingAuthority = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 测定人员
        /// </summary>
        public string MeasurementPersonnel
        {
            get => _measurementPersonnel;
            set
            {
                _measurementPersonnel = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中左边
        /// </summary>
        public bool CPK_Left
        {
            get => _cpk_Left;
            set
            {
                _cpk_Left = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中右边
        /// </summary>
        public bool CPK_Right
        {
            get => _cpk_Right;
            set
            {
                _cpk_Right = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中CPK
        /// </summary>
        public bool CPK
        {
            get => _cpk;
            set
            {
                _cpk = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中CMK
        /// </summary>
        public bool CMK
        {
            get => _cmk;
            set
            {
                _cmk = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中入厂
        /// </summary>
        public bool EntryFactory
        {
            get => _entryFactory;
            set
            {
                _entryFactory = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中普查
        /// </summary>
        public bool GeneralInvestigation
        {
            get => _generalInvestigation;
            set
            {
                _generalInvestigation = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 选中维修
        /// </summary>
        public bool Maintain
        {
            get => _maintain;
            set
            {
                _maintain = value;
                OnPropertyChanged();
            }
        }

        private double _progressValue;

        //进度条
        public double ProgressValue
        {
            get => _progressValue;
            set
            {
                _progressValue = value;
                OnPropertyChanged(); // 通知UI更新
            }
        }

        private string _progressNum;

        //进度值
        public string ProgressNum
        {
            get => _progressNum;
            set
            {
                _progressNum = value;
                OnPropertyChanged(); // 通知UI更新
            }
        }

        public string deviceType { get; set; } = "分板机";
        #endregion

        #region 属性变更通知实现
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 触发属性变更通知
        /// </summary>
        /// <param name="propertyName">属性名（自动获取）</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
