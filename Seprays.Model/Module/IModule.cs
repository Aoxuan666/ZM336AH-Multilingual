using Seprays.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model.Module
{

    /// <summary>
    /// 模块基础接口约束
    /// </summary>
    public interface IModule
    {
        string ModuleName { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        TaskState State { get; }
        /// <summary>
        /// 启动
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Start(ref int err);
        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool Stop(ref int err);
        /// <summary>
        /// 强制停止
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ForceStop(ref int err);
        /// <summary>
        /// 暂停、解除暂停
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchPause(bool state,ref int err);
        /// <summary>
        /// 急停、解除急停
        /// </summary>
        /// <param name="state"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        bool SwitchEmergency(bool state, ref int err);
        /// <summary>
        /// 回零前准备
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool HomeCheck(ref int err);
        /// <summary>
        /// 回零前准备等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool HomeCheckWait(ref int err);
        /// <summary>
        /// 模块回零
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ModuleHome(ref int err);
        /// <summary>
        /// 模块回零等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ModuleHomeWait(ref int err);
        /// <summary>
        /// 模块运行到待机位
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ModuleSafe(ref int err);
        /// <summary>
        /// 模块运行到待机位等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool ModuleSafeWait(ref int err);
        /// <summary>
        /// 模块任务开始
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool TaskStart(ref int err);

        /// <summary>
        /// 模块任务结束
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool TaskCompleted(ref int err);
        /// <summary>
        /// 上下层通信机制
        /// </summary>
        event CroppingPlatEventHandler.RecvIntDataEventHandler RecvEvent;

    }
}
