using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Enum
{
    public enum MesType
    {
        /// <summary>
        /// 测试 — 东莞 — Http Post
        /// </summary>
        TEST_DG_HTTPPOST = 0,
        /// <summary>
        /// 测试 — 东莞 — WebService
        /// </summary>
        TEST_DG_WEBSERVICE = 1,
        /// <summary>
        /// 测试 — 东莞 — Tcp Socket
        /// </summary>
        TEST_DG_TCPSOCKET = 2,
        /// <summary>
        /// 测试 — 东莞 — Mqtt
        /// </summary>
        TEST_DG_MQTT = 3,
        /// <summary>
        /// 大陆汽车 — 长春 — Tcp Socket
        /// </summary>
        CONTI_CHANGCHUN_TCPSOCKET = 4,
        /// <summary>
        /// 佛吉亚 — 匈牙利 — Tcp Socket
        /// </summary>
        FORVIA_HUNGARY_TCPSOCKET = 5,
        /// <summary>
        /// 福客斯 — 惠州 — Http Post/Get
        /// </summary>
        FKS_HuiZhou_HTTP = 6,
        /// <summary>
        /// 东莞栢能 — Http Post/Get
        /// </summary>
        BAINENG_GongGuan = 7,
        /// <summary>
        /// 武汉小米 — 未知
        /// </summary>
        XIAOMI_WUHAN_UNKNOWN = 8,
        /// <summary>
        /// 深圳大石创新 — 文件解析
        /// </summary>
        DASHICHUANGXIN_SHENZHEN_FILE = 9,
        /// <summary>
        /// 诺信德 - 华勤 - 东莞东坑 - Http Get
        /// </summary>
        NUOXINDE_HUAQIN_DongGuan = 10,
        /// <summary>
        /// 九州 - 四川绵阳 - Http Post - 分板机ZM300N
        /// </summary>
        JIUZHOU_MIANYANG_HTTPPOST = 11,
        /// <summary>
        /// 普源精电 - 未知 - Http Post - 分板机ZM300N
        /// </summary>
        PUYUAN_UNKNOWN_HTTPPOST = 12,
        /// <summary>
        /// 立讯精密 - 越南 - Http Post
        /// </summary>
        LUXSHARE_VIETNAM_KAFKA = 13,
        /// <summary>
        /// 德明利 - 深圳 - Http Post
        /// </summary>
        TWSC_SHENZHEN_HTTPPOST = 14,
        /// <summary>
        /// 新能德 - 东莞东坑 - DLL
        /// </summary>
        NVT_DONGGUAN_DLL = 15,
        /// <summary>
        /// 荣耀 - 深圳 - Http Post - 非标摆盘机
        /// </summary>
        HONOR_SHENZHEN_HTTPPOST = 16,
        /// <summary>
        /// 英威腾 - 苏州 - Http Post - 分板机ZM300NL
        /// </summary>
        INVT_SUZHOU_HTTPPOST = 17,
        /// <summary>
        /// 四联电子 - 四川绵阳 - Http Post - 分板机ZM336AD
        /// </summary>
        SILIAN_MIANYANG_HTTPPOST = 18,
        /// <summary>
        /// 传音控股 - 广东深圳 - HttpPost/Mqtt - 分板机ZM336AHL
        /// </summary>
        TRANSSION_SHENZHEN_HTTPPOST_MQTT = 19,
        /// <summary>
        /// 欧朗 - 江苏苏州 - Http Post - 摆盘机ZM600
        /// </summary>
        ORUN_SUZHOU_HTTPPOST = 20,
        /// <summary>
        /// 拓邦 - 广东深圳 - Http Post/Modbus Tcp - 分板机ZM336AT - 代理商鼎泰佳创
        /// </summary>
        TOPBAND_SHENZHEN_HTTPPOST_MODBUSTCP = 21,
        /// <summary>
        /// 爱联科技 - 四川绵阳 - Http Post - IMS 过站接口 - 分板摆盘一体机 ZM400ATP
        /// </summary>
        AILINK_MIANYANG_HTTPPOST = 22,
        /// <summary>
        /// 希革斯(SIIX) - 泰国 - Http Post - SET MES 过站接口 - 摆盘机ZM600 - 代理商越南osjutze
        /// </summary>
        SIIX_THAILAND_HTTPPOST = 23,
        /// <summary>
        /// 宽动态 - 深圳 - HTTPPOST - 分板机ZM300SV
        /// </summary>
        WDRGP_SHENZHEN_HTTPPOST = 24,
    }
}
