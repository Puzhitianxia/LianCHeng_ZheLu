using NPOI.SS.Formula.Functions;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CrystalGrowth.Unities
{
    internal static class FileHelper
    {
        public static string LicPath = string.Concat(Application.StartupPath, "\\License\\LICCSLICENSE.LIC");
        public static string StartLicPath = string.Concat(Application.StartupPath, "\\License\\StartLicense.dat");
        public static string RecordPath = string.Concat(Application.StartupPath, "\\Record\\Record.csv");
        public static string GrowthDataPath = string.Concat(Application.StartupPath, "\\Record\\GrowthData.dat");
        public static string DBDataPath = string.Concat(Application.StartupPath, "\\Record\\DBData.csv");
        public static string IdNumPath = string.Concat(Application.StartupPath, "\\Record\\ID_Num.dat");
        public static string AlarmMsgPath = string.Concat(Application.StartupPath, "\\Record\\Alarm.csv");
        public static string VarTabPath = string.Concat(Application.StartupPath, "\\VarShow\\VarTab.dat");
        public static string ConfigPath = string.Concat(Application.StartupPath, "\\SOP\\Config.txt");
        public static string Cam1Path = string.Concat(Application.StartupPath, "\\CCD\\Camera1Config.dat");
        public static string Cam2Path = string.Concat(Application.StartupPath, "\\CCD\\Camera2Config.dat");
        public static string DualCamPath = string.Concat(Application.StartupPath, "\\CCD\\DualCamera.dat");
        public static string PredictModelPath = string.Concat(Application.StartupPath, "\\Model\\infer_model");
        public static string LoginDataPath = string.Concat(Application.StartupPath, "\\Login\\LOGIN_DATA.db3");
        public static string CalibrationPath = string.Concat(Application.StartupPath, "\\Calibration\\CalibValue.cal");
        public static string CalibDateTimePath = string.Concat(Application.StartupPath, "\\Calibration\\CalibDateTime.dat");
        public static string CLSLCalcPath = string.Concat(Application.StartupPath, "\\WeightSafe\\CL_SL_Calc.dat");
        public static string CrucParaPath = string.Concat(Application.StartupPath, "\\WeightSafe\\CrucPara.dat");
        public static string HotZonePath = string.Concat(Application.StartupPath, "\\HotZone\\HotZone.dat");
        public static string LimitValAIPath = string.Concat(Application.StartupPath, "\\Trend\\LimitValAI.dat");
        public static string LimitValAOPath = string.Concat(Application.StartupPath, "\\Trend\\LimitValAO.dat");
        public static string LimitValCalcPath = string.Concat(Application.StartupPath, "\\Trend\\LimitValCalc.dat");
        public static string HisSelPath = string.Concat(Application.StartupPath, "\\Trend\\HisVarSel.dat");
        public static string LimitValPath = string.Concat(Application.StartupPath, "\\Trend\\LimitVal.dat");
        public static string TVarSelPath = string.Concat(Application.StartupPath, "\\Trend\\VarSel.dat");
        public static string FeedPath = string.Concat(Application.StartupPath, "\\Record\\Feed.dat");
        public static string FeedCurPath = string.Concat(Application.StartupPath, "\\Record\\FeedCur.dat");
        public static string ProdPath = string.Concat(Application.StartupPath, "\\Record\\Prod.dat");
        public static string RecordLogName = string.Format("D:\\Record_bak\\Record_Log{0}.csv", DateTime.Now.ToString("yyyyMMddHHmmss"));

        public static string LanguageFile = string.Concat(Application.StartupPath, "\\Parameter\\Language.csv");
        public static string LangFormFile = string.Concat(Application.StartupPath, "\\Parameter\\LangForm.xml");
        public static string NoTransLanguageFile = string.Concat(Application.StartupPath, "\\Parameter\\NoTransLanguage.csv");
        /// <summary>
        /// 删除数据文件
        /// </summary>
        public static void Delete(string directory, string likestr, string currentFileName, int day)
        {
            DirectoryInfo Dir = new DirectoryInfo(directory);
            FileInfo[] Files = Dir.GetFiles(likestr, SearchOption.TopDirectoryOnly);
            int Length = Files.Length;
            if (Length > 0)
            {
                for (int i = 0; i < Length; i++)
                {
                    if (Math.Abs((Files[i].CreationTime - DateTime.Now).Days) > day && Files[i].FullName != currentFileName)
                    {
                        File.Delete(Files[i].FullName);
                    }
                }
            }
        }
        public static void WriteIn(string path, string[] contxt)
        {
            string pathfile = Path.GetDirectoryName(path);
            if (!Directory.Exists(pathfile))
            {
                Directory.CreateDirectory(pathfile);
            }
            using (FileStream fStream = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                using (StreamWriter SWriter = new StreamWriter(fStream, Encoding.UTF8))
                {
                    for (int i = 0; i < contxt.Length; i++)
                    {
                        SWriter.WriteLine(contxt[i]);
                    }
                    SWriter.Flush();
                }
            }
        }

        public static void ExportToCsv(DataGridView dgv, string filePath ,string title="")
        {
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(title))
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    sb.Append(col.HeaderText + ",");
                }
                sb.AppendLine();
            }
            else
            {
                sb.AppendLine(title);
            }
            foreach (DataGridViewRow row in dgv.Rows)
            {
                foreach (DataGridViewCell col in row.Cells)
                {
                    sb.Append(col.Value.ToString() + ",");
                }
                sb.AppendLine();
            }
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.Write(sb.ToString());
            }
        }

        public static void ExportToCsv(RecordInfo[] recordInfoList, string filePath, string title = "")
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(title);
            string RecArrayName;
            string RecArrayValue;
            foreach (RecordInfo recordInfo in recordInfoList)
            {
                RecArrayName = recordInfo.Name;
                RecArrayValue = recordInfo.Value;
                MultiLang.GrowRecordCheckLanguage(ref RecArrayName, ref RecArrayValue);
                sb.Append(recordInfo.Time + ",");
                sb.Append(RecArrayName + ",");
                sb.Append(RecArrayValue + ",");
                sb.AppendLine();
            }
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.Write(sb.ToString());
            }
        }

        public static void ExportToCsv(string oldFilePath , string filePath, char[] lineSplitChar)
        {
            string[] Lines = File.ReadAllLines(oldFilePath, Encoding.UTF8);
            StringBuilder sb = new StringBuilder();
            int Length = Lines.Length;
            string[] TempVar;
            if (Length > 0)
            {
                for (int i = 0; i < Length; i++)
                {
                    TempVar = Lines[i].Split(lineSplitChar);
                    if (TempVar.Length > 0)
                    {
                        sb.AppendLine(string.Concat(TempVar[0].Trans(), "=", TempVar[1]));
                    }
                    else
                    {
                        sb.AppendLine();
                    }
                }
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.Write(sb.ToString());
                }
            }
        }
    }
}
