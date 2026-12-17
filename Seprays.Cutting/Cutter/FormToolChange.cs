using Seprays.Model;
using Seprays.Motion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Seprays.Cutting.Cutter
{
    public partial class FormToolChange : Form
    {
        private IZMSeries _motion;
        private SystemIO _systemIO;
        private int _spIndex;
        public FormToolChange(IZMSeries motion, SystemIO systemIO, int spIndex = 1)
        {
            InitializeComponent();
            _motion = motion;
            _systemIO = systemIO;
            _spIndex = spIndex;
        }

        private int GetClampOutputIndex()
        {
            return _spIndex == 2 ? _systemIO.Output.SpindleClamp2.index : _systemIO.Output.SpindleClamp.index;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            int err = 0;
            // 确认后夹紧当前主轴筒夹（0=夹紧，1=松开），避免误打开其他主轴筒夹
            _motion.SetOutput(GetClampOutputIndex(), 0, ref err);
            this.Close();
        }

        int ChiefClamp = 0;
        private void btnOpen_Click(object sender, EventArgs e)
        {
            int err = 0;
            int clampIdx = GetClampOutputIndex();
            if (ChiefClamp == 0)
            {
                _motion.SetOutput(clampIdx, 1, ref err);
                ChiefClamp = 1;
            }
            else
            {
                _motion.SetOutput(clampIdx, 0, ref err);
                ChiefClamp = 0;
            }
        }
    }
}
