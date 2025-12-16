using CrystalGrowth.CrystalCtl;
using CrystalGrowth.Unities;
using NPOI.SS.Formula.Functions;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.GasVacuum
{
    internal partial class FrmGasVacuum : Form
    {
        //double tempFTPress = 0;
        //double tempPCPress = 0;
        ValvePic Valve;
        public FrmGasVacuum()
        {
            InitializeComponent();
            Valve = new ValvePic();
            //Load += Timer1_Tick;;
            MultiLang.Change(Name, Controls);
        }
        private void FrmGasVacuum_FormClosed(object sender, FormClosedEventArgs e)
        {
            Valve.Dispose();
            Valve = null;
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (PLC.Count == 2)
            {
                LabNeedlePV.Text = Math.Round(PLC.ReadAnalogValue[47], 1).ToString("f1");
                LabNeedleSP.Text = Math.Round(PLC.ReadValue[90], 1).ToString("f1");

                LabGasFlowPV.Text = Math.Round(PLC.ReadAnalogValue[1], 1).ToString("f1");
                LabThrotPV.Text = Math.Round(PLC.ReadAnalogValue[6], 1).ToString("f1");

                if (PLC.ReadAnalogValue[4] < 1000)
                {
                    LabFTLowPress.Text = Math.Round(PLC.ReadAnalogValue[4], 1).ToString("f1");
                }
                else
                {
                    LabFTLowPress.Text = "---";
                }

                if (PLC.ReadAnalogValue[5] < 100)
                {
                    LabFTPress.Text = Math.Round(PLC.ReadAnalogValue[5], 1).ToString("f1");
                }
                else
                {
                    LabFTPress.Text = "---";
                }
                LabPCPress.Text = Math.Round(PLC.ReadAnalogValue[7], 1).ToString("f1");
                LabGasFlowSP.Text = Math.Round(PLC.ReadValue[62], 1).ToString("f1");
                LabThrotSP.Text = Math.Round(PLC.ReadValue[46], 1).ToString("f1");
                LabFastPress.Text = Math.Round(PLC.ReadValue[66], 1).ToString("f1");

                if (PLC.ReadStatus[1] == 0)
                {
                    LabFastPress.BackColor = Color.White;
                }
                else
                {
                    LabFastPress.BackColor = Color.Gray;
                }
                if (PLC.ReadStatus[60] == 0)
                {
                    LabThrotPVTxt.Text = "节流阀开度(%)".Trans();
                    LabThrotSPTxt.Text = "节流阀开度设定".Trans();
                }
                else
                {
                    LabThrotPVTxt.Text = "干泵频率(%)".Trans();
                    LabThrotSPTxt.Text = "干泵频率设定".Trans();
                }

                if (PLC.ReadStatusIn[36] == 1)
                {
                    BtnIsoOpen.BackColor = Color.Red;
                }
                else
                {
                    BtnIsoOpen.BackColor = Color.Blue;
                }
                if (PLC.ReadStatusIn[34] == 1)
                {
                    BtnIsoClose.BackColor = Color.Red;
                }
                else
                {
                    BtnIsoClose.BackColor = Color.Blue;
                }

                if (PLC.ReadStatusIn[34] == 1)
                {
                    BtnIsoValve.BackColor = Color.Red;
                }
                else if (PLC.ReadStatusIn[36] == 1)
                {
                    BtnIsoValve.BackColor = Color.Lime;
                }
                else
                {
                    BtnIsoValve.BackColor = Color.Yellow;
                }

                if (PLC.ReadStatus[1] == 1)
                {
                    PicUpGas.Image = PLC.ReadStatusOut[14] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                    PicDownGas.Image = PLC.ReadStatusOut[13] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                    Pic1Torr.Image = PLC.ReadStatusOut[24] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                    PicUpFast.Image = PLC.ReadStatusOut[19] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                    PicPCVal.Image = PLC.ReadStatusOut[10] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                    PicFTVal.Image = PLC.ReadStatusOut[9] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                    PicNeedle.Image = PLC.ReadStatusOut[26] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                    PicFlowMeter.Image = PLC.ReadStatusOut[27] == 1 ? Valve.AutoOpen : Valve.AutoClose;
                }
                else
                {
                    PicUpGas.Image = PLC.ReadStatusOut[14] == 1 ? Valve.Open : Valve.Close;
                    PicDownGas.Image = PLC.ReadStatusOut[13] == 1 ? Valve.Open : Valve.Close;
                    Pic1Torr.Image = PLC.ReadStatusOut[24] == 1 ? Valve.Open : Valve.Close;
                    PicUpFast.Image = PLC.ReadStatusOut[19] == 1 ? Valve.Open : Valve.Close;
                    PicPCVal.Image = PLC.ReadStatusOut[10] == 1 ? Valve.Open : Valve.Close;
                    PicFTVal.Image = PLC.ReadStatusOut[9] == 1 ? Valve.Open : Valve.Close;
                    PicNeedle.Image = PLC.ReadStatusOut[26] == 1 ? Valve.Open : Valve.Close;
                    PicFlowMeter.Image = PLC.ReadStatusOut[27] == 1 ? Valve.Open : Valve.Close;
                }
                PicPumpMain.Image = PLC.ReadStatusIn[15] == 1 ? Valve.PumpOn : Valve.PumpOff;
                PicPumpAuxiliary.Image = PLC.ReadStatusIn[16] == 1 ? Valve.PumpOn : Valve.PumpOff;
            }
        }
        private void LabGasFlowSP_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm();
            kf.ImportData(ref LabGasFlowSP, 0, 200);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                PLC.SendFloat(33, 244, Convert.ToSingle(LabGasFlowSP.Text));
                Record.WriteIn("氩气流量设定", LabGasFlowSP.Text, "Yellow");
            }
        }
        private void LabThrotSP_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm();
            kf.ImportData(ref LabThrotSP, 0, 100);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                PLC.SendFloat(33, 180, Convert.ToSingle(LabThrotSP.Text));
                if (PLC.ReadStatus[60] == 0)
                {
                    Record.WriteIn("节流阀开度设定", LabThrotSP.Text, "Yellow");
                }
                else
                {
                    Record.WriteIn("主泵频率设定", LabThrotSP.Text, "Yellow");
                }
            }
        }
        private void LabFastPress_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm();
            kf.ImportData(ref LabFastPress, 0, 1000);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                PLC.SendFloat(33, 260, Convert.ToSingle(LabFastPress.Text));
                Record.WriteIn("快充压力设定", LabFastPress.Text, "Yellow");
            }
        }
        private void PicUpGas_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[14] == 1)
                {
                    PLC.SendBit(30, 40, 1);
                    Record.WriteIn("上氩气阀", "OFF", "Yellow");
                    PicUpGas.Image = Valve.Close;
                }
                else
                {
                    PLC.SendBit(30, 39, 1);
                    Record.WriteIn("上氩气阀", "ON", "Yellow");
                    PicUpGas.Image = Valve.Open;
                }
            }
        }
        private void PicUpFast_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[19] == 1)
                {
                    PicUpFast.Image = Valve.Close;
                    PLC.SendBit(30, 98, 1);
                    Record.WriteIn("快充阀", "OFF", "Yellow");
                }
                else
                {
                    PicUpFast.Image = Valve.Open;
                    PLC.SendBit(30, 97, 1);
                    Record.WriteIn("快充阀", "ON", "Yellow");
                }
            }
        }
        private void PicDownGas_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[13] == 1)
                {
                    PicDownGas.Image = Valve.Close;
                    PLC.SendBit(30, 44, 1);
                    Record.WriteIn("下氩气阀", "OFF", "Yellow");
                }
                else
                {
                    PicDownGas.Image = Valve.Open;
                    PLC.SendBit(30, 43, 1);
                    Record.WriteIn("下氩气阀", "ON", "Yellow");
                }
            }
        }
        private void Pic1Torr_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[24] == 1)
                {
                    Pic1Torr.Image = Valve.Close;
                    PLC.SendBit(30, 138, 1);
                    Record.WriteIn("保护阀", "OFF", "Yellow");
                }
                else
                {
                    Pic1Torr.Image = Valve.Open;
                    PLC.SendBit(30, 137, 1);
                    Record.WriteIn("保护阀", "ON", "Yellow");
                }
            }
        }
        private void PicPCVal_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[10] == 1)
                {
                    PicPCVal.Image = Valve.Close;
                    PLC.SendBit(30, 46, 1);
                    Record.WriteIn("副真空阀", "OFF", "Yellow");
                }
                else
                {
                    PicPCVal.Image = Valve.Open;
                    PLC.SendBit(30, 45, 1);
                    Record.WriteIn("副真空阀", "ON", "Yellow");
                }
            }
        }
        private void PicFTVal_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[9] == 1)
                {
                    PicFTVal.Image = Valve.Close;
                    PLC.SendBit(30, 48, 1);
                    Record.WriteIn("主真空阀", "OFF", "Yellow");
                }
                else
                {
                    PicFTVal.Image = Valve.Open;
                    PLC.SendBit(30, 47, 1);
                    Record.WriteIn("主真空阀", "ON", "Yellow");
                }
            }
        }
        private void PicFlowMeter_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[27] == 1)
                {
                    PicFlowMeter.Image = Valve.Close;
                    PLC.SendBit(30, 132, 1);
                    Record.WriteIn("浮子流量计阀", "OFF", "Yellow");
                }
                else
                {
                    PicFlowMeter.Image = Valve.Open;
                    PLC.SendBit(30, 131, 1);
                    Record.WriteIn("浮子流量计阀", "ON", "Yellow");
                }
            }
        }
        private void BtnIsoOpen_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnIsoOpen))
            {
                PLC.SendBit(30, 49, 1);
                Record.WriteIn("隔离阀", "ON", "Yellow");
                Record.WriteIn("   晶体位置", Math.Round(PLC.ReadAnalogValue[35], 1).ToString("f1"), "Yellow");
            }
        }
        private void BtnIsoClose_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnIsoClose))
            {
                PLC.SendBit(30, 60, 1);
                Record.WriteIn("隔离阀", "OFF", "Yellow");
                Record.WriteIn("   晶体位置", Math.Round(PLC.ReadAnalogValue[35], 1).ToString("f1"), "Yellow");
            }
        }

        private void PicNeedle_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[1] == 0)
            {
                if (PLC.ReadStatusOut[29] == 1)
                {
                    PicNeedle.Image = Valve.Close;
                    PLC.SendBit(30, 129, 1);
                    Record.WriteIn("电动针阀", "OFF", "Yellow");
                }
                else
                {
                    PicNeedle.Image = Valve.Open;
                    PLC.SendBit(30, 128, 1);
                    Record.WriteIn("电动针阀", "ON", "Yellow");
                }
            }
        }

        private void LabNeedleSP_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm();
            kf.ImportData(ref LabNeedleSP, 0, 200);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                PLC.SendFloat(33, 356, Convert.ToSingle(LabNeedleSP.Text));
                Record.WriteIn("电动针阀开度设定", LabNeedleSP.Text, "Yellow");
            }
        }
    }
}
