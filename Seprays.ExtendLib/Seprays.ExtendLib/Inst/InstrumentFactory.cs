using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.WindSpeedInst
{
    public enum InstrumentType
    {

        ModbusRTU,
        COM,
        TCPIP,
         
      
    }



    public class WindSpeedFactory
    {
        public static IWindInst CreateInstance(InstrumentType type)
        {
            IWindInst windInst = null;
            switch (type)
            {
                case InstrumentType.ModbusRTU:
                    windInst = new ModbusRtuInst();
                    break;
              
                default:
                    windInst = new ModbusRtuInst();
                    break;
            }
            return windInst;
        }
    }
}
