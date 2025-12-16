using CrystalGrowth.Unities;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.SOP
{
    internal partial class ProcStab4 : Form, IActiveDataGridView
    {
        public ProcStab4()
        {
            InitializeComponent();
            InitTableUpgrade();
        }

        private void InitTable()
        {
            DataGridView1.Rows.Add(20);
            DataGridView1.Rows[0].HeaderCell.Value = "熔接目标温度上限(degC)";
            DataGridView1.Rows[1].HeaderCell.Value = "熔接目标温度下限(degC)";
            DataGridView1.Rows[2].HeaderCell.Value = "熔接超温报警上限(degC)";
            DataGridView1.Rows[3].HeaderCell.Value = "熔接超温报警下限(degC)";
            DataGridView1.Rows[4].HeaderCell.Value = "升温目标功率(主加)(kw)";
            DataGridView1.Rows[5].HeaderCell.Value = "降温目标功率(主加)(kw)";
            DataGridView1.Rows[6].HeaderCell.Value = "升温功率变化速率(主加)(kw/hr)";
            DataGridView1.Rows[7].HeaderCell.Value = "降温功率变化速率(主加)(kw/hr)";
            DataGridView1.Rows[8].HeaderCell.Value = "升降温功率给定方式(0固定值 1速率)";
            DataGridView1.Rows[9].HeaderCell.Value = "底加功率(kw)";
            DataGridView1.Rows[10].HeaderCell.Value = "熔接时间(min)";
            DataGridView1.Rows[11].HeaderCell.Value = "籽晶最小熔接直径(mm)";
            DataGridView1.Rows[12].HeaderCell.Value = "晶转(rpm)";
            DataGridView1.Rows[13].HeaderCell.Value = "埚转(rpm)";
            DataGridView1.Rows[14].HeaderCell.Value = "氩气流量(slpm)";
            DataGridView1.Rows[15].HeaderCell.Value = "液口距报警上限(mm)";
            DataGridView1.Rows[16].HeaderCell.Value = "液口距报警下限(mm)";
            DataGridView1.Rows[17].Visible = false;
            DataGridView1.Rows[18].Visible = false;
            DataGridView1.Rows[19].Visible = false;
            DataGridView2.Rows.Add(6);
            DataGridView2.Rows[0].HeaderCell.Value = "籽晶位置1(mm)";
            DataGridView2.Rows[1].HeaderCell.Value = "静置时间1(min)";
            DataGridView2.Rows[2].HeaderCell.Value = "籽晶位置2(mm)";
            DataGridView2.Rows[3].HeaderCell.Value = "静置时间2(min)";
            DataGridView2.Rows[4].HeaderCell.Value = "籽晶位置3(mm)";
            DataGridView2.Rows[5].HeaderCell.Value = "静置时间3(min)";
        }

        private void InitTableUpgrade()
        {
            this.DataGridView1.AllowUserToAddRows = false;
            this.DataGridView1.Rows.Add(20);
            this.DataGridView1.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView1.Rows[0].HeaderCell.Value = "熔接目标温度上限(degC)";
            this.DataGridView1.Rows[1].HeaderCell.Value = "熔接目标温度下限(degC)";
            this.DataGridView1.Rows[2].HeaderCell.Value = "熔接超温报警上限(degC)";
            this.DataGridView1.Rows[3].HeaderCell.Value = "熔接超温报警下限(degC)";
            this.DataGridView1.Rows[4].HeaderCell.Value = "升温目标功率(主加)(KW)";
            this.DataGridView1.Rows[5].HeaderCell.Value = "降温目标功率(主加)(KW)";
            this.DataGridView1.Rows[6].HeaderCell.Value = "升温功率变化速率(主加)(kw/hr)";
            this.DataGridView1.Rows[7].HeaderCell.Value = "降温功率变化速率(主加)(kw/hr)";
            this.DataGridView1.Rows[8].HeaderCell.Value = "升降温功率给定方式(0固定值 1速率)";
            this.DataGridView1.Rows[9].HeaderCell.Value = "底加功率(KW)";
            this.DataGridView1.Rows[10].HeaderCell.Value = "熔接时间(min)";
            this.DataGridView1.Rows[11].HeaderCell.Value = "籽晶最小熔接直径(mm)";
            this.DataGridView1.Rows[12].HeaderCell.Value = "晶转(rpm)";
            this.DataGridView1.Rows[13].HeaderCell.Value = "埚转(rpm)";
            this.DataGridView1.Rows[14].HeaderCell.Value = "氩气流量(slpm)";
            this.DataGridView1.Rows[15].HeaderCell.Value = "";
            this.DataGridView1.Rows[16].HeaderCell.Value = "";
            this.DataGridView1.Rows[17].HeaderCell.Value = "";
            this.DataGridView1.Rows[18].HeaderCell.Value = "";
            this.DataGridView1.Rows[19].HeaderCell.Value = "";
            this.DataGridView1.Rows[15].Visible = false;
            this.DataGridView1.Rows[16].Visible = false;
            this.DataGridView1.Rows[17].Visible = false;
            this.DataGridView1.Rows[18].Visible = false;
            this.DataGridView1.Rows[19].Visible = false;

            this.DataGridView2.AllowUserToAddRows = false;
            this.DataGridView2.Rows.Add(6);
            this.DataGridView2.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView2.Rows[0].HeaderCell.Value = "籽晶位置1(mm)";
            this.DataGridView2.Rows[1].HeaderCell.Value = "静置时间1(min)";
            this.DataGridView2.Rows[2].HeaderCell.Value = "籽晶位置2(mm)";
            this.DataGridView2.Rows[3].HeaderCell.Value = "静置时间2(min)";
            this.DataGridView2.Rows[4].HeaderCell.Value = "籽晶位置3(mm)";
            this.DataGridView2.Rows[5].HeaderCell.Value = "静置时间3(min)";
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

        public IEnumerable<DataGridView> ActiveDataGridViews()
        {
            yield return DataGridView1;
            yield return DataGridView2;
        }
    }
}
