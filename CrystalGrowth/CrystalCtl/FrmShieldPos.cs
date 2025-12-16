using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmShieldPos : Form
    {
        public FrmShieldPos()
        {
            InitializeComponent();
            //Load += Timer1_Tick;;
            MultiLang.Change(Name, Controls);
        }
        private void FrmShieldPos_Load(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[27] == 0)
            {
                PLC.SendFloat(33, 236, PLC.ReadValue[61]);
            }
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (PLC.Count == 2)
            {
                LabSP.Text = Math.Round(PLC.ReadValue[60], 1).ToString("f1");
                LabPV.Text = Math.Round(PLC.ReadValue[61], 1).ToString("f1");
                //LabShieldActTorque.Text = Math.Round(PLC.ReadValue[92], 1).ToString("f1");
                if (PLC.ReadStatus[26] == 1)
                {
                    BtnManu.BackColor = Color.Red;
                    BtnAuto.BackColor = Color.Blue;
                    if (PLC.ReadStatus[27] == 1)
                    {
                        BtnShieldUp.Enabled = false;
                        BtnShieldDown.Enabled = false;
                    }
                    else
                    {
                        BtnShieldDown.Enabled = PLC.ReadStatus[77] != 1;
                        BtnShieldUp.Enabled = PLC.ReadStatus[78] != 1;
                    }
                    BtnLoc.Enabled = PLC.ReadStatus[1] != 1 && (PLC.ReadStatus[27] != 0 || PLC.ReadStatus[77] != 1 && PLC.ReadStatus[78] != 1);
                    LabSP.BackColor = PLC.ReadStatus[27] == 1 || PLC.ReadStatus[1] == 1 || PLC.ReadStatus[77] == 1 || PLC.ReadStatus[78] == 1 ? Color.Gray : Color.White;
                    BtnBoxCtl.Enabled = PLC.ReadStatus[77] != 1 && PLC.ReadStatus[78] != 1;
                }
                else
                {
                    BtnManu.BackColor = Color.Blue;
                    BtnAuto.BackColor = Color.Red;
                    BtnLoc.Enabled = false;
                    BtnShieldUp.Enabled = false;
                    BtnShieldDown.Enabled = false;
                    BtnBoxCtl.Enabled = false;
                    LabSP.BackColor = Color.Gray;
                }
                BtnLoc.BackColor = PLC.ReadStatus[27] == 1 ? Color.Red : Color.Blue;
                BtnShieldUp.BackColor = PLC.ReadStatus[77] == 1 ? Color.Red : Color.Blue;
                BtnShieldDown.BackColor = PLC.ReadStatus[78] == 1 ? Color.Red : Color.Blue;
                BtnBoxCtl.BackColor = PLC.ReadStatus[76] == 1 ? Color.Red : Color.Blue;
                BtnForce.Visible = PLC.ReadStatus[73] == 1;
                BtnForce.BackColor = PLC.ReadStatus[74] == 1 ? Color.Red : Color.Blue;
                //手柄控制显示            
                BtnBoxCtl.Visible = PLC.ReadStatus[1] != 1 || PLC.ReadValue[1] == 8;
            }
        }
        private void LabSP_Click(object sender, EventArgs e)
        {
            if (LabSP.BackColor == Color.White)
            {
                KeyForm kf = new KeyForm();
                kf.ImportData(ref LabSP, -500, 500);
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    PLC.SendFloat(33, 236, Convert.ToSingle(LabSP.Text));
                    Record.WriteIn("热屏位置目标位置", LabSP.Text, "Yellow");
                }
            }
        }
        private void BtnManu_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 36, 1);
            Record.WriteIn("热屏位置手动", "ON", "Yellow");
            BtnManu.BackColor = Color.Red;
            BtnAuto.BackColor = Color.Blue;
            BtnShieldUp.Enabled = true;
            BtnShieldDown.Enabled = true;
            BtnBoxCtl.Enabled = true;
            if (PLC.ReadStatus[1] == 0)
            {
                BtnLoc.Enabled = true;
            }
            if (PLC.ReadStatus[27] == 0 && PLC.ReadStatus[1] == 0)
            {
                LabSP.BackColor = Color.White;
            }
        }
        private void BtnAuto_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 37, 1);
            Record.WriteIn("热屏位置自动", "ON", "Yellow");
            BtnManu.BackColor = Color.Blue;
            BtnAuto.BackColor = Color.Red;
            BtnLoc.Enabled = false;
            BtnShieldUp.Enabled = false;
            BtnShieldDown.Enabled = false;
            BtnBoxCtl.Enabled = false;
            LabSP.BackColor = Color.Gray;
        }
        private void BtnLoc_Click(object sender, EventArgs e)
        {
            if (PLC.ReadValue[1] == 0.0)
            {
                PLC.SendBit(30, 38, 1);
                if (PLC.ReadStatus[27] == 1)
                {
                    Record.WriteIn("热屏位置定位", "OFF", "Yellow");
                }
                else
                {
                    Record.WriteIn("热屏位置定位", "ON", "Yellow");
                }
            }
            else
            {
                BtnLoc.Enabled = false;
            }
            if (BtnLoc.BackColor == Color.Red)
            {
                BtnLoc.BackColor = Color.Blue;
                LabSP.BackColor = Color.White;
                BtnShieldUp.Enabled = true;
                BtnShieldDown.Enabled = true;
                BtnBoxCtl.Enabled = true;
            }
            else
            {
                BtnLoc.BackColor = Color.Red;
                LabSP.BackColor = Color.Gray;
                BtnShieldUp.Enabled = false;
                BtnShieldDown.Enabled = false;
                BtnBoxCtl.Enabled = false;
            }
        }
        private void BtnShieldUp_MouseDown(object sender, MouseEventArgs e)
        {
            PLC.SendBit(30, 102, 1);
            Record.WriteIn("热屏位置提升按下", "ON", "Yellow");
            BtnShieldUp.BackColor = Color.Red;
            LabSP.BackColor = Color.Gray;
            BtnLoc.Enabled = false;
            BtnShieldDown.Enabled = false;
            BtnBoxCtl.Enabled = false;
        }
        private void BtnShieldUp_MouseUp(object sender, MouseEventArgs e)
        {
            PLC.SendBit(30, 103, 1);
            Record.WriteIn("热屏位置提升松开", "ON", "Yellow");
            BtnShieldUp.BackColor = Color.Blue;
            LabSP.BackColor = Color.White;
            BtnLoc.Enabled = true;
            BtnShieldDown.Enabled = true;
            BtnBoxCtl.Enabled = true;
        }
        private void BtnShieldUp_MouseLeave(object sender, EventArgs e)
        {
            PLC.SendBit(30, 103, 1);
            Record.WriteIn("热屏位置提升离开", "ON", "Yellow");
            BtnShieldUp.BackColor = Color.Blue;
            LabSP.BackColor = Color.White;
            BtnLoc.Enabled = true;
            BtnShieldDown.Enabled = true;
            BtnBoxCtl.Enabled = true;
        }
        private void BtnShieldDown_MouseDown(object sender, MouseEventArgs e)
        {
            PLC.SendBit(30, 104, 1);
            Record.WriteIn("热屏位置下降按下", "ON", "Yellow");
            BtnShieldDown.BackColor = Color.Red;
            LabSP.BackColor = Color.Gray;
            BtnLoc.Enabled = false;
            BtnShieldUp.Enabled = false;
            BtnBoxCtl.Enabled = false;
        }
        private void BtnShieldDown_MouseUp(object sender, MouseEventArgs e)
        {
            PLC.SendBit(30, 105, 1);
            Record.WriteIn("热屏位置下降松开", "ON", "Yellow");
            BtnShieldDown.BackColor = Color.Blue;
            LabSP.BackColor = Color.White;
            BtnLoc.Enabled = true;
            BtnShieldUp.Enabled = true;
            BtnBoxCtl.Enabled = true;
        }
        private void BtnShieldDown_MouseLeave(object sender, EventArgs e)
        {
            PLC.SendBit(30, 105, 1);
            Record.WriteIn("热屏位置下降离开", "ON", "Yellow");
            BtnShieldDown.BackColor = Color.Blue;
            LabSP.BackColor = Color.White;
            BtnLoc.Enabled = true;
            BtnShieldUp.Enabled = true;
            BtnBoxCtl.Enabled = true;
        }
        private void BtnForce_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 99, 1);
            Record.WriteIn("热屏位置强制升降", "ON", "Yellow");
            BtnForce.BackColor = BtnForce.BackColor == Color.Red ? Color.Blue : Color.Red;
        }
        private void BtnBoxCtl_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 101, 1);
            Record.WriteIn("热屏位置手柄控制", "ON", "Yellow");
            BtnBoxCtl.BackColor = BtnBoxCtl.BackColor == Color.Red ? Color.Blue : Color.Red;
        }
    }
}
