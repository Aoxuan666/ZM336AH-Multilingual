
namespace Seprays.EdgeFound
{
    partial class DPL_Frm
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
            this.nudThreshold = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSaveSfeLinePar = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnTop = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnBoardTest = new System.Windows.Forms.Button();
            this.smartWindowsCtrl1 = new SmartWindowsCtrls.SmartWindowsCtrl();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // nudThreshold
            // 
            this.nudThreshold.Location = new System.Drawing.Point(66, 11);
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
            this.nudThreshold.Size = new System.Drawing.Size(87, 21);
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
            this.label3.Location = new System.Drawing.Point(3, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 67;
            this.label3.Text = "阈值：";
            // 
            // btnSaveSfeLinePar
            // 
            this.btnSaveSfeLinePar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSaveSfeLinePar.Location = new System.Drawing.Point(9, 333);
            this.btnSaveSfeLinePar.Name = "btnSaveSfeLinePar";
            this.btnSaveSfeLinePar.Size = new System.Drawing.Size(78, 33);
            this.btnSaveSfeLinePar.TabIndex = 3;
            this.btnSaveSfeLinePar.Text = "保存并退出";
            this.btnSaveSfeLinePar.UseVisualStyleBackColor = true;
            this.btnSaveSfeLinePar.Click += new System.EventHandler(this.btnSaveSfeLinePar_Click);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.Location = new System.Drawing.Point(93, 333);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(84, 33);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "退出";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnDrawL_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(6);
            this.splitContainer1.MinimumSize = new System.Drawing.Size(100, 50);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel1.Controls.Add(this.btnSaveSfeLinePar);
            this.splitContainer1.Panel1.Controls.Add(this.btnClose);
            this.splitContainer1.Panel1.Controls.Add(this.nudThreshold);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Margin = new System.Windows.Forms.Padding(3);
            this.splitContainer1.Panel1MinSize = 80;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.smartWindowsCtrl1);
            this.splitContainer1.Panel2MinSize = 100;
            this.splitContainer1.Size = new System.Drawing.Size(940, 532);
            this.splitContainer1.SplitterDistance = 183;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnDown);
            this.groupBox2.Controls.Add(this.btnTop);
            this.groupBox2.Controls.Add(this.btnRight);
            this.groupBox2.Controls.Add(this.btnLeft);
            this.groupBox2.Controls.Add(this.btnBoardTest);
            this.groupBox2.Location = new System.Drawing.Point(3, 57);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(179, 160);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // btnDown
            // 
            this.btnDown.Location = new System.Drawing.Point(63, 109);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(54, 28);
            this.btnDown.TabIndex = 77;
            this.btnDown.Text = "下边";
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // btnTop
            // 
            this.btnTop.Location = new System.Drawing.Point(63, 20);
            this.btnTop.Name = "btnTop";
            this.btnTop.Size = new System.Drawing.Size(61, 28);
            this.btnTop.TabIndex = 76;
            this.btnTop.Text = "上边";
            this.btnTop.UseVisualStyleBackColor = true;
            this.btnTop.Click += new System.EventHandler(this.btnTop_Click);
            // 
            // btnRight
            // 
            this.btnRight.Location = new System.Drawing.Point(121, 62);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(54, 28);
            this.btnRight.TabIndex = 75;
            this.btnRight.Text = "右边";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // btnLeft
            // 
            this.btnLeft.Location = new System.Drawing.Point(6, 62);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(54, 28);
            this.btnLeft.TabIndex = 1;
            this.btnLeft.Text = "左边";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.btnLeft_Click);
            // 
            // btnBoardTest
            // 
            this.btnBoardTest.Location = new System.Drawing.Point(63, 62);
            this.btnBoardTest.Name = "btnBoardTest";
            this.btnBoardTest.Size = new System.Drawing.Size(57, 28);
            this.btnBoardTest.TabIndex = 74;
            this.btnBoardTest.Text = "自动";
            this.btnBoardTest.UseVisualStyleBackColor = true;
            this.btnBoardTest.Click += new System.EventHandler(this.btnBoardTest_Click);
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
            this.smartWindowsCtrl1.Margin = new System.Windows.Forms.Padding(6);
            this.smartWindowsCtrl1.Name = "smartWindowsCtrl1";
            this.smartWindowsCtrl1.Size = new System.Drawing.Size(752, 530);
            this.smartWindowsCtrl1.TabIndex = 0;
            this.smartWindowsCtrl1.Load += new System.EventHandler(this.smartWindowsCtrl1_Load);
            this.smartWindowsCtrl1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.smartWindowsCtrl1_MouseDoubleClick);
            // 
            // DPL_Frm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 532);
            this.Controls.Add(this.splitContainer1);
            this.Name = "DPL_Frm";
            this.Text = "寻边定位";
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.NumericUpDown nudThreshold;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSaveSfeLinePar;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private SmartWindowsCtrls.SmartWindowsCtrl smartWindowsCtrl1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnBoardTest;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnTop;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnLeft;
    }
}