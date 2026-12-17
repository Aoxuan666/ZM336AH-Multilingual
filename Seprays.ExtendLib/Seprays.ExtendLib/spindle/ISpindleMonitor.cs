using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Monitor.spindle
{
    public interface ISpindleMonitor
    {
        /// <summary>
        /// 主轴监控初始化是否成功
        /// </summary>
        bool IsOpen { get; }
      
        /// <summary>
        /// 查询转速
        /// </summary>
        bool QuerySpeed( ref int speed);
        /// <summary>
        /// 查询当前电流
        /// </summary>
        bool QueryCurrentI(ref float currI);
        /// <summary>
        /// 查询当前电压
        /// </summary>
        bool QueryCurrentV(ref float currV);
        /// <summary>
        /// 当前功率
        /// </summary>
        bool QueryCurrentW(ref int currW);

        /// <summary>
        /// 温度
        /// </summary>
        bool QueryCurrentT(ref int currT);

        /// <summary>
        /// 关闭控制器
        /// </summary>
        /// <param name="parameter">连接参数</param>
        /// <returns></returns>
        bool Close();
        /// <summary>
        /// 连接控制器
        /// </summary>
        /// <param name="parameter">连接参数</param>
        /// <returns></returns>
        bool Open(string parameter=null);

        bool InitParameter(string parameter);




    }
}
