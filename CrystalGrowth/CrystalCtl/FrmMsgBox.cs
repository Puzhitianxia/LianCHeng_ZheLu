using CrystalGrowth.Unities;
using System;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmMsgBox : Form
    {
        public FrmMsgBox(string strInfo, string str = "", int flag = 0)
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
            LabInfo.Text = strInfo;
            if (str != "")
            {
                Text = str;
            }
            switch (flag)
            {
                case 1:
                    BtnCannel.Visible = false;
                    break;
                default:
                    BtnCannel.Visible = true;
                    BtnConfirm.Visible = true;
                    break;
            }
            ShowDialog();
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        private void BtnCannel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
