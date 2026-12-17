using Seprays.MES.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ZMSYSTEM.MES
{
    /// <summary>
    /// MES 后台上传调度器按可配置周期循环调用 <see cref="MesHelper.ScheduledUploadMachineData"/>
    /// 当上传周期为 0 或负数时视为禁用，不启动任何后台循环
    /// </summary>
    public class MesUploadScheduler
    {
        /// <summary>
        /// 循环调度间隔（秒）<c>&lt;= 0</c> 表示禁用上传
        /// </summary>
        private readonly int _intervalSeconds;

        /// <summary>取消令牌源，用于停止循环；未启动或已禁用时为 null</summary>
        private CancellationTokenSource _cts;

        /// <summary>后台循环任务；未启动或已禁用时为 null</summary>
        private Task _loopTask;

        /// <summary>
        /// 构造调度器
        /// </summary>
        /// <param name="intervalSeconds">
        /// 调度间隔（秒）小于等于 0 表示禁用上传，不会启动后台循环
        /// </param>
        public MesUploadScheduler(int intervalSeconds)
        {
            _intervalSeconds = intervalSeconds;
        }

        /// <summary>
        /// 是否启用上传上传周期大于 0 时为 true
        /// </summary>
        public bool IsEnabled
        {
            get { return _intervalSeconds > 0; }
        }

        /// <summary>
        /// 获取实际使用的调度间隔（秒）仅在上传启用时有意义
        /// </summary>
        public int IntervalSeconds
        {
            get { return _intervalSeconds; }
        }

        /// <summary>
        /// 启动后台上传循环若上传周期小于等于 0 则直接返回，不启动任何任务
        /// 重复调用不会创建多个循环
        /// </summary>
        public void Start()
        {
            // 禁用状态：不启动，仅记录日志便于排查
            if (!IsEnabled)
            {
                MesLogger.Info(
                    "MES上传调度器已禁用（上传周期为 0 或负数），不会启动后台上传循环");
                return;
            }

            // 防止重复启动
            if (_cts != null)
            {
                return;
            }

            _cts = new CancellationTokenSource();
            _loopTask = Task.Run(() => LoopAsync(_cts.Token));

            MesLogger.Info($"MES上传调度器已启动，间隔 {_intervalSeconds} 秒");
        }

        /// <summary>
        /// 停止后台上传循环若从未启动或已禁用则直接返回
        /// </summary>
        public void Stop()
        {
            if (_cts == null)
            {
                return;
            }

            _cts.Cancel();
            try
            {
                if (_loopTask != null)
                {
                    _loopTask.Wait(2000);
                }
            }
            catch
            {
                // 停止超时忽略，进程退出即可
            }
            finally
            {
                _cts.Dispose();
                _cts = null;
                _loopTask = null;
            }
        }

        /// <summary>
        /// 后台上传主循环
        /// </summary>
        /// <param name="token">取消令牌</param>
        private async Task LoopAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    MesHelpFunc.ScheduledUploadMachineData();
                }
                catch (Exception ex)
                {
                    MesLogger.Error($"MES上传调度循环异常: [{ex}]");
                }

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(_intervalSeconds), token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }
    }
}
