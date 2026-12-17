using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seprays.Model
{
    /// <summary>
    /// 切割模式
    /// </summary>
    public enum PatiernType
    {
        /// <summary>
        /// 全部未选择
        /// </summary>
        None = 00,

        /// <summary>
        /// 慢下刀
        /// </summary>
        Plunge = 01,

        /// <summary>
        /// 缓收刀
        /// </summary>
        Back = 02,

        /// <summary>
        /// 缓收刀+慢下刀
        /// </summary>
        Back_Plunge = 03,

        /// <summary>
        /// 回刀
        /// </summary>
        Return = 04,

        /// <summary>
        /// 重刀
        /// </summary>
        Again = 05,

        /// <summary>
        /// 重刀+回刀
        /// </summary>
        Again_Return = 06,

        /// <summary>
        /// 慢下刀+回刀
        /// </summary>
        Plunge_Return = 07,

        /// <summary>
        /// 慢下刀+重刀
        /// </summary>
        Plunge_Again = 08,

        /// <summary>
        /// 慢下刀+重刀+回刀
        /// </summary>
        Plunge_Again_Return = 09,

        /// <summary>
        /// 缓收刀+回刀
        /// </summary>
        Back_Return = 10,

        /// <summary>
        /// 缓收刀+重刀
        /// </summary>
        Back_Again = 11,

        /// <summary>
        /// 缓收刀+重刀+回刀
        /// </summary>
        Back_Again_Return = 12,

        /// <summary>
        /// 慢下刀+缓收刀+回刀
        /// </summary>
        Back_Plunge_Return = 13,

        /// <summary>
        /// 慢下刀+缓收刀+重刀
        /// </summary>
        Back_Plunge_Again = 14,

        /// <summary>
        /// 慢下刀+缓收刀+回刀+重刀
        /// </summary>
        ALL = 15,

    }
}
