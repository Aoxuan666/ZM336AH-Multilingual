using Seprays.Core.Control;
using Seprays.Model.Language;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace Seprays.Model
{

    [XmlTypeAttribute(AnonymousType = true)]
    public class SystemIO
    {
        public string DeviceType { get; set; }
        public DevicesParm Device { get; set; }
        public AxisParm Axis { get; set; }
        public InputIO Input { get; set; }
        public OutputIO Output { get; set; }
        public static int Language = 0;
        public static List<SystemIO> LoadFile()
        {
            try
            {
              
                string path = System.AppDomain.CurrentDomain.BaseDirectory + "SystemIo.xml";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(path);
                List<SystemIO> listStu = DESerializer<List<SystemIO>>(xmlDoc.InnerXml);
                xmlDoc.RemoveAll();
                xmlDoc = null;
                return listStu;
            }
            catch (Exception ex)
            {
                MessageWindow.ShowDialog(ex.Message, MessageButton.Yes);
            }
            return null;
        }

       





        public static SystemIO LoadFile(string deviceType)
        {
            try
            {
                string path = System.AppDomain.CurrentDomain.BaseDirectory + "SystemIo.xml";
                //if (Language==0)
                //  path = System.AppDomain.CurrentDomain.BaseDirectory + "SystemIo.xml";
                //else if (Language == 1)
                //    path = System.AppDomain.CurrentDomain.BaseDirectory + "SystemIoEn.xml";
                //else
                //    path = System.AppDomain.CurrentDomain.BaseDirectory + "SystemIo.xml";
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(path);
                List<SystemIO> listStu = DESerializer<List<SystemIO>>(xmlDoc.InnerXml);
                for (int i = 0; i < listStu.Count; i++)
                {
                    if (listStu[i].DeviceType == deviceType)
                        return listStu[i];
                }
                xmlDoc.RemoveAll();
                xmlDoc = null;
                return null;
            }
            catch (Exception ex)
            {
                MessageWindow.ShowDialog(ex.Message, MessageButton.Yes);
            }
            return null;
        }

        public static bool Save(SystemIO system)
        {
            string path = System.AppDomain.CurrentDomain.BaseDirectory + "SystemIo.xml";
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(path);
            List<SystemIO> listStu = DESerializer<List<SystemIO>>(xmlDoc.InnerXml);
            xmlDoc.RemoveAll();
            xmlDoc = null;
            for (int i = 0; i < listStu.Count; i++)
            {
                if (listStu[i].DeviceType == system.DeviceType)
                    listStu[i] = system;
            }
            //序列化
            string strxml = XmlSerialize<List<SystemIO>>(listStu);
            if (strxml != null) return true;

            return false;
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
            catch (Exception ex)
            {
                MessageWindow.ShowDialog(ex.Message, MessageButton.Yes);
                return null;
            }
        }
        public static string XmlSerialize<T>(T obj)
        {
            try
            {
                using (StringWriter sw = new StringWriter())
                {
                    string path = System.AppDomain.CurrentDomain.BaseDirectory + "SystemIo.xml";
                    Type t = obj.GetType();
                    XmlSerializer serializer = new XmlSerializer(obj.GetType());
                    serializer.Serialize(sw, obj);
                    sw.Close();
                    XmlTextWriter xtw = new XmlTextWriter(path, Encoding.UTF8);

                    serializer.Serialize(xtw, obj);
                    xtw.Close();
                    Thread.Sleep(100);
                    return sw.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageWindow.ShowDialog(ex.Message, MessageButton.Yes);
                return null;
            }
        }
    }

    [XmlTypeAttribute(AnonymousType = true)]
    public class DevicesParm
    {
        /// <summary>
        /// 相机1
        /// </summary>
        [Description("相机1")]
        [DescriptionEn("Camera One")]
        public DeviceConfig CameraOne;
        /// <summary>
        /// 相机2
        /// </summary>
        [Description("相机2")]
        [DescriptionEn("Camera Two")]
        public DeviceConfig CameraTwo;

        /// <summary>
        /// 相机3
        /// </summary>
        [Description("移载相机")]
        [DescriptionEn("Camera Three")]
        public DeviceConfig CameraThree;

        
    }


    [XmlTypeAttribute(AnonymousType = true)]
    public class AxisParm
    {
        /// <summary>
        /// 切割X轴
        /// </summary>
        [Description("切割X轴")]
        [DescriptionEn("Axis X")]
        public AxisConfig iAxisX;
        /// <summary>
        /// 切割Z轴
        /// </summary>
        [Description("切割Z轴")]
        [DescriptionEn("Axis Z")]
        public AxisConfig iAxisZ;

        /// <summary>
        /// 平台Y1轴
        /// </summary>
        [Description("平台Y1轴")]
        [DescriptionEn("Axis Y1")]
        public AxisConfig iAxisY1;

        /// <summary>
        /// 平台Y2轴
        /// </summary>
        [Description("平台Y2轴")]
        [DescriptionEn("Axis Y2")]
        public AxisConfig iAxisY2;

        /// <summary>
        /// 切割R轴
        /// </summary>
        [Description("切割R轴")]
        [DescriptionEn("Axis R")]
        public AxisConfig iAxisR;

        /// <summary>
        /// 切割X2轴
        /// </summary>
        [Description("切割X2轴")]
        [DescriptionEn("Axis X2")]
        public AxisConfig iAxisX2;

        /// <summary>
        /// 切割Z2轴
        /// </summary>
        [Description("切割Z2轴")]
        [DescriptionEn("Axis Z2")]
        public AxisConfig iAxisZ2;


        /// <summary>
        /// 锯片主轴
        /// </summary>
        [Description("锯片主轴")]
        [DescriptionEn("Axis S")]
        public AxisConfig iAxisS;

        /// <summary>
        /// 移载X轴
        /// </summary>
        [Description("移载X轴")]
        [DescriptionEn("Axis MX")]
        public AxisConfig iAxisMX;

        /// <summary>
        /// 移载Y轴
        /// </summary>
        [Description("移载Y轴")]
        [DescriptionEn("Axis MY")]
        public AxisConfig iAxisMY;

        /// <summary>
        /// 移载Z轴
        /// </summary>
        [Description("移载Z轴")]
        [DescriptionEn("Axis MZ")]
        public AxisConfig iAxisMZ;

        /// <summary>
        /// 移载R轴
        /// </summary>
        [Description("移载R轴")]
        [DescriptionEn("Axis MR")]
        public AxisConfig iAxisMR;

        /// <summary>
        /// 移载X2轴
        /// </summary>
        [Description("移载X2轴")]
        [DescriptionEn("Axis MX2")]
        public AxisConfig iAxisMX2;

        /// <summary>
        /// 移载Z2轴
        /// </summary>
        [Description("移载MZ2轴")]
        [DescriptionEn("Axis MZ2")]
        public AxisConfig iAxisMZ2;

        /// <summary>
        /// 移载夹爪轴
        /// </summary>
        [Description("移载夹爪轴")]
        [DescriptionEn("Axis CJ")]
        public AxisConfig iAxisCJ;

        /// <summary>
        /// 出料拉带X轴
        /// </summary>
        [Description("出料拉带X轴")]
        [DescriptionEn("Axis OX")]
        public AxisConfig iAxisOX;

        /// <summary>
        /// 出料调宽Y轴
        /// </summary>
        [Description("出料调宽Y轴")]
        [DescriptionEn("Axis OY")]
        public AxisConfig iAxisOY;

        /// <summary>
        /// 进料拉带X轴
        /// </summary>
        [Description("进料拉带X轴")]
        [DescriptionEn("Axis IX")]
        public AxisConfig iAxisIX;

        /// <summary>
        /// 进料拉带X2轴
        /// </summary>
        [Description("进料拉带X2轴")]
        [DescriptionEn("Axis IX2")]
        public AxisConfig iAxisIX2;

        /// <summary>
        /// 进料调宽Y轴
        /// </summary>
        [Description("进料调宽Y轴")]
        [DescriptionEn("Axis IY")]
        public AxisConfig iAxisIY;

        /// <summary>
        /// 出料平台轴
        /// </summary>
        [Description("出料平台轴")]
        [DescriptionEn("Axis OP")]
        public AxisConfig iAxisOP;

        /// <summary>
        /// 废料拉带轴
        /// </summary>
        [Description("废料拉带轴")]
        [DescriptionEn("Axis WX")]
        public AxisConfig iAxisWX;
        /// <summary>
        /// NG拉带轴
        /// </summary>
        [Description("NG拉带轴")]
        [DescriptionEn("Axis NG")]
        public AxisConfig iAxisNG;
        /// <summary>
        /// NG-X拉带轴
        /// </summary>
        [Description("NG-X拉带轴")]
        [DescriptionEn("Axis NX")]
        public AxisConfig iAxisNX;

        /// <summary>
        /// 回流轨道轴
        /// </summary>
        [Description("回流轨道轴")]
        [DescriptionEn("Axis RF")]
        public AxisConfig iAxisRF;

    }

    [XmlTypeAttribute(AnonymousType = true)]
    public class InputIO
    {
        /// <summary>
        /// 切割X轴正限位
        /// </summary>
        [Description("切割X轴正限位")]
        [DescriptionEn("Axis X FwdIn")]
        public IOConfig FwdInX;

        /// <summary>
        /// 切割X轴负限位
        /// </summary>
        [Description("切割X轴负限位")]
        [DescriptionEn("Axis X RevIn")]
        public IOConfig RevInX;

        /// <summary>
        /// 左台板Y正限位
        /// </summary>
        [Description("左台板Y正限位")]
        [DescriptionEn("Axis Y1 FwdIn")]
        public IOConfig FwdInY1;

        /// <summary>
        /// 左台板Y负限位
        /// </summary>
        [Description("左台板Y负限位")]
        [DescriptionEn("Axis Y1 RevIn")]
        public IOConfig RevInY1;

        /// <summary>
        /// FwdInZ
        /// </summary>
        [Description("切割Z轴正限位")]
        [DescriptionEn("Axis Z FwdIn")]
        public IOConfig FwdInZ;

        /// <summary>
        ///切割Z轴负限位
        /// </summary>
        [Description("切割Z轴负限位")]
        [DescriptionEn("Axis Z RevIn")]
        public IOConfig RevInZ;

        /// <summary>
        /// 右台板Y正限位
        /// </summary>
        [Description("右台板Y正限位")]
        [DescriptionEn("Axis Y2 FwdIn")]
        public IOConfig FwdInY2;

        /// <summary>
        /// 右台板Y负限位
        /// </summary>
        [Description("右台板Y负限位")]
        [DescriptionEn("Axis Y2 RevIn")]
        public IOConfig RevInY2;

        /// <summary>
        /// 切割X2正限位
        /// </summary>
        [Description("切割X2正限位")]
        [DescriptionEn("Axis X2 FwdIn")]
        public IOConfig FwdInX2;

        /// <summary>
        /// 切割X2负限位
        /// </summary>
        [Description("切割X2负限位")]
        [DescriptionEn("Axis X2 RevIn")]
        public IOConfig RevInX2;
               
        /// <summary>
        /// 切割Z2正限位
        /// </summary>
        [Description("切割Z2正限位")]
        [DescriptionEn("Axis Z2 FwdIn")]
        public IOConfig FwdInZ2;

        /// <summary>
        /// 切割Z2负限位
        /// </summary>
        [Description("切割Z2负限位")]
        [DescriptionEn("Axis Z2 RevIn")]
        public IOConfig RevInZ2;

        /// <summary>
        /// 切割X轴原点
        /// </summary>
        [Description("切割X轴原点")]
        [DescriptionEn("Axis X DatumIn")]
        public IOConfig DatumInX;

        /// <summary>
        /// 左台板Y轴原点
        /// </summary>
        [Description("左台板Y轴原点")]
        [DescriptionEn("Axis Y1 DatumIn")]
        public IOConfig DatumInY1;

        /// <summary>
        /// 切割Z轴原点
        /// </summary>
        [Description("切割Z轴原点")]
        [DescriptionEn("Axis Z DatumIn")]
        public IOConfig DatumInZ;

        /// <summary>
        /// 右台板Y轴原点
        /// </summary>
        [Description("右台板Y轴原点")]
        [DescriptionEn("Axis Y2 DatumIn")]
        public IOConfig DatumInY2;

        /// <summary>
        /// 切割X2轴原点
        /// </summary>
        [Description("切割X2轴原点")]
        [DescriptionEn("Axis X2 DatumIn")]
        public IOConfig DatumInX2;

        /// <summary>
        /// 切割Z2轴原点
        /// </summary>
        [Description("切割Z2轴原点")]
        [DescriptionEn("Axis Z2 DatumIn")]
        public IOConfig DatumInZ2;

        /// <summary>
        /// 出料平台轴原点
        /// </summary>
        [Description("出料平台轴原点")]
        [DescriptionEn("Axis OP DatumIn")]
        public IOConfig DatumInOP;
        /// <summary>
        /// 左台板按钮
        /// </summary>
        [Description("左台板按钮")]
        [DescriptionEn("Left Plat Button")]
        public IOConfig LeftPlatBtn;

        /// <summary>
        /// 右台板按钮
        /// </summary>
        [Description("右台板按钮")]
        [DescriptionEn("Right Plat Button")]
        public IOConfig RightPlatBtn;

        /// <summary>
        /// 启动
        /// </summary>
        [Description("启动")]
        [DescriptionEn("Start")]
        public IOConfig Start;

        /// <summary>
        /// 暂停
        /// </summary>
        [Description("暂停")]
        [DescriptionEn("Pause")]
        public IOConfig Pause;

        /// <summary>
        /// 停止
        /// </summary>
        [Description("停止")]
        [DescriptionEn("Stop")]
        public IOConfig Stop;

        /// <summary>
        /// 正面急停(左)
        /// </summary>
        [Description("正面急停(左)")]
        [DescriptionEn("Left Front Emergency")]
        public IOConfig Emerg1;

        /// <summary>
        /// 背面急停(左)
        /// </summary>
        [Description("背面急停(左)")]
        [DescriptionEn("Left Back Emergency")]
        public IOConfig Emerg2;

        /// <summary>
        /// 正面急停(右)
        /// </summary>
        [Description("正面急停(右)")]
        [DescriptionEn("Right Front Emergency")]
        public IOConfig Emerg3;

        /// <summary>
        /// 背面急停(右)
        /// </summary>
        [Description("背面急停(右)")]
        [DescriptionEn("Right Back Emergency")]
        public IOConfig Emerg4;

        /// <summary>
        /// 切割R轴原点
        /// </summary>
        [Description("切割R轴原点")]
        [DescriptionEn("Axis R DatumIn")]
        public IOConfig DatumInR;

        /// <summary>
        /// 切割R轴正限位
        /// </summary>
        [Description("切割R轴正限位")]
        [DescriptionEn("Axis R FwdIn")]
        public IOConfig FwdInR;

        /// <summary>
        /// 切割R轴负限位
        /// </summary>
        [Description("切割R轴负限位")]
        [DescriptionEn("Axis R RevIn")]
        public IOConfig RevInR;


        /// <summary>
        /// 出料平台轴正限位
        /// </summary>
        [Description("出料平台轴正限位")]
        [DescriptionEn("Axis OP FwdIn")]
        public IOConfig FwdInOP;

        /// <summary>
        /// 出料平台轴负限位
        /// </summary>
        [Description("出料平台轴负限位")]
        [DescriptionEn("Axis OP RevIn")]
        public IOConfig RevInOP;

        /// <summary>
        /// 正面安全门
        /// </summary>
        [Description("正面安全门")]
        [DescriptionEn("Front SafeDoor")]
        public IOConfig SafeDoor1;

        /// <summary>
        /// 背面左安全门
        /// </summary>
        [Description("背面左安全门")]
        [DescriptionEn("Left Back SafeDoor")]
        public IOConfig SafeDoor2;

        /// <summary>
        /// 背面右安全门
        /// </summary>
        [Description("背面右安全门")]
        [DescriptionEn("Right Back SafeDoor")]
        public IOConfig SafeDoor3;

        /// <summary>
        /// 侧面安全门左
        /// </summary>
        [Description("侧面安全门左")]
        [DescriptionEn("Left Side SafeDoor")]
        public IOConfig SafeDoor4;

        /// <summary>
        /// 侧面安全门右
        /// </summary>
        [Description("侧面安全门右")]
        [DescriptionEn("Right Side SafeDoor")]
        public IOConfig SafeDoor5;

        /// <summary>
        /// 前电箱安全门
        /// </summary>
        [Description("前电箱安全门")]
        [DescriptionEn("Front electrical cabinet safety door")]
        public IOConfig SafeDoor6;

        /// <summary>
        /// 正面右安全门
        /// </summary>
        [Description("正面右安全门")]
        [DescriptionEn("Right Front SafeDoor")]
        public IOConfig SafeDoor7;

        /// <summary>
        /// 切割X轴ALM
        /// </summary>
        [Description("切割X轴ALM")]
        [DescriptionEn("Axis X Alarm")]
        public IOConfig AlmX;

        /// <summary>
        /// 左台板YALM
        /// </summary>
        [Description("左台板YALM")]
        [DescriptionEn("Axis Y1 Alarm")]
        public IOConfig AlmY1;

        /// <summary>
        /// 切割Z轴ALM
        /// </summary>
        [Description("切割Z轴ALM")]
        [DescriptionEn("Axis Z Alarm")]
        public IOConfig AlmZ;

        /// <summary>
        /// 移栽X轴ALM
        /// </summary>
        [Description("移栽X轴ALM")]
        [DescriptionEn("Axis MX Alarm")]
        public IOConfig AlmMX;

        /// <summary>
        /// 移载Z轴ALM
        /// </summary>
        [Description("移载Z轴ALM")]
        [DescriptionEn("Axis MZ Alarm")]
        public IOConfig AlmMZ;

        /// <summary>
        /// 右台板YALM
        /// </summary>
        [Description("右台板YALM")]
        [DescriptionEn("Axis Y2 Alarm")]
        public IOConfig AlmY2;

        /// <summary>
        /// 右切割X轴ALM
        /// </summary>
        [Description("右切割X轴ALM")]
        [DescriptionEn("Axis X2 Alarm")]
        public IOConfig AlmX2;

        /// <summary>
        /// 右切割Z轴ALM
        /// </summary>
        [Description("右切割Z轴ALM")]
        [DescriptionEn("Axis Z2 Alarm")]
        public IOConfig AlmZ2;

        /// <summary>
        /// 移载Y轴ALM
        /// </summary>
        [Description("移载Y轴ALM")]
        [DescriptionEn("Axis MY Alarm")]
        public IOConfig AlmMY;

        /// <summary>
        /// 入料轨道IX轴ALM
        /// </summary>
        [Description("入料轨道IX轴ALM")]
        [DescriptionEn("Axis IX Alarm")]
        public IOConfig AlmIX;
        /// <summary>
        /// 入料轨道调宽IY轴ALM
        /// </summary>
        [Description("入料轨道调宽IY轴ALM")]
        [DescriptionEn("Axis IY Alarm")]
        public IOConfig AlmIY;
        /// <summary>
        /// 出料轨道OX轴ALM
        /// </summary>
        [Description("出料轨道OX轴ALM")]
        [DescriptionEn("Axis OX Alarm")]
        public IOConfig AlmOX;
        /// <summary>
        /// 出料轨道调宽OY轴ALM
        /// </summary>
        [Description("出料轨道调宽OY轴ALM")]
        [DescriptionEn("Axis OY Alarm")]
        public IOConfig AlmOY;
        /// <summary>
        /// 废料拉带WX轴ALM
        /// </summary>
        [Description("废料拉带WX轴ALM")]
        [DescriptionEn("Axis WX Alarm")]
        public IOConfig AlmWX;

        /// <summary>
        /// 移载R轴ALM
        /// </summary>
        [Description("移载R轴ALM")]
        [DescriptionEn("Axis MR Alarm")]
        public IOConfig AlmMR;

        /// <summary>
        /// 切割R轴ALM
        /// </summary>
        [Description("切割R轴ALM")]
        [DescriptionEn("Axis R Alarm")]
        public IOConfig AlmR;
        /// <summary>
        /// 移载夹爪轴ALM
        /// </summary>
        [Description("移载夹爪轴ALM")]
        [DescriptionEn("Axis CJ Alarm")]
        public IOConfig AlmCJ;
        /// <summary>
        /// 左治具夹紧气缸检测
        /// </summary>
        [Description("左治具上下气缸降")]
        [DescriptionEn("Left FixCyl Down")]
        public IOConfig FixCylDnPos1;
        /// <summary>
        /// 右治具夹紧气缸检测
        /// </summary>
        [Description("右治具上下气缸降")]
        [DescriptionEn("Right FixCyl Down")]
        public IOConfig FixCylDnPos2;

        [Description("左治具上下气缸升")]
        [DescriptionEn("Left FixCyl Up")]
        public IOConfig FixCylUpPos1;
        /// <summary>
        /// 右治具夹紧气缸检测
        /// </summary>
        [Description("右治具上下气缸升")]
        [DescriptionEn("Right FixCyl Up")]
        public IOConfig FixCylUpPos2;


        /// <summary>
        /// 左台板升降气缸上升
        /// </summary>
        [Description("左台板升降气缸上升")]
        [DescriptionEn("Left Cover Up")]
        public IOConfig CoverUp;

        /// <summary>
        /// 左台板升降气缸下降
        /// </summary>
        [Description("左台板升降气缸下降")]
        [DescriptionEn("Left Cover Down")]
        public IOConfig CoverDown;

        /// <summary>
        /// 左台板脱盖气缸关盖
        /// </summary>
        [Description("左台板脱盖气缸关盖")]
        [DescriptionEn("Left Cover Close")]
        public IOConfig CoverClose;

        /// <summary>
        /// 左台板脱盖气缸开盖
        /// </summary>
        [Description("左台板脱盖气缸开盖")]
        [DescriptionEn("Left Cover Open")]
        public IOConfig CoverOpen;

        /// <summary>
        /// 右台板升降气缸上升
        /// </summary>
        [Description("右台板升降气缸上升")]
        [DescriptionEn("Right Cover Up")]
        public IOConfig CoverUp2;

        /// <summary>
        /// 右台板升降气缸下降
        /// </summary>
        [Description("右台板升降气缸下降")]
        [DescriptionEn("Right Cover Down")]
        public IOConfig CoverDown2;

        /// <summary>
        /// 右台板脱盖气缸关盖
        /// </summary>
        [Description("右台板脱盖气缸关盖")]
        [DescriptionEn("Right Cover Close")]
        public IOConfig CoverClose2;

        /// <summary>
        /// 右台板脱盖气缸开盖
        /// </summary>
        [Description("右台板脱盖气缸开盖")]
        [DescriptionEn("Right Cover Open")]
        public IOConfig CoverOpen2;

        /// <summary>
        /// 集尘转接气缸打开(左)
        /// </summary>
        [Description("集尘转接气缸打开(左)")]
        [DescriptionEn("DustCollector Open Left")]
        public IOConfig DustCollectorOpen;

        /// <summary>
        /// 集尘转接气缸关闭(左)
        /// </summary>
        [Description("集尘转接气缸关闭(左)")]
        [DescriptionEn("DustCollector Close Left")]
        public IOConfig DustCollectorClose;

        /// <summary>
        /// 集尘转接气缸打开(右)
        /// </summary>
        [Description("集尘转接气缸打开(右)")]
        [DescriptionEn("DustCollector Open Right")]
        public IOConfig DustCollectorOpen2;

        /// <summary>
        /// 集尘转接气缸关闭(右)
        /// </summary>
        [Description("集尘转接气缸关闭(右)")]
        [DescriptionEn("DustCollector Close Left")]
        public IOConfig DustCollectorClose2;

        /// <summary>
        /// 上吸尘转接气缸打开(左)
        /// </summary>
        [Description("上吸尘转接气缸打开(左)")]
        [DescriptionEn("Up DustCollector Open Left")]
        public IOConfig Up_DustCollectorOpen;

        /// <summary>
        /// 上吸尘转接气缸关闭(左)
        /// </summary>
        [Description("上吸尘转接气缸关闭(左)")]
        [DescriptionEn("Up DustCollector Close Left")]
        public IOConfig Up_DustCollectorClose;

        /// <summary>
        /// SpindleAlarm
        /// </summary>
        [Description("主轴报警")]
        [DescriptionEn("Spindle Alarm")]
        public IOConfig SpindleAlarm;

        /// <summary>
        /// 主轴2报警
        /// </summary>
        [Description("主轴2报警")]
        [DescriptionEn("Spindle2 Alarm")]
        public IOConfig SpindleAlarm2;

        /// <summary>
        /// SpindleCheck
        /// </summary>
        [Description("主轴检测")]
        [DescriptionEn("Spindle Check")]
        public IOConfig SpindleCheck;

        /// <summary>
        /// 主轴转速到达检测1
        /// </summary>
        [Description("主轴转速到达检测1")]
        [DescriptionEn("Spindle Speed Check 1")]
        public IOConfig SpindleSpeedCheck1;

        /// <summary>
        /// SpindleCheck
        /// </summary>
        [Description("主轴检测2")]
        [DescriptionEn("Spindle Check 2")]
        public IOConfig SpindleCheck2;

        /// <summary>
        /// 主轴转速到达检测2
        /// </summary>
        [Description("主轴转速到达检测2")]
        [DescriptionEn("Spindle Speed Check 2")]
        public IOConfig SpindleSpeedCheck2;

        /// <summary>
        /// 集尘器负压检测信号
        /// </summary>
        [Description("集尘器负压检测信号")]
        [DescriptionEn("DustCollector Check")]
        public IOConfig DustCollectorCheck;

        /// <summary>
        /// 集尘器负压检测信号2
        /// </summary>
        [Description("集尘器负压检测信号2")]
        [DescriptionEn("DustCollector Check 2")]
        public IOConfig DustCollectorCheck2;

        /// <summary>
        /// R轴夹紧气缸松开检测
        /// </summary>
        [Description("R轴夹紧气缸松开检测")]
        [DescriptionEn("R Cylinder Release")]
        public IOConfig RCylinderRelease;

        /// <summary>
        /// R轴夹紧气缸夹紧检测
        /// </summary>
        [Description("R轴夹紧气缸夹紧检测")]
        [DescriptionEn("R Cylinder Clamping")]
        public IOConfig RCylinderClamping;

        /// <summary>
        /// 激光测高检测
        /// </summary>
        [Description("激光测高检测")]
        [DescriptionEn("Lase Height")]
        public IOConfig LaseHeight;

        /// <summary>
        /// 主气压检测信号
        /// </summary>
        [Description("主气压检测信号")]
        [DescriptionEn("AirPressure")]
        public IOConfig AirPressure;

        /// <summary>
        /// 吸尘器负压检测
        /// </summary>
        [Description("吸尘器负压检测1")]
        [DescriptionEn("Negative Pressure")]
        public IOConfig NegativePressure;
        /// <summary>
        /// 吸尘器负压检测
        /// </summary>
        [Description("吸尘器负压检测2")]
        [DescriptionEn("Negative Pressure 2")]
        public IOConfig NegativePressure2;

        /// <summary>
        /// 产品放好检测
        /// </summary>
        [Description("产品放好检测")]
        [DescriptionEn("Product Placement")]
        public IOConfig ProductPlacement;

        /// <summary>
        /// 左台板吸真空
        /// </summary>    
        [Description("左台板吸真空")]
        [DescriptionEn("Left Platform Vacuum")]
        public IOConfig LeftPlatformVacuum;

        /// <summary>
        /// 右台板吸真空
        /// </summary>
        [Description("右台板吸真空")]
        [DescriptionEn("Right Platform Vacuum")]
        public IOConfig RightPlatformVacuum;
        /// <summary>
        /// 左台板破真空
        /// </summary>
        [Description("左台板破真空")]
        [DescriptionEn("Left Platform Vacuum Breaks")]
        public IOConfig LeftPlatformVacuumBreaks;

        /// <summary>
        /// 右台板吸真空
        /// </summary>
        [Description("右台板破真空")]
        [DescriptionEn("Right Platform Vacuum Breaks")]
        public IOConfig RightPlatformVacuumBreaks;

        /// <summary>
        /// 左台板上吸尘气缸打开(上下)
        /// </summary>    
        [Description("左台板上吸尘气缸打开(上下)")]
        [DescriptionEn("Left Up Cylinder Open")]
        public IOConfig LeftUpCylinderOpen;

        /// <summary>
        /// 左台板上吸尘气缸关闭(上下)
        /// </summary>    
        [Description("左台板上吸尘气缸关闭(上下)")]
        [DescriptionEn("Left Up Cylinder Close")]
        public IOConfig LeftUpCylinderClose;

        /// <summary>
        /// 右台板上吸尘气缸打开(上下)
        /// </summary>
        [Description("右台板上吸尘气缸打开(上下)")]
        [DescriptionEn("Right Up Cylinder Open")]
        public IOConfig RightUpCylinderOpen;

        /// <summary>
        /// 右台板上吸尘气缸关闭(上下)
        /// </summary>
        [Description("右台板上吸尘气缸关闭(上下)")]
        [DescriptionEn("Right Up Cylinder Close")]
        public IOConfig RightUpCylinderClose;

        /// <summary>
        /// 左台板下吸尘气缸打开(上下)
        /// </summary>
        [Description("左台板下吸尘气缸打开(上下)")]
        [DescriptionEn("Left Down Cylinder Open")]
        public IOConfig LeftDownCylinderOpen;

        /// <summary>
        /// 左台板下吸尘气缸关闭(上下)
        /// </summary>
        [Description("左台板下吸尘气缸关闭(上下)")]
        [DescriptionEn("Left Down Cylinder Close")]
        public IOConfig LeftDownCylinderClose;

        /// <summary>
        /// 右台板下吸尘气缸打开(上下)
        /// </summary>
        [Description("右台板下吸尘气缸打开(上下)")]
        [DescriptionEn("Right Down Cylinder Open")]
        public IOConfig RightDownCylinderOpen;

        /// <summary>
        /// 右台板下吸尘气缸关闭(上下)
        /// </summary>
        [Description("右台板下吸尘气缸关闭(上下)")]
        [DescriptionEn("Right Down Cylinder Close")]
        public IOConfig RightDownCylinderClose;


        /// <summary>
        /// 取板边真空吸合检测
        /// </summary>
        [Description("取板边真空吸合检测")]
        [DescriptionEn("Take Board")]
        public IOConfig TakeBoard;

        /// <summary>
        /// 移载取板1检测
        /// </summary>
        [Description("移载取板1检测")]
        [DescriptionEn("Take Pcb Check 1")]
        public IOConfig TakePcb1;

        /// <summary>
        /// 移载取板2检测
        /// </summary>
        [Description("移载取板2检测")]
        [DescriptionEn("Take Pcb Check 2")]
        public IOConfig TakePcb2;

        /// <summary>
        ///移载取板3检测
        /// </summary>
        [Description("移载取板3检测")]
        [DescriptionEn("Take Pcb Check 3")]
        public IOConfig TakePcb3;

        /// <summary>
        ///移载取板4检测
        /// </summary>
        [Description("移载取板4检测")]
        [DescriptionEn("Take Pcb Check 4")]
        public IOConfig TakePcb4;
        /// <summary>
        ///移载取板5检测
        /// </summary>
        [Description("移载取板5检测")]
        [DescriptionEn("Take Pcb Check 5")]
        public IOConfig TakePcb5;

        /// <summary>
        ///移载取板6检测
        /// </summary>
        [Description("移载取板6检测")]
        [DescriptionEn("Take Pcb Check 6")]
        public IOConfig TakePcb6;

        /// <summary>
        ///移载取板7检测
        /// </summary>
        [Description("移载取板7检测")]
        [DescriptionEn("Take Pcb Check 7")]
        public IOConfig TakePcb7;



        /// <summary>
        /// 移载出板1检测
        /// </summary>
        [Description("移载出板1检测")]
        [DescriptionEn("Push Pcb Check 1")]
        public IOConfig PushPcb1;

        /// <summary>
        /// 移载出板2检测
        /// </summary>
        [Description("移载出板2检测")]
        [DescriptionEn("Push Pcb Check 2")]
        public IOConfig PushPcb2;

        /// <summary>
        ///移载出板3检测
        /// </summary>
        [Description("移载出板3检测")]
        [DescriptionEn("Push Pcb Check 3")]
        public IOConfig PushPcb3;

        /// <summary>
        ///移载出板4检测
        /// </summary>
        [Description("移载出板4检测")]
        [DescriptionEn("Push Pcb Check 4")]     
        public IOConfig PushPcb4;


        /// <summary>
        /// 移载置板检测1
        /// </summary>
        [Description("移载置板检测1")]
        [DescriptionEn("Board Detection 1")]
        public IOConfig Palletize1;

        /// <summary>
        /// 移载置板检测2
        /// </summary>
        [Description("移载置板检测2")]
        [DescriptionEn("Board Detection 2")]
        public IOConfig Palletize2;

        /// <summary>
        /// 移载置板检测3
        /// </summary>
        [Description("移载置板检测3")]
        [DescriptionEn("Board Detection 3")]
        public IOConfig Palletize3;

        /// <summary>
        /// 移载置板检测4
        /// </summary>
        [Description("移载置板检测4")]
        [DescriptionEn("Board Detection 4")]
        public IOConfig Palletize4;

        /// <summary>
        /// 左台板铣刀外径检测
        /// </summary>
        [Description("左台板铣刀外径检测")]
        [DescriptionEn("Left Cutter Check")]
        public IOConfig LeftCutterCheck;

        /// <summary>
        /// 右台板铣刀外径检测
        /// </summary>
        [Description("右台板铣刀外径检测")]
        [DescriptionEn("Right Cutter Check")]
        public IOConfig RightCutterCheck;

        /// <summary>
        /// 切割铣刀有无检测
        /// </summary>
        [Description("切割铣刀有无检测")]
        [DescriptionEn("Cutter Check")]
        public IOConfig CutterCheck;

        /// <summary>
        /// 切割铣刀有无检测2
        /// </summary>
        [Description("切割铣刀有无检测2")]
        [DescriptionEn("Cutter Check 2")]
        public IOConfig CutterCheck2;

        /// <summary>
        /// 左安全光栅
        /// </summary>
        [Description("左安全光栅")]
        [DescriptionEn("Left Grating")]
        public IOConfig LeftGrating;

        /// <summary>
        /// 右安全光栅
        /// </summary>
        [Description("右安全光栅")]
        [DescriptionEn("Right Grating")]
        public IOConfig RightGrating;

        /// <summary>
        /// 在线前安全光栅
        /// </summary>
        [Description("在线前安全光栅")]
        [DescriptionEn("Right Grating")]
        public IOConfig OnLineGrating;

        /// <summary>
        /// 移载X轴正限位
        /// </summary>
        [Description("移载X轴正限位")]
        [DescriptionEn("Axis MX FwdIn")]
        public IOConfig FwdInMX;

        /// <summary>
        /// 移载X轴负限位
        /// </summary>
        [Description("移载X轴负限位")]
        [DescriptionEn("Axis MX RevIn")]
        public IOConfig RevInMX;

        /// <summary>
        /// 移载Z轴正限位
        /// </summary>
        [Description("移载Z轴正限位")]
        [DescriptionEn("Axis MZ FwdIn")]
        public IOConfig FwdInMZ;

        /// <summary>
        /// 移载Z轴负限位
        /// </summary>
        [Description("移载Z轴负限位")]
        [DescriptionEn("Axis MZ RevIn")]
        public IOConfig RevInMZ;
        /// <summary>
        /// 移载X2轴正限位
        /// </summary>
        [Description("移载X2轴正限位")]
        [DescriptionEn("Axis MX2 FwdIn")]
        public IOConfig FwdInMX2;

        /// <summary>
        /// 移载X2轴负限位
        /// </summary>
        [Description("移载X2轴负限位")]
        [DescriptionEn("Axis MX2 RevIn")]
        public IOConfig RevInMX2;

        /// <summary>
        /// 移载Z2轴正限位
        /// </summary>
        [Description("移载Z2轴正限位")]
        [DescriptionEn("Axis MZ2 FwdIn")]
        public IOConfig FwdInMZ2;

        /// <summary>
        /// 移载Z2轴负限位
        /// </summary>
        [Description("移载Z2轴负限位")]
        [DescriptionEn("Axis MZ2 RevIn")]
        public IOConfig RevInMZ2;

        /// <summary>
        ///移载Y轴正限位
        /// </summary>
        [Description("移载Y轴正限位")]
        [DescriptionEn("Axis MY FwdIn")]
        public IOConfig FwdInMY;

        /// <summary>
        /// 移载Y轴负限位
        /// </summary>
        [Description("移载Y轴负限位")]
        [DescriptionEn("Axis MY RevIn")]
        public IOConfig RevInMY;

        /// <summary>
        /// 入料拉带IX轴正限位
        /// </summary>
        [Description("入料拉带IX轴正限位")]
        [DescriptionEn("Axis IX FwdIn")]
        public IOConfig FwdInIX;

        /// <summary>
        /// 入料拉带IX轴负限位
        /// </summary>
        [Description("入料拉带IX轴负限位")]
        [DescriptionEn("Axis IX RevIn")]
        public IOConfig RevInIX;

        /// <summary>
        /// 入料拉带IX2轴正限位
        /// </summary>
        [Description("入料拉带IX2轴正限位")]
        [DescriptionEn("Axis IX2 FwdIn")]
        public IOConfig FwdInIX2;

        /// <summary>
        /// 入料拉带IX2轴负限位
        /// </summary>
        [Description("入料拉带IX2轴负限位")]
        [DescriptionEn("Axis IX2 RevIn")]
        public IOConfig RevInIX2;

        /// <summary>
        /// 入料调宽IY轴正限位
        /// </summary>
        [Description("入料调宽IY轴正限位")]
        [DescriptionEn("Axis IY FwdIn")]
        public IOConfig FwdInIY;

        /// <summary>
        /// 入料调宽IY轴负限位
        /// </summary>
        [Description("入料调宽IY轴负限位")]
        [DescriptionEn("Axis IY RevIn")]
        public IOConfig RevInIY;

        /// <summary>
        /// 出料拉带OX轴正限位
        /// </summary>
        [Description("出料拉带OX轴正限位")]
        [DescriptionEn("Axis OX FwdIn")]
        public IOConfig FwdInOX;

        /// <summary>
        /// 出料拉带OX轴负限位
        /// </summary>
        [Description("出料拉带OX轴负限位")]
        [DescriptionEn("Axis OX RevIn")]
        public IOConfig RevInOX;

        /// <summary>
        /// 出料调宽OY轴正限位
        /// </summary>
        [Description("出料调宽OY轴正限位")]
        [DescriptionEn("Axis OY FwdIn")]
        public IOConfig FwdInOY;

        /// <summary>
        /// 出料调宽IY轴负限位
        /// </summary>
        [Description("出料调宽OY轴负限位")]
        [DescriptionEn("Axis OY RevIn")]
        public IOConfig RevInOY;

        /// <summary>
        /// 废料拉带WX轴正限位
        /// </summary>
        [Description("废料拉带WX轴正限位")]
        [DescriptionEn("Axis WX FwdIn")]
        public IOConfig FwdInWX;

        /// <summary>
        /// 废料拉带WX轴负限位
        /// </summary>
        [Description("废料拉带WX轴负限位")]
        [DescriptionEn("Axis WX RevIn")]
        public IOConfig RevInWX;

        /// <summary>
        /// 回流轨道RF轴正限位
        /// </summary>
        [Description("回流轨道RF轴正限位")]
        [DescriptionEn("Axis RF FwdIn")]
        public IOConfig FwdInRF;

        /// <summary>
        /// 回流轨道RF轴负限位
        /// </summary>
        [Description("回流轨道RF轴负限位")]
        [DescriptionEn("Axis RF RevIn")]
        public IOConfig RevInRF;
        /// <summary>
        /// 移载X轴原点
        /// </summary>
        [Description("移载X轴原点")]
        [DescriptionEn("Axis MX DatumIn")]
        public IOConfig DatumInMX;

        /// <summary>
        /// 移载Z轴原点
        /// </summary>
        [Description("移载Z轴原点")]
        [DescriptionEn("Axis MZ DatumIn")]
        public IOConfig DatumInMZ;

        /// <summary>
        /// 移载X2轴原点
        /// </summary>
        [Description("移载X2轴原点")]
        [DescriptionEn("Axis MX2 DatumIn")]
        public IOConfig DatumInMX2;

        /// <summary>
        /// 移载Z2轴原点
        /// </summary>
        [Description("移载Z2轴原点")]
        [DescriptionEn("Axis MZ2 DatumIn")]
        public IOConfig DatumInMZ2;

        /// <summary>
        /// 入料拉带IX轴原点
        /// </summary>
        [Description("入料拉带IX轴原点")]
        [DescriptionEn("Axis IX DatumIn")]
        public IOConfig DatumInIX;
        /// <summary>
        /// 入料拉带IX2轴原点
        /// </summary>
        [Description("入料拉带IX2轴原点")]
        [DescriptionEn("Axis IX2 DatumIn")]
        public IOConfig DatumInIX2;


        /// <summary>
        /// 入料调宽IY轴原点
        /// </summary>
        [Description("入料调宽IY轴原点")]
        [DescriptionEn("Axis IY DatumIn")]
        public IOConfig DatumInIY;

        /// <summary>
        /// 出料拉带OX轴原点
        /// </summary>
        [Description("出料拉带OX轴原点")]
        [DescriptionEn("Axis OX DatumIn")]
        public IOConfig DatumInOX;


        /// <summary>
        /// 出料调宽OY轴原点
        /// </summary>
        [Description("出料调宽OY轴原点")]
        [DescriptionEn("Axis OY DatumIn")]
        public IOConfig DatumInOY;


        /// <summary>
        /// 废料拉带WX轴原点
        /// </summary>
        [Description("废料拉带WX轴原点")]
        [DescriptionEn("Axis WX DatumIn")]
        public IOConfig DatumInWX;

        /// <summary>
        /// 回流轨道RF轴原点
        /// </summary>
        [Description("回流轨道RF轴原点")]
        [DescriptionEn("Axis RF DatumIn")]
        public IOConfig DatumInRF;

        /// <summary>
        /// 移载Y轴原点
        /// </summary>
        [Description("移载Y轴原点")]
        [DescriptionEn("Axis MY DatumIn")]
        public IOConfig DatumInMY;

        /// <summary>
        /// 移载R轴原点
        /// </summary>
        [Description("移载R轴原点")]
        [DescriptionEn("Axis MR DatumIn")]
        public IOConfig DatumInMR;

        /// <summary>
        /// 移载夹爪轴原点
        /// </summary>
        [Description("移载夹爪轴原点")]
        [DescriptionEn("Axis CJ DatumIn")]
        public IOConfig DatumInCJ;

        /// <summary>
        /// 取板气缸上升
        /// </summary>
        [Description("取板气缸上升")]
        [DescriptionEn("Pcb In Up")]
        public IOConfig PcbInUp;

        /// <summary>
        /// 取板气缸下降
        /// </summary>
        [Description("取板气缸下降")]
        [DescriptionEn("Pcb In Down")]
        public IOConfig PcbInDown;

        /// <summary>
        /// 放板气缸上升
        /// </summary>
        [Description("放板气缸上升")]
        [DescriptionEn("Pcb Out Up")]
        public IOConfig PcbOutUp;

        /// <summary>
        /// 放板气缸下降
        /// </summary>
        [Description("放板气缸下降")]
        [DescriptionEn("Pcb Out Down")]
        public IOConfig PcbOutDown;

        /// <summary>
        /// 换刀按钮左
        /// </summary>
        [Description("换刀按钮左")]
        [DescriptionEn("Tool Change")]
        public IOConfig ToolChange;

        /// <summary>
        /// 换刀按钮右
        /// </summary>
        [Description("换刀按钮右")]
        [DescriptionEn("Tool Change 2")]
        public IOConfig ToolChange2;

        /// <summary>
        /// 双主轴安全避让
        /// </summary>
        [Description("双主轴安全避让")]
        [DescriptionEn("Avoidance")]
        public IOConfig Avoidance;

        /// <summary>
        /// 中转平台感应
        /// </summary>
        [Description("中转平台感应")]
        [DescriptionEn("Transport Plat")]
        public IOConfig TransportPlat;

        /// <summary>
        /// 机械手取料完成左
        /// </summary>
        [Description("机械手取料完成左")]
        [DescriptionEn("Extraman Material Left")]
        public IOConfig ExtramanMaterialLeft;

        /// <summary>
        /// 机械手取料完成右
        /// </summary>
        [Description("机械手取料完成右")]
        [DescriptionEn("Extraman Material Right")]
        public IOConfig ExtramanMaterialRight;


        /// <summary>
        /// 双移载安全避让
        /// </summary>
        [Description("双移载安全避让")]
        [DescriptionEn("Avoidance2")]
        public IOConfig Avoidance2;

        /// <summary>
        /// 入料轨道入口感应1
        /// </summary>
        [Description("入料轨道入口感应1")]
        [DescriptionEn("Feeding Track In1")]
        public IOConfig FeedingTrackInIo;

        /// <summary>
        /// 入料轨道入口感应2
        /// </summary>
        [Description("入料轨道入口感应2")]
        [DescriptionEn("Feeding Track In2")]
        public IOConfig FeedingTrackInIo2;

        /// <summary>
        /// 入料轨道出口感应1
        /// </summary>
        [Description("入料轨道出口感应1")]
        [DescriptionEn("Feeding Track Out1")]
        public IOConfig FeedingTrackOutIo;
        /// <summary>
        /// 入料轨道出口感应2
        /// </summary>
        [Description("入料轨道出口感应2")]
        [DescriptionEn("Track export detection  sensor2")]
        public IOConfig FeedingTrackOutIo2;
        /// <summary>
        /// 入料轨道出口感应3
        /// </summary>
        [Description("入料轨道出口感应3")]
        [DescriptionEn("Track export detection  sensor3")]
        public IOConfig FeedingTrackOutIo3;

        /// <summary>
        /// 入料轨道出口感应2
        /// </summary>
        [Description("入料轨道出口双进板感应")]
        [DescriptionEn("Feeding Track Double In")]
        public IOConfig FeedingTrackOutIoDoubleIn;

        /// <summary>
        /// 出料轨道入口感应
        /// </summary>
        [Description("出料轨道入口感应")]
        [DescriptionEn("Out Track In")]
        public IOConfig OutTrackInIo;


        /// <summary>
        /// 出料轨道入口2感应
        /// </summary>
        [Description("出料轨道入口感应2")]
        [DescriptionEn("Out Track In 2")]
        public IOConfig OutTrackInIo2;




        /// <summary>
        /// 出料轨道出口感应
        /// </summary>
        [Description("出料轨道出口感应")]
        [DescriptionEn("Out Track Out")]
        public IOConfig OutTrackOutIo;

        /// <summary>
        /// 出料轨道出口感应
        /// </summary>
        [Description("出料轨道出口感应2")]
        [DescriptionEn("Out Track Out 2")]
        public IOConfig OutTrackOutIo2;



        /// <summary>
        /// 入料轨道升降气缸上升到位
        /// </summary>
        [Description("入料轨道升降气缸上升到位")]
        [DescriptionEn("PCB IN Cylinder Up")]
        public IOConfig PCB_IN_Cylinder_Up;
        /// <summary>
        /// 入料轨道升降气缸下降到位输出
        /// </summary>
        [Description("入料轨道升降气缸下降到位")]
        [DescriptionEn("PCB IN Cylinder Down")]
        public IOConfig PCB_IN_Cylinder_Down;

        /// <summary>
        /// 回流轨道入料感应
        /// </summary>
        [Description("回流轨道入料感应")]
        [DescriptionEn("Reflux IN")]
        public IOConfig RefluxIN;

        /// <summary>
        /// 回流轨道出料感应
        /// </summary>
        [Description("回流轨道出料感应")]
        [DescriptionEn("Reflux OUT")]
        public IOConfig RefluxOut;

        /// <summary>
        /// 回流轨道入料阻挡气缸上升
        /// </summary>
        [Description("回流轨道入料阻挡气缸上升")]
        [DescriptionEn("Reflux IN Cylinder Open")]
        public IOConfig Reflux_IN_Cylinder_Open;

        /// <summary>
        /// 回流轨道入料阻挡气缸下降
        /// </summary>
        [Description("回流轨道入料阻挡气缸下降")]
        [DescriptionEn("Reflux IN Cylinder Close")]
        public IOConfig Reflux_IN_Cylinder_Close;

        /// <summary>
        /// 回流轨道出料阻挡气缸上升
        /// </summary>
        [Description("回流轨道出料阻挡气缸上升")]
        [DescriptionEn("Reflux Out Cylinder Open")]
        public IOConfig Reflux_Out_Cylinder_Open;

        /// <summary>
        /// 回流轨道出料阻挡气缸下降
        /// </summary>
        [Description("回流轨道出料阻挡气缸下降")]
        [DescriptionEn("Reflux Out Cylinder Close")]
        public IOConfig Reflux_Out_Cylinder_Close;
        /// <summary>
        /// 出料气缸伸出
        /// </summary>
        [Description("出料气缸伸出")]
        [DescriptionEn("Discharge Cylinder Open")]
        public IOConfig Cylinder_Discharge_Open;
        /// <summary>
        /// 出料气缸缩回
        /// </summary>
        [Description("出料气缸缩回")]
        [DescriptionEn("Discharge Cylinder Close")]
        public IOConfig Cylinder_Discharge_Close;


        /// <summary>
        /// 出料允许
        /// </summary>
        [Description("出料允许")]
        [DescriptionEn("Push Allow")]
        public IOConfig PushAllow;

        /// <summary>
        /// 出料允许2
        /// </summary>
        [Description("出料允许2")]
        [DescriptionEn("Push Allow2")]
        public IOConfig PushAllow2;

        /// <summary>
        /// 回流轨道出料允许
        /// </summary>
        [Description("回流轨道出料允许")]
        [DescriptionEn("Reflux Push Allow")]
        public IOConfig RefluxPushAllow;

        /// <summary>
        /// 取板完成
        /// </summary>
        [Description("取板完成")]
        [DescriptionEn("Take Out")]
        public IOConfig TakeOut;


        /// <summary>
        /// 取板完成2
        /// </summary>
        [Description("取板完成2")]
        [DescriptionEn("Take Out 2")]
        public IOConfig TakeOut2;

        /// <summary>
        /// 出料轨道中间检测感应器1
        /// </summary>
        [Description("出料轨道中间感应1")]
        [DescriptionEn("Track central detection  sensor1")]
        public IOConfig Track_Central_Dete1;
        /// <summary>
        /// 出料轨道中间检测感应器2
        /// </summary>
        [Description("出料轨道中间感应2")]
        [DescriptionEn("Track central detection  sensor2")]
        public IOConfig Track_Central_Dete2;
        /// <summary>
        /// 出料轨道中间检测感应器3
        /// </summary>
        [Description("出料轨道中间感应3")]
        [DescriptionEn("Track central detection  sensor3")]
        public IOConfig Track_Central_Dete3;




        ///// <summary>
        ///// 停止完成
        ///// </summary>
        //[Description("PLC停止完成")]
        //[DescriptionEn("PLC Stop Complete")]
        //public IOConfig StopComplete_PLC;

        ///// <summary>
        ///// 复位完成
        ///// </summary>
        //[Description("复位完成")]
        //[DescriptionEn("PLC Home Complete")]
        //public IOConfig HomeComplete_PLC;

        ///// <summary>
        ///// PLC急停
        ///// </summary>
        //[Description("PLC急停")]
        //[DescriptionEn("PLC Emerg")]
        //public IOConfig Emerg_PLC;

        ///// <summary>
        ///// 出料允许1
        ///// </summary>
        //[Description("出料允许1")]
        //[DescriptionEn("Allow Out1")]
        //public IOConfig allowOut1;

        ///// <summary>
        ///// 出料允许2
        ///// </summary>
        //[Description("出料允许2")]
        //[DescriptionEn("Allow Out2")]
        //public IOConfig allowOut2;

        ///// <summary>
        ///// 请求取板
        ///// </summary>
        //[Description("请求取板")]
        //[DescriptionEn("Request Take")]
        //public IOConfig requestTake;

        ///// <summary>
        ///// 允许取板
        ///// </summary>
        //[Description("允许取板")]
        //[DescriptionEn("Allow Take")]
        //public IOConfig allowTake;

        ///// <summary>
        ///// 入料轨道升降气缸下降到位输出
        ///// </summary>
        //[Description("入料轨道升降气缸下降到位输出")]
        //[DescriptionEn("PCB IN Cylinder Down Out")]
        //public IOConfig PCB_IN_Cylinder_Down_Out;

        ///// <summary>
        ///// 入料轨道升降气缸上升到位输出
        ///// </summary>
        //[Description("入料轨道升降气缸上升到位输出")]
        //[DescriptionEn("PCB IN Cylinder Up Out")]
        //public IOConfig PCB_IN_Cylinder_Up_Out;

        /// <summary>
        /// 入料轨道阻挡气缸上升
        /// </summary>
        [Description("入料轨道阻挡气缸上升")]
        [DescriptionEn("PCB IN Blocking Cylinder Up")]
        public IOConfig PCB_IN_Blocking_Cylinder_Up;

        /// <summary>
        /// 入料轨道阻挡气缸下降
        /// </summary>
        [Description("入料轨道阻挡气缸下降")]
        [DescriptionEn("PCB IN Blocking Cylinder Down")]
        public IOConfig PCB_IN_Blocking_Cylinder_Down;

        ///// <summary>
        ///// PCB_Out_Cylinder_Shrink_Out
        ///// </summary>
        //[Description("出料拉带定位气缸缩回到位输出")]
        //[DescriptionEn("PCB Out Cylinder Shrink Out")]
        //public IOConfig PCB_Out_Cylinder_Shrink_Out;

        ///// <summary>
        ///// PCB_Out_Cylinder_Extend_Out
        ///// </summary>
        //[Description("出料拉带定位气缸伸出到位输出")]
        //[DescriptionEn("PCB Out Cylinder Extend Out")]
        //public IOConfig PCB_Out_Cylinder_Extend_Out;

        ///// <summary>
        ///// PCB_Out_Cylinder_Down_Out
        ///// </summary>
        //[Description("出料轨道升降气缸下降到位输出")]
        //[DescriptionEn("PCB Out Cylinder Down Out")]
        //public IOConfig PCB_Out_Cylinder_Down_Out;

        ///// <summary>
        ///// PCB_Out_Cylinder_Up_Out
        ///// </summary>
        //[Description("出料轨道升降气缸上升到位输出")]
        //[DescriptionEn("PCB Out Cylinder Up Out")]
        //public IOConfig PCB_Out_Cylinder_Up_Out;

        ///// <summary>
        ///// PCB_Out_Cylinder_Open_Out
        ///// </summary>
        //[Description("出料轨道升降气缸放行到位输出")]
        //[DescriptionEn("PCB Out Cylinder Open Out")]
        //public IOConfig PCB_Out_Cylinder_Open_Out;

        ///// <summary>
        ///// 出料轨道升降气缸阻挡到位输出
        ///// </summary>
        //[Description("出料轨道升降气缸阻挡到位输出")]
        //[DescriptionEn("PCB Out Cylinder Close Out")]
        //public IOConfig PCB_Out_Cylinder_Close_Out;

        ///// <summary>
        ///// 入料轨道升降气缸下降到位输入
        ///// </summary>
        //[Description("入料轨道升降气缸下降到位输入")]
        //[DescriptionEn("PCB IN Cylinder Down In")]
        //public IOConfig PCB_IN_Cylinder_Down_In;

        ///// <summary>
        ///// 入料轨道升降气缸上升到位输入
        ///// </summary>
        //[Description("入料轨道升降气缸上升到位输入")]
        //[DescriptionEn("PCB IN Cylinder Up In")]
        //public IOConfig PCB_IN_Cylinder_Up_In;

        ///// <summary>
        ///// 入料轨道升降气缸放行到位输入
        ///// </summary>
        //[Description("入料轨道升降气缸放行到位输入")]
        //[DescriptionEn("PCB IN Cylinder Open In")]
        //public IOConfig PCB_IN_Cylinder_Open_In;

        ///// <summary>
        ///// 入料轨道升降气缸阻挡到位输入
        ///// </summary>
        //[Description("入料轨道升降气缸阻挡到位输入")]
        //[DescriptionEn("PCB IN Cylinder Close In")]
        //public IOConfig PCB_IN_Cylinder_Close_In;

        ///// <summary>
        ///// 出料拉带定位气缸缩回到位输入
        ///// </summary>
        //[Description("出料拉带定位气缸缩回到位输入")]
        //[DescriptionEn("PCB Out Cylinder Shrink In")]
        //public IOConfig PCB_Out_Cylinder_Shrink_In;

        ///// <summary>
        ///// 出料拉带定位气缸伸出到位输入
        ///// </summary>
        //[Description("出料拉带定位气缸伸出到位输入")]
        //[DescriptionEn("PCB Out Cylinder Extend In")]
        //public IOConfig PCB_Out_Cylinder_Extend_In;

        ///// <summary>
        ///// 出料轨道升降气缸下降到位输入
        ///// </summary>
        //[Description("出料轨道升降气缸下降到位输入")]
        //[DescriptionEn("PCB Out Cylinder Down In")]
        //public IOConfig PCB_Out_Cylinder_Down_In;

        ///// <summary>
        ///// 出料轨道升降气缸上升到位输入
        ///// </summary>
        //[Description("出料轨道升降气缸上升到位输入")]
        //[DescriptionEn("PCB Out Cylinder Up In")]
        //public IOConfig PCB_Out_Cylinder_Up_In;

        ///// <summary>
        ///// 出料轨道升降气缸放行到位输入
        ///// </summary>
        //[Description("出料轨道升降气缸放行到位输入")]
        //[DescriptionEn("PCB Out Cylinder Open In")]
        //public IOConfig PCB_Out_Cylinder_Open_In;

        ///// <summary>
        ///// 出料轨道升降气缸阻挡到位输入
        ///// </summary>
        //[Description("出料轨道升降气缸阻挡到位输入")]
        //[DescriptionEn("PCB Out Cylinder Close In")]
        //public IOConfig PCB_Out_Cylinder_Close_In;

        ///// <summary>
        ///// 入料轨道调宽轴正限位报警
        ///// </summary>
        //[Description("入料轨道调宽轴正限位报警")]
        //[DescriptionEn("PCB IN FsLimit Alarm")]
        //public IOConfig PCB_IN_FsLimit_Alarm;

        ///// <summary>
        ///// 入料轨道调宽轴负限位报警
        ///// </summary>
        //[Description("入料轨道调宽轴负限位报警")]
        //[DescriptionEn("PCB IN RsLimit Alarm")]
        //public IOConfig PCB_IN_RsLimit_Alarm;

        ///// <summary>
        ///// 入料轨道调宽轴报警
        ///// </summary>
        //[Description("入料轨道调宽轴报警")]
        //[DescriptionEn("PCB IN Alarm")]
        //public IOConfig PCB_IN_Alarm;

        ///// <summary>
        ///// 出料轨道调宽轴正限位报警
        ///// </summary>
        //[Description("出料轨道调宽轴正限位报警")]
        //[DescriptionEn("PCB Out FsLimit Alarm")]
        //public IOConfig PCB_Out_FsLimit_Alarm;

        ///// <summary>
        ///// 出料轨道调宽轴负限位报警
        ///// </summary>
        //[Description("出料轨道调宽轴负限位报警")]
        //[DescriptionEn("PCB Out RsLimit Alarm")]
        //public IOConfig PCB_Out_RsLimit_Alarm;

        ///// <summary>
        ///// 出料轨道调宽轴报警
        ///// </summary>
        //[Description("出料轨道调宽轴报警")]
        //[DescriptionEn("PCB Out Alarm")]
        //public IOConfig PCB_Out_Alarm;

        ///// <summary>
        ///// NG拉带_X轴报警
        ///// </summary>
        //[Description("NG拉带_X轴报警")]
        //[DescriptionEn("NG Pulling X Alarm")]
        //public IOConfig NG_Pulling_X_Alarm;

        ///// <summary>
        ///// X轴正限位报警
        ///// </summary>
        //[Description("X轴正限位报警")]
        //[DescriptionEn("NG X FsLimit Alarm")]
        //public IOConfig NG_X_FsLimit_Alarm;

        ///// <summary>
        ///// X轴负限位报警
        ///// </summary>
        //[Description("X轴负限位报警")]
        //[DescriptionEn("NG X RsLimit Alarm")]
        //public IOConfig NG_X_RsLimit_Alarm;

        ///// <summary>
        ///// 入料轨道升降气缸下降未下降到位
        ///// </summary>
        //[Description("入料轨道升降气缸下降未下降到位")]
        //[DescriptionEn("PCB IN Cylinder Down Fail")]
        //public IOConfig PCB_IN_cylinder_Down_Fail;

        ///// <summary>
        ///// 入料轨道升降气缸上升未上升到位
        ///// </summary>
        //[Description("入料轨道升降气缸上升未上升到位")]
        //[DescriptionEn("PCB IN Cylinder Up Fail")]
        //public IOConfig PCB_IN_cylinder_Up_Fail;

        ///// <summary>
        ///// 入料轨道阻挡气缸放行未放行到位
        ///// </summary>
        //[Description("入料轨道阻挡气缸放行未放行到位")]
        //[DescriptionEn("PCB IN Cylinder Open Fail")]
        //public IOConfig PCB_IN_cylinder_Open_Fail;

        ///// <summary>
        ///// 入料轨道阻挡气缸阻挡未阻挡到位
        ///// </summary>
        //[Description("入料轨道阻挡气缸阻挡未阻挡到位")]
        //[DescriptionEn("PCB IN Cylinder Close Fail")]
        //public IOConfig PCB_IN_cylinder_Close_Fail;

        ///// <summary>
        ///// 出料拉带定位气缸缩回未缩回到位
        ///// </summary>
        //[Description("出料拉带定位气缸缩回未缩回到位")]
        //[DescriptionEn("PCB IN Cylinder Shrink Fail")]
        //public IOConfig PCB_IN_cylinder_Shrink_Fail;

        ///// <summary>
        ///// 出料拉带定位气缸伸出未伸出到位
        ///// </summary>
        //[Description("出料拉带定位气缸伸出未伸出到位")]
        //[DescriptionEn("PCB IN Cylinder Extend Fail")]
        //public IOConfig PCB_IN_cylinder_Extend_Fail;

        ///// <summary>
        ///// 出料轨道升降气缸下降未下降到位
        ///// </summary>
        //[Description("出料轨道升降气缸下降未下降到位")]
        //[DescriptionEn("PCB Out Cylinder Down Fail")]
        //public IOConfig PCB_Out_cylinder_Down_Fail;

        ///// <summary>
        ///// 出料轨道升降气缸上升未上升到位
        ///// </summary>
        //[Description("出料轨道升降气缸上升未上升到位")]
        //[DescriptionEn("PCB Out Cylinder Up Fail")]
        //public IOConfig PCB_Out_cylinder_Up_Fail;

        ///// <summary>
        ///// 出料轨道阻挡气缸放行未放行到位
        ///// </summary>
        //[Description("出料轨道阻挡气缸放行未放行到位")]
        //[DescriptionEn("PCB Out Cylinder Open Fail")]
        //public IOConfig PCB_Out_cylinder_Open_Fail;

        ///// <summary>
        ///// 出料轨道阻挡气缸阻挡未阻挡到位
        ///// </summary>
        //[Description("出料轨道阻挡气缸阻挡未阻挡到位")]
        //[DescriptionEn("PCB Out Cylinder Close Fail")]
        //public IOConfig PCB_Out_cylinder_Close_Fail;

        ///// <summary>
        ///// 系统初始化超时
        ///// </summary>
        //[Description("系统初始化超时")]
        //[DescriptionEn("Init TimeOut")]
        //public IOConfig Init_TimeOut;

        ///// <summary>
        ///// 入料轨道皮带入口与出口检测有料，请确认是否传感器故障
        ///// </summary>
        //[Description("入料轨道皮带入口与出口检测有料，请确认是否传感器故障")]
        //[DescriptionEn("PCB IN Sensor")]
        //public IOConfig PCB_IN_Sensor;

        ///// <summary>
        ///// 入料轨道入料皮带卡板
        ///// </summary>
        //[Description("入料轨道入料皮带卡板")]
        //[DescriptionEn("PCB IN Card")]
        //public IOConfig PCB_IN_Card;

        ///// <summary>
        ///// 出料轨道皮带入口与出口检测有料，请确认是否传感器故障
        ///// </summary>
        //[Description("出料轨道皮带入口与出口检测有料，请确认是否传感器故障")]
        //[DescriptionEn("PCB Out Sensor")]
        //public IOConfig PCB_Out_Sensor;

        ///// <summary>
        ///// 出料轨道入料皮带卡板
        ///// </summary>
        //[Description("出料轨道入料皮带卡板")]
        //[DescriptionEn("PCB Out Card")]
        //public IOConfig PCB_Out_Card;

        ///// <summary>
        /////PLC与PC通讯超时
        ///// </summary>
        //[Description("PLC与PC通讯超时")]
        //[DescriptionEn("PLC PC TimeOut")]
        //public IOConfig PLC_PC_TimeOut;

        ///// <summary>
        ///// 下游出料允许1
        ///// </summary>
        //[Description("下游出料允许1")]
        //[DescriptionEn("Allow Out Downstream1")]
        //public IOConfig AllowOutDownstream1;

        ///// <summary>
        ///// 下游出料允许2
        ///// </summary>
        //[Description("下游出料允许2")]
        //[DescriptionEn("Allow Out Downstream2")]
        //public IOConfig AllowOutDownstream2;

        /// <summary>
        /// 上游要板信号
        /// </summary>
        [Description("上游要板信号")]
        [DescriptionEn("Upstream Request Signal")]
        public IOConfig UpstreamRequestSignal;

        /// <summary>
        /// 下游推入通知1显示
        /// </summary>
        [Description("下游推入通知1显示")]
        [DescriptionEn("Downstream Push Notification Display 1")]
        public IOConfig DownstreamPushNotification1Display;

        /// <summary>
        /// 下游出料通知1显示
        /// </summary>
        [Description("下游出料通知1显示")]
        [DescriptionEn("Down stream Out Notification Display 1")]
        public IOConfig DownstreamOutNotification1Display;

        /// <summary>
        /// 下游推入通知2显示
        /// </summary>
        [Description("下游推入通知2显示")]
        [DescriptionEn("Downstream Push Notification Display 2")]
        public IOConfig DownstreamPushNotification2Display;

        /// <summary>
        /// 下游出料通知2显示
        /// </summary>
        [Description("下游出料通知2显示")]
        [DescriptionEn("Downstream Out Notification Display 2")]
        public IOConfig DownstreamOutNotification2Display;


        /// <summary>
        /// 下游出料通知2显示
        /// </summary>
        [Description("NG料盘检测")]
        [DescriptionEn("NG Tray Check")]
        public IOConfig NGTrayCheck;

        /// <summary>
        /// 泄压打开检测
        /// </summary>
        [Description("泄压打开检测")]
        [DescriptionEn("Pressure Open Inspection")]
        public IOConfig PressureOpenInspection;

        /// <summary>
        /// 泄压关闭检测
        /// </summary>
        [Description("泄压关闭检测")]
        [DescriptionEn("Pressure Close Inspection")]
        public IOConfig PressureCloseInspection;

        /// <summary>
        /// 左治具平台左下位放平感应
        /// </summary>
        [Description("左治具平台左下位放平感应")]
        [DescriptionEn("Leftplat BottomLeft Detector")]
        public IOConfig LeftplatBottomLeftDetector;

        /// <summary>
        /// 左治具平台右上位放平感应
        /// </summary>
        [Description("左治具平台右上位放平感应")]
        [DescriptionEn("Leftplat TopRight Detector")]
        public IOConfig LeftplatTopRightDetector;

        /// <summary>
        ///右治具平台左下位放平感应
        /// </summary>
        [Description("右治具平台左下位放平感应")]
        [DescriptionEn("Rightplat BottomLeft Detector")]
        public IOConfig RightplatBottomLeftDetector;

        /// <summary>
        /// 右治具平台右上位放平感应
        /// </summary>
        [Description("右治具平台右上位放平感应")]
        [DescriptionEn("Rightplat TopRight Detector")]
        public IOConfig RightplatTopRightDetector;
    }


    [XmlTypeAttribute(AnonymousType = true)]
    public class OutputIO
    {
        /// <summary>
        ///主轴启动
        /// </summary>
        [Description("主轴启动")]
        [DescriptionEn("Spindle Start")]
        public IOConfig SpindleStart;

        /// <summary>
        /// 主轴复位
        /// </summary>
        [Description("主轴复位")]
        [DescriptionEn("Spindle Home")]
        public IOConfig SpindleHome;

        /// <summary>
        /// 主轴速度0
        /// </summary>
        [Description("主轴速度0")]
        [DescriptionEn("Spindle Speed1")]
        public IOConfig SpindleSpeed1;

        /// <summary>
        /// 主轴速度1
        /// </summary>
        [Description("主轴速度1")]
        [DescriptionEn("Spindle Speed2")]
        public IOConfig SpindleSpeed2;

        /// <summary>
        /// 主轴冷却&静电消除吹气
        /// </summary>
        [Description("主轴冷却&静电消除吹气")]
        [DescriptionEn("Spindle Cooling")]
        public IOConfig SpindleCooling;

        /// <summary>
        /// 切割主轴筒夹
        /// </summary>
        [Description("切割主轴筒夹")]
        [DescriptionEn("Spindle Cooling")]
        public IOConfig SpindleClamp;

        /// <summary>
        ///伺服报警清除
        /// </summary>
        [Description("伺服报警清除")]
        [DescriptionEn("Alarm Cleare")]
        public IOConfig AlarmCleare;

        /// <summary>
        /// 集尘控制
        /// </summary>
        [Description("集尘控制")]
        [DescriptionEn("Dust Control")]
        public IOConfig DustControl;

        /// <summary>
        /// 集尘控制2
        /// </summary>
        [Description("集尘控制2")]
        [DescriptionEn("Dust Control2")]
        public IOConfig DustControl2;

        /// <summary>
        /// 切割X轴使能
        /// </summary>
        [Description("切割X轴使能")]
        [DescriptionEn("Enable Axis X")]
        public IOConfig EnableX;

        /// <summary>
        /// 左台板Y使能
        /// </summary>
        [Description("左台板Y使能")]
        [DescriptionEn("Enable Axis Y1")]
        public IOConfig EnableY1;

        /// <summary>
        /// 切割Z轴使能
        /// </summary>
        [Description("切割Z轴使能")]
        [DescriptionEn("Enable Axis Z")]
        public IOConfig EnableZ;

        /// <summary>
        /// 移载X轴使能
        /// </summary>
        [Description("移载X轴使能")]
        [DescriptionEn("Enable Axis MX")]
        public IOConfig EnableMX;

        /// <summary>
        /// 移载Z轴使能
        /// </summary>
        [Description("移载Z轴使能")]
        [DescriptionEn("Enable Axis MZ")]
        public IOConfig EnableMZ;

        /// <summary>
        ///右台板Y使能
        /// </summary>
        [Description("右台板Y使能")]
        [DescriptionEn("Enable Axis Y2")]
        public IOConfig EnableY2;

        /// <summary>
        /// 右切割X轴使能
        /// </summary>
        [Description("右切割X轴使能")]
        [DescriptionEn("Enable Axis X2")]
        public IOConfig EnableX2;

        /// <summary>
        /// 右切割Z轴使能
        /// </summary>
        [Description("右切割Z轴使能")]
        [DescriptionEn("Enable Axis Z2")]
        public IOConfig EnableZ2;

        /// <summary>
        /// 移载Y轴使能
        /// </summary>
        [Description("移载Y轴使能")]
        [DescriptionEn("Enable Axis MY")]
        public IOConfig EnableMY;

        /// <summary>
        /// 移载R轴使能
        /// </summary>
        [Description("移载R轴使能")]
        [DescriptionEn("Enable Axis MR")]
        public IOConfig EnableMR;

        /// <summary>
        /// 移载CJ轴使能
        /// </summary>
        [Description("移载CJ轴使能")]
        [DescriptionEn("Enable Axis CJ")]
        public IOConfig EnableCJ;

        /// <summary>
        /// 出料OP轴使能
        /// </summary>
        [Description("出料OP轴使能")]
        [DescriptionEn("Enable Axis OP")]
        public IOConfig EnableOP;

        /// <summary>
        /// 切割R轴使能
        /// </summary>
        [Description("切割R轴使能")]
        [DescriptionEn("Enable Axis R")]
        public IOConfig EnableR;

       
        /// <summary>
        /// 锯片切割主轴使能
        /// </summary>
        [Description("锯片切割主轴使能")]
        [DescriptionEn("Enable Saw Spindle")]
        public IOConfig EnableSawSpindle;
       
        /// <summary>
        /// 三色灯黄灯
        /// </summary>
        [Description("三色灯黄灯")]
        [DescriptionEn("Yellow Light")]
        public IOConfig YellowLight;

        /// <summary>
        /// 三色灯绿灯
        /// </summary>
        [Description("三色灯绿灯")]
        [DescriptionEn("Green Light")]
        public IOConfig GreenLight;

        /// <summary>
        ///三色灯红灯
        /// </summary>
        [Description("三色灯红灯")]
        [DescriptionEn("Red Light")]
        public IOConfig RedLight;

        /// <summary>
        ///蜂鸣器
        /// </summary>
        [Description("蜂鸣器")]
        [DescriptionEn("Buzzer")]
        public IOConfig Buzzer;

        /// <summary>
        /// 光源（左平台环光）
        /// </summary>
       [Description("左平台环光(光源1)")]
        [DescriptionEn("Light")]
        public IOConfig Light;
        /// <summary>
        /// 光源2（右平台环光）
        /// </summary>
       [Description("右平台环光(光源2)")]
        [DescriptionEn("Light2")]
        public IOConfig Light2;
        /// <summary>
        /// 光源3（左平台同轴光）
        /// </summary>
        [Description("左平台同轴光")]
        [DescriptionEn("Light3")]
        public IOConfig Light3;
        /// <summary>
        /// 光源4（右平台同轴光）
        /// </summary>
        [Description("右平台同轴光")]
        [DescriptionEn("Light4")]
        public IOConfig Light4;

        /// <summary>
        /// 光源5（移栽切割检测环光）
        /// </summary>
        [Description("移栽切割检测环光")]
        [DescriptionEn("Light5")]
        public IOConfig Light5;




        /// <summary>
        /// 刹车
        /// </summary>
        [Description("刹车")]
        [DescriptionEn("Brake")]
        public IOConfig Brake;

        /// <summary>
        ///集尘转接气缸关闭(左)
        /// </summary>
        [Description("集尘转接气缸关闭(左)")]
        [DescriptionEn("Dust Closed")]
        public IOConfig DustClosed;

        /// <summary>
        ///集尘转接气缸关闭(右)
        /// </summary>
        [Description("集尘转接气缸关闭(右)")]
        [DescriptionEn("Dust Closed2")]
        public IOConfig DustClosed2;

        /// <summary>
        ///泄压关闭
        /// </summary>
        [Description("泄压关闭")]
        [DescriptionEn("Pressure Close")]
        public IOConfig PressureClose;

        /// </summary>
        /// 左治具夹紧气缸检测
        /// </summary>
        [Description("左治具上下气缸降")]
        [DescriptionEn("FixCyl Dn Pos1")]
        public IOConfig FixCylDnPos1;
        /// <summary>
        /// 右治具夹紧气缸检测
        /// </summary>
        [Description("右治具上下气缸降")]
        [DescriptionEn("FixCyl Dn Pos2")]
        public IOConfig FixCylDnPos2;
        //20260625
        /// <summary>
        /// 左治具夹紧气缸检测
        /// </summary>
        [Description("左治具上下气缸升")]
        [DescriptionEn("FixCyl Up Pos1")]
        public IOConfig FixCylUpPos1;
        /// <summary>
        /// 右治具夹紧气缸检测
        /// </summary>
        [Description("右治具上下气缸升")]
        [DescriptionEn("FixCyl Up Pos2")]
        public IOConfig FixCylUpPos2;

        /// <summary>
        /// 左台板升降气缸上升
        /// </summary>
        [Description("左台板升降气缸上升")]
        [DescriptionEn("Cover Up")]
        public IOConfig CoverUp;

        /// <summary>
        /// 左台板升降气缸下降
        /// </summary>
        [Description("左台板升降气缸下降")]
        [DescriptionEn("Cover Down")]
        public IOConfig CoverDown;

        /// <summary>
        /// 左台板脱盖气缸关盖
        /// </summary>
        [Description("左台板脱盖气缸关盖")]
        [DescriptionEn("Cover Close")]
        public IOConfig CoverClose;

        /// <summary>
        /// 左台板脱盖气缸开盖
        /// </summary>
        [Description("左台板脱盖气缸开盖")]
        [DescriptionEn("Cover Open")]
        public IOConfig CoverOpen;

        /// <summary>
        /// 右台板升降气缸上升
        /// </summary>
        [Description("右台板升降气缸上升")]
        [DescriptionEn("Cover Up2")]
        public IOConfig CoverUp2;

        /// <summary>
        /// 右台板升降气缸下降
        /// </summary>
        [Description("右台板升降气缸下降")]
        [DescriptionEn("Cover Down2")]
        public IOConfig CoverDown2;

        /// <summary>
        /// 右台板脱盖气缸关盖
        /// </summary>
        [Description("右台板脱盖气缸关盖")]
        [DescriptionEn("Cover Close2")]
        public IOConfig CoverClose2;

        /// <summary>
        /// 右台板脱盖气缸开盖
        /// </summary>
        [Description("右台板脱盖气缸开盖")]
        [DescriptionEn("Cover Open2")]
        public IOConfig CoverOpen2;

        /// <summary>
        /// 取板边真空吸
        /// </summary>
        [Description("取板边真空吸")]
        [DescriptionEn("Take Board Open")]
        public IOConfig TakeBoardOpen;

        /// <summary>
        /// 取板边真空破
        /// </summary>
        [Description("取板边真空破")]
        [DescriptionEn("Take Board Close")]
        public IOConfig TakeBoardClose;

        /// <summary>
        /// 取板#1真空吸
        /// </summary>
        [Description("取板#1真空吸")]
        [DescriptionEn("Take Pcb Open1")]
        public IOConfig TakePcbOpen1;

        /// <summary>
        /// 取板#1真空破
        /// </summary>
        [Description("取板#1真空破")]
        [DescriptionEn("Take Pcb Close1")]
        public IOConfig TakePcbClose1;

        /// <summary>
        /// 取板#2真空吸
        /// </summary>
        [Description("取板#2真空吸")]
        [DescriptionEn("Take Pcb Open2")]
        public IOConfig TakePcbOpen2;

        /// <summary>
        /// 取板#2真空破
        /// </summary>
        [Description("取板#2真空破")]
        [DescriptionEn("Take Pcb Close2")]
        public IOConfig TakePcbClose2;

        /// <summary>
        /// 取板#3真空吸
        /// </summary>
        [Description("取板#3真空吸")]
        [DescriptionEn("Take Pcb Open3")]
        public IOConfig TakePcbOpen3;

        /// <summary>
        /// 取板#3真空破
        /// </summary>
        [Description("取板#3真空破")]
        [DescriptionEn("Take Pcb Close3")]
        public IOConfig TakePcbClose3;

        /// <summary>
        /// 取板#4真空吸
        /// </summary>
        [Description("取板#4真空吸")]
        [DescriptionEn("Take Pcb Open4")]
        public IOConfig TakePcbOpen4;

        /// <summary>
        /// 取板#4真空破
        /// </summary>
        [Description("取板#4真空破")]
        [DescriptionEn("Take Pcb Close4")]
        public IOConfig TakePcbClose4;
        /// <summary>
        /// 取板#5真空吸
        /// </summary>
        [Description("取板#5真空吸")]
        [DescriptionEn("Take Pcb Open5")]
        public IOConfig TakePcbOpen5;

        /// <summary>
        /// 取板#5真空破
        /// </summary>
        [Description("取板#5真空破")]
        [DescriptionEn("Take Pcb Close5")]
        public IOConfig TakePcbClose5;
        /// <summary>
        /// 取板#6真空吸
        /// </summary>
        [Description("取板#6真空吸")]
        [DescriptionEn("Take Pcb Open6")]
        public IOConfig TakePcbOpen6;

        /// <summary>
        /// 取板#6真空破
        /// </summary>
        [Description("取板#6真空破")]
        [DescriptionEn("Take Pcb Close6")]
        public IOConfig TakePcbClose6;
        /// <summary>
        /// 取板#7真空吸
        /// </summary>
        [Description("取板#7真空吸")]
        [DescriptionEn("Take Pcb Open7")]
        public IOConfig TakePcbOpen7;

        /// <summary>
        /// 取板#7真空破
        /// </summary>
        [Description("取板#7真空破")]
        [DescriptionEn("Take Pcb Close7")]
        public IOConfig TakePcbClose7;


        /// <summary>
        /// 出板#1真空吸
        /// </summary>
        [Description("出板#1真空吸")]
        [DescriptionEn("Push Pcb Open1")]
        public IOConfig PushPcbOpen1;

        /// <summary>
        /// 出板#1真空破
        /// </summary>
        [Description("出板#1真空破")]
        [DescriptionEn("Push Pcb Close1")]
        public IOConfig PushPcbClose1;

        /// <summary>
        /// 出板#2真空吸
        /// </summary>
        [Description("出板#2真空吸")]
        [DescriptionEn("Push Pcb Open2")]
        public IOConfig PushPcbOpen2;

        /// <summary>
        /// 出板#2真空破
        /// </summary>
        [Description("出板#2真空破")]
        [DescriptionEn("Push Pcb Close2")]
        public IOConfig PushPcbClose2;

        /// <summary>
        /// 出板#3真空吸
        /// </summary>
        [Description("出板#3真空吸")]
        [DescriptionEn("Push Pcb Open3")]
        public IOConfig PushPcbOpen3;

        /// <summary>
        /// 出板#3真空破
        /// </summary>
        [Description("出板#3真空破")]
        [DescriptionEn("Push Pcb Close3")]
        public IOConfig PushPcbClose3;

        /// <summary>
        /// 出板#4真空吸
        /// </summary>
        [Description("出板#4真空吸")]
        [DescriptionEn("Push Pcb Open4")]
        public IOConfig PushPcbOpen4;

        /// <summary>
        /// 出板#4真空破
        /// </summary>
        [Description("出板#4真空破")]
        [DescriptionEn("Push Pcb Close4")]
        public IOConfig PushPcbClose4;


        /// <summary>
        /// 取板气缸上升
        /// </summary>
        [Description("取板气缸上升")]
        [DescriptionEn("Pcb In Up")]
        public IOConfig PcbInUp;

        /// <summary>
        /// 取板气缸下降
        /// </summary>
        [Description("取板气缸下降")]
        [DescriptionEn("Pcb In Down")]
        public IOConfig PcbInDown;

        /// <summary>
        /// 放板气缸上升
        /// </summary>
        [Description("放板气缸上升")]
        [DescriptionEn("Pcb Out Up")]
        public IOConfig PcbOutUp;

        /// <summary>
        /// 放板气缸下降
        /// </summary>
        [Description("放板气缸下降")]
        [DescriptionEn("Pcb Out Down")]
        public IOConfig PcbOutDown;

        /// <summary>
        /// 真空泵控制启动
        /// </summary>
        [Description("真空泵控制启动")]
        [DescriptionEn("Vacuum Pump Start")]
        public IOConfig VacuumPumpStart;

        /// <summary>
        /// 真空泵控制排水
        /// </summary>
        [Description("真空泵控制排水")]
        [DescriptionEn("Vacuum Pump Drainage")]
        public IOConfig VacuumPumpDrainage;

        /// <summary>
        /// 正面安全门锁定
        /// </summary>
        [Description("正面安全门锁定")]
        [DescriptionEn("Front Safety Door Locked")]
        public IOConfig SafetyDoorLocked1;

        /// <summary>
        /// 背面左安全门锁定
        /// </summary>
        [Description("背面左安全门锁定")]
        [DescriptionEn("Left Back Safety Door Locked")]
        public IOConfig SafetyDoorLocked2;

        /// <summary>
        /// 背面右安全门锁定
        /// </summary>
        [Description("背面右安全门锁定")]
        [DescriptionEn("Right Back Safety Door Locked")]
        public IOConfig SafetyDoorLocked3;

        /// <summary>
        /// 切割R轴气缸夹紧
        /// </summary>
        [Description("切割R轴气缸夹紧")]
        [DescriptionEn("R Cylinder Clamping")]
        public IOConfig RCylinderClamping;

        /// <summary>
        /// 锯片主轴离子风
        /// </summary>
        [Description("锯片主轴离子风")]
        [DescriptionEn("Saw Spindle IonWind")]
        public IOConfig SawSpindleIonWind;

        /// <summary>
        ///主轴启动2
        /// </summary>
        [Description("主轴启动2")]
        [DescriptionEn("Spindle Start2")]
        public IOConfig SpindleStart2;

        /// <summary>
        /// 主轴复位2
        /// </summary>
        [Description("主轴复位2")]
        [DescriptionEn("Spindle Home2")]
        public IOConfig SpindleHome2;

        /// <summary>
        /// 主轴2速度0
        /// </summary>
        [Description("主轴2速度0")]
        [DescriptionEn("Spindle 2 Speed1")]
        public IOConfig Spindle2Speed1;

        /// <summary>
        /// 主轴2速度1
        /// </summary>
        [Description("主轴2速度1")]
        [DescriptionEn("Spindle 2 Speed2")]
        public IOConfig Spindle2Speed2;

        /// <summary>
        /// 主轴冷却2 
        /// </summary>
        [Description("主轴冷却2")]
        [DescriptionEn("Spindle Cooling2")]
        public IOConfig SpindleCooling2;

        /// <summary>
        /// 切割主轴筒夹2
        /// </summary>
        [Description("切割主轴筒夹2")]
        [DescriptionEn("Spindle Clamp2")]
        public IOConfig SpindleClamp2;

        /// <summary>
        /// 左台板真空吸
        /// </summary>
        [Description("左台板真空吸")]
        [DescriptionEn("Left Vacuum Open")]
        public IOConfig LeftVacuumOpen;

        /// <summary>
        /// 左台板真空破
        /// </summary>
        [Description("左台板真空破")]
        [DescriptionEn("Left Vacuum Close")]
        public IOConfig LeftVacuumClose;

        /// <summary>
        /// 右台板真空吸
        /// </summary>
        [Description("右台板真空吸")]
        [DescriptionEn("R Vacuum Open")]
        public IOConfig RightVacuumOpen;

        /// <summary>
        /// 右台板真空破
        /// </summary>
        [Description("右台板真空破")]
        [DescriptionEn("R Vacuum Close")]
        public IOConfig RightVacuumClose;

        /// <summary>
        /// 切割R轴气缸松开
        /// </summary>
        [Description("切割R轴气缸松开")]
        [DescriptionEn("R Cylinder Release")]
        public IOConfig RCylinderRelease;

        /// <summary>
        /// 离子风1
        /// </summary>
        [Description("离子风1")]
        [DescriptionEn("Ion Wind1")]
        public IOConfig IonWind1;

        /// <summary>
        /// 离子风2
        /// </summary>
        [Description("离子风2")]
        [DescriptionEn("Ion Wind2")]
        public IOConfig IonWind2;

        /// <summary>
        /// 吸尘打开1
        /// </summary>
        [Description("上吸尘打开1")]
        [DescriptionEn("Up Vacuum1")]
        public IOConfig UpVacuum1;

        /// <summary>
        /// 吸尘打开2
        /// </summary>
        [Description("上吸尘打开2")]
        [DescriptionEn("Up Vacuum2")]
        public IOConfig UpVacuum2;

        /// <summary>
        /// 左台板上吸尘打开(上下)
        /// </summary>
        [Description("左台板上吸尘打开(上下)")]
        [DescriptionEn("Left Plat Up Open")]
        public IOConfig LeftPlatUpOpen;

        /// <summary>
        /// 右台板上吸尘打开(上下)
        /// </summary>
        [Description("右台板上吸尘打开(上下)")]
        [DescriptionEn("Right Plat Up Open")]
        public IOConfig RightPlatUpOpen;

        /// <summary>
        /// 左台板下吸尘打开(上下)
        /// </summary>
        [Description("左台板下吸尘打开(上下)")]
        [DescriptionEn("Left Plat Down Open")]
        public IOConfig LeftPlatDownOpen;

        /// <summary>
        /// 右台板下吸尘打开(上下)
        /// </summary>
        [Description("右台板下吸尘打开(上下)")]
        [DescriptionEn("Right Plat Down Open")]
        public IOConfig RightPlatDownOpen;

        /// <summary>
        /// 换刀指示灯左
        /// </summary>
        [Description("换刀指示灯左")]
        [DescriptionEn("Tool Change")]
        public IOConfig ToolChange;

        /// <summary>
        /// 换刀指示灯右
        /// </summary>
        [Description("换刀指示灯右")]
        [DescriptionEn("Tool Change2")]
        public IOConfig ToolChange2;

        /// <summary>
        /// 机械手取料信号左
        /// </summary>
        [Description("机械手取料信号左")]
        [DescriptionEn("Extraman Material Left")]
        public IOConfig ExtramanMaterialLeft;

        /// <summary>
        /// 机械手取料信号右
        /// </summary>
        [Description("机械手取料信号右")]
        [DescriptionEn("Extraman Material Right")]
        public IOConfig ExtramanMaterialRight;

        /// <summary>
        /// 机械手NG取料信号左
        /// </summary>
        [Description("机械手NG取料信号左")]
        [DescriptionEn("Extraman Ng Left")]
        public IOConfig ExtramanNgLeft;

        /// <summary>
        /// 机械手NG取料信号右
        /// </summary>
        [Description("机械手NG取料信号右")]
        [DescriptionEn("Extraman Ng Right")]
        public IOConfig ExtramanNgRight;

        /// <summary>
        /// 左台板入料允许
        /// </summary>
        [Description("左台板入料允许")]
        [DescriptionEn("Extraman Feed Left")]
        public IOConfig ExtramanFeedLeft;

        /// <summary>
        /// 右台板入料允许
        /// </summary>
        [Description("右台板入料允许")]
        [DescriptionEn("Extraman Feed Right")]
        public IOConfig ExtramanFeedRight;

        /// <summary>
        /// 对接机械手报警信号
        /// </summary>
        [Description("对接机械手报警信号")]
        [DescriptionEn("Extraman Alarm")]
        public IOConfig ExtramanAlarm;

        /// <summary>
        /// 入料轨道升降气缸
        /// </summary>
        [Description("入料轨道升降气缸")]
        [DescriptionEn("PCB IN Cylinder")]
        public IOConfig PCB_IN_cylinder;


        /// <summary>
        /// 移栽推入通知1
        /// </summary>
        [Description("入料通知")]
        [DescriptionEn("Feed Allowance")]
        public IOConfig FeedAllowance;

        /// <summary>
        ///移栽出料通知1
        /// </summary>
        [Description("入料完成")]
        [DescriptionEn("Feed Completed")]
        public IOConfig FeedCompleted;


        /// <summary>
        /// 移栽推入通知1
        /// </summary>
        [Description("移栽推入通知1")]
        [DescriptionEn("Push In1")]
        public IOConfig PushIn1;

        /// <summary>
        ///移栽出料通知1
        /// </summary>
        [Description("移栽出料通知1")]
        [DescriptionEn("Push Out1")]
        public IOConfig PushOut1;

        /// <summary>
        /// 移栽推入通知2
        /// </summary>
        [Description("移栽推入通知2")]
        [DescriptionEn("Push In2")]
        public IOConfig PushIn2;

        /// <summary>
        /// 移栽出料通知2
        /// </summary>
        [Description("移栽出料通知2")]
        [DescriptionEn("Push Out2")]
        public IOConfig PushOut2;

        /// <summary>
        /// 回流轨道入料通知
        /// </summary>
        [Description("回流轨道入料通知")]
        [DescriptionEn("Reflux Allowance")]
        public IOConfig RefluxAllowance;

        /// <summary>
        /// 回流轨道入料阻挡气缸上升
        /// </summary>
        [Description("回流轨道入料阻挡气缸上升")]
        [DescriptionEn("Reflux IN Cylinder Open")]
        public IOConfig Reflux_IN_Cylinder_Open;

        /// <summary>
        /// 回流轨道入料阻挡气缸下降
        /// </summary>
        [Description("回流轨道入料阻挡气缸下降")]
        [DescriptionEn("Reflux IN Cylinder Close")]
        public IOConfig Reflux_IN_Cylinder_Close;

        /// <summary>
        /// 回流轨道出料阻挡气缸上升
        /// </summary>
        [Description("回流轨道出料阻挡气缸上升")]
        [DescriptionEn("Reflux Out Cylinder Open")]
        public IOConfig Reflux_Out_Cylinder_Open;

        /// <summary>
        /// 回流轨道出料阻挡气缸下降
        /// </summary>
        [Description("回流轨道出料阻挡气缸下降")]
        [DescriptionEn("Reflux Out Cylinder Close")]
        public IOConfig Reflux_Out_Cylinder_Close;

        /// <summary>
        /// 出料气缸伸出
        /// </summary>
        [Description("出料气缸伸出")]
        [DescriptionEn("Discharge Cylinder Open")]
        public IOConfig Cylinder_Discharge_Open;
        /// <summary>
        /// 出料气缸缩回
        /// </summary>
        [Description("出料气缸缩回")]
        [DescriptionEn("Discharge Cylinder Close")]
        public IOConfig Cylinder_Discharge_Close;

        ///// <summary>
        ///// PLC启动
        ///// </summary>
        //[Description("PLC启动")]
        //[DescriptionEn("PLC Start")]
        //public IOConfig Start_PLC;

        ///// <summary>
        ///// PLC停止
        ///// </summary>
        //[Description("PLC停止")]
        //[DescriptionEn("PLC Stop")]
        //public IOConfig Stop_PLC;

        ///// <summary>
        ///// 清料完成
        ///// </summary>
        //[Description("清料完成")]
        //[DescriptionEn("PLC Clear")]
        //public IOConfig Clear_PLC;

        ///// <summary>
        /////暂停
        ///// </summary>
        //[Description("暂停")]
        //[DescriptionEn("PLC Pause")]
        //public IOConfig Pause_PLC;

        ///// <summary>
        /////复位
        ///// </summary>
        //[Description("复位")]
        //[DescriptionEn("PLC Reset")]
        //public IOConfig Reset_PLC;

        ///// <summary>
        ///// 报警清除
        ///// </summary>
        //[Description("报警清除")]
        //[DescriptionEn("PLC Clear Alarm")]
        //public IOConfig ClearAlarm_PLC;

        ///// <summary>
        ///// 急停
        ///// </summary>
        //[Description("急停")]
        //[DescriptionEn("PLC Emerg")]
        //public IOConfig Emerg_PLC;

        ///// <summary>
        ///// 老化模式
        ///// </summary>
        //[Description("老化模式")]
        //[DescriptionEn("PLC TestModel")]
        //public IOConfig TestModel_PLC;


        ///// <summary>
        /////取板到位
        ///// </summary>
        //[Description("取板到位")]
        //[DescriptionEn("Take In")]
        //public IOConfig TakeIn;

        ///// <summary>
        ///// 取板完成
        ///// </summary>
        //[Description("取板完成")]
        //[DescriptionEn("Take Out")]
        //public IOConfig TakeOut;

        ///// <summary>
        ///// 放废板边完成
        ///// </summary>
        //[Description("放废板边完成")]
        //[DescriptionEn("Put Waste Board")]
        //public IOConfig PutWasteBoard;

        ///// <summary>
        ///// 放NG完成
        ///// </summary>
        //[Description("放NG完成")]
        //[DescriptionEn("Put NG")]
        //public IOConfig PutNG;

        ///// <summary>
        ///// 入料轨道升降气缸下降
        ///// </summary>
        //[Description("入料轨道升降气缸下降")]
        //[DescriptionEn("PCB IN Cylinder Down Out")]
        //public IOConfig PCB_IN_cylinder_Down_Out;

        ///// <summary>
        ///// 入料轨道升降气缸上升
        ///// </summary>
        //[Description("入料轨道升降气缸上升")]
        //[DescriptionEn("PCB IN Cylinder Up Out")]
        //public IOConfig PCB_IN_cylinder_Up_Out;

        /// <summary>
        /// 入料轨道阻挡气缸
        /// </summary>
        [Description("入料轨道阻挡气缸")]
        [DescriptionEn("PCB IN Cylinder Open Out")]
        public IOConfig PCB_IN_cylinder_Open_Out;

        ///// <summary>
        ///// 入料轨道阻挡气缸阻挡
        ///// </summary>
        //[Description("入料轨道阻挡气缸阻挡")]
        //[DescriptionEn("PCB IN Cylinder Close Out")]
        //public IOConfig PCB_IN_cylinder_Close_Out;

        ///// <summary>
        ///// 出料拉带定位气缸缩回
        ///// </summary>
        //[Description("出料拉带定位气缸缩回")]
        //[DescriptionEn("PCB Out Cylinder Shrink Out")]
        //public IOConfig PCB_Out_cylinder_Shrink_Out;

        ///// <summary>
        ///// 出料拉带定位气缸伸出
        ///// </summary>
        //[Description("出料拉带定位气缸伸出")]
        //[DescriptionEn("PCB Out Cylinder Extend Out")]
        //public IOConfig PCB_Out_cylinder_Extend_Out;

        ///// <summary>
        ///// 出料轨道升降气缸下降
        ///// </summary>
        //[Description("出料轨道升降气缸下降")]
        //[DescriptionEn("PCB Out Cylinder Down Out")]
        //public IOConfig PCB_Out_cylinder_Down_Out;

        ///// <summary>
        ///// 出料轨道升降气缸上升
        ///// </summary>
        //[Description("出料轨道升降气缸上升")]
        //[DescriptionEn("PCB Out Cylinder Up Out")]
        //public IOConfig PCB_Out_cylinder_Up_Out;

        ///// <summary>
        ///// 出料轨道阻挡气缸放行
        ///// </summary>
        //[Description("出料轨道阻挡气缸放行")]
        //[DescriptionEn("PCB Out Cylinder Open Out")]
        //public IOConfig PCB_Out_cylinder_Open_Out;

        ///// <summary>
        ///// 出料轨道阻挡气缸阻挡
        ///// </summary>
        //[Description("出料轨道阻挡气缸阻挡")]
        //[DescriptionEn("PCB Out Cylinder Close Out")]
        //public IOConfig PCB_Out_cylinder_Close_Out;

        ///// <summary>
        ///// 入料轨道皮带运行测试
        ///// </summary>
        //[Description("入料轨道皮带运行测试")]
        //[DescriptionEn("Feeding Track Test")]
        //public IOConfig Feeding_Track_Test;

        ///// <summary>
        ///// 出料轨道皮带运行测试
        ///// </summary>
        //[Description("出料轨道皮带运行测试")]
        //[DescriptionEn("Discharge Track Test")]
        //public IOConfig Discharge_Track_Test;

        ///// <summary>
        ///// 出料拉带使能
        ///// </summary>
        //[Description("出料拉带使能")]
        //[DescriptionEn("Discharge Pulling Enable")]
        //public IOConfig Discharge_Pulling_Enable;

        ///// <summary>
        ///// 出料轨道使能
        ///// </summary>
        //[Description("出料轨道使能")]
        //[DescriptionEn("Discharge Track Enable")]
        //public IOConfig Discharge_Track_Enable;

        ///// <summary>
        ///// NG拉带使能
        ///// </summary>
        //[Description("NG拉带使能")]
        //[DescriptionEn("NG Pull Enable")]
        //public IOConfig NG_Pull_Enable;

        ///// <summary>
        ///// X轴使能
        ///// </summary>
        //[Description("X轴使能")]
        //[DescriptionEn("NG X Enable")]
        //public IOConfig NG_X_Enable;

        ///// <summary>
        ///// 废料拉带使能
        ///// </summary>
        //[Description("废料拉带使能")]
        //[DescriptionEn("Waste Pull Enable")]
        //public IOConfig Waste_Pull_Enable;


        /// <summary>
        /// 下游推入通知1手动开关
        /// </summary>
        [Description("下游推入通知1手动开关")]
        [DescriptionEn("Downstream Push Notification1 Manual Switch")]
        public IOConfig DownstreamPushNotification1ManualSwitch;

        /// <summary>
        /// 下游出料允许1手动开关
        /// </summary>
        [Description("下游出料允许1手动开关")]
        [DescriptionEn("Allow Out Downstream1 Manual Switch")]
        public IOConfig AllowOutDownstream1ManualSwitch;

        /// <summary>
        /// 下游出料通知1手动开关
        /// </summary>
        [Description("下游出料通知1手动开关")]
        [DescriptionEn("Downstream Out Notification1 Manual Switch 2")]
        public IOConfig DownstreamOutNotification1ManualSwitch;

        /// <summary>
        /// 下游推入通知2手动开关
        /// </summary>
        [Description("下游推入通知2手动开关")]
        [DescriptionEn("Downstream Push Notification Manual Switch 2")]
        public IOConfig DownstreamPushNotification2ManualSwitch;

        /// <summary>
        /// 下游出料允许2手动开关
        /// </summary>
        [Description("下游出料允许2手动开关")]
        [DescriptionEn("Allow Out Downstream Manual Switch 2")]
        public IOConfig AllowOutDownstream2ManualSwitch;

        /// <summary>
        /// 下游出料通知2手动开关
        /// </summary>
        [Description("下游出料通知2手动开关")]
        [DescriptionEn("Downstream Out Notification Manual Switch 2")]
        public IOConfig DownstreamOutNotification2ManualSwitch;

        /// <summary>
        /// 上游要板信号手动开关
        /// </summary>
        [Description("上游要板信号手动开关")]
        [DescriptionEn("Upstream Request Signal Manual Switch")]
        public IOConfig UpstreamRequestSignalManualSwitch;

        /// <summary>
        /// 下游推入通知1
        /// </summary>
        [Description("下游推入通知1")]
        [DescriptionEn("Downstream Push Notification1")]
        public IOConfig DownstreamPushNotification1;

        /// <summary>
        /// 下游出料通知1
        /// </summary>
        [Description("下游出料通知1")]
        [DescriptionEn("Downstream Out Notification1")]
        public IOConfig DownstreamOutNotification1;

        /// <summary>
        /// 下游推入通知2
        /// </summary>
        [Description("下游推入通知2")]
        [DescriptionEn("Downstream Push Notification2")]
        public IOConfig DownstreamPushNotification2;

        /// <summary>
        /// 下游出料通知2
        /// </summary>
        [Description("下游出料通知2")]
        [DescriptionEn("Downstream Out Notification2")]
        public IOConfig DownstreamOutNotification2;

        ///// <summary>
        ///// 设备状态
        ///// </summary>
        //[Description("设备状态")]
        //[DescriptionEn("Device Status")]
        //public IOConfig DeviceStatus;
    }

    [XmlTypeAttribute(AnonymousType = true)]
    [XmlRootAttribute(Namespace = "", IsNullable = false)]
    public class XmlConfig
    {
        public SystemIO PatientInfo { get; set; }
    }

    [XmlTypeAttribute(AnonymousType = true)]
    public class IOConfig : INotifyPropertyChanged
    {
        /// <summary>
        /// IO索引
        /// </summary>
        public int index { get; set; } = -1;
        /// <summary>
        /// IO类型
        /// </summary>
        public IOType type { get; set; } = IOType.Card;   
        /// <summary>
        /// IO标识
        /// </summary>
        public string id { get; set; } = "";
        /// <summary>
        /// IO名称
        /// </summary>
        public string name { get; set; } = "";
        /// <summary>
        /// IO PLC地址
        /// </summary>
        public string address { get; set; } = "";
        /// <summary>
        /// 是否反转
        /// </summary>
        public bool reverse { get; set; } = false;
        /// <summary>
        /// IO使能
        /// </summary>
        public bool enable { get; set; } = false;

        /// <summary>
        /// 状态
        /// </summary>
        [XmlIgnore]
        private bool status;
        [XmlIgnore]
        public bool Status
        {
            get { return status; }
            set
            {
                if (status != value)
                {
                    status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }


    [XmlTypeAttribute(AnonymousType = true)]
    public class DeviceConfig : INotifyPropertyChanged
    {
        /// <summary>
        /// 硬件名称
        /// </summary>
        public string Name { get; set; } = "";

        /// <summary>
        /// 标识
        /// </summary>
        public int ID { get; set; } = -1;
        /// <summary>
        /// 连接方式
        /// </summary>
        public ConnectType Type { get; set; } = ConnectType.IP;
        /// <summary>
        /// 连接地址
        /// </summary>
        public string Address { get; set; } = "";

        /// <summary>
        /// 使能
        /// </summary>
        public bool Enable { get; set; } = true;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }



    [XmlTypeAttribute(AnonymousType = true)]
    public class AxisConfig : INotifyPropertyChanged
    {
        /// <summary>
        /// 轴名称
        /// </summary>
        public string Name { get; set; } = "";
        /// <summary>
        /// 轴索引
        /// </summary>
        public int Index { get; set; } = -1;

        /// <summary>
        /// 脉冲类型
        /// </summary>
        public int PulseMode { get; set; } = 0;

        /// <summary>
        /// 轴类型
        /// </summary>
        public int Type { get; set; } = 1;

        /// <summary>
        ///回零模式
        /// </summary>
        public int HomeModel { get; set; } = 14;

        /// <summary>
        /// 使能
        /// </summary>
        public bool Enable { get; set; } = true;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public enum IOType
    {
        Card,//控制卡
        PLC,//
    }

    /// <summary>
    /// 连接方式
    /// </summary>
    public enum ConnectType
    { 
      IP,
      COM,
    }

}
