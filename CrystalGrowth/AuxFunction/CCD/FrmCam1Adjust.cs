using CrystalGrowth.CrystalCtl;
using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.AuxFunction.CCD
{
    internal partial class FrmCam1Adjust : Form
    {
        private bool CenterXAdd = false;
        private bool CenterXSub = false;
        private bool CenterYAdd = false;
        private bool CenterYSub = false;
        public FrmCam1Adjust()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
            //Load += Timer1_Tick;;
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
                DualCam.SetExpoTime1(DualCam.SelectCam, ParasCam1.ExpoTime);
                Record.WriteIn("CCD相机1中心点X", LabCenterX.Text, "Yellow");
                Record.WriteIn("CCD相机1中心点Y", LabCenterY.Text, "Yellow");
                Record.WriteIn("CCD相机1曝光时间", LabExposure.Text, "Yellow");
                Record.WriteIn("CCD相机1调温灰度", LabMeltLevelCheckVal.Text, "Yellow");
                MessageBox.Show("保存成功！".Trans());
            }
        }
        private void LabCenterX_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm
            {
                Location = new Point(400, 130)
            };
            kf.ImportData(ref LabCenterX, 0, ParasCam1.Width);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                ParasCam1.SeedCenterX = Convert.ToInt32(LabCenterX.Text);
            }
        }
        private void BtnCenterXR_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.SeedCenterX < ParasCam1.Width - 2)
            {
                ParasCam1.SeedCenterX += 2;
                CenterXAdd = true;
            }
        }
        private void BtnCenterXR_MouseUp(object sender, MouseEventArgs e)
        {
            CenterXAdd = false;
        }
        private void BtnCenterXL_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.SeedCenterX > 2)
            {
                ParasCam1.SeedCenterX -= 2;
                CenterXSub = true;
            }
        }
        private void BtnCenterXL_MouseUp(object sender, MouseEventArgs e)
        {
            CenterXSub = false;
        }
        private void LabCenterY_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm
            {
                Location = new Point(400, 130)
            };
            kf.ImportData(ref LabCenterY, 0, ParasCam1.Height);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                ParasCam1.SeedCenterY = Convert.ToInt32(LabCenterY.Text);
            }
        }
        private void BtnCenterYUp_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.SeedCenterY > 2)
            {
                ParasCam1.SeedCenterY -= 2;
                CenterYSub = true;
            }
        }
        private void BtnCenterYUp_MouseUp(object sender, MouseEventArgs e)
        {
            CenterYSub = false;
        }
        private void BtnCenterYDown_MouseDown(object sender, MouseEventArgs e)
        {
            if (ParasCam1.SeedCenterY < ParasCam1.Height - 2)
            {
                ParasCam1.SeedCenterY += 2;
                CenterYAdd = true;
            }
        }
        private void BtnCenterYDown_MouseUp(object sender, MouseEventArgs e)
        {
            CenterYAdd = false;
        }
        private void LabExposure_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm
            {
                Location = new Point(400, 130)
            };
            kf.ImportData(ref LabExposure, 100, 50000);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                ParasCam1.ExpoTime = Convert.ToInt32(LabExposure.Text);
                DualCam.SetExpoTime1(DualCam.SelectCam, ParasCam1.ExpoTime);
            }
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            LabCenterX.Text = ParasCam1.SeedCenterX.ToString();
            LabCenterY.Text = ParasCam1.SeedCenterY.ToString();
            LabExposure.Text = ParasCam1.ExpoTime.ToString();
            if (CenterXAdd && ParasCam1.SeedCenterX < ParasCam1.Width - 2)
            {
                ParasCam1.SeedCenterX += 2;
            }
            if (CenterXSub && ParasCam1.SeedCenterX > 2)
            {
                ParasCam1.SeedCenterX -= 2;
            }
            if (CenterYAdd && ParasCam1.SeedCenterY < ParasCam1.Height - 2)
            {
                ParasCam1.SeedCenterY += 2;
            }
            if (CenterYSub && ParasCam1.SeedCenterY > 2)
            {
                ParasCam1.SeedCenterY -= 2;
            }
            if (Convert.ToSingle(LabMeltLevelCheckVal.Text) - 0.5 < Math.Round(IgAlgo1.BrightRTimeValue, 1))
            {
                LabMeltLevelH.BackColor = Color.Red;
                LabMeltLevelL.BackColor = Color.White;
                LabMeltLevelM.BackColor = Color.White;
            }
            else if (Convert.ToSingle(LabMeltLevelCheckVal.Text) + 0.5 > Math.Round(IgAlgo1.BrightRTimeValue, 1))
            {
                LabMeltLevelH.BackColor = Color.White;
                LabMeltLevelL.BackColor = Color.Red;
                LabMeltLevelM.BackColor = Color.White;
            }
            else
            {
                LabMeltLevelH.BackColor = Color.White;
                LabMeltLevelL.BackColor = Color.White;
                LabMeltLevelM.BackColor = Color.Green;
            }
        }
        private void LabMeltLevelCheckVal_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm
            {
                Location = new Point(400, 130)
            };
            kf.ImportData(ref LabMeltLevelCheckVal, 0, 255);
            kf.ShowDialog();
        }
        private void FrmCam1Adjust_Load(object sender, EventArgs e)
        {
            ParasCam1.ReadOut();
        }
        private void FrmCam1Adjust_FormClosed(object sender, FormClosedEventArgs e)
        {
            ParasCam1.ReadOut();
            DualCam.SetExpoTime1(DualCam.SelectCam, ParasCam1.ExpoTime);
        }
    }
}
