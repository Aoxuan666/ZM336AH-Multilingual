using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ZMSYSTEM.Common
{
    public class RegexMatch
    {
        /// <summary>
        /// 是否是数字
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static  bool IsNumber( string s)
        {
            if (Regex.Match(s, "^\\d+$").Success)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 是否是字符
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static  bool IsChar(string s)
        {
            if (Regex.Match(s, "^[a-zA-Z]+$").Success)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 验证非零的正整数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool IsNonZeroInt(string s)
        {
            //new Regex("^[.][0-9]+$|^[0-9]*[.]{0,1}[0-9]*$");
            Regex numbeRegex = new Regex(@"^\+?[1-9][0-9]*$");
           if(numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 验证非零负整数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool NonZeroNegativeInt(string s)
        {
            Regex numbeRegex = new Regex(@"^\-[1-9][0-9]*$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 非负整数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool NonNegativeInt(string s)
        {
            Regex numbeRegex = new Regex(@"^\d+$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 非负整数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool NonPositiveInt(string s)
        {
            Regex numbeRegex = new Regex(@"^((-\d+)|(0+))$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 验证非负浮点数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool NonNegativeFloat(string s)
        {
            Regex numbeRegex = new Regex(@"^\d+(\.\d+)?$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 验证正浮点数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool PositiveFloat(string s)
        {
            Regex numbeRegex = new Regex(@"^(([0-9]+\.[0-9]*[1-9][0-9]*)|([0-9]*[1-9][0-9]*\.[0-9]+)|([0-9]*[1-9][0-9]*))$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 验证有0-length 长度位小数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool PositiveFloat(string s,int length)
        {
            Regex numbeRegex = new Regex("^[.][0-9]+$|^[0-9]*[.]{0,length}[0-9]*$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }
        /// <summary>
        /// 非正浮点数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool NonPositiveFloat(string s)
        {
            Regex numbeRegex = new Regex(@"^((-\d+(\.\d+)?)|(0+(\.0+)?))$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 负浮点数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool NegativeFloat(string s)
        {
            Regex numbeRegex = new Regex(@"^(-(([0-9]+\.[0-9]*[1-9][0-9]*)|([0-9]*[1-9][0-9]*\.[0-9]+)|([0-9]*[1-9][0-9]*)))$");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 浮点数
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool IsFloat(string s)
        {
            Regex numbeRegex = new Regex(@"^(-?\d+)(\.\d+)?");
            if (numbeRegex.Match(s).Success)
            {
                return true;
            }
            return false;
        }
    }
}
