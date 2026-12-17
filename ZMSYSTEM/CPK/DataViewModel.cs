using Seprays.Model.Localization;
using Prism.DryIoc;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Text;
using ZMSYSTEM.CPK;

namespace ZMQX.CPK
{
    public class ViewModelBase : INotifyPropertyChanged 
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class DataViewModel: ViewModelBase
    {
        private CPKParam _cpkParam;
        public CPKParam cpkParam
        {
            get => _cpkParam;
            set
            {
                _cpkParam = value;
                OnPropertyChanged(); // 通知UI更新
            }
        }

        public DataViewModel()
        {
            cpkParam = new CPKParam
            {
                CPK = true,
                CPK_Left = true,
                EntryFactory = true,
                CompanyName= Lang.T("东莞市智茂自动化设备有限公司"),
                CpkAssessmentCriteria="1.67",
                Character = Lang.T("对位两点轴间距"),
                IndustryTitle = Lang.T("生产部门"),
                ProgressValue = 0,
                ProgressNum ="0/100"
            };
        }
        
        public string[] Zh_CnColIndexCPK = new string[] { "总样本数", "上规格", "标准值", "下规格", "平均值", "最大值",
            "最小值", "+3Sigma", "-3Sigma", "STDEV", "CPK", "CP", "CPU", "CPL" };
        public string[] Zh_CnColIndexCMK = new string[] { "总样本数", "上规格", "标准值", "下规格", "平均值", "最大值",
            "最小值", "+3Sigma", "-3Sigma", "STDEV", "CMK", "CM", "CMU", "CML" };
        public string[] EnColIndexCPK = new string[] { "Total sample size", "Upper specification", "Standard values", "Lower specification", "Mean value", "Maximum",
            "Least value", "+3Sigma", "-3Sigma", "STDEV", "CPK", "CP", "CPU", "CPL" };
        public string[] EnColIndexCMK = new string[] { "Total sample size", "Upper specification", "Standard values", "Lower specification", "Mean value", "Maximum",
            "Least value", "+3Sigma", "-3Sigma", "STDEV",  "CMK", "CM", "CMU", "CML" };

        public ObservableCollection<DataSource> CpkSource { get; } = new ObservableCollection<DataSource>();

        public ObservableCollection<DataResult> CpkResult { get; } = new ObservableCollection<DataResult>();
    }

    public class DataSource
    {
        public string ID { get; set; }
        public double CurrentX { get; set; }
        public double CurrentY { get; set; }
        public double BaseX { get; set; }
        public double BaseY { get; set; }
        public double X_Distance { get; set; }
        public double Y_Distance { get; set; }

    }

    public class DataResult
    {
        public string Project { get; set; }
        public float X_Distance { get; set; }
        public float Y_Distance { get; set; }
    }
}
