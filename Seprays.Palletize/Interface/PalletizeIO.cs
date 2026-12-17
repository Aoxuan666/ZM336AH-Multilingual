using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Palletize
{
    public struct OutputIO
    {
        /// <summary>
        /// 取板气缸上升
        /// </summary>
        public IOConfig PcbInUp; 
        /// <summary>
        /// 取板气缸下降
        /// </summary>
        public IOConfig PcbInDown;
        /// <summary>
        /// 放板气缸上升
        /// </summary>
        public IOConfig PcbOutUp;
        /// <summary>
        /// 放板气缸下降
        /// </summary> 
        public IOConfig PcbOutDown;

        /// <summary>
        /// 取板边真空吸
        /// </summary>
        public IOConfig TakeBoardOpen;
        /// <summary>
        /// 取板边真空破
        /// </summary>
        public IOConfig TakeBoardClose;
        /// <summary>
        /// 取板#1真空吸
        /// </summary>
        public IOConfig TakePcbOpen1;
        /// <summary>
        /// 取板#1真空破
        /// </summary>
        public IOConfig TakePcbClose1;
        /// <summary>
        /// 取板#2真空吸
        /// </summary>
        public IOConfig TakePcbOpen2;
        /// <summary>
        /// 取板#2真空破
        /// </summary>
        public IOConfig TakePcbClose2;

        /// <summary>
        /// 放板#1真空吸
        /// </summary>
        public IOConfig PushPcbOpen1;
        /// <summary>
        /// 放板#1真空破
        /// </summary>
        public IOConfig PushPcbClose1;
        /// <summary>
        /// 放板#1真空吸
        /// </summary>
        public IOConfig PushPcbOpen2;
        /// <summary>
        /// 放板#1真空破
        /// </summary>
        public IOConfig PushPcbClose2;


    }

    public struct InputIO
    {
        /// <summary>
        /// 取板气缸上升
        /// </summary>
        public IOConfig PcbInUp;
        /// <summary>
        /// 取板气缸下降
        /// </summary>
        public IOConfig PcbInDown;
        /// <summary>
        /// 放板气缸上升
        /// </summary>
        public IOConfig PcbOutUp;
        /// <summary>
        /// 放板气缸下降
        /// </summary>
        public IOConfig PcbOutDown;
        /// <summary>
        /// 移载取板边真空吸
        /// </summary>
        public IOConfig TakeBoard;
        /// <summary>
        /// 移载取板1#真空吸
        /// </summary>
        public IOConfig TakePcb1;
        /// <summary>
        /// 移载取板2#真空吸
        /// </summary>
        public IOConfig TakePcb2;
        /// <summary>
        /// 移载放板1#真空吸
        /// </summary>
        public IOConfig PushPcb1;
        /// <summary>
        /// 移载放板2#真空吸
        /// </summary>
        public IOConfig PushPcb2;

        /// <summary>
        /// 移载取放板气缸到位安全检测
        /// </summary>
        public IOConfig SafeCheck1;
        /// <summary>
        /// 移载取放板气缸到位安全检测
        /// </summary>
        public IOConfig SafeCheck2;


    }
}
