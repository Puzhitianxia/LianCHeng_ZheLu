namespace CrystalGrowth.CrystalCtl
{
    partial class FrmFTPCRot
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
            this.Panel2 = new System.Windows.Forms.Panel();
            this.BtnFTRight = new System.Windows.Forms.Button();
            this.BtnFTLeft = new System.Windows.Forms.Button();
            this.LabFTRot = new System.Windows.Forms.Label();
            this.Panel1 = new System.Windows.Forms.Panel();
            this.BtnPCRight = new System.Windows.Forms.Button();
            this.BtnPCLeft = new System.Windows.Forms.Button();
            this.LabPCRot = new System.Windows.Forms.Label();
            this.Panel2.SuspendLayout();
            this.Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Timer1
            // 
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // Panel2
            // 
            this.Panel2.BackColor = System.Drawing.Color.DarkGray;
            this.Panel2.Controls.Add(this.BtnFTRight);
            this.Panel2.Controls.Add(this.BtnFTLeft);
            this.Panel2.Controls.Add(this.LabFTRot);
            this.Panel2.Location = new System.Drawing.Point(55, 245);
            this.Panel2.Name = "Panel2";
            this.Panel2.Size = new System.Drawing.Size(490, 215);
            this.Panel2.TabIndex = 37;
            // 
            // BtnFTRight
            // 
            this.BtnFTRight.BackColor = System.Drawing.Color.Blue;
            this.BtnFTRight.FlatAppearance.BorderSize = 0;
            this.BtnFTRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnFTRight.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnFTRight.ForeColor = System.Drawing.Color.White;
            this.BtnFTRight.Location = new System.Drawing.Point(291, 78);
            this.BtnFTRight.Name = "BtnFTRight";
            this.BtnFTRight.Size = new System.Drawing.Size(150, 109);
            this.BtnFTRight.TabIndex = 34;
            this.BtnFTRight.Text = "向右";
            this.BtnFTRight.UseVisualStyleBackColor = false;
            this.BtnFTRight.Click += new System.EventHandler(this.BtnFTRight_Click);
            // 
            // BtnFTLeft
            // 
            this.BtnFTLeft.BackColor = System.Drawing.Color.Blue;
            this.BtnFTLeft.FlatAppearance.BorderSize = 0;
            this.BtnFTLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnFTLeft.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnFTLeft.ForeColor = System.Drawing.Color.White;
            this.BtnFTLeft.Location = new System.Drawing.Point(49, 78);
            this.BtnFTLeft.Name = "BtnFTLeft";
            this.BtnFTLeft.Size = new System.Drawing.Size(150, 109);
            this.BtnFTLeft.TabIndex = 34;
            this.BtnFTLeft.Text = "向左";
            this.BtnFTLeft.UseVisualStyleBackColor = false;
            this.BtnFTLeft.Click += new System.EventHandler(this.BtnFTLeft_Click);
            // 
            // LabFTRot
            // 
            this.LabFTRot.BackColor = System.Drawing.Color.Transparent;
            this.LabFTRot.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabFTRot.ForeColor = System.Drawing.Color.White;
            this.LabFTRot.Location = new System.Drawing.Point(200, 10);
            this.LabFTRot.Name = "LabFTRot";
            this.LabFTRot.Size = new System.Drawing.Size(93, 23);
            this.LabFTRot.TabIndex = 33;
            this.LabFTRot.Text = "主室旋转";
            this.LabFTRot.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Panel1
            // 
            this.Panel1.BackColor = System.Drawing.Color.DarkGray;
            this.Panel1.Controls.Add(this.BtnPCRight);
            this.Panel1.Controls.Add(this.BtnPCLeft);
            this.Panel1.Controls.Add(this.LabPCRot);
            this.Panel1.Location = new System.Drawing.Point(55, 5);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(490, 215);
            this.Panel1.TabIndex = 36;
            // 
            // BtnPCRight
            // 
            this.BtnPCRight.BackColor = System.Drawing.Color.Blue;
            this.BtnPCRight.FlatAppearance.BorderSize = 0;
            this.BtnPCRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPCRight.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnPCRight.ForeColor = System.Drawing.Color.White;
            this.BtnPCRight.Location = new System.Drawing.Point(291, 70);
            this.BtnPCRight.Name = "BtnPCRight";
            this.BtnPCRight.Size = new System.Drawing.Size(150, 109);
            this.BtnPCRight.TabIndex = 34;
            this.BtnPCRight.Text = "向右";
            this.BtnPCRight.UseVisualStyleBackColor = false;
            this.BtnPCRight.Click += new System.EventHandler(this.BtnPCRight_Click);
            // 
            // BtnPCLeft
            // 
            this.BtnPCLeft.BackColor = System.Drawing.Color.Blue;
            this.BtnPCLeft.FlatAppearance.BorderSize = 0;
            this.BtnPCLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPCLeft.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnPCLeft.ForeColor = System.Drawing.Color.White;
            this.BtnPCLeft.Location = new System.Drawing.Point(49, 70);
            this.BtnPCLeft.Name = "BtnPCLeft";
            this.BtnPCLeft.Size = new System.Drawing.Size(150, 109);
            this.BtnPCLeft.TabIndex = 34;
            this.BtnPCLeft.Text = "向左";
            this.BtnPCLeft.UseVisualStyleBackColor = false;
            this.BtnPCLeft.Click += new System.EventHandler(this.BtnPCLeft_Click);
            // 
            // LabPCRot
            // 
            this.LabPCRot.BackColor = System.Drawing.Color.Transparent;
            this.LabPCRot.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabPCRot.ForeColor = System.Drawing.Color.White;
            this.LabPCRot.Location = new System.Drawing.Point(200, 10);
            this.LabPCRot.Name = "LabPCRot";
            this.LabPCRot.Size = new System.Drawing.Size(93, 23);
            this.LabPCRot.TabIndex = 33;
            this.LabPCRot.Text = "副室旋转";
            this.LabPCRot.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmFTPCRot
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(132)))));
            this.ClientSize = new System.Drawing.Size(600, 464);
            this.Controls.Add(this.Panel2);
            this.Controls.Add(this.Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmFTPCRot";
            this.Text = "FrmHUIConfirmPopUp";
            this.Load += new System.EventHandler(this.FrmHUIConfirmPopUp_Load);
            this.Panel2.ResumeLayout(false);
            this.Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer Timer1;
        internal System.Windows.Forms.Panel Panel2;
        internal System.Windows.Forms.Button BtnFTRight;
        internal System.Windows.Forms.Button BtnFTLeft;
        internal System.Windows.Forms.Label LabFTRot;
        internal System.Windows.Forms.Panel Panel1;
        internal System.Windows.Forms.Button BtnPCRight;
        internal System.Windows.Forms.Button BtnPCLeft;
        internal System.Windows.Forms.Label LabPCRot;
    }
}