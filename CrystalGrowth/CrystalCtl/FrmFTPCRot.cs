using CrystalGrowth.Unities;
using NPOI.SS.Formula.Functions;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmFTPCRot : Form
    {
        public FrmFTPCRot()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
        }
        private void FrmHUIConfirmPopUp_Load(object sender, EventArgs e)
        {
            ReadDataShow();

            Timer1.Interval = 500;
            Timer1.Enabled = true;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {

        }

        private void BtnPCLeft_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 133, 1);
            BtnPCRight.BackColor = Color.Blue;
            BtnPCLeft.BackColor = Color.Red;
            LabPCRot.Focus();
        }

        private void BtnPCRight_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 134, 1);
            BtnPCLeft.BackColor = Color.Blue;
            BtnPCRight.BackColor = Color.Red;
            LabPCRot.Focus();
        }

        private void BtnFTLeft_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 135, 1);
            BtnFTRight.BackColor = Color.Blue;
            BtnFTLeft.BackColor = Color.Red;
            LabPCRot.Focus();
        }

        private void BtnFTRight_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 136, 1);
            BtnFTLeft.BackColor = Color.Blue;
            BtnFTRight.BackColor = Color.Red;
            LabPCRot.Focus();
        }

        private void ReadDataShow()
        {
            if (PLC.ReadStatus[88] == 1)
            {
                BtnPCLeft.BackColor = Color.Red;
            }
            else
            {
                BtnPCLeft.BackColor = Color.Blue;
            }

            if (PLC.ReadStatus[89] == 1)
            {
                BtnPCRight.BackColor = Color.Red;
            }

            else
            {
                BtnPCRight.BackColor = Color.Blue;
            }

            if (PLC.ReadStatus[90] == 1)
            {
                BtnFTLeft.BackColor = Color.Red;
            }

            else
            {
                BtnFTLeft.BackColor = Color.Blue;
            }

            if (PLC.ReadStatus[91] == 1)
            {
                BtnFTRight.BackColor = Color.Red;
            }

            else
            {
                BtnFTRight.BackColor = Color.Blue;
            }
        }

    }
}
