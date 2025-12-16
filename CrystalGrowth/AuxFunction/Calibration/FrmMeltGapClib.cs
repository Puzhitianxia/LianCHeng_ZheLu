using CrystalGrowth.AuxFunction.CCD;
using CrystalGrowth.CrystalCtl;
using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.AuxFunction.Calibration
{
    internal partial class FrmMeltGapClib : Form
    {
        public FrmMeltGapClib()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
            ////Load += Timer1_Tick;;
        }
        private void FrmMeltGapClib_Load(object sender, EventArgs e)
        {
            LabDateTime.Text = Calibrate.ReadTime(23);
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (PLC.Count == 2)
            {
                LabMeltGapCalibSP.Text = Math.Round(PLC.ReadOthersValue[22], 1).ToString("f1");
                LabPixelMeltGap.Text = Math.Round(PLC.ReadOthersValue[2], 1).ToString("f1");
                LabRealMeltGap.Text = Math.Round(PLC.ReadCalcValue[24], 1).ToString("f1");
                LabGain.Text = Math.Round(PLC.ReadCalibValue[36], 2).ToString("f2");
                LabRatio.Text = Math.Round(PLC.ReadOthersValue[19], 2).ToString("f2");
                BtnAutoCalib.Enabled = PLC.ReadStatus[79] != 1;
            }
        }
        private void BtnAutoCalib_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnAutoCalib))
            {
                if (FrmMeltGapArea.AgreeMeltGap == 1 && PLC.ReadStatus[1] == 0 && PLC.ReadStatus[9] == 0 && PLC.ReadOthersValue[2] > 0)
                {
                    Calibrate.WriteValue(23, 1, "");
                    LabDateTime.Text = Calibrate.DateTimeStr;
                    BtnAutoCalib.Enabled = false;
                }
                else
                {
                    LabDateTime.ForeColor = Color.Red;
                    LabDateTime.Text = "校准条件不具备";
                }
            }
        }
        private void LabRatio_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[9] == 0)
            {
                KeyForm kf = new KeyForm();
                kf.ImportData(ref LabRatio, 0.5f, 10);
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    PLC.SendFloat(31, 72, Convert.ToSingle(LabRatio.Text));
                    Record.WriteIn("液口距校准系数", LabRatio.Text, "Yellow");
                }
                DialogResult dr = new FrmMsgBox("视觉液口距系数修改完成，是否同步校准重量液口距？".Trans(), "提示".Trans()).DialogResult;
                if (dr == DialogResult.OK) //重量液口距同步校准-20211005
                {
                    if (FrmMeltGapArea.AgreeMeltGap == 1 && PLC.ReadCalcValue[24] > 10)
                    {
                        Calibrate.WriteValue(30, 1, "");
                        LabDateTime.Text = Calibrate.DateTimeStr;
                        Record.WriteIn("重量液口距同步校准", PLC.ReadCalcValue[24].ToString(), "Yellow");
                    }
                    else
                    {
                        MessageBox.Show("重量液口距校准条件不具备，请手动确认并校准！".Trans());
                    }
                }
            }
            else
            {
                MessageBox.Show("校准请退出液口距自动！".Trans());
            }
        }
        private void LabMeltGapCalibSP_Click(object sender, EventArgs e)
        {
            if (PLC.ReadStatus[9] == 0)
            {
                KeyForm kf = new KeyForm();
                kf.ImportData(ref LabMeltGapCalibSP, 12, 45);
                kf.ShowDialog();
                if (kf.DialogResult == DialogResult.OK)
                {
                    PLC.SendFloat(31, 84, Convert.ToSingle(LabMeltGapCalibSP.Text));
                }
            }
            else
            {
                MessageBox.Show("校准请退出液口距自动！".Trans());
            }
        }

        private void BtnMeltGapCalib_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnMeltGapCalib))
            {
                DialogResult dr = new FrmMsgBox("请确认是否液口距校准？".Trans(), "提示".Trans()).DialogResult;
                if (dr == DialogResult.OK)
                {
                    if (PLC.ReadStatus[9] == 0)
                    {
                        PLC.SendBit(30, 123, 1);
                        Record.WriteIn("液口距校准", LabMeltGapCalibSP.Text.ToString(), "Yellow");
                        //重量液口距同步校准-20211005
                        DialogResult dt = new FrmMsgBox("视觉液口距校准完成，是否同步校准重量液口距？".Trans(), "提示".Trans()).DialogResult;
                        if (dt == DialogResult.OK)
                        {
                            if (FrmMeltGapArea.AgreeMeltGap == 1 && PLC.ReadCalcValue[24] > 10)
                            {
                                Calibrate.WriteValue(30, 1, "");
                                Record.WriteIn("重量液口距同步校准", PLC.ReadCalcValue[24].ToString(), "Yellow");
                            }
                            else
                            {
                                MessageBox.Show("重量液口距校准条件不具备，请手动确认并校准！".Trans());
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("校准请退出液口距自动！".Trans());
                    }
                }
            }
        }
    }
}
