using Seprays.Model.Localization;
using BlankApp1.Views;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Mvvm;
using Seprays.ConfigTool.Views;
using Seprays.Model;
using Seprays.Model.Language;
using Seprays.Motion;
using Seprays.Motion.DeltaMotion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Serialization;

namespace BlankApp1.ViewModels
{


    public class MainWindowViewModel : BindableBase
    {
        IZMSeries zMSeries;
        int err;
        string xmlFilePath = "SystemIo.xml"; // XML文件路径

        private string _title = "Config";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }
        private ObservableCollection<Seprays.Model.DeviceConfig> deviceConfigList;
        /// <summary>
        ///  轴配置
        /// </summary>
        public ObservableCollection<Seprays.Model.DeviceConfig> DeviceConfigList
        {
            get { return this.deviceConfigList; }
            set { SetProperty(ref this.deviceConfigList, value); }
        }

        private ObservableCollection<Seprays.Model.AxisConfig> axisConfigList;
        /// <summary>
        ///  轴配置
        /// </summary>
        public ObservableCollection<Seprays.Model.AxisConfig> AxisConfigList
        {
            get { return this.axisConfigList; }
            set { SetProperty(ref this.axisConfigList, value); }
        }

        private ObservableCollection<IOConfig> iOConfigList;
        /// <summary>
        ///  IN口
        /// </summary>
        public ObservableCollection<IOConfig> IOConfigList
        {
            get { return this.iOConfigList; }
            set { SetProperty(ref this.iOConfigList, value); }
        }

        private ObservableCollection<IOConfig> outiOConfigList;
        /// <summary>
        ///  Out口
        /// </summary>
        public ObservableCollection<IOConfig> OutIOConfigList
        {
            get { return this.outiOConfigList; }
            set { SetProperty(ref this.outiOConfigList, value); }
        }

        private ObservableCollection<ConnectType> _connectTypeList;
        public ObservableCollection<ConnectType> ConnectTypeList
        {
            get { return this._connectTypeList; }
            set { SetProperty(ref this._connectTypeList, value); }
        }

        private ObservableCollection<IOType> _ioTypeList;
        public ObservableCollection<IOType> IOTypeList
        {
            get { return this._ioTypeList; }
            set { SetProperty(ref this._ioTypeList, value); }
        }

        private ObservableCollection<DevicesType> _deviceTypeList;
        public ObservableCollection<DevicesType> DevicesTypeList
        {
            get { return this._deviceTypeList; }
            set { SetProperty(ref this._deviceTypeList, value); }
        }


        private DevicesType _deviceSelectedItem;
        public DevicesType DeviceSelectedItem
        {
            get { return _deviceSelectedItem; }
            set
            {
                _deviceSelectedItem = value;
                ExecuteOpenFileCmd();
            }
        }

        private SystemIO system;

        public MainWindowViewModel()
        {
            //AxisConfigList.Add(new AxisConfig());
            // 将枚举值添加到项源
            IOTypeList = new ObservableCollection<IOType>(Enum.GetValues(typeof(IOType)).Cast<IOType>());
            ConnectTypeList = new ObservableCollection<ConnectType>(Enum.GetValues(typeof(ConnectType)).Cast<ConnectType>());
            DevicesTypeList = new ObservableCollection<DevicesType>(Enum.GetValues(typeof(DevicesType)).Cast<DevicesType>());
            Init();
            zMSeries = Seprays.Motion.AxisToolFactory.CreateInstance(Seprays.Motion.Interface.MotionType.ZM) as ZMMontion;
            if (zMSeries.ConnectDevices(2, "192.168.0.11", 1000, ref err))
            {
                Task.Run(() => LongRunningTask());
            }
            else
            {
                MessageBox.Show(Lang.T("连接运动控制卡失败"));
            }
            ExecuteOpenFileCmd();
        }

        private void LongRunningTask()
        {
            uint ioV=0;
            while (true)
            {
                foreach (var item in IOConfigList)
                {
                    if (item.enable)
                    {
                        zMSeries.GetInput(item.index, ref ioV, ref err);
                        if (item.reverse)
                        {
                            if (ioV == 1)
                                item.Status = false;
                            else
                                item.Status = true;
                        }
                        else
                        {
                            if (ioV == 0)
                                item.Status = false;
                            else
                                item.Status = true;
                        }
                    }
                   
                    
                }

                foreach (var item in OutIOConfigList)
                {
                    if (item.enable)
                    {
                        zMSeries.GetOutput(item.index, ref ioV, ref err);
                        if (ioV == 0)
                            item.Status = false;
                        else
                            item.Status = true;
                    }
                   
                }
                Thread.Sleep(10);
            }
        }

        private DelegateCommand<Seprays.Model.AxisConfig> editAxisCommand;
        public DelegateCommand<Seprays.Model.AxisConfig> EditAxisCommand =>
            editAxisCommand ?? (editAxisCommand = new DelegateCommand<Seprays.Model.AxisConfig>(ExecuteEditAxisCommand));
        void ExecuteEditAxisCommand(Seprays.Model.AxisConfig axisConfig)
        {
           
            frmEditAxis frmEditAxis = new frmEditAxis(axisConfig);
            if (frmEditAxis.ShowDialog() == true)
            {
               var model = frmEditAxis.DataContext as frmEditAxisViewModel;
                AxisConfigList[0] = model.AxisConfig;
            }
        }

        private DelegateCommand<IOConfig> setIOCmd;
        public DelegateCommand<IOConfig> SetIOCmd =>
            setIOCmd ?? (setIOCmd = new DelegateCommand<IOConfig>(ExecuteSetIOCmd));

        /// <summary>
        /// 设置IO
        /// </summary>
        void ExecuteSetIOCmd(IOConfig select)
        {
            err = 0;
            if (select.index!=-1 && select.enable)
            {
                if (select.Status)
                {
                    //select.Status = false;
                    zMSeries.SetOutput(select.index, 0, ref err);
                }
                else
                {
                    //select.Status = true;
                    zMSeries.SetOutput(select.index, 1, ref err);
                }
            }
            if (err !=0)
            {
               
                MessageBox.Show(Lang.T("轴参数设置失败")  + err);
            }
        }

        private DelegateCommand openFileCmd;
        public DelegateCommand OpenFileCmd =>
            openFileCmd ?? (openFileCmd = new DelegateCommand(ExecuteOpenFileCmd));

        private DelegateCommand systemCmd;
        public DelegateCommand SystemCmd =>
            systemCmd ?? (systemCmd = new DelegateCommand(ExecuteSystemCmdCmd));

        void ExecuteSystemCmdCmd()
        {
            SystemWindow systemWindow = new SystemWindow();
            if (systemWindow.ShowDialog() == true)
            {
                //var model = frmEditAxis.DataContext as frmEditAxisViewModel;
                //AxisConfigList[0] = model.AxisConfig;
            }
        }

        /// <summary>
        /// 打开
        /// </summary>
        void ExecuteOpenFileCmd()
        {
            IOConfigList.Clear();
            OutIOConfigList.Clear();
            AxisConfigList.Clear();
            DeviceConfigList.Clear();
            XmlDocument xmlDoc = new XmlDocument();
            xmlFilePath = "SystemIo.xml";
            //if (App.languageIndex == 0)
            //{
            //    xmlFilePath = "SystemIo.xml";

            //}
            //else if (App.languageIndex == 1 && File.Exists(AppDomain.CurrentDomain.BaseDirectory + "SystemIoEn.xml"))
            //{
            //    xmlFilePath = "SystemIoEn.xml";
            //}
            //else
            //{
            //    xmlFilePath = "SystemIo.xml";
            //}
            xmlDoc.Load(xmlFilePath);


            List<SystemIO> listStu = DESerializer<List<SystemIO>>(xmlDoc.InnerXml);
            bool exit = false;
            for(int i=0; i< listStu.Count;i++ )
            {
                if(listStu[i].DeviceType == _deviceSelectedItem.ToString())
                {
                    exit = true;
                    system = listStu[i];
                }
            }

            if (!exit)
            {
                Init();
                return;
            }
            if (system.Axis == null)
            {
                //AxisConfigList = new ObservableCollection<AxisConfig>();
                //// 使用反射读取Axis
                //var fields = typeof(AxisParm).GetFields();
                //foreach (var field in fields)
                //{
                //    var description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                //    AxisConfigList.Add(new AxisConfig()
                //    {
                //        Name = description
                //    });
                //}

                system.Axis = new AxisParm();
            }

            if(system.Device == null)
            {
                system.Device = new DevicesParm();
            }

            //读取in口 
            Type IOIN = system.Input.GetType();
            FieldInfo[] PropertyList = IOIN.GetFields();
            foreach (FieldInfo item in PropertyList)
            {
                string description;
                IOConfig value = (IOConfig)item.GetValue(system.Input);
                if (value == null)
                {
                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;
                                      
                    IOConfigList.Add(new IOConfig { name = description });
                }
                else
                {
                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;

                    value.name = description;


                    IOConfigList.Add(value);
                }
            }

            //读取out口
            Type INOUT = system.Output.GetType();
            PropertyList = INOUT.GetFields();
            foreach (FieldInfo item in PropertyList)
            {
                string description;
                IOConfig value = (IOConfig)item.GetValue(system.Output);
                if (value == null)
                {
                   
                    //  var description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    OutIOConfigList.Add(new IOConfig { name = description });
                }
                else
                {
                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;

                    value.name = description;

                    OutIOConfigList.Add(value);
                }
            }


            //读取Axis
            Type axis = system.Axis.GetType();
            PropertyList = axis.GetFields();
            foreach (FieldInfo item in PropertyList)
            {
                string description;
                Seprays.Model.AxisConfig value = (Seprays.Model.AxisConfig)item.GetValue(system.Axis);
                if (value == null)
                {
                    //  var description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;

                    AxisConfigList.Add(new Seprays.Model.AxisConfig { Name = description });
                }
                else
                {

                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;

                    value.Name = description;
                    AxisConfigList.Add(value);
                }
            }

            //读取硬件配置
         
            Type device = system.Device.GetType();
            PropertyList = device.GetFields();
            foreach (FieldInfo item in PropertyList)
            {
                string description;
                Seprays.Model.DeviceConfig value = (Seprays.Model.DeviceConfig)item.GetValue(system.Device);
                if (value == null)
                {
                    //  var description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    DeviceConfigList.Add(new Seprays.Model.DeviceConfig { Name = description });
                }
                else
                {
                    if (App.languageIndex == 1)
                        description = item.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = item.GetCustomAttribute<DescriptionAttribute>()?.Description;

                    value.Name = description;

                    DeviceConfigList.Add(value);
                }
            }

        }

        private DelegateCommand saveFileCmd;
        public DelegateCommand SaveFileCmd =>
            saveFileCmd ?? (saveFileCmd = new DelegateCommand(ExecuteSaveFileCmd));

        /// <summary>
        /// 保存
        /// </summary>
        void ExecuteSaveFileCmd()
        {
            string type = system.DeviceType;
            system = new SystemIO();
            system.Input = new InputIO();
            system.Output = new OutputIO();
            system.Axis = new AxisParm();
            system.Device = new DevicesParm();
            system.DeviceType = type;
            var fieldsInput = typeof(InputIO).GetFields();
            var fieldsOutput = typeof(OutputIO).GetFields();
            var fieldsAxis = typeof(AxisParm).GetFields();
            var fieldsDevices = typeof(DevicesParm).GetFields();
            for (int i = 0; i < IOConfigList.Count; i++)
            {
                // 使用反射读取
                string description = null;

                //int j = 0;
                foreach (var field in fieldsInput)
                {
                    if (App.languageIndex == 1)
                        description = field.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                   if(description==null)
                    {
                        
                      string msg = Lang.T("模块版本不正确") + ":" + "Seprays.Model.dll";
                        MessageBox.Show(msg,"Error", MessageBoxButton.OK,MessageBoxImage.Error);
                        return;
                    }

                    if (IOConfigList[i].name == null)
                    {
                        IOConfigList[i] = new IOConfig();
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Input, IOConfigList[i]);
                    }


                    if (description != null && description == IOConfigList[i].name)
                    {
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Input, IOConfigList[i]);
                        if (IOConfigList[i].enable && IOConfigList[i].index == -1)
                        {
                            string msg = Lang.T("输入配置错误") + ":" + description;

                            MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;

                        }





                    }

               

                }

               
            }


            for (int i = 0; i < OutIOConfigList.Count; i++)
            {
                // 使用反射读取
                string description = null;
              
                foreach (var field in fieldsOutput)
                {
                
                    if (App.languageIndex == 1)
                        description = field.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;

                    if (OutIOConfigList[i].name == null)
                    {
                        OutIOConfigList[i] = new IOConfig();
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Output, OutIOConfigList[i]);
                    }
                    if (description != null && description == OutIOConfigList[i].name)
                    {
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Output, OutIOConfigList[i]);
                        if (OutIOConfigList[i].enable && OutIOConfigList[i].index == -1)
                        {
                            string msg = Lang.T("输出配置错误") + ":" + description;

                            MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
               

                }

             




            }
            for (int i = 0; i < AxisConfigList.Count; i++)
            {
                // 使用反射读取
                string description = null;
                foreach (var field in fieldsAxis)
                {
                 
                    if (App.languageIndex == 1)
                        description = field.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    if (AxisConfigList[i].Name == null)
                    {
                        AxisConfigList[i] = new Seprays.Model.AxisConfig();
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Axis, AxisConfigList[i]);
                    }
                    if (description != null && description == AxisConfigList[i].Name)
                    {
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Axis, AxisConfigList[i]);
                        if (AxisConfigList[i].Enable && AxisConfigList[i].Index == -1)
                        {
                            string msg = Lang.T("轴配置错误") + ":" + description;
                            MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
              

                }




            }

            for (int i = 0; i < DeviceConfigList.Count; i++)
            {
                // 使用反射读取
                // var fields = typeof(DevicesParm).GetFields();
                string description = null;
                foreach (var field in fieldsDevices)
                {
              
                    if (App.languageIndex == 1)
                        description = field.GetCustomAttribute<DescriptionEn>()?.Description;
                    else
                        description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    if (DeviceConfigList[i].Name == null)
                    {
                        DeviceConfigList[i] = new Seprays.Model.DeviceConfig();
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Device, DeviceConfigList[i]);
                    }
                    if (description != null && description == DeviceConfigList[i].Name)
                    {
                        // 将 IOConfigList[i] 的值赋给对应的字段
                        field.SetValue(system.Device, DeviceConfigList[i]);
                        if (DeviceConfigList[i].Enable && DeviceConfigList[i].ID == -1)
                        {
                            string msg = Lang.T("硬件配置错误") + ":" + description;
                            MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                  
                }

             


            }

            XmlDocument xmlDoc = new XmlDocument();
            xmlFilePath = "SystemIo.xml";
            //if (App.languageIndex == 0)
            //{
            //    xmlFilePath = "SystemIo.xml";

                //}
                //else if (App.languageIndex == 1 && File.Exists(AppDomain.CurrentDomain.BaseDirectory + "SystemIoEn.xml"))
                //{
                //    xmlFilePath = "SystemIoEn.xml";
                //}
            //else
            //{
            //    xmlFilePath = "SystemIo.xml";
            //}
            xmlDoc.Load(xmlFilePath);
            List<SystemIO> listStu = DESerializer<List<SystemIO>>(xmlDoc.InnerXml);
            xmlDoc.RemoveAll();
            xmlDoc = null;
            bool exit = false;
            for (int i = 0; i < listStu.Count; i++)
            {
                if (listStu[i].DeviceType == system.DeviceType)
                {
                    listStu[i] = system;
                    exit = true;
                }
            }
            if (!exit)
            {
                listStu.Add(system);
            }

            //序列化
            //listStu[8] = listStu[2];
            //listStu[8].DeviceType = DevicesType.ZM336AT.ToString();
            string strxml = XmlSerialize<List<SystemIO>>(listStu, xmlFilePath);
            string str= Lang.T("保存成功");
            MessageBox.Show(str);
        }

        private void  Init ()
        {
            system = new SystemIO();
            AxisConfigList = new ObservableCollection<Seprays.Model.AxisConfig>();
            IOConfigList = new ObservableCollection<IOConfig>();
            OutIOConfigList = new ObservableCollection<IOConfig>();
            DeviceConfigList = new ObservableCollection<Seprays.Model.DeviceConfig>();
            system.DeviceType = _deviceSelectedItem.ToString();
            // 使用反射读取In口
            var fields = typeof(InputIO).GetFields();

          //  var field= typeof(InputIO).GetField("")
            foreach (var field in fields)
            {
                string description=null;
                //  var description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                if (App.languageIndex == 1)
                     description = field.GetCustomAttribute<DescriptionEn>()?.Description;
                else
                    description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                IOConfigList.Add(new IOConfig()
                {
                    name = description
                });
            }
            // 使用反射读取Out口
            fields = typeof(OutputIO).GetFields();
            foreach (var field in fields)
            {
                //  var description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                  string description=null;
                if (App.languageIndex == 1)
                    description = field.GetCustomAttribute<DescriptionEn>()?.Description;
                else
                    description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                OutIOConfigList.Add(new IOConfig()
                {
                    name = description
                });
            }

            // 使用反射读取Axis
            fields = typeof(AxisParm).GetFields();
            foreach (var field in fields)
            {

                // var description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                string description = null;
                if (App.languageIndex == 1)
                    description = field.GetCustomAttribute<DescriptionEn>()?.Description;
                else
                    description = field.GetCustomAttribute<DescriptionAttribute>()?.Description;
                AxisConfigList.Add(new Seprays.Model.AxisConfig()
                {

                    Name = description
                });
            }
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

        // 判断是否英文字母（A-Z / a-z）
      public   bool IsEnglish(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

        // 判断是否常用汉字（基本区，覆盖绝大多数场景）
       public  bool IsChinese(char c) => c >= 0x4e00 && c <= 0x9fff;

     public  bool IsAllEnglish(string text) => string.IsNullOrEmpty(text) && text.All(c => IsEnglish(c));

     public   bool IsAllChinese(string text) => !string.IsNullOrEmpty(text) && text.All(c => IsChinese(c));

   public  bool ContainsChinese(string text) => text.Any(c => IsChinese(c));





    }


}
