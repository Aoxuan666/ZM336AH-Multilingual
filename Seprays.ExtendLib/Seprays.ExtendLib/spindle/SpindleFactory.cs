using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Monitor.spindle
{

    public enum SpindleType
    {

        Sycotec4330,
      //后续扩展其他类型的主轴


    }
    public class SpindleMonitorFactory
    {
        public static ISpindleMonitor CreateInstance(SpindleType type)
        {
            ISpindleMonitor spindle = null;
            switch (type)
            {
                case SpindleType.Sycotec4330:
                    spindle = new Sycotec4330();
                    break;
                //后续扩展其他类型的主轴
                default:
                    spindle = new Sycotec4330();
                    break;
            }
            return spindle;
        }
    }
}
