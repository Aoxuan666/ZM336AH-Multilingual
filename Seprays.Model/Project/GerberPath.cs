using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Seprays.Model.Project
{
    [Serializable]
    public class GerberPath
    {
        public GerberPath()
        {
            currentIndex = 0;
        }

        /// <summary>
        /// 组数
        /// </summary>
        public int GroupNum = 1;

        // 静态变量，用于存储当前最大 Index
        public static int currentIndex = 0;
        /// <summary>
        /// 删除个数
        /// </summary>
        public static int DeleteNum = 0;

        /// <summary>
        /// 获取下一个 Index 值
        /// </summary>
        /// <returns>下一个递增的 Index</returns>
        public static int GetNextIndex()
        {
            return ++currentIndex; // 先递增，再返回
        }
        /// <summary>
        /// 重置 Index（如果需要）
        /// </summary>
        public static int ResetIndex()
        {
            return currentIndex = 0;
        }

        /// <summary>
        /// 删除index
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static int DeleteIndex(int num)
        {
            if (currentIndex < num)
            {
                return currentIndex = 0;
            }
            DeleteNum = num;
            return currentIndex = currentIndex - num;
        }


        /// <summary>
        /// 获取所有 LocusBase 按 GroupID 升序 + Group_Index 升序 排列的列表
        /// </summary>
        public IEnumerable<LocusBase> GetOrderedLocusBases()
        {
            return LocusBases
                .OrderBy(x => x.GroupID)
                .ThenBy(x => x.Group_Index)
                .ToList(); // ToList() 避免多次查询
        }

        /// <summary>
        /// 轨迹集合
        /// </summary>
        public List<LocusBase> LocusBases = new List<LocusBase>();

        /// <summary>
        /// Mark点集合
        /// </summary>
        public List<MarkPointPair> MarkPointPairs = new List<MarkPointPair>();
    }

    [Serializable]
    public class MarkPointPair
    {
        public MarkPointPair()
        {

        }
        public PointF MarkA { get; set; }
        public PointF MarkB { get; set; }

        public MarkPointPair(PointF markA, PointF markB)
        {
            MarkA = markA;
            MarkB = markB;
        }

        // 可以添加其他有用的方法或属性
        public override string ToString()
        {
            return $"A({MarkA.X},{MarkA.Y}) - B({MarkB.X},{MarkB.Y})";
        }
    }

    public static class XmlGerberPath
    {
        // 序列化方法
        public static void SerializeToXml(GerberPath obj, string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(GerberPath));
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, obj);
            }
        }

        // 反序列化方法
        public static GerberPath DeserializeFromXml(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(GerberPath));
            using (StreamReader reader = new StreamReader(filePath))
            {
                return (GerberPath)serializer.Deserialize(reader);
            }
        }
    }
}
