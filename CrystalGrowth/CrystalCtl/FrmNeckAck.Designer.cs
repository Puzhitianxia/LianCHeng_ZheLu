namespace CrystalGrowth.CrystalCtl
{
    partial class FrmNeckAck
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
            this.LabTailSpeed = new System.Windows.Forms.Label();
            this.LabTotalSpeed = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.BtnPullOut = new System.Windows.Forms.Button();
            this.BtnContinue = new System.Windows.Forms.Button();
            this.LabTimeout = new System.Windows.Forms.Label();
            this.Timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // LabTailSpeed
            // 
            this.LabTailSpeed.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabTailSpeed.ForeColor = System.Drawing.Color.Black;
            this.LabTailSpeed.Location = new System.Drawing.Point(195, 117);
            this.LabTailSpeed.Name = "LabTailSpeed";
            this.LabTailSpeed.Size = new System.Drawing.Size(114, 24);
            this.LabTailSpeed.TabIndex = 150;
            this.LabTailSpeed.Text = "0";
            this.LabTailSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LabTotalSpeed
            // 
            this.LabTotalSpeed.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabTotalSpeed.ForeColor = System.Drawing.Color.Black;
            this.LabTotalSpeed.Location = new System.Drawing.Point(195, 71);
            this.LabTotalSpeed.Name = "LabTotalSpeed";
            this.LabTotalSpeed.Size = new System.Drawing.Size(114, 24);
            this.LabTotalSpeed.TabIndex = 149;
            this.LabTotalSpeed.Text = "0";
            this.LabTotalSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label4.ForeColor = System.Drawing.Color.Black;
            this.Label4.Location = new System.Drawing.Point(41, 117);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(164, 21);
            this.Label4.TabIndex = 147;
            this.Label4.Text = "引晶后段拉速：";
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label3.ForeColor = System.Drawing.Color.Black;
            this.Label3.Location = new System.Drawing.Point(41, 71);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(164, 21);
            this.Label3.TabIndex = 146;
            this.Label3.Text = "引晶整段拉速：";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label1.ForeColor = System.Drawing.Color.Black;
            this.Label1.Location = new System.Drawing.Point(74, 25);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(98, 21);
            this.Label1.TabIndex = 145;
            this.Label1.Text = "倒计时：";
            // 
            // BtnPullOut
            // 
            this.BtnPullOut.BackColor = System.Drawing.Color.Blue;
            this.BtnPullOut.FlatAppearance.BorderSize = 0;
            this.BtnPullOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPullOut.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnPullOut.ForeColor = System.Drawing.Color.White;
            this.BtnPullOut.Location = new System.Drawing.Point(219, 172);
            this.BtnPullOut.Name = "BtnPullOut";
            this.BtnPullOut.Size = new System.Drawing.Size(107, 59);
            this.BtnPullOut.TabIndex = 144;
            this.BtnPullOut.Text = "提出";
            this.BtnPullOut.UseVisualStyleBackColor = false;
            this.BtnPullOut.Click += new System.EventHandler(this.BtnPullOut_Click);
            // 
            // BtnContinue
            // 
            this.BtnContinue.BackColor = System.Drawing.Color.Blue;
            this.BtnContinue.FlatAppearance.BorderSize = 0;
            this.BtnContinue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnContinue.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.BtnContinue.ForeColor = System.Drawing.Color.White;
            this.BtnContinue.Location = new System.Drawing.Point(45, 172);
            this.BtnContinue.Name = "BtnContinue";
            this.BtnContinue.Size = new System.Drawing.Size(107, 59);
            this.BtnContinue.TabIndex = 143;
            this.BtnContinue.Text = "进入放肩";
            this.BtnContinue.UseVisualStyleBackColor = false;
            this.BtnContinue.Click += new System.EventHandler(this.BtnContinue_Click);
            // 
            // LabTimeout
            // 
            this.LabTimeout.AutoSize = true;
            this.LabTimeout.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabTimeout.ForeColor = System.Drawing.Color.Black;
            this.LabTimeout.Location = new System.Drawing.Point(195, 25);
            this.LabTimeout.Name = "LabTimeout";
            this.LabTimeout.Size = new System.Drawing.Size(106, 21);
            this.LabTimeout.TabIndex = 148;
            this.LabTimeout.Text = "00:00:00";
            this.LabTimeout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 500;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // FrmNeckAck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 261);
            this.ControlBox = false;
            this.Controls.Add(this.LabTailSpeed);
            this.Controls.Add(this.LabTotalSpeed);
            this.Controls.Add(this.LabTimeout);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.BtnPullOut);
            this.Controls.Add(this.BtnContinue);
            this.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmNeckAck";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "引晶拉速确认";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label LabTailSpeed;
        internal System.Windows.Forms.Label LabTotalSpeed;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Button BtnPullOut;
        internal System.Windows.Forms.Button BtnContinue;
        internal System.Windows.Forms.Label LabTimeout;
        private System.Windows.Forms.Timer Timer1;
    }
}