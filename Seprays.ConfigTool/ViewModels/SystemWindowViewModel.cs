using Seprays.Model.Localization;
using Prism.Commands;
using Prism.Mvvm;
using Seprays.Model;
using Seprays.Model.Enum;
using Seprays.Model.IOManage;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Serialization;

namespace Seprays.ConfigTool.ViewModels
{

    public class SystemWindowViewModel : BindableBase
    {
        private string xmlFilePath = "SystemManagement.xml";
        public SystemWindowViewModel()
        {
            foreach (DevicesType device in Enum.GetValues(typeof(DevicesType)))
            {
                m_DeviceTypeList.Add(device);
            }
            foreach (DeviceCamreaType camera in Enum.GetValues(typeof(DeviceCamreaType)))
            {
                m_CameraTypeList.Add(camera);
            }
            foreach (MotionConType motionCon in Enum.GetValues(typeof(MotionConType)))
            {
                m_MotionConTypeList.Add(motionCon);
            }
            foreach (DeviceMotionType motion in Enum.GetValues(typeof(DeviceMotionType)))
            {
                m_MotionTypeList.Add(motion);
            }
            foreach (SpindleController sp in Enum.GetValues(typeof(SpindleController)))
            {
                m_Spindle.Add(sp);
            }
            foreach (DeviceVisionType vision in Enum.GetValues(typeof(DeviceVisionType)))
            {
                m_VisionTypeList.Add(vision);
            }
            foreach (MesType mes in Enum.GetValues(typeof(MesType)))
            {
                m_MesTypeList.Add(mes);
            }
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlFilePath);

                management = DESerializer<DeviceManagement>(xmlDoc.InnerXml);
                if(String.IsNullOrEmpty(management.LeftProjPath))
                {
                    management.LeftProjPath = @"D:\ProjFile-L\";
                }
                if (String.IsNullOrEmpty(management.RightProjPath))
                {
                    management.RightProjPath = @"D:\ProjFile-R\";
                }
            }
            catch
            {
                management = new DeviceManagement() ;
                management.deviceType = DevicesType.ZM300N;
                management.camreaType = Model.Enum.DeviceCamreaType.DH;
                management.Fingerprint = false;
                management.motionType = Model.Enum.DeviceMotionType.ZM;
                management.SpindleType = SpindleController.Original;
                management.visionType = Model.DeviceVisionType.Halcon;
                management.mesType = MesType.TEST_DG_HTTPPOST;
                management.LeftProjPath = @"D:\ProjFile-L\";
                management.RightProjPath = @"D:\ProjFile-R\";
            }

        }
        private DeviceManagement management;
        /// <summary>
        ///  设备管理
        /// </summary>
        public DeviceManagement Management
        {
            get { return this.management; }
            set { SetProperty(ref this.management, value); }
        }

        //private ObservableCollection<string> m_LeftProjPath = new ObservableCollection<string>();
        ///// <summary>
        ///// 左档案路径
        ///// </summary>
        //public ObservableCollection<string> LeftProjPath
        //{
        //    get { return this.m_LeftProjPath; }
        //    set { SetProperty(ref this.m_LeftProjPath, value); }
        //}

        //private ObservableCollection<string> m_RightProjPath = new ObservableCollection<string>();
        ///// <summary>
        ///// 右档案路径
        ///// </summary>
        //public ObservableCollection<string> RightProjPath
        //{
        //    get { return this.m_RightProjPath; }
        //    set { SetProperty(ref this.m_RightProjPath, value); }
        //}

        private ObservableCollection<DevicesType> m_DeviceTypeList = new ObservableCollection<DevicesType>();
        /// <summary>
        /// 设备列表
        /// </summary>
        public ObservableCollection<DevicesType> DeviceList
        {
            get { return this.m_DeviceTypeList; }
            set { SetProperty(ref this.m_DeviceTypeList, value); }
        }

        private ObservableCollection<DeviceCamreaType> m_CameraTypeList = new ObservableCollection<DeviceCamreaType>();
        /// <summary>
        /// 相机类型
        /// </summary>
        public ObservableCollection<DeviceCamreaType> CameraTypeList
        {
            get { return this.m_CameraTypeList; }
            set { SetProperty(ref this.m_CameraTypeList, value); }
        }

        private ObservableCollection<DeviceMotionType> m_MotionTypeList = new ObservableCollection<DeviceMotionType>();
        /// <summary>
        /// 运动控制类型
        /// </summary>
        public ObservableCollection<DeviceMotionType> MotionTypeList
        {
            get { return this.m_MotionTypeList; }
            set { SetProperty(ref this.m_MotionTypeList, value); }
        }


        private ObservableCollection<MotionConType> m_MotionConTypeList = new ObservableCollection<MotionConType>();
        /// <summary>
        /// 运动控制卡连接类型
        /// </summary>
        public ObservableCollection<MotionConType> MotionConTypeList
        {
            get { return this.m_MotionConTypeList; }
            set { SetProperty(ref this.m_MotionConTypeList, value); }
        }

        private ObservableCollection<DeviceVisionType> m_VisionTypeList = new ObservableCollection<DeviceVisionType>();
        /// <summary>
        /// 视觉算法类型
        /// </summary>
        public ObservableCollection<DeviceVisionType> VisionTypeList
        {
            get { return this.m_VisionTypeList; }
            set { SetProperty(ref this.m_VisionTypeList, value); }
        }

        private ObservableCollection<SpindleController> m_Spindle = new ObservableCollection<SpindleController>();
        /// <summary>
        /// 主轴控制器类型
        /// </summary>
        public ObservableCollection<SpindleController> Spindle
        {
            get { return this.m_Spindle; }
            set { SetProperty(ref this.m_Spindle, value); }
        }

        private ObservableCollection<MesType> m_MesTypeList = new ObservableCollection<MesType>();
        /// <summary>
        /// mes类型
        /// </summary>
        public ObservableCollection<MesType> MesTypeList
        {
            get { return this.m_MesTypeList; }
            set { SetProperty(ref this.m_MesTypeList, value); }
        }
        private DelegateCommand okCmd;
        public DelegateCommand OkCmd =>
            okCmd ?? (okCmd = new DelegateCommand(ExecuteOkCmd));
        void ExecuteOkCmd()
        {
            string strxml = XmlSerialize<DeviceManagement>(Management, xmlFilePath);
            string str = Lang.T("保存成功");
            MessageBox.Show(str);
        }
        #region 方法
        public static T DESerializer<T>(string strXML) where T : class
        {
            try
            {
                using (StringReader sr = new StringReader(strXML))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(T));
                    return serializer.Deserialize(sr) as T;
                }
            }
            catch
            {
                return null;
            }
        }

        public static string XmlSerialize<T>(T obj, string strXML)
        {
            using (StringWriter sw = new StringWriter())
            {
                Type t = obj.GetType();
                XmlSerializer serializer = new XmlSerializer(obj.GetType());
                serializer.Serialize(sw, obj);
                sw.Close();
                XmlTextWriter xtw = new XmlTextWriter(strXML, Encoding.UTF8);

                serializer.Serialize(xtw, obj);
                xtw.Close();
                Thread.Sleep(100);
                return sw.ToString();
            }
        }
        #endregion

    }
}
