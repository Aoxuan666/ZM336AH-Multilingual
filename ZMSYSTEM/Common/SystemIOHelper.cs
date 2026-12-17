using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.Common
{
    /// <summary>
    /// SystemIOHelper - IO地址映射
    /// </summary>
    public class SystemIOHelper
    {
        // ====== index → address 映射表 ======
        private Dictionary<int, string> _inputIndexToAddress;
        private Dictionary<int, string> _outputIndexToAddress;

        // ====== address → index 映射表 ======
        private Dictionary<string, int> _inputAddressToIndex;
        private Dictionary<string, int> _outputAddressToIndex;

        private Dictionary<int, IOConfig> _inputIndexToConfig;
        private Dictionary<int, IOConfig> _outputIndexToConfig;

        /// <summary>
        /// 构建映射表
        /// <param name="systemIO">已通过LoadFile加载的SystemIO对象</param>
        public void BuildMapping(SystemIO systemIO)
        {
            _inputIndexToAddress = new Dictionary<int, string>();
            _outputIndexToAddress = new Dictionary<int, string>();
            _inputAddressToIndex = new Dictionary<string, int>();
            _outputAddressToIndex = new Dictionary<string, int>();
            _inputIndexToConfig = new Dictionary<int, IOConfig>();
            _outputIndexToConfig = new Dictionary<int, IOConfig>();

            // 遍历Input所有IOConfig字段
            BuildMappingInternal(systemIO.Input, _inputIndexToAddress, _inputAddressToIndex, _inputIndexToConfig);

            // 遍历Output所有IOConfig字段
            BuildMappingInternal(systemIO.Output, _outputIndexToAddress, _outputAddressToIndex, _outputIndexToConfig);
        }

        /// <summary>
        /// 通过反射遍历InputIO或OutputIO的所有字段
        /// </summary>
        private void BuildMappingInternal(
            object ioContainer,
            Dictionary<int, string> indexToAddress,
            Dictionary<string, int> addressToIndex,
            Dictionary<int, IOConfig> indexToConfig)
        {
            if (ioContainer == null)
                return;

            Type t = ioContainer.GetType();
            FieldInfo[] fields = t.GetFields();

            foreach (FieldInfo item in fields)
            {
                IOConfig ioConfig = (IOConfig)item.GetValue(ioContainer);
                if (ioConfig == null)
                    continue;

                // 跳过未使能或index无效的IO
                if (!ioConfig.enable || ioConfig.index < 0)
                    continue;

                // 构建 index → address
                if (!indexToAddress.ContainsKey(ioConfig.index))
                    indexToAddress[ioConfig.index] = ioConfig.address;

                // 构建 address → index
                if (!string.IsNullOrEmpty(ioConfig.address) && !addressToIndex.ContainsKey(ioConfig.address))
                    addressToIndex[ioConfig.address] = ioConfig.index;

                // 构建 index → IOConfig
                if (!indexToConfig.ContainsKey(ioConfig.index))
                    indexToConfig[ioConfig.index] = ioConfig;
            }
        }

        /// <summary>
        /// 通过index获取输入IO的address
        /// </summary>
        public string GetInputAddress(int index)
        {
            if (_inputIndexToAddress != null && _inputIndexToAddress.ContainsKey(index))
                return _inputIndexToAddress[index];
            return "";
        }

        /// <summary>
        /// 通过index获取输出IO的address
        /// </summary>
        public string GetOutputAddress(int index)
        {
            if (_outputIndexToAddress != null && _outputIndexToAddress.ContainsKey(index))
                return _outputIndexToAddress[index];
            return "";
        }

        /// <summary>
        /// 获取输入IO的index→address映射表
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, string> GetInputMapping()
        {
            return _inputIndexToAddress;
        }

        /// <summary>
        /// 获取输出IO的index→address映射表
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, string> GetOutputMapping()
        {
            return _outputIndexToAddress;
        }
    }
}
