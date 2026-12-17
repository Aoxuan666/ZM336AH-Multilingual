using Seprays.Core;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Palletize
{
    public class PalletizeFactory
    {
        public static IPalletize CreateInstance(DevicesType type)
        {
            IPalletize plat = null;
            switch (type)
            {
                case DevicesType.ZM300N:
                    plat = new PalletizeBase();
                    break;
                case DevicesType.ZM336AT:
                case DevicesType.ZM336ASV:
                case DevicesType.ZM336AD:
                case DevicesType.ZM336AH:
                    plat = new SingleSuction();
                    break;
                default:
                    plat = new PalletizeBase();
                    break;
            }
            return plat;
        }
    }
}
