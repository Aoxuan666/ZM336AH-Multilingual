using IoTClient.Clients.Modbus;
using Seprays.Core;
using Seprays.Cutting.Interface;
using Seprays.Model;
using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Seprays.Cutting.Spindle
{
    public class SepraysKM14 : ISepraysSpindle
    {
        private bool _isOpen = false;
        private bool _start = false;
        private int _runSpeed = 3000;
        private int _idleSpeed = 1000;
        private int _maxSpeed = 16000;
        private int _minSpeed = 0;
        private string ipString = "";
        private ModbusTcpClient modbusTcpClient;

        /// <summary>
        /// 静电吹气
        /// </summary>
        private int SpindleCooling;
        /// <summary>
        /// 主轴报警
        /// </summary>
        private int SpindleAlarm;
        /// <summary>
        /// 运动控制卡
        /// </summary>
        private IZMSeries _motion = null;

        /// <summary>
        /// 主轴控制器是否打开
        /// </summary>
        public bool IsOpen
        {
            get
            {
                return _isOpen;
            }
        }


        public bool IsStart
        {
            get
            {
                return _start;
            }
        }

        public int RunSpeed
        {
            get { return _runSpeed; }
            set { _runSpeed = value; }
        }

        public int IdleSpeed
        {
            get { return _idleSpeed; }
            set { _idleSpeed = value; }
        }
        /// <summary>
        /// 最高转速
        /// </summary>
        public int MaxSpeed
        {
            get { return _maxSpeed; }
        }

        /// <summary>
        /// 最低转速   
        /// </summary>
        public int MinSpeed
        {
            get { return _minSpeed; }
        }

        /// <summary>
        /// 速度是否可调
        /// </summary>
        public bool Adjustable
        {
            get { return true; }
        }

        private double _speedRatio = 1;
        /// <summary>
        /// 转速比
        /// </summary>
        public double SpeedRatio
        {
            get { return _speedRatio; }
            set { _speedRatio = value; }
        }


        /// <summary>
        /// 查询速度是否到达
        /// </summary>
        /// <param name="arrive"></param>
        /// <returns></returns>
        public bool CheckSpeed(ref bool arrive,ref int err)
        {
            int currentSpeed = 0;
            int setSpeed = 0;
            try
            {
                setSpeed = ReadInt("758");
                currentSpeed = ReadInt("858");
                if (setSpeed == int.MaxValue || currentSpeed == int.MaxValue)
                {
                    err = (int)SystemErr.Spindle_CheckSpeed_GetSpeed_Err;
                    arrive = false;
                    return false;
                }
                arrive = Math.Abs((currentSpeed/500) - (setSpeed/500)) <= 20;
                return true;
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
                arrive = false;
                return false;
            }
        }

        /// <summary>
        /// 主轴是否停止转动
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public bool ChiefAxisIsRotate(ref bool stop,ref int err)
        {
            int currentSpeed = 0;
            err = 0;
            try
            {
                currentSpeed = ReadInt("858");
                if (currentSpeed == int.MaxValue)
                {
                    err = (int)SystemErr.Spindle_Rotate_Err;
                    stop = false;
                    return false;
                }
                stop = Math.Abs(currentSpeed / 500) <= 5;
                return true;
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
                stop = false;
                return false;
            }
        }

        /// <summary>
        /// 关闭主轴
        /// </summary>
        /// <returns></returns>
        public bool CloseSpindle(ref int err)
        {
            bool isSuccess = false;
            err = 0;
            try
            {
                //close
                bool closeOk = WriteInt("274", 1);
                //enable/release
                bool enableOk = WriteInt("236", 1);
                isSuccess = closeOk && enableOk;
                if(!isSuccess)
                {
                    err = (int)SystemErr.Spindle_Close_Receive_Err;
                }
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
                isSuccess = false;
            }
            return isSuccess;
        }

        /// <summary>
        /// 连接控制器
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool Connect(object parameter)
        {
            bool ret = true;
            try
            {
                SpindleParameter spindle = (SpindleParameter)parameter;
                _motion = spindle.motion;
                ipString = spindle.IP;
                SpindleCooling = spindle.SpindleCooling;
                SpindleAlarm = spindle.SpindleAlarm;

                string[] ipStringArray = ipString.Split(new char[] { ':' }, 2);
                string ipAddress = ipStringArray[0];
                int port = int.Parse(ipStringArray[1]);
                modbusTcpClient?.Close();
                modbusTcpClient = new ModbusTcpClient(ipAddress, port, 3000);
                var result = modbusTcpClient.Open();
                if (result.IsSucceed)
                {
                    _isOpen = true;
                }
                else
                {
                    _isOpen = false;
                    ret = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                _isOpen = false;
                ret = false;
            }
            finally
            {
            }
            return ret;
        }

        /// <summary>
        /// 断开主轴控制器
        /// </summary>
        /// <returns></returns>
        public bool DisConnect()
        {
            bool ret = true;
            try
            {
                if (modbusTcpClient != null)
                {
                    var result = modbusTcpClient.Close();
                    modbusTcpClient = null;
                    if (!result.IsSucceed) ret = false;
                }

                _isOpen = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                ret = false;
            }
            finally
            {
            }
            return ret;
        }

        /// <summary>
        /// 获取速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool GetSpeed(ref int speed,ref int err)
        {
            err = 0;
            try
            {
                speed = ReadInt("858");
                if (speed == int.MaxValue)
                {
                    err = (int)SystemErr.Spindle_GetSpeed_Receive_Err;
                    return false;
                }
                speed = speed / 500;
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 主轴是否报警--待添加指令
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        public bool GetSpindleAlarm(ref bool alarm,ref int err)
        {

            err = 0;
            alarm = false;
            uint ioValue = 0;

            bool ret = _motion.GetInput(SpindleAlarm, ref ioValue, ref err);
            if (!ret)
            {
                err = (int)SystemErr.Spindle_Alarm_Err;
                return false;
            }
            if (ioValue == 1)
            {
                alarm = true;
            }
            else
            {
                alarm = false;
            }
            return true;
        }

        /// <summary>
        /// 启动主轴控制器--这个方法要改 长春的锯片主轴不能重复发启动指令
        /// </summary>
        /// <returns></returns>
        public bool OpenSpindle(ref int err)
        {
            err = 0;
            bool isSuccess = false;
            try
            {
                //enable
                isSuccess = WriteInt("254", 1);
                if (!isSuccess)
                {
                    err = (int)SystemErr.Spindle_Open_Receive_Err;
                    return false;
                }
                Thread.Sleep(500);
                //speed
                isSuccess = SetSpeed(_runSpeed, ref err);
                if (!isSuccess) return false;
                //Start
                isSuccess = WriteInt("752", 1);
                if (!isSuccess)
                {
                    err = (int)SystemErr.Spindle_Open_Receive_Err;
                    return false;
                }
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
                isSuccess = false;
            }
            return isSuccess;
        }

        /// <summary>
        /// 复位主轴  -- 待添加查询主轴状态指令
        /// </summary>
        /// <returns></returns>
        public bool ResetSpindle(ref int err)
        {
            bool isSuccess = false;
            err = 0;
            try
            {
                isSuccess = WriteInt("224", 1);
                if (!isSuccess)
                {
                    err = (int)SystemErr.Spindle_Reset_Receive_Err;
                    return false;
                }
                Thread.Sleep(1000);
                uint ioValue = 0;
                isSuccess = _motion.GetInput(SpindleAlarm, ref ioValue, ref err);
                if (!isSuccess) return false;
                if (ioValue == 1)
                {
                    err = (int)SystemErr.Spindle_Reset_GetAlarm_Err;
                    return false;
                }
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
                isSuccess = false;
            }
            return isSuccess;
        }

        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="speed"></param>
        /// <returns></returns>
        public bool SetSpeed(int speed,ref int err)
        {
            bool isSuccess = false;
            err = 0;
            try
            {
                //speed *1000 /2
                isSuccess = WriteInt("758",speed * 500);
                if(!isSuccess)
                {
                    err =  (int)SystemErr.Spindle_SetSpeed_Receive_Err;
                }
            }
            catch (Exception e)
            {
                MyLog.ErrLog(" ERR:" + e);
                isSuccess = false;
            }
            return isSuccess;
        }

        /// <summary>
        /// 切换怠速
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        public bool SwitchIdle(bool state,ref int err)
        {
            err = 0;
            if (state)
            {
                SetSpeed(IdleSpeed,ref err);
                return true;
            }
            else
            {
                SetSpeed(RunSpeed,ref err);
                return true;
            }
        }



        /// <summary>
        /// 向PLC中写入Int类型的数据
        /// </summary>
        /// <param name="startPlcAddress">modbus地址</param>
        /// <param name="value">要写入的数据</param>
        /// <returns></returns>
        private bool WriteInt(string startPlcAddress, int value)
        {
            byte[] bytes = BitConverter.GetBytes(value);
            // 系统端序处理
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            byte[] writeBytes = new byte[] { bytes[0], bytes[1], bytes[2], bytes[3] };

            var result = modbusTcpClient.Write(startPlcAddress, writeBytes);
            Thread.Sleep(50);
            return result.IsSucceed;
        }

        /// <summary>
        /// 从PLC中读取Int类型的数据
        /// </summary>
        /// <param name="startPlcAddress">modbus地址</param>
        /// <returns>读取失败将返回Int的最大值</returns>
        private int ReadInt(string startPlcAddress)
        {
            var result = modbusTcpClient.Read(startPlcAddress, 1, 3, sizeof(int) / 2, false);
            if (!result.IsSucceed) return int.MaxValue;
            byte[] data = ValidateAndExtractData(result.Response, sizeof(int));
            return (data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3];
        }

        /// <summary>
        /// Modbus 响应验证方法
        /// </summary>
        /// <param name="hexResponse">Modbus Tcp响应报文</param>
        /// <param name="expectedByteCount">数据长度</param>
        /// <returns></returns>
        private static byte[] ValidateAndExtractData(string hexResponse, int expectedByteCount)
        {
            if (string.IsNullOrWhiteSpace(hexResponse))
                throw new ArgumentNullException(nameof(hexResponse));

            byte[] response = HexStringToByteArray(hexResponse);

            // 最小长度 = MBAP头(7字节) + 单元标识符(1字节) + 功能码(1字节) + 字节计数(1字节) + 数据
            int minLength = 9 + expectedByteCount;
            if (response.Length < minLength)
                throw new ArgumentException($"响应太短，最小长度应为 {minLength} 字节，实际: {response.Length} 字节");

            // 验证功能码 (03 = 读保持寄存器)
            if (response[7] != 0x03)
                throw new InvalidOperationException($"无效功能码: 0x{response[7]:X2} (期望: 0x03)");

            // 验证字节计数
            byte byteCount = response[8];
            if (byteCount != expectedByteCount)
                throw new InvalidOperationException($"数据长度不匹配，期望: {expectedByteCount} 字节, 实际: {byteCount} 字节");

            // 提取数据部分 (索引9开始)
            byte[] data = new byte[byteCount];
            Array.Copy(response, 9, data, 0, byteCount);
            return data;
        }

        /// <summary>
        /// 将十六进制字符串报文转换为字节数组
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        private static byte[] HexStringToByteArray(string hexString)
        {
            // 移除所有空格和可能的连字符
            hexString = hexString.Replace(" ", "").Replace("-", "");

            if (hexString.Length % 2 != 0)
                throw new ArgumentException("十六进制字符串长度必须为偶数");

            byte[] bytes = new byte[hexString.Length / 2];

            for (int i = 0; i < bytes.Length; i++)
            {
                string hexByte = hexString.Substring(i * 2, 2);
                if (!byte.TryParse(hexByte, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out bytes[i]))
                {
                    throw new FormatException($"无效的十六进制字节: '{hexByte}'");
                }
            }

            return bytes;
        }
    }
}
