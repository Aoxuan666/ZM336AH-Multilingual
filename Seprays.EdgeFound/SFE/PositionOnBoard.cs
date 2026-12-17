using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Seprays.EdgeFound
{
    public class PositionOnBoard
    {
        public PositionOnBoardResult OpenSetupDialog(Bitmap image, ref PositionOnBoardPar positionOnBoardPar)
        {
          
            if (image == null) return new PositionOnBoardResult();

            PositionOnBoardResult rst = new PositionOnBoardResult();
         
            try
            {
              

                using (var form = new SFE_Frm())
                {
                 
                    form.UpdateUI();
                    form.SetImage(image);
                    form.RoiPar = positionOnBoardPar.Clone();

                    var dr = form.ShowDialog();

                    if (dr == DialogResult.OK)
                    {
                        positionOnBoardPar = form.RoiPar.Clone();
                        rst = form.RunResult;
                        return rst;
                    }
                    else
                        return new PositionOnBoardResult();

                  
                }
            }
            finally
            {
                image.Dispose();

            }
        }

        public PositionOnBoardResult RunInspection(Bitmap image, PositionOnBoardPar par)
        {
            if (image == null)
            {
                return new PositionOnBoardResult
                {
                    Success = false,
                    ErrMessage = "Input Image is null."
                };
            }

            if (par == null)
            {
                image.Dispose();

                return new PositionOnBoardResult
                {
                    Success = false,
                    ErrMessage = " Parameter is null."
                };
            }

            try
            {
                var processor = new PositionOnBoardProcess();

                using (Bitmap cloned = (Bitmap)image.Clone())
                   {
                    image?.Dispose();
                     return processor.Process(cloned, par, false);
                 }
                //PositionOnBoardResult result = processor.Process((Bitmap)image.Clone(), par,  false);
                //image?.Dispose();
                //return result;
            }
            catch (Exception ex)
            {
                image?.Dispose();
                return new PositionOnBoardResult
                {
                    Success = false,
                    ErrMessage = "Algorithm Exception: " + ex.Message
                };
            }
            finally
            {
                // ✅ 最小改动：统一回收（控制权归 SDK）
                //image?.Dispose();
            }
        }
    }
}
