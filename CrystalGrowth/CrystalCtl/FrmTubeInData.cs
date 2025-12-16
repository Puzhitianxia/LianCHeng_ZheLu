using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmTubeInData : Form
    {
        readonly FeedCur fc;
        public FrmTubeInData()
        {
            InitializeComponent();
            DataGridView1.Rows.Add(9);
            fc = new FeedCur();
            MultiLang.Change(Name, Controls);
        }
        private void FrmTubeInData_Load(object sender, EventArgs e)
        {
            fc.ReadOut();
            ReadParamsFile();
        }
        private void FrmTubeInData_DoubleClick(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmTubeIn fti = new FrmTubeIn();
            FrmSwitch.Open(fti, 30, new Point(0, 200), new Size(520, 494));
            fti.Show();
            FrmSwitch.LastForm = fti;
        }
        private void ReadParamsFile()
        {
            string[] TempVar;
            if (fc.Lines != null && fc.Lines.Length == 10)
            {
                Array.Sort(fc.Lines, 0, 9);
                Array.Reverse(fc.Lines, 0, 9);
                for (int i = 0; i < 9; i++)
                {
                    TempVar = fc.Lines[i].Split(',');
                    if (TempVar.Length == 2)
                    {
                        DataGridView1.Rows[i].Cells[0].Value = TempVar[0];
                        DataGridView1.Rows[i].Cells[1].Value = TempVar[1];
                    }
                }
            }
        }
    }
}
