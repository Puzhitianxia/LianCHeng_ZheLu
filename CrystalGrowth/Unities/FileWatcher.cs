using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CrystalGrowth.Unities
{
    internal class FileWatcher
    {
        readonly FileSystemWatcher obj1;
        public FileWatcher()
        {
            if (File.Exists(@"C:\Parameter\ParaConfig.ini"))
            {
                obj1 = new FileSystemWatcher(@"C:\Parameter\", "ParaConfig.ini")
                {
                    NotifyFilter = NotifyFilters.LastWrite
                };
                obj1.Changed += FileChanged;
                obj1.EnableRaisingEvents = true;
            }
            else
            {
                Log.Record("C:\\Parameter\\ParaConfig.ini不存在!");
            }
        }
        private void FileChanged(object sender, FileSystemEventArgs e)
        {
            string strLine = FileStreamRead();
            string[] lines = Regex.Split(strLine, "\r\n", RegexOptions.IgnoreCase);
            if (lines.Length > 2)
            {
                string[] TempStrs = lines[1].Split('=');
                if (TempStrs.Length == 2 && TempStrs[1] == "1")
                {
                    new Action(RPCDownloadSop).Invoke();
                    TempStrs[1] = "0";
                    lines[1] = string.Concat(TempStrs[0], "=", TempStrs[1]);
                    FileStreamWrite(lines);
                }
            }
        }
        private string FileStreamRead()
        {
            using (FileStream fStream = new FileStream(@"C:\Parameter\ParaConfig.ini", FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (StreamReader SReader = new StreamReader(fStream, Encoding.UTF8))
                {
                    return SReader.ReadToEnd();
                }
            }
        }
        private void FileStreamWrite(string[] lines)
        {
            using (FileStream fStream = new FileStream(@"C:\Parameter\ParaConfig.ini", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                using (StreamWriter SWriter = new StreamWriter(fStream, Encoding.UTF8))
                {
                    for (int i = 0; i < lines.Length; i++)
                    {
                        SWriter.WriteLine(lines[i]);
                    }
                    SWriter.Flush();
                }
            }
        }

        private void RPCDownloadSop()
        {
            if (File.Exists(FileHelper.ConfigPath))
            {
                string[] Lines = File.ReadAllLines(FileHelper.ConfigPath, Encoding.UTF8);
                if (Lines != null && Lines.Length == 2)
                {
                    string FileStr = string.Concat(Application.StartupPath, "\\SOP\\", Lines[0]);
                    if (File.Exists(FileStr))
                    {
                        Sop.FileToPlc(FileStr);
                        Record.WriteIn(Lines[0], "远程SOP下载完成", "Yellow");
                    }
                }
            }
        }
    }
}