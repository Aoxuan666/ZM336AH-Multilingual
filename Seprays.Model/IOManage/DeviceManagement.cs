using Seprays.Model.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Seprays.Model.IOManage
{
    /// <summary>
    /// 设备功能配置管理
    /// </summary>
    public  class DeviceManagement
    {

        private static string fileName = "SystemManagement.xml";
        /// <summary>
        /// 设备名称
        /// </summary>
        public DevicesType deviceType { get; set; }
        /// <summary>
        /// 是否开启指纹
        /// </summary>
        public bool Fingerprint { get; set; }

        /// <summary>
        /// 主轴控制器类型
        /// </summary>
        public SpindleController SpindleType { get; set; }

        /// <summary>
        /// 相机类型
        /// </summary>
        public DeviceCamreaType  camreaType { get; set; }

        /// <summary>
        /// 运动控制类型
        /// </summary>
        public DeviceMotionType motionType { get; set; }

        /// <summary>
        /// 视觉库类型
        /// </summary>
        public DeviceVisionType visionType { get; set; }

        /// <summary>
        /// Mes 厂家
        /// </summary>
        public MesType mesType { get; set; }

        /// <summary>
        /// 左档案默认路径
        /// </summary>
        public string LeftProjPath { get; set; }

        /// <summary>
        /// 右档案默认路径
        /// </summary>
        public string RightProjPath { get; set; }

        /// <summary>
        /// 是否启用PLC
        /// </summary>
        public bool EnablePLC { get; set; }

        /// <summary>
        /// 控制卡类型
        /// </summary>
        public MotionConType ConType { get; set; }

        #region 方法

        public static DeviceManagement LoadFile( )
        {
            DeviceManagement device = new DeviceManagement();
            try
            {
                string path = System.AppDomain.CurrentDomain.BaseDirectory + fileName;
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(path);
                device = DESerializer<DeviceManagement>(xmlDoc.InnerXml);
            }
            catch
            {
                device = new DeviceManagement();
                device.deviceType = DevicesType.ZM300N;
                device.camreaType = Model.Enum.DeviceCamreaType.DH;
                device.Fingerprint = false;
                device.motionType = Model.Enum.DeviceMotionType.ZM;
                device.SpindleType = SpindleController.Original;
                device.visionType = Model.DeviceVisionType.Halcon;
            }
            return device;
        }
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
