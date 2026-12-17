
namespace Seprays.EdgeFound
{
    partial class SFE_Frm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SFE_Frm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSaveSfeLinePar = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnEditLine1 = new System.Windows.Forms.Button();
            this.btnEditLine2 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnBoardTest = new System.Windows.Forms.Button();
            this.btnSfeLine1 = new System.Windows.Forms.Button();
            this.btnSfeLine2 = new System.Windows.Forms.Button();
            this.lblRuleWidth = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rbntSelectAll = new System.Windows.Forms.RadioButton();
            this.rbntSelectLast = new System.Windows.Forms.RadioButton();
            this.rbntSelectFirst = new System.Windows.Forms.RadioButton();
            this.nudThreshold = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.takBarRuleWidth = new System.Windows.Forms.TrackBar();
            this.label9 = new System.Windows.Forms.Label();
            this.lblRulenums = new System.Windows.Forms.Label();
            this.takBarRulenums = new System.Windows.Forms.TrackBar();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDrawL = new System.Windows.Forms.Button();
            this.smartWindowsCtrl1 = new SmartWindowsCtrls.SmartWindowsCtrl();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.takBarRuleWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.takBarRulenums)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(6);
            this.splitContainer1.MinimumSize = new System.Drawing.Size(100, 50);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btnClose);
            this.splitContainer1.Panel1.Controls.Add(this.btnSaveSfeLinePar);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox3);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel1.Controls.Add(this.lblRuleWidth);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox4);
            this.splitContainer1.Panel1.Controls.Add(this.nudThreshold);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.takBarRuleWidth);
            this.splitContainer1.Panel1.Controls.Add(this.label9);
            this.splitContainer1.Panel1.Controls.Add(this.lblRulenums);
            this.splitContainer1.Panel1.Controls.Add(this.takBarRulenums);
            this.splitContainer1.Panel1.Controls.Add(this.label7);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            this.splitContainer1.Panel1.Margin = new System.Windows.Forms.Padding(3);
            this.splitContainer1.Panel1MinSize = 80;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.smartWindowsCtrl1);
            this.splitContainer1.Panel2MinSize = 100;
            this.splitContainer1.Size = new System.Drawing.Size(875, 457);
            this.splitContainer1.SplitterDistance = 208;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(13, 425);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(68, 23);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "退出";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSaveSfeLinePar
            // 
            this.btnSaveSfeLinePar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSaveSfeLinePar.Location = new System.Drawing.Point(105, 427);
            this.btnSaveSfeLinePar.Name = "btnSaveSfeLinePar";
            this.btnSaveSfeLinePar.Size = new System.Drawing.Size(84, 21);
            this.btnSaveSfeLinePar.TabIndex = 1;
            this.btnSaveSfeLinePar.Text = "保存并退出";
            this.btnSaveSfeLinePar.UseVisualStyleBackColor = true;
            this.btnSaveSfeLinePar.Click += new System.EventHandler(this.btnSaveSfeLinePar_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnEditLine1);
            this.groupBox3.Controls.Add(this.btnEditLine2);
            this.groupBox3.Location = new System.Drawing.Point(6, 374);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(183, 45);
            this.groupBox3.TabIndex = 73;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "板边编辑";
            // 
            // btnEditLine1
            // 
            this.btnEditLine1.Location = new System.Drawing.Point(7, 20);
            this.btnEditLine1.Name = "btnEditLine1";
            this.btnEditLine1.Size = new System.Drawing.Size(68, 23);
            this.btnEditLine1.TabIndex = 1;
            this.btnEditLine1.Text = "板边1";
            this.btnEditLine1.UseVisualStyleBackColor = true;
            this.btnEditLine1.Click += new System.EventHandler(this.btnEditLine1_Click);
            // 
            // btnEditLine2
            // 
            this.btnEditLine2.Location = new System.Drawing.Point(99, 16);
            this.btnEditLine2.Name = "btnEditLine2";
            this.btnEditLine2.Size = new System.Drawing.Size(62, 23);
            this.btnEditLine2.TabIndex = 2;
            this.btnEditLine2.Text = "板边2";
            this.btnEditLine2.UseVisualStyleBackColor = true;
            this.btnEditLine2.Click += new System.EventHandler(this.btnEditLine2_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnBoardTest);
            this.groupBox2.Controls.Add(this.btnSfeLine1);
            this.groupBox2.Controls.Add(this.btnSfeLine2);
            this.groupBox2.Location = new System.Drawing.Point(6, 290);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(197, 81);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "板边定位";
            // 
            // btnBoardTest
            // 
            this.btnBoardTest.Location = new System.Drawing.Point(7, 49);
            this.btnBoardTest.Name = "btnBoardTest";
            this.btnBoardTest.Size = new System.Drawing.Size(61, 23);
            this.btnBoardTest.TabIndex = 4;
            this.btnBoardTest.Text = "测试";
            this.btnBoardTest.UseVisualStyleBackColor = true;
            this.btnBoardTest.Click += new System.EventHandler(this.btnBoardTest_Click);
            // 
            // btnSfeLine1
            // 
            this.btnSfeLine1.Location = new System.Drawing.Point(3, 20);
            this.btnSfeLine1.Name = "btnSfeLine1";
            this.btnSfeLine1.Size = new System.Drawing.Size(90, 23);
            this.btnSfeLine1.TabIndex = 1;
            this.btnSfeLine1.Text = "设为边1";
            this.btnSfeLine1.UseVisualStyleBackColor = true;
            this.btnSfeLine1.Click += new System.EventHandler(this.btnSfeLine1_Click);
            // 
            // btnSfeLine2
            // 
            this.btnSfeLine2.Location = new System.Drawing.Point(99, 20);
            this.btnSfeLine2.Name = "btnSfeLine2";
            this.btnSfeLine2.Size = new System.Drawing.Size(90, 23);
            this.btnSfeLine2.TabIndex = 2;
            this.btnSfeLine2.Text = "设为边2";
            this.btnSfeLine2.UseVisualStyleBackColor = true;
            this.btnSfeLine2.Click += new System.EventHandler(this.btnSfeLine2_Click);
            // 
            // lblRuleWidth
            // 
            this.lblRuleWidth.AutoSize = true;
            this.lblRuleWidth.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRuleWidth.Location = new System.Drawing.Point(102, 84);
            this.lblRuleWidth.Name = "lblRuleWidth";
            this.lblRuleWidth.Size = new System.Drawing.Size(15, 17);
            this.lblRuleWidth.TabIndex = 72;
            this.lblRuleWidth.Text = "0";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.rbntSelectAll);
            this.groupBox4.Controls.Add(this.rbntSelectLast);
            this.groupBox4.Controls.Add(this.rbntSelectFirst);
            this.groupBox4.Location = new System.Drawing.Point(9, 199);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(132, 85);
            this.groupBox4.TabIndex = 71;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "边选择";
            // 
            // rbntSelectAll
            // 
            this.rbntSelectAll.AutoSize = true;
            this.rbntSelectAll.Checked = true;
            this.rbntSelectAll.Location = new System.Drawing.Point(12, 64);
            this.rbntSelectAll.Name = "rbntSelectAll";
            this.rbntSelectAll.Size = new System.Drawing.Size(47, 16);
            this.rbntSelectAll.TabIndex = 23;
            this.rbntSelectAll.TabStop = true;
            this.rbntSelectAll.Text = "所有";
            this.rbntSelectAll.UseVisualStyleBackColor = true;
            this.rbntSelectAll.CheckedChanged += new System.EventHandler(this.rbntSelectAll_CheckedChanged);
            // 
            // rbntSelectLast
            // 
            this.rbntSelectLast.AutoSize = true;
            this.rbntSelectLast.Location = new System.Drawing.Point(12, 42);
            this.rbntSelectLast.Name = "rbntSelectLast";
            this.rbntSelectLast.Size = new System.Drawing.Size(65, 16);
            this.rbntSelectLast.TabIndex = 22;
            this.rbntSelectLast.Text = "最后1条";
            this.rbntSelectLast.UseVisualStyleBackColor = true;
            this.rbntSelectLast.CheckedChanged += new System.EventHandler(this.rbntSelectLast_CheckedChanged);
            // 
            // rbntSelectFirst
            // 
            this.rbntSelectFirst.AutoSize = true;
            this.rbntSelectFirst.Location = new System.Drawing.Point(12, 20);
            this.rbntSelectFirst.Name = "rbntSelectFirst";
            this.rbntSelectFirst.Size = new System.Drawing.Size(53, 16);
            this.rbntSelectFirst.TabIndex = 21;
            this.rbntSelectFirst.Text = "第1条";
            this.rbntSelectFirst.UseVisualStyleBackColor = true;
            this.rbntSelectFirst.CheckedChanged += new System.EventHandler(this.rbntSelectFirst_CheckedChanged);
            // 
            // nudThreshold
            // 
            this.nudThreshold.Location = new System.Drawing.Point(49, 163);
            this.nudThreshold.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudThreshold.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudThreshold.Name = "nudThreshold";
            this.nudThreshold.Size = new System.Drawing.Size(92, 21);
            this.nudThreshold.TabIndex = 68;
            this.nudThreshold.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudThreshold.ValueChanged += new System.EventHandler(this.nudThreshold_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 67;
            this.label3.Text = "阈值：";
            // 
            // takBarRuleWidth
            // 
            this.takBarRuleWidth.BackColor = System.Drawing.SystemColors.ControlLight;
            this.takBarRuleWidth.Location = new System.Drawing.Point(6, 104);
            this.takBarRuleWidth.Maximum = 100;
            this.takBarRuleWidth.Minimum = 5;
            this.takBarRuleWidth.Name = "takBarRuleWidth";
            this.takBarRuleWidth.Size = new System.Drawing.Size(135, 45);
            this.takBarRuleWidth.TabIndex = 66;
            this.takBarRuleWidth.TickStyle = System.Windows.Forms.TickStyle.None;
            this.takBarRuleWidth.Value = 20;
            this.takBarRuleWidth.Scroll += new System.EventHandler(this.takBarRuleWidth_Scroll);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(6, 84);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 17);
            this.label9.TabIndex = 65;
            this.label9.Text = "卡尺宽度：    ";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // lblRulenums
            // 
            this.lblRulenums.AutoSize = true;
            this.lblRulenums.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblRulenums.Location = new System.Drawing.Point(102, 8);
            this.lblRulenums.Name = "lblRulenums";
            this.lblRulenums.Size = new System.Drawing.Size(15, 17);
            this.lblRulenums.TabIndex = 62;
            this.lblRulenums.Text = "0";
            // 
            // takBarRulenums
            // 
            this.takBarRulenums.BackColor = System.Drawing.SystemColors.ControlLight;
            this.takBarRulenums.Location = new System.Drawing.Point(3, 26);
            this.takBarRulenums.Margin = new System.Windows.Forms.Padding(1);
            this.takBarRulenums.Maximum = 200;
            this.takBarRulenums.Minimum = 6;
            this.takBarRulenums.Name = "takBarRulenums";
            this.takBarRulenums.Size = new System.Drawing.Size(140, 45);
            this.takBarRulenums.TabIndex = 41;
            this.takBarRulenums.TickStyle = System.Windows.Forms.TickStyle.None;
            this.takBarRulenums.Value = 20;
            this.takBarRulenums.Scroll += new System.EventHandler(this.takBarRulenums_Scroll);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(3, 8);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 17);
            this.label7.TabIndex = 38;
            this.label7.Text = "卡尺数量：     ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnLoadImage);
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnDrawL);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 5.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(147, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(56, 281);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "工具箱";
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLoadImage.BackgroundImage")));
            this.btnLoadImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLoadImage.Location = new System.Drawing.Point(10, 18);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(32, 32);
            this.btnLoadImage.TabIndex = 21;
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClear.BackgroundImage")));
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClear.Location = new System.Drawing.Point(10, 114);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(32, 32);
            this.btnClear.TabIndex = 20;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDrawL
            // 
            this.btnDrawL.BackgroundImage = global::Seprays.EdgeFound.Properties.Resources.Rectange1;
            this.btnDrawL.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDrawL.Location = new System.Drawing.Point(10, 66);
            this.btnDrawL.Name = "btnDrawL";
            this.btnDrawL.Size = new System.Drawing.Size(32, 32);
            this.btnDrawL.TabIndex = 18;
            this.btnDrawL.UseVisualStyleBackColor = true;
            this.btnDrawL.Click += new System.EventHandler(this.btnDrawL_Click);
            // 
            // smartWindowsCtrl1
            // 
            this.smartWindowsCtrl1.BackColor = System.Drawing.Color.Transparent;
            this.smartWindowsCtrl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.smartWindowsCtrl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.smartWindowsCtrl1.DrawModel = false;
            this.smartWindowsCtrl1.EditModel = true;
            this.smartWindowsCtrl1.Image = null;
            this.smartWindowsCtrl1.Location = new System.Drawing.Point(0, 0);
            this.smartWindowsCtrl1.Name = "smartWindowsCtrl1";
            this.smartWindowsCtrl1.Size = new System.Drawing.Size(662, 455);
            this.smartWindowsCtrl1.TabIndex = 0;
            this.smartWindowsCtrl1.Load += new System.EventHandler(this.smartWindowsCtrl1_Load);
            this.smartWindowsCtrl1.DoubleClick += new System.EventHandler(this.smartWindowsCtrl1_DoubleClick);
            // 
            // SFE_Frm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(881, 463);
            this.ControlBox = false;
            this.Controls.Add(this.splitContainer1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SFE_Frm";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.Text = "板边定位设定";
            this.Load += new System.EventHandler(this.SFE_Frm_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.takBarRuleWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.takBarRulenums)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDrawL;
        private SmartWindowsCtrls.SmartWindowsCtrl smartWindowsCtrl1;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblRulenums;
        private System.Windows.Forms.TrackBar takBarRulenums;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudThreshold;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar takBarRuleWidth;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton rbntSelectAll;
        private System.Windows.Forms.RadioButton rbntSelectLast;
        private System.Windows.Forms.RadioButton rbntSelectFirst;
        private System.Windows.Forms.Label lblRuleWidth;
        private System.Windows.Forms.Button btnSfeLine1;
        private System.Windows.Forms.Button btnSfeLine2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnBoardTest;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnEditLine1;
        private System.Windows.Forms.Button btnEditLine2;
        private System.Windows.Forms.Button btnSaveSfeLinePar;
    }
}