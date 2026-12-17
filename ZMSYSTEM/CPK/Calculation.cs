using System;
using System.Collections.Generic;
using System.Linq;

namespace ZMQX.CPK.Model
{
    public class Calculation
    {
        /// <summary>
        /// 标准CPK计算（基于规格上下限），返回包含所有指标的结果对象
        /// </summary>
        /// <param name="index">计算传入编号(0:CPK 1:CMK)</param>
        /// <param name="dataList">样本数据列表</param>
        /// <param name="usl">规格上限</param>
        /// <param name="lsl">规格下限</param>
        /// <returns>包含所有统计指标的CpkResult对象</returns>
        public static List<double> CalculateStandardCpk(int index,List<double> dataList, double usl, double lsl)
        {
            ValidateData(dataList);
            if (usl <= lsl)
                throw new ArgumentException("规格上限(USL)必须大于规格下限(LSL)");

            double mean = 0;
            double std = 0;
            // 计算均值和标准差
             CalculateMeanAndStd(index,dataList,out mean,out std);

            // 计算各类指标
            double standard = (usl + lsl) / 2.00;
            double plus3Sigma = mean + 3 * std;
            double minus3Sigma = mean - 3 * std;
            double cp = (usl - lsl) / (6 * std); // CP计算公式
            double cpu = (usl - mean) / (3 * std);
            double cpl = (mean - lsl) / (3 * std);
            double cpk = Math.Min(cpu, cpl);

            int sampleCount = 50;
            double max = dataList.Max();
            double min = dataList.Min();

            // 构建结果对象并保留2位小数
            return new List<double>
            {
                sampleCount,
                usl,
                standard,
                lsl,
                Math.Round(mean, 2),
                max,
                min,
                Math.Round(plus3Sigma, 2),
                Math.Round(minus3Sigma, 2),
                Math.Round(std, 2),
                Math.Round(cpk, 2),
                Math.Round(cp, 2),
                Math.Round(cpu, 2),
                Math.Round(cpl, 2)
            };
        }

        /// <summary>
        /// 计算均值和无偏标准差
        /// </summary>
        private static bool CalculateMeanAndStd(int index,List<double> dataList,out double mean,out double std)
        {
            // 初始化out参数
            mean = 0.0;
            std = 0.0;
            List<double> value = new List<double>();
            // 边界检查
            if (dataList == null || dataList.Count < 2)
            {
                return false;
            }

            try
            {
                // 计算平均值
                mean = value.Average();
                // 将out参数的值赋给局部变量
                double localMean = mean;

                // 计算平方和，使用局部变量
                double sumOfSquares = value.Sum(x => Math.Pow(x - localMean, 2));
                //无偏标准差（CPK）除以n - 1，有偏标准差（CMK）除以n
                double variance = sumOfSquares / (index==0?(value.Count - 1): value.Count);
                std = Math.Sqrt(variance);
                //value.Clear();
                //dataList.Clear();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"计算失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 数据有效性校验
        /// </summary>
        private static void ValidateData(List<double> dataList)
        {
            if (dataList == null || !dataList.Any())
                throw new ArgumentException("样本数据不能为空且必须包含有效数值");
            if (dataList.Count < 2)
                throw new ArgumentException("样本数量不能小于2，无法计算标准差");
        }
    }
}
