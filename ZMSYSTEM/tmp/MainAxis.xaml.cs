using Seprays.Model.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Seprays.Model;
using ZMSYSTEM.Services;

namespace ZMSYSTEM.UI
{
    public enum AxisExecutionMode
    {
        Idle,
        Continuous,
        SingleStep
    }

    public partial class MainAxis : Window, INotifyPropertyChanged
    {
        // 界面刷新间隔（毫秒），让进度条与实时参数平滑推进
        private const double TickMilliseconds = 200.0;

        private static readonly Brush StopBannerBrush = CreateFrozenBrush(0xF0, 0x2B, 0x2B);
        private static readonly Brush RunBannerBrush = CreateFrozenBrush(0x22, 0xE5, 0x3B);
        private static readonly Brush StepRunBannerBrush = CreateFrozenBrush(0x38, 0xBD, 0xF8);
        private static readonly Brush PauseBannerBrush = CreateFrozenBrush(0xFA, 0xCC, 0x15);

        private readonly DispatcherTimer _timer;
        private readonly DispatcherTimer _toastTimer;
        private readonly Dictionary<string, StatusLedItem> _ledMap = new Dictionary<string, StatusLedItem>();

        private int _currentIndex = -1;
        private bool _started;
        private bool _isPaused;
        private bool _isCompleted;
        private AxisExecutionMode _mode = AxisExecutionMode.Idle;
        private int _loadedStyle = -1;
        private StepItem _selectedStep;

        // 实时监控显示数值（可通过 UpdateHardwareFeedback 接入真实驱动器反馈）
        private double _speedRpm;
        private double _powerWatts;
        private double _busVoltage =0.0;
        private double _currentAmps;
        private double _motorTemp = 0.0;
        private double _inverterTemp = 0.0;

        private string _recipeFileName = "SycoTec_4330";
     
        private string _hintText = "提示：停止状态下可双击表格修改 RPM、运转时间、停止时间";

        private int _style = 1;

        /// <summary>保留原有公有成员名：0 = 5步快速跑合（11分钟），1 = 6步标准跑合（30分钟）；修改后立即生效</summary>
        public int style
        {
            get { return _style; }
            set
            {
                if (_style == value) return;
                _style = value;
                if (Steps != null && !_started)
                {
                    LoadStepsByStyle(_style);
                    RefreshAllBindings();
                }
            }
        }

        public ObservableCollection<StepItem> Steps { get; private set; }
        public ObservableCollection<StatusLedItem> LeftLeds { get; private set; }
        public ObservableCollection<StatusLedItem> RightLeds { get; private set; }

        public MainAxis() : this(1)
        {
        }

        public MainAxis(int runStyle)
        {
            InitializeComponent();
            style = runStyle;

            Steps = new ObservableCollection<StepItem>();
            InitStatusLeds();
            LoadStepsByStyle(style);

            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(TickMilliseconds) };
            _timer.Tick += Timer_Tick;

            _toastTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2200) };
            _toastTimer.Tick += ToastTimer_Tick;

            DataContext = this;
            RefreshAllBindings();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 兼容外部调用方先 new MainAxis() 再修改 style 字段再 Show()/ShowDialog() 的用法
            if (_loadedStyle != style && !_started)
            {
                LoadStepsByStyle(style);
                RefreshAllBindings();
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            // 运行或暂停中防止误关窗口（与原 Exit_Click 的 !_started 保护一致）
            if (_started)
            {
                e.Cancel = true;
                ShowToast("主轴正在运行中，请先点击 Stop 停止后再关闭窗口");
                return;
            }
            _timer.Stop();
            _toastTimer.Stop();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        #region 步骤配方与指示灯初始化

        /// <summary>
        /// 按原工程 style = 0 / 1 规则加载跑合步骤（每个循环行包含 运转时间 + 停止时间）
        /// </summary>
        public void LoadStepsByStyle(int targetStyle)
        {
            foreach (var old in Steps)
            {
                old.PropertyChanged -= Step_PropertyChanged;
            }
            Steps.Clear();

            int maxSpeed = GetMaxSpindleSpeed();

            if (targetStyle == 0)
            {
                // 对应原 style == 0（9步合并为5个 运转+停止 循环，总时长 11:00）
                AddStepItem(1, 0.25, 60, 60, maxSpeed, "以最大速度的25%执行");
                AddStepItem(2, 0.25, 120, 60, maxSpeed, "以最大速度的25%执行");
                AddStepItem(3, 0.40, 120, 60, maxSpeed, "以最大速度的40%执行");
                AddStepItem(4, 0.60, 60, 60, maxSpeed, "以最大速度的60%执行");
                AddStepItem(5, 0.90, 60, 0, maxSpeed, "以最大速度的90%执行");
            }
            else
            {
                // 对应原 style == 1（11步合并为6个 运转+停止 循环，总时长 30:00）
                AddStepItem(1, 0.25, 120, 60, maxSpeed, "以最大速度的25%执行");
                AddStepItem(2, 0.25, 240, 60, maxSpeed, "以最大速度的25%执行");
                AddStepItem(3, 0.40, 240, 60, maxSpeed, "以最大速度的40%执行");
                AddStepItem(4, 0.40, 300, 60, maxSpeed, "以最大速度的40%执行");
                AddStepItem(5, 0.60, 300, 60, maxSpeed, "以最大速度的60%执行");
                AddStepItem(6, 0.80, 300, 0, maxSpeed, "以最大速度的80%执行");
            }

            _loadedStyle = targetStyle;
            SelectedStep = Steps.FirstOrDefault();
        }

        private void AddStepItem(int index, double speedRate, double runSeconds, double stopSeconds, int maxSpeed, string title)
        {
            var item = new StepItem
            {
                Index = index,
                Title = title,
                MaxSpeedReference = maxSpeed,
                RunType = 1,
                SpeedRate = speedRate,
                RunDurationSeconds = runSeconds,
                StopDurationSeconds = stopSeconds
            };
            item.PropertyChanged += Step_PropertyChanged;
            Steps.Add(item);
        }

        private static int GetMaxSpindleSpeed()
        {
            try
            {
                if (global.LeftSpindle != null && global.LeftSpindle.MaxSpeed > 0)
                {
                    return (int)global.LeftSpindle.MaxSpeed;
                }
            }
            catch
            {
                // 设计期或未初始化硬件对象时使用默认最大转速兜底
            }
            return 60000;
        }

        private void InitStatusLeds()
        {
            LeftLeds = new ObservableCollection<StatusLedItem>
            {
                CreateLed("None", "None", false),
                CreateLed("StartStop", "Start/Stop", false),
                CreateLed("MotorConnect", "Motor Connect", false),
                CreateLed("MaxPower", "Max Power", false),
                CreateLed("MaxCurrent", "Max Current", false),
                CreateLed("AtSpeed", "At Speed", false),
                CreateLed("Stopped", "Stopped", false, true),
                CreateLed("UnderVoltage", "Under Voltage", true),
            };

            RightLeds = new ObservableCollection<StatusLedItem>
            {
                CreateLed("OverVoltage", "Over Voltage", true),
                CreateLed("StartFault", "Start Fault", true),
                CreateLed("StalledFault", "Stalled Fault", true),
                CreateLed("StartupSpeedTimeout", "Startup Speed Timeout", true),
                CreateLed("Inverter", "Inverter", true),
                CreateLed("OverloadIP", "Overload (I/P)", true),
                CreateLed("ControllerTemp", "Controller Temp.", true),
                CreateLed("MotorTemp", "Motor Temp.", true),
            };
        }

        private StatusLedItem CreateLed(string key, string label, bool isFault, bool defaultOn = false)
        {
            var item = new StatusLedItem
            {
                Key = key,
                Label = label,
                IsFault = isFault,
                IsOn = defaultOn
            };
            _ledMap[key] = item;
            return item;
        }

        /// <summary>供外部或通讯线程更新指定指示灯状态</summary>
        public void SetStatusLed(string key, bool isOn)
        {
            StatusLedItem led;
            if (_ledMap.TryGetValue(key, out led))
            {
                led.IsOn = isOn;
            }
        }

        /// <summary>供外部控制器/PLC通讯线程注入真实监控数值</summary>
        public void UpdateHardwareFeedback(double speedRpm, double powerWatts, double busVoltage, double currentAmps, double motorTemp, double inverterTemp)
        {
            _speedRpm = speedRpm;
            _powerWatts = powerWatts;
            _busVoltage = busVoltage;
            _currentAmps = currentAmps;
            _motorTemp = motorTemp;
            _inverterTemp = inverterTemp;
            RefreshTelemetryBindings();
        }

        private void Step_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "CycleDurationSeconds" ||
                e.PropertyName == "RunDurationSeconds" ||
                e.PropertyName == "StopDurationSeconds" ||
                e.PropertyName == "State")
            {
                NotifyOverall();
            }
        }

        #endregion

        #region 界面绑定属性

        public StepItem SelectedStep
        {
            get { return _selectedStep; }
            set
            {
                if (_selectedStep == value) return;
                _selectedStep = value;
                OnPropertyChanged();
            }
        }

        public string RecipeAxisName
        {
            get { return _recipeFileName; }
            set { _recipeFileName = value; OnPropertyChanged(); }
        }

       

        public string HintText
        {
            get { return _hintText; }
            set { _hintText = value; OnPropertyChanged(); }
        }

        public bool CanEditSteps { get { return !_started; } }
        public bool CanRun { get { return !_started || _isPaused; } }
        public bool CanStepRun { get { return !_started || _isPaused; } }
        public bool CanStop { get { return _started; } }
        public bool CanPause { get { return _started; } }
        public bool CanExit { get { return !_started; } }

        public string PauseButtonText
        {
            get { return _isPaused ? "Resume" : "Pause"; }
        }

        public string StartButtonText
        {
            get { return _started ? "重新开始" : "开始执行"; }
        }

        public string BannerText
        {
            get
            {
                if (_isPaused) return "Pause";
                if (_mode == AxisExecutionMode.Continuous) return "Run";
                if (_mode == AxisExecutionMode.SingleStep) return "Step Run";
                if (_isCompleted) return "Complete";
                return "Stop";
            }
        }

        public Brush BannerBrush
        {
            get
            {
                if (_isPaused) return PauseBannerBrush;
                if (_mode == AxisExecutionMode.Continuous) return RunBannerBrush;
                if (_mode == AxisExecutionMode.SingleStep) return StepRunBannerBrush;
                if (_isCompleted) return RunBannerBrush;
                return StopBannerBrush;
            }
        }

        public string RunModeBadge
        {
            get
            {
                string styleTag = style == 0 ? "方案0" : "方案1";
                if (_mode == AxisExecutionMode.Continuous) return _isPaused ? "[" + styleTag + " · 连续暂停]" : "[" + styleTag + " · 连续运行]";
                if (_mode == AxisExecutionMode.SingleStep) return _isPaused ? "[" + styleTag + " · 按步暂停]" : "[" + styleTag + " · 按步运行]";
                return "[" + styleTag + " · 待机]";
            }
        }

        public int ActiveStepNumber
        {
            get
            {
                if (_started && _currentIndex >= 0 && _currentIndex < Steps.Count)
                {
                    return Steps[_currentIndex].Index;
                }
                return 0;
            }
        }

        public double OverallProgress
        {
            get { return Steps.Count == 0 ? 0 : Steps.Average(s => s.Progress); }
        }

        public string ProgressText
        {
            get { return string.Format("{0:0}%", OverallProgress); }
        }

        public string CompletedText
        {
            get { return string.Format("已完成 {0} / {1} ({2:0}%)", Steps.Count(s => s.IsDone), Steps.Count, OverallProgress); }
        }

        public double TotalSeconds
        {
            get { return Steps.Sum(x => x.CycleDurationSeconds); }
        }

        public double ElapsedSecondsTotal
        {
            get { return Steps.Sum(x => x.ElapsedSeconds); }
        }

        public double RemainingSecondsTotal
        {
            get { return Math.Max(0, TotalSeconds - ElapsedSecondsTotal); }
        }

        public string TotalTimeText { get { return FormatHourMinSec(TotalSeconds); } }
        public string ElapsedTimeText { get { return FormatHourMinSec(ElapsedSecondsTotal); } }
        public string RemainingTimeText { get { return FormatHourMinSec(RemainingSecondsTotal); } }

        public string SpeedRpmText { get { return string.Format("{0:F0}", _speedRpm); } }
        public string PowerWattsText { get { return string.Format("{0:F0}", _powerWatts); } }
        public string BusVoltageText { get { return string.Format("{0:F1}", _busVoltage); } }
        public string CurrentAmpsText { get { return Math.Abs(_currentAmps) < 0.05 ? "0" : string.Format("{0:0.#}", _currentAmps); } }
        public string MotorTempText { get { return string.Format("{0:F0}", _motorTemp); } }
        public string InverterTempText { get { return string.Format("{0:F0}", _inverterTemp); } }

        #endregion

        #region 按钮事件处理

        /// <summary>
        /// Run（连续运行）：从未完成步骤起连续跑完所有步骤
        /// </summary>
        private void Run_Click(object sender, RoutedEventArgs e)
        {
            if (Steps.Count == 0)
            {
                ShowToast("没有可执行的跑合步骤");
                return;
            }

            // 暂停状态下点击 Run：恢复为连续运行
            if (_isPaused && _started && _currentIndex >= 0 && _currentIndex < Steps.Count)
            {
                _mode = AxisExecutionMode.Continuous;
                _isPaused = false;
                ResumeCurrentStepPhase();
                _timer.Start();
                RefreshAllBindings();
                ShowToast("已恢复连续运行");
                return;
            }

            // 查找起始步骤：优先选中且未完成的步，否则取第一个未完成步
            int startIdx = -1;
            if (SelectedStep != null && !SelectedStep.IsDone)
            {
                startIdx = Steps.IndexOf(SelectedStep);
            }
            if (startIdx < 0)
            {
                for (int i = 0; i < Steps.Count; i++)
                {
                    if (!Steps[i].IsDone)
                    {
                        startIdx = i;
                        break;
                    }
                }
            }

            // 如果之前全部完成了，自动重置后从第1步重新开始（兼容原 Start_Click 体验）
            if (startIdx < 0)
            {
                ResetStepsOnly();
                startIdx = 0;
            }

            _isCompleted = false;
            _isPaused = false;
            _started = true;
            _mode = AxisExecutionMode.Continuous;
            StartStepAt(startIdx);
            ShowToast(string.Format("开始连续跑合（从第 {0} 步起）", Steps[startIdx].Index));
        }

        /// <summary>
        /// 按步运行（Step Run）：仅执行当前选中的单步，完成后自动停机并选中下一步
        /// </summary>
        private void StepRun_Click(object sender, RoutedEventArgs e)
        {
            if (Steps.Count == 0)
            {
                ShowToast("没有可执行的跑合步骤");
                return;
            }

            // 暂停状态下点击按步运行：切换为单步模式并仅跑完当前这一步
            if (_isPaused && _started && _currentIndex >= 0 && _currentIndex < Steps.Count)
            {
                _mode = AxisExecutionMode.SingleStep;
                _isPaused = false;
                ResumeCurrentStepPhase();
                _timer.Start();
                RefreshAllBindings();
                ShowToast(string.Format("按步继续执行第 {0} 步", Steps[_currentIndex].Index));
                return;
            }

            // 确定目标行：优先当前选中行，未选中则取首个待执行行
            int targetIdx = -1;
            if (SelectedStep != null)
            {
                targetIdx = Steps.IndexOf(SelectedStep);
            }
            if (targetIdx < 0)
            {
                for (int i = 0; i < Steps.Count; i++)
                {
                    if (!Steps[i].IsDone)
                    {
                        targetIdx = i;
                        break;
                    }
                }
            }
            if (targetIdx < 0) targetIdx = 0;

            // 若选中的步骤之前已完成，则先复位该单步再重新按步执行
            if (Steps[targetIdx].IsDone)
            {
                Steps[targetIdx].ResetProgress();
            }

            _isCompleted = false;
            _isPaused = false;
            _started = true;
            _mode = AxisExecutionMode.SingleStep;
            StartStepAt(targetIdx);
            ShowToast(string.Format("按步运行：正在执行第 {0} 步（{1} RPM）", Steps[targetIdx].Index, Steps[targetIdx].Rpm));
        }

        /// <summary>
        /// Stop（立即停机）
        /// </summary>
        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            SafeStopSpindle();

            if (_currentIndex >= 0 && _currentIndex < Steps.Count && !Steps[_currentIndex].IsDone)
            {
                Steps[_currentIndex].ResetProgress();
            }

            _started = false;
            _isPaused = false;
            _mode = AxisExecutionMode.Idle;
            _currentIndex = -1;

            ResetTelemetryToIdle();
            UpdateIdleLeds();
            HintText = "已停止跑合，可点击 Run 连续运行或「按步运行」单步执行";
            RefreshAllBindings();
            ShowToast("主轴已停止");
        }

        /// <summary>
        /// Pause / Resume（暂停或继续）
        /// </summary>
        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            if (!_started || _currentIndex < 0 || _currentIndex >= Steps.Count) return;

            if (!_isPaused)
            {
                _isPaused = true;
                _timer.Stop();
                SafeStopSpindle();
                Steps[_currentIndex].State = "Paused";

                SetStatusLed("StartStop", false);
                SetStatusLed("AtSpeed", false);
                SetStatusLed("Stopped", true);

                HintText = "已暂停（主轴已停）：点击 Resume/Run 继续，或点击「按步运行」仅跑完本步";
                ShowToast("已暂停并关闭主轴");
            }
            else
            {
                _isPaused = false;
                ResumeCurrentStepPhase();
                _timer.Start();
                ShowToast("已继续执行");
            }

            RefreshAllBindings();
        }

        /// <summary>
        /// Controller Reset（关闭主轴、清除故障灯并复位流程）
        /// </summary>
        private void ControllerReset_Click(object sender, RoutedEventArgs e)
        {
            ClearAllFaultLeds();
            ResetAll();
            ShowToast("Controller Reset 完成，报警与流程已复位");
        }

        /// <summary>
        /// 全部完成（保留原 FinishAll_Click 逻辑）
        /// </summary>
        private void FinishAll_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            SafeStopSpindle();

            _currentIndex = -1;
            _started = false;
            _isPaused = false;
            _mode = AxisExecutionMode.Idle;
            _isCompleted = true;

            foreach (var step in Steps)
            {
                step.MarkDone();
            }

            ResetTelemetryToIdle();
            UpdateIdleLeds();
            HintText = "全部跑合步骤已标记完成";
            RefreshAllBindings();
            ShowCompletion();
        }

        /// <summary>
        /// 重置（保留原 Reset_Click 逻辑）
        /// </summary>
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
            ShowToast("流程已重置");
        }

        /// <summary>
        /// 退出（保留原 Exit_Click 运行中禁止关闭逻辑）
        /// </summary>
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            if (!_started)
            {
                Close();
            }
            else
            {
                ShowToast("主轴正在运行中，请先点击 Stop 停止后再退出");
            }
        }

        private void StepsGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            if (!CanEditSteps)
            {
                e.Cancel = true;
            }
        }

        #endregion

        #region 核心跑合状态机与定时器

        private void StartStepAt(int index)
        {
            _currentIndex = index;
            var step = Steps[_currentIndex];
            SelectedStep = step;
            StepsGrid.ScrollIntoView(step);

            // 先复位该步的计时进度，再调用硬件启动，再切换为 Running/Stopping
            step.ResetProgress();

            if (step.RunType == 1 && step.RunDurationSeconds > 0)
            {
                SafeRunStep(step);
                step.State = "Running";
                SetStatusLed("MotorConnect", true);
                SetStatusLed("StartStop", true);
                SetStatusLed("Stopped", false);
                HintText = string.Format("正在执行第 {0} 步：{1} RPM（运转 {2}，停止 {3}）",
                    step.Index, step.Rpm, step.RunTimeText, step.StopTimeText);
            }
            else
            {
                SafeStopSpindle();
                step.State = "Stopping";
                SetStatusLed("StartStop", false);
                SetStatusLed("AtSpeed", false);
                SetStatusLed("Stopped", true);
                HintText = string.Format("正在执行第 {0} 步：停机等待（{1}）", step.Index, step.StopTimeText);
            }

            _timer.Start();
            RefreshAllBindings();
        }

        private void ResumeCurrentStepPhase()
        {
            if (_currentIndex < 0 || _currentIndex >= Steps.Count) return;
            var cur = Steps[_currentIndex];

            if (cur.IsInRunPhase)
            {
                // State 当前为 Paused，调用 SafeRunStep 会重新下发转速并打开主轴
                SafeRunStep(cur);
                cur.State = "Running";
                SetStatusLed("MotorConnect", true);
                SetStatusLed("StartStop", true);
                SetStatusLed("Stopped", false);
                HintText = string.Format("继续执行第 {0} 步运转阶段（{1} RPM）", cur.Index, cur.Rpm);
            }
            else
            {
                SafeStopSpindle();
                cur.State = "Stopping";
                SetStatusLed("StartStop", false);
                SetStatusLed("AtSpeed", false);
                SetStatusLed("Stopped", true);
                HintText = string.Format("继续执行第 {0} 步停止冷却阶段", cur.Index);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!_started || _isPaused || _currentIndex < 0 || _currentIndex >= Steps.Count)
            {
                _timer.Stop();
                return;
            }

            var step = Steps[_currentIndex];
            double dt = TickMilliseconds / 1000.0;

            if (step.CycleDurationSeconds <= 0)
            {
                step.MarkDone();
                SafeStopSpindle();
                OnStepFinished(step);
                return;
            }

            bool wasRunPhase = step.IsInRunPhase;
            step.ElapsedSeconds = Math.Min(step.CycleDurationSeconds, step.ElapsedSeconds + dt);
            bool isNowRunPhase = step.IsInRunPhase;

            // 从运转阶段平滑切换到停止冷却阶段 -> 真正下发 CloseSpindle 停主轴
            if (wasRunPhase && !isNowRunPhase)
            {
                SafeStopSpindle();
                step.State = "Stopping";
                SetStatusLed("StartStop", false);
                SetStatusLed("AtSpeed", false);
                HintText = string.Format("第 {0} 步进入停止冷却阶段（剩余 {1}）",
                    step.Index, StepItem.FormatMinSec(step.CycleDurationSeconds - step.ElapsedSeconds));
            }
            else if (isNowRunPhase && step.State != "Running")
            {
                step.State = "Running";
            }

            // 更新右侧实时参数显示与指示灯
            UpdateSimulatedTelemetry(step, isNowRunPhase, dt);

            if (step.ElapsedSeconds >= step.CycleDurationSeconds - 0.001 || Math.Abs(step.Progress - 100.0) < 0.01)
            {
                step.MarkDone();
                SafeStopSpindle();
                OnStepFinished(step);
            }

            NotifyOverall();
            RefreshTelemetryBindings();
        }

        private void OnStepFinished(StepItem finishedStep)
        {
            int finishedIndex = _currentIndex;
            bool allDone = Steps.All(s => s.IsDone);

            // ========== 按步运行模式：本步结束后自动停下并选中下一步 ==========
            if (_mode == AxisExecutionMode.SingleStep)
            {
                _timer.Stop();
                SafeStopSpindle();

                _started = false;
                _isPaused = false;
                _mode = AxisExecutionMode.Idle;
                _currentIndex = -1;

                ResetTelemetryToIdle();
                UpdateIdleLeds();

                int nextIdx = finishedIndex + 1;
                if (nextIdx < Steps.Count)
                {
                    SelectedStep = Steps[nextIdx];
                    StepsGrid.ScrollIntoView(SelectedStep);
                    HintText = string.Format("第 {0} 步已完成，已选中第 {1} 步，点击「按步运行」继续",
                        finishedStep.Index, SelectedStep.Index);
                    ShowToast(string.Format("步骤 {0}「{1}」已完成，点击「按步运行」执行第 {2} 步",
                        finishedStep.Index, finishedStep.Title, SelectedStep.Index));
                }

                if (allDone)
                {
                    _isCompleted = true;
                    HintText = "全部跑合步骤已执行完毕";
                    RefreshAllBindings();
                    ShowCompletion();
                    return;
                }

                RefreshAllBindings();
                return;
            }

            // ========== 连续运行模式：自动进入下一个未完成步骤 ==========
            int nextContinuousIdx = -1;
            for (int i = finishedIndex + 1; i < Steps.Count; i++)
            {
                if (!Steps[i].IsDone)
                {
                    nextContinuousIdx = i;
                    break;
                }
            }

            if (nextContinuousIdx >= 0)
            {
                ShowToast(string.Format("步骤 {0}「{1}」已完成", finishedStep.Index, finishedStep.Title));
                StartStepAt(nextContinuousIdx);
            }
            else
            {
                _timer.Stop();
                SafeStopSpindle();

                _started = false;
                _isPaused = false;
                _mode = AxisExecutionMode.Idle;
                _currentIndex = -1;
                _isCompleted = true;

                ResetTelemetryToIdle();
                UpdateIdleLeds();
                HintText = "全部跑合步骤已执行完毕";
                RefreshAllBindings();
                ShowCompletion();
            }
        }

        private void ResetAll()
        {
            _timer.Stop();
            SafeStopSpindle();

            _currentIndex = -1;
            _started = false;
            _isPaused = false;
            _isCompleted = false;
            _mode = AxisExecutionMode.Idle;
            HideToast();

            ResetStepsOnly();

            if (Steps.Count > 0)
            {
                SelectedStep = Steps[0];
                StepsGrid.ScrollIntoView(SelectedStep);
            }

            ResetTelemetryToIdle();
            UpdateIdleLeds();
            HintText = "提示：停止状态下可双击表格修改 RPM、运转时间、停止时间";
            RefreshAllBindings();
        }

        private void ResetStepsOnly()
        {
            foreach (var step in Steps)
            {
                step.ResetProgress();
            }
        }

        private void SafeRunStep(StepItem step)
        {
            if (step == null) return;
            try
            {
                step.RunStep();
            }
            catch (Exception ex)
            {
                SetStatusLed("StartFault", true);
                ShowToast("主轴启动异常：" + ex.Message);
            }
        }

        private void SafeStopSpindle()
        {
            if (Steps == null || Steps.Count == 0) return;
            try
            {
                Steps[0].StopStep();
            }
            catch
            {
                // 避免硬件未连接时关闭主轴抛出异常中断界面复位
            }
        }

        #endregion

        #region 实时监控显示与指示灯更新

        private void UpdateSimulatedTelemetry(StepItem currentStep, bool isRunningPhase, double dt)
        {
            double maxRpm = Math.Max(1.0, GetMaxSpindleSpeed());
            double targetRpm = isRunningPhase ? currentStep.Rpm : 0.0;
            double rampRate = maxRpm * 0.35 * dt;

            if (_speedRpm < targetRpm)
            {
                _speedRpm = Math.Min(targetRpm, _speedRpm + rampRate);
            }
            else if (_speedRpm > targetRpm)
            {
                _speedRpm = Math.Max(targetRpm, _speedRpm - rampRate * 1.4);
            }

            double loadRatio = _speedRpm / maxRpm;
            //if (_speedRpm > 50)
            //{
            //    _powerWatts = Math.Round(18.0 + loadRatio * loadRatio * 240.0, 0);
            //    _busVoltage = Math.Round(48.3 - loadRatio * 0.4, 1);
            //    _currentAmps = Math.Round(_powerWatts / Math.Max(1.0, _busVoltage), 1);
            //    _motorTemp = Math.Min(42.0, _motorTemp + 0.06 * loadRatio * dt);
            //    _inverterTemp = Math.Min(48.0, _inverterTemp + 0.08 * loadRatio * dt);
            //}
           // else
            {
                _speedRpm = 0;
                _powerWatts = 0;
                _busVoltage =0;
                _currentAmps = 0;
                _motorTemp = /*Math.Max(21.0, _motorTemp - 0.05 * dt)*/0;
                _inverterTemp = /*Math.Max(26.0, _inverterTemp - 0.06 * dt)*/0;
            }

            bool atSpeed = isRunningPhase && targetRpm > 0 && Math.Abs(_speedRpm - targetRpm) <= targetRpm * 0.02;
            bool stopped = _speedRpm <= 1.0;

            SetStatusLed("StartStop", isRunningPhase);
            SetStatusLed("MotorConnect", true);
            SetStatusLed("AtSpeed", atSpeed);
            SetStatusLed("Stopped", stopped);
        }

        private void ResetTelemetryToIdle()
        {
            _speedRpm = 0;
            _powerWatts = 0;
            _busVoltage = 0;
            _currentAmps = 0;
            _motorTemp = 0;
            _inverterTemp = 0;
        }

        private void UpdateIdleLeds()
        {
            SetStatusLed("StartStop", false);
            SetStatusLed("MotorConnect", false);
            SetStatusLed("MaxPower", false);
            SetStatusLed("MaxCurrent", false);
            SetStatusLed("AtSpeed", false);
            SetStatusLed("Stopped", true);
        }

        private void ClearAllFaultLeds()
        {
            foreach (var led in _ledMap.Values)
            {
                if (led.IsFault)
                {
                    led.IsOn = false;
                }
            }
        }

        #endregion

        #region 提示框、浮层 Toast 与属性通知

        /// <summary>全部完成：顶部浮层与模态弹框同时提示（保留原 ShowCompletion 逻辑）</summary>
        private void ShowCompletion()
        {
            string message = string.Format("全部流程已完成，共 {0} 个步骤", Steps.Count);
            ShowToast(message);
            ShowTip(message + "。");
        }

        /// <summary>模态弹框（保留原 DialogWindow 调用）</summary>
        private void ShowTip(string message)
        {
            var dialog = new DialogWindow(Lang.T("流程提示"), message) { Owner = this };
            dialog.ShowDialog();
        }

        /// <summary>浮层提示，2.2 秒后自动淡出，不打断流程</summary>
        private void ShowToast(string message)
        {
            ToastText.Text = message;
            Toast.Visibility = Visibility.Visible;
            Toast.BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150)));

            _toastTimer.Stop();
            _toastTimer.Start();
        }

        /// <summary>立即隐藏浮层提示</summary>
        private void HideToast()
        {
            _toastTimer.Stop();
            if (Toast.Visibility != Visibility.Visible) return;

            var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(250));
            fade.Completed += delegate
            {
                Toast.Visibility = Visibility.Collapsed;
            };
            Toast.BeginAnimation(OpacityProperty, fade);
        }

        private void ToastTimer_Tick(object sender, EventArgs e)
        {
            HideToast();
        }

        private static string FormatHourMinSec(double seconds)
        {
            int total = (int)Math.Round(Math.Max(0, seconds));
            int hours = total / 3600;
            int mins = (total % 3600) / 60;
            int secs = total % 60;
            return string.Format("{0:D2}:{1:D2}:{2:D2}", hours, mins, secs);
        }

        private static Brush CreateFrozenBrush(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        private void RefreshAllBindings()
        {
            OnPropertyChanged("CanEditSteps");
            OnPropertyChanged("CanRun");
            OnPropertyChanged("CanStepRun");
            OnPropertyChanged("CanStop");
            OnPropertyChanged("CanPause");
            OnPropertyChanged("CanExit");
            OnPropertyChanged("PauseButtonText");
            OnPropertyChanged("StartButtonText");
            OnPropertyChanged("BannerText");
            OnPropertyChanged("BannerBrush");
            OnPropertyChanged("RunModeBadge");
            OnPropertyChanged("ActiveStepNumber");
            NotifyOverall();
            RefreshTelemetryBindings();
        }

        private void NotifyOverall()
        {
            OnPropertyChanged("OverallProgress");
            OnPropertyChanged("ProgressText");
            OnPropertyChanged("CompletedText");
            OnPropertyChanged("TotalTimeText");
            OnPropertyChanged("ElapsedTimeText");
            OnPropertyChanged("RemainingTimeText");
        }

        private void RefreshTelemetryBindings()
        {
            OnPropertyChanged("SpeedRpmText");
            OnPropertyChanged("PowerWattsText");
            OnPropertyChanged("BusVoltageText");
            OnPropertyChanged("CurrentAmpsText");
            OnPropertyChanged("MotorTempText");
            OnPropertyChanged("InverterTempText");
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string name = null)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(name));
            }
        }

        #endregion
    }
}
