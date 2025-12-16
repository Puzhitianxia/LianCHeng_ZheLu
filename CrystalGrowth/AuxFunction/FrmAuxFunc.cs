using CrystalGrowth.AuxFunction.Calibration;
using CrystalGrowth.AuxFunction.CCD;
using CrystalGrowth.AuxFunction.License;
using CrystalGrowth.AuxFunction.MainTain;
using CrystalGrowth.CrystalCtl;
using CrystalGrowth.GasVacuum;
using CrystalGrowth.Trend;
using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.AuxFunction
{
    internal partial class FrmAuxFunc : Form
    {
        public FrmAuxFunc()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
        }
        private void FrmAuxFunc_FormClosed(object sender, FormClosedEventArgs e)
        {
            Level.SuperUser = false;
        }
        private void BtnCalib_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmCalib fcb = new FrmCalib();
            FrmSwitch.Open(fcb, 130, new Point(0, 130), new Size(1366, 638));
            fcb.Show();
            FrmSwitch.LastForm = fcb;
        }
        private void BtnManager_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmManager fmr = new FrmManager();
            FrmSwitch.Open(fmr, 111, new Point(0, 130), new Size(1366, 638));
            fmr.Show();
            FrmSwitch.LastForm = fmr;
        }
        private void BtnManualNeck_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmLogin fln = new FrmLogin();
            FrmSwitch.Open(fln, 112, new Point(0, 130), new Size(1366, 638));
            fln.Show();
            FrmSwitch.LastForm = fln;
        }
        private void BtnCalculator_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmCalculator fcr = new FrmCalculator();
            FrmSwitch.Open(fcr, 113, new Point(0, 130), new Size(1366, 638));
            fcr.Show();
            FrmSwitch.LastForm = fcr;
        }
        private void BtnCrysCalc_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmCrystalCalc fcc = new FrmCrystalCalc();
            FrmSwitch.Open(fcc, 114, new Point(0, 130), new Size(1366, 638));
            fcc.Show();
            FrmSwitch.LastForm = fcc;
        }
        private void BtnCamera_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmCCD fccd = new FrmCCD();
            FrmSwitch.Open(fccd, 150, new Point(0, 50), new Size(1366, 718));
            fccd.Show();
            FrmSwitch.LastForm = fccd;
        }
        private void BtnMaintain_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmMaintain01748 fmt = new FrmMaintain01748();
            FrmSwitch.Open(fmt, 140, new Point(0, 130), new Size(1366, 638));
            fmt.Show();
            FrmSwitch.LastForm = fmt;
        }
        private void BtnCtlSel_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmCtlSel fcs = new FrmCtlSel();
            FrmSwitch.Open(fcs, 120, new Point(0, 130), new Size(1366, 638));
            fcs.Show();
            FrmSwitch.LastForm = fcs;
        }
        private void BtnTimer_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmTimer ftr = new FrmTimer();
            FrmSwitch.Open(ftr, 121, new Point(0, 130), new Size(1366, 638));
            ftr.Show();
            FrmSwitch.LastForm = ftr;
        }
        private void BtnCrucCalc_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmCrucCalc fcc = new FrmCrucCalc();
            FrmSwitch.Open(fcc, 122, new Point(0, 130), new Size(1366, 638));
            fcc.Show();
            FrmSwitch.LastForm = fcc;
        }
        private void BtnLicense_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmLicense fle = new FrmLicense();
            FrmSwitch.Open(fle, 123, new Point(0, 130), new Size(1366, 638));
            fle.Show();
            FrmSwitch.LastForm = fle;
        }
        private void FrmAuxFunc_Load(object sender, EventArgs e)
        {
            CBLangSwitch.Items.AddRange(MultiLang.TypeValue);
            CBLangSwitch.SelectedIndex = MultiLang.Status;
            //LabPLCVer.Text = GetPlcVersion();
        }
        //private string GetPlcVersion()
        //{
        //    string Version = "";
        //    if (PLC.IsConn)
        //    {
        //        char charTemp;
        //        int Lenght = PLC.ReadPLCVersion.Length;
        //        for (int i = 1; i < Lenght; i++)
        //        {
        //            charTemp = Convert.ToChar(PLC.ReadPLCVersion[i]);
        //            Version = string.Concat(Version, charTemp);
        //        }
        //    }
        //    return Version;
        //}      

        private void CBLangSwitch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CBLangSwitch.SelectedIndex != MultiLang.Status)
            {
                MultiLang.Change(CBLangSwitch.SelectedIndex.ToString());
                MultiLang.Read();
                MultiLang.Change(FrmMain.Single.Name, FrmMain.Single.Controls);
                FrmMain.Single.LabStatus.Text = ProcState.CurrentState(Math.Round(PLC.ReadValue[1], 1).ToString("f1")).Trans();
                MultiLang.Change(Name, Controls);
                MultiLang.Change(FrmImage.Single.Name, FrmImage.Single.Controls);
                TData.Reload();
                MultiLang.Change(FrmTrend.Single.Name, FrmTrend.Single.Controls);
                CBLangSwitch.Items.Clear();
                CBLangSwitch.Items.AddRange(MultiLang.TypeValue);
                CBLangSwitch.SelectedIndex = MultiLang.Status;
                FrmTrend.Single.Reflash();

            }
        }

        private void CBLangSwitch_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            string text = e.Index > -1 ? CBLangSwitch.Items[e.Index].ToString() : CBLangSwitch.Text;
            float y = (e.Bounds.Height - e.Graphics.MeasureString(text, CBLangSwitch.Font).Height) / 2;
            e.Graphics.DrawString(text, CBLangSwitch.Font, new SolidBrush(e.ForeColor), e.Bounds.X, e.Bounds.Y + y);
            e.DrawFocusRectangle();
        }
    }
}
