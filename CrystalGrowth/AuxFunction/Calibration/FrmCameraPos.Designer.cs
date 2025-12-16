namespace CrystalGrowth.AuxFunction.Calibration
{
    partial class FrmCameraPos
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
            this.LabDateTime = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.LabCCDCable = new System.Windows.Forms.Label();
            this.LabCCDHtr = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.LabName = new System.Windows.Forms.Label();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // LabDateTime
            // 
            this.LabDateTime.BackColor = System.Drawing.Color.Transparent;
            this.LabDateTime.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabDateTime.ForeColor = System.Drawing.Color.White;
            this.LabDateTime.Location = new System.Drawing.Point(168, 351);
            this.LabDateTime.Name = "LabDateTime";
            this.LabDateTime.Size = new System.Drawing.Size(221, 20);
            this.LabDateTime.TabIndex = 118;
            this.LabDateTime.Text = "2000-01-01 00:00:00";
            this.LabDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label5.ForeColor = System.Drawing.Color.White;
            this.Label5.Location = new System.Drawing.Point(16, 351);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(146, 20);
            this.Label5.TabIndex = 117;
            this.Label5.Text = "已校准";
            this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.Transparent;
            this.Label1.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(272, 155);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(34, 20);
            this.Label1.TabIndex = 116;
            this.Label1.Text = "mm";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabCCDCable
            // 
            this.LabCCDCable.BackColor = System.Drawing.Color.White;
            this.LabCCDCable.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabCCDCable.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabCCDCable.ForeColor = System.Drawing.Color.Black;
            this.LabCCDCable.Location = new System.Drawing.Point(167, 140);
            this.LabCCDCable.Name = "LabCCDCable";
            this.LabCCDCable.Size = new System.Drawing.Size(100, 50);
            this.LabCCDCable.TabIndex = 115;
            this.LabCCDCable.Text = "0.0";
            this.LabCCDCable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LabCCDCable.Click += new System.EventHandler(this.LabCCDCable_Click);
            // 
            // LabCCDHtr
            // 
            this.LabCCDHtr.BackColor = System.Drawing.Color.White;
            this.LabCCDHtr.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabCCDHtr.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabCCDHtr.ForeColor = System.Drawing.Color.Black;
            this.LabCCDHtr.Location = new System.Drawing.Point(167, 210);
            this.LabCCDHtr.Name = "LabCCDHtr";
            this.LabCCDHtr.Size = new System.Drawing.Size(100, 50);
            this.LabCCDHtr.TabIndex = 114;
            this.LabCCDHtr.Text = "0.0";
            this.LabCCDHtr.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LabCCDHtr.Click += new System.EventHandler(this.LabCCDHtr_Click);
            // 
            // Label6
            // 
            this.Label6.BackColor = System.Drawing.Color.Transparent;
            this.Label6.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label6.ForeColor = System.Drawing.Color.White;
            this.Label6.Location = new System.Drawing.Point(272, 225);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(34, 20);
            this.Label6.TabIndex = 113;
            this.Label6.Text = "mm";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.Color.Transparent;
            this.Label3.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label3.ForeColor = System.Drawing.Color.White;
            this.Label3.Location = new System.Drawing.Point(12, 210);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(150, 50);
            this.Label3.TabIndex = 112;
            this.Label3.Text = "摄像头距加热器";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.ForeColor = System.Drawing.Color.White;
            this.Label2.Location = new System.Drawing.Point(12, 140);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(150, 50);
            this.Label2.TabIndex = 111;
            this.Label2.Text = "摄像头距软轴";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabName
            // 
            this.LabName.BackColor = System.Drawing.Color.Transparent;
            this.LabName.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabName.ForeColor = System.Drawing.Color.White;
            this.LabName.Location = new System.Drawing.Point(20, 18);
            this.LabName.Name = "LabName";
            this.LabName.Size = new System.Drawing.Size(345, 31);
            this.LabName.TabIndex = 110;
            this.LabName.Text = "摄像头位置";
            this.LabName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 500;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // FrmCameraPos
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(394, 380);
            this.Controls.Add(this.LabDateTime);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.LabCCDCable);
            this.Controls.Add(this.LabCCDHtr);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.LabName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmCameraPos";
            this.Text = "FrmCameraPos";
            this.Load += new System.EventHandler(this.FrmCameraPos_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Label LabDateTime;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label LabCCDCable;
        internal System.Windows.Forms.Label LabCCDHtr;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label LabName;
        internal System.Windows.Forms.Timer Timer1;
    }
}