using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Seprays.Core;
using Seprays.Platform;
using System.Runtime.CompilerServices;
using Seprays.Model;
using Seprays.Model.Module;

namespace Seprays.Platform
{
    public interface IPlatform : IModule
    {
       
        void SetDocPath(string filePath);
        int PlatName { get; set; }
        void Init(Platform para, SystemParam sp,SystemIO io, IZMSeries zm);
        Platform DevParameter { get; set; }

        /// <summary>
        /// 盖板是否处于运行状态
        /// </summary>
        bool CoverPlateState { get; set; }

        /// <summary>
        /// 当前平台状态
        /// </summary>
        PlatState CurrPlatSatus { get; set; }
        /// <summary>
        /// 当前平台位置
        /// </summary>
        PlatPos CurrPlatPos { get; set; }
        /// <summary>
        /// 当前系统参数
        /// </summary>
        SystemParam CurrSysPa { get; set; }


        /// <summary>
        ///  平台移动到安全位,不含盖板逻辑
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToSafebyTask(ref int err);
        /// <summary>
        /// 移动到安全位,包含盖板逻辑
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToSafe(bool onLine, ref int err);


        /// <summary>
        /// 平台移动到工作位任务,不处理盖板
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToWorkTask(ref int err);
        /// <summary>
        ///  平台移动到工作位任务,包含盖板逻辑
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToWork(ref int err);
        /// <summary>
        /// 平台移动到工作位不包含状态
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToWorkNoState(ref int err);
        /// <summary>
        /// 平台移动到换刀位,不包含盖板逻辑
        /// </summary>    
        bool MoveToChangeToolTask(ref int err);

        /// <summary>
        /// 平台移动到换刀位,包含盖板逻辑
        /// </summary>    
        bool MoveToChangeTool(ref int err);
        /// <summary>
        /// 平台移动到直径检测位任务，不包含盖板逻辑
        /// </summary> 
        bool MoveToDiamTask(ref int err);
        /// <summary>
        /// 平台移动到直径检测位，包含盖板逻辑
        /// </summary> 
        bool MoveToDiam(ref int err);

        /// <summary>
        /// 盖板上升不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverUpTask(ref int err);

        /// <summary>
        /// 等待盖板上升结束
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WaitCoverUpTask(ref int err);

        /// <summary>
        /// 盖板上升(等待)
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverUp(ref int err);

        /// <summary>
        /// 盖板下降不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverDownTask(ref int err);

        /// <summary>
        /// 等待盖板下降结束
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WaitCoverDownTask(ref int err);

        /// <summary>
        /// 盖板下降(等待)
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverDown(ref int err);

        /// <summary>
        /// 盖板关闭不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverCloseTask(ref int err);

        /// <summary>
        /// 等待盖板关闭结束
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WaitCoverCloseTask(ref int err);

        /// <summary>
        /// 盖板关闭(等待)
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverClose(ref int err);

        /// <summary>
        /// 盖板打开不等待
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverOpenTask(ref int err);

        /// <summary>
        /// 等待盖板打开结束
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WaitCoverOpenTask(ref int err);

        /// <summary>
        /// 盖板打开(等待)
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool CoverOpen(ref int err);

        /// <summary>
        /// 清除平台按钮按压事件状态
        /// </summary>
        /// <returns></returns>
        bool ClearPlatClickState();
        /// <summary>
        /// 盖板是否打开状态
        /// </summary>
        /// <returns></returns>
        bool IsOpen();
        /// <summary>
        /// 盖板是否关闭状态
        /// </summary>
        /// <returns></returns>
        bool IsClose();
        /// <summary>
        /// 盖板是否上升状态
        /// </summary>
        /// <returns></returns>
        bool IsUp();
        /// <summary>
        /// 盖板是否下降状态
        /// </summary>
        /// <returns></returns>
        bool IsDown();
        void PlatBtnEvent(bool value);

        /// <summary>
        /// 设置轴使能
        /// </summary>
        /// <param name="status"></param>
        void SetEnable(bool status);


        bool InitializationGeneralAxisParameter(int InitType, ref int err);

        /// <summary>
        /// 复归
        /// </summary>    
        bool HomeRun();

        /// <summary>
        /// Y轴复归
        /// </summary>    
        bool YAxisHomeFun(ref int err);

        /// <summary>
        /// Y轴复归等待
        /// </summary>    
        bool YAxisHomeWait(ref int err);

      
        /// <summary>
        /// 移载取料完成
        /// </summary>   
        void TakeCompleted();

        /// <summary>
        /// 移载放料完成
        /// </summary>   
        void TransferLoadComplete();

        /// <summary>
        /// 集尘转向开关
        /// </summary>   
        bool DustCollectBogieSwitch(bool flag, ref int err);
        /// <summary>
        /// 打开真空吸
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool VacuumOpen(ref int err);
        /// <summary>
        /// 打开真空破
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool VacuumClose(ref int err);
        /// <summary>
        /// 移动到置料位置
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool MoveToPcbInPosTask(ref int err);
        /// <summary>
        /// 等待移动到置料位置
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        bool WaitMoveToPcbInPosTask(ref int err);

    }
}
