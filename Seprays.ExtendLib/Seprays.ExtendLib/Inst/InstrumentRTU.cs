
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.CodeDom.Compiler;
using Microsoft.CSharp;
using System.Reflection;
namespace Seprays.WindSpeedInst
{

    public class ModbusRtuInst : IWindInst
    {

        private const byte PAGE_END_BIT = 0x0D;
    
        public int _timeout = 1500;
        IntPtr m_hComm = IntPtr.Zero;
        private string _portName = string.Empty;
        private int _baudRate = 9600;
        private Parity _parity = Parity.None;
        private int _dataBits = 8;
        private StopBits _stopBits = StopBits.One;
        private int _writeTimeout = 1200;
        private int _readTimeout = 3000;
        private bool _isopen = false;
        private bool _isstart = false;
        private ModbusItems MdsItems = new ModbusItems();
        private Modbus_RTU ModbusRTU = new Modbus_RTU();
        private byte DeviceAddr = 1;
        private string strErrMsg = "";
        private System.Timers.Timer tmrPortScan;
        private int _scanRunning = 0;
        private string strShowValue = "0";
        /// <summary>
        /// 写锁
        /// </summary>
        private object _writeObject = new object();

        public ModbusRtuInst()
        {
            //用线程还是定时器，反正要求时效不高，用定时器能满足
            tmrPortScan = new System.Timers.Timer();
            tmrPortScan.Interval = 200;
            tmrPortScan.Enabled = false;
            tmrPortScan.AutoReset = true;
            tmrPortScan.Elapsed += OnScanData;
         

        }

        /// <summary>
        /// 是否允许使用扫码枪
        /// </summary>
        public bool IsStart
        {
            get
            {
                return _isstart;
            }
            set
            {
                _isstart = value;
            }
        }
        /// <summary>
        /// 读取扫码超时时常
        /// </summary>
        public int Timeout
        {
            get
            {
                return _timeout;
            }
            set
            {
                _timeout = value;
            }
        }


        /// <summary>
        /// 串口是否开启
        /// </summary>
        public bool IsOpen
        {
            get
            {
                return _isopen;
            }
        }
        /// <summary>
        /// 串口名称
        /// </summary>
        public string PortName
        {
            set
            {
                _portName = value;
            }
            get
            {
                return _portName;
            }
        }
        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate
        {
            set
            {
                _baudRate = value;
            }
            get
            {
                return _baudRate;
            }

        }
        /// <summary>
        /// 奇偶校验位
        /// </summary>
        public Parity Parity
        {
            set
            {
                _parity = value;
            }
            get
            {
                return _parity;
            }

        }
        /// <summary>
        /// 停止位
        /// </summary>
        public StopBits StopBits
        {
            set
            {
                _stopBits = value;
            }
            get
            {
                return _stopBits;
            }
        }
        /// <summary>
        /// 数据位
        /// </summary>
        public int DataBits
        {
            set
            {
                _dataBits = value;
            }
            get
            {
                return _dataBits;
            }

        }
        /// <summary>
        /// 写超时
        /// </summary>
        public int WriteTimeout
        {
            set
            {
                _writeTimeout = value;
            }
            get
            {
                return _writeTimeout;
            }
        }
        /// <summary>
        /// 读超时
        /// </summary>
        public int ReadTimeout
        {
            set
            {
                _readTimeout = value;
            }
            get
            {
                return _readTimeout;
            }
        }
        /// <summary>
        /// 更新参数
        /// </summary>
        /// <param name="parameter">格式:端口号,校验位,波特率,数据位,停止位,读超时,写超时</param>
        public virtual bool SetPortPar(string parameter)
        {
            _isstart = false;
            if (string.IsNullOrWhiteSpace(parameter)) return false;
            // com1,2,9600,8,1,3000,3000
            // 端口号,校验位,波特率,数据位,停止位,读超时,写超时
            string[] arr = parameter.Split(',');

            if (arr.Length > 0) _portName = arr[0];  //_portName;
            if (arr.Length > 1) _parity = (Parity)Convert.ToInt32(arr[1]);  //_parity;
            if (arr.Length > 2) _baudRate = Convert.ToInt32(arr[2]);//_baudRate;
            if (arr.Length > 3) _dataBits = Convert.ToInt32(arr[3]);//_dataBits;
            if (arr.Length > 4) _stopBits = (StopBits)Convert.ToInt32(arr[4]);//_stopBits;
            if (arr.Length > 5) _readTimeout = Convert.ToInt32(arr[5]);//_readTimeout;
            if (arr.Length > 6) _writeTimeout = Convert.ToInt32(arr[6]);//_writeTimeout;
            lock (ModbusRTU)
            {
               return  ModbusRTU.Open(_portName, _baudRate, _parity, _dataBits, _stopBits);
            }



            

        }

        /// <summary>
        /// 更新参数
        /// </summary>
        /// <param name="parameter">格式:端口号,校验位,波特率,数据位,停止位,读超时,写超时</param>
        public virtual bool LoadFormula(string parFile)
        {
            if (string.IsNullOrWhiteSpace(parFile)) return false;
           MdsItems.Data.Clear();
            this.MdsItems = ModbusItems.LoadFromXml(parFile);
            if (this.MdsItems == null)
            {
                strErrMsg = "配置文件打开失败(文件内容有可能被破坏)";
         
                return false;
            }
            for (int i = 0; i < this.MdsItems.Data.Count; i++)
            {
                this.AddItem(this.MdsItems.Data[i], false);
            }
            return true;
        }

        private void AddItem(ModbusItems.ItemConfig data, bool IsAdd = true)
        {
            lock (ModbusRTU)
            {
                if (IsAdd)
                {
                    this.MdsItems.Data.Add(data);
                }
                int num = (int)((data.DataArea < ModbusItems.ModbusArea.A) ? data.DataArea : (data.DataArea + 1));
                         
               
            
               
            }
        }


        /// <summary>
        /// 打开扫码枪
        /// </summary>
        /// <param name="parameter">格式:端口号,校验位,波特率,数据位,停止位,读超时,写超时</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public  virtual bool Open( string parameter,ref int err)
        {
         
            if (_isopen) return true;
            try
            {
                SetPortPar(parameter);
                //lock (ModbusRTU)
                //{
                //    ModbusRTU.Open(_portName, _baudRate, _parity, _dataBits, _stopBits);
                //}
                tmrPortScan.Enabled = true;
                tmrPortScan.Stop();
                //目前只读风速
                MdsItems.Data.Clear();
           
                this.AddItem(new ModbusItems.ItemConfig(0, ModbusItems.ModbusArea.V, ModbusItems.ModbusType.UInt16, "", 0, 1, ""), true);
                _isopen = true;
             
                return true;
            }
            catch (Exception ex)
            {
                _isopen = false;
                _isstart = false;
                throw new Exception(ex.Message);
                
            }
          
        
        


        }



        /// <summary>
        /// 关闭扫码枪
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public virtual bool Close(ref int err)
        {
            tmrPortScan.Stop();
            Thread.Sleep(1000);
            tmrPortScan.Enabled = false;
            MdsItems.Data.Clear();
            try
            {   if(_isopen)
                 {
                    ModbusRTU.Close();
                 
                }
                _isopen = false;
                _isstart = false;
                return true;
            }
            catch 
            {

                return false;
            }
        }



       
       public virtual bool StartRead()
        {
            if (!_isopen) return false;
         

              strShowValue = "0";
            tmrPortScan.Start();
            return true;
        }
        public virtual bool  StopRead(ref int err)
        {
            if(_isopen)
            {
                tmrPortScan.Stop() ;
                _isstart = false;

            }
            return true;
        }
        private  void OnScanData(Object source, ElapsedEventArgs e)
        {
            if (Interlocked.CompareExchange(ref _scanRunning, 1, 0) != 0)
             return;
            try
            {
                if (_isopen)
                {
                    for (int i = 0; i < MdsItems.Data.Count; i++)
                    {
                        if (!_isopen)
                        {
                            break;
                        }
                        ModbusItems.ItemConfig itemConfig = MdsItems.Data[i];
                        int byteCount = GetByteCount(itemConfig.DataType);
                        ushort[] array = new ushort[itemConfig.DataCount * byteCount];
                        int num = 0;
                        lock (ModbusRTU)
                        {
                            try
                            {
                                num = ModbusRTU.Read(DeviceAddr, (Modbus_RTU.ModbusType)itemConfig.DataArea, (ushort)itemConfig.DataAddr, array, (ushort)array.Length);
                            }
                            catch
                            {
                            }
                        }
                        if (num != 0)
                        {
                            continue;
                        }
                        string strShowValue = "";
                        byte[] array2 = new byte[4];
                        //if (chkHexShow.Checked)
                        //{
                        //    for (int j = 0; j < array.Length; j++)
                        //    {
                        //        array2[0] = (byte)((uint)(array[j] >> 8) & 0xFFu);
                        //        array2[1] = (byte)(array[j] & 0xFFu);
                        //        string text = strShowValue;
                        //        strShowValue = text + array2[0].ToString("X2") + " " + array2[1].ToString("X2") + " ";
                        //    }
                        //}
                        //else
                        {
                            byte[] array3 = new byte[itemConfig.DataCount * 2];
                            int num2 = 0;
                            for (int k = 0; k < itemConfig.DataCount; k++)
                            {
                                string text2 = "";
                                switch (itemConfig.DataType)
                                {
                                    case ModbusItems.ModbusType.Int16:
                                    case ModbusItems.ModbusType.UInt16:
                                    case ModbusItems.ModbusType.ASCII:
                                    case ModbusItems.ModbusType.UTF8:
                                        if (itemConfig.ByteOrder == 0)
                                        {
                                            array2[0] = (byte)((uint)(array[0] >> 8) & 0xFFu);
                                            array2[1] = (byte)(array[0] & 0xFFu);
                                        }
                                        else
                                        {
                                            array2[0] = (byte)(array[0] & 0xFFu);
                                            array2[1] = (byte)((uint)(array[0] >> 8) & 0xFFu);
                                        }
                                        if (itemConfig.DataType == ModbusItems.ModbusType.Int16)
                                        {
                                            text2 = BitConverter.ToInt16(array2, 0).ToString();
                                            break;
                                        }
                                        if (itemConfig.DataType == ModbusItems.ModbusType.UInt16)
                                        {
                                            text2 = BitConverter.ToUInt16(array2, 0).ToString();
                                            break;
                                        }
                                        array3[num2++] = array2[0];
                                        array3[num2++] = array2[1];
                                        break;
                                    case ModbusItems.ModbusType.Int32:
                                    case ModbusItems.ModbusType.UInt32:
                                    case ModbusItems.ModbusType.Float:
                                        if (itemConfig.ByteOrder == 0)
                                        {
                                            array2[0] = (byte)((uint)(array[0] >> 8) & 0xFFu);
                                            array2[1] = (byte)(array[0] & 0xFFu);
                                            array2[2] = (byte)((uint)(array[1] >> 8) & 0xFFu);
                                            array2[3] = (byte)(array[1] & 0xFFu);
                                        }
                                        else if (itemConfig.ByteOrder == 1)
                                        {
                                            array2[0] = (byte)(array[0] & 0xFFu);
                                            array2[1] = (byte)((uint)(array[0] >> 8) & 0xFFu);
                                            array2[2] = (byte)(array[1] & 0xFFu);
                                            array2[3] = (byte)((uint)(array[1] >> 8) & 0xFFu);
                                        }
                                        else if (itemConfig.ByteOrder == 2)
                                        {
                                            array2[0] = (byte)((uint)(array[1] >> 8) & 0xFFu);
                                            array2[1] = (byte)(array[1] & 0xFFu);
                                            array2[2] = (byte)((uint)(array[0] >> 8) & 0xFFu);
                                            array2[3] = (byte)(array[0] & 0xFFu);
                                        }
                                        else
                                        {
                                            array2[0] = (byte)(array[1] & 0xFFu);
                                            array2[1] = (byte)((uint)(array[1] >> 8) & 0xFFu);
                                            array2[2] = (byte)(array[0] & 0xFFu);
                                            array2[3] = (byte)((uint)(array[0] >> 8) & 0xFFu);
                                        }
                                        text2 = ((itemConfig.DataType != ModbusItems.ModbusType.Int32) ? ((itemConfig.DataType != ModbusItems.ModbusType.UInt32) ? BitConverter.ToSingle(array2, 0).ToString() : BitConverter.ToUInt32(array2, 0).ToString()) : BitConverter.ToInt32(array2, 0).ToString());
                                        break;
                                }
                                if (itemConfig.DataType == ModbusItems.ModbusType.ASCII)
                                {
                                    text2 = Encoding.ASCII.GetString(array3);
                                }
                                else if (itemConfig.DataType == ModbusItems.ModbusType.UTF8)
                                {
                                    text2 = Encoding.UTF8.GetString(array3);
                                }
                                //if (itemConfig.Code != null && itemConfig.Code.Length > 0)
                                //{
                                //    text2 = RunCode(itemConfig.Code, text2).ToString();
                                //}
                                strShowValue = strShowValue + text2 + " ";
                                _isstart = true;
                            }
                        }

                    }
                }
            }
            finally
             {
                Interlocked.Exchange(ref _scanRunning, 0);
                }
            }
      
        private int GetByteCount(ModbusItems.ModbusType mt)
        {
            int result = 1;
            switch (mt)
            {
                case ModbusItems.ModbusType.Int16:
                case ModbusItems.ModbusType.UInt16:
                case ModbusItems.ModbusType.ASCII:
                case ModbusItems.ModbusType.UTF8:
                    result = 1;
                    break;
                case ModbusItems.ModbusType.Int32:
                case ModbusItems.ModbusType.UInt32:
                case ModbusItems.ModbusType.Float:
                    result = 2;
                    break;
            }
            return result;
        }
       public virtual string GetResult()
        {

            return strShowValue;

        }




    }
}
