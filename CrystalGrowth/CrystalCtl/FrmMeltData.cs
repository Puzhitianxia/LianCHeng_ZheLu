using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmMeltData : Form
    {
        public FrmMeltData()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
        }
        private void FrmMeltData_Load(object sender, EventArgs e)
        {
            ReadParams();
            dataGridView1.ClearSelection();
        }
        public void ReadParams()
        {
            string[] TempVar;
            char[] SplitChar = new char[] { ',' };
            string[] Strs = File.ReadAllLines(FileHelper.GrowthDataPath, System.Text.Encoding.UTF8);
            Array.Sort(Strs, 0, 10);
            Array.Reverse(Strs, 0, 10);
            dataGridView1.Rows.Add(10);
            for (int i = 0; i <= 9; i++)
            {
                TempVar = Strs[i].Split(SplitChar);
                dataGridView1.Rows[i].Cells[0].Value = TempVar[0];
                dataGridView1.Rows[i].Cells[1].Value = TempVar[1];
                dataGridView1.Rows[i].Cells[2].Value = TempVar[2];
                dataGridView1.Rows[i].Cells[3].Value = TempVar[3];
                dataGridView1.Rows[i].Cells[4].Value = TempVar[4];
                dataGridView1.Rows[i].Cells[5].Value = TempVar[5];
                dataGridView1.Rows[i].Cells[6].Value = TempVar[6];
                dataGridView1.Rows[i].Cells[7].Value = TempVar[7];
                dataGridView1.Rows[i].Cells[8].Value = TempVar[8];
                dataGridView1.Rows[i].Cells[9].Value = TempVar[9];
            }
        }
        private void BtnBack_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmMeltTemp fmt = new FrmMeltTemp();
            FrmSwitch.Open(fmt, 4, new Point(0, 200), new Size(582, 494));
            fmt.Show();
            FrmSwitch.LastForm = fmt;
        }
    }
}
