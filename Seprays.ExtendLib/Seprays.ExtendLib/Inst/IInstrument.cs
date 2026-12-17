
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.WindSpeedInst
{




    public interface IWindInst
    {
        /// <summary>
        /// 是否允许使用风速测试仪
        /// </summary>
        bool IsStart { get; set; }

     

        /// <summary>
        /// 是否连接成功
        /// </summary>
        bool IsOpen { get; }

        /// <summary>
        /// 打开风速测试仪
        /// </summary>
        /// <param name="parameter"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Open(string parameter, ref int err);

        /// <summary>
        /// 关闭风速测试仪
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Close(ref int err);

      


        bool StartRead();


        /// <summary>
        /// 停止风速测试仪
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool StopRead(ref int err);


        /// <summary>
        /// 加载配置模板
        /// </summary>
        /// <param name="parFile"></param>
        bool LoadFormula(string parFile);
        bool SetPortPar(string Portpar);
        string GetResult();
    }
}
