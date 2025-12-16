using CrystalGrowth.Unities;
using System;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmNeckAck : Form
    {
        float LeftTime = 0;
        public FrmNeckAck()
        {
            InitializeComponent();
            //Load += Timer1_Tick;;
            MultiLang.Change(Name, Controls);
        }
        private void BtnContinue_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnContinue))
            {
                PLC.SendBit(30, 178, 1);
                Record.WriteIn("引晶拉速进入放肩确认", "页面手动关闭", "Yellow");
                Close();
            }
        }
        private void BtnPullOut_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnContinue))
            {
                Record.WriteIn("引晶拉速提出确认", "页面手动关闭", "Yellow");
                Close();
            }
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            LeftTime = 60 - PLC.ReadValue[139];
            if (LeftTime > 0)
            {
                LabTotalSpeed.Text = Math.Round(PLC.ReadValue[107], 1).ToString("f1");
                LabTailSpeed.Text = Math.Round(PLC.ReadAnalogValue[45], 1).ToString("f1");
                LabTimeout.Text = LeftTime.TimeToStr();
            }
            if (PLC.StatusAlarm[463] == 0) { Close(); }
        }
    }
}
