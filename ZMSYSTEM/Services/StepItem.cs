using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Seprays.Model;

namespace ZMSYSTEM.Services
{
    /// <summary>
    /// 单个跑合流程步骤的状态模型（已整合 Run In 参数、运转/停止双阶段及主轴硬件控制）
    /// </summary>
    public class StepItem : INotifyPropertyChanged
    {
        private int _index;
        private string _title;
        private string _description;
        private string _state = "Pending";
        private double _progress;
        private double _elapsedSeconds;
        private double _speedRate;
        private int _runType = 1; // 0: 仅定时器/停机  1: 运行主轴
        private int _rpm;
        private double _runDurationSeconds = 60;
        private double _stopDurationSeconds;
        private int _maxSpeedReference = 60000;

        public int Index
        {
            get { return _index; }
            set
            {
                if (_index == value) return;
                _index = value;
                OnPropertyChanged();
                OnPropertyChanged("IndexDisplay");
            }
        }
        private const string RunDateStorageFormat = "yyyy-MM-dd";
         // 兼容历史版本与不同 Windows 区域格式（中文、印度英文、美式/欧式英文等）已写入的旧 SepraysSoft.run
       private static readonly string[] SupportedRunDateFormats =
        {
           "yyyy-MM-dd",
            "yyyy/M/d",
            "yyyy/MM/dd",
            "yyyy-M-d",
            "dd-MM-yyyy",
            "d-M-yyyy",
            "dd/MM/yyyy",
            "d/M/yyyy",
            "M/d/yyyy",
            "MM/dd/yyyy",
            "dd.MM.yyyy",
        };
        private static string EncodeRunDate(DateTime date)
       {
           return Convert.ToBase64String(
               Encoding.UTF8.GetBytes(date.ToString(RunDateStorageFormat, CultureInfo.InvariantCulture)));
       }
    public string Title
        {
            get
            {
                if (!string.IsNullOrEmpty(_title)) return _title;
                return string.Format("步骤 {0} ({1} RPM)", Index, Rpm);
            }
            set
            {
                if (_title == value) return;
                _title = value;
                OnPropertyChanged();
            }
        }

        public string Description
        {
            get
            {
                if (!string.IsNullOrEmpty(_description)) return _description;
                return string.Format("运转 {0} / 停止 {1}", RunTimeText, StopTimeText);
            }
            set
            {
                if (_description == value) return;
                _description = value;
                OnPropertyChanged();
            }
        }

        /// <summary>最大转速参考值（来自 global.LeftSpindle.MaxSpeed，用于 RPM 与 SpeedRate 换算）</summary>
        public int MaxSpeedReference
        {
            get { return _maxSpeedReference; }
            set { _maxSpeedReference = value > 0 ? value : 60000; }
        }

        /// <summary>速度比例（0.0 ~ 1.0），兼容原有逻辑</summary>
        public double SpeedRate
        {
            get { return _speedRate; }
            set
            {
                double v = value < 0 ? 0 : value;
                if (Math.Abs(_speedRate - v) < 0.0001) return;
                _speedRate = v;
                _rpm = (int)Math.Round(_speedRate * MaxSpeedReference);
                OnPropertyChanged();
                OnPropertyChanged("Rpm");
            }
        }

        /// <summary>0: 定时器/纯停机  1: 运行主轴，兼容原有逻辑</summary>
        public int RunType
        {
            get { return _runType; }
            set
            {
                if (_runType == value) return;
                _runType = value;
                OnPropertyChanged();
            }
        }

        /// <summary>目标转速 (RPM)，表格中可直接双击编辑</summary>
        public int Rpm
        {
            get { return _rpm; }
            set
            {
                int v = value < 0 ? 0 : value;
                if (_rpm == v) return;
                _rpm = v;
                if (MaxSpeedReference > 0)
                {
                    _speedRate = (double)_rpm / MaxSpeedReference;
                    OnPropertyChanged("SpeedRate");
                }
                OnPropertyChanged();
                OnPropertyChanged("Title");
            }
        }

        /// <summary>运转时间（秒）</summary>
        public double RunDurationSeconds
        {
            get { return _runDurationSeconds; }
            set
            {
                double v = value < 0 ? 0 : value;
                if (Math.Abs(_runDurationSeconds - v) < 0.001) return;
                _runDurationSeconds = v;
                NotifyDurationChanged();
            }
        }

        /// <summary>停止时间（秒）</summary>
        public double StopDurationSeconds
        {
            get { return _stopDurationSeconds; }
            set
            {
                double v = value < 0 ? 0 : value;
                if (Math.Abs(_stopDurationSeconds - v) < 0.001) return;
                _stopDurationSeconds = v;
                NotifyDurationChanged();
            }
        }

        /// <summary>循环时间（秒）= 运转时间 + 停止时间</summary>
        public double CycleDurationSeconds
        {
            get { return RunDurationSeconds + StopDurationSeconds; }
        }

        /// <summary>兼容原代码的步骤总时长属性（秒）</summary>
        public double DurationSeconds
        {
            get { return CycleDurationSeconds; }
            set
            {
                double v = value < 1 ? 1 : value;
                RunDurationSeconds = v;
                StopDurationSeconds = 0;
            }
        }

        /// <summary>表格显示：循环时间 (mm:ss)</summary>
        public string CycleTimeText
        {
            get { return FormatMinSec(CycleDurationSeconds); }
        }

        /// <summary>表格显示/编辑：运转时间 (mm:ss 或 纯秒数)</summary>
        public string RunTimeText
        {
            get { return FormatMinSec(RunDurationSeconds); }
            set
            {
                double parsed;
                if (TryParseDuration(value, out parsed))
                {
                    RunDurationSeconds = parsed;
                }
                else
                {
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>表格显示/编辑：停止时间 (mm:ss 或 纯秒数)</summary>
        public string StopTimeText
        {
            get { return FormatMinSec(StopDurationSeconds); }
            set
            {
                double parsed;
                if (TryParseDuration(value, out parsed))
                {
                    StopDurationSeconds = parsed;
                }
                else
                {
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>当前步骤已执行秒数（包含运转与停止阶段）</summary>
        public double ElapsedSeconds
        {
            get { return _elapsedSeconds; }
            set
            {
                double total = CycleDurationSeconds;
                double clamped = Math.Max(0, Math.Min(total, value));
                if (Math.Abs(_elapsedSeconds - clamped) < 0.0001) return;
                _elapsedSeconds = clamped;
                OnPropertyChanged();
                Progress = total > 0 ? (clamped / total) * 100.0 : 100.0;
            }
        }

        /// <summary>当前是否处于运转阶段（否则为停止冷却阶段）</summary>
        public bool IsInRunPhase
        {
            get { return RunType == 1 && RunDurationSeconds > 0 && ElapsedSeconds < RunDurationSeconds; }
        }

        /// <summary>Pending / Running / Stopping / Paused / Done</summary>
        public string State
        {
            get { return _state; }
            set
            {
                if (_state == value) return;
                _state = value;
                OnPropertyChanged();
                OnPropertyChanged("IsPending");
                OnPropertyChanged("IsRunning");
                OnPropertyChanged("IsStopping");
                OnPropertyChanged("IsPaused");
                OnPropertyChanged("IsDone");
                OnPropertyChanged("StatusText");
                OnPropertyChanged("IndexDisplay");
            }
        }

        /// <summary>0 ~ 100</summary>
        public double Progress
        {
            get { return _progress; }
            set
            {
                double clamped = Math.Max(0, Math.Min(100, value));
                if (Math.Abs(_progress - clamped) < 0.001) return;
                _progress = clamped;
                OnPropertyChanged();
                OnPropertyChanged("ProgressText");
                OnPropertyChanged("StatusText");
            }
        }

        public bool IsPending { get { return _state == "Pending"; } }
        public bool IsRunning { get { return _state == "Running"; } }
        public bool IsStopping { get { return _state == "Stopping"; } }
        public bool IsPaused { get { return _state == "Paused"; } }
        public bool IsDone { get { return _state == "Done"; } }

        public string IndexDisplay
        {
            get
            {
                if (_state == "Done") return Index + " ✓";
                if (_state == "Running" || _state == "Stopping") return Index + " ▶";
                if (_state == "Paused") return Index + " ❚❚";
                return Index.ToString();
            }
        }

        public string StatusText
        {
            get
            {
                if (_state == "Running") return string.Format("运转中 {0:0}%", _progress);
                if (_state == "Stopping") return string.Format("停机中 {0:0}%", _progress);
                if (_state == "Paused") return string.Format("已暂停 {0:0}%", _progress);
                if (_state == "Done") return "✓ 已完成";
                return "等待中";
            }
        }

        public string ProgressText
        {
            get { return IsDone ? "100%" : string.Format("{0:0}%", _progress); }
        }

        /// <summary>
        /// 启动当前步骤对应的主轴转速（保留原有 Seprays.Model 硬件控制逻辑）
        /// </summary>
        public void RunStep()
        {
            int err = 0;
            if (_state == "Running" || _state == "Done" || RunType == 0)
                return;

            int leftTargetSpeed = Rpm > 0 ? Rpm : (int)(SpeedRate * global.LeftSpindle.MaxSpeed);
            global.LeftSpindle.RunSpeed = leftTargetSpeed;
            global.LeftSpindle.OpenSpindle(ref err);

            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                int rightTargetSpeed = (int)(SpeedRate * global.RightSpindle.MaxSpeed);
                if (rightTargetSpeed <= 0 && Rpm > 0) rightTargetSpeed = Rpm;
                global.RightSpindle.RunSpeed = rightTargetSpeed;
                global.RightSpindle.OpenSpindle(ref err);
            }
        }

        /// <summary>
        /// 关闭主轴（保留原有 Seprays.Model 硬件控制逻辑）
        /// </summary>
        public void StopStep()
        {
            int err = 0;
            global.LeftSpindle.CloseSpindle(ref err);
            if (global.systemParameter.spindlesType == SpindlesType.DoubleCutter)
            {
                global.RightSpindle.CloseSpindle(ref err);
            }
        }

        /// <summary>重置当前步骤进度与状态</summary>
        public void ResetProgress()
        {
            _elapsedSeconds = 0;
            _progress = 0;
            OnPropertyChanged("ElapsedSeconds");
            OnPropertyChanged("Progress");
            OnPropertyChanged("ProgressText");
            State = "Pending";
        }

        /// <summary>将当前步骤直接标记为完成</summary>
        public void MarkDone()
        {
            _elapsedSeconds = CycleDurationSeconds;
            _progress = 100;
            OnPropertyChanged("ElapsedSeconds");
            OnPropertyChanged("Progress");
            OnPropertyChanged("ProgressText");
            State = "Done";
        }

        private void NotifyDurationChanged()
        {
            OnPropertyChanged("RunDurationSeconds");
            OnPropertyChanged("StopDurationSeconds");
            OnPropertyChanged("CycleDurationSeconds");
            OnPropertyChanged("DurationSeconds");
            OnPropertyChanged("RunTimeText");
            OnPropertyChanged("StopTimeText");
            OnPropertyChanged("CycleTimeText");
            OnPropertyChanged("Description");
        }

        public static string FormatMinSec(double seconds)
        {
            int total = (int)Math.Round(Math.Max(0, seconds));
            int mins = total / 60;
            int secs = total % 60;
            return string.Format("{0:D2}:{1:D2}", mins, secs);
        }

        public static bool TryParseDuration(string text, out double seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string s = text.Trim();

            if (s.Contains(":"))
            {
                string[] parts = s.Split(':');
                int a, b, c;
                if (parts.Length == 2 && int.TryParse(parts[0], out a) && int.TryParse(parts[1], out b) && a >= 0 && b >= 0)
                {
                    seconds = a * 60 + b;
                    return true;
                }
                if (parts.Length == 3 && int.TryParse(parts[0], out a) && int.TryParse(parts[1], out b) && int.TryParse(parts[2], out c) && a >= 0 && b >= 0 && c >= 0)
                {
                    seconds = a * 3600 + b * 60 + c;
                    return true;
                }
                return false;
            }

            double val;
            if (double.TryParse(s, out val) && val >= 0)
            {
                seconds = val;
                return true;
            }
            return false;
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

        #region 原有运行日期记录方法（保持完全兼容）

        public static void WriteRunDate()
        {
            string file = AppRunDateFileName;
            //string strDat64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(DateTime.Now.ToShortDateString()));
            string strDat64 = EncodeRunDate(DateTime.Now);
            if (File.Exists(file))
            {
                File.WriteAllText(file, strDat64);
            }
        }

        public static DateTime GetRunDate()
        {
            string file = AppRunDateFileName;
            DateTime dat = DateTime.Now;
            //FileInfo fi = new FileInfo(AppRunDateFileName);
            //if (fi.Length == 0) // 文件有但为空
            //{
            //    string strDat64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(DateTime.Now.ToShortDateString()));
            //    File.WriteAllText(file, strDat64);
            //    return dat;
            //}
            //if (File.Exists(file))
            //{
            //    string str = File.ReadAllText(file);
            //    string strDate = Encoding.UTF8.GetString(Convert.FromBase64String(str));
            //    dat = DateTime.ParseExact(strDate, "yyyy/M/d", CultureInfo.InvariantCulture);
            //}

            //return dat;
            try
           {
                FileInfo fi = new FileInfo(file);
                 if (!fi.Exists || fi.Length == 0) // 文件不存在或为空
                   {
                    File.WriteAllText(file, EncodeRunDate(dat));
                     return dat;
                    }
        
              string str = File.ReadAllText(file).Trim();
                     if (string.IsNullOrEmpty(str))
                      {
                    File.WriteAllText(file, EncodeRunDate(dat));
                        return dat;
                       }
             
                string strDate = Encoding.UTF8.GetString(Convert.FromBase64String(str)).Trim();
             
                DateTime parsed;
                  if (DateTime.TryParseExact(strDate, SupportedRunDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed) ||
                DateTime.TryParse(strDate, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed) ||
                DateTime.TryParse(strDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                    {
                        // 若旧文件不是标准 yyyy-MM-dd 格式，顺便回写为统一格式，彻底消除后续隐患
                       {
                         try { File.WriteAllText(file, EncodeRunDate(parsed)); } catch { }
                        }
                                       return parsed;
                      }
       
                  // 内容无法解析时重置为当前日期并自愈
                    File.WriteAllText(file, EncodeRunDate(dat));
                              return dat;
                 }
                   catch
                   {
                       // Base64 损坏或文件异常时兜底重置，防止影响回零主流程
                     try {
                            File.WriteAllText(file, EncodeRunDate(dat)); 
                        }
                catch { }

                    return dat;
                   }



            }

        public static string AppRunDateFileName
        {
            get
            {
                string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData, Environment.SpecialFolderOption.Create);
                string text = Path.Combine(folderPath, "Seprays", "soft", "SepraysSoft.run");
                string directoryName = Path.GetDirectoryName(text);
                if (!Directory.Exists(directoryName))
                {
                    Directory.CreateDirectory(directoryName);
                }
                if (!File.Exists(text))
                {
                    FileStream fs = File.Create(text);
                    fs.Close();
                    //string strDat64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(DateTime.Now.ToShortDateString()));
                    string strDat64 = EncodeRunDate(DateTime.Now);
                    File.WriteAllText(text, strDat64);
                }
                return text;
            }
        }

        #endregion
    }

    /// <summary>
    /// 控制器 16 路状态/报警指示灯数据项
    /// </summary>
    public class StatusLedItem : INotifyPropertyChanged
    {
        private bool _isOn;

        public string Key { get; set; }
        public string Label { get; set; }
        public bool IsFault { get; set; }

        public bool IsOn
        {
            get { return _isOn; }
            set
            {
                if (_isOn == value) return;
                _isOn = value;
                OnPropertyChanged();
            }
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
    }
}
