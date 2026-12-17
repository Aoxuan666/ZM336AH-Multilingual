using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting.Interface
{
    public interface ISepraysSpindle
    {
        /// <summary>
        /// 主轴初始化是否成功
        /// </summary>
        bool IsOpen { get; }
        /// <summary>
        /// 是否启动
        /// </summary>
        bool IsStart { get; }
        /// <summary>
        /// 最高转速
        /// </summary>
        int MaxSpeed { get; }
        /// <summary>
        /// 最低转速
        /// </summary>
        int MinSpeed { get; }
        /// <summary>
        /// 运行速度
        /// </summary>
        int RunSpeed { get; set; }
        /// <summary>
        /// 怠速速度
        /// </summary>
        int IdleSpeed { get; set; }

        /// <summary>
        /// 转速比
        /// </summary>
        double SpeedRatio { get; set; }
        /// <summary>
        /// 速度是否可调节
        /// </summary>
        bool Adjustable { get; }
        /// <summary>
        /// 关闭主轴
        /// </summary>
        /// <returns></returns>
        bool CloseSpindle(ref int err);
        /// <summary>
        /// 连接控制器
        /// </summary>
        /// <param name="parameter">连接参数</param>
        /// <returns></returns>
        bool Connect(object parameter);
        /// <summary>
        /// 断开连接
        /// </summary>
        /// <returns></returns>
        bool DisConnect();
        /// <summary>
        /// 获取主轴转速
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        bool GetSpeed(ref int speed, ref int err);
        /// <summary>
        /// 打开主轴
        /// </summary>
        /// <returns></returns>
        bool OpenSpindle(ref int err);
        /// <summary>
        /// 设置主轴转速
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        bool SetSpeed(int speed, ref int err);
        /// <summary>
        /// 是否怠速运行
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        bool SwitchIdle(bool state, ref int err);
        /// <summary>
        /// 主轴复位  
        /// </summary>
        /// <returns></returns>
        bool ResetSpindle(ref int err);
        /// <summary>
        /// 主轴是否报警
        /// </summary>
        /// <returns></returns>
        bool GetSpindleAlarm(ref bool alarm, ref int err);
        /// <summary>
        /// 主轴是否停止 -true 代表停止 flase 代表运行
        /// </summary>
        /// <param name="stop"></param>
        /// <returns></returns>
        bool ChiefAxisIsRotate(ref bool stop, ref int err);
        /// <summary>
        /// 主轴是否到达转速
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        bool CheckSpeed(ref bool arrive, ref int err);
    }
}
