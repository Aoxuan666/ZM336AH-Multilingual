using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZMSYSTEM.Font
{
    /// <summary>
    /// 可用尺寸数据类
    /// </summary>
    public class AvailableSize
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public AvailableSize(double width, double height)
        {
            Width = Math.Max(0, width);
            Height = Math.Max(0, height);
        }
    }
}
