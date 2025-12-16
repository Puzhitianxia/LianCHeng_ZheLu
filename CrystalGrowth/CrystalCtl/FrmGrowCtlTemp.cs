using CrystalGrowth.AuxFunction.License;
using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmGrowCtlTemp : Form
    {
        public FrmGrowCtlTemp()
        {
            InitializeComponent();
            //Load += Timer1_Tick;;
            MultiLang.Change(Name, Controls);
        }
        private void FrmGrowCtlTemp_Load(object sender, EventArgs e)
        {
            BtnTune.BackColor = Color.Fuchsia;
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (PLC.Count == 2)
            {
                LabSP.Text = Math.Round(PLC.ReadValue[15], 1).ToString("f1");
                LabPV.Text = Math.Round(PLC.ReadValue[16], 1).ToString("f1");
                LabOut.Text = Math.Round(PLC.ReadValue[11], 1).ToString("f1");
                if (BtnTune.BackColor == Color.Fuchsia)
                {
                    LabIntegTxt.Visible = false;
                    LabIntegVal.Visible = false;
                    LabDifferTxt.Visible = false;
                    LabDifferVal.Visible = false;
                    LabGainVal.Text = Math.Round(PLC.ReadValue[17], 4).ToString("f4");
                    LabIntegVal.Text = Math.Round(PLC.ReadValue[18], 4).ToString("f4");
                    LabDifferVal.Text = Math.Round(PLC.ReadValue[19], 4).ToString("f4");
                }
                if (BtnLimit.BackColor == Color.Fuchsia)
                {
                    LabIntegTxt.Visible = true;
                    LabIntegVal.Visible = true;
                    LabDifferTxt.Visible = true;
                    LabDifferVal.Visible = true;
                    LabIntegVal.Text = Math.Round(PLC.ReadValue[13], 1).ToString("f1");
                    LabDifferVal.Text = Math.Round(PLC.ReadValue[14], 1).ToString("f1");
                }
                if (PLC.ReadStatus[1] == 1)
                {
                    BtnFixed.Visible = true;
                    BtnAuto.Visible = true;
                    LabSP.BackColor = PLC.ReadStatus[29] == 1 ? Color.White : Color.Gray;
                }
                else
                {
                    BtnFixed.Visible = false;
                    BtnAuto.Visible = false;
                    LabSP.BackColor = PLC.ReadStatus[3] == 1 ? Color.White : Color.Gray;
                }
                if (PLC.ReadStatus[29] == 1)
                {
                    BtnFixed.BackColor = Color.Red;
                    BtnAuto.BackColor = Color.Blue;
                }
                else
                {
                    BtnFixed.BackColor = Color.Blue;
                    BtnAuto.BackColor = Color.Red;
                }
                if (PLC.ReadStatus[3] == 1)
                {
                    BtnON.BackColor = Color.Red;
                    BtnOFF.BackColor = Color.Blue;
                }
                else
                {
                    BtnON.BackColor = Color.Blue;
                    BtnOFF.BackColor = Color.Red;
                }
                LabOut.BackColor = PLC.ReadStatus[3] == 1 || PLC.ReadStatus[5] == 1 ? Color.Gray : Color.White;
            }
        }
        private void BtnTune_Click(object sender, EventArgs e)
        {
            BtnTune.BackColor = Color.Fuchsia;
            BtnLimit.BackColor = Color.Blue;
            LabGainTxt.Visible = true;
            LabGainVal.Visible = true;
            LabDifferTxt.Text = "微分".Trans();
            LabIntegTxt.Text = "积分".Trans();
            LabIntegTxt.Visible = false;
            LabIntegVal.Visible = false;
            LabDifferTxt.Visible = false;
            LabDifferVal.Visible = false;
            LabGainVal.Text = Math.Round(PLC.ReadValue[17], 4).ToString("f4");
            LabIntegVal.Text = Math.Round(PLC.ReadValue[18], 4).ToString("f4");
            LabDifferVal.Text = Math.Round(PLC.ReadValue[19], 4).ToString("f4");
        }
        private void BtnLimit_Click(object sender, EventArgs e)
        {
            BtnTune.BackColor = Color.Blue;
            BtnLimit.BackColor = Color.Fuchsia;
            LabGainTxt.Visible = false;
            LabGainVal.Visible = false;
            LabDifferTxt.Text = "下限".Trans();
            LabIntegTxt.Text = "上限".Trans();
            LabIntegTxt.Visible = true;
            LabIntegVal.Visible = true;
            LabDifferTxt.Visible = true;
            LabDifferVal.Visible = true;
            LabIntegVal.Text = Math.Round(PLC.ReadValue[13], 1).ToString("f1");
            LabDifferVal.Text = Math.Round(PLC.ReadValue[14], 1).ToString("f1");
        }
        private void LabSP_Click(object sender, EventArgs e)
        {
            if (LabSP.BackColor == Color.White)
            {
                KeyForm kf = new KeyForm();
                kf.ImportData(ref LabSP, 0, 508);
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    PLC.SendFloat(33, 56, Convert.ToSingle(LabSP.Text));
                    if (PLC.ReadStatus[3] == 1)
                    {
                        Record.WriteIn("生长速度设定", LabSP.Text, "Yellow");
                    }
                }
            }
        }
        private void LabOut_Click(object sender, EventArgs e)
        {
            if (LabOut.BackColor == Color.White)
            {
                KeyForm kf = new KeyForm();
                kf.ImportData(ref LabOut, 0, 2000);
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    PLC.SendFloat(33, 40, Convert.ToSingle(LabOut.Text));
                    if (PLC.ReadStatus[5] == 1)
                    {
                        Record.WriteIn("热场温度设定", LabOut.Text, "Yellow");
                    }
                }
            }
        }
        private void LabGainVal_Click(object sender, EventArgs e)
        {
            if (LabGainVal.BackColor == Color.White)
            {
                KeyForm kf = new KeyForm();
                kf.ImportData(ref LabGainVal, 0, 200);
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    PLC.SendFloat(33, 64, Convert.ToSingle(LabGainVal.Text));
                    Record.WriteIn("生长控制增益", LabGainVal.Text, "Yellow");
                }
            }
        }
        private void LabDifferVal_Click(object sender, EventArgs e)
        {
            if (LabDifferVal.BackColor == Color.White)
            {
                KeyForm kf = new KeyForm();
                if (BtnTune.BackColor == Color.Fuchsia)
                {
                    kf.ImportData(ref LabDifferVal, 0, 100);
                }
                if (BtnLimit.BackColor == Color.Fuchsia)
                {
                    kf.ImportData(ref LabDifferVal, 0, 2000);
                }
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    if (BtnTune.BackColor == Color.Fuchsia)
                    {
                        PLC.SendFloat(33, 72, Convert.ToSingle(LabDifferVal.Text));
                        Record.WriteIn("生长控制微分", LabDifferVal.Text, "Yellow");
                    }
                    if (BtnLimit.BackColor == Color.Fuchsia)
                    {
                        PLC.SendFloat(33, 52, Convert.ToSingle(LabDifferVal.Text));
                        Record.WriteIn("生长控制微分", LabDifferVal.Text, "Yellow");
                    }
                }
            }
        }
        private void LabIntegVal_Click(object sender, EventArgs e)
        {
            if (LabIntegVal.BackColor == Color.White)
            {
                KeyForm kf = new KeyForm();
                if (BtnTune.BackColor == Color.Fuchsia)
                {
                    kf.ImportData(ref LabIntegVal, 0, 100);
                }
                if (BtnLimit.BackColor == Color.Fuchsia)
                {
                    kf.ImportData(ref LabIntegVal, 0, 2000);
                }
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    if (BtnTune.BackColor == Color.Fuchsia)
                    {
                        PLC.SendFloat(33, 68, Convert.ToSingle(LabIntegVal.Text));
                        Record.WriteIn("生长控制积分", LabIntegVal.Text, "Yellow");
                    }
                    if (BtnLimit.BackColor == Color.Fuchsia)
                    {
                        PLC.SendFloat(33, 48, Convert.ToSingle(LabIntegVal.Text));
                        Record.WriteIn("生长控制积分", LabIntegVal.Text, "Yellow");
                    }
                }
            }
        }
        private void BtnON_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[3] == 0 && License.IsRegist)
            {
                PLC.SendBit(30, 3, 1);
                Record.WriteIn("生长控制", "ON", "Yellow");
                BtnON.BackColor = Color.Red;
                BtnOFF.BackColor = Color.Blue;
                LabOut.BackColor = Color.Gray;
                if (PLC.ReadStatus[1] == 0)
                {
                    LabSP.BackColor = Color.White;
                }
            }
        }
        private void BtnOFF_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[3] == 1)
            {
                PLC.SendBit(30, 4, 1);
                Record.WriteIn("生长控制", "OFF", "Yellow");
                BtnON.BackColor = Color.Blue;
                BtnOFF.BackColor = Color.Red;
                LabOut.BackColor = Color.White;
                if (PLC.ReadStatus[1] == 0)
                {
                    LabSP.BackColor = Color.Gray;
                }
            }
        }
        private void BtnAuto_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 52, 1);
            Record.WriteIn("生长控制自动", "ON", "Yellow");
            BtnAuto.BackColor = Color.Red;
            BtnFixed.BackColor = Color.Blue;
            if (PLC.ReadStatus[1] == 1)
            {
                LabSP.BackColor = Color.Gray;
            }
        }
        private void BtnFixed_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 53, 1);
            Record.WriteIn("生长控制固定值", "ON", "Yellow");
            BtnAuto.BackColor = Color.Blue;
            BtnFixed.BackColor = Color.Red;
            if (PLC.ReadStatus[1] == 1)
            {
                LabSP.BackColor = Color.White;
            }
        }
    }
}
