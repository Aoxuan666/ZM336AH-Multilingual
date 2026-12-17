using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Drawing;
using System.Windows;

namespace Seprays.Model
{
    //public static class SystemCofigXml
    //{
    //    public static int LeftCutAmountStart;
    //    public static int LeftCutAmountEnd;
    //    public static bool LeftCutAmountAll;
    //    public static int RightCutAmountStart;
    //    public static int RightCutAmountEnd;
    //    public static bool RightCutAmountAll;

    //    /// <summary>
    //    /// 设备库存铣刀总数
    //    /// </summary>
    //    public static int CutterTotalNum;

    //    /// <summary>
    //    /// 设备型号
    //    /// </summary>
    //    public static string ModelType;
    //    /// <summary>
    //    /// 是否有指纹锁
    //    /// </summary>
    //    public static bool Finger;
    //    /// <summary>
    //    /// 是否有盖板
    //    /// </summary>
    //    public static bool CoverPlate;
    //    /// <summary>
    //    /// 是否双切割机
    //    /// </summary>
    //    public static bool DoubleCutting;
    //    /// <summary>
    //    /// 文档保存路径
    //    /// </summary>
    //    public static string ProPath;
    //    /// <summary>
    //    /// 查找mark点等待
    //    /// </summary>
    //    public static int findMarkWait;
    //    /// <summary>
    //    /// 切割等待
    //    /// </summary>
    //    public static int cutWait;
    //    /// <summary>
    //    /// 左平台进出料按钮
    //    /// </summary>
    //    public static int StartIO1;
    //    /// <summary>
    //    /// 右平台进出料按钮
    //    /// </summary>
    //    public static int StartIO2;
    //    /// <summary>
    //    /// 左平台盖板上升传感器
    //    /// </summary>
    //    public static int CoverUp;
    //    /// <summary>
    //    /// 右平台盖板上升传感器
    //    /// </summary>
    //    public static int CoverUp2;
    //    /// <summary>
    //    /// 左平台盖板下降传感器
    //    /// </summary>
    //    public static int CoverDown;
    //    /// <summary>
    //    /// 右平台盖板下降传感器
    //    /// </summary>
    //    public static int CoverDown2;
    //    /// <summary>
    //    /// 左平台盖板打开传感器
    //    /// </summary>
    //    public static int CoverOpen;
    //    /// <summary>
    //    /// 右平台盖板打开传感器
    //    /// </summary>
    //    public static int CoverOpen2;
    //    /// <summary>
    //    /// 左平台盖板关闭传感器
    //    /// </summary>
    //    public static int CoverClose;
    //    /// <summary>
    //    /// 右平台盖板关闭传感器
    //    /// </summary>
    //    public static int CoverClose2;
    //    /// <summary>
    //    /// 2号轴脉冲模式
    //    /// </summary>
    //    public static int axispulseMode2;
    //    /// <summary>
    //    /// 2号轴类型
    //    /// </summary>
    //    public static int axisType2;
    //    /// <summary>
    //    /// 3号轴脉冲模式
    //    /// </summary>
    //    public static int axispulseMode3;
    //    /// <summary>
    //    /// 3号轴类型
    //    /// </summary>
    //    public static int axisType3;
    //    /// <summary>
    //    /// 4号轴脉冲模式
    //    /// </summary>
    //    public static int axispulseMode4;
    //    /// <summary>
    //    /// 4号轴类型
    //    /// </summary>
    //    public static int axisType4;
    //    /// <summary>
    //    /// 5号轴脉冲模式
    //    /// </summary>
    //    public static int axispulseMode5;
    //    /// <summary>
    //    /// 5号轴类型
    //    /// </summary>
    //    public static int axisType5;
    //    /// <summary>
    //    /// 6号轴脉冲模式
    //    /// </summary>
    //    public static int axispulseMode6;
    //    /// <summary>
    //    /// 6号轴类型
    //    /// </summary>
    //    public static int axisType6;
    //    /// <summary>
    //    /// 2号轴回原点模式
    //    /// </summary>
    //    public static int axisHomeMode2;
    //    /// <summary>
    //    /// 3号轴回原点模式
    //    /// </summary>
    //    public static int axisHomeMode3;
    //    /// <summary>
    //    /// 4号轴回原点模式
    //    /// </summary>
    //    public static int axisHomeMode4;
    //    /// <summary>
    //    /// 5号轴回原点模式
    //    /// </summary>
    //    public static int axisHomeMode5;
    //    /// <summary>
    //    /// 6号轴回原点模式
    //    /// </summary>
    //    public static int axisHomeMode6;
    //    /// <summary>
    //    /// 2号轴使能端口
    //    /// </summary>
    //    public static int axisEnable2;
    //    /// <summary>
    //    /// 3号轴使能端口
    //    /// </summary>
    //    public static int axisEnable3;
    //    /// <summary>
    //    /// 4号轴使能端口
    //    /// </summary>
    //    public static int axisEnable4;
    //    /// <summary>
    //    /// 5号轴使能端口
    //    /// </summary>
    //    public static int axisEnable5;
    //    /// <summary>
    //    /// 6号轴使能端口
    //    /// </summary>
    //    public static int axisEnable6;

    //    /// <summary>
    //    /// 左主轴冷却
    //    /// </summary>
    //    public static int LChiefAxisCooling;

    //    /// <summary>
    //    /// 左主轴夹紧
    //    /// </summary>
    //    public static int LChiefAxisClamp;

    //    /// <summary>
    //    /// 左主轴启动
    //    /// </summary>
    //    public static int LChiefAxisStart;

    //    /// <summary>
    //    /// 左主轴复位
    //    /// </summary>
    //    public static int LChiefAxisReset;

    //    /// <summary>
    //    /// 左主轴速度0
    //    /// </summary>
    //    public static int LChiefAxisSpeed0;

    //    /// <summary>
    //    /// 左主轴速度1
    //    /// </summary>
    //    public static int LChiefAxisSpeed1;

    //    /// <summary>
    //    /// 右主轴冷却
    //    /// </summary>
    //    public static int RChiefAxisCooling;

    //    /// <summary>
    //    /// 右主轴夹紧
    //    /// </summary>
    //    public static int RChiefAxisClamp;

    //    /// <summary>
    //    /// 右主轴启动
    //    /// </summary>
    //    public static int RChiefAxisStart;

    //    /// <summary>
    //    /// 右主轴复位
    //    /// </summary>
    //    public static int RChiefAxisReset;

    //    /// <summary>
    //    /// 右主轴速度0
    //    /// </summary>
    //    public static int RChiefAxisSpeed0;

    //    /// <summary>
    //    /// 右主轴速度1
    //    /// </summary>
    //    public static int RChiefAxisSpeed1;

    //    /// <summary>
    //    /// 左平台铣刀长度检测信号
    //    /// </summary>
    //    public static int LeftLengthIO;

    //    /// <summary>
    //    /// 左平台铣刀长度检测信号
    //    /// </summary>
    //    public static int RightLengthIO;

    //    /// <summary>
    //    /// 左平台铣刀直径检测信号
    //    /// </summary>
    //    public static int LeftDiameterIO;

    //    /// <summary>
    //    /// 右平台铣刀直径检测信号
    //    /// </summary>
    //    public static int RightDiameterIO;

    //    /// <summary>
    //    /// 三色灯红灯信号
    //    /// </summary>
    //    public static int LightingRed;

    //    /// <summary>
    //    /// 三色灯黄灯信号
    //    /// </summary>
    //    public static int LightingYellow;

    //    /// <summary>
    //    /// 三色灯绿灯信号
    //    /// </summary>
    //    public static int LightingGreen;

    //    /// <summary>
    //    /// 蜂鸣器信号
    //    /// </summary>
    //    public static int Buzzer;

    //    /// <summary>
    //    /// 集尘控制1信号
    //    /// </summary>
    //    public static int DustCollect1;

    //    /// <summary>
    //    /// 集尘控制2信号
    //    /// </summary>
    //    public static int DustCollect2;

    //    /// <summary>
    //    /// 集尘转向控制1信号
    //    /// </summary>
    //    public static int PlatDustCollectBogie1;

    //    /// <summary>
    //    /// 集尘转向控制2信号
    //    /// </summary>
    //    public static int PlatDustCollectBogie2;


    //    //public static int PlatCylinderUp1;
    //    //public static int PlatCylinderUp2;
    //    //public static int PlatCylinderDown1;
    //    //public static int PlatCylinderDown2;
    //    //public static int PlatCylinderClose1;
    //    //public static int PlatCylinderClose2;
    //    //public static int PlatCylinderOpen1;
    //    //public static int PlatCylinderOpen2;
    //    public static int DefLanguage;
    //    public static string[] SupportLanguage;

    //    public static bool LoadFile()
    //    {
    //        string strfilepath = System.AppDomain.CurrentDomain.BaseDirectory + "SystemConfig.xml";
    //        string strIoPath = System.AppDomain.CurrentDomain.BaseDirectory + "IoConfig.xml";
    //        try
    //        {
    //            XmlDocument doc = new XmlDocument();

    //            //XmlReaderSettings settings = new XmlReaderSettings();
    //            //settings.IgnoreComments = true;
    //            //XmlReader reader = XmlReader.Create(strfilepath, settings);

    //            //doc.Load(reader);
    //            doc.Load(strfilepath);
    //            //得到根节点
    //            XmlNode root = doc.SelectSingleNode("root");
    //            foreach (XmlNode item in root)
    //            {
    //                if (item.Name == "#comment")
    //                    continue;
    //                XmlElement tempelement = (XmlElement)item;
    //                string strname = tempelement.Name;
    //                if (strname == "LeftCutAmountStart")
    //                {
    //                    LeftCutAmountStart = Convert.ToInt32(tempelement.InnerText);

    //                }
    //                else if (strname == "LeftCutAmountEnd")
    //                {
    //                    LeftCutAmountEnd = Convert.ToInt32(tempelement.InnerText);

    //                }
    //                else if (strname == "LeftCutAmountAll")
    //                {
    //                    LeftCutAmountAll = Convert.ToBoolean(tempelement.InnerText);

    //                }
    //                else if (strname == "RightCutAmountStart")
    //                {
    //                    RightCutAmountStart = Convert.ToInt32(tempelement.InnerText);

    //                }
    //                else if (strname == "RightCutAmountEnd")
    //                {
    //                    RightCutAmountEnd = Convert.ToInt32(tempelement.InnerText);

    //                }
    //                else if (strname == "RightCutAmountAll")
    //                {
    //                    RightCutAmountAll = Convert.ToBoolean(tempelement.InnerText);

    //                }
    //                else if (strname == "ModelType")
    //                {
    //                    ModelType = tempelement.InnerText;
    //                }
    //                else if (strname == "Finger")
    //                {
    //                    Finger = Convert.ToBoolean(tempelement.InnerText);
    //                }
    //                else if (strname == "CoverPlate")
    //                {
    //                    CoverPlate = Convert.ToBoolean(tempelement.InnerText);
    //                }
    //                else if (strname == "ProPath")
    //                {
    //                    ProPath = tempelement.InnerText;
    //                }
    //                else if (strname == "FindMarkWait")
    //                {
    //                    findMarkWait = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "cutWait")
    //                {
    //                    cutWait = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "DefLanguage")
    //                {
    //                    DefLanguage = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "CutterTotalNum")
    //                {
    //                    CutterTotalNum = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "SupportLanguage")
    //                {
    //                    if (tempelement.ChildNodes.Count > 0)
    //                    {
    //                        SupportLanguage = new string[tempelement.ChildNodes.Count];
    //                        XmlNodeList nodeList = tempelement.ChildNodes;
    //                        for (int i = 0; i < SupportLanguage.Length; i++)
    //                        {
    //                            SupportLanguage[i] = nodeList[i].InnerText;
    //                        }
    //                    }
    //                }
    //            }

    //            doc.Load(strIoPath);
    //            root = doc.SelectSingleNode("root");
    //            foreach (XmlNode item in root)
    //            {
    //                if (item.Name == "#comment")
    //                    continue;
    //                XmlElement tempelement = (XmlElement)item;
    //                string strname = tempelement.Name;
    //                if (strname == "StartIO1")
    //                {
    //                    StartIO1 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "StartIO2")
    //                {
    //                    StartIO2 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "CoverUp")
    //                {
    //                    CoverUp = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "CoverDown")
    //                {
    //                    CoverDown = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "CoverOpen")
    //                {
    //                    CoverOpen = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "CoverClose")
    //                {
    //                    CoverClose = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axispulseMode2")
    //                {
    //                    axispulseMode2 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisType2")
    //                {
    //                    axisType2 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axispulseMode3")
    //                {
    //                    axispulseMode3 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisType3")
    //                {
    //                    axisType3 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axispulseMode4")
    //                {
    //                    axispulseMode4 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisType4")
    //                {
    //                    axisType4 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axispulseMode5")
    //                {
    //                    axispulseMode5 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisType5")
    //                {
    //                    axisType5 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axispulseMode6")
    //                {
    //                    axispulseMode6 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisType6")
    //                {
    //                    axisType6 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisHomeMode2")
    //                {
    //                    axisHomeMode2 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisHomeMode3")
    //                {
    //                    axisHomeMode3 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisHomeMode4")
    //                {
    //                    axisHomeMode4 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisHomeMode5")
    //                {
    //                    axisHomeMode5 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisHomeMode6")
    //                {
    //                    axisHomeMode6 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisEnable2")
    //                {
    //                    axisEnable2 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisEnable3")
    //                {
    //                    axisEnable3 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisEnable4")
    //                {
    //                    axisEnable4 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisEnable5")
    //                {
    //                    axisEnable5 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "axisEnable6")
    //                {
    //                    axisEnable6 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "LChiefAxisCooling")
    //                {
    //                    LChiefAxisCooling = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "LChiefAxisClamp")
    //                {
    //                    LChiefAxisClamp = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "LChiefAxisStart")
    //                {
    //                    LChiefAxisStart = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "LChiefAxisReset")
    //                {
    //                    LChiefAxisReset = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "LChiefAxisSpeed0")
    //                {
    //                    LChiefAxisSpeed0 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "LChiefAxisSpeed1")
    //                {
    //                    LChiefAxisSpeed1 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "RChiefAxisCooling")
    //                {
    //                    RChiefAxisCooling = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "RChiefAxisClamp")
    //                {
    //                    RChiefAxisClamp = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "RChiefAxisStart")
    //                {
    //                    RChiefAxisStart = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "RChiefAxisReset")
    //                {
    //                    RChiefAxisReset = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "RChiefAxisSpeed0")
    //                {
    //                    RChiefAxisSpeed0 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "RChiefAxisSpeed1")
    //                {
    //                    RChiefAxisSpeed1 = Convert.ToInt32(tempelement.InnerText);
    //                }
    //                else if (strname == "DoubleCutting")
    //                {
    //                    DoubleCutting = Convert.ToBoolean(Convert.ToInt32(tempelement.InnerText.ToString()));
    //                }
    //                else if (strname == "LeftLengthIO")
    //                {
    //                    LeftLengthIO = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "RightLengthIO")
    //                {
    //                    RightLengthIO = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "LeftDiameterIO")
    //                {
    //                    LeftDiameterIO = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "RightDiameterIO")
    //                {
    //                    RightDiameterIO = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "LightingRed")
    //                {
    //                    LightingRed = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "LightingYellow")
    //                {
    //                    LightingYellow = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "LightingGreen")
    //                {
    //                    LightingGreen = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "Buzzer")
    //                {
    //                    Buzzer = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "DustCollect1")
    //                {
    //                    DustCollect1 = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "DustCollect2")
    //                {
    //                    DustCollect2 = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "PlatDustCollectBogie1")
    //                {
    //                    PlatDustCollectBogie1 = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }
    //                else if (strname == "PlatDustCollectBogie2")
    //                {
    //                    PlatDustCollectBogie2 = Convert.ToInt32(tempelement.InnerText.ToString());
    //                }

    //            }
    //            //reader.Close();
    //            ////
    //        }
    //        catch //(Exception ex)
    //        {
    //            return false;
    //        }
    //        return true;
    //    }

    //    public static bool Update(ref Dictionary<string, string> updateitem)
    //    {
    //        XmlDocument doc = new XmlDocument();
    //        string strfilepath = System.AppDomain.CurrentDomain.BaseDirectory + "SystemConfig.xml";
    //        //XmlReaderSettings settings = new XmlReaderSettings();
    //        //settings.IgnoreComments = true;
    //        //XmlReader reader = XmlReader.Create(strfilepath, settings);
    //        //doc.Load(reader);
    //        doc.Load(strfilepath);
    //        //得到根节点
    //        //得到根节点
    //        XmlNode root = doc.SelectSingleNode("root");
    //        try
    //        {
    //            foreach (KeyValuePair<string, string> item in updateitem)
    //            {
    //                foreach (XmlNode childitem in root)
    //                {
    //                    if (childitem.Name == "#comment")
    //                        continue;
    //                    XmlElement templement = (XmlElement)childitem;
    //                    string strname = templement.Name;
    //                    if (strname == item.Key)
    //                    {
    //                        templement.InnerText = item.Value;
    //                    }
    //                }
    //            }
    //            //保存
    //            doc.Save(strfilepath);

    //            //重新加载
    //            LoadFile();

    //            //reader.Close();
    //            ////
    //        }
    //        catch (Exception ex)
    //        {
    //            // MessageBox.Show(ex.Message);
    //            return false;
    //        }
    //        ////doc.Load(strfilepath);
    //        return true;
    //    }

    //}
}
