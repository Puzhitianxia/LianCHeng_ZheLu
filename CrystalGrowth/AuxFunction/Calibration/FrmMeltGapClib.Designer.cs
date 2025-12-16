namespace CrystalGrowth.AuxFunction.Calibration
{
    partial class FrmMeltGapClib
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
            this.components = new System.ComponentModel.Container();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.Label3 = new System.Windows.Forms.Label();
            this.LabRatio = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.LabGain = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.BtnAutoCalib = new System.Windows.Forms.Button();
            this.LabDateTime = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.LabPixelMeltGap = new System.Windows.Forms.Label();
            this.LabRealMeltGap = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.LabName = new System.Windows.Forms.Label();
            this.LabMeltGapCalibSP = new System.Windows.Forms.Label();
            this.BtnMeltGapCalib = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 500;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.Color.Transparent;
            this.Label3.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label3.ForeColor = System.Drawing.Color.White;
            this.Label3.Location = new System.Drawing.Point(196, 258);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(186, 20);
            this.Label3.TabIndex = 197;
            this.Label3.Text = "液口距校准系数";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LabRatio
            // 
            this.LabRatio.BackColor = System.Drawing.Color.OrangeRed;
            this.LabRatio.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabRatio.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRatio.ForeColor = System.Drawing.Color.Black;
            this.LabRatio.Location = new System.Drawing.Point(240, 287);
            this.LabRatio.Name = "LabRatio";
            this.LabRatio.Size = new System.Drawing.Size(89, 50);
            this.LabRatio.TabIndex = 196;
            this.LabRatio.Text = "0.00";
            this.LabRatio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LabRatio.Click += new System.EventHandler(this.LabRatio_Click);
            // 
            // Label6
            // 
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label6.ForeColor = System.Drawing.Color.White;
            this.Label6.Location = new System.Drawing.Point(36, 258);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(154, 20);
            this.Label6.TabIndex = 195;
            this.Label6.Text = "液口距增益";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LabGain
            // 
            this.LabGain.BackColor = System.Drawing.Color.Black;
            this.LabGain.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabGain.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabGain.ForeColor = System.Drawing.Color.White;
            this.LabGain.Location = new System.Drawing.Point(71, 287);
            this.LabGain.Name = "LabGain";
            this.LabGain.Size = new System.Drawing.Size(89, 50);
            this.LabGain.TabIndex = 194;
            this.LabGain.Text = "0.0";
            this.LabGain.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label4
            // 
            this.Label4.BackColor = System.Drawing.Color.Transparent;
            this.Label4.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label4.ForeColor = System.Drawing.Color.White;
            this.Label4.Location = new System.Drawing.Point(228, 81);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(76, 20);
            this.Label4.TabIndex = 193;
            this.Label4.Text = "pixel";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnAutoCalib
            // 
            this.BtnAutoCalib.BackColor = System.Drawing.Color.Blue;
            this.BtnAutoCalib.FlatAppearance.BorderSize = 0;
            this.BtnAutoCalib.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAutoCalib.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnAutoCalib.ForeColor = System.Drawing.Color.White;
            this.BtnAutoCalib.Location = new System.Drawing.Point(128, 194);
            this.BtnAutoCalib.Name = "BtnAutoCalib";
            this.BtnAutoCalib.Size = new System.Drawing.Size(100, 50);
            this.BtnAutoCalib.TabIndex = 192;
            this.BtnAutoCalib.Text = "自动校准";
            this.BtnAutoCalib.UseVisualStyleBackColor = false;
            this.BtnAutoCalib.Click += new System.EventHandler(this.BtnAutoCalib_Click);
            // 
            // LabDateTime
            // 
            this.LabDateTime.BackColor = System.Drawing.Color.Transparent;
            this.LabDateTime.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabDateTime.ForeColor = System.Drawing.Color.White;
            this.LabDateTime.Location = new System.Drawing.Point(150, 347);
            this.LabDateTime.Name = "LabDateTime";
            this.LabDateTime.Size = new System.Drawing.Size(221, 20);
            this.LabDateTime.TabIndex = 191;
            this.LabDateTime.Text = "2000-01-01 00:00:00";
            this.LabDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label13
            // 
            this.Label13.BackColor = System.Drawing.Color.Transparent;
            this.Label13.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label13.ForeColor = System.Drawing.Color.White;
            this.Label13.Location = new System.Drawing.Point(26, 347);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(118, 20);
            this.Label13.TabIndex = 190;
            this.Label13.Text = "已校准";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabPixelMeltGap
            // 
            this.LabPixelMeltGap.BackColor = System.Drawing.Color.Black;
            this.LabPixelMeltGap.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabPixelMeltGap.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabPixelMeltGap.ForeColor = System.Drawing.Color.White;
            this.LabPixelMeltGap.Location = new System.Drawing.Point(134, 66);
            this.LabPixelMeltGap.Name = "LabPixelMeltGap";
            this.LabPixelMeltGap.Size = new System.Drawing.Size(89, 50);
            this.LabPixelMeltGap.TabIndex = 189;
            this.LabPixelMeltGap.Text = "0.0";
            this.LabPixelMeltGap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabRealMeltGap
            // 
            this.LabRealMeltGap.BackColor = System.Drawing.Color.Black;
            this.LabRealMeltGap.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabRealMeltGap.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRealMeltGap.ForeColor = System.Drawing.Color.White;
            this.LabRealMeltGap.Location = new System.Drawing.Point(134, 131);
            this.LabRealMeltGap.Name = "LabRealMeltGap";
            this.LabRealMeltGap.Size = new System.Drawing.Size(89, 50);
            this.LabRealMeltGap.TabIndex = 188;
            this.LabRealMeltGap.Text = "0.0";
            this.LabRealMeltGap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label5.ForeColor = System.Drawing.Color.White;
            this.Label5.Location = new System.Drawing.Point(228, 146);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(36, 20);
            this.Label5.TabIndex = 187;
            this.Label5.Text = "mm";
            this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.ForeColor = System.Drawing.Color.White;
            this.Label2.Location = new System.Drawing.Point(4, 66);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(125, 50);
            this.Label2.TabIndex = 186;
            this.Label2.Text = "原始像素值";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.Transparent;
            this.Label1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(4, 131);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(125, 50);
            this.Label1.TabIndex = 185;
            this.Label1.Text = "实际液口距";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabName
            // 
            this.LabName.BackColor = System.Drawing.Color.Transparent;
            this.LabName.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabName.ForeColor = System.Drawing.Color.White;
            this.LabName.Location = new System.Drawing.Point(21, 14);
            this.LabName.Name = "LabName";
            this.LabName.Size = new System.Drawing.Size(350, 31);
            this.LabName.TabIndex = 184;
            this.LabName.Text = "视觉液口距校准";
            this.LabName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LabMeltGapCalibSP
            // 
            this.LabMeltGapCalibSP.BackColor = System.Drawing.Color.OrangeRed;
            this.LabMeltGapCalibSP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabMeltGapCalibSP.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabMeltGapCalibSP.ForeColor = System.Drawing.Color.Black;
            this.LabMeltGapCalibSP.Location = new System.Drawing.Point(13, 10);
            this.LabMeltGapCalibSP.Name = "LabMeltGapCalibSP";
            this.LabMeltGapCalibSP.Size = new System.Drawing.Size(89, 50);
            this.LabMeltGapCalibSP.TabIndex = 118;
            this.LabMeltGapCalibSP.Text = "0.0";
            this.LabMeltGapCalibSP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LabMeltGapCalibSP.Click += new System.EventHandler(this.LabMeltGapCalibSP_Click);
            // 
            // BtnMeltGapCalib
            // 
            this.BtnMeltGapCalib.BackColor = System.Drawing.Color.Blue;
            this.BtnMeltGapCalib.FlatAppearance.BorderSize = 0;
            this.BtnMeltGapCalib.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMeltGapCalib.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnMeltGapCalib.ForeColor = System.Drawing.Color.White;
            this.BtnMeltGapCalib.Location = new System.Drawing.Point(7, 73);
            this.BtnMeltGapCalib.Margin = new System.Windows.Forms.Padding(0);
            this.BtnMeltGapCalib.Name = "BtnMeltGapCalib";
            this.BtnMeltGapCalib.Size = new System.Drawing.Size(100, 50);
            this.BtnMeltGapCalib.TabIndex = 114;
            this.BtnMeltGapCalib.Text = "液口距\r\n校准";
            this.BtnMeltGapCalib.UseVisualStyleBackColor = false;
            this.BtnMeltGapCalib.Click += new System.EventHandler(this.BtnMeltGapCalib_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gray;
            this.panel1.Controls.Add(this.LabMeltGapCalibSP);
            this.panel1.Controls.Add(this.BtnMeltGapCalib);
            this.panel1.Location = new System.Drawing.Point(276, 121);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(115, 130);
            this.panel1.TabIndex = 198;
            // 
            // FrmMeltGapClib
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(394, 380);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.LabRatio);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.LabGain);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.BtnAutoCalib);
            this.Controls.Add(this.LabDateTime);
            this.Controls.Add(this.Label13);
            this.Controls.Add(this.LabPixelMeltGap);
            this.Controls.Add(this.LabRealMeltGap);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.LabName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmMeltGapClib";
            this.Text = "FrmMeltGapClib";
            this.Load += new System.EventHandler(this.FrmMeltGapClib_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        internal System.Windows.Forms.Timer Timer1;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label LabRatio;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Label LabGain;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Button BtnAutoCalib;
        internal System.Windows.Forms.Label LabDateTime;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label LabPixelMeltGap;
        internal System.Windows.Forms.Label LabRealMeltGap;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label LabName;
        internal System.Windows.Forms.Label LabMeltGapCalibSP;
        internal System.Windows.Forms.Button BtnMeltGapCalib;
        private System.Windows.Forms.Panel panel1;
    }
}