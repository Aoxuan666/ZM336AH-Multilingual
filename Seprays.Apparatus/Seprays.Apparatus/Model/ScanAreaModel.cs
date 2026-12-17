using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Apparatus.Model
{
    /// <summary>
    /// 扫码区域
    /// </summary>
    [Serializable]
    public class ScanAreaModel
    {
        /// <summary>
        /// 起始点
        /// </summary>
        public Point StartPoint { get; set; }
        /// <summary>
        /// 结束点
        /// </summary>
        public Point EndPoint { get; set; }

        public ScanAreaModel() { }

        public ScanAreaModel(string txt) {
            int x, y;
            int len = txt.Length / 4;
            int pos = 0;
            string tmp = txt.Substring(pos, len);

            if (!int.TryParse(tmp, out x)) x = 0;
            pos += len;
            tmp = txt.Substring(pos, len);
            if (!int.TryParse(tmp, out y)) y = 0;
            StartPoint = new Point(x, y);
            pos += len;

            tmp = txt.Substring(pos, len);
            if (!int.TryParse(tmp, out x)) x = 0;
            pos += len;
            tmp = txt.Substring(pos, len);
            if (!int.TryParse(tmp, out y)) y = 0;
            EndPoint = new Point(x, y);
        }

        public override string ToString() {
            if (IsAll()) return "全部";
            return $"{StartPoint.X},{StartPoint.Y},{EndPoint.X},{EndPoint.Y}";
        }

        public bool IsAll() {
            return StartPoint.X == 0 && StartPoint.Y == 0 && EndPoint.X == 751 && EndPoint.Y == 479;
        }
    }
}
