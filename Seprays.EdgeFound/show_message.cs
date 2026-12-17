using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Seprays.EdgeFound
{
    public partial class SFE_Algorithm
    {
        // Chapter: Graphics / Text
        // Short Description: This procedure writes a text message. 
        public static void show_message(Control windowControl, string showString, Color  color)

        {
            // TextBox box = windowControl as TextBox;
            windowControl.ForeColor = color;
            windowControl.Font=new Font("Microsoft YaHei", 14, FontStyle.Regular, GraphicsUnit.Pixel);
            windowControl.Text = showString;



        }
    
          

   
    }
}
