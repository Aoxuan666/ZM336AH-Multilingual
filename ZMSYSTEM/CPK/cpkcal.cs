using System;
using System.Collections.Generic;

namespace ZMSYSTEM.CPK
{

    //CPK与CMK计算仅有计算标准偏差不同，CPK 标准差计算分母为 n-1（样本标准差）,CMK 的为 n（整体标准差）,其他保持一致
    public class CpkPro
    {
        /// <summary>
        /// 计算标准偏差,index == 0时为CPK，index == 1为CMK
        /// </summary>
        private static float StDev(int index,float[] arrData)
        {
            if (arrData == null || arrData.Length <= 1)
                return 0F;

            float xSum = 0F;
            float xAvg = 0F;
            float sSum = 0F;
            float stDev = 0F;
            int arrNum = arrData.Length;

            for (int i = 0; i < arrNum; i++)
                xSum += arrData[i];

            xAvg = xSum / arrNum;

            for (int j = 0; j < arrNum; j++)
                sSum += (arrData[j] - xAvg) * (arrData[j] - xAvg);
            if (index == 0)
            {
                stDev = Convert.ToSingle(Math.Sqrt(sSum / (arrNum - 1)));
            }
            else
            {
                stDev = Convert.ToSingle(Math.Sqrt(sSum / (arrNum)));
            }
            return stDev;
        }

        /// <summary>
        /// 计算 CP
        /// </summary>
        private static float Cp(float UpperLimit, float LowerLimit, float StDev)
        {
            if (StDev == 0) return 0F;
            float tmpV = UpperLimit - LowerLimit;
            return Math.Abs(tmpV / (6 * StDev));
        }

        /// <summary>
        /// 计算平均值
        /// </summary>
        private static float Avage(float[] arrData)
        {
            if (arrData == null || arrData.Length == 0)
                return 0F;
            float tmpSum = 0F;
            for (int i = 0; i < arrData.Length; i++)
                tmpSum += arrData[i];
            return tmpSum / arrData.Length;
        }

        /// <summary>
        /// 最大值
        /// </summary>
        private static float Max(float[] arrData)
        {
            if (arrData == null || arrData.Length == 0)
                return 0F;
            float tmpMax = arrData[0];
            for (int i = 1; i < arrData.Length; i++)
            {
                if (tmpMax < arrData[i])
                    tmpMax = arrData[i];
            }
            return tmpMax;
        }

        /// <summary>
        /// 最小值
        /// </summary>
        private static float Min(float[] arrData)
        {
            if (arrData == null || arrData.Length == 0)
                return 0F;
            float tmpMin = arrData[0];
            for (int i = 1; i < arrData.Length; i++)
            {
                if (tmpMin > arrData[i])
                    tmpMin = arrData[i];
            }
            return tmpMin;
        }

        /// <summary>
        /// 计算 CPU
        /// </summary>
        private static float CpkU(float UpperLimit, float Avage, float StDev)
        {
            if (StDev == 0) return 0F;
            float tmpV = UpperLimit - Avage;
            return tmpV / (3 * StDev);
        }

        /// <summary>
        /// 计算 CPL
        /// </summary>
        private static float CpkL(float LowerLimit, float Avage, float StDev)
        {
            if (StDev == 0) return 0F;
            float tmpV = Avage - LowerLimit;
            return tmpV / (3 * StDev);
        }

        /// <summary>
        /// 计算 CPK
        /// </summary>
        private static float Cpk(float CpkU, float CpkL)
        {
            return Math.Abs(Math.Min(CpkU, CpkL));
        }

        public static float getR_value(float[] k_valuesTOO)
        {
            if (k_valuesTOO == null || k_valuesTOO.Length == 0)
                return 0F;
            float min = k_valuesTOO[0];
            float max = k_valuesTOO[0];
            foreach (var val in k_valuesTOO)
            {
                if (val < min) min = val;
                if (val > max) max = val;
            }
            return max - min;
        }

        //public static float getCPK(float[] k, float UpperLimit, float LowerLimit)
        //{
        //    if (k.Length <= 1 || UpperLimit <= LowerLimit)
        //        return -1;
        //    float avg = Avage(k);
        //    float stdev = StDev(k);
        //    float cpu = CpkU(UpperLimit, avg, stdev);
        //    float cpl = CpkL(LowerLimit, avg, stdev);
        //    return Cpk(cpu, cpl);
        //}

        /// <summary>
        /// 一次性返回所有CPK统计数据：
        /// +3Sigma、-3Sigma、平均值、最大值、最小值、STDEV、CPK、CP、CPU、CPL
        /// index == 0为CPK，index == 1为CMK
        /// </summary>
        public static List<float> GetCpkFullData(int index ,float[] k, float usl, float lsl)
        {
            var list = new List<float>();

            if (k == null || k.Length <= 1 || usl <= lsl)
            {
                var names = new[] { "+3Sigma", "-3Sigma", "平均值", "最大值", "最小值", "STDEV", "CPK", "CP", "CPU", "CPL" };
                for (int i = 0; i < names.Length; i++)
                {
                    list.Add(-1);
                }
                 
                return list;
            }

            int count =k.Length;
            float usl1 = usl;
            float standard = (usl + lsl) / 2;
            float lsl1 = lsl;
            float avg = Avage(k);
            float max = Max(k);
            float min = Min(k);
            float stdev = StDev(index,k);
            float p3Sigma = avg + 3 * stdev;
            float m3Sigma = avg - 3 * stdev;
            float cp = Cp(usl, lsl, stdev);
            float cpu = CpkU(usl, avg, stdev);
            float cpl = CpkL(lsl, avg, stdev);
            float cpk = Cpk(cpu, cpl);


            list.Add(count);
            list.Add((float)Math.Round((usl), 3));
            list.Add((float)Math.Round((standard), 3));
            list.Add((float)Math.Round((lsl), 3));
            list.Add((float)Math.Round((avg), 3));
            list.Add((float)Math.Round((max), 3));
            list.Add((float)Math.Round((min), 3));
            list.Add((float)Math.Round((p3Sigma), 3));
            list.Add((float)Math.Round((m3Sigma), 3));
            list.Add((float)Math.Round((stdev), 3));
            list.Add((float)Math.Round((cpk), 3));
            list.Add((float)Math.Round((cp), 3));
            list.Add((float)Math.Round((cpu), 3));
            list.Add((float)Math.Round((cpl), 3));

            return list;
        }
    }
}