namespace CrystalGrowth.CrystalCtl
{
    partial class FrmShieldPos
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
            this.Panel2 = new System.Windows.Forms.Panel();
            this.BtnBoxCtl = new System.Windows.Forms.Button();
            this.Panel1 = new System.Windows.Forms.Panel();
            this.BtnForce = new System.Windows.Forms.Button();
            this.BtnShieldDown = new System.Windows.Forms.Button();
            this.BtnShieldUp = new System.Windows.Forms.Button();
            this.BtnLoc = new System.Windows.Forms.Button();
            this.BtnAuto = new System.Windows.Forms.Button();
            this.BtnManu = new System.Windows.Forms.Button();
            this.LabSP = new System.Windows.Forms.Label();
            this.LabPV = new System.Windows.Forms.Label();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.LabName = new System.Windows.Forms.Label();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.Panel2.SuspendLayout();
            this.Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Panel2
            // 
            this.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(132)))));
            this.Panel2.Controls.Add(this.BtnBoxCtl);
            this.Panel2.Location = new System.Drawing.Point(449, 0);
            this.Panel2.Name = "Panel2";
            this.Panel2.Size = new System.Drawing.Size(137, 494);
            this.Panel2.TabIndex = 140;
            // 
            // BtnBoxCtl
            // 
            this.BtnBoxCtl.BackColor = System.Drawing.Color.Blue;
            this.BtnBoxCtl.FlatAppearance.BorderSize = 0;
            this.BtnBoxCtl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBoxCtl.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnBoxCtl.ForeColor = System.Drawing.Color.White;
            this.BtnBoxCtl.Location = new System.Drawing.Point(10, 230);
            this.BtnBoxCtl.Name = "BtnBoxCtl";
            this.BtnBoxCtl.Size = new System.Drawing.Size(117, 55);
            this.BtnBoxCtl.TabIndex = 110;
            this.BtnBoxCtl.Text = "手柄控制";
            this.BtnBoxCtl.UseVisualStyleBackColor = false;
            this.BtnBoxCtl.Click += new System.EventHandler(this.BtnBoxCtl_Click);
            // 
            // Panel1
            // 
            this.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(132)))));
            this.Panel1.Controls.Add(this.BtnForce);
            this.Panel1.Location = new System.Drawing.Point(0, 380);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(450, 114);
            this.Panel1.TabIndex = 139;
            // 
            // BtnForce
            // 
            this.BtnForce.BackColor = System.Drawing.Color.Blue;
            this.BtnForce.FlatAppearance.BorderSize = 0;
            this.BtnForce.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnForce.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnForce.ForeColor = System.Drawing.Color.White;
            this.BtnForce.Location = new System.Drawing.Point(58, 30);
            this.BtnForce.Name = "BtnForce";
            this.BtnForce.Size = new System.Drawing.Size(330, 55);
            this.BtnForce.TabIndex = 122;
            this.BtnForce.Text = "强制升降";
            this.BtnForce.UseVisualStyleBackColor = false;
            this.BtnForce.Click += new System.EventHandler(this.BtnForce_Click);
            // 
            // BtnShieldDown
            // 
            this.BtnShieldDown.BackColor = System.Drawing.Color.Blue;
            this.BtnShieldDown.FlatAppearance.BorderSize = 0;
            this.BtnShieldDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnShieldDown.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnShieldDown.ForeColor = System.Drawing.Color.White;
            this.BtnShieldDown.Location = new System.Drawing.Point(32, 317);
            this.BtnShieldDown.Name = "BtnShieldDown";
            this.BtnShieldDown.Size = new System.Drawing.Size(100, 55);
            this.BtnShieldDown.TabIndex = 138;
            this.BtnShieldDown.Text = "下降";
            this.BtnShieldDown.UseVisualStyleBackColor = false;
            this.BtnShieldDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BtnShieldDown_MouseDown);
            this.BtnShieldDown.MouseLeave += new System.EventHandler(this.BtnShieldDown_MouseLeave);
            this.BtnShieldDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BtnShieldDown_MouseUp);
            // 
            // BtnShieldUp
            // 
            this.BtnShieldUp.BackColor = System.Drawing.Color.Blue;
            this.BtnShieldUp.FlatAppearance.BorderSize = 0;
            this.BtnShieldUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnShieldUp.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnShieldUp.ForeColor = System.Drawing.Color.White;
            this.BtnShieldUp.Location = new System.Drawing.Point(262, 317);
            this.BtnShieldUp.Name = "BtnShieldUp";
            this.BtnShieldUp.Size = new System.Drawing.Size(100, 55);
            this.BtnShieldUp.TabIndex = 137;
            this.BtnShieldUp.Text = "提升";
            this.BtnShieldUp.UseVisualStyleBackColor = false;
            this.BtnShieldUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BtnShieldUp_MouseDown);
            this.BtnShieldUp.MouseLeave += new System.EventHandler(this.BtnShieldUp_MouseLeave);
            this.BtnShieldUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BtnShieldUp_MouseUp);
            // 
            // BtnLoc
            // 
            this.BtnLoc.BackColor = System.Drawing.Color.Blue;
            this.BtnLoc.FlatAppearance.BorderSize = 0;
            this.BtnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLoc.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnLoc.ForeColor = System.Drawing.Color.White;
            this.BtnLoc.Location = new System.Drawing.Point(262, 230);
            this.BtnLoc.Name = "BtnLoc";
            this.BtnLoc.Size = new System.Drawing.Size(100, 55);
            this.BtnLoc.TabIndex = 136;
            this.BtnLoc.Text = "定位";
            this.BtnLoc.UseVisualStyleBackColor = false;
            this.BtnLoc.Click += new System.EventHandler(this.BtnLoc_Click);
            // 
            // BtnAuto
            // 
            this.BtnAuto.BackColor = System.Drawing.Color.Blue;
            this.BtnAuto.FlatAppearance.BorderSize = 0;
            this.BtnAuto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAuto.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnAuto.ForeColor = System.Drawing.Color.White;
            this.BtnAuto.Location = new System.Drawing.Point(32, 262);
            this.BtnAuto.Name = "BtnAuto";
            this.BtnAuto.Size = new System.Drawing.Size(100, 35);
            this.BtnAuto.TabIndex = 135;
            this.BtnAuto.Text = "自动";
            this.BtnAuto.UseVisualStyleBackColor = false;
            this.BtnAuto.Click += new System.EventHandler(this.BtnAuto_Click);
            // 
            // BtnManu
            // 
            this.BtnManu.BackColor = System.Drawing.Color.Blue;
            this.BtnManu.FlatAppearance.BorderSize = 0;
            this.BtnManu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnManu.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnManu.ForeColor = System.Drawing.Color.White;
            this.BtnManu.Location = new System.Drawing.Point(32, 217);
            this.BtnManu.Name = "BtnManu";
            this.BtnManu.Size = new System.Drawing.Size(100, 35);
            this.BtnManu.TabIndex = 134;
            this.BtnManu.Text = "手动";
            this.BtnManu.UseVisualStyleBackColor = false;
            this.BtnManu.Click += new System.EventHandler(this.BtnManu_Click);
            // 
            // LabSP
            // 
            this.LabSP.BackColor = System.Drawing.Color.White;
            this.LabSP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabSP.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabSP.ForeColor = System.Drawing.Color.Black;
            this.LabSP.Location = new System.Drawing.Point(167, 140);
            this.LabSP.Name = "LabSP";
            this.LabSP.Size = new System.Drawing.Size(100, 50);
            this.LabSP.TabIndex = 133;
            this.LabSP.Text = "0.0";
            this.LabSP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LabSP.Click += new System.EventHandler(this.LabSP_Click);
            // 
            // LabPV
            // 
            this.LabPV.BackColor = System.Drawing.Color.Black;
            this.LabPV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LabPV.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabPV.ForeColor = System.Drawing.Color.White;
            this.LabPV.Location = new System.Drawing.Point(167, 65);
            this.LabPV.Name = "LabPV";
            this.LabPV.Size = new System.Drawing.Size(100, 50);
            this.LabPV.TabIndex = 132;
            this.LabPV.Text = "0.0";
            this.LabPV.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.Color.Transparent;
            this.Label5.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label5.ForeColor = System.Drawing.Color.White;
            this.Label5.Location = new System.Drawing.Point(272, 80);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(80, 20);
            this.Label5.TabIndex = 131;
            this.Label5.Text = "mm";
            this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label4
            // 
            this.Label4.BackColor = System.Drawing.Color.Transparent;
            this.Label4.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label4.ForeColor = System.Drawing.Color.White;
            this.Label4.Location = new System.Drawing.Point(272, 153);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(80, 20);
            this.Label4.TabIndex = 130;
            this.Label4.Text = "mm";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.Color.Transparent;
            this.Label2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.ForeColor = System.Drawing.Color.White;
            this.Label2.Location = new System.Drawing.Point(42, 153);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(120, 20);
            this.Label2.TabIndex = 129;
            this.Label2.Text = "目标位置";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.Transparent;
            this.Label1.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(42, 80);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(120, 20);
            this.Label1.TabIndex = 128;
            this.Label1.Text = "当前位置";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabName
            // 
            this.LabName.BackColor = System.Drawing.Color.Transparent;
            this.LabName.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabName.ForeColor = System.Drawing.Color.White;
            this.LabName.Location = new System.Drawing.Point(75, 13);
            this.LabName.Name = "LabName";
            this.LabName.Size = new System.Drawing.Size(245, 31);
            this.LabName.TabIndex = 127;
            this.LabName.Text = "热屏位置";
            this.LabName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 500;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // FrmShieldPos
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(586, 494);
            this.Controls.Add(this.Panel2);
            this.Controls.Add(this.Panel1);
            this.Controls.Add(this.BtnShieldDown);
            this.Controls.Add(this.BtnShieldUp);
            this.Controls.Add(this.BtnLoc);
            this.Controls.Add(this.BtnAuto);
            this.Controls.Add(this.BtnManu);
            this.Controls.Add(this.LabSP);
            this.Controls.Add(this.LabPV);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.LabName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmShieldPos";
            this.Text = "FrmShieldPos";
            this.Load += new System.EventHandler(this.FrmShieldPos_Load);
            this.Panel2.ResumeLayout(false);
            this.Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Panel Panel2;
        internal System.Windows.Forms.Button BtnBoxCtl;
        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Button BtnForce;
        internal System.Windows.Forms.Button BtnShieldDown;
        internal System.Windows.Forms.Button BtnShieldUp;
        internal System.Windows.Forms.Button BtnLoc;
        internal System.Windows.Forms.Button BtnAuto;
        internal System.Windows.Forms.Button BtnManu;
        internal System.Windows.Forms.Label LabSP;
        internal System.Windows.Forms.Label LabPV;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label LabName;
        private System.Windows.Forms.Timer Timer1;
    }
}