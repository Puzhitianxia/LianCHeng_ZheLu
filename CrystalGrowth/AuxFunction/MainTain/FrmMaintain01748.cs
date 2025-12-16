using CrystalGrowth.Unities;
using S7.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrystalGrowth.AuxFunction.MainTain
{
    public partial class FrmMaintain01748 : Form
    {
        private Label LastLabel;
        private int DataType = 0;
        readonly ModuleVar[] MVar;
        private int DataNum = 0;
        public FrmMaintain01748()
        {
            InitializeComponent();
            MVar = new ModuleVar[33];
            DataGridView1.Rows.Add(32);
            LabCPU2_Set();
            LastLabel = LabCPU2;
            MultiLang.Change(Name, Controls);
        }

        private void BtnTempSW_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmTempSW temp = new FrmTempSW();
            FrmSwitch.Open(temp, 141, new Point(0, 130), new Size(1366, 638));
            temp.Show();
            FrmSwitch.LastForm = temp;
        }

        private void BtnPerFac_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmPerFac temp = new FrmPerFac();
            FrmSwitch.Open(temp, 142, new Point(0, 130), new Size(1366, 638));
            temp.Show();
            FrmSwitch.LastForm = temp;
        }

        private void BtnLimSW_Click(object sender, EventArgs e)
        {
            FrmSwitch.LastForm.Close();
            FrmLimitSW temp = new FrmLimitSW();
            FrmSwitch.Open(temp, 143, new Point(0, 130), new Size(1366, 638));
            temp.Show();
            FrmSwitch.LastForm = temp;
        }

        private void LabDI1_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabDI1_1)
            {
                CleanValid();
                ViewSet(LabDI1_1);
                LastLabel = LabDI1_1;
                DataType = 1;
                DataNum = 8;
                MVar[1].Name = "电极1超温";
                MVar[2].Name = "电极5超温";
                MVar[3].Name = "电极2超温";
                MVar[4].Name = "电极6超温";
                MVar[5].Name = "电极3超温";
                MVar[6].Name = "炉底超温";
                MVar[7].Name = "电极4超温";
                MVar[8].Name = "副室下降到位";
                MVar[1].Index = 6;
                MVar[2].Index = 7;
                MVar[3].Index = 10;
                MVar[4].Index = 8;
                MVar[5].Index = 9;
                MVar[6].Index = 12;
                MVar[7].Index = 5;
                MVar[8].Index = 77;
            }
        }

        private void LabCPU2_Click(object sender, EventArgs e)
        {
            if (LabCPU2 != LastLabel)
            {
                ViewSet(LabCPU2);
                LastLabel = LabCPU2;
                LabCPU2_Set();
            }
        }

        private void LabCPU2_Set()
        {
            DataType = 0;
            DataNum = 9;
            MVar[1].Name = "PROFINET_1通讯状态";
            MVar[2].Name = "PROFINET_2通讯状态";
            MVar[3].Name = "PROFINET_3通讯状态";
            MVar[4].Name = "PROFINET_4通讯状态";
            MVar[5].Name = "PROFINET_5通讯状态";
            MVar[6].Name = "PROFINET_6通讯状态";
            MVar[7].Name = "PROFINET_7通讯状态";
            MVar[8].Name = "PROFINET_8通讯状态";
            MVar[9].Name = "PROFINET_9通讯状态";
            MVar[1].Index = 17;
            MVar[2].Index = 18;
            MVar[3].Index = 19;
            MVar[4].Index = 20;
            MVar[5].Index = 21;
            MVar[6].Index = 22;
            MVar[7].Index = 23;
            MVar[8].Index = 24;
            MVar[9].Index = 25;
            BtnClearZero.Visible = false;
        }
        private void ViewSet(Label label)
        {
            LastLabel.BackColor = Color.White;
            LastLabel.ForeColor = Color.Black;
            label.BackColor = Color.Black;
            label.ForeColor = Color.White;
            // 清空显示列表
            for (int i = 0; i < 32; i++)
            {
                DataGridView1.Rows[i].Cells[0].Value = "";
                DataGridView1.Rows[i].Cells[1].Value = "";
                MVar[i].Name = "";
            }
            BtnClearZero.Visible = false;
        }

        private void ViewDisplay()
        {
            for (int i = 1; i <= DataNum; i++)
            {
                DataGridView1.Rows[i - 1].Cells[0].Value = MVar[i].Name.Trans();
            }
            switch (DataType)
            {
                case 0:     //CPU
                    for (int i = 1; i <= DataNum; i++)
                    {
                        DataGridView1.Rows[i - 1].Cells[1].Value = PLC.ReadComm[MVar[i].Index] == 1 ? "ON" : "OFF";
                    }
                    break;
                case 1:     //数字量输入
                    for (int i = 1; i <= DataNum; i++)
                    {
                        if (MVar[i].Flag)
                        {
                            DataGridView1.Rows[i - 1].Cells[1].Value = "----";
                        }
                        else
                        {
                            DataGridView1.Rows[i - 1].Cells[1].Value = PLC.ReadStatusIn[MVar[i].Index] == 1 ? "ON" : "OFF";
                        }
                    }
                    break;
                case 2:     //数字量输出
                    for (int i = 1; i <= DataNum; i++)
                    {
                        if (MVar[i].Flag)
                        {
                            DataGridView1.Rows[i - 1].Cells[1].Value = "----";
                        }
                        else
                        {
                            DataGridView1.Rows[i - 1].Cells[1].Value = PLC.ReadStatusOut[MVar[i].Index] == 1 ? "ON" : "OFF";
                        }
                    }
                    break;
                case 3:     //模拟量输入
                    for (int i = 1; i <= DataNum; i++)
                    {
                        if (MVar[i].Flag)
                        {
                            DataGridView1.Rows[i - 1].Cells[1].Value = "----";
                        }
                        else
                        {
                            DataGridView1.Rows[i - 1].Cells[1].Value = DataCovert.Analog(PLC.ReadAnalogIn[MVar[i].Index], MVar[i].Type);
                        }
                    }
                    break;
                case 4:     //模拟量输出
                    for (int i = 1; i <= DataNum; i++)
                    {
                        DataGridView1.Rows[i - 1].Cells[1].Value = MVar[i].Flag == false ? DataCovert.Analog(PLC.ReadAnalogOut[MVar[i].Index], MVar[i].Type) : "----";
                    }
                    break;
                case 5:// 计数模块
                    DataGridView1.Rows[0].Cells[1].Value = Math.Round(PLC.ReadOthersValue[MVar[1].Index], 0);
                    break;
                case 6:  // 称重模块
                    DataGridView1.Rows[0].Cells[1].Value = Math.Round(PLC.ReadAnalogValue[9], 2).ToString("f2");
                    DataGridView1.Rows[1].Cells[1].Value = Math.Round(PLC.ReadOthersValue[18], 0);
                    break;
                case 7:  // 晶升电机
                    DataGridView1.Rows[0].Cells[1].Value = Math.Round(PLC.ReadOthersValue[16], 0);
                    DataGridView1.Rows[1].Cells[1].Value = Math.Round(PLC.ReadOthersValue[17], 1).ToString("f1");
                    break;
                case 8:  // 埚升电机
                    DataGridView1.Rows[0].Cells[1].Value = Math.Round(PLC.ReadOthersValue[14], 0);
                    DataGridView1.Rows[1].Cells[1].Value = Math.Round(PLC.ReadOthersValue[15], 1).ToString("f1");
                    break;
            }
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            ReadDataShow();
        }

        private void ReadDataShow()
        {
            if (PLC.IsConn)
            {
                Comm_CPU.BackColor = Color.Lime;
            }
            else
            {
                Comm_CPU.BackColor = Color.Red;
            }
            if (PLC.ReadComm[17] == 1)
            {
                Comm_1.BackColor = Color.Lime;
            }
            else
            {
                Comm_1.BackColor = Color.Red;
            }
            if (PLC.ReadComm[18] == 1)
            {
                Comm_2.BackColor = Color.Lime;
            }
            else
            {
                Comm_2.BackColor = Color.Red;
            }
            if (PLC.ReadComm[19] == 1)
            {
                Comm_3.BackColor = Color.Lime;
            }
            else
            {
                Comm_3.BackColor = Color.Red;
            }
            if (PLC.ReadComm[20] == 1)
            {
                Comm_4.BackColor = Color.Lime;
            }
            else
            {
                Comm_4.BackColor = Color.Red;
            }
            if (PLC.ReadComm[21] == 1)
            {
                Comm_5.BackColor = Color.Lime;
            }
            else
            {
                Comm_5.BackColor = Color.Red;
            }
            if (PLC.ReadComm[22] == 1)
            {
                Comm_6.BackColor = Color.Lime;
            }
            else
            {
                Comm_6.BackColor = Color.Red;
            }
            if (PLC.ReadComm[23] == 1)
            {
                Comm_7.BackColor = Color.Lime;
            }
            else
            {
                Comm_7.BackColor = Color.Red;
            }
            if (PLC.ReadComm[24] == 1)
            {
                Comm_8.BackColor = Color.Lime;
            }
            else
            {
                Comm_8.BackColor = Color.Red;
            }
            if (PLC.ReadComm[25] == 1)
            {
                Comm_9.BackColor = Color.Lime;
            }
            else
            {
                Comm_9.BackColor = Color.Red;
            }
            ViewDisplay();
            LabSLMotorStatus.Text = PLC.ReadOthersValue[23].ToString();
            LabCLMotorStatus.Text = PLC.ReadOthersValue[24].ToString();
            LabSLMotorStatus2.Text = string.Concat("0x", Convert.ToString(PLC.ReadAnalogIn[33], 16));
            LabCLMotorStatus2.Text = string.Concat("0x", Convert.ToString(PLC.ReadAnalogIn[34], 16));
        }

        private void CleanValid()
        {
            for (int i = 1; i <= 32; i++)
            {
                MVar[i].Flag = false;
            }
        }

        private void LabDI2_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabDI2_1)
            {
                CleanValid();
                ViewSet(LabDI2_1);
                LastLabel = LabDI2_1;
                DataType = 1;
                DataNum = 8;
                MVar[1].Name = "上副室-超温";
                MVar[2].Name = "备用";
                MVar[3].Name = "备用";
                MVar[4].Name = "备用";
                MVar[5].Name = "水冷屏上限位";
                MVar[6].Name = "副室右旋到位限";
                MVar[7].Name = "水冷屏下限位";
                MVar[8].Name = "主室锁";
                MVar[1].Index = 83;
                MVar[2].Flag = true;
                MVar[3].Flag = true;
                MVar[4].Flag = true;
                MVar[5].Index = 31;
                MVar[6].Index = 19;
                MVar[7].Index = 32;
                MVar[8].Index = 82;
            }
        }

        private void LabDI3_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabDI3_1)
            {
                CleanValid();
                ViewSet(LabDI3_1);
                LastLabel = LabDI3_1;
                DataType = 1;
                DataNum = 8;
                MVar[1].Name = "隔离阀超温";
                MVar[2].Name = "隔离阀板超温";
                MVar[3].Name = "炉盖超温";
                MVar[4].Name = "籽晶位置";
                MVar[5].Name = "炉盖关闭";
                MVar[6].Name = "副室超温";
                MVar[7].Name = "水冷屏出水超温";
                MVar[8].Name = "副室左旋到位";
                MVar[1].Index = 43;
                MVar[2].Index = 44;
                MVar[3].Index = 41;
                MVar[4].Index = 42;
                MVar[5].Index = 59;
                MVar[6].Index = 37;
                MVar[7].Index = 84;
                MVar[8].Index = 33;
            }
        }

        private void LabDI4_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabDI4_1)
            {
                CleanValid();
                ViewSet(LabDI4_1);
                LastLabel = LabDI4_1;
                DataType = 1;
                DataNum = 8;
                MVar[1].Name = "主室-超温";
                MVar[2].Name = "只升副室";
                MVar[3].Name = "压缩空气压力开关";
                MVar[4].Name = "副室锁紧环";
                MVar[5].Name = "坩埚轴超温";
                MVar[6].Name = "手柄2-籽晶点动升";
                MVar[7].Name = "水流量开关";
                MVar[8].Name = "手柄2-籽晶点动降";
                MVar[1].Index = 11;
                MVar[2].Index = 39;
                MVar[3].Index = 17;
                MVar[4].Index = 38;
                MVar[5].Index = 24;
                MVar[6].Index = 86;
                MVar[7].Index = 18;
                MVar[8].Index = 87;
            }
        }

        private void LabDI5_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabDI5_1)
            {
                CleanValid();
                ViewSet(LabDI5_1);
                LastLabel = LabDI5_1;
                DataType = 1;
                DataNum = 4;
                MVar[1].Name = "主室左旋转限位";
                MVar[2].Name = "主室右旋转限位";
                MVar[3].Name = "主室升限位";
                MVar[4].Name = "主室降限位";
                MVar[1].Index = 55;
                MVar[2].Index = 56;
                MVar[3].Index = 35;
                MVar[4].Index = 76;
            }
        }

        private void LabDI6_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabDI6_1)
            {
                CleanValid();
                ViewSet(LabDI6_1);
                LastLabel = LabDI6_1;
                DataType = 1;
                DataNum = 4;
                MVar[1].Name = "隔离阀板升";
                MVar[2].Name = "隔离阀关";
                MVar[3].Name = "隔离阀板降";
                MVar[4].Name = "隔离阀开";
                MVar[1].Index = 47;
                MVar[2].Index = 34;
                MVar[3].Index = 48;
                MVar[4].Index = 36;
            }
        }

        private void LabDI7_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabDI7_1)
            {
                CleanValid();
                ViewSet(LabDI7_1);
                LastLabel = LabDI7_1;
                DataType = 1;
                DataNum = 4;
                MVar[1].Name = "备用";
                MVar[2].Name = "副室升限位";
                MVar[3].Name = "备用";
                MVar[4].Name = "氩气压力开关";
                MVar[1].Flag = true;
                MVar[2].Index = 40;
                MVar[3].Flag = true;
                MVar[4].Index = 85;
            }
        }

        private void LabDO1_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "备用";
                MVar[2].Name = "1Torr真空计";
                MVar[3].Name = "液压泵使能";
                MVar[4].Name = "坩埚制动";
                MVar[1].Flag = true;
                MVar[2].Index = 24;
                MVar[3].Index = 3;
                MVar[4].Index = 28;
            }
        }

        private void LabDO2_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "副室升输出";
                MVar[2].Name = "副室降输出";
                MVar[3].Name = "主室升输出";
                MVar[4].Name = "主室降输出";
                MVar[1].Index = 5;
                MVar[2].Index = 6;
                MVar[3].Index = 7;
                MVar[4].Index = 8;
            }
        }

        private void LabDO3_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "热屏/副室旋转选择";
                MVar[2].Name = "备用";
                MVar[3].Name = "副室/主室旋转选择";
                MVar[4].Name = "备用";
                MVar[1].Index = 35;
                MVar[2].Flag = true;
                MVar[3].Index = 36;
                MVar[4].Flag = true;
            }
        }

        private void LabDO4_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "隔离阀板升输出";
                MVar[2].Name = "隔离阀关输出";
                MVar[3].Name = "隔离阀板降输出";
                MVar[4].Name = "隔离阀开输出";
                MVar[1].Index = 39;
                MVar[2].Index = 42;
                MVar[3].Index = 40;
                MVar[4].Index = 41;
            }
        }

        private void LabDO5_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "直流电机使能";
                MVar[2].Name = "电动针阀";
                MVar[3].Name = "节流电磁阀";
                MVar[4].Name = "备用";
                MVar[1].Index = 33;
                MVar[2].Index = 26;
                MVar[3].Index = 27;
                MVar[4].Flag = true;
            }
        }

        private void LabCount1_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 5;
                DataNum = 1;
                MVar[1].Name = "坩埚原始位置计数";
                MVar[1].Index = 5;
            }
        }

        private void LabAI1_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 3;
                DataNum = 2;
                MVar[1].Name = "主室低压力(V)";
                MVar[2].Name = "主室压力(V)";
                MVar[1].Index = 3;
                MVar[2].Index = 4;
                MVar[1].Type = 1;
                MVar[2].Type = 1;
            }
        }

        private void LabAI2_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 3;
                DataNum = 2;
                MVar[1].Name = "热场高温计";
                MVar[2].Name = "液面高温计";
                MVar[1].Index = 2;
                MVar[2].Index = 27;
            }
        }

        private void LabAI3_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 3;
                DataNum = 2;
                MVar[1].Name = "主真空阀开度(ma)";
                MVar[2].Name = "电动针阀开度(ma)";
                MVar[1].Index = 5;
                MVar[2].Index = 35;
                MVar[1].Type = 3;
                MVar[2].Type = 3;
            }
        }

        private void LabAI4_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 3;
                DataNum = 2;
                MVar[1].Name = "主出水流量";
                MVar[2].Name = "主出水温度";
                MVar[1].Index = 6;
                MVar[2].Index = 36;
                MVar[1].Type = 3;
                MVar[2].Type = 3;
            }
        }

        private void LabAI5_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 3;
                DataNum = 2;
                MVar[1].Name = "质量流量计(V)";
                MVar[2].Name = "氩气流量反馈";
                MVar[1].Index = 25;
                MVar[2].Index = 26;
                MVar[1].Type = 2;
                MVar[2].Type = 1;
            }
        }

        private void LabAI6_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 3;
                DataNum = 2;
                MVar[1].Name = "备用";
                MVar[2].Name = "备用";
                MVar[1].Flag = true;
                MVar[2].Flag = true;
            }
        }

        private void LabAI7_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 3;
                DataNum = 2;
                MVar[1].Name = "水冷屏流量(ma)";
                MVar[2].Name = "备用";
                MVar[1].Flag = true;
                MVar[2].Flag = true;
            }
        }

        private void LabAO1_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 4;
                DataNum = 2;
                MVar[1].Name = "主真空阀输出(ma)";
                MVar[2].Name = "电动针阀输出(ma)";
                MVar[1].Index = 1;
                MVar[2].Index = 2;
                MVar[1].Type = 3;
                MVar[2].Type = 3;
            }
        }

        private void LabAO2_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 4;
                DataNum = 2;
                MVar[1].Name = "直流电源输出(V)";
                MVar[2].Name = "氩气流量输出(V)";
                MVar[1].Index = 4;
                MVar[2].Index = 3;
                MVar[1].Type = 1;
                MVar[2].Type = 2;
            }
        }

        private void LabCount2_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 5;
                DataNum = 1;
                MVar[1].Name = "热屏原始位置计数";
                MVar[1].Index = 30;
            }
        }

        private void LabDI8_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 1;
                DataNum = 4;
                MVar[1].Name = "晶体吊具升";
                MVar[2].Name = "晶体吊具高速";
                MVar[3].Name = "晶体吊具降";
                MVar[4].Name = "晶体吊具低速";
                MVar[1].Index = 88;
                MVar[2].Index = 90;
                MVar[3].Index = 89;
                MVar[4].Index = 91;
            }
        }

        private void LabDI9_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 1;
                DataNum = 8;
                MVar[1].Name = "干泵运行";
                MVar[2].Name = "干泵报警";
                MVar[3].Name = "增压泵状态";
                MVar[4].Name = "干泵本地/远程";
                MVar[5].Name = "干泵警告";
                MVar[6].Name = "备用";
                MVar[7].Name = "备用";
                MVar[8].Name = "备用";
                MVar[1].Index = 15;
                MVar[2].Index = 66;
                MVar[3].Index = 92;
                MVar[4].Index = 67;
                MVar[5].Index = 68;
                MVar[6].Flag = true;
                MVar[7].Flag = true;
                MVar[8].Flag = true;
            }
        }

        private void LabDO6_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "干泵控制";
                MVar[2].Name = "增压泵控制";
                MVar[3].Name = "干泵激活";
                MVar[4].Name = "备用";
                MVar[1].Index = 15;
                MVar[2].Index = 23;
                MVar[3].Index = 16;
                MVar[4].Flag = true;
            }
        }

        private void LabDI0_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 1;
                DataNum = 8;
                MVar[1].Name = "主室升";
                MVar[2].Name = "副室降";
                MVar[3].Name = "副室升";
                MVar[4].Name = "埚转电机使能";
                MVar[5].Name = "埚升电机使能";
                MVar[6].Name = "晶转电机使能";
                MVar[7].Name = "主室降";
                MVar[8].Name = "晶升电机使能";
                MVar[1].Index = 53;
                MVar[2].Index = 50;
                MVar[3].Index = 49;
                MVar[4].Index = 29;
                MVar[5].Index = 79;
                MVar[6].Index = 30;
                MVar[7].Index = 54;
                MVar[8].Index = 80;
            }
        }

        private void LabDI1_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 1;
                DataNum = 4;
                MVar[1].Name = "紧急备用";
                MVar[2].Name = "备用";
                MVar[3].Name = "籽晶熔接";
                MVar[4].Name = "备用";
                MVar[1].Index = 25;
                MVar[2].Flag = true;
                MVar[3].Index = 20;
                MVar[4].Flag = true;
            }
        }

        private void LabDI2_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 1;
                DataNum = 4;
                MVar[1].Name = "加热器开";
                MVar[2].Name = "加热器交流供电";
                MVar[3].Name = "主真空泵连锁";
                MVar[4].Name = "副真空泵开";
                MVar[1].Index = 13;
                MVar[2].Index = 14;
                MVar[3].Index = 22;
                MVar[4].Index = 16;
            }
        }

        private void LabDI3_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 1;
                DataNum = 4;
                MVar[1].Name = "备用";
                MVar[2].Name = "引晶器快升";
                MVar[3].Name = "手动引晶器点动";
                MVar[4].Name = "引晶器快降";
                MVar[1].Flag = true;
                MVar[2].Index = 26;
                MVar[3].Index = 27;
                MVar[4].Index = 28;
            }
        }

        private void LabDO1_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "报警声音";
                MVar[2].Name = "PLC状态";
                MVar[3].Name = "上升互锁状态";
                MVar[4].Name = "加热灯闪烁";
                MVar[1].Index = 25;
                MVar[2].Index = 2;
                MVar[3].Index = 12;
                MVar[4].Index = 4;
            }
        }

        private void LabDO2_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 2;
                MVar[1].Name = "主真空阀输出";
                MVar[2].Name = "副真空阀输出";
                MVar[1].Index = 9;
                MVar[2].Index = 10;
            }
        }

        private void LabDO3_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 2;
                MVar[1].Name = "下氩气阀输出";
                MVar[2].Name = "上氩气阀输出";
                MVar[1].Index = 13;
                MVar[2].Index = 14;
            }
        }

        private void LabDO4_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 2;
                MVar[1].Name = "副室上快充阀输出";
                MVar[2].Name = "备用";
                MVar[1].Index = 19;
                MVar[2].Flag = true;
            }
        }

        private void LabDO5_0_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 2;
                DataNum = 4;
                MVar[1].Name = "红色指示灯";
                MVar[2].Name = "黄色指示灯";
                MVar[3].Name = "绿色指示灯";
                MVar[4].Name = "备用";
                MVar[1].Index = 29;
                MVar[2].Index = 30;
                MVar[3].Index = 31;
                MVar[4].Flag = true;
            }
        }

        private void LabCount_2_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 5;
                DataNum = 1;
                MVar[1].Name = "籽晶原始位置计数";
                MVar[1].Index = 6;
            }
        }

        private void LabSiware_1_Click(object sender, EventArgs e)
        {
            if (LastLabel != (Label)sender)
            {
                CleanValid();
                ViewSet((Label)sender);
                LastLabel = (Label)sender;
                DataType = 6;
                DataNum = 2;
                MVar[1].Name = "原始重量(kg)";
                MVar[2].Name = "称重状态码";
            }
        }

        private void BtnCRReset_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnCRReset))
            {
                PLC.SendBit(30, 88, 1);
            }
        }

        private void BtnSRReset_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnSRReset))
            {
                PLC.SendBit(30, 89, 1);
            }
        }

        private void BtnClearZero_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnClearZero))
            {
                PLC.SendBit(30, 114, 1);
            }
        }

        private void BtnSLReset_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnClearZero))
            {
                PLC.SendBit(30, 116, 1);
            }
        }
    }
}
