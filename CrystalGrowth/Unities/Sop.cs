using CrystalGrowth.SOP;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CrystalGrowth.Unities
{
    internal static class Sop
    {
        private const int ARRAY_LENGTH = 17;
        public static string SOPFileName = "", Version = "";
        static bool OneTime = false;
        public static SopData<float> SData = new SopData<float>();
        public static SopData<float> SDataB;
        /// <summary>
        /// 定时写入PLC sop 数据
        /// </summary>
        public static void WriteData()
        {
            LineFile FlieValue = new LineFile();
            if (PLC.IsConn)
            {
                //PLC Reset
                if (PLC.ReadStatus[70] == 1)
                {
                    PLC.SendBit(30, 94, 1);
                    if (OneTime)
                    {
                        OneTime = false;
                    }
                }
                if (OneTime == false)
                {
                    OneTime = true;
                    //Write Calibration Value
                    //todo.
                    Calibrate.FileToPlc();
                    //Write SOP
                    FileToParas(ref FlieValue);
                    string FileStr = string.Concat(Application.StartupPath, "\\SOP\\", FlieValue.Name);
                    if (File.Exists(FileStr))
                    {
                        FileToPlc(FileStr);
                        Record.WriteIn(FlieValue.Name, "下载完成", "Yellow");
                    }
                    else
                    {
                        return;
                    }
                }
            }
            else
            {
                if (OneTime)
                {
                    OneTime = false;
                }
            }
        }
        public static void FileToParas(ref LineFile FileValue)
        {
            using (StreamReader SReader = new StreamReader(FileHelper.ConfigPath, Encoding.UTF8))
            {
                FileValue.Name = SReader.ReadLine();
                Version = FileValue.Name;
                FileValue.Stat = SReader.ReadLine();
            }
        }
        /// <summary>
        /// 写入时间
        /// </summary>
        public static void ParasToFile(ref LineFile FileValue)
        {
            using (FileStream fStream = new FileStream(FileHelper.ConfigPath, FileMode.Create, FileAccess.Write))
            {
                using (StreamWriter SWriter = new StreamWriter(fStream, Encoding.UTF8))
                {
                    SWriter.WriteLine(FileValue.Name);
                    SWriter.WriteLine(FileValue.Stat);
                    SWriter.Flush();
                }
            }
        }
        public static void FileToPlc(string FileName)
        {
            string[] Lines = File.ReadAllLines(FileName, Encoding.Default);
            if (Lines.Length == ARRAY_LENGTH)
            {
                string[] TempStr = FileName.Split(new char[] { '\\' });
                SOPFileName = TempStr[TempStr.Length - 1];
                PLC.SendFloat(33, 296, PLC.ReadValue[1]);
                SData = StrToFloat(ArrayToSData(Lines));
                SDataToPLC(SData);
                PLC.SendFloat(33, 296, 0);
            }
        }
        //读取Sop文件数据到页面
        public static void FileToForm(string FileName)
        {
            if (!File.Exists(FileName))
            {
                return;
            }
            string[] Lines = File.ReadAllLines(FileName, Encoding.Default);
            if (Lines.Length == ARRAY_LENGTH)
            {
                SopData<string> SData1 = ArrayToSData(Lines);
                FormDisPlay(SData1);
            }
        }
        public static void FormDisPlay(SopData<string> sData)
        {
            WriteDatasToDataGridViewsFromSOP(sData);
        }
        private static void UpgradeDatasToProcStab1DataGridView1(ProcStab1 procStab1, string[] sourceData)
        {
            for (int rowIndex = 0; rowIndex < procStab1.DataGridView1.RowCount; rowIndex++)
            {
                var firstColumnRowValue = procStab1.DataGridView1.Rows[rowIndex].Cells[0].Value;
                switch (rowIndex)
                {
                    case 6:
                    case 7:
                    case 12:
                        if (firstColumnRowValue != null &&
                            double.TryParse(firstColumnRowValue.ToString(), out double firstDoubleValue) &&
                            (firstDoubleValue > 1 || firstDoubleValue < 0))
                        {
                            procStab1.DataGridView1.Rows[rowIndex].Cells[0].Value = "0";
                        }
                        break;
                    case 8:
                        if (firstColumnRowValue != null &&
                            double.TryParse(firstColumnRowValue.ToString(), out double secondDoubleValue) &&
                            (secondDoubleValue > 20 || secondDoubleValue < 0))
                        {
                            procStab1.DataGridView1.Rows[rowIndex].Cells[0].Value = "2";
                        }
                        break;
                    case 9:
                        if (firstColumnRowValue != null &&
                            double.TryParse(firstColumnRowValue.ToString(), out double thirdDoubleValue) &&
                            (thirdDoubleValue > 0 || thirdDoubleValue < -20))
                        {
                            procStab1.DataGridView1.Rows[rowIndex].Cells[0].Value = "-2";
                        }
                        break;
                    default:
                        break;
                }
            }
            if (sourceData.Length > 17 &&
                double.TryParse(sourceData[15], out double dValue1) &&
                dValue1 < 12d)
            {
                MessageBox.Show("警告：重量液口距保护值小于12mm!".Trans());
            }
            if (sourceData.Length > 18 &&
                double.TryParse(sourceData[16], out double dValue2) &&
                dValue2 < 12d)
            {
                MessageBox.Show("警告：视觉液口距保护值小于12mm!".Trans());
            }
        }
        private static void WriteDatasToDataGridViewsFromSOP(SopData<string> sopData)
        {
            Dictionary<Form, string[]> dataMaps = new Dictionary<Form, string[]>
            {
                { ProcSel.Single.frmStab1,sopData.Initial},//Read init para DB40
                { ProcSel.Single.frmStab2,sopData.PumpLeak},//Read PumpDown/LeakBack para DB41
                { ProcSel.Single.frmStab3,sopData.PressMelt},//Read Pressuration/Melting para DB42
                { ProcSel.Single.frmStab4,sopData.Stabilize},//Read Stabilize para DB44
                { ProcSel.Single.frmStab5,sopData.Dip},//Read Dip para DB43
                { ProcSel.Single.frmStab6,sopData.Neck},//Read Neck para DB45
                { ProcSel.Single.frmStab7,sopData.Crown},//Read Crown para DB46
                { ProcSel.Single.frmStab8,sopData.Shoulder},//Read Shoulder para DB47
                { ProcSel.Single.frmStab9,sopData.Body},//Read Body para DB48
                { ProcSel.Single.frmStab10,sopData.Tail},//Read Tail para DB49
                { ProcSel.Single.frmStab11,sopData.Shutdown},//Read Shutdown para DB50
                { ProcSel.Single.frmStab12,sopData.Purge},//Read Purge Parameter DB51
                { ProcSel.Single.frmStab13,sopData.Backout},//Read Backout para DB52
                { ProcSel.Single.frmStab14,sopData.TempCtl},//Read Temperatur Controller para DB53
                { ProcSel.Single.frmStab15,sopData.CrystalCold},//Read Crystal Cold PullOut Parameter DB54
                { ProcSel.Single.frmStab16,sopData.CoverOut},//Read Cover PullOut Parameter DB55
                { ProcSel.Single.frmStab17,sopData.TubeInOut},//Read Crystal Tube Pull In/Out Parameter DB56
            };
            foreach (var dataMap in dataMaps)
            {
                SOPHelper.WriteDatasToActiveDataGridViews(dataMap.Key as IActiveDataGridView, dataMap.Value);
                if (dataMap.Key == ProcSel.Single.frmStab1)
                {
                    UpgradeDatasToProcStab1DataGridView1(ProcSel.Single.frmStab1, dataMap.Value);
                }
            }
        }
        public static string[] FileJudge(string FileName)
        {
            if (!File.Exists(FileName))
            {
                if (ProcSel.Single.saveForm.CreateFileFlag)
                {
                    ProcSel.Single.saveForm.CreateFileFlag = false;
                }
                else
                {
                    return null;
                }
            }
            return FormToArray();
        }

        private static string UpgradeDatasFromProcStab1DataGridView1(DataGridView dataGridView)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int columnIndex = 0; columnIndex < dataGridView.Columns.Count; columnIndex++)
            {
                for (int rowIndex = 0; rowIndex < dataGridView.Rows.Count; rowIndex++)
                {
                    string cellValue = dataGridView.Rows[rowIndex].Cells[columnIndex].Value == null ? string.Empty :
                        dataGridView.Rows[rowIndex].Cells[columnIndex].Value.ToString();
                    if (double.TryParse(cellValue, out double doubleCellValue))
                    {
                        switch (rowIndex)
                        {
                            case 6:
                            case 7:
                            case 12:
                                if (doubleCellValue > 1 || doubleCellValue < 0)
                                {
                                    cellValue = "0";
                                }
                                break;
                            case 8:
                                if (doubleCellValue > 20 || doubleCellValue < 0)
                                {
                                    cellValue = "2";
                                }
                                break;
                            case 9:
                                if (doubleCellValue > 0 || doubleCellValue < -20)
                                {
                                    cellValue = "-2";
                                }
                                break;
                        }
                    }
                    stringBuilder.Append(cellValue).Append(" ");
                }
            }
            return stringBuilder.ToString();
        }

        private static void WriteDatasToSOPFromDataGridViews(string[] strSop)
        {
            var dataMaps = new List<Form>
            {
                ProcSel.Single.frmStab1,//Write init para DB40
                ProcSel.Single.frmStab2,//Write PumpDown/LeakBack para DB41
                ProcSel.Single.frmStab3,//Write Pressuration/Melting para DB42
                ProcSel.Single.frmStab4,//Write Stabilize para DB44
                ProcSel.Single.frmStab5,//Write Dip para DB43
                ProcSel.Single.frmStab6,//Write Neck para DB45
                ProcSel.Single.frmStab7,//Write Crown para DB46
                ProcSel.Single.frmStab8,//Write Shoulder para DB47
                ProcSel.Single.frmStab9,//Write Body para DB48
                ProcSel.Single.frmStab10,//Write Tail para DB49
                ProcSel.Single.frmStab11,//Write Shutdown para DB50
                ProcSel.Single.frmStab12,//Write Purge Parameter DB51
                ProcSel.Single.frmStab13,//Write Backout para DB52
                ProcSel.Single.frmStab14,//Write temperature controller para DB53
                ProcSel.Single.frmStab15,//Write Crystal Cold Pull Out DB54
                ProcSel.Single.frmStab16,//Write temperature controller para DB55
                ProcSel.Single.frmStab17//Write tubeInOut controller para DB56
            };
            for (int index = 0; index < dataMaps.Count; index++)
            {
                if (dataMaps[index] == ProcSel.Single.frmStab1)
                {
                    strSop[index] = SOPHelper.ReadDatasFromActiveDataGridViews(
                        dataMaps[index] as IActiveDataGridView,
                        UpgradeDatasFromProcStab1DataGridView1,
                        ProcSel.Single.frmStab1.DataGridView1);
                }
                else
                {
                    strSop[index] = SOPHelper.ReadDatasFromActiveDataGridViews(dataMaps[index] as IActiveDataGridView);
                }
            }
        }

        public static string[] FormToArray()
        {
            string[] StrSop = new string[17];
            WriteDatasToSOPFromDataGridViews(StrSop);
            return StrSop;
        }
        public static SopData<string> ArrayToSData(string[] StrSop)
        {
            SopData<string> SDataS = new SopData<string>();
            if (StrSop != null)
            {
                char[] SChar = new char[] { ' ' };
                SDataS.Initial = StrSop[0].Split(SChar).Take(SDataS.Initial.Length).ToArray();
                SDataS.PumpLeak = StrSop[1].Split(SChar).Take(SDataS.PumpLeak.Length).ToArray();
                SDataS.PressMelt = StrSop[2].Split(SChar).Take(SDataS.PressMelt.Length).ToArray();
                SDataS.Stabilize = StrSop[3].Split(SChar).Take(SDataS.Stabilize.Length).ToArray();
                SDataS.Dip = StrSop[4].Split(SChar).Take(SDataS.Dip.Length).ToArray();
                SDataS.Neck = StrSop[5].Split(SChar).Take(SDataS.Neck.Length).ToArray();
                SDataS.Crown = StrSop[6].Split(SChar).Take(SDataS.Crown.Length).ToArray();
                SDataS.Shoulder = StrSop[7].Split(SChar).Take(SDataS.Shoulder.Length).ToArray();
                SDataS.Body = StrSop[8].Split(SChar).Take(SDataS.Body.Length).ToArray();
                SDataS.Tail = StrSop[9].Split(SChar).Take(SDataS.Tail.Length).ToArray();
                SDataS.Shutdown = StrSop[10].Split(SChar).Take(SDataS.Shutdown.Length).ToArray();
                SDataS.Purge = StrSop[11].Split(SChar).Take(SDataS.Purge.Length).ToArray();
                SDataS.Backout = StrSop[12].Split(SChar).Take(SDataS.Backout.Length).ToArray();
                SDataS.TempCtl = StrSop[13].Split(SChar).Take(SDataS.TempCtl.Length).ToArray();
                SDataS.CrystalCold = StrSop[14].Split(SChar).Take(SDataS.CrystalCold.Length).ToArray();
                SDataS.CoverOut = StrSop[15].Split(SChar).Take(SDataS.CoverOut.Length).ToArray();
                SDataS.TubeInOut = StrSop[16].Split(SChar).Take(SDataS.TubeInOut.Length).ToArray();
                //SDataS.SeedPullIn = StrSop[17].Split(SChar).Take(SDataS.SeedPullIn.Length).ToArray();
                //SDataS.CoverRotInOut = StrSop[18].Split(SChar).Take(SDataS.CoverRotInOut.Length).ToArray();
                //SDataS.FTRotInOut = StrSop[19].Split(SChar).Take(SDataS.FTRotInOut.Length).ToArray();
                //SDataS.AutoCharing = StrSop[20].Split(SChar).Take(SDataS.AutoCharing.Length).ToArray();
                //SDataS.ReMelting = StrSop[21].Split(SChar).Take(SDataS.ReMelting.Length).ToArray();
                //SDataS.OneKeySetCru = StrSop[22].Split(SChar).Take(SDataS.OneKeySetCru.Length).ToArray();
                //SDataS.SiliconPreheat = StrSop[23].Split(SChar).Take(SDataS.SiliconPreheat.Length).ToArray();
            }
            return SDataS;
        }
        public static SopData<float> RPlcToData()
        {
            SopData<float> SDataF = new SopData<float>();
            if (PLC.IsConn)
            {
                PLC.RecvFloat(40, 0, ref SDataF.Initial);
                PLC.RecvFloat(41, 0, ref SDataF.PumpLeak);
                PLC.RecvFloat(42, 0, ref SDataF.PressMelt);
                PLC.RecvFloat(43, 0, ref SDataF.Dip);
                PLC.RecvFloat(44, 0, ref SDataF.Stabilize);
                PLC.RecvFloat(45, 0, ref SDataF.Neck);
                PLC.RecvFloat(46, 0, ref SDataF.Crown);
                PLC.RecvFloat(47, 0, ref SDataF.Shoulder);
                PLC.RecvFloat(48, 0, ref SDataF.Body);
                PLC.RecvFloat(49, 0, ref SDataF.Tail);
                PLC.RecvFloat(50, 0, ref SDataF.Shutdown);
                PLC.RecvFloat(51, 0, ref SDataF.Purge);
                PLC.RecvFloat(52, 0, ref SDataF.Backout);
                PLC.RecvFloat(53, 0, ref SDataF.TempCtl);
                PLC.RecvFloat(54, 0, ref SDataF.CrystalCold);
                PLC.RecvFloat(55, 0, ref SDataF.CoverOut);
                PLC.RecvFloat(56, 0, ref SDataF.TubeInOut);
                //PLC.RecvFloat(57, 0, ref SDataF.SeedPullIn);
                //SDataF.CoverRotInOut[0] = PLC.RecvFloat(58, 0, 1);
                //PLC.RecvFloat(59, 0, ref SDataF.FTRotInOut);
                //PLC.RecvFloat(61, 0, ref SDataF.AutoCharing);
                //PLC.RecvFloat(62, 0, ref SDataF.ReMelting);
                //PLC.RecvFloat(63, 0, ref SDataF.OneKeySetCru);
                //PLC.RecvFloat(64, 0, ref SDataF.SiliconPreheat);
            }
            return SDataF;
        }
        public static void SDataToPLC(SopData<float> SDataS)
        {
            if (SDataS != null)
            {
                PLC.SendMultiFloat(40, SDataS.Initial);
                PLC.SendMultiFloat(41, SDataS.PumpLeak);
                PLC.SendMultiFloat(42, SDataS.PressMelt);
                PLC.SendMultiFloat(43, SDataS.Dip);
                PLC.SendMultiFloat(44, SDataS.Stabilize);
                PLC.SendMultiFloat(45, SDataS.Neck);
                PLC.SendMultiFloat(46, SDataS.Crown);
                PLC.SendMultiFloat(47, SDataS.Shoulder);
                PLC.SendMultiFloat(48, SDataS.Body);
                PLC.SendMultiFloat(49, SDataS.Tail);
                PLC.SendMultiFloat(50, SDataS.Shutdown);
                PLC.SendMultiFloat(51, SDataS.Purge);
                PLC.SendMultiFloat(52, SDataS.Backout);
                PLC.SendMultiFloat(53, SDataS.TempCtl);
                PLC.SendMultiFloat(54, SDataS.CrystalCold);
                PLC.SendMultiFloat(55, SDataS.CoverOut);
                PLC.SendMultiFloat(56, SDataS.TubeInOut);
                //PLC.SendMultiFloat(57, SDataS.SeedPullIn);
                //PLC.SendMultiFloat(58, SDataS.CoverRotInOut);
                //PLC.SendMultiFloat(59, SDataS.FTRotInOut);
                //PLC.SendMultiFloat(61, SDataS.AutoCharing);
                //PLC.SendMultiFloat(62, SDataS.ReMelting);
                //PLC.SendMultiFloat(63, SDataS.OneKeySetCru);
                //PLC.SendMultiFloat(64, SDataS.SiliconPreheat);
            }
        }
        public static SopData<string> FloatToStr(SopData<float> SDataF)
        {
            SopData<string> SDataS = new SopData<string>();
            if (SDataF != null)
            {
                SDataS.Initial = SDataF.Initial.FloatToStr();
                SDataS.PumpLeak = SDataF.PumpLeak.FloatToStr();
                SDataS.PressMelt = SDataF.PressMelt.FloatToStr();
                SDataS.Stabilize = SDataF.Stabilize.FloatToStr();
                SDataS.Dip = SDataF.Dip.FloatToStr();
                SDataS.Neck = SDataF.Neck.FloatToStr();
                SDataS.Crown = SDataF.Crown.FloatToStr();
                SDataS.Shoulder = SDataF.Shoulder.FloatToStr();
                SDataS.Body = SDataF.Body.FloatToStr();
                SDataS.Tail = SDataF.Tail.FloatToStr();
                SDataS.Shutdown = SDataF.Shutdown.FloatToStr();
                SDataS.Purge = SDataF.Purge.FloatToStr();
                SDataS.Backout = SDataF.Backout.FloatToStr();
                SDataS.TempCtl = SDataF.TempCtl.FloatToStr();
                SDataS.CrystalCold = SDataF.CrystalCold.FloatToStr();
                SDataS.CoverOut = SDataF.CoverOut.FloatToStr();
                SDataS.TubeInOut = SDataF.TubeInOut.FloatToStr();
                //SDataS.SeedPullIn = SDataF.SeedPullIn.FloatToStr();
                //SDataS.CoverRotInOut = SDataF.CoverRotInOut.FloatToStr();
                //SDataS.FTRotInOut = SDataF.FTRotInOut.FloatToStr();
                //SDataS.AutoCharing = SDataF.AutoCharing.FloatToStr();
                //SDataS.ReMelting = SDataF.ReMelting.FloatToStr();
                //SDataS.OneKeySetCru = SDataF.OneKeySetCru.FloatToStr();
                //SDataS.SiliconPreheat = SDataF.SiliconPreheat.FloatToStr();
            }
            return SDataS;
        }
        public static SopData<float> StrToFloat(SopData<string> SDataS)
        {
            SopData<float> SDataF = new SopData<float>();
            if (SDataS != null)
            {
                SDataF.Initial = SDataS.Initial.StrToFloat();
                SDataF.PumpLeak = SDataS.PumpLeak.StrToFloat();
                SDataF.PressMelt = SDataS.PressMelt.StrToFloat();
                SDataF.Stabilize = SDataS.Stabilize.StrToFloat();
                SDataF.Dip = SDataS.Dip.StrToFloat();
                SDataF.Neck = SDataS.Neck.StrToFloat();
                SDataF.Crown = SDataS.Crown.StrToFloat();
                SDataF.Shoulder = SDataS.Shoulder.StrToFloat();
                SDataF.Body = SDataS.Body.StrToFloat();
                SDataF.Tail = SDataS.Tail.StrToFloat();
                SDataF.Shutdown = SDataS.Shutdown.StrToFloat();
                SDataF.Purge = SDataS.Purge.StrToFloat();
                SDataF.Backout = SDataS.Backout.StrToFloat();
                SDataF.TempCtl = SDataS.TempCtl.StrToFloat();
                SDataF.CrystalCold = SDataS.CrystalCold.StrToFloat();
                SDataF.CoverOut = SDataS.CoverOut.StrToFloat();
                SDataF.TubeInOut = SDataS.TubeInOut.StrToFloat();
                //SDataF.SeedPullIn = SDataS.SeedPullIn.StrToFloat();
                //SDataF.CoverRotInOut = SDataS.CoverRotInOut.StrToFloat();
                //SDataF.FTRotInOut = SDataS.FTRotInOut.StrToFloat();
                //SDataF.AutoCharing = SDataS.AutoCharing.StrToFloat();
                //SDataF.ReMelting = SDataS.ReMelting.StrToFloat();
                //SDataF.OneKeySetCru = SDataS.OneKeySetCru.StrToFloat();
                //SDataF.SiliconPreheat = SDataS.SiliconPreheat.StrToFloat();
            }
            return SDataF;
        }
    }
}
