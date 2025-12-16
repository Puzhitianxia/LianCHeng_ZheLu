using CrystalGrowth.Unities;
using System;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmCoverOut : Form
    {
        public FrmCoverOut()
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
            LabCrysWeight.Text = Math.Round(PLC.ReadCalcValue[8], 2).ToString("f2");
            LabStatTime.Text = FrmMain.StateTime;
            LabRunTime.Text = FrmMain.RunTime;
        }
    }
}
