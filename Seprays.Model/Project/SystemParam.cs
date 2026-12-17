using Seprays.Apparatus;
using Seprays.Core;
using Seprays.Model.Enum;
using Seprays.Model.Enum.Laser;
using Seprays.Model.Enum.TrayTran;
using Seprays.Model.Project;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
namespace Seprays.Model
{
    [Serializable]
    public class SystemParam
    {

        //后续考虑将轴参数改成组合方式 需要将档案相关参数类重新抽取组合成上层动态库

        //Z轴参数
        public int iAxisZ;
        public float Units_Z;
        public float Lspeed_Z;
        public float ManualSpeed_Z;
        public float Speed_Z;
        public float Accel_Z;
        public float Decel_Z;
        public float Sramp_Z;
        public float Step_Z;

        public float UnitsH_Z;
        public float LspeedH_Z;
        public float SpeedH_Z;
        public float AccelH_Z;
        public float DecelH_Z;
        public float CreepH_Z;
        public int Homeio_Z;

        //Z2轴参数
        public int iAxisZ2;
        public float Units_Z2;
        public float Lspeed_Z2;
        public float ManualSpeed_Z2;
        public float Speed_Z2;
        public float Accel_Z2;
        public float Decel_Z2;
        public float Sramp_Z2;
        public float Step_Z2;

        public float UnitsH_Z2;
        public float LspeedH_Z2;
        public float SpeedH_Z2;
        public float AccelH_Z2;
        public float DecelH_Z2;
        public float CreepH_Z2;
        public int Homeio_Z2;

        //X轴参数
        public int iAxisX;
        public float Units_X;
        public float Lspeed_X;
        public float ManualSpeed_X;
        public float Speed_X;
        public float Accel_X;
        public float Decel_X;
        public float Sramp_X;
        public float Step_X;

        public float UnitsH_X;
        public float LspeedH_X;
        public float SpeedH_X;
        public float AccelH_X;
        public float DecelH_X;
        public float CreepH_X;
        public int Homeio_X;

        //X2轴参数
        public int iAxisX2;
        public float Units_X2;
        public float Lspeed_X2;
        public float ManualSpeed_X2;
        public float Speed_X2;
        public float Accel_X2;
        public float Decel_X2;
        public float Sramp_X2;
        public float Step_X2;


        public float UnitsH_X2;
        public float LspeedH_X2;
        public float SpeedH_X2;
        public float AccelH_X2;
        public float DecelH_X2;
        public float CreepH_X2;
        public int Homeio_X2;
        //Y1轴参数
        public int iAxisY1;
        public float Units_Y1;
        public float Lspeed_Y1;
        public float ManualSpeed_Y1;
        public float Speed_Y1;
        public float Accel_Y1;
        public float Decel_Y1;
        public float Sramp_Y1;
        public float Step_Y1;

        public float UnitsH_Y1;
        public float LspeedH_Y1;
        public float SpeedH_Y1;
        public float AccelH_Y1;
        public float DecelH_Y1;
        public float CreepH_Y1;
        public int Homeio_Y1;
        //Y2轴参数
        public int iAxisY2;
        public float Units_Y2;
        public float Lspeed_Y2;
        public float ManualSpeed_Y2;
        public float Speed_Y2;
        public float Accel_Y2;
        public float Decel_Y2;
        public float Sramp_Y2;
        public float Step_Y2;

        public float UnitsH_Y2;
        public float LspeedH_Y2;
        public float SpeedH_Y2;
        public float AccelH_Y2;
        public float DecelH_Y2;
        public float CreepH_Y2;
        public int Homeio_Y2;

        //切割R轴参数
        public int iAxisR;
        public float Units_R;
        public float Lspeed_R;
        public float ManualSpeed_R;
        public float Speed_R;
        public float Accel_R;
        public float Decel_R;
        public float Sramp_R;
        public float Step_R;

        public float UnitsH_R;
        public float LspeedH_R;
        public float SpeedH_R;
        public float AccelH_R;
        public float DecelH_R;
        public float CreepH_R;
        public int Homeio_R;

        //锯片切割主轴
        public int iAxisS;
        public float Units_S;
        public float Lspeed_S;
        public float ManualSpeed_S;
        public float Speed_S;
        public float Accel_S;
        public float Decel_S;
        public float Sramp_S;
        public float Step_S;

        public float UnitsH_S;
        public float LspeedH_S;
        public float SpeedH_S;
        public float AccelH_S;
        public float DecelH_S;
        public float CreepH_S;
        public int Homeio_S;
        //MX轴参数
        public int iAxisMX;
        public float Units_MX;
        public float Lspeed_MX;
        public float ManualSpeed_MX;
        public float Speed_MX;
        public float Accel_MX;
        public float Decel_MX;
        public float Sramp_MX;
        public float Step_MX;

        public float UnitsH_MX;
        public float LspeedH_MX;
        public float SpeedH_MX;
        public float AccelH_MX;
        public float DecelH_MX;
        public float CreepH_MX;
        public int Homeio_MX;

        //MX2轴参数
        public int iAxisMX2;
        public float Units_MX2;
        public float Lspeed_MX2;
        public float ManualSpeed_MX2;
        public float Speed_MX2;
        public float Accel_MX2;
        public float Decel_MX2;
        public float Sramp_MX2;
        public float Step_MX2;

        public float UnitsH_MX2;
        public float LspeedH_MX2;
        public float SpeedH_MX2;
        public float AccelH_MX2;
        public float DecelH_MX2;
        public float CreepH_MX2;
        public int Homeio_MX2;

        //MY轴参数
        public int iAxisMY = -1;
        public float Units_MY;
        public float Lspeed_MY;
        public float ManualSpeed_MY;
        public float Speed_MY;
        public float Accel_MY;
        public float Decel_MY;
        public float Sramp_MY;
        public float Step_MY;

        public float UnitsH_MY;
        public float LspeedH_MY;
        public float SpeedH_MY;
        public float AccelH_MY;
        public float DecelH_MY;
        public float CreepH_MY;
        public int Homeio_MY;

        //MZ轴参数
        public int iAxisMZ;
        public float Units_MZ;
        public float Lspeed_MZ;
        public float ManualSpeed_MZ;
        public float Speed_MZ;
        public float Accel_MZ;
        public float Decel_MZ;
        public float Sramp_MZ;
        public float Step_MZ;

        public float UnitsH_MZ;
        public float LspeedH_MZ;
        public float SpeedH_MZ;
        public float AccelH_MZ;
        public float DecelH_MZ;
        public float CreepH_MZ;
        public int Homeio_MZ;

        //MZ轴参数
        public int iAxisMZ2;
        public float Units_MZ2;
        public float Lspeed_MZ2;
        public float ManualSpeed_MZ2;
        public float Speed_MZ2;
        public float Accel_MZ2;
        public float Decel_MZ2;
        public float Sramp_MZ2;
        public float Step_MZ2;

        public float UnitsH_MZ2;
        public float LspeedH_MZ2;
        public float SpeedH_MZ2;
        public float AccelH_MZ2;
        public float DecelH_MZ2;
        public float CreepH_MZ2;
        public int Homeio_MZ2;

        //MR轴参数
        public int iAxisMR;
        public float Units_MR;
        public float Lspeed_MR;
        public float ManualSpeed_MR;
        public float Speed_MR;
        public float Accel_MR;
        public float Decel_MR;
        public float Sramp_MR;
        public float Step_MR;

        public float UnitsH_MR;
        public float LspeedH_MR;
        public float SpeedH_MR;
        public float AccelH_MR;
        public float DecelH_MR;
        public float CreepH_MR;
        public int Homeio_MR;
        //IX轴参数
        public int iAxisIX;
        public float Units_IX;
        public float Lspeed_IX;
        public float ManualSpeed_IX;
        public float Speed_IX;
        public float Accel_IX;
        public float Decel_IX;
        public float Sramp_IX;
        public float Step_IX;

        public float UnitsH_IX;
        public float LspeedH_IX;
        public float SpeedH_IX;
        public float AccelH_IX;
        public float DecelH_IX;
        public float CreepH_IX;
        public int Homeio_IX;

        //IX2轴参数
        public int iAxisIX2;
        public float Units_IX2;
        public float Lspeed_IX2;
        public float ManualSpeed_IX2;
        public float Speed_IX2;
        public float Accel_IX2;
        public float Decel_IX2;
        public float Sramp_IX2;
        public float Step_IX2;

        public float UnitsH_IX2;
        public float LspeedH_IX2;
        public float SpeedH_IX2;
        public float AccelH_IX2;
        public float DecelH_IX2;
        public float CreepH_IX2;
        public int Homeio_IX2;

        //IY轴参数
        public int iAxisIY;
        public float Units_IY;
        public float Lspeed_IY;
        public float ManualSpeed_IY;
        public float Speed_IY;
        public float Accel_IY;
        public float Decel_IY;
        public float Sramp_IY;
        public float Step_IY;

        public float UnitsH_IY;
        public float LspeedH_IY;
        public float SpeedH_IY;
        public float AccelH_IY;
        public float DecelH_IY;
        public float CreepH_IY;
        public int Homeio_IY;
        //OX轴参数
        public int iAxisOX;
        public float Units_OX;
        public float Lspeed_OX;
        public float ManualSpeed_OX;
        public float Speed_OX;
        public float Accel_OX;
        public float Decel_OX;
        public float Sramp_OX;
        public float Step_OX;

        public float UnitsH_OX;
        public float LspeedH_OX;
        public float SpeedH_OX;
        public float AccelH_OX;
        public float DecelH_OX;
        public float CreepH_OX;
        public int Homeio_OX;
        //OY轴参数
        public int iAxisOY;
        public float Units_OY;
        public float Lspeed_OY;
        public float ManualSpeed_OY;
        public float Speed_OY;
        public float Accel_OY;
        public float Decel_OY;
        public float Sramp_OY;
        public float Step_OY;

        public float UnitsH_OY;
        public float LspeedH_OY;
        public float SpeedH_OY;
        public float AccelH_OY;
        public float DecelH_OY;
        public float CreepH_OY;
        public int Homeio_OY;
        //NG轴参数
        public int iAxisNG;
        public float Units_NG;
        public float Lspeed_NG;
        public float ManualSpeed_NG;
        public float Speed_NG;
        public float Accel_NG;
        public float Decel_NG;
        public float Sramp_NG;
        public float Step_NG;

        public float UnitsH_NG;
        public float LspeedH_NG;
        public float SpeedH_NG;
        public float AccelH_NG;
        public float DecelH_NG;
        public float CreepH_NG;
        public int Homeio_NG;

        //RF轴参数
        public int iAxisRF;
        public float Units_RF;
        public float Lspeed_RF;
        public float ManualSpeed_RF;
        public float Speed_RF;
        public float Accel_RF;
        public float Decel_RF;
        public float Sramp_RF;
        public float Step_RF;

        public float UnitsH_RF;
        public float LspeedH_RF;
        public float SpeedH_RF;
        public float AccelH_RF;
        public float DecelH_RF;
        public float CreepH_RF;
        public int Homeio_RF;

        //出料平台轴参数
        public int iAxisOP;
        public float Units_OP;
        public float Lspeed_OP;
        public float ManualSpeed_OP;
        public float Speed_OP;
        public float Accel_OP;
        public float Decel_OP;
        public float Sramp_OP;
        public float Step_OP;

        public float UnitsH_OP;
        public float LspeedH_OP;
        public float SpeedH_OP;
        public float AccelH_OP;
        public float DecelH_OP;
        public float CreepH_OP;
        public int Homeio_OP;

        //废料轴参数
        public int iAxisWX;
        public float Units_WX;
        public float Lspeed_WX;
        public float ManualSpeed_WX;
        public float Speed_WX;
        public float Accel_WX;
        public float Decel_WX;
        public float Sramp_WX;
        public float Step_WX;

        public float UnitsH_WX;
        public float LspeedH_WX;
        public float SpeedH_WX;
        public float AccelH_WX;
        public float DecelH_WX;
        public float CreepH_WX;
        public int Homeio_WX;

        //移载夹爪轴参数
        public int iAxisCJ;
        public float Units_CJ;
        public float Lspeed_WCJ;
        public float ManualSpeed_CJ;
        public float Speed_CJ;
        public float Accel_CJ;
        public float Decel_CJ;
        public float Sramp_CJ;
        public float Step_CJ;

        public float UnitsH_CJ;
        public float LspeedH_CJ;
        public float SpeedH_CJ;
        public float AccelH_CJ;
        public float DecelH_CJ;
        public float CreepH_CJ;
        public int Homeio_CJ;

        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_MX;
        /// <summary>
        /// 入料点位置
        /// </summary>
        public float PcbInPos_MX;
        /// <summary>
        /// 第一台板置料位置
        /// </summary>
        public float PcbPutPos_MX;
        /// <summary>
        /// 第一台板取料位置
        /// </summary>
        public float PcbTakePos_MX;
        /// <summary>
        /// 第二台板置料位置
        /// </summary>
        public float PcbPutPos2_MX;
        /// <summary>
        /// 第二台板取料位置
        /// </summary>
        public float PcbTakePos2_MX;
        /// <summary>
        /// 废料区位置
        /// </summary>
        public float WastePos_MX;
        /// <summary>
        /// 出料区位置
        /// </summary>
        public float PcbOutPos_MX;
        /// <summary>
        /// 自由旋转极限
        /// </summary>
        public float SafeRevolve_MX;
        /// <summary>
        /// 第二出料补偿位置
        /// </summary>
        public float PcbOutCompensate_MX;
        /// <summary>
        /// 中转台位置
        /// </summary>
        public float TransportPos_MX;

        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_MX2;
        /// <summary>
        /// 入料点位置
        /// </summary>
        public float PcbInPos_MX2;
        /// <summary>
        /// 第一台板置料位置
        /// </summary>
        public float PcbPutPos_MX2;
        /// <summary>
        /// 第一台板取料位置
        /// </summary>
        public float PcbTakePos_MX2;
        /// <summary>
        /// 第二台板置料位置
        /// </summary>
        public float PcbPutPos2_MX2;
        /// <summary>
        /// 第二台板取料位置
        /// </summary>
        public float PcbTakePos2_MX2;
        /// <summary>
        /// 废料区位置
        /// </summary>
        public float WastePos_MX2;
        /// <summary>
        /// 出料区位置
        /// </summary>
        public float PcbOutPos_MX2;
        /// <summary>
        /// 自由旋转极限
        /// </summary>
        public float SafeRevolve_MX2;
        /// <summary>
        /// 第二出料补偿位置
        /// </summary>
        public float PcbOutCompensate_MX2;

        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_MY;
        /// <summary>
        /// 入料点位置
        /// </summary>
        public float PcbInPos_MY;
        /// <summary>
        /// 第一台板置料位置
        /// </summary>
        public float PcbPutPos_MY;
        /// <summary>
        /// 第一台板取料位置
        /// </summary>
        public float PcbTakePos_MY;
        /// <summary>
        /// 第二台板置料位置
        /// </summary>
        public float PcbPutPos2_MY;
        /// <summary>
        /// 第二台板取料位置
        /// </summary>
        public float PcbTakePos2_MY;
        /// <summary>
        /// 废料区位置
        /// </summary>
        public float WastePos_MY;
        /// <summary>
        /// 出料区位置
        /// </summary>
        public float PcbOutPos_MY;
        /// <summary>
        /// 自由旋转极限
        /// </summary>
        public float SafeRevolve_MY;
        /// <summary>
        /// 第二出料补偿位置
        /// </summary>
        public float PcbOutCompensate_MY;
        /// <summary>
        /// 中转台位置
        /// </summary>
        public float TransportPos_MY;


        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_MZ;
        /// <summary>
        /// 入料点位置
        /// </summary>
        public float PcbInPos_MZ;
        /// <summary>
        /// 第一台板置料位置
        /// </summary>
        public float PcbPutPos_MZ;
        /// <summary>
        /// 第一台板取料位置
        /// </summary>
        public float PcbTakePos_MZ;

        /// <summary>
        /// 第2台板置料位置
        /// </summary>
        public float PcbPutPos2_MZ;
        /// <summary>
        /// 第2台板取料位置
        /// </summary>
        public float PcbTakePos2_MZ;
        /// <summary>
        /// 废料区位置
        /// </summary>
        public float WastePos_MZ;
        /// <summary>
        /// 出料区位置
        /// </summary>
        public float PcbOutPos_MZ;
        /// <summary>
        /// 摆盘抬升高度
        /// </summary>
        public float PcbOutLiftingHeight_MZ;
        /// <summary>
        /// 出料下放慢速距离
        /// </summary>
        public float PcbDownDecPos_MZ;
        /// <summary>
        /// 入料取料慢速距离
        /// </summary>
        public float PcbUpDecPos_MZ;
        /// <summary>
        /// 台板置料慢速距离
        /// </summary>
        public float PcbPutDecPos_MZ;
        /// <summary>
        /// 台板取料慢速距离
        /// </summary>
        public float PcbTakeDecPos_MZ;
        /// <summary>
        /// 慢行速度
        /// </summary>
        public float PcbDecSpeed_MZ;
        /// <summary>
        /// 中转台位置
        /// </summary>
        public float TransportPos_MZ;

        /// <summary>
        /// 多板入料模式
        /// </summary>
        public bool FeedByMauch;

        /// <summary>
        /// 多板出料料模式
        /// </summary>
        public bool DischargeByMauch;

        /// <summary>
        /// 底层设备回流
        /// </summary>
        public bool DownReflux;
        /// <summary>
        /// 过板模式
        /// </summary>
        public bool PassMode;

        /// <summary>
        /// 连续入料模式
        /// </summary>
        public bool KeepFeed;

        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_MR;
        /// <summary>
        /// 入料点位置
        /// </summary>
        public float PcbInPos_MR;
        /// <summary>
        /// 第一台板置料位置
        /// </summary>
        public float PcbPutPos_MR;
        /// <summary>
        /// 第一台板取料位置
        /// </summary>
        public float PcbTakePos_MR;
        /// <summary>
        /// 第二台板置料位置
        /// </summary>
        public float PcbPutPos2_MR;
        /// <summary>
        /// 第二台板取料位置
        /// </summary>
        public float PcbTakePos2_MR;
        /// <summary>
        /// 废料区位置
        /// </summary>
        public float WastePos_MR;
        /// <summary>
        /// 出料区位置
        /// </summary>
        public float PcbOutPos_MR;
        /// <summary>
        /// 旋转极限位
        /// </summary>
        public float SafeLimitPos_MR;
        /// <summary>
        /// 中转台位置
        /// </summary>
        public float TransportPos_MR;

        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_CJ;
        /// <summary>
        /// 入料点位置
        /// </summary>
        public float PcbInPos_CJ;
        /// <summary>
        /// 第一台板置料位置
        /// </summary>
        public float PcbPutPos_CJ;
        /// <summary>
        /// 第一台板取料位置
        /// </summary>
        public float PcbTakePos_CJ;
        /// <summary>
        /// 第二台板置料位置
        /// </summary>
        public float PcbPutPos2_CJ;
        /// <summary>
        /// 第二台板取料位置
        /// </summary>
        public float PcbTakePos2_CJ;
        /// <summary>
        /// 废料区位置
        /// </summary>
        public float WastePos_CJ;
        /// <summary>
        /// 出料区位置
        /// </summary>
        public float PcbOutPos_CJ;
        /// <summary>
        /// 旋转极限位
        /// </summary>
        public float SafeLimitPos_CJ;
        /// <summary>
        /// 中转台位置
        /// </summary>
        public float TransportPos_CJ;

        /// <summary>
        /// 输出长度
        /// </summary>
        public float TransportLength_IX;
        /// <summary>
        /// 输出间隔
        /// </summary>
        public float TransportInterval_IX;

        /// <summary>
        /// 第一工作点
        /// </summary>
        public float WorkPos_IX;
        /// <summary>
        /// 第二工作点
        /// </summary>
        public float WorkPos2_IX;
        /// <summary>
        /// 第三工作点
        /// </summary>
        public float WorkPos3_IX;
        /// <summary>
        /// 输送退载具速度
        /// </summary>
        public float TransportSpeed_IX;
        /// <summary>
        /// 输送退载具功能
        /// </summary>
        public int BackEnable_IX;
        /// <summary>
        /// 入料载具双基板
        /// </summary>
        public int DoubleSubstrate_IX;

        /// <summary>
        /// 入料载具双基板
        /// </summary>
        public int TimeOut_IX;
        /// <summary>
        /// 出料优先级
        /// </summary>
        public DischargePriorityEnum DischargePriority;
        /// <summary>
        /// 出料模式
        /// </summary>
        public DischargeModuleEnum DischargeModule;
        /// <summary>
        /// 出料形态
        /// </summary>
        public DischargeTypeEnum DischargeType;
        /// <summary>
        /// 进出料板边设定
        /// </summary>
        public FEWithTabEnum FEWithTab;
        /// <summary>
        /// NG模式
        /// </summary>
        public NgModuleEnum NgModule;
        /// <summary>
        /// 出废料方式
        /// </summary>
        public WasteDischargeMethodEnum WasteDischargeMethod;

        /// <summary>
        /// 出料优先
        /// </summary>
        public bool OutFirst_IX;

        /// <summary>
        /// 选择出料皮带
        /// </summary>
        public bool Discharge_Pulling_Enable;
        /// <summary>
        /// 选择出料轨道
        /// </summary>
        public bool Discharge_Track_Enable;
        /// <summary>
        /// 选择NG拉带
        /// </summary>
        public bool NG_Pull_Enable;
        /// <summary>
        /// 选择NG-X轴
        /// </summary>
        public bool NG_X_Enable;
        /// <summary>
        /// 选择废料皮带
        /// </summary>
        public bool Waste_Pull_Enable;
        /// <summary>
        /// 盖板操作
        /// </summary>
        public CoverOperType CoverOper;

        

        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_IY;

        /// <summary>
        /// 宽度调整位置
        /// </summary>
        public float PcbClampPos_IY;

        /// <summary>
        /// 归位最大实际宽度
        /// </summary>
        public float HomeOffset_IY;



        /// <summary>
        /// 输出长度
        /// </summary>
        public float TransportLength_OX;
        /// <summary>
        /// 输出间隔
        /// </summary>
        public float TransportInterval_OX;
        /// <summary>
        /// 输送退载具速度
        /// </summary>
        public float TransportSpeed_OX;

        /// <summary>
        /// 出料超时
        /// </summary>
        public float TimeOut_OX;

        /// <summary>
        /// 工作点位置
        /// </summary>
        public float WorkPos_OY;

        /// <summary>
        /// 宽度调整位置
        /// </summary>
        public float PcbClampPos_OY;

        /// <summary>
        /// 归位最大实际宽度
        /// </summary>
        public float HomeOffset_OY;



        public float FsLimit_X;
        public float RsLimit_X;
        public float FsLimit_X2;
        public float RsLimit_X2;
        public float FsLimit_Y1;
        public float RsLimit_Y1;
        public float FsLimit_Y2;
        public float RsLimit_Y2;
        public float FsLimit_Z;
        public float RsLimit_Z;
        public float FsLimit_Z2;
        public float RsLimit_Z2;
        public float FsLimit_MX;
        public float RsLimit_MX;
        public float FsLimit_MX2;
        public float RsLimit_MX2;
        public float FsLimit_MY;
        public float RsLimit_MY;
        public float FsLimit_MZ;
        public float RsLimit_MZ;
        public float FsLimit_MZ2;
        public float RsLimit_MZ2;
        public float FsLimit_MR;
        public float RsLimit_MR;
        public float FsLimit_CJ;
        public float RsLimit_CJ;
        public float FsLimit_IX;
        public float RsLimit_IX;
        public float FsLimit_IX2;
        public float RsLimit_IX2;
        public float FsLimit_IY;
        public float RsLimit_IY;
        public float FsLimit_OX;
        public float RsLimit_OX;
        public float FsLimit_OY;
        public float RsLimit_OY;
        public float FsLimit_R;
        public float RsLimit_R;
        public float FsLimit_NG;
        public float RsLimit_NG;
        public float FsLimit_WX;
        public float RsLimit_WX;
        public float FsLimit_RF;
        public float RsLimit_RF;
        public float FsLimit_OP;
        public float RsLimit_OP;
        /// <summary>
        /// 废料拉带输送距离
        /// </summary>
        public float WXTransportLengt;
        /// <summary>
        /// 废料拉带输送间隔
        /// </summary>
        public float WXTransportInterval;
        /// <summary>
        /// 回流轨道输送距离
        /// </summary>
        public float RFTransportLengt;
        /// <summary>
        /// 回流轨道输送间隔
        /// </summary>
        public float RFTransportInterval;

        /// <summary>
        /// 出料平台放料位
        /// </summary>
        public float OPPutPos;
        /// <summary>
        /// 出料平台出料位
        /// </summary>
        public float OPOutPos;
        /// <summary>
        /// 系统语言
        /// </summary>
        public int SystemLanguage = 0;

        /// <summary>
        /// 相机对位亮度
        /// </summary>
        public long LightFunction3;
        /// <summary>
        /// 相机程式亮度
        /// </summary>
        public long LightFunction4;
        /// <summary>
        /// 相机模拟亮度
        /// </summary>
        public long LightFunction5;
        /// <summary>
        /// 相机作业高度亮度
        /// </summary>
        public long LightFunction6;
        /// <summary>
        /// 相机中心校正亮度
        /// </summary>
        public long LightFunction7;
        /// <summary>
        /// 相机参数设置-软体设定-解析度计算亮度
        /// </summary>
        public long LightResolutionCompute;
        /// <summary>
        /// 相机参数设置-软体设定-设定样式亮度
        /// </summary>
        public long LightBasicMarkStyleAcquisition;
        /// <summary>
        /// 相机相机参数设置-软体设定-标靶设定亮度
        /// </summary>
        public long LightTargetSet;

      

        /// <summary>
        /// 左平台当前切刀路径
        /// </summary>
        public string LeftProjPath;
        /// <summary>
        /// 左平台当前切刀路径文件名
        /// </summary>
        public string LeftProjName;
        /// <summary>
        /// 右平台当前切刀路径
        /// </summary>
        public string RightProjPath;
        /// <summary>
        /// 右平台当前切刀路径文件名
        /// </summary>
        public string RightProjName;
        /// <summary>
        /// 刀头与相机镜头中心点实际坐标偏离值（铣刀 校正值）
        /// </summary>
        public PointF deviationXY = new PointF();
        /// <summary>
        /// 刀头与相机镜头中心点实际坐标偏离值（铣刀 校正值）
        /// </summary>
        public PointF deviationXY2 = new PointF();
        /// <summary>
        /// 刀头与相机镜头中心点实际坐标偏离值（锯片 水平校正值）
        /// </summary>
        public PointF deviationXYR = new PointF();

        /// <summary>
        /// 刀头与相机镜头中心点实际坐标偏离值（锯片 垂直校正值）
        /// </summary>
        public PointF deviationXYN = new PointF();
        /// <summary>
        /// //主轴是否运转
        /// </summary>
        public bool PrincipalAxisStatus = false;

        /// <summary>
        /// 铣刀直径
        /// </summary>
        public float CutterDiameter = 1;
        /// <summary>
        /// 相机X方向分辨率
        /// </summary>
        public float ResolutionX = 0.00905f;
        /// <summary>
        /// 相机Y方向分辨率
        /// </summary>
        public float ResolutionY = 0.00905f;

        /// <summary>
        /// 相机X方向分辨率
        /// </summary>
        public float ResolutionX2 = 0.00905f;
        /// <summary>
        /// 相机Y方向分辨率
        /// </summary>
        public float ResolutionY2 = 0.00905f;
        /// <summary>
        /// 测试模式
        /// </summary>
        public bool TestMode = false;
        /// <summary>
        /// 左慢下刀速度
        /// </summary>
        public float LeftPlungeCutSpeed;
        /// <summary>
        /// 右慢下刀速度
        /// </summary>
        public float RightPlungeCutSpeed;
        /// <summary>
        /// 左缓收刀速度
        /// </summary>
        public float LeftBackCutSpeed;
        /// <summary>
        /// 右缓收刀速度
        /// </summary>
        public float RightBackCutSpeed;
        /// <summary>
        /// 刀具的加深间距
        /// </summary>
        public float DeepenDistance;


        /// <summary>
        /// 显示整版扫描图
        /// </summary>
        public bool DisplayScanImg = false;
        /// <summary>
        ///左视觉对位
        /// </summary>
        public bool LeftVisionParaPosition = false;
        /// <summary>
        /// 右视觉对位
        /// </summary>
        public bool RightVisionParaPosition = false;
        /// <summary>
        /// 自动集尘机选项
        /// </summary>
        public bool AutoPrecipitron = false;
        /// <summary>
        /// 强制集尘机选项
        /// </summary>
        public bool ForcePrecipitron = false;

        #region 刀具寿命管理
        /// <summary>
        /// 刀具是否启用多段使用
        /// </summary>
        public bool CutterDeepen;

        /// <summary>
        /// 2平台刀具是否启用多段使用
        /// </summary>
        public bool CutterDeepen2;

        /// <summary>
        /// 当前使用的刀有几段
        /// </summary>
        public int SegmentNuber = 1;
        /// <summary>
        /// 2平台当前使用的刀有几段
        /// </summary>
        public int SegmentNuber2 = 1;

        /// <summary>
        /// 切割寿命管控-数量
        /// </summary>
        public bool CutterLifeNumber;
        /// <summary>
        /// 切割寿命管控-距离
        /// </summary>
        public bool CutterLifeDst;

        #region 切割距离管控方式

        /// <summary>
        /// 当前使用的刀的第几段
        /// </summary>
        public int CurSegmentNuber=1;
        /// <summary>
        /// 2平台当前使用的刀的第几段
        /// </summary>
        public int CurSegmentNuber2 = 1;

        /// <summary>
        /// 当前使用的刀总共已使用距离 ，就是多段都计算的总数
        /// </summary>
        public float CutDistance;
        /// <summary>
        /// 2平台当前使用的刀总共已使用距离 ，就是多段都计算的总数
        /// </summary>
        public float CutDistance2;


        /// <summary>
        /// 刀具的单段的使用距离
        /// </summary>
        public float Lifetime = 1;
        /// <summary>
        /// 2平台刀具的单段的使用距离
        /// </summary>
        public float Lifetime2 = 1;
        /// <summary>
        /// 锯片使用寿命(距离)
        /// </summary>
        public float SawLifetime = 1;

        /// <summary>
        /// 当前使用的刀的当前段的使用距离
        /// </summary>
        public float CutterLength;
        /// <summary>
        /// 2平台当前使用的刀的当前段的使用距离
        /// </summary>
        public float CutterLength2;
        /// <summary>
        /// 当前锯片使用距离
        /// </summary>
        public float SawLength;

        #endregion

        #region 切割数量管控方式

        /// <summary>
        /// 当前刀具切割数量总和
        /// </summary>
        public int CutNumber;
        /// <summary>
        /// 当前刀具切割数量总和
        /// </summary>
        public int CutNumber2;


        /// <summary>
        /// 刀具的单段的切割数量
        /// </summary>
        public int LifetimeNumber = 1;
        /// <summary>
        /// 刀具的单段的切割数量
        /// </summary>
        public int LifetimeNumber2 = 1;
        /// <summary>
        /// 锯片使用寿命(数量)
        /// </summary>
        public int SawLifetimeNumber = 1;


        /// <summary>
        /// 当前使用的刀的当前段的切割数量
        /// </summary>
        public int CurrCutterNumber;
        /// <summary>
        /// 2平台当前使用的刀的当前段的切割数量
        /// </summary>
        public float CurrCutterNumber2;
        /// <summary>
        /// 锯片当前切割数量
        /// </summary>
        public int SawCutNumber = 0;

        #endregion

        #endregion

        public long LeftPieceTime;//未启用
        public long RightPieceTime;//未启用
        public long LeftCumulativeProduction;//未启用
        public long RightCumulativeProduction;//未启用
        /// <summary>
        /// 累计产量
        /// </summary>
        public long CumulativeProduction;
        /// <summary>
        /// 总的工作时间
        /// </summary>
        public long WorkHours;
        public long LeftAverageWorkHours;//未启用
        public long RightAverageWorkHours;//未启用
        /// <summary>
        /// 总的暂停时间
        /// </summary>
        public TimeSpan PauseTimeSpan;
        /// <summary>
        /// 总的计划内停止时间
        /// </summary>
        public TimeSpan StopTimeSpan;
        /// <summary>
        /// 总的计划外停止时间
        /// </summary>
        public TimeSpan Stop_AccidentTimeSpan;
        /// <summary>
        /// 生产节拍时间
        /// </summary>
        public TimeSpan ProductionTaktTimeSpan;

        /// <summary>
        /// 分板开始时间_左平台
        /// </summary>
        public DateTime CuttingStartTime_Left { get; set; } = DateTime.Now;

        /// <summary>
        /// 分板结束时间_左平台
        /// </summary>
        public DateTime CuttingEndTime_Left { get; set; } = DateTime.Now;

        /// <summary>
        /// 分板开始时间_右平台
        /// </summary>
        public DateTime CuttingStartTime_Right { get; set; } = DateTime.Now;

        /// <summary>
        /// 分板结束时间_右平台
        /// </summary>
        public DateTime CuttingEndTime_Right { get; set; } = DateTime.Now;

        public int[] InNums = new int[200];//运动控制卡IN端口队列
        public int[] OutNums = new int[200];//运动控制卡OUT端口队列
        public string[] InName = new string[200];//运动控制卡IN端口名称队列
        public string[] OutName = new string[200];//运动控制卡OUT端口名称队列
        public bool[] InvertInNums = new bool[200];//运动控制卡端口反转队列

        /// <summary>
        /// 铣刀位置检测偏差值是否启用
        /// </summary>
        public bool CutterPosOffsetCheck;
        /// <summary>
        /// 铣刀位置检测偏差值
        /// </summary>
        public float CutterPosOffset;
        /// <summary>
        /// 左刀槽相机焦点位置
        /// </summary>
        public float LeftCutterTestFocalDistance = 0;
        /// <summary>
        /// 右刀槽相机焦点位置
        /// </summary>
        public float RightCutterTestFocalDistance = 0;
       /// <summary>
       /// 刀具mark点坐标
       /// </summary>
        public PointF[] BaseCutterPos = new PointF[20];
        /// <summary>
        /// 刀具mark点样式
        /// </summary>
        public Bitmap[] ImageCutter = new Bitmap[20];
        /// <summary>
        /// mark点查找区域
        /// </summary>
        public MyRect[] SearchRectangle = new MyRect[20];
        /// <summary>
        /// 圆形mark点半径
        /// </summary>
        public float[] CircleRadius = new float[20];

        /// <summary>
        /// 左标靶得分标准
        /// </summary>
        public int LeftMinScore;
        /// <summary>
        /// 右标靶得分标准
        /// </summary>
        public int RightMinScore;
        /// <summary>
        /// 左铣刀直径检测位置 X
        /// </summary>
        public float LeftDiameterTestPosX;
        /// <summary>
        /// 左平台铣刀直径检测位置 X2
        /// </summary>
        public float LeftDiameterTestPosX2;
        /// <summary>
        /// 右铣刀直径检测位置 X
        /// </summary>
        public float RightDiameterTestPosX;
        /// <summary>
        /// 右铣刀直径检测位置 X2
        /// </summary>
        public float RightDiameterTestPosX2;
        /// <summary>
        /// 左平台铣刀直径检测起始位置
        /// </summary>
        public float DiameterTestStartPosY1;
        /// <summary>
        /// 左平台铣刀直径检测终止位置
        /// </summary>
        public float DiameterTestEndPosY1;
        /// <summary>
        /// 右平台铣刀直径检测起始位置
        /// </summary>
        public float DiameterTestStartPosY2;
        /// <summary>
        /// 右平台铣刀直径检测终止位置
        /// </summary>
        public float DiameterTestEndPosY2;

        /// <summary>
        /// 左平台X轴丢刀位
        /// </summary>
        public float LeftCutterDiscardPosX;
        /// <summary>
        /// 右平台X轴丢刀位
        /// </summary>
        public float RightCutterDiscardPosX;
        //暂时无用
        public float LeftCutterDiscardPosX2;
        /// <summary>
        /// 右平台X2轴丢刀位
        /// </summary>
        public float RightCutterDiscardPosX2;
        public float CutterDiscardPosY1;
        public float CutterDiscardPosY2;
        public float DiameterTestPosZ;
        public float DiameterTestPosZ2;

        public float GraspingNeedlePosZ;
        public float GraspingNeedlePosZ2;
        public float CutterDiscardHeightZ;
        public float CutterDiscardHeightZ2;
        public float BrokenNeedleTestHeightZ;
        public float BrokenNeedleTestHeightZ2;
        public float CutterTestHeightZ;
        /// <summary>
        /// 断刀检测终点位置
        /// </summary>
        public float CutterTestHeightZ2;
        /// <summary>
        /// 切割Z轴（主轴1）断刀检测位标定标准铣刀直径(mm)
        /// </summary>
        public float StandardCutterDiameterZ = 1.0f;
        /// <summary>
        /// 切割Z2轴（主轴2）断刀检测位标定标准铣刀直径(mm)
        /// </summary>
        public float StandardCutterDiameterZ2 = 1.0f;
        /// <summary>
        /// 铣刀直径对照刃长设定(mm)：0.5 / 0.8 / 1.0 / 1.2 / 1.5 / 1.6 / 1.8 / 2.0 / 2.5
        /// </summary>
        public float CutterBladeLength_0_5;
        public float CutterBladeLength_0_8;
        public float CutterBladeLength_1_0;
        public float CutterBladeLength_1_2;
        public float CutterBladeLength_1_5;
        public float CutterBladeLength_1_6;
        public float CutterBladeLength_1_8;
        public float CutterBladeLength_2_0;
        public float CutterBladeLength_2_5;

        /// <summary>
        /// 支持的标准铣刀直径选项列表(mm)
        /// </summary>
        public static readonly float[] StandardCutterDiameters = new float[]
        {
            0.5f, 0.8f, 1.0f, 1.2f, 1.5f, 1.6f, 1.8f, 2.0f, 2.5f
        };

        /// <summary>
        /// 获取规范化后的标准铣刀直径（兼容旧配置反序列化为 0 的情况，默认返回 1.0mm）
        /// </summary>
        public float GetNormalizedStandardCutterDiameter(int spindleIndex)
        {
            float raw = (spindleIndex == 2) ? StandardCutterDiameterZ2 : StandardCutterDiameterZ;
            if (raw <= 0f) return 1.0f;
            foreach (float d in StandardCutterDiameters)
            {
                if (Math.Abs(raw - d) < 0.01f) return d;
            }
            return 1.0f;
        }

        /// <summary>
        /// 按铣刀直径(mm)查询对应的刃长设定(mm)
        /// </summary>
        public float GetCutterBladeLength(float diameter)
        {
            if (Math.Abs(diameter - 0.5f) < 0.01f) return CutterBladeLength_0_5;
            if (Math.Abs(diameter - 0.8f) < 0.01f) return CutterBladeLength_0_8;
            if (Math.Abs(diameter - 1.0f) < 0.01f) return CutterBladeLength_1_0;
            if (Math.Abs(diameter - 1.2f) < 0.01f) return CutterBladeLength_1_2;
            if (Math.Abs(diameter - 1.5f) < 0.01f) return CutterBladeLength_1_5;
            if (Math.Abs(diameter - 1.6f) < 0.01f) return CutterBladeLength_1_6;
            if (Math.Abs(diameter - 1.8f) < 0.01f) return CutterBladeLength_1_8;
            if (Math.Abs(diameter - 2.0f) < 0.01f) return CutterBladeLength_2_0;
            if (Math.Abs(diameter - 2.5f) < 0.01f) return CutterBladeLength_2_5;
            return 0f;
        }

        /// <summary>
        /// 按铣刀直径(mm)写入对应的刃长设定(mm)
        /// </summary>
        public void SetCutterBladeLength(float diameter, float bladeLength)
        {
            if (Math.Abs(diameter - 0.5f) < 0.01f) CutterBladeLength_0_5 = bladeLength;
            else if (Math.Abs(diameter - 0.8f) < 0.01f) CutterBladeLength_0_8 = bladeLength;
            else if (Math.Abs(diameter - 1.0f) < 0.01f) CutterBladeLength_1_0 = bladeLength;
            else if (Math.Abs(diameter - 1.2f) < 0.01f) CutterBladeLength_1_2 = bladeLength;
            else if (Math.Abs(diameter - 1.5f) < 0.01f) CutterBladeLength_1_5 = bladeLength;
            else if (Math.Abs(diameter - 1.6f) < 0.01f) CutterBladeLength_1_6 = bladeLength;
            else if (Math.Abs(diameter - 1.8f) < 0.01f) CutterBladeLength_1_8 = bladeLength;
            else if (Math.Abs(diameter - 2.0f) < 0.01f) CutterBladeLength_2_0 = bladeLength;
            else if (Math.Abs(diameter - 2.5f) < 0.01f) CutterBladeLength_2_5 = bladeLength;
        }
        public int ToolChangeIndicate;

        /// <summary>
        /// X1轴安全避让位
        /// </summary>
        public float SafeAvoidanceX;
        /// <summary>
        /// X2轴安全避让位
        /// </summary>
        public float SafeAvoidanceX2;
        /// <summary>
        /// 换刀模式
        /// </summary>
        public int ToolChangeMode;
        /// <summary>
        /// 主轴怠速时间
        /// </summary>
        public int SpLowTime = 60;

        /// <summary>
        /// 铣刀总数
        /// </summary>
        public int CutterTotalNum;
        /// <summary>
        /// 平台刀具数量
        /// </summary>
        public int platCutterNum = 6;

        /// <summary>
        /// 铣刀剩余数量
        /// </summary>
        public int CutterNumber = 6;

        /// <summary>
        /// 左平台铣刀剩余数量
        /// </summary>
        public int LeftCutterNumber = 6;
        /// <summary>
        /// 右平台铣刀剩余数量
        /// </summary>
        public int RightCutterNumber = 6;

        /// <summary>
        /// X1轴的安全位
        /// </summary>
        public float SafeLocationX;
        /// <summary>
        /// X1轴的换刀位置
        /// </summary>
        public float ChangeLocationX;
        /// <summary>
        /// X2轴的安全位
        /// </summary>
        public float SafeLocationX2;
        /// <summary>
        /// X2轴的换刀位置
        /// </summary>
        public float ChangeLocationX2;
        /// <summary>
        /// Y1轴的安全位
        /// </summary>
        public float SafeLocationY1;
        /// <summary>
        /// Y2轴的安全位
        /// </summary>
        public float SafeLocationY2;
        /// <summary>
        /// Z1轴的安全位
        /// </summary>
        public float SafeLocationZ1;
        /// <summary>
        /// Z1轴的安全位
        /// </summary>
        public float SafeLocationZ2;
        /// <summary>
        /// R1轴的安全位
        /// </summary>
        public float SafeLocationR1;
        /// <summary>
        /// R2轴的安全位
        /// </summary>
        public float SafeLocationR2;
        /// <summary>
        /// 左平台切割位置
        /// </summary>
        public float LeftCuttingPosition;
        /// <summary>
        /// 右平台切割位置
        /// </summary>
        public float RightCuttingPosition;
        /// <summary>
        /// Y1置料位置
        /// </summary>
        public float MaterialPlacePosY1;
        /// <summary>
        /// Y1取料位置
        /// </summary>
        public float PickUpPosY1;
        /// <summary>
        /// Y2置料位置
        /// </summary>
        public float MaterialPlacePosY2;
        /// <summary>
        /// Y2取料位置
        /// </summary>
        public float PickUpPosY2;

        /// <summary>
        /// Mark点偏差值上限
        /// </summary>
        public float MarkDeviationUpperLimit;
        /// <summary>
        /// 安全门检知关闭,是否停止
        /// </summary>
        public bool DoorTestClose = true;
        /// <summary>
        /// 安全光栅检知关闭,是否停止
        /// </summary>
        public bool LightTestClose = true;
        /// <summary>
        /// 二合一单平台模式
        /// </summary>
        public bool SinglePlatMode;
        /// <summary>
        /// 是否启用指纹识别模式
        /// </summary>
        public bool StartUsingFingerMode;
        /// <summary>
        /// 左平台刀径测量补偿值
        /// </summary>
        public float LeftCutterDiameterCompensation;
        /// <summary>
        /// 右平台刀径测量补偿值
        /// </summary>
        public float RightCutterDiameterCompensation;
        /// <summary>
        /// 入料轨道宽度补偿值
        /// </summary>
        public float FeedTrackWidthCompensate;
        /// <summary>
        /// 出料轨道宽度补偿值
        /// </summary>
        public float OutputTrackWidthCompensate;

        /// <summary>
        /// 基础Mark点样式  HObject 初始化为new Hobject 时序列化会报错
        /// </summary>
        public Bitmap ho_ImageBaskMarkStyle1 = null;
        /// <summary>
        /// 基础Mark点成绩
        /// </summary>
        public double BaskMarkStyleScore1;
        /// <summary>
        /// 基础Mark比较是否启用
        /// </summary>
        public bool BaskMarkStyle1;
        /// <summary>
        /// Mark点对齐不修正
        /// </summary>
        public bool AlignWithoutCorrect = false;

        /// <summary>
        /// 防呆mark
        /// </summary>
        public bool FoolProof = false;

        /// <summary>
        /// 是否断刀检测
        /// </summary>
        public bool BrokenCheck;
        /// <summary>
        /// 是否刀径检测
        /// </summary>
        public bool DiameterCheck;
        /// <summary>
        /// 屏蔽丢刀
        /// </summary>
        public bool DropKnife;
        /// <summary>
        /// 相机默认焦点位置
        /// </summary>
        public float DefaultFocusPosition;
        /// <summary>
        /// 右平台相机默认焦点位置
        /// </summary>
        public float RightDefaultFocusPosition;
        /// <summary>
        /// 手动模式
        /// </summary>
        public bool ManualMode =true;

        /// <summary>
        /// 设备类型
        /// </summary>
        public DevicesType Devices;
        /// <summary>
        /// 是否有盖板
        /// </summary>
        public bool CoverPlate;
        /// <summary>
        /// 左平台盖板打开安全位置
        /// </summary>
        public float LeftCoverSafePos;
        /// <summary>
        /// 右平台盖板打开安全位置
        /// </summary>
        public float RightCoverSafePos;

        /// <summary>
        /// 出料NG料盘功能X/Y(10)
        /// </summary>
        public bool PcbOutNG;
        /// <summary>
        /// 安全门栓锁解除时间(min)
        /// </summary>
        public int SafeDoorReleaseTime;
        /// <summary>
        /// 集尘过负压延迟时间报警(sec)
        /// </summary> 
        public int DustNegativeDelay;
        /// <summary>
        /// 出料检测关闭(X21)
        /// </summary>
        public bool PcbOutCheckClose;
        /// <summary>
        /// 废料_气缸不下降
        /// </summary>
        public bool WasteCylinderNotDown;
        /// <summary>
        /// 光栅设定
        /// </summary>
        public bool GratingSetting;

        /// <summary>
        /// 取料失败再取一次
        /// </summary>
        public bool PcbTaskFailAgain;
        /// <summary>
        /// 集尘机延迟开启时间(m)
        /// </summary>
        public int DustStartDelay;
        /// <summary>
        /// 集尘机延迟停止时间(m)
        /// </summary>
        public int DustStopDelay;
        /// <summary>
        /// 真空吸附时间(100ms)
        /// </summary>
        public int VacuumOpenTime;
        /// <summary>
        /// 入料吸附真空破时间(100ms)
        /// </summary>
        public int PcbInVacuumCloseTime;
        /// <summary>
        /// 出料吸附真空破时间(100ms)
        /// </summary>
        public int PcbOutVacuumCloseTime;

        /// <summary>
        /// 摆满盘功能
        /// </summary>
        public bool Plateful;
        
        /// <summary>
        /// 移载双气缸 true-进出料气缸分离 false-进出料一体
        /// </summary>
        public bool TransferDualCylinder;

        /// <summary>
        /// 不丢废料
        /// </summary>
        public bool NotDropWaste;

        /// <summary>
        /// 皮带一直运行
        /// </summary>
        public bool BeltKeepRun;

        /// <summary>
        /// 皮带输送末端停止
        /// </summary>
        public bool BeltConveyorStop;

        /// <summary>
        /// 皮带输送距离
        /// </summary>
        public bool BeltConveyorStep;

        /// <summary>
        /// 皮带对接外部皮带
        /// </summary>
        public bool BeltToBelt;

        /// <summary>
        /// 对接外部治具
        /// </summary>
        public bool ExternalFixtures;

        /// <summary>
        /// 对接外部治具*2
        /// </summary>
        public bool ExternalFixtures2;

        /// <summary>
        /// 内部治具对接下游设备
        /// </summary>
        public bool InternalFixture;

        /// <summary>
        /// 内部治具对接下游设备*2
        /// </summary>
        public bool InternalFixture2;

        /// <summary>
        /// 进出料输板速度
        /// </summary>
        public float PcbSpeed;
        //慢行速度
        public float SlowSpeed;
        //减速时间
        public float DecTime;
        //慢行时间
        public float SlowTime;

        //基板宽度
        public float PCBWidth;
        //靠板距离
        public float LeanAgainstDst;
        //出板宽度
        public float OutPCBWidth;
        //夹爪轴夹紧位
        public float clampPosTranCJ;
        //夹爪轴松开位
        public float loosenPosTranCJ;


        public SpindlesType spindlesType = SpindlesType.Cutter;
        /// <summary>
        /// 是否双主轴
        /// </summary>
        public bool DoubleSpindles = false;

        /// <summary>
        /// 左提刀高度
        /// </summary>
        public int LeftUpCutter =20;
        /// <summary>
        /// 右提刀高度
        /// </summary>
        public int RightUpCutter = 20;

        /// <summary>
        /// 左切割速度
        /// </summary>
        public int LeftCutSpeed = 20;
        /// <summary>
        /// 右切割速度
        /// </summary>
        public int RightCutSpeed = 20;

        /// <summary>
        /// R轴安全位
        /// </summary>
        public float SafeR;
        /// <summary>
        /// R轴旋转时Z轴安全位
        /// </summary>
        public float RotateSafeZ;
        /// <summary>
        /// R轴旋转时X轴最小安全位
        /// </summary>
        public float RotateSafeXMin;
        /// <summary>
        /// R轴旋转时X轴最大安全位
        /// </summary>
        public float RotateSafeXMax;

        /// <summary>
        /// Z轴安全待机位
        /// </summary>
        public float SafeZ;
        /// <summary>
        /// Z2轴安全待机位
        /// </summary>
        public float SafeZ2;

        /// <summary>
        /// 平台吸附真空破时间
        /// </summary>
        public int PlatVacuumCloseTime;
        /// <summary>
        /// 真空组数
        /// </summary>
        public int VacuumGroupQty;
        /// <summary>
        /// 出料真空组数
        /// </summary>
        public int OutVacuumGroupQty;
        /// <summary>
        /// 入料顶板气缸
        /// </summary>
        public bool FeedCylinder;

        /// <summary>
        /// 回刀距离
        /// </summary>
        public float ReturnDst;

        /// <summary>
        /// 切割R轴0度补偿值
        /// </summary>
        public float CompensateR;

        /// <summary>
        /// CCD与锯片补偿角度
        /// </summary>
        public float CompensateCCD_R;


        /// <summary>
        /// 主轴控制器Com口编号
        /// </summary>
        public string SpindleCom;
        /// <summary>
        /// 主轴控制器IP地址
        /// </summary>
        public string SpindleIP;
        /// <summary>
        /// 主轴控制器串口连接
        /// </summary>
        public bool Spindle_Con_Com;
        /// <summary>
        /// 主轴控制器IP地址连接
        /// </summary>
        public bool Spindle_Con_IP;
        /// <summary>
        /// 主轴控制器控制卡连接
        /// </summary>
        public bool Spindle_Con_Card;
        /// <summary>
        /// 双铣刀主轴
        /// </summary>
        public bool DoubleSpindle;
        /// <summary>
        /// 主轴控制器Com口编号
        /// </summary>
        public string SpindleCom2;
        /// <summary>
        /// 主轴控制器IP地址
        /// </summary>
        public string SpindleIP2;



        /// <summary>
        /// 主轴控制器Com口编号
        /// </summary>
        public string SawCom;
        /// <summary>
        /// 主轴控制器IP地址
        /// </summary>
        public string SawIP;
        /// <summary>
        /// 主轴控制器串口连接
        /// </summary>
        public bool Saw_Con_Com;
        /// <summary>
        /// 主轴控制器IP地址连接
        /// </summary>
        public bool Saw_Con_IP;
        /// <summary>
        /// 主轴控制器控制卡连接
        /// </summary>
        public bool Saw_Con_Card;
        /// <summary>
        /// 双铣刀主轴
        /// </summary>
        public bool DoubleSaw;
        /// <summary>
        /// 主轴控制器Com口编号
        /// </summary>
        public string SawCom2;
        /// <summary>
        /// 主轴控制器IP地址
        /// </summary>
        public string SawIP2;

        /// <summary>
        /// 主轴转速
        /// </summary>
        public int SpindleSpeed;
        /// <summary>
        /// 主轴转速
        /// </summary>
        public int SpindleSpeed2;

        //是否启用主轴测试
        public bool bUseChiefTest;
        //主轴测试双主轴的另外一个轴
        public bool bUseChiefTest2;
        //主轴测试COM口
        public string ChiefTestCom;
        //主轴测试双主轴的另外一个轴COM2
        public string ChiefTestCom2;



        /// <summary>
        /// 锯片主轴转速
        /// </summary>
        public int SawSpeed;
        /// <summary>
        /// 锯片主轴转速
        /// </summary>
        public int SawSpeed2;

        /// <summary>
        /// 基板履历读码
        /// </summary>
        public bool SubstrateScan;

        /// <summary>
        /// 基恩士扫码
        /// </summary>
        public bool KeyenceScan;

        /// <summary>
        /// CCD扫码
        /// </summary>
        public bool CCDScan;

        /// <summary>
        /// 轨道履历读码
        /// </summary>
        public bool TrackScan;

        /// <summary>
        /// 移载条码机
        /// </summary>
        public bool TransferScan;

        /// <summary>
        /// 移载条码机(扫Tray)
        /// </summary>
        public bool TransferTrayScan;

        /// <summary>
        /// 读码超时
        /// </summary>
        public int TimeOutScan;

        /// <summary>
        /// 扫码枪Com口编号
        /// </summary>
        public string ScanCom;
        /// <summary>
        /// 扫码枪Com口编号
        /// </summary>
        public string ScanCom2;

        /// <summary>
        /// 风速测试  上集尘
        /// </summary>
        public string WindCom;

        /// <summary>
        /// 风速测试 上集尘
        /// </summary>
        public string WindCom2;
        /// <summary>
        /// 风速测试  上集尘启用
        /// </summary>
        public bool  bUseWind;

      

        /// <summary>
        /// 风速测试 上集尘启用
        /// </summary>
        public bool bUseWind2;

        /// <summary>
        /// 风速测试 上集尘风速规格
        /// </summary>
        public float WindSpecUp;

        /// <summary>
        /// 风速测试 下集尘风速规格
        /// </summary>
        public float WindSpecUp2;
        /// <summary>
        /// 风速测试 上集尘风速规格
        /// </summary>
        public float WindSpecDn;

        /// <summary>
        /// 风速测试 下集尘风速规格
        /// </summary>
        public float WindSpecDn2;



        /// <summary>
        /// 扫码枪IP地址
        /// </summary>
        public string ScanIP;
        /// <summary>
        /// 扫码枪IP地址
        /// </summary>
        public string ScanIP2;
        /// <summary>
        /// 扫码枪串口连接
        /// </summary>
        public bool Scan_Con_Com;
        /// <summary>
        /// 扫码枪IP地址连接
        /// </summary>
        public bool Scan_Con_IP;

        /// <summary>
        /// 激光传感器串口连接
        /// </summary>  
        public bool Laser_Con_Com;
        /// <summary>
        /// 激光传感器IP地址连接
        /// </summary>
        public bool Laser_Con_IP;
        /// <summary>
        /// 激光传感器Com口编号
        /// </summary>
        public string LaserCom;
        /// <summary>
        /// 激光传感器Com口编号
        /// </summary>
        public string LaserCom2;
        /// <summary>
        /// 扫码枪->坐标CCD中心点与条码偏差值-X轴
        /// </summary>
        public float ScanCCDOffsetX;
        /// <summary>
        /// 扫码枪->坐标CCD中心点与条码偏差值-Y轴
        /// </summary>
        public float ScanCCDOffsetY;

        /// <summary>
        /// 基板测高
        /// </summary>
        public bool AltimetryCheck;
        /// <summary>
        /// 测高->PCB镭射测高偏差值
        /// </summary>
        public float PcbLaserMeaHeightDevVal;
        /// <summary>
        /// 测高->压板镭射测高偏差值
        /// </summary>
        public float PlatLaserMeaHeightDevVal;

        /// <summary>
        /// 测高->产品有无偏差值
        /// </summary>
        public float PlatLasertDevVal;

        /// <summary>
        /// 测高->坐标CCD中心点与条码偏差值-X轴
        /// </summary>
        public float MeaHtCCDOffsetX;
        /// <summary>
        /// 测高->坐标CCD中心点与条码偏差值-Y轴
        /// </summary>
        public float MeaHtCCDOffsetY;

        /// <summary>
        /// 测高->坐标CCD中心点与条码偏差值-X轴
        /// </summary>
        public float MeaHtCCDOffsetX2;
        /// <summary>
        /// 测高->坐标CCD中心点与条码偏差值-Y轴
        /// </summary>
        public float MeaHtCCDOffsetY2;

        /// <summary>
        /// 镭射安装位置Z
        /// </summary>
        public bool LaserLocationZ;
        /// <summary>
        /// 镭射安装位置MZ
        /// </summary>
        public bool LaserLocationMZ;
        /// <summary>
        /// 镭射稳定时间
        /// </summary>
        public int LaserStabTime;

        /// <summary>
        /// 激光读取方式
        /// </summary>
        public LaserType LaserType;
        /// <summary>
        /// 镭射解析度值
        /// </summary>
        public float Resolution = 1;

        /// <summary>
        /// 双主轴右平台独立镭射解析度值(mm/AD)，为0时回退使用Resolution
        /// </summary>
        public float LaserResolution2 = 0f;

        /// <summary>
        /// 测高解析度是否已标定(左/共用)
        /// </summary>
        public bool LaserResolutionCalibrated = false;

        /// <summary>
        /// 测高解析度是否已标定(双主轴右平台独立激光)
        /// </summary>
        public bool LaserResolution2Calibrated = false;

        /// <summary>
        /// 左平台激光作业高度基准值(激光AD值)
        /// </summary>
        public float LeftLaserWorkHeightBaseAD = 0f;

        /// <summary>
        /// 右平台激光作业高度基准值(激光AD值)
        /// </summary>
        public float RightLaserWorkHeightBaseAD = 0f;

        /// <summary>
        /// 左平台测量激光基准值时的测量轴Z坐标(mm)
        /// </summary>
        public float LeftLaserWorkHeightBaseMeasureZ = 0f;

        /// <summary>
        /// 右平台测量激光基准值时的测量轴Z坐标(mm)
        /// </summary>
        public float RightLaserWorkHeightBaseMeasureZ = 0f;

        /// <summary>
        /// 左平台激光作业高度标定基准铣刀高度(Z轴坐标,mm)
        /// </summary>
        public float LeftLaserWorkHeightBaseCutterZ = 0f;

        /// <summary>
        /// 右平台激光作业高度标定基准铣刀高度(Z轴坐标,mm)
        /// </summary>
        public float RightLaserWorkHeightBaseCutterZ = 0f;

        /// <summary>
        /// 左平台激光高度基准值是否已标定
        /// </summary>
        public bool LeftLaserWorkHeightBaseLaserSet = false;

        /// <summary>
        /// 右平台激光高度基准值是否已标定
        /// </summary>
        public bool RightLaserWorkHeightBaseLaserSet = false;

        /// <summary>
        /// 左平台基准铣刀高度是否已标定
        /// </summary>
        public bool LeftLaserWorkHeightBaseCutterSet = false;

        /// <summary>
        /// 右平台基准铣刀高度是否已标定
        /// </summary>
        public bool RightLaserWorkHeightBaseCutterSet = false;

        /// <summary>
        /// 获取指定平台的激光测高解析度(mm/AD)
        /// </summary>
        public float GetLaserResolution(int platName)
        {
            if (spindlesType == SpindlesType.DoubleCutter && LaserLocationZ && platName == 2 && LaserResolution2 != 0f)
            {
                return LaserResolution2;
            }
            return Resolution;
        }

        /// <summary>
        /// 设置指定平台的激光测高解析度(mm/AD)
        /// </summary>
        public void SetLaserResolution(int platName, float resolution)
        {
            if (spindlesType == SpindlesType.DoubleCutter && LaserLocationZ && platName == 2)
            {
                LaserResolution2 = resolution;
                LaserResolution2Calibrated = true;
            }
            else
            {
                Resolution = resolution;
                LaserResolutionCalibrated = true;
            }
        }

        /// <summary>
        /// 检查指定平台的激光作业高度标准参数是否全部设定完成
        /// </summary>
        public bool IsLaserWorkHeightReady(int platName, out string missingItemKey)
        {
            missingItemKey = string.Empty;
            float res = GetLaserResolution(platName);
            if (float.IsNaN(res) || float.IsInfinity(res) || Math.Abs(res) < 1e-9f)
            {
                missingItemKey = Localization.Lang.T("测高解析度");
                return false;
            }

            bool isRight = (platName == 2);
            bool baseLaserSet = isRight ? RightLaserWorkHeightBaseLaserSet : LeftLaserWorkHeightBaseLaserSet;
            if (!baseLaserSet)
            {
                missingItemKey = Localization.Lang.T("当前平台测量高度基准值(激光)");
                return false;
            }

            bool baseCutterSet = isRight ? RightLaserWorkHeightBaseCutterSet : LeftLaserWorkHeightBaseCutterSet;
            if (!baseCutterSet)
            {
                missingItemKey = Localization.Lang.T("基准铣刀高度");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 根据当前激光测量值与标准标定参数直接计算作业高度(mm)
        /// </summary>
        /// <remarks>
        /// Z轴坐标系约定：Z=0位于顶部，向下移动Z增大(+)。
        /// 解析度定义：Resolution = deltaZ / (AD_after - AD_before)，其中deltaZ为Z轴向下移动量(mm)。
        /// 当待测PCB表面相对基准面更高Δh(&gt;0)时，表面更靠近激光头，等效于Z向下靠近Δh，
        /// 因此 (currentAD - baseAD) * Resolution = Δh + (currentMeasureZ - baseMeasureZ)，
        /// 故 Δh = (currentAD - baseAD) * Resolution - (currentMeasureZ - baseMeasureZ)，
        /// 作业高度 WorkingHeight = baseCutterZ - Δh。
        /// </remarks>
        public bool TryCalculateLaserWorkingHeight(
            int platName,
            float currentLaserAD,
            float currentMeasureZ,
            out float workingHeight,
            out float heightDiffMm,
            out string missingItemKey)
        {
            workingHeight = 0f;
            heightDiffMm = 0f;
            if (!IsLaserWorkHeightReady(platName, out missingItemKey))
            {
                return false;
            }

            bool isRight = (platName == 2);
            float resolution = GetLaserResolution(platName);
            float baseAD = isRight ? RightLaserWorkHeightBaseAD : LeftLaserWorkHeightBaseAD;
            float baseMeasureZ = isRight ? RightLaserWorkHeightBaseMeasureZ : LeftLaserWorkHeightBaseMeasureZ;
            float baseCutterZ = isRight ? RightLaserWorkHeightBaseCutterZ : LeftLaserWorkHeightBaseCutterZ;

            heightDiffMm = (currentLaserAD - baseAD) * resolution - (currentMeasureZ - baseMeasureZ);
            workingHeight = baseCutterZ - heightDiffMm;

            if (float.IsNaN(workingHeight) || float.IsInfinity(workingHeight))
            {
                missingItemKey = Localization.Lang.T("测高解析度");
                workingHeight = 0f;
                heightDiffMm = 0f;
                return false;
            }

            return true;
        }

        /// <summary>
        /// 锯片到R轴旋转中心的距离
        /// </summary>
        public float SawDistance = 0;
        /// <summary>
        /// 左右平台差异X
        /// </summary>
        public float PlatOffsetX = 0;
        /// <summary>
        /// 左右平台差异Y
        /// </summary>
        public float PlatOffsetY = 0;

        /// <summary>
        /// 左右档案一致性管控
        /// </summary>
        public bool LRConsistency = false;

        /// <summary>
        /// 手动校正mark
        /// </summary>
        public bool ManualCalMark = false;

        /// <summary>
        /// 使能离子风
        /// </summary>
        public bool EnableIonWind = false;

        /// <summary>
        /// 使能真空泵
        /// </summary>
        public bool EnableVacuumPump = false;

        /// <summary>
        /// 使能权限管控
        /// </summary>
        public bool EnablePermission = false;

        /// <summary>
        /// 权限超时时间
        /// </summary>
        public int PermissionTimeOut = 1;
        /// <summary>
        /// 主轴暂停后启动等待时间
        /// </summary>
        public int SpindleStartTimeOut = 1;

        /// <summary>
        /// 铝基板主轴
        /// </summary>
        public bool AluminumSpindle = false;

        /// <summary>
        /// mark点失败重试
        /// </summary>
        public bool MarkRetry = false;

        /// <summary>
        /// MARK点失败后人工调整后复测
        /// </summary>
        public bool MarkRetryManual = false;

        /// <summary>
        /// 集尘定时清理
        /// </summary>
        public bool DustRetry = false;

        /// <summary>
        /// 废料定时清理
        /// </summary>
        public bool WaseRetry = false;

        /// <summary>
        /// 集尘定时清理
        /// </summary>
        public int DustRetryTime = 40;

        /// <summary>
        /// 废料定时清理
        /// </summary>
        public int WaseRetryTime = 40;

        /// <summary>
        /// 测高失败重试
        /// </summary>
        public bool AltimetryRetry = false;

        /// <summary>
        /// 入料取料台板避让
        /// </summary>
        public bool PlatAvoid = false;

        /// <summary>
        /// 监控软件关闭状态
        /// </summary>
        public bool ShutdownNormal = false;


        /// <summary>
        /// 慢下刀距离
        /// </summary>
        public float SlowDownDistance;

        /// <summary>
        /// 锯片厚度
        /// </summary>
        public float SawThickness =1;

        /// <summary>
        /// 反向间隙X1
        /// </summary>
        public bool BacklashX1=false;
        /// <summary>
        /// 反向间隙X2
        /// </summary>
        public bool BacklashX2 = false;
        /// <summary>
        /// 反向间隙Y1
        /// </summary>
        public bool BacklashY1 = false;
        /// <summary>
        /// 反向间隙Y2
        /// </summary>
        public bool BacklashY2 = false;

        /// <summary>
        /// 反向间隙X1
        /// </summary>
        public float BacklashX1Unit ;
        /// <summary>
        /// 反向间隙X2
        /// </summary>
        public float BacklashX2Unit;
        /// <summary>
        /// 反向间隙Y1
        /// </summary>
        public float BacklashY1Unit;
        /// <summary>
        /// 反向间隙Y2
        /// </summary>
        public float BacklashY2Unit;

        /// <summary>
        /// 切割延伸
        /// </summary>
        public bool CuttingExtension = false;
        /// <summary>
        /// 切割延伸距离
        /// </summary>
        public float ExtensionLength ;

        /// <summary>
        /// 屏蔽安全光栅-系统最高权限
        /// </summary>
        public bool LightTestCloseSystem = false;

        /// <summary>
        /// 屏蔽安全门-系统最高权限
        /// </summary>
        public bool DoorTestCloseSystem = false;

        /// <summary>
        /// 隐藏安全门及安全光栅
        /// </summary>
        public bool EnableVisible = true;

        /// <summary>
        /// 是否启用作业高度激光自动测高功能（同时控制软体设定中的「激光作业高度设定」按钮）
        /// </summary>
        [OptionalField]
        public bool EnableLaserWorkHeight = false;

        /// <summary>
        /// 左边测量次数
        /// </summary>
        public string LMeasureCount;

        /// <summary>
        /// 左边精度
        /// </summary>
        public string LPrecision;


        /// <summary>
        /// CPK评估标准
        /// </summary>
        public string LCpkAssessmentCriteria;

        /// <summary>
        /// 左边取图次数
        /// </summary>
        public string LGrayImageCount;

        /// <summary>
        /// CCD稳定时间
        /// </summary>
        public string LCCD_Timer;


        /// <summary>
        /// 左边测量次数
        /// </summary>
        public string RMeasureCount;

        /// <summary>
        /// 左边精度
        /// </summary>
        public string RPrecision;


        /// <summary>
        /// CPK评估标准
        /// </summary>
        public string RCpkAssessmentCriteria;

        /// <summary>
        /// 左边取图次数
        /// </summary>
        public string RGrayImageCount;

        /// <summary>
        /// CCD稳定时间
        /// </summary>
        public string RCCD_Timer;


        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName;

        /// <summary>
        /// 特性
        /// </summary>
        public string Character;

        /// <summary>
        /// 部门名称
        /// </summary>
        public string IndustryTitle;

        /// <summary>
        /// 批准主管
        /// </summary>
        public string ApprovingAuthority;

        /// <summary>
        /// 测定人员
        /// </summary>
        public string MeasurementPersonnel;




        /// <summary>
        /// 选中左边
        /// </summary>
        public bool CPK_Left;

        /// <summary>
        /// 选中右边
        /// </summary>
        public bool CPK_Right;

        /// <summary>
        /// 选中CPK
        /// </summary>
        public bool CPK;

        /// <summary>
        /// 选中CMK
        /// </summary>
        public bool CMK;

        /// <summary>
        /// 选中入厂
        /// </summary>
        public bool EntryFactory;
        /// <summary>
        /// 选中普查
        /// </summary>
        public bool GeneralInvestigation;

        /// <summary>
        /// 选中维修
        /// </summary>
        public bool Maintain;

        /// <summary>
        /// 切割方向限制
        /// </summary>
        public bool CuttingDirection;

        /// <summary>
        /// 左到右
        /// </summary>
        public bool LeftToRight;

        /// <summary>
        /// 右到左
        /// </summary>
        public bool RightToLeft;

        /// <summary>
        /// 下到上
        /// </summary>
        public bool BottomToTop;

        /// <summary>
        /// 上到下
        /// </summary>
        public bool TopToBottom;

        /// <summary>
        /// 吸尘方式
        /// </summary>
        public DustType DustModel = DustType.UP;
        /// <summary>
        /// 集尘结构
        /// </summary>
        public DustStructureType DustStructure = DustStructureType.UP;
        /// <summary>
        /// 扫码枪类型
        /// </summary>
        public ScannerType ScanCodeType;

        /// <summary>
        /// 主轴型号
        /// </summary>
        public SpindleModel SpindleModel;

        /// <summary>
        /// 主轴控制器型号
        /// </summary>
        public SpindleController  SpindleController;

        /// <summary>
        /// 主轴型号
        /// </summary>
        public SpindleModel SawModel;
        /// <summary>
        /// 锯片主轴控制器型号
        /// </summary>
        public SpindleController SawController;

        /// <summary>
        /// 授权到期提醒天数
        /// </summary>
        public int DueDate;

        /// <summary>
        /// 主轴待机停转时间
        /// </summary>
        public int SpindleStandbyTime;

        /// <summary>
        /// 主轴使用时间
        /// </summary>
        public int SpindleElapsedTime;

        /// <summary>
        /// 主轴使用时间
        /// </summary>
        public int SpindleElapsedTime2;

        /// <summary>
        /// 主轴使用提醒保养时间
        /// </summary>
        public int SpindleMaintenanceTime;

        /// <summary>
        /// 主轴使用提醒保养时间
        /// </summary>
        public int SpindleMaintenanceTime2;

        /// <summary>
        /// 集尘机待机停止时间(m)
        /// </summary>
        public int DustStandbyDelay;

        /// <summary>
        /// mark抓取延时
        /// </summary>
        public int MarkDelay;

        /// <summary>
        /// 相机视野宽度大小
        /// </summary>
        public int CameraViewWidth;
        /// <summary>
        /// 相机视野高度大小
        /// </summary>
        public int CameraViewHeight;
        /// <summary>
        /// 相机视野左右翻转
        /// </summary>
        public bool CameraReverseX;
        /// <summary>
        /// 相机视野上下翻转
        /// </summary>
        public bool CameraReverseY;

        /// <summary>
        /// Debug Log
        /// </summary>
        public bool DebugLog;

        /// <summary>
        /// 扫码开档
        /// </summary>
        public bool ScanOpenFile;

        /// <summary>
        /// 设备序列号
        /// </summary>
        public string MachineCode;

        /// <summary>
        /// 铣刀主轴转速比
        /// </summary>
        public float SpeedRatio;
        /// <summary>
        /// 锯片主轴转速比
        /// </summary>
        public float SawSpeedRatio;
        /// <summary>
        /// 屏蔽左平台
        /// </summary>
        public bool EnableLeftPlatform;
        /// <summary>
        /// 屏蔽右平台
        /// </summary>
        public bool EnableRightPlatform;
        /// <summary>
        /// 是否启用废料笔数
        /// </summary>
        public bool EnabledWasteNum = false;
        /// <summary>
        /// 在线运行安全位
        /// </summary>
        public float OnLineSafePosY1;
        /// <summary>
        /// 在线运行安全位
        /// </summary>
        public float OnLineSafePosY2;
        /// <summary>
        /// 机械手模式
        /// </summary>
        public bool ExtramanpModel;

        /// <summary>
        /// 入料不使用废料真空
        /// </summary>
        public bool InMatNotUsedWasteVac;

        /// <summary>
        /// 切割检测
        /// </summary>
        public bool CutCheck;
        /// <summary>
        /// 切割正向误差
        /// </summary>
        public float CutUpperLimit;
        /// <summary>
        /// 切割负向误差
        /// </summary>
        public float CutLowerLimit;
        /// <summary>
        /// 切割角度误差
        /// </summary>
        public float CutAngleLimit;

        /// <summary>
        /// 入料真空组数
        /// </summary>
        public int InVacuumNum;
        /// <summary>
        /// 废料真空
        /// </summary>
        public int WasteNum;
        /// <summary>
        /// 出料真空组数
        /// </summary>
        public int OutVacuumNum;

        /// <summary>
        /// CPK左取图次数
        /// </summary>
        public string LGrabImageCount;
        /// <summary>
        /// CPK右取图次数
        /// </summary>
        public string RGrabImageCount;

        /// <summary>
        /// 是否使用环形光源(左平台)
        /// </summary>
        public bool EnableRingLightLeft;
        /// <summary>
        /// 是否使用同轴光源(左平台)
        /// </summary>
        public bool EnableCoaxialLightLeft;
        /// <summary>
        /// 是否使用环形光源(右平台)
        /// </summary>
        public bool EnableRingLightRight;
        /// <summary>
        /// 是否使用同轴光源(右平台)
        /// </summary>
        public bool EnableCoaxialLightRight;
        /// <summary>
        /// 是否使用治具上下定位气缸
        /// </summary
        public bool EnableFixUpDnCylinder;
        //20260707
        /// <summary>
        /// 是否忽略MARK校正
        /// </summary>
        public bool IgnoreMark = false;
        /// <summary>
        /// 设备流向
        /// </summary>
        public FlowType DeviceFlowType = FlowType.Left_To_Right;
        /// <summary>
        /// 回流轨道流向
        /// </summary>
        public FlowType RefluxFlowType = FlowType.Left_To_Right;
        public bool bSawSpinCloseMainAxis = false;
        /// <summary>
        /// 铣刀长度
        /// </summary>
        public float? MillCutLength = 20;

        /// <summary>
        /// 运动控制类型
        /// </summary>
        public DeviceMotionType motionType { get; set; }
        /// <summary>
        /// 是否在初始界面显示自定义公司名称
        /// </summary>
        public bool InitialWindown { get; set; } = false;

        /// <summary>
        /// 是否在初始界面显示自定义机型
        /// </summary>
        public bool InitialWindownSet { get; set; } = false;

        /// <summary>
        /// 自定义机型名称
        /// </summary>
        public string ModelName { get; set; } = "ZM336AT";

        /// <summary>
        /// 选择NG-盒
        /// </summary>
        public bool NG_BOX_Enable;

		/// <summary>
        /// 4041主轴丢刀参数
        /// </summary>
        public SpindleLoss Loss = new SpindleLoss();

		/// <summary>
        /// 保存原始切割数据
        /// </summary>
        public bool bSaveOrgData = false;
		/// <summary>
        /// MES数据采集间隔时间(s)，为0时默认关闭
        /// </summary>
        public int mesDataCollectionInterval;
	}
}
