namespace CrystalGrowth.AuxFunction.Calibration
{
    partial class FrmCrucTrv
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
            this.BtnSetSpan = new System.Windows.Forms.Button();
            this.BtnSetZero = new System.Windows.Forms.Button();
            this.LabDateTime = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.Label11 = new System.Windows.Forms.Label();
            this.LabTrvSP = new System.Windows.Forms.Label();
            this.Label9 = new System.Windows.Forms.Label();
            this.LabTrvPV = new System.Windows.Forms.Label();
            this.LabRawPV = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.LabName = new System.Windows.Forms.Label();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // BtnSetSpan
            // 
            this.BtnSetSpan.BackColor = System.Drawing.Color.Blue;
            this.BtnSetSpan.FlatAppearance.BorderSize = 0;
            this.BtnSetSpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSetSpan.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnSetSpan.ForeColor = System.Drawing.Color.White;
            this.BtnSetSpan.Location = new System.Drawing.Point(167, 293);
            this.BtnSetSpan.Name = "BtnSetSpan";
            this.BtnSetSpan.Size = new System.Drawing.Size(100, 50);
            this.BtnSetSpan.TabIndex = 156;
            this.BtnSetSpan.Text = "标定";
            this.BtnSetSpan.UseVisualStyleBackColor = false;
            this.BtnSetSpan.Click += new System.EventHandler(this.BtnSetSpan_Click);
            // 
            // BtnSetZero
            // 
            this.BtnSetZero.BackColor = System.Drawing.Color.Blue;
            this.BtnSetZero.FlatAppearance.BorderSize = 0;
            this.BtnSetZero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSetZero.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnSetZero.ForeColor = System.Drawing.Color.White;
            this.BtnSetZero.Location = new System.Drawing.Point(167, 171);
            this.BtnSetZero.Name = "BtnSetZero";
            this.BtnSetZero.Size = new System.Drawing.Size(100, 50);
            this.BtnSetZero.TabIndex = 155;
            this.BtnSetZero.Text = "设零位";
            this.BtnSetZero.UseVisualStyleBackColor = false;
            this.BtnSetZero.Click += new System.EventHandler(this.BtnSetZero_Click);
            // 
            // LabDateTime
            // 
            this.LabDateTime.BackColor = System.Drawing.Color.Transparent;
            this.LabDateTime.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabDateTime.ForeColor = System.Drawing.Color.White;
            this.LabDateTime.Location = new System.Drawing.Point(163, 351);
            this.LabDateTime.Name = "LabDateTime";
            this.LabDateTime.Size = new System.Drawing.Size(221, 20);
            this.LabDateTime.TabIndex = 154;
            this.LabDateTime.Text = "2000-01-01 00:00:00";
            this.LabDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label13
            // 
            this.Label13.BackColor = System.Drawing.Color.Transparent;
            this.Label13.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label13.ForeColor = System.Drawing.Color.White;
            this.Label13.Location = new System.Drawing.Point(12, 351);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(145, 20);
            this.Label13.TabIndex = 153;
            this.Label13.Text = "已校准";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label11
            // 
            this.Label11.BackColor = System.Drawing.Color.Transparent;
            this.Label11.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label11.ForeColor = System.Drawing.Color.White;
            this.Label11.Location = new System.Drawing.Point(272, 247);
            this.Label11.Name = "Label11";
            this.Label11.Size = new System.Drawing.Size(39, 20);
            this.Label11.TabIndex = 152;
            this.Label11.Text = "mm";
            this.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabTrvSP
            // 
            this.LabTrvSP.BackColor = System.Drawing.Color.White;
            this.LabTrvSP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabTrvSP.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabTrvSP.ForeColor = System.Drawing.Color.Black;
            this.LabTrvSP.Location = new System.Drawing.Point(166, 232);
            this.LabTrvSP.Name = "LabTrvSP";
            this.LabTrvSP.Size = new System.Drawing.Size(100, 50);
            this.LabTrvSP.TabIndex = 151;
            this.LabTrvSP.Text = "0.0";
            this.LabTrvSP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LabTrvSP.TextChanged += new System.EventHandler(this.LabTrvSP_TextChanged);
            this.LabTrvSP.Click += new System.EventHandler(this.LabTrvSP_Click);
            // 
            // Label9
            // 
            this.Label9.BackColor = System.Drawing.Color.Transparent;
            this.Label9.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label9.ForeColor = System.Drawing.Color.White;
            this.Label9.Location = new System.Drawing.Point(4, 232);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(158, 50);
            this.Label9.TabIndex = 150;
            this.Label9.Text = "标定位置";
            this.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabTrvPV
            // 
            this.LabTrvPV.BackColor = System.Drawing.Color.Black;
            this.LabTrvPV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabTrvPV.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabTrvPV.ForeColor = System.Drawing.Color.White;
            this.LabTrvPV.Location = new System.Drawing.Point(167, 110);
            this.LabTrvPV.Name = "LabTrvPV";
            this.LabTrvPV.Size = new System.Drawing.Size(100, 50);
            this.LabTrvPV.TabIndex = 149;
            this.LabTrvPV.Text = "0.0";
            this.LabTrvPV.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabRawPV
            // 
            this.LabRawPV.BackColor = System.Drawing.Color.Black;
            this.LabRawPV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabRawPV.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabRawPV.ForeColor = System.Drawing.Color.White;
            this.LabRawPV.Location = new System.Drawing.Point(167, 49);
            this.LabRawPV.Name = "LabRawPV";
            this.LabRawPV.Size = new System.Drawing.Size(100, 50);
            this.LabRawPV.TabIndex = 148;
            this.LabRawPV.Text = "0.0";
            this.LabRawPV.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label5.ForeColor = System.Drawing.Color.White;
            this.Label5.Location = new System.Drawing.Point(272, 64);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(39, 20);
            this.Label5.TabIndex = 147;
            this.Label5.Text = "mm";
            this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label4
            // 
            this.Label4.BackColor = System.Drawing.Color.Transparent;
            this.Label4.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label4.ForeColor = System.Drawing.Color.White;
            this.Label4.Location = new System.Drawing.Point(272, 125);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(39, 20);
            this.Label4.TabIndex = 146;
            this.Label4.Text = "mm";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.ForeColor = System.Drawing.Color.White;
            this.Label2.Location = new System.Drawing.Point(4, 110);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(158, 50);
            this.Label2.TabIndex = 145;
            this.Label2.Text = "坩埚位置";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.Transparent;
            this.Label1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(4, 49);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(158, 50);
            this.Label1.TabIndex = 144;
            this.Label1.Text = "坩埚原始位置";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabName
            // 
            this.LabName.BackColor = System.Drawing.Color.Transparent;
            this.LabName.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabName.ForeColor = System.Drawing.Color.White;
            this.LabName.Location = new System.Drawing.Point(35, 9);
            this.LabName.Name = "LabName";
            this.LabName.Size = new System.Drawing.Size(318, 31);
            this.LabName.TabIndex = 143;
            this.LabName.Text = "坩埚位置校准";
            this.LabName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 500;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // FrmCrucTrv
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(394, 380);
            this.Controls.Add(this.BtnSetSpan);
            this.Controls.Add(this.BtnSetZero);
            this.Controls.Add(this.LabDateTime);
            this.Controls.Add(this.Label13);
            this.Controls.Add(this.Label11);
            this.Controls.Add(this.LabTrvSP);
            this.Controls.Add(this.Label9);
            this.Controls.Add(this.LabTrvPV);
            this.Controls.Add(this.LabRawPV);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.LabName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCrucTrv";
            this.Text = "FrmCrucTrv";
            this.Load += new System.EventHandler(this.FrmCrucTrv_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button BtnSetSpan;
        internal System.Windows.Forms.Button BtnSetZero;
        internal System.Windows.Forms.Label LabDateTime;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label Label11;
        internal System.Windows.Forms.Label LabTrvSP;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label LabTrvPV;
        internal System.Windows.Forms.Label LabRawPV;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label LabName;
        internal System.Windows.Forms.Timer Timer1;
    }
}