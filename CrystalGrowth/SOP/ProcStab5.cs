using CrystalGrowth.Unities;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.SOP
{
    internal partial class ProcStab5 : Form,IActiveDataGridView
    {
        public ProcStab5()
        {
            InitializeComponent();
            InitTableUpgrade();
        }

        private void InitTable()
        {
            DataGridView1.Rows.Add(18);
            DataGridView1.Rows[0].HeaderCell.Value = "液面温度设定值(degC)";
            DataGridView1.Rows[1].HeaderCell.Value = "温度偏差范围(degC)";
            DataGridView1.Rows[2].HeaderCell.Value = "稳温时间(min)";
            DataGridView1.Rows[3].HeaderCell.Value = "第一段稳温时间(min)";
            DataGridView1.Rows[4].HeaderCell.Value = "第二段稳温时间(min)";
            DataGridView1.Rows[5].HeaderCell.Value = "第二段稳温控制方式(0开环 1闭环)";
            DataGridView1.Rows[6].HeaderCell.Value = "回调液面温度(degC)";
            DataGridView1.Rows[7].HeaderCell.Value = "热场总质量(kg)";
            DataGridView1.Rows[8].HeaderCell.Value = "稳温超时时间(min)";
            DataGridView1.Rows[8].Visible = false;
            DataGridView1.Rows[9].HeaderCell.Value = "爬坡升功率触发温度(degC)";
            DataGridView1.Rows[10].HeaderCell.Value = "降温阶段功率系数";
            DataGridView1.Rows[11].HeaderCell.Value = "底部加热功率(kw)";
            DataGridView1.Rows[12].HeaderCell.Value = "晶转(rpm)";
            DataGridView1.Rows[13].HeaderCell.Value = "埚转(rpm)";
            DataGridView1.Rows[14].HeaderCell.Value = "氩气流量(slpm)";
            DataGridView1.Rows[15].HeaderCell.Value = "调温超温报警上限(degC)";
            DataGridView1.Rows[16].HeaderCell.Value = "调温超温报警下限(degC)";
            DataGridView1.Rows[17].Visible = false;
            DataGridView2.Rows.Add(5);
            DataGridView2.Rows[0].HeaderCell.Value = "液面温度-增益";
            DataGridView2.Rows[1].HeaderCell.Value = "液面温度-微分(min)";
            DataGridView2.Rows[2].HeaderCell.Value = "液面温度-积分(1/min)";
            DataGridView2.Rows[3].HeaderCell.Value = "引晶功率偏移上限(kw)";
            DataGridView2.Rows[4].HeaderCell.Value = "引晶功率偏移下限(kw)";
            DataGridView3.Rows.Add(8);
            for (int i = 1; i <= 8; i++)
            {
                DataGridView3.Rows[i - 1].HeaderCell.Value = i.ToString();
            }
        }

        private void InitTableUpgrade()
        {
            this.DataGridView1.AllowUserToAddRows = false;
            this.DataGridView1.Rows.Add(18);
            this.DataGridView1.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView1.Rows[0].HeaderCell.Value = "液面温度设定值(degC)";
            this.DataGridView1.Rows[1].HeaderCell.Value = "温度偏差范围(degC)";
            this.DataGridView1.Rows[2].HeaderCell.Value = "稳温时间(min)";
            this.DataGridView1.Rows[3].HeaderCell.Value = "第一段稳温时间(min)";
            this.DataGridView1.Rows[4].HeaderCell.Value = "第二段稳温时间(min)";
            this.DataGridView1.Rows[5].HeaderCell.Value = "第二段稳温控制方式(0开环 1闭环)";
            this.DataGridView1.Rows[6].HeaderCell.Value = "回调液面温度(degC)";
            this.DataGridView1.Rows[7].HeaderCell.Value = "热场总质量(kg)";
            this.DataGridView1.Rows[8].HeaderCell.Value = "稳温超时时间(min)";
            this.DataGridView1.Rows[9].HeaderCell.Value = "引晶功率(KW)";
            this.DataGridView1.Rows[9].Visible = false;
            this.DataGridView1.Rows[10].HeaderCell.Value = "底部加热功率(KW)";
            this.DataGridView1.Rows[11].HeaderCell.Value = "晶转(rpm)";
            this.DataGridView1.Rows[12].HeaderCell.Value = "埚转(rpm)";
            this.DataGridView1.Rows[13].HeaderCell.Value = "氩气流量(slpm)";
            this.DataGridView1.Rows[14].HeaderCell.Value = "调温超温报警上限(degC)";
            this.DataGridView1.Rows[15].HeaderCell.Value = "调温超温报警下限(degC)";
            this.DataGridView1.Rows[16].HeaderCell.Value = "";
            this.DataGridView1.Rows[17].HeaderCell.Value = "";
            this.DataGridView1.Rows[16].Visible = false;
            this.DataGridView1.Rows[17].Visible = false;

            this.DataGridView2.AllowUserToAddRows = false;
            this.DataGridView2.Rows.Add(5);
            this.DataGridView2.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView2.Rows[0].HeaderCell.Value = "液面温度-增益";
            this.DataGridView2.Rows[1].HeaderCell.Value = "液面温度-微分(min)";
            this.DataGridView2.Rows[2].HeaderCell.Value = "液面温度-积分(1/min)";
            this.DataGridView2.Rows[3].HeaderCell.Value = "引晶功率偏移上限(KW)";
            this.DataGridView2.Rows[4].HeaderCell.Value = "引晶功率偏移下限(KW)";

            this.DataGridView3.AllowUserToAddRows = false;
            this.DataGridView3.Rows.Add(8);
            this.DataGridView3.RowHeadersWidth = 50;
            for (int i = 1; i <= 8; i++)
                this.DataGridView3.Rows[i - 1].HeaderCell.Value = i.ToString();
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ProcSel.AgreeEdit == 1)
                {
                    SmallKey sk = new SmallKey();
                    sk.ImportData(DataGridView1.CurrentCell, new Point(550, 232));
                    sk.ShowDialog();
                }
            }
        }
        private void DataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ProcSel.AgreeEdit == 1)
                {
                    SmallKey sk = new SmallKey();
                    sk.ImportData(DataGridView2.CurrentCell, new Point(550, 232));
                    sk.ShowDialog();
                }
            }
        }
        private void DataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ProcSel.AgreeEdit == 1)
                {
                    SmallKey sk = new SmallKey();
                    sk.ImportData(DataGridView3.CurrentCell, new Point(950, 232));
                    sk.ShowDialog();
                }
            }
        }

        public IEnumerable<DataGridView> ActiveDataGridViews()
        {
            yield return DataGridView1;
            yield return DataGridView2;
            yield return DataGridView3;
        }
    }
}
