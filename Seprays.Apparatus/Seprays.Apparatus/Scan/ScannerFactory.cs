using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Scan
{
    public class ScannerFactory
    {
        public static IScanner CreateInstance(ScannerType type)
        {
            IScanner scan = null;
            switch (type)
            {
                case ScannerType.Sr700:
                    scan = new Sr700Scanner();
                    break;
                case ScannerType.SmartMore:
                    scan = new SmartMoreScanner();
                    break;
                case ScannerType.HK_ID2016M:
                    scan = new HKScanner();
                    break;
                case ScannerType.OPT_IDB1:
                    scan = new OPTScanner();
                    break;
                case ScannerType.Sr710:
                    scan = new Sr710Scanner();
                    break;
                default:
                    scan = new Sr700Scanner();
                    break;
            }
            return scan;
        }
    }
}
