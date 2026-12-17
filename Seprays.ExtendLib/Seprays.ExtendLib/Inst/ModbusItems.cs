using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Seprays.WindSpeedInst
{

	[XmlRoot("ModbusItems", Namespace = "YFSoft", IsNullable = false)]
	public class ModbusItems
	{
	
		public void SaveToXml(string filePath)
		{
			if (!string.IsNullOrEmpty(filePath) && this != null)
			{
				using (StreamWriter streamWriter = new StreamWriter(filePath))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(base.GetType(), new Type[]
					{
						typeof(ModbusItems.ModbusArea),
						typeof(ModbusItems.ModbusType),
						typeof(ModbusItems.ItemConfig)
					});
					xmlSerializer.Serialize(streamWriter, this);
				}
			}
		}

		
		public static ModbusItems LoadFromXml(string filePath)
		{
			ModbusItems result = null;
			if (File.Exists(filePath))
			{
				using (StreamReader streamReader = new StreamReader(filePath))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ModbusItems));
					result = (ModbusItems)xmlSerializer.Deserialize(streamReader);
				}
			}
			return result;
		}

	
		public List<ModbusItems.ItemConfig> Data = new List<ModbusItems.ItemConfig>();

		
		public enum ModbusArea
		{
			
			Q,
			
			I,
		
			A,
		
			V
		}

		
		public enum ModbusType
		{
			
			Int16,
			
			UInt16,
			
			Int32,
		
			UInt32,
			
			Float,
		
			ASCII,
		
			UTF8
		}

	
		public class ItemConfig
		{
		
			public ItemConfig()
			{
			}

			
			public ItemConfig(int DataAddr, ModbusItems.ModbusArea DataArea, ModbusItems.ModbusType DataType, string MemoInfo = "", int ByteOrder = 0, int DataCount = 1, string Code = "")
			{
				this.DataAddr = DataAddr;
				this.DataCount = DataCount;
				this.MemoInfo = MemoInfo;
				this.DataArea = DataArea;
				this.DataType = DataType;
				this.ByteOrder = ByteOrder;
				this.Code = Code;
			}
	
			public int DataAddr;

		
			public int DataCount;

			
			public string MemoInfo;

		
			public ModbusItems.ModbusArea DataArea;

	
			public ModbusItems.ModbusType DataType;


			public int ByteOrder;

		
			public string Code;
		}
	}
}
