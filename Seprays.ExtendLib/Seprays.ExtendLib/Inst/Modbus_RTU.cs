using System;
using System.IO.Ports;
using System.Threading;

namespace Seprays.WindSpeedInst
{

	public class Modbus_RTU
	{
		//
		public event Modbus_RTU.ShowDataHandle ShowData;

	
		~Modbus_RTU()
		{
			this.Close();
		}

	
		public bool Open(string portName, int baudRate, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
		{
			this.serial = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
			try
			{
				this.serial.Open();
			}
			catch
			{
			}
			return this.serial.IsOpen;
		}

		
		public void Close()
		{
			if (this.serial != null && this.serial.IsOpen)
			{
				this.serial.Close();
				
			}
		
		}

	
		public int Read(byte Addr, Modbus_RTU.ModbusType type, ushort DataAddr, out ushort DataValue)
		{
			DataValue = 0;
			if (this.serial == null || !this.serial.IsOpen)
			{
				return -2;
			}
			byte[] array = new byte[2];
			Modbus_RTU.FunctionCode code = Modbus_RTU.FunctionCode.ReadI;
			switch (type)
			{
			case Modbus_RTU.ModbusType.Q:
				code = Modbus_RTU.FunctionCode.ReadQ;
				break;
			case Modbus_RTU.ModbusType.I:
				code = Modbus_RTU.FunctionCode.ReadI;
				break;
			case Modbus_RTU.ModbusType.V:
				code = Modbus_RTU.FunctionCode.ReadVW;
				break;
			case Modbus_RTU.ModbusType.AI:
				code = Modbus_RTU.FunctionCode.ReadAIW;
				break;
			}
			int num;
			lock (this)
			{
				num = RtuData(Addr, code, DataAddr, array, 1);
			}
			if (num == 0)
			{
				switch (type)
				{
				case Modbus_RTU.ModbusType.Q:
				case Modbus_RTU.ModbusType.I:
					DataValue = (ushort)array[0];
					break;
				case Modbus_RTU.ModbusType.V:
				case Modbus_RTU.ModbusType.AI:
					DataValue = (ushort)((int)array[0] << 8 | (int)array[1]);
					break;
				}
			}
			return num;
		}

	
		public int Write(byte Addr, Modbus_RTU.ModbusType type, ushort DataAddr, ushort DataValue)
		{
			if (this.serial == null || !this.serial.IsOpen)
			{
				return -2;
			}
			byte[] array = new byte[2];
			Modbus_RTU.FunctionCode code = Modbus_RTU.FunctionCode.WriteQ;
			switch (type)
			{
			case Modbus_RTU.ModbusType.Q:
				code = Modbus_RTU.FunctionCode.WriteQ;
				array[0] = ((byte)((DataValue > 0) ? byte.MaxValue : 0));
				array[1] = 0;
				break;
			case Modbus_RTU.ModbusType.I:
			case Modbus_RTU.ModbusType.AI:
				return 2;
			case Modbus_RTU.ModbusType.V:
				code = Modbus_RTU.FunctionCode.WriteVW;
				array[1] = (byte)(DataValue & 255);
				array[0] = (byte)(DataValue >> 8);
				break;
			}
			int result;
			lock (this)
			{
				result = this.RtuData(Addr, code, DataAddr, array, 1);
			}
			return result;
		}

	
		public int Read(byte Addr, Modbus_RTU.ModbusType type, ushort DataAddr, ushort[] DataValue, ushort DataNum)
		{
			if (this.serial == null || !this.serial.IsOpen)
			{
				return -2;
			}
			byte[] array = new byte[1024];
			Modbus_RTU.FunctionCode code = Modbus_RTU.FunctionCode.ReadI;
			switch (type)
			{
			case Modbus_RTU.ModbusType.Q:
				code = Modbus_RTU.FunctionCode.ReadQ;
				break;
			case Modbus_RTU.ModbusType.I:
				code = Modbus_RTU.FunctionCode.ReadI;
				break;
			case Modbus_RTU.ModbusType.V:
				code = Modbus_RTU.FunctionCode.ReadVW;
				break;
			case Modbus_RTU.ModbusType.AI:
				code = Modbus_RTU.FunctionCode.ReadAIW;
				break;
			}
			int num;
			lock (this)
			{
				num = this.RtuData(Addr, code, DataAddr, array, DataNum);
			}
			if (num == 0)
			{
				switch (type)
				{
				case Modbus_RTU.ModbusType.Q:
				case Modbus_RTU.ModbusType.I:
					for (ushort num2 = 0; num2 < (DataNum + 7) / 8; num2 += 1)
					{
						DataValue[(int)num2] = (ushort)array[(int)num2];
					}
					break;
				case Modbus_RTU.ModbusType.V:
				case Modbus_RTU.ModbusType.AI:
					for (ushort num2 = 0; num2 < DataNum; num2 += 1)
					{
						DataValue[(int)num2] = (ushort)((int)array[(int)(num2 * 2)] << 8 | (int)array[(int)(num2 * 2 + 1)]);
					}
					break;
				}
			}
			return num;
		}

	
		public int Write(byte Addr, Modbus_RTU.ModbusType type, ushort DataAddr, ushort[] DataValue, ushort DataNum)
		{
			if (this.serial == null || !this.serial.IsOpen)
			{
				return -2;
			}
			byte[] array = new byte[1024];
			Modbus_RTU.FunctionCode code = Modbus_RTU.FunctionCode.WriteMQ;
			switch (type)
			{
			case Modbus_RTU.ModbusType.Q:
				code = Modbus_RTU.FunctionCode.WriteMQ;
				for (ushort num = 0; num < (DataNum + 7) / 8; num += 1)
				{
					array[(int)num] = (byte)DataValue[(int)num];
				}
				break;
			case Modbus_RTU.ModbusType.I:
			case Modbus_RTU.ModbusType.AI:
				return 2;
			case Modbus_RTU.ModbusType.V:
				code = Modbus_RTU.FunctionCode.WriteMVW;
				for (ushort num = 0; num < DataNum * 2; num += 1)
				{
					array[(int)(num + 1)] = (byte)(DataValue[(int)(num / 2)] & 255);
					array[(int)num] = (byte)(DataValue[(int)(num / 2)] >> 8);
					num += 1;
				}
				break;
			}
			int result;
			lock (this)
			{
				result = this.RtuData(Addr, code, DataAddr, array, DataNum);
			}
			return result;
		}

	
		private int SendCommand(ushort intSendNum, byte[] bytSendData, ushort intInceptNum, byte[] bytInceptData, int intOverTimeIdx)
		{
			this.serial.DiscardInBuffer();
			this.serial.DiscardOutBuffer();
			this.serial.Write(bytSendData, 0, (int)intSendNum);
			if (this.ShowData != null)
			{
				this.ShowData(bytSendData, (int)intSendNum, true);
			}
			if (intInceptNum == 0)
			{
				return 0;
			}
			if (this.TimeOver > 0)
			{
				Thread.Sleep(this.TimeOver);
			}
			int num = 0;
			while (num < (int)(intInceptNum * 2 + 30) && this.serial.BytesToRead < (int)intInceptNum)
			{
				Thread.Sleep(10);
				num++;
			}
			if (this.serial.BytesToRead >= (int)intInceptNum)
			{
				this.serial.Read(bytInceptData, 0, (int)intInceptNum);
				if (this.ShowData != null)
				{
					this.ShowData(bytInceptData, (int)intInceptNum, false);
				}
				return 0;
			}
			if (this.ShowData != null)
			{
				ShowData(null, 0, false);
			}
			return -1;
		}

		private int RtuData(byte Addr, Modbus_RTU.FunctionCode Code, ushort DataStart, byte[] DataArray, ushort DataNum)
		{
			byte[] array = new byte[1024];
			byte[] array2 = new byte[512];
			ushort num = 0;
			ushort num2 = 0;
			if (DataNum < 1)
			{
				return -3;
			}
			array[0] = Addr;
			array[1] = (byte)Code;
			array[2] = (byte)(DataStart >> 8);
			array[3] = (byte)(DataStart & 255);
			switch (Code)
			{
				case Modbus_RTU.FunctionCode.ReadQ:
				case Modbus_RTU.FunctionCode.ReadI:
				case Modbus_RTU.FunctionCode.ReadVW:
				case Modbus_RTU.FunctionCode.ReadAIW:
					break;
				case Modbus_RTU.FunctionCode.WriteQ:
				case Modbus_RTU.FunctionCode.WriteVW:
					array[4] = (byte)(DataNum >> 8);
					array[5] = (byte)(DataNum & 255);
					goto IL_A1;
				default:
					switch (Code)
					{
						case Modbus_RTU.FunctionCode.WriteMQ:
						case Modbus_RTU.FunctionCode.WriteMVW:
							break;
						default:
							goto IL_A1;
					}
					break;
			}
			array[4] = (byte)(DataNum >> 8);
			array[5] = (byte)(DataNum & 255);
			IL_A1:
			switch (Code)
			{
				case Modbus_RTU.FunctionCode.ReadQ:
				case Modbus_RTU.FunctionCode.ReadI:
				case Modbus_RTU.FunctionCode.ReadVW:
				case Modbus_RTU.FunctionCode.ReadAIW:
				case Modbus_RTU.FunctionCode.WriteQ:
				case Modbus_RTU.FunctionCode.WriteVW:
					num = 6;
					break;
				default:
					switch (Code)
					{
						case Modbus_RTU.FunctionCode.WriteMQ:
							array[6] = (byte)((DataNum + 7) / 8);
							for (ushort num3 = 1; num3 < (DataNum + 7) / 8 + 1; num3 += 1)
							{
								array[(int)(6 + num3)] = DataArray[(int)(num3 - 1)];
							}
							num = (ushort)(7 + (DataNum + 7) / 8);
							break;
						case Modbus_RTU.FunctionCode.WriteMVW:
							array[6] = (byte)(DataNum * 2);
							for (ushort num3 = 1; num3 < DataNum * 2 + 1; num3 += 1)
							{
								array[(int)(6 + num3)] = DataArray[(int)(num3 - 1)];
							}
							num = (ushort)(7 + DataNum * 2);
							break;
					}
					break;
			}
			ushort checkCode = this.GetCheckCode(array, (int)num);
			array[(int)num] = (byte)(checkCode & 255);
			array[(int)(num + 1)] = (byte)(checkCode >> 8 & 255);
			ushort intSendNum = (ushort)(num + 2);
			switch (Code)
			{
				case Modbus_RTU.FunctionCode.ReadQ:
				case Modbus_RTU.FunctionCode.ReadI:
					num2 = (ushort)(5 + (DataNum - 1) / 8 + 1);
					goto IL_1D0;
				case Modbus_RTU.FunctionCode.ReadVW:
				case Modbus_RTU.FunctionCode.ReadAIW:
					num2 = (ushort)(5 + DataNum * 2);
					goto IL_1D0;
				case Modbus_RTU.FunctionCode.WriteQ:
				case Modbus_RTU.FunctionCode.WriteVW:
					break;
				default:
					switch (Code)
					{
						case Modbus_RTU.FunctionCode.WriteMQ:
						case Modbus_RTU.FunctionCode.WriteMVW:
							break;
						default:
							goto IL_1D0;
					}
					break;
			}
			num2 = 8;
			IL_1D0:
			int num4 = this.SendCommand(intSendNum, array, num2, array2, 0);
			if (num4 != 0)
			{
				return -1;
			}
			ushort num5 = num2;
			checkCode = this.GetCheckCode(array2, (int)(num5 - 2));
			bool flag = (ushort)array2[(int)(num5 - 2)] == (checkCode & 255) && (int)array2[(int)(num5 - 1)] == (checkCode >> 8 & 255);
			if (this.CRCByteOrder == 1)
			{
				flag = ((int)array2[(int)(num5 - 2)] == (checkCode >> 8 & 255) && (ushort)array2[(int)(num5 - 1)] == (checkCode & 255));
			}
			if (!this.IsNoCRC && !flag)
			{
				return 3;
			}
			if (array2[0] == array[0] && array2[1] == array[1])
			{
				switch (Code)
				{
					case Modbus_RTU.FunctionCode.ReadQ:
					case Modbus_RTU.FunctionCode.ReadI:
					case Modbus_RTU.FunctionCode.ReadVW:
					case Modbus_RTU.FunctionCode.ReadAIW:
						for (ushort num3 = 0; num3 < (ushort)array2[2]; num3 += 1)
						{
							DataArray[(int)num3] = array2[(int)(3 + num3)];
						}
						break;
					case Modbus_RTU.FunctionCode.WriteQ:
					case Modbus_RTU.FunctionCode.WriteVW:
						break;
					default:
						switch (Code)
						{
							case Modbus_RTU.FunctionCode.WriteMQ:
							case Modbus_RTU.FunctionCode.WriteMVW:
								for (ushort num3 = 2; num3 < 6; num3 += 1)
								{
									if (array2[(int)num3] != array[(int)num3])
									{
										return 1;
									}
								}
								break;
						}
						break;
				}
				return 0;
			}
			if (array2[0] == array[0] && (array2[1] & 255) == array[1])
			{
				return (int)array2[2];
			}
			return 2;
		}
	
		ushort GetCheckCode(byte[] buf, int nEnd)
		{
			byte b = byte.MaxValue;
			byte b2 = byte.MaxValue;
			for (int i = 0; i < nEnd; i++)
			{
				byte b3 = (byte)(b ^ buf[i]);
				b = ((byte)(b2 ^ this.bytCRC16H[(int)b3]));
				b2 = this.bytCRC16L[(int)b3];
			}
			return (ushort)((int)b | (int)b2 << 8);
		}

		byte[] bytCRC16H = new byte[]
		   {
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64,
			1,
			192,
			128,
			65,
			1,
			192,
			128,
			65,
			0,
			193,
			129,
			64
					};


		private byte[] bytCRC16L = new byte[]
		{
			0,
			192,
			193,
			1,
			195,
			3,
			2,
			194,
			198,
			6,
			7,
			199,
			5,
			197,
			196,
			4,
			204,
			12,
			13,
			205,
			15,
			207,
			206,
			14,
			10,
			202,
			203,
			11,
			201,
			9,
			8,
			200,
			216,
			24,
			25,
			217,
			27,
			219,
			218,
			26,
			30,
			222,
			223,
			31,
			221,
			29,
			28,
			220,
			20,
			212,
			213,
			21,
			215,
			23,
			22,
			214,
			210,
			18,
			19,
			211,
			17,
			209,
			208,
			16,
			240,
			48,
			49,
			241,
			51,
			243,
			242,
			50,
			54,
			246,
			247,
			55,
			245,
			53,
			52,
			244,
			60,
			252,
			253,
			61,
			byte.MaxValue,
			63,
			62,
			254,
			250,
			58,
			59,
			251,
			57,
			249,
			248,
			56,
			40,
			232,
			233,
			41,
			235,
			43,
			42,
			234,
			238,
			46,
			47,
			239,
			45,
			237,
			236,
			44,
			228,
			36,
			37,
			229,
			39,
			231,
			230,
			38,
			34,
			226,
			227,
			35,
			225,
			33,
			32,
			224,
			160,
			96,
			97,
			161,
			99,
			163,
			162,
			98,
			102,
			166,
			167,
			103,
			165,
			101,
			100,
			164,
			108,
			172,
			173,
			109,
			175,
			111,
			110,
			174,
			170,
			106,
			107,
			171,
			105,
			169,
			168,
			104,
			120,
			184,
			185,
			121,
			187,
			123,
			122,
			186,
			190,
			126,
			127,
			191,
			125,
			189,
			188,
			124,
			180,
			116,
			117,
			181,
			119,
			183,
			182,
			118,
			114,
			178,
			179,
			115,
			177,
			113,
			112,
			176,
			80,
			144,
			145,
			81,
			147,
			83,
			82,
			146,
			150,
			86,
			87,
			151,
			85,
			149,
			148,
			84,
			156,
			92,
			93,
			157,
			95,
			159,
			158,
			94,
			90,
			154,
			155,
			91,
			153,
			89,
			88,
			152,
			136,
			72,
			73,
			137,
			75,
			139,
			138,
			74,
			78,
			142,
			143,
			79,
			141,
			77,
			76,
			140,
			68,
			132,
			133,
			69,
			135,
			71,
			70,
			134,
			130,
			66,
			67,
			131,
			65,
			129,
			128,
			64
		};

		
		private SerialPort serial;

		
		public bool IsNoCRC;

		
		public int CRCByteOrder;

	
		public int TimeOver;

		
		public bool IsIOx8 = true;

		
		private enum FunctionCode
		{
		
			ReadQ = 1,
		
			ReadI,
		
			ReadVW,
		
			ReadAIW,
		
			WriteQ,
		
			WriteVW,
		
			WriteMQ = 15,
		
			WriteMVW
		}

	
		public enum ModbusType
		{
		
			Q = 1,
		
			I,
		
			V,
		
			AI
		}

		
		public delegate void ShowDataHandle(byte[] buffer, int count, bool IsSend);
	}
}
