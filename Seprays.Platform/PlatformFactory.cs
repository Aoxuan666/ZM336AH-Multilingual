using Seprays.Core;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Platform
{
   public class PlatformFactory
    {
        public static IPlatform CreateInstance(DevicesType type)
        {
            IPlatform plat = null;
            switch (type)
            {
                case DevicesType.ZM360AT:
                    plat = new PlatformTask();
                    break;
                default:
                    plat = new PlatformTask();
                    break;
            }
            return plat;
        }
    }
}
