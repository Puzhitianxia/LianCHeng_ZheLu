using CrystalGrowth.CrystalCtl;
using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.AuxFunction.CCD
{
    internal partial class FrmMeltGapLArea : Form
    {
        public static bool IsOpen = false;
        private bool LeftXSub = false;
        private bool LeftXAdd = false;
        private bool RightXSub = false;
        private bool RightXAdd = false;
        private bool LineYSub = false;
        private bool LineYAdd = false;
        public FrmMeltGapLArea()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
            //Load += Timer1_Tick;;
        }
        private void FrmMeltGapLArea_Load(object sender, EventArgs e)
        {
            ParasCam1.ReadOut();
            IsOpen = true;
        }
        private void FrmMeltGapLArea_FormClosed(object sender, FormClosedEventArgs e)
        {
            ParasCam1.ReadOut();
            IsOpen = false;
            Level.MeltGapLArea = false;
        }
        private void BtnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnSave))
            {
                ParasCam1.WriteIn();
                Record.WriteIn("CCD液口距保护区域扫描线左X", LabLeftXOffset.Text, "Yellow");
                Record.WriteIn("CCD液口距保护区域扫描线右X", LabRightXOffset.Text, "Yellow");
                Record.WriteIn("CCD液口距保护区域上扫描线Y", LabLineYOffset.Text, "Yellow");
                Record.WriteIn("CCD液口距保护区域阈值", LabThreshold.Text, "Yellow");
                MessageBox.Show("保存成功！".Trans());
            }
        }
        private void LabLeftXOffset_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm
            {
                Location = new Point(400, 130)
            };
            kf.ImportData(ref LabLeftXOffset, -ParasCam1.SeedCenterX, ParasCam1.MeltGapLongRightXOffset);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                ParasCam1.MeltGapLongLeftXOffset = Convert.ToInt32(LabLeftXOffset.Text);
                ParasCam1.MeltGapLongLeftX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongLeftXOffset;
            }
        }
        private void BtnLeftXOffsetSub_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.MeltGapLongLeftX > 2)
            {
                ParasCam1.MeltGapLongLeftXOffset -= 2;
                ParasCam1.MeltGapLongLeftX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongLeftXOffset;
                LeftXSub = true;
            }
        }
        private void BtnLeftXOffsetSub_MouseUp(object sender, MouseEventArgs e)
        {
            LeftXSub = false;
        }
        private void BtnLeftXOffsetAdd_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.MeltGapLongLeftX < ParasCam1.MeltGapLongRightX - 2)
            {
                ParasCam1.MeltGapLongLeftXOffset += 2;
                ParasCam1.MeltGapLongLeftX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongLeftXOffset;
                LeftXAdd = true;
            }
        }
        private void BtnLeftXOffsetAdd_MouseUp(object sender, MouseEventArgs e)
        {
            LeftXAdd = false;
        }
        private void LabRightXOffset_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm
            {
                Location = new Point(400, 130)
            };
            kf.ImportData(ref LabRightXOffset, ParasCam1.MeltGapLongLeftXOffset, ParasCam1.Width - ParasCam1.SeedCenterX);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                ParasCam1.MeltGapLongRightXOffset = Convert.ToInt32(LabRightXOffset.Text);
                ParasCam1.MeltGapLongRightX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongRightXOffset;
            }
        }
        private void BtnRightXOffsetSub_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.MeltGapLongRightX > ParasCam1.MeltGapLongLeftX + 2)
            {
                ParasCam1.MeltGapLongRightXOffset -= 2;
                ParasCam1.MeltGapLongRightX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongRightXOffset;
                RightXSub = true;
            }
        }
        private void BtnRightXOffsetSub_MouseUp(object sender, MouseEventArgs e)
        {
            RightXSub = false;
        }
        private void BtnRightXOffsetAdd_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.MeltGapLongRightX < ParasCam1.Width - 2)
            {
                ParasCam1.MeltGapLongRightXOffset += 2;
                ParasCam1.MeltGapLongRightX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongRightXOffset;
                RightXAdd = true;
            }
        }
        private void BtnRightXOffsetAdd_MouseUp(object sender, MouseEventArgs e)
        {
            RightXAdd = false;
        }
        private void LabLineYOffset_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm
            {
                Location = new Point(400, 130)
            };
            kf.ImportData(ref LabLineYOffset, -ParasCam1.SeedCenterY, ParasCam1.Height - ParasCam1.SeedCenterY - 50);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                ParasCam1.MeltGapLineYOffset = Convert.ToInt32(LabLineYOffset.Text);
                ParasCam1.MeltGapLineY = ParasCam1.SeedCenterY + ParasCam1.MeltGapLineYOffset;
            }
        }
        private void BtnLineYOffsetSub_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.MeltGapLineY > 2)
            {
                ParasCam1.MeltGapLineYOffset -= 2;
                ParasCam1.MeltGapLineY = ParasCam1.SeedCenterY + ParasCam1.MeltGapLineYOffset;
                LineYSub = true;
            }
        }
        private void BtnLineYOffsetSub_MouseUp(object sender, MouseEventArgs e)
        {
            LineYSub = false;
        }
        private void BtnLineYOffsetAdd_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.MeltGapLineY < ParasCam1.Height - 2)
            {
                ParasCam1.MeltGapLineYOffset += 2;
                ParasCam1.MeltGapLineY = ParasCam1.SeedCenterY + ParasCam1.MeltGapLineYOffset;
                LineYAdd = true;
            }
        }
        private void BtnLineYOffsetAdd_MouseUp(object sender, MouseEventArgs e)
        {
            LineYAdd = false;
        }
        private void LabThreshold_Click(object sender, EventArgs e)
        {
            if (Level.MeltGapLArea)
            {
                KeyForm kf = new KeyForm
                {
                    Location = new Point(400, 130)
                };
                kf.ImportData(ref LabThreshold, 0, 255);
                kf.ShowDialog();
                ParasCam1.MeltGapLongThreshold = Convert.ToInt32(LabThreshold.Text);
            }
            else
            {
                MessageBox.Show("无设定值修改权限，或已过期需要再次获取权限！".Trans());
            }
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (LeftXSub && ParasCam1.MeltGapLongLeftX > 2)
            {
                ParasCam1.MeltGapLongLeftXOffset -= 2;
                ParasCam1.MeltGapLongLeftX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongLeftXOffset;
            }
            else if (LeftXAdd && ParasCam1.MeltGapLongLeftX < ParasCam1.MeltGapLongRightX - 2)
            {
                ParasCam1.MeltGapLongLeftXOffset += 2;
                ParasCam1.MeltGapLongLeftX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongLeftXOffset;
            }
            else if (RightXSub && ParasCam1.MeltGapLongRightX > ParasCam1.MeltGapLongLeftX + 2)
            {
                ParasCam1.MeltGapLongRightXOffset -= 2;
                ParasCam1.MeltGapLongRightX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongRightXOffset;
            }
            else if (RightXAdd && ParasCam1.MeltGapLongRightX < ParasCam1.Width - 2)
            {
                ParasCam1.MeltGapLongRightXOffset += 2;
                ParasCam1.MeltGapLongRightX = ParasCam1.SeedCenterX + ParasCam1.MeltGapLongRightXOffset;
            }
            else if (LineYSub && ParasCam1.MeltGapLineY > 2)
            {
                ParasCam1.MeltGapLineYOffset -= 2;
                ParasCam1.MeltGapLineY = ParasCam1.SeedCenterY + ParasCam1.MeltGapLineYOffset;
            }
            else if (LineYAdd && ParasCam1.MeltGapLineY < ParasCam1.Height - 2)
            {
                ParasCam1.MeltGapLineYOffset += 2;
                ParasCam1.MeltGapLineY = ParasCam1.SeedCenterY + ParasCam1.MeltGapLineYOffset;
            }
            LabLeftXOffset.Text = ParasCam1.MeltGapLongLeftXOffset.ToString();
            LabRightXOffset.Text = ParasCam1.MeltGapLongRightXOffset.ToString();
            LabLineYOffset.Text = ParasCam1.MeltGapLineYOffset.ToString();
            LabThreshold.Text = ParasCam1.MeltGapLongThreshold.ToString();
            BtnSave.Enabled = PLC.ReadStatus[9] != 1;
        }
    }
}
