using Seprays.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.Common
{
    public class ThreadParam
    {
        public Bitmap ho_Image;
        public MyRect rectangle = new MyRect();
        public MyRect rectangleView = new MyRect();
        public float ViewWidth;
        public float ViewHeight;
        public int CurMarkIndex = 0;
    }
}
