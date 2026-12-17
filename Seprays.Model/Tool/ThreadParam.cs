using Seprays.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    public class ThreadParam
    {
        /// <summary>
        /// 图片
        /// </summary>
        public Bitmap ho_Image;
        /// <summary>
        /// mark点截取区域
        /// </summary>
        public MyRect rectangle = new MyRect();
        /// <summary>
        /// 图片容器区域
        /// </summary>
        public MyRect rectangleView = new MyRect();
        /// <summary>
        /// mark点查找区域
        /// </summary>
        public MyRect SerachRectangle = new MyRect();
        public float ViewWidth;
        public float ViewHeight;
        public int CurMarkIndex = 0;
    }

}
