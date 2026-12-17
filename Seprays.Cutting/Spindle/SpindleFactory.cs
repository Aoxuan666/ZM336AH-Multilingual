using Seprays.Cutting.Interface;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Cutting.Spindle
{
    public class SpindleFactory
    {
        public static ISepraysSpindle CreateInstance(SpindleController type)
        {
            ISepraysSpindle Spindle = null;
            switch (type)
            {
                case SpindleController.Seprays:
                    Spindle = new SepraysAnalog();
                    break;
                case SpindleController.Original:
                    Spindle = new OriginalSpindle();
                    break;
                //case SpindleController.Servo:
                //    Spindle = new ServoSpindle();
                //    break;
                case SpindleController.Sycotec4330:
                    Spindle = new SycotecAnalog4330();
                    break;
                case SpindleController.SepraysBD50:
                    Spindle = new SepraysBD50();
                    break;
                case SpindleController.SepraysKM14:
                    Spindle = new SepraysKM14();
                    break;
                    //case SpindleController.SepraysAnalog:
                    //    Spindle = new SepraysAnalog();
                    //    break;

            }
            return Spindle;
        }
    }
}
