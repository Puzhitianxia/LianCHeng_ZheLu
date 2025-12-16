using CrystalGrowth.Unities;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.SOP
{
    internal partial class ProcStab9 : Form, IActiveDataGridView
    {
        public ProcStab9()
        {
            InitializeComponent();
            InitTableUpgrade();
        }

        private void InitTable()
        {
            DataGridView1.Rows.Add(20);
            DataGridView1.Rows[0].HeaderCell.Value = "起始晶升速度(mm/hr)";
            DataGridView1.Rows[1].HeaderCell.Value = "直径控制启动延时(s)";
            DataGridView1.Rows[2].HeaderCell.Value = "生长控制启动长度(mm)";
            DataGridView1.Rows[3].HeaderCell.Value = "直径设定变化率(mm/min)";
            DataGridView1.Rows[4].HeaderCell.Value = "取段收尾剩余最小重量(kg)";
            DataGridView1.Rows[5].HeaderCell.Value = "取段收尾触发长度(mm)";
            DataGridView1.Rows[6].HeaderCell.Value = "完结段收尾触发剩余重量(kg)";
            DataGridView1.Rows[7].HeaderCell.Value = "直径偏差报警(mm)";
            DataGridView1.Rows[8].HeaderCell.Value = "断棱检测开始长度(mm)";
            DataGridView1.Rows[9].HeaderCell.Value = "直径控制选择(0=传统 1=智能)";
            DataGridView1.Rows[10].HeaderCell.Value = "生长速度设定变化率(units/min)";
            DataGridView1.Rows[11].HeaderCell.Value = "等径埚升控制选择(0=埚跟比 1=液口距 2=埚跟比+液口距)";
            DataGridView1.Rows[12].HeaderCell.Value = "生长速度偏差范围(mm/h)";
            DataGridView1.Rows[13].HeaderCell.Value = "触发生长速度偏差报警延时(s)";
            DataGridView1.Rows[14].HeaderCell.Value = "生长速度偏差报警后动作(0=不动作 1=退出自动生长控制)";
            DataGridView1.Rows[15].HeaderCell.Value = "取段收尾触发剩余重量(%)";
            DataGridView1.Rows[16].HeaderCell.Value = "生长控制最大调节范围(kw/h)";
            DataGridView1.Rows[17].HeaderCell.Value = "液位补偿系数";
            DataGridView1.Rows[18].HeaderCell.Value = "生长控制只降不升结束长度(mm)";
            DataGridView1.Rows[19].HeaderCell.Value = "观察籽晶提示长度(mm)";
            DataGridView2.Rows.Add(25);
            for (int i = 1; i <= 25; i++)
            {
                DataGridView2.Rows[i - 1].HeaderCell.Value = i.ToString();
            }
            if (PLC.ReadStatus[57] == 1)
            {
                DataGridView2.Columns[3].Visible = false;
                DataGridView2.Columns[4].Visible = true;
            }
            else
            {
                DataGridView2.Columns[3].Visible = true;
                DataGridView2.Columns[4].Visible = false;
            }
            DataGridView3.Rows.Add(16);
            for (int i = 1; i <= 16; i++)
            {
                DataGridView3.Rows[i - 1].HeaderCell.Value = i.ToString();
            }
            if (PLC.ReadStatus[57] == 1)
            {
                DataGridView3.Columns[7].Visible = false;
                DataGridView3.Columns[8].Visible = false;
                DataGridView3.Columns[9].Visible = true;
                DataGridView3.Columns[10].Visible = true;
            }
            else
            {
                DataGridView3.Columns[7].Visible = true;
                DataGridView3.Columns[8].Visible = true;
                DataGridView3.Columns[9].Visible = false;
                DataGridView3.Columns[10].Visible = false;
            }
            DataGridView4.Rows.Add(3);
            DataGridView4.Rows[0].HeaderCell.Value = "液口距自动控制长度(mm)";
            DataGridView4.Rows[1].HeaderCell.Value = "液口距保护打开长度(mm)";
        }
        private void InitTableUpgrade()
        {
            this.DataGridView1.AllowUserToAddRows = false;
            this.DataGridView1.Rows.Add(10);
            this.DataGridView1.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView1.Rows[0].HeaderCell.Value = "起始晶升速度(mm/hr)";
            this.DataGridView1.Rows[1].HeaderCell.Value = "直径控制启动延时(S)";
            this.DataGridView1.Rows[2].HeaderCell.Value = "生长控制启动长度(mm)";
            this.DataGridView1.Rows[3].HeaderCell.Value = "直径设定变化率(mm/min)";
            this.DataGridView1.Rows[4].HeaderCell.Value = "正常收尾触发重量(kg)";
            this.DataGridView1.Rows[5].HeaderCell.Value = "快速收尾触发长度(mm)";
            this.DataGridView1.Rows[6].HeaderCell.Value = "直径偏差报警(mm)";
            this.DataGridView1.Rows[7].HeaderCell.Value = "断棱检测开始长度(mm)";
            this.DataGridView1.Rows[8].HeaderCell.Value = "直径控制选择(0=传统 1=智能)";
            this.DataGridView1.Rows[9].HeaderCell.Value = "生长速度设定变化率(units/min)";

            this.DataGridView2.AllowUserToAddRows = false;
            this.DataGridView2.Rows.Add(25);
            this.DataGridView2.RowHeadersWidth = 50;
            for (int i = 1; i <= 25; i++)
                this.DataGridView2.Rows[i - 1].HeaderCell.Value = i.ToString();
            if (PLC.ReadStatus[57] == 1)
            {
                this.DataGridView2.Columns[3].Visible = false;
                this.DataGridView2.Columns[4].Visible = true;
            }
            else
            {
                this.DataGridView2.Columns[3].Visible = true;
                this.DataGridView2.Columns[4].Visible = false;
            }

            this.DataGridView3.AllowUserToAddRows = false;
            this.DataGridView3.Rows.Add(16);
            this.DataGridView3.RowHeadersWidth = 50;
            for (int i = 1; i <= 16; i++)
                this.DataGridView3.Rows[i - 1].HeaderCell.Value = i.ToString();
            if (PLC.ReadStatus[57] == 1)
            {
                this.DataGridView3.Columns[7].Visible = false;
                this.DataGridView3.Columns[8].Visible = false;
                this.DataGridView3.Columns[9].Visible = true;
                this.DataGridView3.Columns[10].Visible = true;
            }
            else
            {
                this.DataGridView3.Columns[7].Visible = true;
                this.DataGridView3.Columns[8].Visible = true;
                this.DataGridView3.Columns[9].Visible = false;
                this.DataGridView3.Columns[10].Visible = false;
            }

            // add 20201227
            this.DataGridView4.AllowUserToAddRows = false;
            this.DataGridView4.Rows.Add(2);
            this.DataGridView4.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView4.Rows[0].HeaderCell.Value = "液口距自动控制长度(mm)";
            this.DataGridView4.Rows[1].HeaderCell.Value = "液口距保护打开长度(mm)";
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
                    if (Cursor.Position.X >= 658)
                    {
                        sk.ImportData(DataGridView2.CurrentCell, new Point(200, 232));
                    }
                    else
                    {
                        sk.ImportData(DataGridView2.CurrentCell, new Point(768, 232));
                    }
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
                    if (Cursor.Position.X >= 658)
                    {
                        sk.ImportData(DataGridView3.CurrentCell, new Point(200, 232));
                    }
                    else
                    {
                        sk.ImportData(DataGridView3.CurrentCell, new Point(768, 232));
                    }
                    sk.ShowDialog();
                }
            }
        }
        private void DataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                //if (Level.PermitModify == false)
                //{
                //    MessageBox.Show("无设定值修改权限，或已过期需要再次获取权限！");
                //    return;
                //}
                if (ProcSel.AgreeEdit == 1)
                {
                    SmallKey sk = new SmallKey();
                    sk.ImportData(DataGridView4.CurrentCell, new Point(768, 232));
                    sk.ShowDialog();
                }
            }
        }

        public IEnumerable<DataGridView> ActiveDataGridViews()
        {
            yield return DataGridView1;
            yield return DataGridView2;
            yield return DataGridView3;
            yield return DataGridView4;
        }
    }
}
