using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
namespace Seprays.EdgeFound
{
    public class EdgeSearchForOffset
    {
      
            public bool OpenSetupDialog(Bitmap image, ref EdgeSearchPar edgeSearchForOffsetPar)
            {
                if (image == null) return false;

                try
                {


                    using (var form = new DPL_Frm())
                    {
                    form.UpdateUI();
                    form.TestPar = edgeSearchForOffsetPar.Clone();
                    form.SetImage(image);
                       

                        var dr = form.ShowDialog();

                        if (dr == DialogResult.OK)
                        {
                            edgeSearchForOffsetPar = form.TestPar.Clone();
                            return true;
                        }

                        return true;
                    }
                }
                finally
                {
                    image.Dispose();
                }
            }

            public EdgeSearchResult RunInspection(Bitmap image, ref EdgeSearchPar par)
            {
                if (image == null)
                {
                    return new EdgeSearchResult
                    {
                        Success = false,
                        ErrMessage = "Input Image is null."
                    };
                }

                if (par == null)
                {
                    image.Dispose();

                    return new EdgeSearchResult
                    {
                        Success = false,
                        ErrMessage = " Parameter is null."
                    };
                }

                try
                {
                    var processor = new EdgeSearchProcess();


                EdgeSearchResult result = processor.Process((Bitmap)image.Clone(), ref par);
                
                    return result;
                }
                catch (Exception ex)
                {
                    image?.Dispose();
                    return new EdgeSearchResult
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


        public EdgeSearchResult RunInspection(HObject image, ref EdgeSearchPar par)
        {
            if (image == null)
            {
                return new EdgeSearchResult
                {
                    Success = false,
                    ErrMessage = "Input Image is null."
                };
            }

           
            Bitmap bmp=null;
            SFE_Algorithm.Hobject2Bitmap(image, out bmp);

            if (par == null ||bmp==null)
            {
              
                return new EdgeSearchResult
                {
                    Success = false,
                    ErrMessage = " Parameter is null."
                };
            }

            try
            {
                var processor = new EdgeSearchProcess();


                EdgeSearchResult result = processor.Process((Bitmap)bmp.Clone(), ref par);

                return result;
            }
            catch (Exception ex)
            {
                bmp?.Dispose();
                return new EdgeSearchResult
                {
                    Success = false,
                    ErrMessage = "Algorithm Exception: " + ex.Message
                };
            }
            finally
            {

                // ✅ 最小改动：统一回收（控制权归 SDK）
                bmp?.Dispose();
            }
        }






    }

  
}
