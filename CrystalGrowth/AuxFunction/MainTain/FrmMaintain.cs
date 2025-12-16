using CrystalGrowth.Unities;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CrystalGrowth.AuxFunction.MainTain
{
    internal struct ModuleVar
    {
        public string Name;
        public int Index;
        public bool Flag;
        public int Type;
    }
    internal partial class FrmMaintain : Form
    {
        private Label LastLabel;
        private int DataType = 0;
        readonly ModuleVar[] MVar;
        private int DataNum = 0;
        public FrmMaintain()
        {
            InitializeComponent();
            MVar = new ModuleVar[33];
            DataGridView1.Rows.Add(32);
            LastLabel = CPU1;
            MultiLang.Change(Name, Controls);
        }
        private void FrmMaintain_Load(object sender, EventArgs e)
        {
            CPU1.BackColor = Color.Black;
            CPU1.ForeColor = Color.White;
            CPU_Set();
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            Comm_CPU.BackColor = PLC.IsConn ? Color.Lime : Color.Red;       // PLC通讯状态          
            Comm_mod.BackColor = PLC.ReadComm[17] == 1 ? Color.Lime : Color.Red;// 加热电源通讯状态
            Comm_SL.BackColor = PLC.ReadComm[18] == 1 ? Color.Lime : Color.Red;// 晶升电机通讯状态
            Comm_CL.BackColor = PLC.ReadComm[19] == 1 ? Color.Lime : Color.Red;// 锅升电机通讯状态          
            Comm_SR.BackColor = PLC.ReadComm[20] == 1 ? Color.Lime : Color.Red;// 晶转电机通讯状态
            Comm_CR.BackColor = PLC.ReadComm[21] == 1 ? Color.Lime : Color.Red;// 锅转电机通讯状态
            Comm_SM.BackColor = PLC.ReadComm[22] == 1 ? Color.Lime : Color.Red; // 热屏电机通讯状态
            Comm_Htr.BackColor = PLC.ReadComm[23] == 1 ? Color.Lime : Color.Red; // 刷新各站点属性状态
            Comm_Smart200.BackColor = PLC.ReadComm[28] == 1 ? Color.Lime : Color.Red;
            ViewDisplay();
            LabSLMotorStatus.Text = PLC.ReadOthersValue[23].ToString();
            LabCLMotorStatus.Text = PLC.ReadOthersValue[24].ToString();
            LabSLMotorStatus2.Text = string.Concat("0x", Convert.ToString(PLC.ReadAnalogIn[33], 16));
            LabCLMotorStatus2.Text = string.Concat("0x", Convert.ToString(PLC.ReadAnalogIn[34], 16));
            //LabCRMotorStatus2.Text = string.Concat("0x", Convert.ToString(PLC.ReadAnalogIn[38], 16));
            //LabSRMotorStatus2.Text = string.Concat("0x", Convert.ToString(PLC.ReadAnalogIn[39], 16));
            //LabSMotorStatus2.Text = string.Concat("0x", Convert.ToString(PLC.ReadAnalogIn[40], 16));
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
                case 5:     
                    DataGridView1.Rows[0].Cells[1].Value = Math.Round(PLC.ReadOthersValue[6], 0);//晶升电机                                                                                             
                    DataGridView1.Rows[1].Cells[1].Value = Math.Round(PLC.ReadOthersValue[5], 0);//埚升电机
                    //DataGridView1.Rows[2].Cells[1].Value = Math.Round(PLC.ReadOthersValue[32], 0); //主热屏 
                    DataGridView1.Rows[3].Cells[1].Value = Math.Round(PLC.ReadOthersValue[30], 0); //从热屏
                    break;
            }
        }
        private void CleanValid()
        {
            for (int i = 1; i <= 32; i++)
            {
                MVar[i].Flag = false;
            }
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
        private void BtnClearZero_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnClearZero))
            {
                PLC.SendBit(30, 114, 1);
            }
        }
        private void BtnSLReset_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 89, 1);
        }
        private void BtnCRReset_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 88, 1);
        }
        private void BtnSRReset_Click(object sender, EventArgs e)
        {
            PLC.SendBit(30, 116, 1);
        }
        private void CPU1_Click(object sender, EventArgs e)
        {
            if (CPU1 != LastLabel)
            {
                ViewSet(CPU1);
                LastLabel = CPU1;
                CPU_Set();
            }
        }
        private void CPU_Set()
        {
            DataType = 0;
            DataNum = 7;
            MVar[1].Name = "PROFINET_2晶升电机通讯状态";
            MVar[2].Name = "PROFINET_3埚升电机通讯状态";
            MVar[3].Name = "PROFINET_4晶转电机通讯状态";
            MVar[4].Name = "PROFINET_5埚转电机通讯状态";
            MVar[5].Name = "PROFINET_6热屏电机通讯状态";
            MVar[6].Name = "PROFINET_7加热电源通讯状态";
            MVar[7].Name = "ROFINET Smart通讯状态";
            MVar[1].Index = 18;
            MVar[2].Index = 19;
            MVar[3].Index = 20;
            MVar[4].Index = 21;
            MVar[5].Index = 22;
            MVar[6].Index = 23;
            MVar[7].Index = 28;
            BtnClearZero.Visible = false;
        }
        private void AI1_Click(object sender, EventArgs e)
        {
            if (LastLabel != AI1)
            {
                CleanValid();
                ViewSet(AI1);
                LastLabel = AI1;
                DataType = 3;
                DataNum = 8;
                MVar[1].Name = "主室真空计100Torr(AI1/0-10V)";
                MVar[2].Name = "干泵频率反馈(AI2/0-10V)";
                MVar[3].Name = "副室真空计1000Torr(AI3/0-10V)";
                MVar[4].Name = "称重信号(AI4/0-10V)";
                MVar[5].Name = "主室真空计1Torr(AI5/0-10V)";
                MVar[6].Name = "备用1(AI6)";
                MVar[7].Name = "备用2(AI7)";
                MVar[8].Name = "备用3(AI8)";
                MVar[1].Index = 4;
                MVar[2].Index = 5;
                MVar[3].Index = 26;
                MVar[4].Index = 32;
                MVar[5].Index = 3;
                MVar[6].Flag = true;
                MVar[7].Flag = true;
                MVar[8].Flag = true;
                MVar[1].Type = 1;
                MVar[2].Type = 1;
                MVar[3].Type = 1;
                MVar[4].Type = 1;
                MVar[5].Type = 1;
            }
        }
        private void DI1_Click(object sender, EventArgs e)
        {
            if (LastLabel != DI1)
            {
                CleanValid();
                ViewSet(DI1);
                LastLabel = DI1;
                DataType = 1;
                DataNum = 16;
                MVar[1].Name = "底加热正电极超温开关(I0.0)";
                MVar[2].Name = "底加热负电极超温开关(I0.1)";
                MVar[3].Name = "主加热正电极超温开关(I0.2)";
                MVar[4].Name = "主加热负电极超温开关(I0.3)";        
                MVar[5].Name = "炉底盘超温开关(I0.4)";
                MVar[6].Name = "坩埚轴超温开关(I0.5)";
                MVar[7].Name = "下炉室超温开关(I0.6)";
                MVar[8].Name = "上炉室超温开关(I0.7)";
                MVar[9].Name = "副室超温开关(I1.0)";
                MVar[10].Name = "UPS电池异常(I1.1)";
                MVar[11].Name = "UPS市电故障(I1.2)";
                MVar[12].Name = "主室提升爪左锁紧限位(I1.3)";
                MVar[13].Name = "主室提升爪左松开限位(I1.4)";
                MVar[14].Name = "液压站超压异常(I1.5)";
                MVar[15].Name = "主室提升爪右锁紧限位(I1.6)";
                MVar[16].Name = "主室提升爪右松开限位(I1.7)";
                MVar[1].Index = 9;
                MVar[2].Index = 5;
                MVar[3].Index = 6;
                MVar[4].Index = 10;
                MVar[5].Index = 12;
                MVar[6].Index = 24;
                MVar[7].Index = 75;
                MVar[8].Index = 79;
                MVar[9].Index = 37;
                MVar[10].Index = 62;
                MVar[11].Index = 63;
                MVar[12].Index = 84;
                MVar[13].Index = 87;
                MVar[14].Index = 98;
                MVar[15].Index = 85;
                MVar[16].Index = 88;
            }
        }
        private void DI2_Click(object sender, EventArgs e)
        {
            if (LastLabel != DI2)
            {
                CleanValid();
                ViewSet(DI2);
                LastLabel = DI2;
                DataType = 1;
                DataNum = 16;
                MVar[1].Name = "旋片阀升限位(I2.0)";
                MVar[2].Name = "旋片阀降限位(I2.1)";
                MVar[3].Name = "旋片阀开限位(I2.2)";
                MVar[4].Name = "旋片阀关限位(I2.3)";
                MVar[5].Name = "隔离阀腔超温开关(I2.4)";
                MVar[6].Name = "隔离阀板超温开关(I2.5)";
                MVar[7].Name = "炉盖超温开关(I2.6)";
                MVar[8].Name = "水冷屏超温开关(I2.7)";
                MVar[9].Name = "籽晶位置传感器接收(I3.0)";
                MVar[10].Name = "籽晶熔接检测(I3.1)";
                MVar[11].Name= "只升副室限位(I3.2)";
                MVar[12].Name = "副室炉盖锁限位(I3.3)";
                MVar[13].Name = "安全气缸上限位(I3.4)";
                MVar[14].Name = "安全气缸下限位(I3.5)";
                MVar[15].Name= "接晶架上限位(I3.6)";
                MVar[16].Name= "接晶架下限位(I3.7)";
                MVar[1].Index = 47;
                MVar[2].Index = 48;
                MVar[3].Index = 36;
                MVar[4].Index = 34;
                MVar[5].Index = 43;
                MVar[6].Index = 44;
                MVar[7].Index = 41;
                MVar[8].Index = 70;
                MVar[9].Index = 42;
                MVar[10].Index = 20;
                MVar[11].Index = 39;
                MVar[12].Index = 38;
                MVar[13].Index = 81;
                MVar[14].Index = 82;
                MVar[15].Index = 45;
                MVar[16].Index = 46;
            }
        }
        private void DI3_Click(object sender, EventArgs e)
        {
            if (LastLabel != DI3)
            {
                CleanValid();
                ViewSet(DI3);
                LastLabel = DI3;
                DataType = 1;
                DataNum = 16;
                MVar[1].Name = "副室左旋限位(I4.0)";
                MVar[2].Name = "副室右旋限位(I4.1)";
                MVar[3].Name = "副室上升限位(I4.2)";
                MVar[4].Name = "副室下降限位(I4.3)";
                MVar[5].Name = "副室半升限位(I4.4)";
                MVar[6].Name = "副室变速限位(I4.5)";
                MVar[7].Name = "副室中限位(I4.6)";
                MVar[8].Name = "备用(I4.7)";
                MVar[9].Name = "主室左旋限位(I5.0)";
                MVar[10].Name = "主室右旋限位(I5.1)";
                MVar[11].Name = "主室上升限位(I5.2)";
                MVar[12].Name = "主室下降限位(I5.3)";
                MVar[13].Name = "主室半升限位(I5.4)";
                MVar[14].Name = "备用1(I5.5)";
                MVar[15].Name = "备用2(I5.6)";
                MVar[16].Name = "备用3(I5.7)";
                MVar[1].Index = 33;
                MVar[2].Index = 19;
                MVar[3].Index = 40;
                MVar[4].Index = 77;
                MVar[5].Index = 93;
                MVar[6].Index = 95;
                MVar[7].Flag = true; ;
                MVar[8].Flag = true;
                MVar[9].Index = 55;
                MVar[10].Index = 56;
                MVar[11].Index = 35;
                MVar[12].Index = 76;
                MVar[13].Index = 92;
                MVar[14].Flag = true;
                MVar[15].Flag = true;
                MVar[16].Flag = true;
            }
        }
        private void DI4_Click(object sender, EventArgs e)
        {
            if (LastLabel != DI4)
            {
                CleanValid();
                ViewSet(DI4);
                LastLabel = DI4;
                DataType = 1;
                DataNum = 16;
                MVar[1].Name = "加热电源运行(I6.0)";
                MVar[2].Name = "主电源开反馈(I6.1)";
                MVar[3].Name = "底电源开反馈(I6.2)";
                MVar[4].Name = "主泵警告(I6.3)";
                MVar[5].Name = "主泵报警(I6.4)";
                MVar[6].Name = "主泵远程/就地(I6.5)";
                MVar[7].Name = "主真空泵运行反馈(I6.6)";
                MVar[8].Name = "过滤罐运行反馈(I6.7)";
                MVar[9].Name = "炉盖加热互锁限位反馈(I7.0)";
                MVar[10].Name = "主水流量开关(I7.1)";
                MVar[11].Name= "应急开关输入(I7.2)";
                MVar[12].Name = "副泵运行反馈(I7.3)";
                MVar[13].Name = "主室球阀开限位(I7.4)";
                MVar[14].Name = "主室球阀关限位(I7.5)";
                MVar[15].Name = "过滤罐报警(I7.6)";
                MVar[16].Name = "备用1(I7.7)";
                MVar[1].Index = 13;
                MVar[2].Index = 99;
                MVar[3].Index = 100;
                MVar[4].Index = 68;
                MVar[5].Index = 66;
                MVar[6].Index = 67;
                MVar[7].Index = 15;
                MVar[8].Index = 94;
                MVar[9].Index = 59;
                MVar[10].Index = 73;
                MVar[11].Index = 101;
                MVar[12].Index = 16;
                MVar[13].Index = 96;
                MVar[14].Index = 97;
                MVar[15].Index = 102;
                MVar[16].Flag = true;
            }
        }
        private void DI5_Click(object sender, EventArgs e)
        {
            if (LastLabel != DI5)
            {
                CleanValid();
                ViewSet(DI5);
                LastLabel = DI5;
                DataType = 1;
                DataNum = 16;
                MVar[1].Name = "引晶器点动(I8.0)";
                MVar[2].Name = "引晶器快升(I8.1)";
                MVar[3].Name = "引晶器快降(I8.2)";
                MVar[4].Name = "副室升按钮(I8.3)";
                MVar[5].Name = "副室降按钮(I8.4)";
                MVar[6].Name = "副室左旋按钮(I8.5)";
                MVar[7].Name = "副室右旋按钮(I8.6)";
                MVar[8].Name = "主室升按钮(I8.7)";
                MVar[9].Name = "主室降按钮(I9.0)";
                MVar[10].Name = "主室左旋按钮(I9.1)";
                MVar[11].Name = "主室右旋按钮(I9.2)";
                MVar[12].Name = "主室提升夹爪锁紧限位(I9.3)";
                MVar[13].Name = "主室提升夹爪松开限位(I9.4)";
                MVar[14].Name = "压缩空气开关(I9.5)";//
                MVar[15].Name = "氩气压力开关(I9.6)";//
                MVar[16].Name = "备用1(I9.7)";
                MVar[1].Index = 27;
                MVar[2].Index = 26;
                MVar[3].Index = 28;
                MVar[4].Index = 49;
                MVar[5].Index = 50;
                MVar[6].Index = 57;
                MVar[7].Index = 58;
                MVar[8].Index = 53;
                MVar[9].Index = 54;
                MVar[10].Index = 51;
                MVar[11].Index = 52;
                MVar[12].Index = 86;
                MVar[13].Index = 89;
                MVar[14].Index = 17;
                MVar[15].Index = 103;
                MVar[16].Flag = true;
            }
        }
        private void DQ1_Click(object sender, EventArgs e)
        {
            if (LastLabel != DQ1)
            {
                CleanValid();
                ViewSet(DQ1);
                LastLabel = DQ1;
                DataType = 2;
                DataNum = 16;
                MVar[1].Name = "接晶架打开(Q0.0)";
                MVar[2].Name = "接晶架关闭(Q0.1)";
                MVar[3].Name = "安全气缸上升(Q0.2)";
                MVar[4].Name = "安全气缸下降(Q0.3)";
                MVar[5].Name = "锁紧气缸左旋(Q0.4)";
                MVar[6].Name = "锁紧气缸右旋(Q0.5)";
                MVar[7].Name = "主室提升夹抓锁紧(Q0.6)";
                MVar[8].Name = "主室提升夹抓松开(Q0.7)";
                MVar[9].Name = "旋片阀升(Q1.0)";
                MVar[10].Name = "旋片阀降(Q1.1)";
                MVar[11].Name = "旋片阀开(Q1.2)";
                MVar[12].Name = "旋片阀关(Q1.3)";
                MVar[13].Name = "主室球阀(Q1.4)";
                MVar[14].Name = "副室挡板阀(Q1.5)";
                MVar[15].Name = "PLC开应急球阀(Q1.6)";
                MVar[16].Name = "PLC开副泵(Q1.7)";
                MVar[1].Index = 43;
                MVar[2].Index = 44;
                MVar[3].Index = 15;
                MVar[4].Index = 16;
                MVar[5].Index = 45;
                MVar[6].Index = 46;
                MVar[7].Index = 23;
                MVar[8].Index = 24;
                MVar[9].Index = 39;
                MVar[10].Index = 40;
                MVar[11].Index = 41;
                MVar[12].Index = 42;
                MVar[13].Index = 9;
                MVar[14].Index = 10;
                MVar[15].Index = 51;
                MVar[16].Index = 28;
            }
        }
        private void DQ2_Click(object sender, EventArgs e)
        {
            if (LastLabel != DQ2)
            {
                CleanValid();
                ViewSet(DQ2);
                LastLabel = DQ2;
                DataType = 2;
                DataNum = 16;
                MVar[1].Name = "上氩气阀(Q2.0)";
                MVar[2].Name = "下氩气阀(Q2.1)";
                MVar[3].Name = "快充氩气阀(Q2.2)";
                MVar[4].Name = "燃烧阀(Q2.3)";
                MVar[5].Name = "PLC加热器开(Q2.4)";
                MVar[6].Name = "PLC关主泵(Q2.5)";
                MVar[7].Name = "PLC关副泵(Q2.6)";
                MVar[8].Name = "双腔过滤罐切副罐(Q2.7)";
                MVar[9].Name = "风螺报警(Q3.0)";
                MVar[10].Name = "备用1(Q3.1)";
                MVar[11].Name = "备用2(Q3.2)";
                MVar[12].Name = "备用3(Q3.3)";
                MVar[13].Name = "备用4(Q3.4)";
                MVar[14].Name = "备用5(Q3.5)";
                MVar[15].Name = "备用6(Q3.6)";
                MVar[16].Name = "备用7(Q3.7)";
                MVar[1].Index = 14;
                MVar[2].Index = 13;
                MVar[3].Index = 19;
                MVar[4].Index = 18;
                MVar[5].Index = 37;
                MVar[6].Index = 12;
                MVar[7].Index = 32;
                MVar[8].Index = 38;
                MVar[9].Index = 26;
                MVar[10].Flag = true;
                MVar[11].Flag = true;
                MVar[12].Flag = true;
                MVar[13].Flag = true;
                MVar[14].Flag = true;
                MVar[15].Flag = true;
                MVar[16].Flag = true;
            }
        }
        private void DQ3_Click(object sender, EventArgs e)
        {
            if (LastLabel != DQ3)
            {
                CleanValid();
                ViewSet(DQ3);
                LastLabel = DQ3;
                DataType = 2;
                DataNum = 16;
                MVar[1].Name = "红色指示灯(Q4.0)";
                MVar[2].Name = "黄色指示灯(Q4.1)";
                MVar[3].Name = "绿色指示灯(Q4.2)";
                MVar[4].Name = "报警蜂鸣器(Q4.3)";
                MVar[5].Name = "副室电机左旋(Q4.4)";
                MVar[6].Name = "副室电机右旋(Q4.5)";
                MVar[7].Name = "主室电机左旋(Q4.6)";
                MVar[8].Name = "主室电机右旋(Q4.7)";
                MVar[9].Name = "副室升(Q5.0)";
                MVar[10].Name = "副室降(Q5.1)";
                MVar[11].Name = "副室快升(Q5.2)";
                MVar[12].Name = "副室快降(Q5.3)";
                MVar[13].Name = "主室升(Q5.4)";
                MVar[14].Name = "主室降(Q5.5)";
                MVar[15].Name = "液压泵启动(Q5.6)";
                MVar[16].Name = "备用1(Q5.7)";
                MVar[1].Index = 29;
                MVar[2].Index = 30;
                MVar[3].Index = 31;
                MVar[4].Index = 25;
                MVar[5].Index = 47;
                MVar[6].Index = 48;
                MVar[7].Index = 49;
                MVar[8].Index = 50;
                MVar[9].Index = 5;
                MVar[10].Index = 6;
                MVar[11].Index = 52;
                MVar[12].Index = 53;
                MVar[13].Index = 7;
                MVar[14].Index = 8;
                MVar[15].Index = 3;
                MVar[16].Flag = true;
            }
        }
        private void AI2_Click(object sender, EventArgs e)
        {
            if (LastLabel != AI2)
            {
                CleanValid();
                ViewSet(AI2);
                LastLabel = AI2;
                DataType = 3;
                DataNum = 8;
                MVar[1].Name = "左抽气管道热电偶(AI1/0-10V)";
                MVar[2].Name = "波纹管热电偶(AI2/0-10V)";
                MVar[3].Name = "右抽气管道热电偶(AI3/0-10V)";
                MVar[4].Name = "备用1(AI3)";
                MVar[5].Name = "备用2(AI4)";
                MVar[6].Name = "备用3(AI5)";
                MVar[7].Name = "备用4(AI6)";
                MVar[8].Name = "备用5(AI7)";
                MVar[1].Index = 35;
                MVar[2].Index = 37;
                MVar[3].Index = 36;
                MVar[4].Flag = true;
                MVar[5].Flag = true;
                MVar[6].Flag = true;
                MVar[7].Flag = true;
                MVar[8].Flag = true;
                MVar[1].Type = 1;
                MVar[2].Type = 1;
                MVar[3].Type = 1;
            }
        }
        private void AI3_Click(object sender, EventArgs e)
        {
            if (LastLabel != AI3)
            {
                CleanValid();
                ViewSet(AI3);
                LastLabel = AI3;
                DataType = 3;
                DataNum = 8;
                MVar[1].Name = "氩气流量计反馈(AI1/4-20mA)";
                MVar[2].Name = "水冷屏流量(AI2/4-20mA)";
                MVar[3].Name = "水冷屏测温(AI3/4-20mA)";
                MVar[4].Name = "备用1(AI4)";
                MVar[5].Name = "备用2(AI5)";
                MVar[6].Name = "备用3(AI6)";
                MVar[7].Name = "备用4(AI7)";
                MVar[8].Name = "备用5(AI8)";
                MVar[1].Index = 25;
                MVar[2].Index = 20;
                MVar[3].Index = 21;
                MVar[4].Flag = true;
                MVar[5].Flag = true;
                MVar[6].Flag = true;
                MVar[7].Flag = true;
                MVar[8].Flag = true;
                MVar[1].Type = 3;
                MVar[2].Type = 3;
                MVar[3].Type = 3;
            }
        }
        private void AQ1_Click(object sender, EventArgs e)
        {
            if (LastLabel != AQ1)
            {
                CleanValid();
                ViewSet(AQ1);
                LastLabel = AQ1;
                DataType = 4;
                DataNum = 4;
                MVar[1].Name = "氩气流量输出";
                MVar[2].Name = "主真空泵输出";
                MVar[3].Name = "备用1(AQ3)";
                MVar[4].Name = "备用2(AQ4)";
                MVar[1].Index = 3;
                MVar[2].Index = 1;
                MVar[3].Flag = true;
                MVar[4].Flag = true;
                MVar[1].Type = 3;
                MVar[2].Type = 3;
            }
        }
        private void LabSmart_Click(object sender, EventArgs e)
        {
            if (LastLabel != LabSmart)
            {
                CleanValid();
                ViewSet(LabSmart);
                LastLabel = LabSmart;
                DataType = 5;
                DataNum = 4;
                MVar[1].Name = "晶升编码器";
                MVar[2].Name = "埚升编码器";
                MVar[3].Name = "主热屏编码器";
                MVar[4].Name = "从热屏编码器";
                MVar[1].Index = 6;
                MVar[2].Index = 5;
                MVar[3].Index = 32;
                MVar[4].Index = 30;
            }
        }
    }
}
