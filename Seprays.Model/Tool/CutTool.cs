using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    public class CutTool
    {
        public static PointF CalibratedCoordinate(PointF pointF, PointF baseMarkPointF1, PointF baseMarkPointF2, PointF curMarkPointF1, PointF curMarkPointF2)
        {
            PointF newPointF = new PointF();
            PointF orgPointF = new PointF();//
            PointF pointF1 = new PointF();//
            PointF pointF2 = new PointF();//
            try
            {
                orgPointF = baseMarkPointF1;
                pointF2.X = curMarkPointF2.X - (curMarkPointF1.X - baseMarkPointF1.X);
                pointF2.Y = curMarkPointF2.Y - (curMarkPointF1.Y - baseMarkPointF1.Y);
                pointF1 = baseMarkPointF2;
                //float s = (pointF1.X - orgPointF.X) * (pointF2.Y - orgPointF.Y) - (pointF2.X - orgPointF.X) * (pointF1.Y - orgPointF.Y);
                float s = (orgPointF.X - pointF1.X) * (pointF2.Y - pointF1.Y) - (pointF2.X - pointF1.X) * (orgPointF.Y - pointF1.Y);
                float x1 = (pointF1.X - orgPointF.X);
                float y1 = (pointF1.Y - orgPointF.Y);
                float x2 = (pointF2.X - orgPointF.X);
                float y2 = (pointF2.Y - orgPointF.Y);
                float mo = (float)(Math.Sqrt(x1 * x1 + y1 * y1) * Math.Sqrt(x2 * x2 + y2 * y2));
                float ji = Math.Abs(x1 * x2 + y1 * y2);
                float ath = 1;
                if (ji / mo > 1)
                    ath = 1;
                else if (ji / mo < -1)
                    ath = -1;
                else
                    ath = ji / mo;
                float th = 0;
                if (s != 0)
                    th = (float)(Math.Acos(ath)) * s / Math.Abs(s);
                //newPointF.X = curMarkPointF1.X + (curMarkPointF1.X - baseMarkPointF1.X) + (float)(pointF.X * Math.Cos(th) + pointF.Y * Math.Sin(th));
                //newPointF.Y = curMarkPointF1.Y + (curMarkPointF1.Y - baseMarkPointF1.Y) + (float)(pointF.Y * Math.Cos(th) - pointF.X * Math.Sin(th));
                newPointF.X = curMarkPointF1.X + (float)(pointF.X * Math.Cos(th) + pointF.Y * Math.Sin(th));
                newPointF.Y = curMarkPointF1.Y + (float)(pointF.Y * Math.Cos(th) - pointF.X * Math.Sin(th));
            }
            catch { }
            return newPointF;
        }

        public static PointF CalibratedCoordinateT(PointF pointF, PointF baseMarkPointF1, PointF baseMarkPointF2, PointF curMarkPointF1, PointF curMarkPointF2)
        {
            PointF newPointF = new PointF();
            double x1 = (double)baseMarkPointF2.X - baseMarkPointF1.X;
            double y1 = (double)baseMarkPointF2.Y - baseMarkPointF1.Y;
            double x2 = (double)curMarkPointF2.X - curMarkPointF1.X;
            double y2 = (double)curMarkPointF2.Y - curMarkPointF1.Y;
            double len1 = Math.Sqrt(x1 * x1 + y1 * y1);
            double len2 = Math.Sqrt(x2 * x2 + y2 * y2);
            if (double.IsNaN(len1) || double.IsInfinity(len1) || len1 < 1e-9 ||
                double.IsNaN(len2) || double.IsInfinity(len2) || len2 < 1e-9)
            {
                throw new ArgumentException("基准 Mark 点或当前 Mark 点重合/无效，无法计算补偿。");
            }
            // 计算真实有符号旋转角（-180° ~ 180°），防止 170°~180° 被误判为小角度，并消除小角度精度丢失
            double dot = x1 * x2 + y1 * y2;
            double cross = x1 * y2 - y1 * x2;
            double angleDeg = Math.Atan2(cross, dot) * (180.0 / Math.PI);
            // 角度卡控在 ±10° 以内
            if (Math.Abs(angleDeg) > 10.0)
            {
                throw new ArgumentOutOfRangeException("curMarkPointF2",
                    string.Format("Mark 旋转角度 {0:F3}° 超出允许范围 (±10°)。", angleDeg));
            }
            double denom = len1 * len2;
            double cosTheta = dot / denom;
            double sinTheta = cross / denom;
            newPointF.X = (float)(curMarkPointF1.X + pointF.X * cosTheta - pointF.Y * sinTheta);
            newPointF.Y = (float)(curMarkPointF1.Y + pointF.X * sinTheta + pointF.Y * cosTheta);
            return newPointF;
        }
        /// <summary>
        /// 三点法计算圆心坐标和圆半径
        /// </summary>
        /// <param name="px1">第一个点</param>
        /// <param name="px2">第二个点</param>
        /// <param name="px3">第三个点</param>
        /// <param name="X">圆心x坐标</param>
        /// <param name="Y">圆心y坐标</param>
        /// <param name="R">圆半径</param>
        public static void CalculateCicular(PointF px1, PointF px2, PointF px3, out float X, out float Y, out float R)
        {
            float x1, y1, x2, y2, x3, y3;
            float a, b, c, g, e, f;
            x1 = px1.X;
            y1 = px1.Y;
            x2 = px2.X;
            y2 = px2.Y;
            x3 = px3.X;
            y3 = px3.Y;
            e = 2 * (x2 - x1);
            f = 2 * (y2 - y1);
            g = x2 * x2 - x1 * x1 + y2 * y2 - y1 * y1;
            a = 2 * (x3 - x2);
            b = 2 * (y3 - y2);
            c = x3 * x3 - x2 * x2 + y3 * y3 - y2 * y2;
            X = (g * b - c * f) / (e * b - a * f);
            Y = (a * g - c * e) / (a * f - b * e);
            R = (float)Math.Sqrt((X - x1) * (X - x1) + (Y - y1) * (Y - y1));
        }

        public static PointF CalculateCirclePointF(PointF px1, PointF px3, float X, float Y, float R)
        {
            PointF newPointF = new PointF();
            PointF orgPointF = new PointF();
            PointF pointF1 = new PointF();
            PointF pointF2 = new PointF();
            try
            {
                orgPointF.X = X;
                orgPointF.Y = Y;
                pointF1 = px1;
                pointF2 = px3;
                float s = (pointF1.X - orgPointF.X) * (pointF2.Y - orgPointF.Y) - (pointF2.X - orgPointF.X) * (pointF1.Y - orgPointF.Y);
                float x1 = (pointF1.X - orgPointF.X);
                float y1 = (pointF1.Y - orgPointF.Y);
                float x2 = (pointF2.X - orgPointF.X);
                float y2 = (pointF2.Y - orgPointF.Y);
                float mo = (float)(Math.Sqrt(x1 * x1 + y1 * y1) * Math.Sqrt(x2 * x2 + y2 * y2));
                float ji = Math.Abs(x1 * x2 + y1 * y2);
                float ath = 1;
                if (ji / mo > 1)
                    ath = 1;
                else if (ji / mo < -1)
                    ath = -1;
                else
                    ath = ji / mo;
                float th = (float)(Math.Acos(ath)) * s / Math.Abs(s);
                float th1 = 0;

                orgPointF.X = X;
                orgPointF.Y = Y;
                pointF2 = px1;
                pointF1.X = X + R;
                pointF1.Y = Y + 0;
                s = (pointF1.X - orgPointF.X) * (pointF2.Y - orgPointF.Y) - (pointF2.X - orgPointF.X) * (pointF1.Y - orgPointF.Y);
                x1 = (pointF1.X - orgPointF.X);
                y1 = (pointF1.Y - orgPointF.Y);
                x2 = (pointF2.X - orgPointF.X);
                y2 = (pointF2.Y - orgPointF.Y);
                mo = (float)(Math.Sqrt(x1 * x1 + y1 * y1) * Math.Sqrt(x2 * x2 + y2 * y2));
                ji = Math.Abs(x1 * x2 + y1 * y2);
                //float ath = 1;
                if (ji / mo > 1)
                    ath = 1;
                else if (ji / mo < -1)
                    ath = -1;
                else
                    ath = ji / mo;
                float th0 = (float)(Math.Acos(ath)) * s / Math.Abs(s);
                if (s >= 0)
                {
                    if (th0 >= 0)
                        th1 = (float)(th0 + th + ((Math.PI * 2 - th - th0) / 2));
                    else
                        th1 = (float)(th0 + th + (Math.PI * 2 - th + th0) / 2);
                }
                else
                {
                    if (th0 >= 0)
                        th1 = (float)(th0 + th - (Math.PI * 2 + th - th0) / 2);
                    else
                        th1 = (float)(th0 + th - (Math.PI * 2 + th + th0) / 2);

                }
                newPointF.X = (float)(X + R * Math.Cos(th1));
                newPointF.Y = (float)(Y + R * Math.Sin(th1));
            }
            catch { }
            return newPointF;
        }

        public static int DirectionCircle(PointF px1, PointF px2, PointF px3)
        {
            PointF pointF1 = new PointF();
            PointF pointF2 = new PointF();
            PointF pointF3 = new PointF();
            try
            {
                //判断三点是顺时针还是逆时针方向
                //设 p1 = (x1, y1)， p2 = (x2, y2)， p3 = (x3, y3)
                //求向量
                //p12 = (x2 - x1, y2 - y1)
                //p23 = (x3 - x2, y3 - y2)
                //则当 p12 与 p23 的叉乘（向量积）
                //p12 x p23 = (x2 - x1) * (y3 - y1) - (y2 - y1) * (x3 - x1)
                //为正时，p1 - p2 - p3 路径的走向为逆时针，
                //为负时，p1 - p2 - p3 走向为顺时针，
                //为零时，p1 - p2 - p3 所走的方向不变，亦即三点在一直线上。
                pointF1 = px1;
                pointF2 = px2;
                pointF3 = px3;
                float s = ((pointF2.X - pointF1.X) * (pointF3.Y - pointF1.Y)) - ((pointF3.X - pointF1.X) * (pointF2.Y - pointF1.Y));
                if (s >= 0)
                {
                    return 0;
                }
                else
                {
                    return 1;
                }
            }
            catch { }
            return 0;
        }

        public static float ThreePointToAngle(float x1, float y1, float x2, float y2, float x3, float y3)
        {
            float angle = 0;
            try
            {
                double x = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                double y = Math.Sqrt((x3 - x2) * (x3 - x2) + (y3 - y2) * (y3 - y2));
                double z = Math.Sqrt((x1 - x3) * (x1 - x3) + (y1 - y3) * (y1 - y3));

                double cosX = (y * y + z * z - x * x) / (2 * y * z);
                double cosY = (x * x + z * z - y * y) / (2 * x * z);
                double cosZ = (x * x + y * y - z * z) / (2 * x * y);

                //System.out.println("第一个坐标对应的夹角为:" + Math.toDegrees(Math.acos(cosY)) + "°");
                //System.out.println("第二个坐标对应的夹角为:" + Math.toDegrees(Math.acos(cosZ)) + "°");
                //System.out.println("第三个坐标对应的夹角为:" + Math.toDegrees(Math.acos(cosX)) + "°")

                angle = (float)Math.Acos(cosZ);
            }
            catch { }
            return angle;
        }
    }
}
