using CamLibrary;
using CrystalGrowth.AuxFunction;
using CrystalGrowth.AuxFunction.CCD;
using CrystalGrowth.AuxFunction.License;
using CrystalGrowth.CrystalCtl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CrystalGrowth.Unities
{
    internal static class Alarm
    {
        private static readonly List<Atr> InfoList = new List<Atr>();//报警信息1640
        private static Dictionary<string, int> MoveList = new Dictionary<string, int>();//跑马灯移动列表
        public static Dictionary<string, int> RealList = new Dictionary<string, int>();//实时报警列表
        public static Dictionary<string, int> LastRealList = new Dictionary<string, int>();//上一周期,实时报警列表
        //private static readonly string[] Info = new string[519];//报警信息
        //private static List<string> MoveList = new List<string>();//跑马灯移动列表
        //public static List<string> RealList = new List<string>();//实时报警列表
        //public static List<string> LastRealList = new List<string>();
        private static readonly int[] RcvStatus = new int[519];//报警接收数组
        public static bool LostWeightFlag = false;
        public static bool LostWeightDlgFlag = false;
        public static bool CutLineError = false;
        public static bool AlgoCalcuError = false;
        private static bool OverMaxWeightFlag = false;
        private static bool WeightThresholdFlag = false;
        private static bool CrownGrowthFastFlag = false;
        private static bool HotCheckLeakbackFlag = false;
        private static bool LiftCoverPreFlag = false;
        private static bool CrystalColdDlgFlag = false;
        private static bool FullMeltFlag = false;

        private static bool CrucLiftMotorFlag = false;
        private static bool CrucRotMotorFlag = false;
        private static bool SeedLiftMotorFlag = false;
        private static bool SeedRotMotorFlag = false;
        private static bool ShieldMMotorFlag = false;
        private static bool ShieldSMotorFlag = false;
        private static bool SmartFlag = false;
        private static bool SeedLiftEncoderFlag = false;
        private static bool CrucLiftEncoderFlag = false;
        private static bool ShieldEncoderFlag = false;
        private static bool NeckAckFlag = false;
        private static bool BodyCrucLiftH = false;


        private static int CamDisConnCount1 = 0;// 相机断开连接次数
        private static int CamDisConnCount2 = 0;
        private static int LoopCount = 0;
        private static int Index = 0;
        private static string ShowStr = "";
        //public static void LoadInfo()
        //{
        //    ////第一级报警1~128;
        //    ////第二级报警129~256
        //    ////第三级报警257~512
        //    ////第四级报警513~517
        //    string[] Lines = File.ReadAllLines(FileHelper.AlarmMsgPath, Encoding.Default);
        //    int Lenght = Lines.Length;
        //    for (int i = 0; i < Lenght; i++)
        //    {
        //        Info[i + 1] = Lines[i];
        //    }
        //}
        //private static void CyclicDisplay()
        //{
        //    LoopCount++;
        //    if (LoopCount <= RealList.Count)
        //    {
        //        FrmMain.Single.LabAlarm.Text = RealList[LoopCount - 1];
        //    }
        //    else
        //    {
        //        FrmMain.Single.LabAlarm.Text = "";
        //        LoopCount = 0;
        //    }
        //}

        /// <summary>
        /// 登录加载报警及翻译数据
        /// </summary>
        public static void Load()
        {
            ////第一级报警1~128;
            ////第二级报警129~256
            ////第三级报警257~1600
            ////第四级报警1601~1632
            if (!File.Exists(FileHelper.AlarmMsgPath)) { return; }
            using (FileStream fStream = new FileStream(FileHelper.AlarmMsgPath, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader SReader = new StreamReader(fStream, Encoding.UTF8))
                {
                    string tmp;
                    string[] strs;
                    InfoList.Add(new Atr());
                    while ((tmp = SReader.ReadLine()) != null)
                    {
                        strs = tmp.Split(',');
                        if (strs.Length == 3)
                        {
                            Atr atr = new Atr
                            {
                                CN = strs[0],
                                EN = strs[1],
                                OTHER = strs[2]
                            };
                            InfoList.Add(atr);
                        }
                    }
                }
            }
        }
        private static void CyclicDisplay()
        {
            LoopCount++;
            int[] realList = RealList.Select(x => x.Value).ToArray();
            if (realList != null && LoopCount <= realList.Length)
            {
                FrmMain.Single.LabAlarm.Text = realList[LoopCount - 1].AlarmTrans();
            }
            else
            {
                FrmMain.Single.LabAlarm.Text = "";
                LoopCount = 0;
            }
        }

        private static void Trigger()
        {
            for (int i = 1; i <= 517; i++)
            {
                //如果通信成功
                if (PLC.IsConn)
                {
                    RcvStatus[i] = PLC.StatusAlarm[i];
                }
                else
                {
                    if (i != 393 && i != 394 && i != 399 && i != 182)
                    {
                        RcvStatus[i] = 0;
                    }
                }
                if (i >= 257)
                {
                    //存在三级报警
                    if (InfoList.Count > i && RcvStatus[i] == 0 && RealList.ContainsKey(InfoList[i].CN))
                    {
                        RealList.Remove(InfoList[i].CN);
                    }
                    if (InfoList.Count > i && RcvStatus[i] == 1 && !RealList.ContainsKey(InfoList[i].CN) && InfoList[i].CN != "")
                    {
                        RealList.Add(InfoList[i].CN, i);
                        DbRecord(InfoList[i].CN);
                    }
                }
                else
                {
                    //存在二级一级报警   
                    if (InfoList.Count > i && RcvStatus[i] == 0 && MoveList.ContainsKey(InfoList[i].CN))
                    {
                        MoveList.Remove(InfoList[i].CN);
                    }
                    if (InfoList.Count > i && RcvStatus[i] == 1 && !MoveList.ContainsKey(InfoList[i].CN) && InfoList[i].CN != "")
                    {
                        MoveList.Add(InfoList[i].CN, i);
                        Record.WriteIn(InfoList[i].CN, "", "Red");
                    }
                }
            }
        }
        private static void ClearState()
        {
            if (RealList.Count == 0 && MoveList.Count == 0)
            {
                FrmMain.Single.Panel3.BackColor = FrmMain.Single.Panel2.BackColor;
                FrmMain.Single.LabAlarm.Text = "";
                FrmMain.Single.LabAutoStat.Text = "";
            }
            else
            {
                FrmMain.Single.Panel3.BackColor = Color.Red;
            }
        }
        private static int[] AlarmStatus = new int[113];
        private static int _AlarmOutput_GasFlowCnt = 0;
        private static int _AlarmOutput_CrownFastCnt = 0;
        private static bool WeightThresholdDlgFlag = false;
        private static int _AlarmOutput_ExistFlag = 0;
        internal static bool MeltGapCalibFailFlag = false;
        private static void AddRealList(string key, int value)
        {
            if (!RealList.ContainsKey(key))
            {
                RealList.Add(key, value);
            }
            else
            {
                RealList[key] = value;
            }
            PLC.SendBit(30, 79, 1);
            DbRecord(key);
        }
        private static void AlarmOutput()
        {

            if (!PLC.IsConn) // 连接PLC失败
            {
                if (AlarmStatus[1] == 0)
                {
                    AddRealList(InfoList[1].CN, 1);
                    AlarmStatus[1] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[1].CN);
                AlarmStatus[1] = 0;
            }
            if (PLC.IsConn)
            {
                if (PLC.ReadStatusIn[13] == 1 && PLC.ReadStatusIn[18] == 0) // 冷却水流量低
                {
                    if (AlarmStatus[2] == 0)
                    {
                        AddRealList(InfoList[2].CN, 2);
                        AlarmStatus[2] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[1].CN);
                    AlarmStatus[2] = 0;
                }

                // 37 副室超温
                // 41 炉盖超温
                // 43 隔离阀超温
                // 44 隔离阀板超温
                // 24 坩埚轴超温
                // 5 电极4超温
                // 6 电极1超温
                // 10 电极2超温
                // 7 电极5超温
                // 8 电极6超温
                // 9 电极3超温
                // 11 主室超温
                // 12 炉底超温

                if (PLC.ReadStatusIn[37] == 0 || PLC.ReadStatusIn[41] == 0 || PLC.ReadStatusIn[43] == 0 || PLC.ReadStatusIn[44] == 0 || PLC.ReadStatusIn[24] == 0 || PLC.ReadStatusIn[5] == 0 || PLC.ReadStatusIn[6] == 0 || PLC.ReadStatusIn[10] == 0 || PLC.ReadStatusIn[7] == 0 || PLC.ReadStatusIn[8] == 0 || PLC.ReadStatusIn[9] == 0 || PLC.ReadStatusIn[11] == 0 || PLC.ReadStatusIn[12] == 0) // 冷却水超温 '65坩埚杆波纹管超温取消
                {
                    if (AlarmStatus[3] == 0)
                    {
                        AddRealList(InfoList[3].CN, 3);
                        AlarmStatus[3] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[3].CN);
                    AlarmStatus[3] = 0;
                }

                if (PLC.PowerStatus[7] == 1) // 主加热器电源过流
                {
                    if (AlarmStatus[4] == 0)
                    {
                        AddRealList(InfoList[4].CN, 4);
                        AlarmStatus[4] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[4].CN);
                    AlarmStatus[4] = 0;
                }
                if (PLC.PowerStatus[8] == 1) // 主加热器正极接地故障
                {
                    if (AlarmStatus[5] == 0)
                    {
                        AddRealList(InfoList[5].CN, 5);
                        AlarmStatus[5] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[5].CN);
                    AlarmStatus[5] = 0;
                }
                if (PLC.PowerStatus[9] == 1) // 主加热器负极接地故障
                {
                    if (AlarmStatus[6] == 0)
                    {
                        AddRealList(InfoList[6].CN, 6);
                        AlarmStatus[6] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[6].CN);
                    AlarmStatus[6] = 0;
                }
                if (PLC.PowerStatus[20] == 1) // 底加热器电源过流
                {
                    if (AlarmStatus[7] == 0)
                    {
                        AddRealList(InfoList[7].CN, 7);
                        AlarmStatus[7] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[7].CN);
                    AlarmStatus[7] = 0;
                }
                if (PLC.PowerStatus[21] == 1) // 底加热器正极接地故障
                {
                    if (AlarmStatus[8] == 0)
                    {
                        AddRealList(InfoList[8].CN, 8);
                        AlarmStatus[8] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[8].CN);
                    AlarmStatus[8] = 0;
                }
                if (PLC.PowerStatus[22] == 1) // 底加热器负极接地故障
                {
                    if (AlarmStatus[9] == 0)
                    {
                        AddRealList(InfoList[9].CN, 9);
                        AlarmStatus[9] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[9].CN);
                    AlarmStatus[9] = 0;
                }
                if (PLC.PowerStatus[19] == 1) // 主加热器功率反馈值低
                {
                    if (AlarmStatus[10] == 0)
                    {
                        AddRealList(InfoList[10].CN, 10);
                        AlarmStatus[10] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[10].CN);
                    AlarmStatus[10] = 0;
                }
                if (PLC.PowerStatus[28] == 1) // 底加热器功率反馈值低
                {
                    if (AlarmStatus[11] == 0)
                    {
                        AddRealList(InfoList[11].CN, 11);
                        AlarmStatus[11] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[11].CN);
                    AlarmStatus[11] = 0;
                }
                if (PLC.ReadValue[1] >= 5f && PLC.ReadValue[1] <= 16f && PLC.ReadStatusIn[13] == 0) // 加热电源未打开
                {
                    if (AlarmStatus[12] == 0)
                    {
                        AddRealList(InfoList[12].CN, 12);
                        AlarmStatus[12] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[12].CN);
                    AlarmStatus[12] = 0;
                }
                if (PLC.ReadStatusIn[13] == 1 && PLC.ReadStatusIn[14] == 0) // 加热器交流电压故障
                {
                    if (AlarmStatus[13] == 0)
                    {
                        AddRealList(InfoList[13].CN, 13);
                        AlarmStatus[13] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[13].CN);
                    AlarmStatus[13] = 0;
                }
                if (PLC.ReadStatusIn[13] == 1 && PLC.ReadStatusIn[17] == 0) // 压缩空气压力低
                {
                    if (AlarmStatus[14] == 0)
                    {
                        AddRealList(InfoList[14].CN, 14);
                        AlarmStatus[14] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[14].CN);
                    AlarmStatus[14] = 0;
                }
                if (PLC.ReadStatusIn[13] == 1 && PLC.PowerValue[3] > 0f && PLC.ReadAnalogValue[5] > PLC.InitSetValue[38]) // 主室压力高
                {
                    if (AlarmStatus[15] == 0)
                    {
                        AddRealList(InfoList[15].CN, 15);
                        AlarmStatus[15] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[15].CN);
                    AlarmStatus[15] = 0;
                }

                if (PLC.ReadStatusIn[66] == 1 || PLC.ReadStatusIn[68] == 1) // 干泵报警或告警
                {
                    if (AlarmStatus[16] == 0)
                    {
                        AddRealList(InfoList[16].CN, 16);
                        AlarmStatus[16] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[16].CN);
                    AlarmStatus[16] = 0;
                }

                if (PLC.ReadStatusIn[13] == 1 && PLC.PowerValue[3] > 0f && (PLC.ReadAnalogValue[1] < 20f || PLC.ReadValue[62] - PLC.ReadAnalogValue[1] > 20f)) // 氩气流量低
                {
                    _AlarmOutput_GasFlowCnt += 1;
                    if (_AlarmOutput_GasFlowCnt > 10)
                    {
                        if (AlarmStatus[17] == 0)
                        {
                            AddRealList(InfoList[17].CN, 17);
                            AlarmStatus[17] = 1;
                            PLC.SendBit(30, 122, 1);
                        }
                    }
                }
                else
                {
                    RealList.Remove(InfoList[17].CN);
                    _AlarmOutput_GasFlowCnt = 0;
                    AlarmStatus[17] = 0;
                    PLC.SendBit(30, 122, 0);
                }
                if (PLC.ReadStatus[34] == 1 || PLC.ReadStatusIn[3] == 1 || PLC.ReadStatusIn[4] == 1) // 籽晶限位
                {
                    if (AlarmStatus[18] == 0)
                    {
                        AddRealList(InfoList[18].CN, 18);
                        AlarmStatus[18] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[18].CN);
                    AlarmStatus[18] = 0;
                }
                if (PLC.ReadStatus[36] == 1 || PLC.ReadStatusIn[1] == 1 || PLC.ReadStatusIn[2] == 1) // 坩埚限位
                {
                    if (AlarmStatus[19] == 0)
                    {
                        AddRealList(InfoList[19].CN, 19);
                        AlarmStatus[19] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[19].CN);
                    AlarmStatus[19] = 0;
                }

                if (PLC.ReadComm[17] == 0) // PLC网络站-1
                {
                    if (AlarmStatus[101] == 0)
                    {
                        AddRealList(InfoList[101].CN, 101);
                        AlarmStatus[101] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[101].CN);
                    AlarmStatus[101] = 0;
                }

                if (PLC.ReadComm[18] == 0) // PLC网络站-2
                {
                    if (AlarmStatus[102] == 0)
                    {
                        AddRealList(InfoList[102].CN, 102);
                        AlarmStatus[102] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[102].CN);
                    AlarmStatus[102] = 0;
                }

                if (PLC.ReadComm[19] == 0) // PLC网络站-3
                {
                    if (AlarmStatus[103] == 0)
                    {
                        AddRealList(InfoList[103].CN, 103);
                        AlarmStatus[103] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[103].CN);
                    AlarmStatus[103] = 0;
                }

                if (PLC.ReadComm[20] == 0) // PLC网络站-4
                {
                    if (AlarmStatus[104] == 0)
                    {
                        AddRealList(InfoList[104].CN, 104);
                        AlarmStatus[104] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[104].CN);
                    AlarmStatus[104] = 0;
                }

                if (PLC.ReadComm[21] == 0) // PLC网络站-5
                {
                    if (AlarmStatus[105] == 0)
                    {
                        AddRealList(InfoList[105].CN, 105);
                        AlarmStatus[105] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[105].CN);
                    AlarmStatus[105] = 0;
                }

                if (PLC.ReadComm[22] == 0) // PLC网络站-6
                {
                    if (AlarmStatus[106] == 0)
                    {
                        AddRealList(InfoList[106].CN, 106);
                        AlarmStatus[106] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[106].CN);
                    AlarmStatus[106] = 0;
                }

                if (PLC.ReadComm[23] == 0) // PLC网络站-7
                {
                    if (AlarmStatus[107] == 0)
                    {
                        AddRealList(InfoList[107].CN, 107);
                        AlarmStatus[107] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[107].CN);
                    AlarmStatus[107] = 0;
                }

                if (PLC.ReadStatus[67] == 1) // 埚升电机故障
                {
                    if (AlarmStatus[24] == 0)
                    {
                        AddRealList(InfoList[24].CN, 24);
                        AlarmStatus[24] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[24].CN);
                    AlarmStatus[24] = 0;
                }
                if (PLC.ReadStatus[64] == 0) // 埚转电机故障
                {
                    if (AlarmStatus[25] == 0)
                    {
                        AddRealList(InfoList[25].CN, 25);
                        AlarmStatus[25] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[25].CN);
                    AlarmStatus[25] = 0;
                }
                if (PLC.ReadStatus[68] == 1) // 晶升电机故障
                {
                    if (AlarmStatus[26] == 0)
                    {
                        AddRealList(InfoList[26].CN, 26);
                        AlarmStatus[26] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[26].CN);
                    AlarmStatus[26] = 0;
                }
                if (PLC.ReadStatus[65] == 0) // 晶转电机故障
                {
                    if (AlarmStatus[27] == 0)
                    {
                        AddRealList(InfoList[27].CN, 27);
                        AlarmStatus[27] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[27].CN);
                    AlarmStatus[27] = 0;
                }
                if (PLC.PowerStatus[6] == 1) // 加热电源电抗器处于关断温度
                {
                    if (AlarmStatus[28] == 0)
                    {
                        AddRealList(InfoList[28].CN, 28);
                        AlarmStatus[28] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[28].CN);
                    AlarmStatus[28] = 0;
                }
                if (PLC.PowerStatus[5] == 1) // 加热电源电抗器处于报警温度
                {
                    if (AlarmStatus[29] == 0)
                    {
                        AddRealList(InfoList[29].CN, 29);
                        AlarmStatus[29] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[29].CN);
                    AlarmStatus[29] = 0;
                }
                if (PLC.PowerStatus[4] == 1) // 加热电源功率因素电抗器处于关断温度
                {
                    if (AlarmStatus[30] == 0)
                    {
                        AddRealList(InfoList[30].CN, 30);
                        AlarmStatus[30] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[30].CN);
                    AlarmStatus[30] = 0;
                }
                if (PLC.PowerStatus[3] == 1) // 加热电源功率因素电抗器处于报警温度
                {
                    if (AlarmStatus[31] == 0)
                    {
                        AddRealList(InfoList[31].CN, 31);
                        AlarmStatus[31] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[31].CN);
                    AlarmStatus[31] = 0;
                }
                if (PLC.PowerStatus[2] == 1) // 加热电源变压器处于关断温度
                {
                    if (AlarmStatus[32] == 0)
                    {
                        AddRealList(InfoList[32].CN, 32);
                        AlarmStatus[32] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[32].CN);
                    AlarmStatus[32] = 0;
                }
                if (PLC.PowerStatus[1] == 1) // 加热电源变压器处于报警温度
                {
                    if (AlarmStatus[33] == 0)
                    {
                        AddRealList(InfoList[33].CN, 33);
                        AlarmStatus[33] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[33].CN);
                    AlarmStatus[33] = 0;
                }
                if (PLC.PowerStatus[27] == 1) // 底加热器桥处于关断温度
                {
                    if (AlarmStatus[34] == 0)
                    {
                        AddRealList(InfoList[34].CN, 34);
                        AlarmStatus[34] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[34].CN);
                    AlarmStatus[34] = 0;
                }
                if (PLC.PowerStatus[26] == 1) // 底加热器桥处于报警温度
                {
                    if (AlarmStatus[35] == 0)
                    {
                        AddRealList(InfoList[35].CN, 35);
                        AlarmStatus[35] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[35].CN);
                    AlarmStatus[35] = 0;
                }
                if (PLC.PowerStatus[23] == 1) // 底加热器1相熔断器故障
                {
                    if (AlarmStatus[36] == 0)
                    {
                        AddRealList(InfoList[36].CN, 36);
                        AlarmStatus[36] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[36].CN);
                    AlarmStatus[36] = 0;
                }
                if (PLC.PowerStatus[24] == 1) // 底加热器2相熔断器故障
                {
                    if (AlarmStatus[37] == 0)
                    {
                        AddRealList(InfoList[37].CN, 37);
                        AlarmStatus[37] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[37].CN);
                    AlarmStatus[37] = 0;
                }
                if (PLC.PowerStatus[25] == 1) // 底加热器3相熔断器故障
                {
                    if (AlarmStatus[38] == 0)
                    {
                        AddRealList(InfoList[38].CN, 38);
                        AlarmStatus[38] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[38].CN);
                    AlarmStatus[38] = 0;
                }
                if (PLC.PowerStatus[14] == 1) // 主加热器桥处于关断温度
                {
                    if (AlarmStatus[39] == 0)
                    {
                        AddRealList(InfoList[39].CN, 39);
                        AlarmStatus[39] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[39].CN);
                    AlarmStatus[39] = 0;
                }
                if (PLC.PowerStatus[13] == 1) // 主加热器桥处于报警温度
                {
                    if (AlarmStatus[40] == 0)
                    {
                        AddRealList(InfoList[40].CN, 40);
                        AlarmStatus[40] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[40].CN);
                    AlarmStatus[40] = 0;
                }
                if (PLC.PowerStatus[10] == 1) // 主加热器1相熔断器故障
                {
                    if (AlarmStatus[41] == 0)
                    {
                        AddRealList(InfoList[41].CN, 41);
                        AlarmStatus[41] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[41].CN);
                    AlarmStatus[41] = 0;
                }
                if (PLC.PowerStatus[11] == 1) // 主加热器2相熔断器故障
                {
                    if (AlarmStatus[42] == 0)
                    {
                        AddRealList(InfoList[42].CN, 42);
                        AlarmStatus[42] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[42].CN);
                    AlarmStatus[42] = 0;
                }
                if (PLC.PowerStatus[12] == 1) // 主加热器3相熔断器故障
                {
                    if (AlarmStatus[43] == 0)
                    {
                        AddRealList(InfoList[43].CN, 43);
                        AlarmStatus[43] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[43].CN);
                    AlarmStatus[43] = 0;
                }
                if (PLC.ReadStatus[71] == 1) // 隔离阀故障
                {
                    if (AlarmStatus[44] == 0)
                    {
                        AddRealList(InfoList[44].CN, 44);
                        AlarmStatus[44] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[44].CN);
                    AlarmStatus[44] = 0;
                }
                if (PLC.ReadStatus[72] == 1) // 接晶架故障
                {
                    if (AlarmStatus[45] == 0)
                    {
                        AddRealList(InfoList[45].CN, 45);
                        AlarmStatus[45] = 1;
                    }
                }
                else
                {
                    RealList.Remove(InfoList[45].CN);
                    AlarmStatus[45] = 0;
                }
            }

            if (PLC.StatusAlarm[103] == 1) // 视觉液口距限位保护
            {
                if (AlarmStatus[51] == 0)
                {
                    AddRealList(InfoList[51].CN, 51);
                    AlarmStatus[51] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[51].CN);
                AlarmStatus[51] = 0;
            }

            if (PLC.ReadStatus[66] == 1 && PLC.ReadCalcValue[1] < PLC.InitSetValue[16]) // 重量液口距限位保护
            {
                if (AlarmStatus[52] == 0)
                {
                    AddRealList(InfoList[52].CN, 52);
                    AlarmStatus[52] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[52].CN);
                AlarmStatus[52] = 0;
            }

            if (PLC.ReadStatusIn[62] == 1) // UPS电池低压
            {
                if (AlarmStatus[54] == 0)
                {
                    AddRealList(InfoList[54].CN, 54);
                    AlarmStatus[54] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[54].CN);
                AlarmStatus[54] = 0;
            }
            if (PLC.ReadStatusIn[63] == 1) // UPS市电故障
            {
                if (AlarmStatus[55] == 0)
                {
                    AddRealList(InfoList[55].CN, 55);
                    AlarmStatus[55] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[55].CN);
                AlarmStatus[55] = 0;
            }
            if (PLC.ReadStatusIn[61] == 1) // UPS电池供电
            {
                if (AlarmStatus[56] == 0)
                {
                    AddRealList(InfoList[56].CN, 56);
                    AlarmStatus[56] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[56].CN);
                AlarmStatus[56] = 0;
            }
            if (PLC.ReadStatus[80] == 1) // 停电保护
            {
                if (AlarmStatus[57] == 0)
                {
                    AddRealList(InfoList[57].CN, 57);
                    AlarmStatus[57] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[57].CN);
                AlarmStatus[57] = 0;
            }
            if (PLC.ReadStatus[81] == 1) // 停水保护
            {
                if (AlarmStatus[58] == 0)
                {
                    AddRealList(InfoList[58].CN, 58);
                    AlarmStatus[58] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[58].CN);
                AlarmStatus[58] = 0;
            }
            if (PLC.ReadStatus[82] == 1) // 炉压异常保护
            {
                if (AlarmStatus[59] == 0)
                {
                    AddRealList(InfoList[59].CN, 59);
                    AlarmStatus[59] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[59].CN);
                AlarmStatus[59] = 0;
            }
            if (PLC.ReadStatus[83] == 1 | PLC.ReadStatus[84] == 1) // 籽晶重量保护
            {
                if (AlarmStatus[60] == 0)
                {
                    AddRealList(InfoList[60].CN, 60);
                    AlarmStatus[60] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[60].CN);
                AlarmStatus[60] = 0;
            }

            if (PLC.ReadStatus[66] == 1 && PLC.ReadCalcValue[1] < PLC.InitSetValue[36]) // 重量液口距预警
            {
                if (AlarmStatus[62] == 0)
                {
                    AddRealList(InfoList[62].CN, 62);
                    AlarmStatus[62] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[62].CN);
                AlarmStatus[62] = 0;
            }

            if (PLC.ReadStatusIn[13] == 1 && PLC.PowerValue[3] > 0f && (PLC.ReadCalcValue[15] < PLC.InitSetValue[41] || PLC.ReadCalcValue[15] > PLC.InitSetValue[42])) // 主加热电阻报警
            {
                if (AlarmStatus[65] == 0)
                {
                    AddRealList(InfoList[65].CN, 65);
                    AlarmStatus[65] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[65].CN);
                AlarmStatus[65] = 0;
            }
            if (PLC.ReadStatusIn[13] == 1 && PLC.PowerValue[3] > 0f && (PLC.ReadCalcValue[16] < PLC.InitSetValue[43] || PLC.ReadCalcValue[15] > PLC.InitSetValue[44])) // 底部加热电阻报警
            {
                if (AlarmStatus[66] == 0)
                {
                    AddRealList(InfoList[66].CN, 66);
                    AlarmStatus[66] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[66].CN);
                AlarmStatus[66] = 0;
            }
            if (PLC.ReadStatusIn[13] == 1 && PLC.ReadStatusIn[15] == 0) // 主泵未运行
            {
                if (AlarmStatus[68] == 0)
                {
                    AddRealList(InfoList[68].CN, 68);
                    AlarmStatus[68] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[68].CN);
                AlarmStatus[68] = 0;
            }
            if (FrmTimer.TimerSw == 1 && FrmTimer.TimerValReal == 0 && AlarmStatus[69] == 0)
            {
                AddRealList(InfoList[69].CN, 69);
                AlarmStatus[69] = 1;
            }
            if (FrmTimer.TimerSw == 0 && FrmTimer.TimerValReal == 0 && AlarmStatus[69] == 1)
            {
                RealList.Remove(InfoList[69].CN);
                AlarmStatus[69] = 0;
            }

            // Auto Status Alarm
            if (PLC.ReadValue[1] == 2f && PLC.StatusAlarm[3] == 1) // 粗略真空检测失败
            {
                if (AlarmStatus[81] == 0)
                {
                    AddRealList(InfoList[81].CN, 81);
                    AlarmStatus[81] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[81].CN);
                AlarmStatus[81] = 0;
            }
            if (PLC.ReadValue[1] == 2f & PLC.StatusAlarm[4] == 1) // 临界真空检测失败
            {
                if (AlarmStatus[82] == 0)
                {
                    AddRealList(InfoList[82].CN, 82);
                    AlarmStatus[82] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[82].CN);
                AlarmStatus[82] = 0;
            }
            if (PLC.ReadValue[1] == 2f && PLC.StatusAlarm[5] == 1) // 基本压力检测失败
            {
                if (AlarmStatus[83] == 0)
                {
                    AddRealList(InfoList[83].CN, 83);
                    AlarmStatus[83] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[83].CN);
                AlarmStatus[83] = 0;
            }
            if (PLC.ReadValue[1] == 3f && PLC.StatusAlarm[12] == 1) // 泄漏率故障
            {
                if (AlarmStatus[84] == 0)
                {
                    AddRealList(InfoList[84].CN, 84);
                    AlarmStatus[84] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[84].CN);
                AlarmStatus[84] = 0;
            }
            if (PLC.ReadValue[1] == 4f && PLC.StatusAlarm[15] == 1) // 自动压力化故障
            {
                if (AlarmStatus[85] == 0)
                {
                    AddRealList(InfoList[85].CN, 85);
                    AlarmStatus[85] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[85].CN);
                AlarmStatus[85] = 0;
            }
            if (PLC.ReadValue[1] >= 5f && PLC.ReadValue[1] <= 15f && PLC.ReadStatus[10] == 1 && PLC.StatusAlarm[20] == 1) // 主室压力超出范围
            {
                if (AlarmStatus[86] == 0)
                {
                    AddRealList(InfoList[86].CN, 86);
                    AlarmStatus[86] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[86].CN);
                AlarmStatus[86] = 0;
            }
            if (PLC.ReadValue[1] == 8f && PLC.StatusAlarm[26] == 1) // 液面温度超出范围
            {
                if (AlarmStatus[87] == 0)
                {
                    AddRealList(InfoList[87].CN, 87);
                    AlarmStatus[87] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[87].CN);
                AlarmStatus[87] = 0;
            }
            if (PLC.ReadValue[1] >= 10f && PLC.ReadValue[1] <= 15f && PLC.StatusAlarm[29] == 1) // 晶体已经脱离液面
            {
                if (AlarmStatus[88] == 0)
                {
                    AddRealList(InfoList[88].CN, 88);
                    AlarmStatus[88] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[88].CN);
                AlarmStatus[88] = 0;
            }
            if (PLC.ReadValue[1] == 11f && PLC.StatusAlarm[32] == 1) // 放肩过慢
            {
                if (AlarmStatus[89] == 0)
                {
                    AddRealList(InfoList[89].CN, 89);
                    AlarmStatus[89] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[89].CN);
                AlarmStatus[89] = 0;
            }
            if (PLC.ReadValue[1] == 11f && PLC.StatusAlarm[33] == 1) // 放肩过快
            {
                _AlarmOutput_CrownFastCnt += 1;
                if (_AlarmOutput_CrownFastCnt > 5)
                {
                    PLC.SendBit(36, 32, 0);  // Clear Crown Fast Alarm
                }
                if (AlarmStatus[90] == 0)
                {
                    AddRealList(InfoList[90].CN, 90);
                    AlarmStatus[90] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[90].CN);
                AlarmStatus[90] = 0;
                _AlarmOutput_CrownFastCnt = 0;
            }
            if (PLC.ReadValue[1] == 13f && PLC.StatusAlarm[21] == 1) // 等径直径偏差过大
            {
                if (AlarmStatus[91] == 0)
                {
                    AddRealList(InfoList[91].CN, 91);
                    AlarmStatus[91] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[91].CN);
                AlarmStatus[91] = 0;
            }

            if (PLC.ReadValue[1] == 16f && PLC.StatusAlarm[43] == 1) // 热泄漏率过高
            {
                if (AlarmStatus[93] == 0)
                {
                    AddRealList(InfoList[93].CN, 93);
                    AlarmStatus[93] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[93].CN);
                AlarmStatus[93] = 0;
            }
            if (PLC.StatusAlarm[61] == 1) // 开关隔离阀保护
            {
                if (AlarmStatus[94] == 0)
                {
                    AddRealList(InfoList[94].CN, 94);
                    AlarmStatus[94] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[94].CN);
                AlarmStatus[94] = 0;
            }
            if (PLC.StatusAlarm[72] == 1) // 导流筒不在设定位置
            {
                if (AlarmStatus[95] == 0)
                {
                    AddRealList(InfoList[95].CN, 95);
                    AlarmStatus[95] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[95].CN);
                AlarmStatus[95] = 0;
            }

            // add 20190808
            if (PLC.ReadValue[1] == 20f && PLC.StatusAlarm[73] == 1) // 等待副室旋转完成对话框
            {
                if (CrystalColdDlgFlag == true)
                {
                    CrystalColdDlgFlag = false;
                    new FrmPopUp().ShowDialog();
                }
            }
            else if (PLC.StatusAlarm[73] == 0)
            {
                CrystalColdDlgFlag = true;
            }
            // End If

            // add 20200129
            if (PLC.StatusAlarm[44] == 1) // 关闭加热电源
            {
                if (AlarmStatus[70] == 0)
                {
                    AddRealList(InfoList[70].CN, 70);
                    AlarmStatus[70] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[70].CN);
                AlarmStatus[70] = 0;
            }

            // add 20200220
            if (PLC.StatusAlarm[86] == 1) // 坩埚位置增益不能为零
            {
                if (AlarmStatus[71] == 0)
                {
                    AddRealList(InfoList[71].CN, 71);
                    AlarmStatus[71] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[71].CN);
                AlarmStatus[71] = 0;
            }
            if (PLC.StatusAlarm[87] == 1) // 晶升位置增益不能为零
            {
                if (AlarmStatus[72] == 0)
                {
                    AddRealList(InfoList[72].CN, 72);
                    AlarmStatus[72] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[72].CN);
                AlarmStatus[72] = 0;
            }
            if (PLC.StatusAlarm[88] == 1) // 热屏位置增益不能为零
            {
                if (AlarmStatus[73] == 0)
                {
                    AddRealList(InfoList[73].CN, 73);
                    AlarmStatus[73] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[73].CN);
                AlarmStatus[73] = 0;
            }
            if (PLC.StatusAlarm[89] == 1) // 晶体重量增益不能为零
            {
                if (AlarmStatus[74] == 0)
                {
                    AddRealList(InfoList[74].CN, 74);
                    AlarmStatus[74] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[74].CN);
                AlarmStatus[74] = 0;
            }
            if (PLC.StatusAlarm[83] == 1) // 晶升编码器故障
            {
                if (AlarmStatus[75] == 0)
                {
                    AddRealList(InfoList[75].CN, 75);
                    AlarmStatus[75] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[75].CN);
                AlarmStatus[75] = 0;
            }
            if (PLC.StatusAlarm[84] == 1) // 最大投料量警告值
            {
                if (AlarmStatus[76] == 0)
                {
                    AddRealList(InfoList[76].CN, 76);
                    AlarmStatus[76] = 1;
                }

                if (WeightThresholdDlgFlag == false)
                {
                    if (WeightThresholdFlag == false)
                    {
                        WeightThresholdFlag = true;
                        DialogResult dr = new FrmMsgBox("投料重量已达到预警值，是否继续加料请确认！".Trans(), "提示".Trans()).DialogResult;
                        if (dr == DialogResult.OK)
                        {
                            PLC.SendBit(30, 118, 1);
                        }
                        else
                        {
                            PLC.SendBit(30, 120, 1);
                        }
                        Thread.Sleep(2000);

                        // 报警取消
                        WeightThresholdFlag = true;
                        WeightThresholdDlgFlag = false;
                    }
                    else
                    {
                        WeightThresholdFlag = false;
                    }
                }
            }
            else
            {
                RealList.Remove(InfoList[76].CN);
                AlarmStatus[76] = 0;
                WeightThresholdFlag = false;
            }
            if (PLC.StatusAlarm[85] == 1) // 达到最大加料量上限值
            {
                if (AlarmStatus[77] == 0)
                {
                    AddRealList(InfoList[77].CN, 77);
                    AlarmStatus[77] = 1;
                }
                if (OverMaxWeightFlag == false)
                {
                    OverMaxWeightFlag = true; //确认对话框
                    DialogResult dr = new FrmMsgBox("投料重量已超过最大上限，是否继续加料请确认！".Trans(), "提示".Trans()).DialogResult;
                    if (dr == DialogResult.OK)
                    {
                        PLC.SendBit(30, 119, 1);
                    }
                    else
                    {
                        PLC.SendBit(30, 121, 1);
                    }
                    Thread.Sleep(2000);

                    // 报警取消
                    OverMaxWeightFlag = true;
                }
                else
                {
                    OverMaxWeightFlag = false;
                }
            }
            else
            {
                RealList.Remove(InfoList[77].CN);
                AlarmStatus[77] = 0;
                OverMaxWeightFlag = false;
            }
            if (PLC.ReadStatus[85] == 1) // 视觉液口距已屏蔽
            {
                if (AlarmStatus[78] == 0)
                {
                    AddRealList(InfoList[78].CN, 78);
                    AlarmStatus[78] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[78].CN);
                AlarmStatus[78] = 0;
            }
            // 20210705改正底加主加监控点位

            if (AlarmStatus[91] == 1) // 底加热器功率反馈异常
            {
                if (AlarmStatus[79] == 0)
                {
                    AddRealList(InfoList[79].CN, 79);
                    AlarmStatus[79] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[79].CN);
                AlarmStatus[79] = 0;
            }
            if (AlarmStatus[90] == 1) // 主加热器功率反馈异常
            {
                if (AlarmStatus[80] == 0)
                {
                    AddRealList(InfoList[80].CN, 80);
                    AlarmStatus[80] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[80].CN);
                AlarmStatus[80] = 0;
            }

            // add - 20200408
            if ((PLC.ReadValue[1] == 8f || PLC.ReadValue[1] == 9f) && PLC.StatusAlarm[95] == 1)
            {
                if (AlarmStatus[96] == 0)
                {
                    AddRealList(InfoList[96].CN, 96);
                    AlarmStatus[96] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[96].CN);
                AlarmStatus[96] = 0;
            }
            // add - 20200408
            if ((PLC.ReadValue[1] == 8f || PLC.ReadValue[1] == 9f) && PLC.StatusAlarm[96] == 1)
            {
                if (AlarmStatus[97] == 0)
                {
                    AddRealList(InfoList[97].CN, 97);
                    AlarmStatus[97] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[97].CN);
                AlarmStatus[97] = 0;
            }
            // add - 20200425
            if (PLC.StatusAlarm[97] == 1) // 晶升电机未使能
            {
                if (AlarmStatus[98] == 0)
                {
                    AddRealList(InfoList[98].CN, 98);
                    AlarmStatus[98] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[98].CN);
                AlarmStatus[98] = 0;
            }
            if (PLC.StatusAlarm[98] == 1) // 埚升电机未使能
            {
                if (AlarmStatus[99] == 0)
                {
                    AddRealList(InfoList[99].CN, 99);
                    AlarmStatus[99] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[99].CN);
                AlarmStatus[99] = 0;
            }

            if (License.IsExpire) // 到期异常报警
            {
                if (AlarmStatus[100] == 0)
                {
                    AddRealList(InfoList[100].CN, 100);
                    AlarmStatus[100] = 1;
                    // FrmLicense.IsExpiration = False
                }
            }
            else
            {
                RealList.Remove(InfoList[100].CN);
                AlarmStatus[100] = 0;
            }

            // add - 20200810
            if (PLC.StatusAlarm[99] == 1) // 晶升电机外部保护
            {
                if (AlarmStatus[108] == 0)
                {
                    AddRealList(InfoList[108].CN, 108);
                    AlarmStatus[108] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[108].CN);
                AlarmStatus[108] = 0;
            }
            if (PLC.StatusAlarm[100] == 1) // 埚升电机外部保护
            {
                if (AlarmStatus[109] == 0)
                {
                    AddRealList(InfoList[109].CN, 109);
                    AlarmStatus[109] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[109].CN);
                AlarmStatus[109] = 0;
            }
            if (PLC.StatusAlarm[105] == 1) // 液口距测量错误
            {
                if (AlarmStatus[110] == 0)
                {
                    AddRealList(InfoList[110].CN, 110);
                    AlarmStatus[110] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[110].CN);
                AlarmStatus[110] = 0;
            }
            if (PLC.StatusAlarm[106] == 1) // 液口距偏差过大
            {
                if (AlarmStatus[111] == 0)
                {
                    AddRealList(InfoList[111].CN, 111);
                    AlarmStatus[111] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[111].CN);
                AlarmStatus[111] = 0;
            }
            if (PLC.StatusAlarm[107] == 1) // 埚升已停止
            {
                if (AlarmStatus[112] == 0)
                {
                    AddRealList(InfoList[112].CN, 112);
                    AlarmStatus[112] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[112].CN);
                AlarmStatus[112] = 0;
            }
            if (PLC.StatusAlarm[108] == 1) // 视觉液口距预警
            {
                if (AlarmStatus[61] == 0)
                {
                    AddRealList(InfoList[61].CN, 61);
                    AlarmStatus[61] = 1;
                }
            }
            else
            {
                RealList.Remove(InfoList[61].CN);
                AlarmStatus[61] = 0;
            }
            if (RealList.Count > 0)
            {
                if (_AlarmOutput_ExistFlag != 1)
                {
                    _AlarmOutput_ExistFlag = 1;
                    PLC.SendBit(30, 0, 1);
                }
            }
            else
            {
                if (_AlarmOutput_ExistFlag != 2)
                {
                    _AlarmOutput_ExistFlag = 2;
                    PLC.SendBit(30, 0, 0);
                    PLC.SendBit(30, 79, 0);
                }
            }

            //连接相机故障
            if (!Hik.IsConn1 && !Basler.IsConn1 && !Avt.IsConn1)
            {
                CamDisConnCount1++;
                if (CamDisConnCount1 > 5)
                {
                    if (RcvStatus[394] == 0)
                    {
                        AddRealList(InfoList[46].CN, 46);
                        RcvStatus[394] = 1;
                    }
                    CamDisConnCount1 = 0;
                }
            }
            else
            {
                if (DualCam.DoubleCam == "2")
                {
                    if ((Avt.IsConn1 && Avt.IsConn2 || Basler.IsConn1 && Basler.IsConn2
                        || Hik.IsConn1 && Hik.IsConn2) && RcvStatus[394] == 1)
                    {
                        RealList.Remove(InfoList[46].CN);
                        RcvStatus[394] = 0;
                    }
                }
                else
                {
                    if ((Avt.IsConn1 || Basler.IsConn1 || Hik.IsConn1) && RcvStatus[394] == 1)
                    {
                        RealList.Remove(InfoList[46].CN);
                        RcvStatus[394] = 0;
                    }
                }
            }
            if (DualCam.DoubleCam == "2")
            {
                if (!Avt.IsConn2 && !Basler.IsConn2 && !Hik.IsConn2)
                {
                    CamDisConnCount2++;
                    if (CamDisConnCount2 > 5)
                    {
                        if (RcvStatus[394] == 0)
                        {
                            AddRealList(InfoList[46].CN, 46);
                            RcvStatus[394] = 1;
                        }
                        CamDisConnCount2 = 0;
                    }
                }
                else
                {
                    if ((Avt.IsConn1 && Avt.IsConn2 || Basler.IsConn1 && Basler.IsConn2
                        || Hik.IsConn1 && Hik.IsConn2) && RcvStatus[394] == 1)
                    {
                        RealList.Remove(InfoList[46].CN);
                        RcvStatus[394] = 0;
                    }
                }
            }
            if (Avt.IsConn1 || Basler.IsConn1 || Hik.IsConn1)
            {
                //相机采集引晶直径错误
                if (Mode.Current == Mode.Neck && AlgoCalcuError)
                {
                    if (RcvStatus[395] == 0)
                    {
                        AddRealList(InfoList[47].CN, 47);
                        RcvStatus[395] = 1;
                    }
                }
                else
                {
                    if (RcvStatus[395] == 1)
                    {
                        RealList.Remove(InfoList[47].CN);
                        RcvStatus[395] = 0;
                    }
                }
                //相机测量放肩直径错误
                if (Mode.Current == Mode.Crown && AlgoCalcuError)
                {
                    if (RcvStatus[396] == 0)
                    {
                        AddRealList(InfoList[48].CN, 48);
                        RcvStatus[396] = 1;
                    }
                }
                else
                {
                    if (RcvStatus[396] == 1)
                    {
                        RealList.Remove(InfoList[48].CN);
                        RcvStatus[396] = 0;
                    }
                }
                //相机测量等径直径错误
                if (Mode.Current == Mode.Body && AlgoCalcuError)
                {
                    if (RcvStatus[397] == 0)
                    {
                        AddRealList(InfoList[49].CN, 49);
                        RcvStatus[397] = 1;
                    }
                }
                else
                {
                    if (RcvStatus[397] == 1)
                    {
                        RealList.Remove(InfoList[49].CN);
                        RcvStatus[397] = 0;
                    }
                }
            }
            else
            {
                if (RcvStatus[395] == 1)
                {
                    RealList.Remove(InfoList[47].CN);
                    RcvStatus[395] = 0;
                }
                if (RcvStatus[396] == 1)
                {
                    RealList.Remove(InfoList[48].CN);
                    RcvStatus[396] = 0;
                }
                if (RcvStatus[397] == 1)
                {
                    RealList.Remove(InfoList[49].CN);
                    RcvStatus[397] = 0;
                }
            }
            if (MeltGapCalibFailFlag)
            {
                if (AlarmStatus[50] == 0)
                {
                    AddRealList(InfoList[50].CN, 50);
                    AlarmStatus[50] = 1;
                }
            }
            else
            {
                if (AlarmStatus[50] == 1)
                {
                    RealList.Remove(InfoList[50].CN);
                    AlarmStatus[50] = 0;
                }
            }
        }
        private static int _StatusSoundPrompt_StatusFlag = 0;
        private static void StatusSoundPrompt()
        {
            // Manual
            if (PLC.ReadValue[1] == 0f)
            {
                AutoOutput(1, ref _StatusSoundPrompt_StatusFlag, 1, InfoList[113].CN, 1);//主真空泵没有打开
                AutoOutput(28, ref _StatusSoundPrompt_StatusFlag, 2, InfoList[114].CN, 3);//液口距自动校准中
                AutoOutput(60, ref _StatusSoundPrompt_StatusFlag, 3, InfoList[115].CN, 1);//液口距校准完成
                AutoOutput(62, ref _StatusSoundPrompt_StatusFlag, 4, InfoList[116].CN, 1);//液口距校准失败
            }
            else if (_StatusSoundPrompt_StatusFlag == 1)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Pumpdown
            if (PLC.ReadValue[1] == 2f)
            {
                AutoOutput(2, ref _StatusSoundPrompt_StatusFlag, 201, InfoList[117].CN, 1); //开始抽空
                AutoOutput(6, ref _StatusSoundPrompt_StatusFlag, 202, InfoList[118].CN, 2);//继续抽空,开始检漏或退出自动
                AutoOutput(7, ref _StatusSoundPrompt_StatusFlag, 203, InfoList[119].CN, 3);//达到基本压力
                AutoOutput(8, ref _StatusSoundPrompt_StatusFlag, 204, InfoList[120].CN, 3);//抽空完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 201 || _StatusSoundPrompt_StatusFlag == 202 || _StatusSoundPrompt_StatusFlag == 203 || _StatusSoundPrompt_StatusFlag == 204)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Leakback
            if (PLC.ReadValue[1] == 3f)
            {
                AutoOutput(9, ref _StatusSoundPrompt_StatusFlag, 301, InfoList[121].CN, 1);//开始检漏
                AutoOutput(10, ref _StatusSoundPrompt_StatusFlag, 302, InfoList[122].CN, 2);//关闭副真空泵
                AutoOutput(11, ref _StatusSoundPrompt_StatusFlag, 303, InfoList[123].CN, 2);//泄漏率高
                AutoOutput(16, ref _StatusSoundPrompt_StatusFlag, 304, InfoList[124].CN, 3);//检漏完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 301 || _StatusSoundPrompt_StatusFlag == 302 || _StatusSoundPrompt_StatusFlag == 303 || _StatusSoundPrompt_StatusFlag == 304)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Pressurization
            if (PLC.ReadValue[1] == 4f)
            {
                AutoOutput(13, ref _StatusSoundPrompt_StatusFlag, 401, InfoList[125].CN, 1);//开始压力化
                AutoOutput(14, ref _StatusSoundPrompt_StatusFlag, 402, InfoList[126].CN, 2);//加热电源没有打开
                AutoOutput(17, ref _StatusSoundPrompt_StatusFlag, 403, InfoList[127].CN, 3);//压力化完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 401 || _StatusSoundPrompt_StatusFlag == 402 || _StatusSoundPrompt_StatusFlag == 403)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Melt
            if (PLC.ReadValue[1] == 5f)
            {
                AutoOutput(18, ref _StatusSoundPrompt_StatusFlag, 501, InfoList[128].CN, 1);//开始熔料
                AutoOutput(22, ref _StatusSoundPrompt_StatusFlag, 502, InfoList[129].CN, 3);//熔料完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 501 || _StatusSoundPrompt_StatusFlag == 502)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Stablization - add 20200407
            if (PLC.ReadValue[1] == 8f)
            {
                AutoOutput(24, ref _StatusSoundPrompt_StatusFlag, 801, InfoList[130].CN, 1);//开始预热/熔接
                AutoOutput(27, ref _StatusSoundPrompt_StatusFlag, 802, InfoList[131].CN, 3);//熔接时间到
                AutoOutput(25, ref _StatusSoundPrompt_StatusFlag, 803, InfoList[132].CN, 3);//测量直径太细
                AutoOutput(19, ref _StatusSoundPrompt_StatusFlag, 804, InfoList[133].CN, 3);//熔接完成
                AutoOutput(94, ref _StatusSoundPrompt_StatusFlag, 805, InfoList[134].CN, 2);//预热完成，开始手动降籽晶
            }
            // AutoOutput(95, StatusFlag, 805, "熔接调温超温", 3)
            // AutoOutput(96, StatusFlag, 806, "熔接调温超时", 3)
            else if (_StatusSoundPrompt_StatusFlag == 801 || _StatusSoundPrompt_StatusFlag == 802 || _StatusSoundPrompt_StatusFlag == 803 || _StatusSoundPrompt_StatusFlag == 804 || _StatusSoundPrompt_StatusFlag == 805)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Dip - add 20200407
            if (PLC.ReadValue[1] == 9f)
            {
                AutoOutput(92, ref _StatusSoundPrompt_StatusFlag, 901, InfoList[135].CN, 1);//开始调温
                AutoOutput(25, ref _StatusSoundPrompt_StatusFlag, 902, InfoList[136].CN, 3);//测量直径太细
                AutoOutput(93, ref _StatusSoundPrompt_StatusFlag, 903, InfoList[137].CN, 3);//调温完成
            }
            // AutoOutput(95, StatusFlag, 905, "熔接调温超温", 3)
            // AutoOutput(96, StatusFlag, 906, "熔接调温超时", 3)
            else if (_StatusSoundPrompt_StatusFlag == 901 || _StatusSoundPrompt_StatusFlag == 902 || _StatusSoundPrompt_StatusFlag == 903)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Neck
            if (PLC.ReadValue[1] == 10f)
            {
                AutoOutput(30, ref _StatusSoundPrompt_StatusFlag, 1001, InfoList[138].CN, 1);//开始引晶
                AutoOutput(52, ref _StatusSoundPrompt_StatusFlag, 1002, InfoList[139].CN, 3);//引晶完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1001 || _StatusSoundPrompt_StatusFlag == 1002)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Crown
            if (PLC.ReadValue[1] == 11f)
            {
                AutoOutput(31, ref _StatusSoundPrompt_StatusFlag, 1101, InfoList[140].CN, 1);//开始放肩
                AutoOutput(53, ref _StatusSoundPrompt_StatusFlag, 1102, InfoList[141].CN, 3);//放肩完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1101 || _StatusSoundPrompt_StatusFlag == 1102)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Shoulder
            if (PLC.ReadValue[1] == 12f)
            {
                AutoOutput(34, ref _StatusSoundPrompt_StatusFlag, 1201, InfoList[142].CN, 1);//开始转肩
                AutoOutput(54, ref _StatusSoundPrompt_StatusFlag, 1202, InfoList[143].CN, 3);//转肩完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1201 || _StatusSoundPrompt_StatusFlag == 1202)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Body
            if (PLC.ReadValue[1] == 13f)
            {
                AutoOutput(35, ref _StatusSoundPrompt_StatusFlag, 1301, InfoList[144].CN, 1);//开始等径
                AutoOutput(55, ref _StatusSoundPrompt_StatusFlag, 1302, InfoList[145].CN, 3);//等径完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1301 || _StatusSoundPrompt_StatusFlag == 1302)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Tail
            if (PLC.ReadValue[1] == 14f)
            {
                AutoOutput(36, ref _StatusSoundPrompt_StatusFlag, 1401, InfoList[146].CN, 1);//开始收尾
                AutoOutput(56, ref _StatusSoundPrompt_StatusFlag, 1402, InfoList[147].CN, 3);//收尾完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1401 || _StatusSoundPrompt_StatusFlag == 1402)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Fast Tail
            if (PLC.ReadValue[1] == 15f)
            {
                AutoOutput(37, ref _StatusSoundPrompt_StatusFlag, 1501, InfoList[148].CN, 1);//开始快速收尾
                AutoOutput(57, ref _StatusSoundPrompt_StatusFlag, 1502, InfoList[149].CN, 3);//快速收尾完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1501 || _StatusSoundPrompt_StatusFlag == 1502)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Shutdown
            if (PLC.ReadValue[1] == 16f)
            {
                AutoOutput(23, ref _StatusSoundPrompt_StatusFlag, 1601, InfoList[150].CN, 1);//开始停炉
                AutoOutput(40, ref _StatusSoundPrompt_StatusFlag, 1602, InfoList[151].CN, 3);//开始热检漏抽空
                AutoOutput(41, ref _StatusSoundPrompt_StatusFlag, 1603, InfoList[152].CN, 3);//开始热检漏
                AutoOutput(42, ref _StatusSoundPrompt_StatusFlag, 1604, InfoList[153].CN, 2);//热泄漏率高
                AutoOutput(44, ref _StatusSoundPrompt_StatusFlag, 1605, InfoList[154].CN, 2);//关闭加热电源
                AutoOutput(45, ref _StatusSoundPrompt_StatusFlag, 1606, InfoList[155].CN, 3);//停炉完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1601 || _StatusSoundPrompt_StatusFlag == 1602 || _StatusSoundPrompt_StatusFlag == 1603 || _StatusSoundPrompt_StatusFlag == 1604 || _StatusSoundPrompt_StatusFlag == 1605 || _StatusSoundPrompt_StatusFlag == 1606)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Isolation
            if (PLC.ReadValue[1] == 17f)
            {
                AutoOutput(46, ref _StatusSoundPrompt_StatusFlag, 1701, InfoList[156].CN, 1);//开始隔离
                AutoOutput(59, ref _StatusSoundPrompt_StatusFlag, 1702, InfoList[157].CN, 2);//关闭隔离阀
                AutoOutput(47, ref _StatusSoundPrompt_StatusFlag, 1703, InfoList[158].CN, 3);//隔离完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1701 || _StatusSoundPrompt_StatusFlag == 1702 || _StatusSoundPrompt_StatusFlag == 1703)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Purge
            if (PLC.ReadValue[1] == 18f)
            {
                AutoOutput(49, ref _StatusSoundPrompt_StatusFlag, 1801, InfoList[159].CN, 1);//开始副室净化
                AutoOutput(58, ref _StatusSoundPrompt_StatusFlag, 1802, InfoList[160].CN, 2);//打开副真空泵
                AutoOutput(50, ref _StatusSoundPrompt_StatusFlag, 1803, InfoList[161].CN, 2);//打开隔离阀
                AutoOutput(51, ref _StatusSoundPrompt_StatusFlag, 1804, InfoList[162].CN, 3);//副室净化完成
                AutoOutput(74, ref _StatusSoundPrompt_StatusFlag, 1805, InfoList[163].CN, 2);//等待副室手动下降完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1801 || _StatusSoundPrompt_StatusFlag == 1802 || _StatusSoundPrompt_StatusFlag == 1803 || _StatusSoundPrompt_StatusFlag == 1804 || _StatusSoundPrompt_StatusFlag == 1805)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Backout
            if (PLC.ReadValue[1] == 19f)
            {
                AutoOutput(38, ref _StatusSoundPrompt_StatusFlag, 1901, InfoList[164].CN, 1);//开始煅烧
                AutoOutput(39, ref _StatusSoundPrompt_StatusFlag, 1902, InfoList[165].CN, 3);//煅烧完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 1901 || _StatusSoundPrompt_StatusFlag == 1902)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // CrystalCold
            if (PLC.ReadValue[1] == 20f)
            {
                AutoOutput(48, ref _StatusSoundPrompt_StatusFlag, 2001, InfoList[166].CN, 1);//开始晶体冷却
                AutoOutput(59, ref _StatusSoundPrompt_StatusFlag, 2002, InfoList[167].CN, 2);//关闭隔离阀
                AutoOutput(63, ref _StatusSoundPrompt_StatusFlag, 2003, InfoList[168].CN, 3);//晶体冷却完成
                AutoOutput(73, ref _StatusSoundPrompt_StatusFlag, 2004, InfoList[169].CN, 2);//等待副室旋转完成
                AutoOutput(79, ref _StatusSoundPrompt_StatusFlag, 2005, InfoList[170].CN, 2);//打开锁紧环
                AutoOutput(80, ref _StatusSoundPrompt_StatusFlag, 2006, InfoList[171].CN, 2);//晶体支架上升
                AutoOutput(81, ref _StatusSoundPrompt_StatusFlag, 2007, InfoList[172].CN, 2);//副室上升超时，请退出自动
            }
            else if (_StatusSoundPrompt_StatusFlag == 2001 || _StatusSoundPrompt_StatusFlag == 2002 || _StatusSoundPrompt_StatusFlag == 2003 || _StatusSoundPrompt_StatusFlag == 2004 || _StatusSoundPrompt_StatusFlag == 2005 || _StatusSoundPrompt_StatusFlag == 2006 || _StatusSoundPrompt_StatusFlag == 2007)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // CoverOut
            if (PLC.ReadValue[1] == 21f)
            {
                AutoOutput(64, ref _StatusSoundPrompt_StatusFlag, 2101, InfoList[173].CN, 1);//开始渣盖提出
                AutoOutput(59, ref _StatusSoundPrompt_StatusFlag, 2102, InfoList[174].CN, 2);//关闭隔离阀
                AutoOutput(65, ref _StatusSoundPrompt_StatusFlag, 2103, InfoList[175].CN, 3);//渣盖提出完成
                AutoOutput(79, ref _StatusSoundPrompt_StatusFlag, 2104, InfoList[176].CN, 2);//打开锁紧环
                AutoOutput(80, ref _StatusSoundPrompt_StatusFlag, 2105, InfoList[171].CN, 2);//晶体支架上升
                AutoOutput(81, ref _StatusSoundPrompt_StatusFlag, 2106, InfoList[177].CN, 2);//副室上升超时，请退出自动
                AutoOutput(82, ref _StatusSoundPrompt_StatusFlag, 2107, InfoList[178].CN, 2);//副室旋转超时，请退出自动
            }
            else if (_StatusSoundPrompt_StatusFlag == 2101 || _StatusSoundPrompt_StatusFlag == 2102 || _StatusSoundPrompt_StatusFlag == 2103 || _StatusSoundPrompt_StatusFlag == 2104 || _StatusSoundPrompt_StatusFlag == 2105 || _StatusSoundPrompt_StatusFlag == 2106 || _StatusSoundPrompt_StatusFlag == 2107)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // TubeIn
            if (PLC.ReadValue[1] == 22f)
            {
                AutoOutput(66, ref _StatusSoundPrompt_StatusFlag, 2201, InfoList[179].CN, 1);//开始料筒提入
                AutoOutput(67, ref _StatusSoundPrompt_StatusFlag, 2202, InfoList[180].CN, 3);//料筒提入完成
                AutoOutput(74, ref _StatusSoundPrompt_StatusFlag, 2203, InfoList[181].CN, 2);//等待副室手动下降完成
                AutoOutput(77, ref _StatusSoundPrompt_StatusFlag, 2204, InfoList[182].CN, 2);//料筒提入触发位置保护
                AutoOutput(81, ref _StatusSoundPrompt_StatusFlag, 2205, InfoList[183].CN, 2);//副室上升超时，请退出自动
                AutoOutput(82, ref _StatusSoundPrompt_StatusFlag, 2206, InfoList[184].CN, 2);//副室旋转超时，请退出自动
            }
            else if (_StatusSoundPrompt_StatusFlag == 2201 || _StatusSoundPrompt_StatusFlag == 2202 || _StatusSoundPrompt_StatusFlag == 2203 || _StatusSoundPrompt_StatusFlag == 2204 || _StatusSoundPrompt_StatusFlag == 2205 || _StatusSoundPrompt_StatusFlag == 2206)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // TubeOut
            if (PLC.ReadValue[1] == 23f)
            {
                AutoOutput(68, ref _StatusSoundPrompt_StatusFlag, 2301, InfoList[185].CN, 1);//开始料筒提出
                AutoOutput(59, ref _StatusSoundPrompt_StatusFlag, 2302, InfoList[186].CN, 2);//关闭隔离阀
                AutoOutput(69, ref _StatusSoundPrompt_StatusFlag, 2303, InfoList[187].CN, 3);//料筒提出完成
                AutoOutput(78, ref _StatusSoundPrompt_StatusFlag, 2304, InfoList[188].CN, 2);//料筒提出触发位置保护
                AutoOutput(79, ref _StatusSoundPrompt_StatusFlag, 2305, InfoList[189].CN, 2);//打开锁紧环
                AutoOutput(80, ref _StatusSoundPrompt_StatusFlag, 2306, InfoList[171].CN, 2);//晶体支架上升
                AutoOutput(81, ref _StatusSoundPrompt_StatusFlag, 2307, InfoList[190].CN, 2);//副室上升超时，请退出自动
                AutoOutput(82, ref _StatusSoundPrompt_StatusFlag, 2308, InfoList[191].CN, 2);//副室旋转超时，请退出自动
            }
            else if (_StatusSoundPrompt_StatusFlag == 2301 || _StatusSoundPrompt_StatusFlag == 2302 || _StatusSoundPrompt_StatusFlag == 2303 || _StatusSoundPrompt_StatusFlag == 2304 || _StatusSoundPrompt_StatusFlag == 2305 || _StatusSoundPrompt_StatusFlag == 2306 || _StatusSoundPrompt_StatusFlag == 2307 || _StatusSoundPrompt_StatusFlag == 2307)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Charging
            if (PLC.ReadValue[1] == 24f)
            {
                AutoOutput(75, ref _StatusSoundPrompt_StatusFlag, 2401, InfoList[192].CN, 1);//开始加料
                AutoOutput(76, ref _StatusSoundPrompt_StatusFlag, 2402, InfoList[193].CN, 2);//加料完成
                AutoOutput(58, ref _StatusSoundPrompt_StatusFlag, 2403, InfoList[194].CN, 2);//打开副真空泵
                AutoOutput(50, ref _StatusSoundPrompt_StatusFlag, 2404, InfoList[195].CN, 2);//打开隔离阀，并关闭副泵
                AutoOutput(74, ref _StatusSoundPrompt_StatusFlag, 2405, InfoList[196].CN, 2);//等待副室手动下降完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 2401 || _StatusSoundPrompt_StatusFlag == 2402 || _StatusSoundPrompt_StatusFlag == 2403 || _StatusSoundPrompt_StatusFlag == 2404 || _StatusSoundPrompt_StatusFlag == 2405)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
            // Emergency Safe Protect
            if (PLC.ReadValue[1] == 30f)
            {
                AutoOutput(70, ref _StatusSoundPrompt_StatusFlag, 3001, InfoList[197].CN, 1);//开始紧急安全保护
                AutoOutput(71, ref _StatusSoundPrompt_StatusFlag, 3002, InfoList[198].CN, 3);//紧急安全保护完成
            }
            else if (_StatusSoundPrompt_StatusFlag == 3001 || _StatusSoundPrompt_StatusFlag == 3002)
            {
                ClearOutput(ref _StatusSoundPrompt_StatusFlag);
            }
        }
        private static int _AutoOutput_StartCnt = 0;
        private static void AutoOutput(int Addr, ref int StatusFlag, int StatusNum, string StatusName, int Type)
        {
            if (Type == 1)
            {
                if (PLC.StatusAlarm[Addr] == 1 && StatusFlag != StatusNum)
                {
                    StatusFlag = StatusNum;
                    _AutoOutput_StartCnt = 0;
                    if (!MoveList.ContainsKey(StatusName))
                    {
                        MoveList.Add(StatusName, -1);
                        Record.WriteIn(StatusName, "", "Red");
                    }
                    PLC.SendBit(36, Addr - 1, 0);
                    PLC.SendBit(30, 95, 1);  // send status show audible on
                }
                else if (StatusFlag == StatusNum)
                {
                    _AutoOutput_StartCnt += 1;
                    if (_AutoOutput_StartCnt > 10)
                    {
                        StatusFlag = 0;
                        if (MoveList.ContainsKey(StatusName))
                            MoveList.Remove(StatusName);
                        PLC.SendBit(30, 95, 0);  // send status show audible off
                    }
                }
            }
            else if (Type == 2)
            {
                if (PLC.StatusAlarm[Addr] == 1 && StatusFlag != StatusNum)
                {
                    StatusFlag = StatusNum;
                    if (!MoveList.ContainsKey(StatusName))
                    {
                        MoveList.Add(StatusName, -1);
                        Record.WriteIn(StatusName, "", "Red");
                    }
                    PLC.SendBit(30, 95, 1);  // send status show audible on
                }
                else if (PLC.StatusAlarm[Addr] == 0 && StatusFlag == StatusNum)
                {
                    StatusFlag = 0;
                    if (MoveList.ContainsKey(StatusName))
                        MoveList.Remove(StatusName);
                    PLC.SendBit(30, 95, 0);  // send status show audible off
                }
            }
            else if (Type == 3)
            {
                if (PLC.StatusAlarm[Addr] == 1)
                {
                    StatusFlag = StatusNum;
                    if (!MoveList.ContainsKey(StatusName))
                    {
                        MoveList.Add(StatusName, -1);
                        Record.WriteIn(StatusName, "", "Red");
                    }
                    PLC.SendBit(36, Addr - 1, 0);
                    PLC.SendBit(30, 95, 1);  // send status show audible on
                }
            }
        }

        private static void ClearOutput(ref int StatusFlag)
        {
            StatusFlag = 0;
            MoveList.Clear();
            PLC.SendBit(30, 95, 0);  // send status show audible off
        }

        public static void RunnLampOut(ref Dictionary<string, int> AlarmList, int ShowLength)
        {
            string CheckStr = "";
            foreach (var TempStr in AlarmList)
            {
                if (TempStr.Value > 0)
                {
                    CheckStr = string.Concat(CheckStr, TempStr.Value.AlarmTrans(), " ");
                }
                else
                {
                    CheckStr = string.Concat(CheckStr, TempStr.Key.AlarmTrans(), " ");
                }
            }
            if (CheckStr != ShowStr)
            {
                ShowStr = CheckStr;
                Index = 0;
            }
            if (ShowLength >= ShowStr.Length)
            {
                FrmMain.Single.LabAutoStat.Text = ShowStr;
            }
            else
            {
                if (Index + ShowLength <= ShowStr.Length)
                {
                    FrmMain.Single.LabAutoStat.Text = ShowStr.Substring(Index, ShowLength);
                }
                else
                {
                    FrmMain.Single.LabAutoStat.Text = ShowStr.Substring(Index, ShowStr.Length - Index) + ShowStr.Substring(0, ShowLength - (ShowStr.Length - Index));
                }
                Index = (Index + 8) % ShowStr.Length;
            }
        }
        public static void Output()
        {
            ClearState();//清除报警状态
            CyclicDisplay();//循环显示
            //Trigger();//报警触发器
            AlarmOutput();//报警触发器
            StatusSoundPrompt();//跑马灯插入
            RunnLampOut(ref MoveList, 16);//跑马灯显示
            //ExpTrigger();//额外报警触发
        }
        public static void ExpTrigger()
        {
            //连接PLC失败，此时通讯未通，只能上位机处理，PLC.StatusAlarm(393) = 1
            if (PLC.IsConn)
            {
                //如果连接成功，PLC报警状态置位0
                if (PLC.StatusAlarm[393] == 1)
                {
                    PLC.SendBit(36, 392, 0);
                }
                RcvStatus[393] = 0;
            }
            else
            {
                //连接PLC失败
                if (RcvStatus[393] == 0)
                {
                    RcvStatus[393] = 1;
                    PLC.SendBit(36, 392, 1);
                }
            }
            //倒计时完成
            if (FrmTimer.TimerSw == 1 && FrmTimer.TimerValReal == 0 && RcvStatus[182] == 0)
            {
                RcvStatus[182] = 1;
                PLC.SendBit(36, 181, 1);
            }
            if (FrmTimer.TimerSw == 0 && FrmTimer.TimerValReal == 0 && RcvStatus[182] == 1)
            {
                RcvStatus[182] = 0;
                PLC.SendBit(36, 181, 0);
            }
            //连接相机故障
            if (!Hik.IsConn1 && !Basler.IsConn1 && !Avt.IsConn1)
            {
                CamDisConnCount1++;
                if (CamDisConnCount1 > 5)
                {
                    if (RcvStatus[394] == 0)
                    {
                        RcvStatus[394] = 1;
                        PLC.SendBit(36, 393, 1);
                        //相机故障，相关变量置空
                        PLC.SendBit(36, 394, 0);
                        PLC.SendBit(36, 395, 0);
                        PLC.SendBit(36, 396, 0);
                        PLC.SendBit(36, 397, 0);
                    }
                    CamDisConnCount1 = 0;
                }
            }
            else
            {
                if (DualCam.DoubleCam == "2")
                {
                    if ((Avt.IsConn1 && Avt.IsConn2 || Basler.IsConn1 && Basler.IsConn2
                        || Hik.IsConn1 && Hik.IsConn2) && RcvStatus[394] == 1)
                    {
                        PLC.SendBit(36, 393, 0);
                        RcvStatus[394] = 0;
                    }
                }
                else
                {
                    if ((Avt.IsConn1 || Basler.IsConn1 || Hik.IsConn1) && RcvStatus[394] == 1)
                    {
                        PLC.SendBit(36, 393, 0);
                        RcvStatus[394] = 0;
                    }
                }
            }
            if (DualCam.DoubleCam == "2")
            {
                if (!Avt.IsConn2 && !Basler.IsConn2 && !Hik.IsConn2)
                {
                    CamDisConnCount2++;
                    if (CamDisConnCount2 > 5)
                    {
                        if (RcvStatus[394] == 0)
                        {
                            RcvStatus[394] = 1;
                            PLC.SendBit(36, 393, 1);
                        }
                        CamDisConnCount2 = 0;
                    }
                }
                else
                {
                    if ((Avt.IsConn1 && Avt.IsConn2 || Basler.IsConn1 && Basler.IsConn2
                        || Hik.IsConn1 && Hik.IsConn2) && RcvStatus[394] == 1)
                    {
                        PLC.SendBit(36, 393, 0);
                        RcvStatus[394] = 0;
                    }
                }
            }
            if (Avt.IsConn1 || Basler.IsConn1 || Hik.IsConn1)
            {
                //相机采集引晶直径错误
                if (Mode.Current == Mode.Neck && AlgoCalcuError)
                {
                    if (RcvStatus[395] == 0)
                    {
                        RcvStatus[395] = 1;
                        PLC.SendBit(36, 394, 1);
                    }
                }
                else
                {
                    if (RcvStatus[395] == 1)
                    {
                        PLC.SendBit(36, 394, 0);
                    }
                    RcvStatus[395] = 0;
                }
                //相机测量放肩直径错误
                if (Mode.Current == Mode.Crown && AlgoCalcuError)
                {
                    if (RcvStatus[396] == 0)
                    {
                        RcvStatus[396] = 1;
                        PLC.SendBit(36, 395, 1);
                    }
                }
                else
                {
                    if (RcvStatus[396] == 1)
                    {
                        PLC.SendBit(36, 395, 0);
                    }
                    RcvStatus[396] = 0;
                }
                //相机测量等径直径错误
                if (Mode.Current == Mode.Body && AlgoCalcuError)
                {
                    if (RcvStatus[397] == 0)
                    {
                        RcvStatus[397] = 1;
                        PLC.SendBit(36, 396, 1);
                    }
                }
                else
                {
                    if (RcvStatus[397] == 1)
                    {
                        PLC.SendBit(36, 396, 0);
                    }
                    RcvStatus[397] = 0;
                }
                //晶体已经断棱线
                if (PLC.ReadValue[1] == 13 && CutLineError)
                {
                    if (RcvStatus[398] == 0)
                    {
                        RcvStatus[398] = 1;
                        PLC.SendBit(36, 397, 1);
                    }
                }
                else
                {
                    if (RcvStatus[398] == 1)
                    {
                        PLC.SendBit(36, 397, 0);
                    }
                    RcvStatus[398] = 0;
                }
            }
            else
            {
                RcvStatus[395] = 0;
                RcvStatus[396] = 0;
                RcvStatus[397] = 0;
                RcvStatus[398] = 0;
                if (PLC.StatusAlarm[395] == 1)
                {
                    PLC.SendBit(36, 394, 0);
                }
                if (PLC.StatusAlarm[396] == 1)
                {
                    PLC.SendBit(36, 395, 0);
                }
                if (PLC.StatusAlarm[397] == 1)
                {
                    PLC.SendBit(36, 396, 0);
                }
                if (PLC.StatusAlarm[398] == 1)
                {
                    PLC.SendBit(36, 397, 0);
                }
            }
            //到期异常报警
            if (License.IsExpire)
            {
                if (RcvStatus[399] == 0)
                {
                    RcvStatus[399] = 1;
                    PLC.SendBit(36, 398, 1);
                }
            }
            else
            {
                if (RcvStatus[399] == 1)
                {
                    PLC.SendBit(36, 398, 0);
                }
                RcvStatus[399] = 0;
            }
            if (FrmMeltCheckArea.CheckFlag)
            {
                if (IgAlgo1.avg <= ParasCam1.FullMelt)
                {
                    if (FullMeltFlag == false)
                    {
                        FullMeltFlag = true;
                        PLC.SendBit(30, 167, 1);
                    }
                }
                else
                {
                    FullMeltFlag = false;
                    PLC.SendBit(30, 167, 0);
                }
            }
            if (PLC.IsConn)
            {
                //等待副室旋转完成对话框
                if (PLC.StatusAlarm[158] == 1)
                {
                    if (CrystalColdDlgFlag == false)
                    {
                        CrystalColdDlgFlag = true;
                        new FrmPopUp().ShowDialog();
                    }
                }
                else
                {
                    CrystalColdDlgFlag = false;
                }
                //放肩过快
                if (PLC.StatusAlarm[271] == 1)
                {
                    if (CrownGrowthFastFlag == false)
                    {
                        CrownGrowthFastFlag = true;
                        DialogResult dr = new FrmMsgBox("放肩过快，是否继续请确认？".Trans(), "提示".Trans()).DialogResult;
                        if (dr == DialogResult.OK)
                        {
                            PLC.SendBit(30, 131, 1);
                        }
                        else
                        {
                            PLC.SendBit(30, 132, 1);
                        }
                    }
                }
                else
                {
                    CrownGrowthFastFlag = false;
                }
                //最大投料量警告值
                if (PLC.StatusAlarm[279] == 1)
                {
                    if (WeightThresholdFlag == false)
                    {
                        WeightThresholdFlag = true;
                        DialogResult dr = new FrmMsgBox("投料重量已达到预警值，是否继续加料请确认！".Trans(), "提示".Trans()).DialogResult;
                        if (dr == DialogResult.OK)
                        {
                            PLC.SendBit(30, 118, 1);
                        }
                        else
                        {
                            PLC.SendBit(30, 120, 1);
                        }
                    }
                }
                else
                {
                    WeightThresholdFlag = false;
                }
                //达到最大加料量上限值
                if (PLC.StatusAlarm[280] == 1)
                {
                    if (OverMaxWeightFlag == false)
                    {
                        OverMaxWeightFlag = true; //确认对话框
                        DialogResult dr = new FrmMsgBox("投料重量已超过最大上限，是否继续加料请确认！".Trans(), "提示".Trans()).DialogResult;
                        if (dr == DialogResult.OK)
                        {
                            PLC.SendBit(30, 119, 1);
                        }
                        else
                        {
                            PLC.SendBit(30, 121, 1);
                        }
                    }
                }
                else
                {
                    OverMaxWeightFlag = false;
                }
                //引晶拉速确认
                if (PLC.StatusAlarm[463] == 1)
                {
                    if (NeckAckFlag == false)
                    {
                        NeckAckFlag = true;
                        new FrmNeckAck().ShowDialog();
                    }
                }
                else
                {
                    NeckAckFlag = false;
                }
                //等径持续高埚升报警
                if (PLC.StatusAlarm[45] == 1)
                {
                    if (BodyCrucLiftH == false)
                    {
                        BodyCrucLiftH = true;
                        FrmMsgBox msg = new FrmMsgBox("等径持续高埚升,请查看炉内实际情况!".Trans());
                        msg.ShowDialog();
                        PLC.SendBit(36, 43, 0);
                    }
                }
                else
                {
                    BodyCrucLiftH = false;
                }
                //失重安全保护倒计时
                if (PLC.StatusAlarm[517] == 1)
                {
                    if (LostWeightFlag == false)
                    {
                        LostWeightFlag = true;
                        new FrmLostWeightPopUp().ShowDialog();
                    }
                }
                else
                {
                    LostWeightFlag = false;
                }
                if (PLC.StatusAlarm[39] == 1)
                {
                    if (HotCheckLeakbackFlag == false)
                    {
                        Record.WriteIn("   泄漏率(mtorr/hr)", Math.Round(PLC.ReadCalcValue[17], 1).ToString("f1"), "White");
                        HotCheckLeakbackFlag = true;
                    }
                }
                else
                {
                    HotCheckLeakbackFlag = false;
                }
                //提渣预调温
                if (PLC.StatusAlarm[41] == 1)
                {
                    if (LiftCoverPreFlag == false)
                    {
                        LiftCoverPreFlag = true;
                        DialogResult answer = new FrmMsgBox("是否打开提渣预调温功能请确认？".Trans(), "提渣预调温".Trans()).DialogResult;
                        if (answer == DialogResult.OK)
                        {
                            PLC.SendBit(30, 141, 1);
                        }
                        else
                        {
                            PLC.SendBit(30, 141, 0);
                        }
                    }
                }
                else
                {
                    LiftCoverPreFlag = false;
                }
                //编码器故障
                if (PLC.StatusAlarm[278] == 1 && PLC.ReadValue[99] != 0)
                {
                    if (SeedLiftEncoderFlag == false)
                    {
                        DbRecord(string.Format("晶升编码器反馈异常,偏差值{0}", PLC.ReadValue[99].ToString()));
                        SeedLiftEncoderFlag = true;
                    }
                }
                else
                {
                    SeedLiftEncoderFlag = false;
                }
                if (PLC.StatusAlarm[450] == 1 && PLC.ReadValue[101] != 0)
                {
                    if (ShieldEncoderFlag == false)
                    {
                        DbRecord(string.Format("热屏编码器反馈异常,偏差值{0}", PLC.ReadValue[101].ToString()));
                        ShieldEncoderFlag = true;
                    }
                }
                else
                {
                    ShieldEncoderFlag = false;
                }
                if (PLC.StatusAlarm[451] == 1 && PLC.ReadValue[100] != 0)
                {
                    if (CrucLiftEncoderFlag == false)
                    {
                        DbRecord(string.Format("埚升编码器反馈异常,偏差值{0}", PLC.ReadValue[100].ToString()));
                        CrucLiftEncoderFlag = true;
                    }
                }
                else
                {
                    CrucLiftEncoderFlag = false;
                }
                //20211114 -电机故障
                if (PLC.StatusAlarm[355] == 1 && PLC.ReadAnalogIn[34] != 0)
                {
                    if (CrucLiftMotorFlag == false)
                    {
                        DbRecord(string.Format("埚升电机故障,状态码0x{0:X}", PLC.ReadAnalogIn[34]));
                        CrucLiftMotorFlag = true;
                    }
                }
                else
                {
                    CrucLiftMotorFlag = false;
                }
                if (PLC.StatusAlarm[356] == 1 && PLC.ReadAnalogIn[38] != 0)
                {
                    if (CrucRotMotorFlag == false)
                    {
                        DbRecord(string.Format("埚转电机故障,状态码0x{0:X}", PLC.ReadAnalogIn[38]));
                        CrucRotMotorFlag = true;
                    }
                }
                else
                {
                    CrucRotMotorFlag = false;
                }
                if (PLC.StatusAlarm[357] == 1 && PLC.ReadAnalogIn[33] != 0)
                {
                    if (SeedLiftMotorFlag == false)
                    {
                        DbRecord(string.Format("晶升电机故障,状态码0x{0:X}", PLC.ReadAnalogIn[33]));
                        SeedLiftMotorFlag = true;
                    }
                }
                else
                {
                    SeedLiftMotorFlag = false;
                }
                if (PLC.StatusAlarm[358] == 1 && PLC.ReadAnalogIn[39] != 0)
                {
                    if (SeedRotMotorFlag == false)
                    {
                        DbRecord(string.Format("晶转电机故障,状态码0x{0:X}", PLC.ReadAnalogIn[39]));
                        SeedRotMotorFlag = true;
                    }
                }
                else
                {
                    SeedRotMotorFlag = false;
                }
                if (PLC.StatusAlarm[359] == 1 && PLC.ReadAnalogIn[40] != 0)
                {
                    if (ShieldMMotorFlag == false)
                    {
                        DbRecord(string.Format("热屏主电机故障,状态码0x{0:X}", PLC.ReadAnalogIn[40]));
                        ShieldMMotorFlag = true;
                    }
                }
                else
                {
                    ShieldMMotorFlag = false;
                }
                if (PLC.StatusAlarm[468] == 1 && PLC.ReadAnalogIn[41] != 0)
                {
                    if (ShieldSMotorFlag == false)
                    {
                        DbRecord(string.Format("热屏从电机故障,状态码0x{0:X}", PLC.ReadAnalogIn[41]));
                        ShieldSMotorFlag = true;
                    }
                }
                else
                {
                    ShieldSMotorFlag = false;
                }
                if (PLC.StatusAlarm[464] == 1)
                {
                    if (SmartFlag == false)
                    {
                        DbRecord("网络站12 - Smart200编码器通讯故障！");
                        SmartFlag = true;
                    }
                }
                else
                {
                    SmartFlag = false;
                }
            }
        }
        private static void DbRecord(string msg)
        {
            SqliteHelper.InsertData(string.Format("INSERT INTO HistoricalAlarm (DATE_TIME,INFO)VALUES('{0}','{1}')", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), msg));
            SqliteHelper.InsertData("DELETE FROM HistoricalAlarm WHERE DATE('NOW', '-20 DAY') >= DATE(DATE_TIME)");
        }

        public static string AlarmTrans(this int index)
        {
            if (MultiLang.Status == 1)
            {
                return InfoList[index].EN;
            }
            else if (MultiLang.Status == 2)
            {
                return InfoList[index].OTHER;
            }
            else
            {
                return InfoList[index].CN;
            }
        }
        public static string AlarmTrans(this string SrcStr)
        {
            if (string.IsNullOrEmpty(SrcStr)) { return SrcStr; }
            Atr atr = InfoList.Find(s => s.CN == SrcStr);
            if (atr.EN != null && MultiLang.Status == 1)
            {
                return atr.EN;
            }
            else if (atr.OTHER != null && MultiLang.Status == 2)
            {
                return atr.OTHER;
            }
            else
            {
                return SrcStr;
            }
        }
    }
}
