namespace CrystalGrowth.AuxFunction.CCD
{
    partial class FrmImage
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
            this.LabFinalDia = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.LabFinalMeltGap = new System.Windows.Forms.Label();
            this.LabShortMeltGapPxl = new System.Windows.Forms.Label();
            this.LabYPos = new System.Windows.Forms.Label();
            this.LabRealDiaPixel = new System.Windows.Forms.Label();
            this.LabLongMeltGapPxl = new System.Windows.Forms.Label();
            this.LabMiddleMeltGapPxl = new System.Windows.Forms.Label();
            this.LabLaser = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LabMeltTemp = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.LblDraw2 = new System.Windows.Forms.Label();
            this.LblDraw1 = new System.Windows.Forms.Label();
            this.Timer2 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Timer1
            // 
            this.Timer1.Enabled = true;
            this.Timer1.Interval = 250;
            this.Timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // LabFinalDia
            // 
            this.LabFinalDia.BackColor = System.Drawing.Color.Black;
            this.LabFinalDia.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabFinalDia.ForeColor = System.Drawing.Color.White;
            this.LabFinalDia.Location = new System.Drawing.Point(93, 0);
            this.LabFinalDia.Name = "LabFinalDia";
            this.LabFinalDia.Size = new System.Drawing.Size(84, 20);
            this.LabFinalDia.TabIndex = 128;
            this.LabFinalDia.Text = "0.00";
            this.LabFinalDia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.Color.Black;
            this.Label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label2.ForeColor = System.Drawing.Color.White;
            this.Label2.Location = new System.Drawing.Point(149, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(95, 20);
            this.Label2.TabIndex = 129;
            this.Label2.Text = "液口距:";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.Color.Black;
            this.Label3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label3.ForeColor = System.Drawing.Color.IndianRed;
            this.Label3.Location = new System.Drawing.Point(159, 40);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(85, 20);
            this.Label3.TabIndex = 129;
            this.Label3.Text = "Y轴:";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LabFinalMeltGap
            // 
            this.LabFinalMeltGap.BackColor = System.Drawing.Color.Black;
            this.LabFinalMeltGap.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabFinalMeltGap.ForeColor = System.Drawing.Color.White;
            this.LabFinalMeltGap.Location = new System.Drawing.Point(241, 0);
            this.LabFinalMeltGap.Name = "LabFinalMeltGap";
            this.LabFinalMeltGap.Size = new System.Drawing.Size(65, 20);
            this.LabFinalMeltGap.TabIndex = 130;
            this.LabFinalMeltGap.Text = "0.0";
            this.LabFinalMeltGap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabShortMeltGapPxl
            // 
            this.LabShortMeltGapPxl.BackColor = System.Drawing.Color.Black;
            this.LabShortMeltGapPxl.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabShortMeltGapPxl.ForeColor = System.Drawing.Color.Red;
            this.LabShortMeltGapPxl.Location = new System.Drawing.Point(219, 20);
            this.LabShortMeltGapPxl.Name = "LabShortMeltGapPxl";
            this.LabShortMeltGapPxl.Size = new System.Drawing.Size(68, 20);
            this.LabShortMeltGapPxl.TabIndex = 130;
            this.LabShortMeltGapPxl.Text = "0.0";
            this.LabShortMeltGapPxl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabYPos
            // 
            this.LabYPos.BackColor = System.Drawing.Color.Black;
            this.LabYPos.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabYPos.ForeColor = System.Drawing.Color.IndianRed;
            this.LabYPos.Location = new System.Drawing.Point(241, 40);
            this.LabYPos.Name = "LabYPos";
            this.LabYPos.Size = new System.Drawing.Size(85, 20);
            this.LabYPos.TabIndex = 130;
            this.LabYPos.Text = "0.0";
            this.LabYPos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabRealDiaPixel
            // 
            this.LabRealDiaPixel.BackColor = System.Drawing.Color.Black;
            this.LabRealDiaPixel.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabRealDiaPixel.ForeColor = System.Drawing.Color.White;
            this.LabRealDiaPixel.Location = new System.Drawing.Point(93, 20);
            this.LabRealDiaPixel.Name = "LabRealDiaPixel";
            this.LabRealDiaPixel.Size = new System.Drawing.Size(128, 20);
            this.LabRealDiaPixel.TabIndex = 134;
            this.LabRealDiaPixel.Text = "0.0";
            this.LabRealDiaPixel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabLongMeltGapPxl
            // 
            this.LabLongMeltGapPxl.BackColor = System.Drawing.Color.Black;
            this.LabLongMeltGapPxl.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabLongMeltGapPxl.ForeColor = System.Drawing.Color.White;
            this.LabLongMeltGapPxl.Location = new System.Drawing.Point(348, 20);
            this.LabLongMeltGapPxl.Name = "LabLongMeltGapPxl";
            this.LabLongMeltGapPxl.Size = new System.Drawing.Size(65, 20);
            this.LabLongMeltGapPxl.TabIndex = 135;
            this.LabLongMeltGapPxl.Text = "0.0";
            this.LabLongMeltGapPxl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabMiddleMeltGapPxl
            // 
            this.LabMiddleMeltGapPxl.BackColor = System.Drawing.Color.Black;
            this.LabMiddleMeltGapPxl.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabMiddleMeltGapPxl.ForeColor = System.Drawing.Color.YellowGreen;
            this.LabMiddleMeltGapPxl.Location = new System.Drawing.Point(284, 20);
            this.LabMiddleMeltGapPxl.Name = "LabMiddleMeltGapPxl";
            this.LabMiddleMeltGapPxl.Size = new System.Drawing.Size(67, 20);
            this.LabMiddleMeltGapPxl.TabIndex = 135;
            this.LabMiddleMeltGapPxl.Text = "0.0";
            this.LabMiddleMeltGapPxl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LabLaser
            // 
            this.LabLaser.BackColor = System.Drawing.Color.Black;
            this.LabLaser.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabLaser.ForeColor = System.Drawing.Color.White;
            this.LabLaser.Location = new System.Drawing.Point(409, 0);
            this.LabLaser.Name = "LabLaser";
            this.LabLaser.Size = new System.Drawing.Size(65, 20);
            this.LabLaser.TabIndex = 138;
            this.LabLaser.Text = "0.0";
            this.LabLaser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.LabMeltTemp);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.LabLongMeltGapPxl);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.LabLaser);
            this.panel1.Controls.Add(this.LabMiddleMeltGapPxl);
            this.panel1.Controls.Add(this.LabFinalMeltGap);
            this.panel1.Controls.Add(this.LabShortMeltGapPxl);
            this.panel1.Controls.Add(this.Label2);
            this.panel1.Controls.Add(this.LabRealDiaPixel);
            this.panel1.Controls.Add(this.LabYPos);
            this.panel1.Controls.Add(this.LabFinalDia);
            this.panel1.Controls.Add(this.Label3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.LblDraw1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(650, 475);
            this.panel1.TabIndex = 139;
            // 
            // LabMeltTemp
            // 
            this.LabMeltTemp.BackColor = System.Drawing.Color.Black;
            this.LabMeltTemp.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LabMeltTemp.ForeColor = System.Drawing.Color.White;
            this.LabMeltTemp.Location = new System.Drawing.Point(93, 40);
            this.LabMeltTemp.Name = "LabMeltTemp";
            this.LabMeltTemp.Size = new System.Drawing.Size(68, 20);
            this.LabMeltTemp.TabIndex = 147;
            this.LabMeltTemp.Text = "0.0";
            this.LabMeltTemp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Black;
            this.label9.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(0, 40);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(95, 20);
            this.label9.TabIndex = 146;
            this.label9.Text = "液面温度:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Black;
            this.label4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(0, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 20);
            this.label4.TabIndex = 145;
            this.label4.Text = "直径像素:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 144;
            this.label1.Text = "实际直径:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Black;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(306, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 20);
            this.label5.TabIndex = 138;
            this.label5.Text = "灰度值：";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.LblDraw2);
            this.panel2.Location = new System.Drawing.Point(491, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(158, 115);
            this.panel2.TabIndex = 143;
            // 
            // LblDraw2
            // 
            this.LblDraw2.BackColor = System.Drawing.Color.Transparent;
            this.LblDraw2.Location = new System.Drawing.Point(95, 0);
            this.LblDraw2.Margin = new System.Windows.Forms.Padding(0);
            this.LblDraw2.Name = "LblDraw2";
            this.LblDraw2.Size = new System.Drawing.Size(59, 43);
            this.LblDraw2.TabIndex = 144;
            this.LblDraw2.Paint += new System.Windows.Forms.PaintEventHandler(this.LblDraw2_Paint);
            this.LblDraw2.DoubleClick += new System.EventHandler(this.LblDraw2_DoubleClick);
            this.LblDraw2.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.LblDraw2_MouseDoubleClick);
            this.LblDraw2.MouseLeave += new System.EventHandler(this.LblDraw2_MouseLeave);
            this.LblDraw2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LblDraw2_MouseMove);
            // 
            // LblDraw1
            // 
            this.LblDraw1.BackColor = System.Drawing.Color.Transparent;
            this.LblDraw1.Location = new System.Drawing.Point(545, 370);
            this.LblDraw1.Margin = new System.Windows.Forms.Padding(0);
            this.LblDraw1.Name = "LblDraw1";
            this.LblDraw1.Size = new System.Drawing.Size(100, 100);
            this.LblDraw1.TabIndex = 2;
            this.LblDraw1.Paint += new System.Windows.Forms.PaintEventHandler(this.LblDraw1_Paint);
            this.LblDraw1.DoubleClick += new System.EventHandler(this.LblDraw1_DoubleClick);
            this.LblDraw1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.LblDraw1_MouseDoubleClick);
            this.LblDraw1.MouseLeave += new System.EventHandler(this.LblDraw1_MouseLeave);
            this.LblDraw1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LblDraw1_MouseMove);
            // 
            // Timer2
            // 
            this.Timer2.Enabled = true;
            this.Timer2.Interval = 250;
            this.Timer2.Tick += new System.EventHandler(this.Timer2_Tick);
            // 
            // FrmImage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(650, 475);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmImage";
            this.Text = "FrmImage";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer Timer1;
        internal System.Windows.Forms.Label LabFinalDia;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label LabFinalMeltGap;
        internal System.Windows.Forms.Label LabShortMeltGapPxl;
        internal System.Windows.Forms.Label LabYPos;
        internal System.Windows.Forms.Label LabRealDiaPixel;
        internal System.Windows.Forms.Label LabLongMeltGapPxl;
        internal System.Windows.Forms.Label LabMiddleMeltGapPxl;
        internal System.Windows.Forms.Label LabLaser;
        private System.Windows.Forms.Label LblDraw1;
        internal System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Timer Timer2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label LblDraw2;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label LabMeltTemp;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.Label label5;
    }
}