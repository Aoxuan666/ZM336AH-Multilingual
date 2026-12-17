using Newtonsoft.Json;
using Prism.Commands;
using Prism.Mvvm;
using Seprays.Motion.DeltaMotion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace BlankApp1.ViewModels
{
    class frmEditAxisViewModel : BindableBase
    {

        private Seprays.Model.AxisConfig oldAxisConfig;
        /// <summary>
        /// 取消时引用
        /// </summary>
        public Seprays.Model.AxisConfig OldAxisConfig
        {
            get { return oldAxisConfig; }
            set { SetProperty(ref oldAxisConfig, value); }
        }

        private Seprays.Model.AxisConfig axisConfig;
        /// <summary>
        /// 保存时引用
        /// </summary>
        public Seprays.Model.AxisConfig AxisConfig
        {
            get { return axisConfig; }
            set { SetProperty(ref axisConfig, value); }
        }
        public frmEditAxisViewModel(Seprays.Model.AxisConfig axisConfig)
        {

            InitBasics();
            // 使用 JSON 序列化实现深拷贝
            OldAxisConfig = JsonConvert.DeserializeObject<Seprays.Model.AxisConfig>(JsonConvert.SerializeObject(axisConfig));
            AxisConfig = axisConfig;
        }

        private ObservableCollection<string> m_AxisList=new ObservableCollection<string>();
        /// <summary>
        /// 轴列表
        /// </summary>
        public ObservableCollection<string> AxisList
        {
            get { return this.m_AxisList; }
            set { SetProperty(ref this.m_AxisList, value); }
        }

        private ObservableCollection<string> m_LimitModeList = new ObservableCollection<string>();
        /// <summary>
        /// 限位模式列表
        /// </summary>
        public ObservableCollection<string> LimitModeList
        {
            get { return this.m_LimitModeList; }
            set { SetProperty(ref this.m_LimitModeList, value); }
        }

        public void InitBasics()
        {
            foreach (var item in AxisBasics.Axis_Items)
            {
                AxisList.Add(item);
            }
            foreach (var item in AxisBasics.LimitMode_Item)
            {
                LimitModeList.Add(item);
            }
        }

        private DelegateCommand okCmd;
        public DelegateCommand OkCmd =>
            okCmd ?? (okCmd = new DelegateCommand(ExecuteOkCmd));
        void ExecuteOkCmd()
        {
            
        }
    }
}
