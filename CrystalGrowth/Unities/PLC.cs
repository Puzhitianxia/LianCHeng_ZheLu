using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using S7.Net;
using System;
using System.Collections;
using System.Threading;

namespace CrystalGrowth.Unities
{
    internal static class PLC
    {
        static Plc S71500;
        public static bool IsConn = false;
        /// <summary>
        ///  ReadStatusIn读取数字量DB10块,100个
        /// </summary>
        public static byte[] ReadStatusIn = new byte[105];
        //public static byte[] ReadStatusIn = new byte[185];
        /// <summary>
        /// ReadStatusOut读取数字量DB11块,50个
        /// </summary>
        public static byte[] ReadStatusOut = new byte[57];
        //public static byte[] ReadStatusOut = new byte[65];
        /// <summary>
        ///  ReadComm读取数字量DB13块,32个
        /// </summary>
        public static byte[] ReadComm = new byte[33];
        /// <summary>
        /// PowerStatus读取数字量DB16块,32个
        /// </summary>
        public static byte[] PowerStatus = new byte[33];
        /// <summary>
        /// ReadStatus读取数字量DB32块,95个
        /// </summary>
        public static byte[] ReadStatus = new byte[97];
        //public static byte[] ReadStatus = new byte[113];
        /// <summary>
        ///StatusAlarm读取数字量DB36块,108个
        /// </summary>
        public static byte[] StatusAlarm = new byte[113];
        //public static byte[] StatusAlarm = new byte[585];
        /// <summary>
        /// ReadPLCVersion读取PLC版本号
        /// </summary>
        //public static short[] ReadPLCVersion = new short[26];
        /// <summary>
        /// ReadAnalogOut读取整数DB11块,6个
        /// </summary>
        public static short[] ReadAnalogOut = new short[7];
        //public static short[] ReadAnalogOut = new short[51];
        /// <summary>
        ///ReadAnalogIn读取整数DB10块,36个
        /// </summary>
        public static short[] ReadAnalogIn = new short[37];
        //public static short[] ReadAnalogIn = new short[51];
        /// <summary>
        /// SystemErrCnt读取整数DB13块,25个
        /// </summary>
        public static short[] SystemErrCnt = new short[26];
        //public static short[] SystemErrCnt = new short[51];

        /// <summary>
        /// ReadAnalogValue读取浮点数DB15块,48个
        /// </summary>
        //public static float[] ReadAnalogValue = new float[54];
        public static float[] ReadAnalogValue = new float[49];
        /// <summary>
        /// PowerValue读取浮点数DB16块,14个
        /// </summary>
        //public static float[] PowerValue = new float[22];
        public static float[] PowerValue = new float[15];
        /// <summary>
        ///ReadOthersValue读取浮点数DB31块,30个
        /// </summary>
        //public static float[] ReadOthersValue = new float[60];
        public static float[] ReadOthersValue = new float[31];
        /// <summary>
        /// ReadValue读取浮点数DB33块,90个
        /// </summary>
        //public static float[] ReadValue = new float[150];
        public static float[] ReadValue = new float[91];
        /// <summary>
        /// ReadCalibValue读取浮点数DB34块,41个
        /// </summary>
        //public static float[] ReadCalibValue = new float[55];
        public static float[] ReadCalibValue = new float[42];
        /// <summary>
        /// ReadCalcValue读取浮点数DB35块，29个
        /// </summary>
        //public static float[] ReadCalcValue = new float[50];
        public static float[] ReadCalcValue = new float[30];
        /// <summary>
        /// InitSetValue读取浮点数DB40块,55
        /// </summary>
        //public static float[] InitSetValue = new float[80];
        public static float[] InitSetValue = new float[56];
        public static int Count = 0;
        public static void HeartBeatMonitor()
        {
            S71500 = new Plc(CpuType.S71500, "192.168.0.1", 0, 1);
            Thread thread = new Thread(() =>
            {
                while (true)
                {
                    try
                    {
                        //调用S7.NET中的方法连接PLC
                        if (IsConn == false) { S71500.Open(); }
                        if (S71500.IsConnected)
                        {
                            IsConn = true;
                            S71500.ReadTimeout = 500;
                        }
                        else
                        {
                            IsConn = false;
                            S71500.Close();
                        }
                    }
                    catch
                    {
                        IsConn = false;
                        if (S71500 != null) { S71500.Close(); }
                    }
                    finally
                    {
                        Thread.Sleep(1000);
                    }
                }
            })
            {
                IsBackground = true
            };
            thread.Start();
        }
        public static void ReadFromPlc()
        {
            if (IsConn)
            {
                //todo.

                //RecvBits(10, 0, 159, ref ReadStatusIn);
                //RecvBits(11, 0, 59, ref ReadStatusOut);
                //RecvBits(13, 124, 32, ref ReadComm);
                //RecvBits(16, 0, 32, ref PowerStatus);
                //RecvBits(32, 0, 111, ref ReadStatus);
                //RecvBits(36, 0, 545, ref StatusAlarm);

                //RecvInt(11, 8, 6, ref ReadAnalogOut);
                //RecvInt(10, 14, 40, ref ReadAnalogIn);
                //RecvInt(13, 128, 25, ref SystemErrCnt);
                //RecvInt(29, 0, 25, ref ReadPLCVersion);
                //RecvFloat(15, 0, 50, ref ReadAnalogValue);
                //RecvFloat(16, 4, 14, ref PowerValue);
                //RecvFloat(31, 0, 32, ref ReadOthersValue);
                //RecvFloat(33, 0, 144, ref ReadValue);
                //RecvFloat(34, 0, 53, ref ReadCalibValue);
                //RecvFloat(35, 0, 32, ref ReadCalcValue);
                //RecvFloat(40, 0, 61, ref InitSetValue);
                ////写入数据时防止写入数据和接收数据显示冲突
                //if (Count < 2) { Count++; }


                RecvBits(10, 0, 100, ref ReadStatusIn);
                RecvBits(11, 0, 50, ref ReadStatusOut);
                RecvBits(13, 124, 32, ref ReadComm);
                RecvBits(16, 0, 32, ref PowerStatus);
                RecvBits(32, 0, 95, ref ReadStatus);
                RecvBits(36, 0, 108, ref StatusAlarm);

                RecvInt(11, 8, 6, ref ReadAnalogOut);
                RecvInt(10, 14, 36, ref ReadAnalogIn);
                RecvInt(13, 128, 25, ref SystemErrCnt);
                RecvFloat(15, 0, 48, ref ReadAnalogValue);
                RecvFloat(16, 4, 14, ref PowerValue);
                RecvFloat(31, 0, 30, ref ReadOthersValue);
                RecvFloat(33, 0, 90, ref ReadValue);
                RecvFloat(34, 0, 41, ref ReadCalibValue);
                RecvFloat(35, 0, 29, ref ReadCalcValue);
                RecvFloat(40, 0, 55, ref InitSetValue);
                if (Count < 2) { Count++; }
            }
        }
        static byte[] bytes;
        static BitArray bitArray;
        static int lastBytesNum, BytesNum, ReadTimes, tempValue;
        public static void RecvBits(int DBNum, int Addr, int Total, ref byte[] Table)
        {
            if (!IsConn)
                return;
            int j;
            BytesNum = Total / 8;
            tempValue = Total % 8 == 0 ? 0 : 1;
            ReadTimes = BytesNum / 200;
            try
            {
                for (int i = 0; i <= ReadTimes; i++)
                {
                    if (i == ReadTimes)
                    {
                        lastBytesNum = BytesNum - i * 200 + tempValue;
                        bytes = S71500.ReadBytes(DataType.DataBlock, DBNum, Addr % 200 + i * 200, lastBytesNum);
                    }
                    else
                    {
                        bytes = S71500.ReadBytes(DataType.DataBlock, DBNum, i * 200, 200);
                    }
                    if (bytes != null)
                    {
                        bitArray = S7.Net.Types.Bit.ToBitArray(bytes);
                        j = 0;
                        while (j < bitArray.Length)
                        {
                            Table[j + 1] = Convert.ToByte(bitArray[j]);
                            j++;
                        }
                    }
                }
            }
            //catch (PlcException ex)
            catch (Exception ex)
            {
                IsConn = false;
                S71500.Close();
                Log.Record($"Recv bits with error,DBNum:{DBNum},Addr:{Addr},Total:{Total},Table length:{Table.Length},err:{ex}");
                return;
            }
        }
        static short[] shortArray;
        static object obj;
        public static void RecvInt(int DBNum, int Addr, int Total, ref short[] Table)
        {
            if (!IsConn)
                return;
            int j;
            ReadTimes = Total * 2 / 200;
            try
            {
                for (int i = 0; i <= ReadTimes; i++)
                {
                    if (i == ReadTimes)
                    {
                        lastBytesNum = (Total * 2 - i * 200) % 200 / 2;
                        obj = S71500.Read(DataType.DataBlock, DBNum, Addr % 200 + i * 200, VarType.Int, lastBytesNum);
                    }
                    else
                    {
                        obj = S71500.Read(DataType.DataBlock, DBNum, i * 200, VarType.Int, 100);
                    }
                    if (obj != null)
                    {
                        shortArray = (short[])obj;
                        j = 0;
                        while (j < shortArray.Length)
                        {
                            Table[i * 100 + j + 1] = shortArray[j];
                            j++;
                        }
                    }
                }
            }
            //catch (PlcException ex)
            catch (Exception ex)
            {
                IsConn = false;
                S71500.Close();
                Log.Record($"Recv int with error,DBNum:{DBNum},Addr:{Addr},Total:{Total},Table length:{Table.Length},err:{ex}");
                return;
            }
        }
        static float[] floatArray;
        public static void RecvFloat(int DBNum, int Addr, int Total, ref float[] Table)
        {
            if (!IsConn)
                return;
            int j;
            ReadTimes = Total * 4 / 200;
            try
            {
                for (int i = 0; i <= ReadTimes; i++)
                {
                    if (i == ReadTimes)
                    {
                        lastBytesNum = (Total * 4 - i * 200) % 200 / 4;
                        obj = S71500.Read(DataType.DataBlock, DBNum, Addr % 200 + i * 200, VarType.Real, lastBytesNum);
                    }
                    else
                    {
                        obj = S71500.Read(DataType.DataBlock, DBNum, i * 200, VarType.Real, 50);
                    }
                    if (obj != null)
                    {
                        floatArray = (float[])obj;
                        j = 0;
                        while (j < floatArray.Length)
                        {
                            Table[i * 50 + j + 1] = floatArray[j];
                            j++;
                        }
                    }
                }
            }
            //catch (PlcException ex)
            catch (Exception ex)
            {
                IsConn = false;
                S71500.Close();
                Log.Record($"Recv float with error,DBNum:{DBNum},Addr:{Addr},Total:{Total},Table length:{Table.Length},err:{ex}");
                return;
            }
        }
        static float[] floatArray1;
        public static void RecvFloat(int DBNum, int Addr, ref float[] Table)
        {
            if (!IsConn)
                return;
            int j, Total = Table.Length;
            ReadTimes = Total * 4 / 200;
            try
            {
                for (int i = 0; i <= ReadTimes; i++)
                {
                    if (i == ReadTimes)
                    {
                        lastBytesNum = (Total * 4 - i * 200) % 200 / 4;
                        obj = S71500.Read(DataType.DataBlock, DBNum, Addr % 200 + i * 200, VarType.Real, lastBytesNum);
                    }
                    else
                    {
                        obj = S71500.Read(DataType.DataBlock, DBNum, i * 200, VarType.Real, 50);
                    }
                    if (obj != null)
                    {
                        floatArray1 = (float[])obj;
                        j = 0;
                        while (j < floatArray1.Length)
                        {
                            Table[i * 50 + j] = floatArray1[j];
                            j++;
                        }
                    }
                }
            }
            //catch (PlcException ex)
            catch (Exception ex)
            {
                IsConn = false;
                S71500.Close();
                Log.Record($"Recv float with error,DBNum:{DBNum},Addr:{Addr},Table length:{Table.Length},err:{ex}");
                return;
            }
        }
        /// <summary>
        /// bool发送差两位
        /// </summary>
        static bool AutoValue;
        static int AutoAddr;
        public static void SendBit(int DBNum, int Addr, byte Value)
        {
            if (IsConn)
            {
                AutoAddr = Addr % 8 == 0 ? 0 : Addr % 8;
                AutoValue = Value == 1;
                try
                {
                    S71500.WriteBit(DataType.DataBlock, DBNum, Addr / 8, AutoAddr, AutoValue);

                }
                //catch (PlcException ex)
                catch (Exception ex)
                {
                    Log.Record($"Send bits with error,DBNum:{DBNum},Addr:{Addr},Value:{Value},err:{ex}");
                    return;
                }
            }
        }
        /// <summary>
        /// 偏移地址
        /// </summary>
        /// <param name="DBNum"></param>
        /// <param name="Addr"></param>
        /// <param name="Value"></param>
        public static void SendFloat(int DBNum, int Addr, float Value)
        {
            if (IsConn)
            {
                try
                {
                    S71500.Write(DataType.DataBlock, DBNum, Addr, Value);
                }
                catch (Exception ex)
                {
                    Log.Record($"Send float value with error,db:{DBNum},addr:{Addr},value:{Value},err:{ex}");
                    return;
                }
            }
        }
        public static void SendMultiFloat(int DBNum, float[] Table)
        {
            if (IsConn)
            {
                try
                {
                    S71500.Write(DataType.DataBlock, DBNum, 0, Table);
                }
                catch (Exception ex)
                {
                    Log.Record($"Send multiplte float value with error,db:{DBNum},length:{Table.Length},err:{ex}");
                    return;
                }
            }
        }
    }
}
