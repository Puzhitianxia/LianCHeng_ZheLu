using CrystalGrowth.Unities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.SOP
{
    internal partial class ProcStab1 : Form, IActiveDataGridView
    {
        public ProcStab1()
        {
            InitializeComponent();
            InitTableUpgrade();
        }

        private void InitTable()
        {
            DataGridView1.Rows.Add(15);
            DataGridView1.Rows[0].HeaderCell.Value = "晶向";
            DataGridView1.Rows[1].HeaderCell.Value = "初始投料重量(kg)";
            DataGridView1.Rows[2].HeaderCell.Value = "初始液面到加热器平口距离(mm)";
            DataGridView1.Rows[3].HeaderCell.Value = "启动燃烧阀(1=是 0=否)";
            DataGridView1.Rows[3].Visible = false;
            DataGridView1.Rows[4].HeaderCell.Value = "视觉液口距补偿直径(1=是 0=否)";
            DataGridView1.Rows[5].HeaderCell.Value = "视觉液口距调节高度限值(mm)";
            DataGridView1.Rows[6].HeaderCell.Value = "液口距权重(0.00 - 1.00)";
            DataGridView1.Rows[6].Visible = false;
            DataGridView1.Rows[7].HeaderCell.Value = "埚跟比权重(0.00 - 1.00)";
            DataGridView1.Rows[7].Visible = false;
            DataGridView1.Rows[8].HeaderCell.Value = "液口距微调上限( 0 - 20)(mm/hr)";
            DataGridView1.Rows[9].HeaderCell.Value = "液口距微调下限(-20 - 0)(mm/hr)";
            DataGridView1.Rows[10].HeaderCell.Value = "最大加料警告量(kg)";
            DataGridView1.Rows[11].HeaderCell.Value = "最大加料量(kg)";
            DataGridView1.Rows[12].HeaderCell.Value = "放肩工艺选择(0=斜率表 1=角度)";
            DataGridView1.Rows[13].HeaderCell.Value = "石英坩埚内直径(mm)";
            DataGridView1.Rows[14].HeaderCell.Value = "一米钨丝绳重量(kg/m)";
            DataGridView2.Rows.Add(26);
            DataGridView2.Rows[0].HeaderCell.Value = "重量液口距保护值(mm)";
            DataGridView2.Rows[1].HeaderCell.Value = "视觉液口距保护值(mm)";
            DataGridView2.Rows[2].HeaderCell.Value = "开关隔离阀保护籽晶位置(mm)";
            DataGridView2.Rows[3].HeaderCell.Value = "晶升空载保护重量(kg)";
            DataGridView2.Rows[4].HeaderCell.Value = "晶升过载保护重量(kg)";
            DataGridView2.Rows[5].HeaderCell.Value = "停电保护延时(s)";
            DataGridView2.Rows[6].HeaderCell.Value = "停水保护最小热屏水流量(lpm)";
            DataGridView2.Rows[7].HeaderCell.Value = "停水保护延时(s)";
            DataGridView2.Rows[8].HeaderCell.Value = "主室压力异常检测值(torr)";
            DataGridView2.Rows[9].HeaderCell.Value = "主室压力异常保护值(torr)";
            DataGridView2.Rows[10].HeaderCell.Value = "停水停电紧急保护按钮状态下动作，坩埚下降距离(mm)";
            DataGridView2.Rows[11].HeaderCell.Value = "紧急处理晶体慢升速度(mm/hr)";
            DataGridView2.Rows[12].HeaderCell.Value = "紧急处理晶体慢升时间(s)";
            DataGridView2.Rows[13].HeaderCell.Value = "停水停电超压紧急保护按钮状态下动作，晶体提升高度(mm)";
            DataGridView2.Rows[14].HeaderCell.Value = "停水停电超压紧急保护按钮状态下动作，热屏提升距离(mm)";
            DataGridView2.Rows[15].HeaderCell.Value = "失重保护触发重量(kg)";
            DataGridView2.Rows[16].HeaderCell.Value = "失重保护提示时间(s)";
            DataGridView2.Rows[17].HeaderCell.Value = "低负载允许晶升速度≤36000(mm/hr)";
            DataGridView2.Rows[18].HeaderCell.Value = "高负载允许晶升速度≤30000(mm/hr)";
            DataGridView2.Rows[19].HeaderCell.Value = "高低负载限定值-建议150(kg)";
            if (Level.PermitModify == false)
            {
                DataGridView2.Rows[17].Visible = false;
                DataGridView2.Rows[18].Visible = false;
                DataGridView2.Rows[19].Visible = false;
            }
            else
            {
                DataGridView2.Rows[17].Visible = true;
                DataGridView2.Rows[18].Visible = true;
                DataGridView2.Rows[19].Visible = true;
            }
            DataGridView2.Rows[20].HeaderCell.Value = "晶升外部保护(1=开启 0=关闭)";
            DataGridView2.Rows[21].HeaderCell.Value = "埚升外部保护(1=开启 0=关闭)";
            DataGridView2.Rows[22].HeaderCell.Value = "热屏高速(拆炉)(mm/h)";
            DataGridView2.Rows[23].HeaderCell.Value = "热屏低速(合炉)(mm/h)";
            DataGridView2.Rows[24].HeaderCell.Value = "坩埚快升允许最大液面高度(mm)";
            DataGridView2.Rows[25].Visible = false;
            DataGridView3.Rows.Add(20);
            DataGridView3.Rows[0].HeaderCell.Value = "重量液口距预警值(mm)";
            DataGridView3.Rows[1].HeaderCell.Value = "视觉液口距预警值(mm)";
            DataGridView3.Rows[2].HeaderCell.Value = "主室压力报警值(torr)";
            DataGridView3.Rows[3].HeaderCell.Value = "水冷屏流量报警值(lpm)";
            DataGridView3.Rows[4].HeaderCell.Value = "水冷屏温度报警值(degC)";
            DataGridView3.Rows[5].HeaderCell.Value = "主加热最小电阻报警值(mohm)";
            DataGridView3.Rows[6].HeaderCell.Value = "主加热最大电阻报警值(mohm)";
            DataGridView3.Rows[7].HeaderCell.Value = "底部加热最小电阻报警值(mohm)";
            DataGridView3.Rows[8].HeaderCell.Value = "底部加热最大电阻报警值(mohm)";
            DataGridView3.Rows[9].HeaderCell.Value = "热屏位置上限报警值(mm)";
            DataGridView3.Rows[10].HeaderCell.Value = "热屏位置下限报警值(mm)";
            DataGridView3.Rows[11].HeaderCell.Value = "液口距保护屏蔽时间(s)";
            DataGridView3.Rows[12].HeaderCell.Value = "真空管道超温报警值(degC)";
            for (int i = 13; i <= 19; i++)
            {
                DataGridView3.Rows[i].Visible = false;
            }
            DataGridView4.Rows.Add(10);
            for (int i = 0; i < 10; i++)
            {
                DataGridView4.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        public void InitTableUpgrade()
        {
            this.DataGridView1.AllowUserToAddRows = false;
            this.DataGridView1.Rows.Add(15);
            this.DataGridView1.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView1.Rows[0].HeaderCell.Value = "晶向";
            this.DataGridView1.Rows[1].HeaderCell.Value = "初始加料重量(kg)";
            this.DataGridView1.Rows[1].Visible = false;
            this.DataGridView1.Rows[2].HeaderCell.Value = "初始液面到加热器平口距离(mm)";
            this.DataGridView1.Rows[3].HeaderCell.Value = "启动燃烧阀(1=是 0=否)";
            this.DataGridView1.Rows[4].HeaderCell.Value = "视觉液口距补偿直径(1=是 0=否)";
            this.DataGridView1.Rows[5].HeaderCell.Value = "视觉液口距调节高度限值(mm)";
            this.DataGridView1.Rows[6].HeaderCell.Value = "液口距权重(0.00 - 1.00)";
            this.DataGridView1.Rows[7].HeaderCell.Value = "埚跟比权重(0.00 - 1.00)";
            this.DataGridView1.Rows[8].HeaderCell.Value = "液口距微调上限( 0 - 20)(mm/hr)";
            this.DataGridView1.Rows[9].HeaderCell.Value = "液口距微调下限(-20 - 0)(mm/hr)";
            this.DataGridView1.Rows[10].HeaderCell.Value = "最大加料警告量(kg)";
            this.DataGridView1.Rows[11].HeaderCell.Value = "最大加料量(kg)";
            this.DataGridView1.Rows[12].HeaderCell.Value = "放肩工艺选择(0=斜率表 1=角度)";
            this.DataGridView1.Rows[12].Visible = false;
            this.DataGridView1.Rows[13].HeaderCell.Value = "石英坩埚内直径(mm)";
            this.DataGridView1.Rows[14].HeaderCell.Value = "一米钨丝绳重量(kg/m)";
            this.DataGridView1.Rows[14].Visible = false;
            this.DataGridView2.AllowUserToAddRows = false;
            this.DataGridView2.Rows.Add(20);
            this.DataGridView2.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView2.Rows[0].HeaderCell.Value = "重量液口距保护值(mm)";
            this.DataGridView2.Rows[1].HeaderCell.Value = "视觉液口距保护值(pixel)";
            this.DataGridView2.Rows[2].HeaderCell.Value = "开关隔离阀保护籽晶位置(mm)";
            this.DataGridView2.Rows[3].HeaderCell.Value = "晶升空载保护重量(kg)";
            this.DataGridView2.Rows[4].HeaderCell.Value = "晶升过载保护重量(kg)";
            this.DataGridView2.Rows[5].HeaderCell.Value = "停电保护延时(s)";
            this.DataGridView2.Rows[6].HeaderCell.Value = "停水保护最小热屏水流量(lpm)";
            this.DataGridView2.Rows[7].HeaderCell.Value = "停水保护延时(s)";
            this.DataGridView2.Rows[8].HeaderCell.Value = "主室压力异常检测值(torr)";
            this.DataGridView2.Rows[9].HeaderCell.Value = "主室压力异常保护值(torr)";
            this.DataGridView2.Rows[10].HeaderCell.Value = "紧急处理坩埚下降距离(mm)";
            this.DataGridView2.Rows[11].HeaderCell.Value = "紧急处理晶体慢升速度(mm/hr)";
            this.DataGridView2.Rows[12].HeaderCell.Value = "紧急处理晶体慢升时间(s)";
            this.DataGridView2.Rows[13].HeaderCell.Value = "紧急处理晶体提升高度(mm)";
            this.DataGridView2.Rows[14].HeaderCell.Value = "低负载允许晶升速度≤36000(mm/hr)";
            this.DataGridView2.Rows[15].HeaderCell.Value = "高负载允许晶升速度≤30000(mm/hr)";
            this.DataGridView2.Rows[16].HeaderCell.Value = "高低负载限定值-建议150(kg)";
            // add 20200224
            if (Level.KayexAdmin == false)
            {
                this.DataGridView2.Rows[14].Visible = false;
                this.DataGridView2.Rows[15].Visible = false;
                this.DataGridView2.Rows[16].Visible = false;
            }
            else
            {
                this.DataGridView2.Rows[14].Visible = true;
                this.DataGridView2.Rows[15].Visible = true;
                this.DataGridView2.Rows[16].Visible = true;

                // FrmMain.KayexAdminFlag = False
            }

            this.DataGridView2.Rows[17].HeaderCell.Value = "晶升外部保护(1=开启 0=关闭)";
            this.DataGridView2.Rows[18].HeaderCell.Value = "埚升外部保护(1=开启 0=关闭)";
            this.DataGridView2.Rows[19].Visible = false;

            this.DataGridView3.AllowUserToAddRows = false;
            this.DataGridView3.Rows.Add(20);
            this.DataGridView3.RowHeadersWidth = SOPConstants.DEFAULT_ROW_HEADERS_WIDTH;
            this.DataGridView3.Rows[0].HeaderCell.Value = "重量液口距预警值(mm)";
            this.DataGridView3.Rows[1].HeaderCell.Value = "视觉液口距预警值(pixel)";
            this.DataGridView3.Rows[2].HeaderCell.Value = "主室压力报警值(torr)";
            this.DataGridView3.Rows[3].HeaderCell.Value = "水冷屏流量报警值(lpm)";
            this.DataGridView3.Rows[3].Visible = false;
            this.DataGridView3.Rows[4].HeaderCell.Value = "水冷屏温度报警值(degC)";
            this.DataGridView3.Rows[4].Visible = false;
            this.DataGridView3.Rows[5].HeaderCell.Value = "主加热最小电阻报警值(mohm)";
            this.DataGridView3.Rows[6].HeaderCell.Value = "主加热最大电阻报警值(mohm)";
            this.DataGridView3.Rows[7].HeaderCell.Value = "底部加热最小电阻报警值(mohm)";
            this.DataGridView3.Rows[8].HeaderCell.Value = "底部加热最大电阻报警值(mohm)";
            this.DataGridView3.Rows[9].HeaderCell.Value = "热屏位置上限报警值(mm)";
            this.DataGridView3.Rows[10].HeaderCell.Value = "热屏位置下限报警值(mm)";
            this.DataGridView3.Rows[11].HeaderCell.Value = "液口距保护屏蔽时间(s)";
            for (int i = 12; i <= 19; i++)
                this.DataGridView3.Rows[i].Visible = false;
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ProcSel.AgreeEdit == 1)
                {
                    SmallKey fsra = new SmallKey();
                    fsra.ImportData(DataGridView1.CurrentCell, new Point(550, 232));
                    fsra.ShowDialog();
                }
            }
        }
        private void DataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ProcSel.AgreeEdit == 1)
                {
                    object LastTemp = DataGridView2.CurrentCell.Value;
                    SmallKey fsra = new SmallKey();
                    fsra.ImportData(DataGridView2.CurrentCell, new Point(550, 232));
                    fsra.ShowDialog();
                    //if (e.RowIndex == 0 && DataGridView2.CurrentCell.Value.ToString() != "" && Convert.ToDouble(DataGridView2.CurrentCell.Value) < 12)
                    //{
                    //    DataGridView2.CurrentCell.Value = LastTemp;
                    //    MessageBox.Show("警告：视觉液口距保护值小于12mm！");
                    //}
                    //if (e.RowIndex == 1 && DataGridView2.CurrentCell.Value.ToString() != "" && Convert.ToDouble(DataGridView2.CurrentCell.Value) < 12)
                    //{
                    //    DataGridView2.CurrentCell.Value = LastTemp;
                    //    MessageBox.Show("警告：重量液口距保护值小于12mm！");
                    //}
                }
            }
        }
        private void DataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ProcSel.AgreeEdit == 1)
                {
                    SmallKey fsra = new SmallKey();
                    fsra.ImportData(DataGridView3.CurrentCell, new Point(550, 232));
                    fsra.ShowDialog();
                }
            }
        }
        private void DataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (ProcSel.AgreeEdit == 1)
                {
                    SmallKey sk = new SmallKey();
                    if (Cursor.Position.X >= 658)
                    {
                        sk.ImportData(DataGridView4.CurrentCell, new Point(200, 232));
                    }
                    else
                    {
                        sk.ImportData(DataGridView4.CurrentCell, new Point(768, 232));
                    }
                    sk.ShowDialog();
                }
            }
        }

        private void ProcStab1_Load(object sender, System.EventArgs e)
        {
            TabPage4.Parent = null;
        }

        public IEnumerable<DataGridView> ActiveDataGridViews()
        {
            yield return DataGridView1;
            yield return DataGridView2;
            yield return DataGridView3;
        }
    }
}
