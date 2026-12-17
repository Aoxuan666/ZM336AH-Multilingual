using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EdgeAlignInspect;
using Seprays.Apparatus.Model;

namespace Seprays.Model
{
    [Serializable]
    public class CarrVisionChkPar : MotionPointXYZR
    {


       public EdgeInspectJob job { get; set; }
        public bool bResult { get; set; }
        public int Index { get; set; }
        public  int PlatNo { get; set; }
        public  CarrVisionChkPar()
        {
           
           X = 0;
           Y = 0;
           Z = 0;
           R = 0;
           bResult = false;
           job = new EdgeInspectJob();
            PlatNo = 1;
        }
       
    }
}
