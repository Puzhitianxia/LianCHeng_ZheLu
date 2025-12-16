using CrystalGrowth.CrystalCtl;
using CrystalGrowth.Unities;
using System;
using System.Windows.Forms;

namespace CrystalGrowth.AuxFunction.Calibration
{
    internal partial class FrmCameraPos : Form
    {
        public FrmCameraPos()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
            ////Load += Timer1_Tick;;
        }
        private void FrmCameraPos_Load(object sender, EventArgs e)
        {
            LabDateTime.Text = Calibrate.ReadTime(5);
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            LabCCDCable.Text = PLC.ReadCalibValue[7].ToString("F1");
            LabCCDHtr.Text = PLC.ReadCalibValue[8].ToString();
        }
        private void LabCCDCable_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm();
            kf.ImportData(ref LabCCDCable, 1, 2000);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                Calibrate.WriteValue(5, 1, LabCCDCable.Text);
            }
        }
        private void LabCCDHtr_Click(object sender, EventArgs e)
        {
            KeyForm kf = new KeyForm();
            kf.ImportData(ref LabCCDHtr, 1, 5000);
            kf.ShowDialog();
            if (kf.DialogResult == DialogResult.OK)
            {
                Calibrate.WriteValue(5, 2, LabCCDHtr.Text);
            }
        }
    }
}
