using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmTubeIn : Form
    {
        public FrmTubeIn()
        {
            InitializeComponent();
            //Load += Timer1_Tick;;
            MultiLang.Change(Name, Controls);
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            LabSeedTrv.Text = Math.Round(PLC.ReadAnalogValue[35], 1).ToString("f1");
            LabPCPress.Text = Math.Round(PLC.ReadAnalogValue[7], 1).ToString("f1");
            LabFTPress.Text = PLC.ReadAnalogValue[5] < 100 ? Math.Round(PLC.ReadAnalogValue[5], 1).ToString("f1") : "---";
            LabGasFlow.Text = Math.Round(PLC.ReadAnalogValue[1], 1).ToString("f1");
            LabStatTime.Text = FrmMain.StateTime;
            LabRunTime.Text = FrmMain.RunTime;
        }

        private void FrmTubeIn_DoubleClick(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmTubeInData ftda = new FrmTubeInData();
            FrmSwitch.Open(ftda, 30, new Point(0, 200), new Size(520, 494));
            ftda.Show();
            FrmSwitch.LastForm = ftda;
        }
    }
}