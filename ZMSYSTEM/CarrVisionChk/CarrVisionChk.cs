using Seprays.Model.Localization;
using EdgeAlignInspect;
using Seprays.Apparatus.Enum;
using Seprays.Apparatus.Model;
using Seprays.Core;
using Seprays.Cutting;
using Seprays.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;



namespace ZMSYSTEM.UI
{
    /// <summary>
    /// 移栽切割检测类
    /// </summary>
    public class CarrVisionChk
    {

        private const string ThisFile = "CarrVisionChk";


        private static readonly object _staticLock = new object();



        /// <summary>
        /// 获取指定的切割检测位
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public static bool GetCurrSelectedChkSPoint(int index, ref MotionPointXYZR point, ref int err)
        {
            err = 0;
            point = new MotionPointXYZR();
            if (point == null)
            {
                //ShowTip("扫码点为NULL!");
                err = (int)SystemErr.ERR_Scan_PointNull_FAIL;
                return false;
            }

            point.X = global.leftParameter.CarrVisionChkPosList[index].X;
            point.Y = global.leftParameter.CarrVisionChkPosList[index].Y;
            point.Z = global.leftParameter.CarrVisionChkPosList[index].Z;
            point.R = global.leftParameter.CarrVisionChkPosList[index].R;

            if (point == null)
            {
                //ShowTip("扫码点为NULL!");
                err = (int)SystemErr.ERR_Scan_PointNull_FAIL;
                return false;
            }


            return true;
        }

        /// <summary>
        /// 获取当前检测点位
        /// </summary>
        /// <returns></returns>
        public static bool GetCurrChkPointInfo(ref CarrVisionChkPar par)
        {
            float posX = 0, posY = 0, posZ = 0, posR = 0;

            if (!Common.Common.GetAxisCurrentPos(global.palletize.AxisX, ref posX)) return false;
            if (!Common.Common.GetAxisCurrentPos(global.palletize.AxisY, ref posY)) return false;
            if (!Common.Common.GetAxisCurrentPos(global.palletize.AxisZ, ref posZ)) return false;
            if (!Common.Common.GetAxisCurrentPos(global.palletize.AxisR, ref posR)) return false;
            par.X = Math.Round(posX,3); par.Y = Math.Round(posY, 3); par.Z = Math.Round(posZ, 3); par.R = Math.Round(posR, 3);

            return true;



        }

        /// <summary>
        /// 移动到目标检测位
        /// </summary>
        /// <param name="platName"></param>
        /// <param name="index"></param>
        /// <param name="laser">是否是扫码枪</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool MoveToTarget(bool bIsFirst, int index, ref int err)
        {
            err = 0;
            bool ret = true;
            MotionPointXYZR pt = new MotionPointXYZR();

            ret = GetCurrSelectedChkSPoint(index, ref pt, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            //先上升Z轴
            if (bIsFirst)
            {
                ret = MoveToCarrCameraFocalDistance(true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            }

            int[] axis = { global.palletize.AxisX, global.palletize.AxisY };
            float[] posList = { (float)pt.X, (float)pt.Y };


            ret = global.motion.InterpolationMove(axis.Length, axis, posList, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            //R 轴同步也旋转，如果R轴需要旋转的话
            ret = global.motion.Move(global.palletize.AxisR, (float)pt.R, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            ret = global.motion.WaitAxis(axis, posList, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = global.motion.WaitAxis(global.palletize.AxisR, (float)pt.R, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }


            // 下Z轴
            ret = global.motion.Move(global.palletize.AxisZ, (float)pt.Z, true, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            ret = global.motion.WaitAxis(global.palletize.AxisZ, (float)pt.Z, 0.1f, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }

            return ret;
        }

        public static bool MoveToCarrCameraFocalDistance(bool status, ref int err)
        {


            float pos = 0;
            err = 0;
            bool ret = true;
            int nAxis = global.palletize.AxisZ;

            if (!status)
            {

                pos = 0;
            }
            else
            {
                pos = global.leftParameter.MobileCameraFocalDistance;

            }


            bool runstate = false;
            ret = global.motion.IsStop(nAxis, ref runstate, ref err);
            if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
            if (runstate)
            {
                ret = global.motion.Move(nAxis, pos, true, ref err);
                if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                ret = global.motion.WaitAxis(nAxis, pos, 0.1f, ref err);
                if (!ret)
                {
                    ret = global.motion.Move(nAxis, pos, true, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                    ret = global.motion.WaitAxis(nAxis, pos, 0.1f, ref err);
                    if (!ret) { MyLog.ErrLog(" ERR:" + err); return false; }
                }
            }


            return ret;
        }


        /// <summary>
        /// 移栽切割检查
        /// </summary>
        /// <param name="platName"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static bool VisionCheckTask(int platname,int index, ref int err)
        {
            string path = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Image\\NG");


            try
            {
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);

                }


                //bool ret = true;
                // string isopen = Seprays.MES.Tools.Utils.getIniFile("BaseSetting_AllMes", "IsOpen");

                string barCode = string.Empty;



                if (null == global.leftParameter.CarrVisionChkPosList)
                {
                    err = (int)SystemErr.Err_Palletize_VisionChk_Failed;
                    return false;
                }
                //chkList = global.leftParameter.CarrVisionChkPosList;

                Common.Common.EnvironmentLights(Common.Common.CARR_NAME, true);

                Thread.Sleep(60);

                int repet = 0;
                EdgeInspectJob job = new EdgeInspectJob();
                CarrVisionChk.GetCheckParset(index, out job);
                EdgeInspectionToleranceOptions options = new EdgeInspectionToleranceOptions();

                options.PixelResolutionX = global.systemParameter.ResolutionX;
                options.PixelResolutionY = global.systemParameter.ResolutionY;
                options.BurrToleranceMm = global.systemParameter.CutUpperLimit;
                options.DentToleranceMm = global.systemParameter.CutLowerLimit;
                options.OverEdgeToleranceMm = global.systemParameter.CutUpperLimit;
                options.CopperLeakToleranceMm = global.systemParameter.CutLowerLimit;

            START:
                Bitmap bitmap = null;
                global.cameraThree.GrabOneImage(out bitmap);
                if (bitmap == null)
                {
                    Thread.Sleep(10);
                    if (repet < 5)
                    {
                        repet++;
                        goto START;
                    }
                }
                //      EdgeInspectResult result = global.VisionCut.RunInspection((Bitmap)bitmap.Clone(), job, options, true);
                //     //result.ResultImage.Save("D:/ResultImage/"+index.ToString() + ".bmp");
                //      global.leftParameter.CarrVisionChkPosList[index].PlatNo = platname;
                ////      string msg = Common.Common.BuildInspectDebugMessage(result);
                //      if (!result.Success)
                //      {
                //          string strFileName = path+"\\"+ DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "_" + index.ToString();//年月日小时分钟秒

                //          result.ResultImage.Save(strFileName, System.Drawing.Imaging.ImageFormat.Bmp);
                //          global.leftParameter.CarrVisionChkPosList[index].bResult = false;
                //          Common.Common.WriteMessage(true, ThisFile, "VisionCutCheck", 0, Lang.F("保存NG图片:{0}", strFileName));


                //      }
                //      else
                //      {
                //          global.leftParameter.CarrVisionChkPosList[index].bResult = true;

                //      }
                //      //Common.Common.WriteMessage(result.Success, ThisFile, "VisionCutCheck", (int)SystemErr.Err_None, msg);

                //      bitmap.Dispose();
                //job = null;
                //options = null;
                EdgeInspectResult result = null;
                try
                {
                    using (Bitmap inspectBmp = (Bitmap)bitmap.Clone())
                    {
                        result = global.VisionCut.RunInspection(inspectBmp, job, options, true);
                    }
                    global.leftParameter.CarrVisionChkPosList[index].PlatNo = platname;
                    if (!result.Success)
                    {
                        // 修复 Windows 文件名不能包含冒号 ':' 导致每次 NG 必抛异常且跳过 Dispose
                        string strFileName = path + "\\" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + "_" + index.ToString() + ".bmp";
                        result.ResultImage?.Save(strFileName, System.Drawing.Imaging.ImageFormat.Bmp);
                        global.leftParameter.CarrVisionChkPosList[index].bResult = false;
                        Common.Common.WriteMessage(true, ThisFile, "VisionCutCheck", 0, Lang.F("保存NG图片:{0}", strFileName));
                    }
                    else
                    {
                        global.leftParameter.CarrVisionChkPosList[index].bResult = true;
                    }
                }
                finally
                {
                    result?.ResultImage?.Dispose();
                    bitmap?.Dispose();
                }
           
                Common.Common.EnvironmentLights(Common.Common.CARR_NAME, false);
                return true;
            }
            catch (Exception ex)
            {
                err = (int)SystemErr.Err_Palletize_VisionChk_Failed;
                Common.Common.EnvironmentLights(Common.Common.CARR_NAME, false);
                global.leftParameter.CarrVisionChkPosList[index].bResult = false;
          
                Common.Common.WriteMessage(false, ThisFile, "VisionCutCheck", (int)SystemErr.Err_Palletize_VisionChk_Failed, ex.ToString());
                return false;
            }

      

                  
               
         
        }

      public static void  GetCheckParset(int index,out EdgeInspectJob job )
        {
            if(index<0||index> global.leftParameter.CarrVisionChkPosList.Count|| global.leftParameter.CarrVisionChkPosList.Count==0)
            {
                job = null;
            }
            else
            job = global.leftParameter.CarrVisionChkPosList[index].job;
            return;
        }

       
      
    }
}
