using Seprays.Apparatus.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Scan
{
    public interface IScanner
    {
        /// <summary>
        /// 是否允许使用扫码枪
        /// </summary>
        bool Enable { get; set; }

        /// <summary>
        /// 读取扫码超时时常
        /// </summary>
        int Timeout { get; set; }

        /// <summary>
        /// 是否连接成功
        /// </summary>
        bool IsOpen { get; }

        /// <summary>
        /// 打开扫码枪
        /// </summary>
        /// <param name="parameter"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Open(string parameter, ref int err);

        /// <summary>
        /// 关闭扫码枪
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Close(ref int err);

        /// <summary>
        ///  打开激光
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool TurnOnLaser(ref int err);

        /// <summary>
        ///  关闭激光
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool TurnOffLaser(ref int err);

        /// <summary>
        /// 扫描二维码
        /// </summary>
        /// <param name="bar"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool StartScanner(ref string bar, ref int err);

        /// <summary>
        /// 根据指定参数库号进行扫描二维码
        /// </summary>
        /// <param name="paramLibNo"></param>
        /// <param name="bar"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool StartScanner(int paramLibNo, ref string bar, ref int err);

        /// <summary>
        /// 停止扫码
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool StopScanner(ref int err);

        /// <summary>
        /// 读取参数据库数据
        /// </summary>
        /// <param name="paramLibNo">参数库编号</param>
        /// <param name="err"></param>
        /// <returns></returns>
        ScanParamModel ReadParamLib(int paramLibNo, ref int err);
        /// <summary>
        /// 更新参数
        /// </summary>
        /// <param name="parameter"></param>
        void UpdateParameter(string parameter);
        /// <summary>
        ///获取扫描枪错误
        /// </summary>
       
        string GetLastErr();
    }
}
