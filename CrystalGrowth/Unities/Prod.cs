using System;
using System.IO;
using System.Text;
using System.Timers;

namespace CrystalGrowth.Unities
{
    internal class Prod
    {
        //调温引晶是否开启
        public static int IsNeckStart = 0;
        public static Prod Obj1;
        public static bool IsFlag = false;
        static string State = "0.0";
        public static void StabPowerChange()
        {
            Obj1 = new Prod();
            if (IsNeckStart == 0)
            {
                Obj1.ReSet();
                return;
            }
            else
            {
                string realState = Math.Round(PLC.ReadValue[1], 1).ToString("f1");
                if (State != "9.0" && realState == "9.0")
                {
                    Obj1.Start();
                    State = "9.0";
                }
                else
                {
                    Obj1.ReSet();
                }
            }
        }
        public double NeckLimitTime = 0;
        public Timer timer;
        public Prod()
        {
            ReadProdPara();
        }
        public void Start()
        {
            timer = new Timer();
            timer.Elapsed += OnTimedEvent;
            timer.Interval = NeckLimitTime * 60 * 1000;
            IsFlag = true;
            timer.AutoReset = false;
            timer.Start();
        }
        public void ReSet()
        {
            if (Obj1 != null)
            {
                if (Obj1.timer != null)
                {
                    Obj1.timer.Stop();
                    Obj1.timer.Dispose();
                }
                Obj1 = null;
            }
            IsFlag = false;
            State = "0.0";
        }
        private void OnTimedEvent(Object source, ElapsedEventArgs e)
        {
            IsFlag = false;
        }
        public void ReadProdPara()
        {
            string[] TempStr;
            if (File.Exists(FileHelper.ProdPath))
            {
                string[] Lines = File.ReadAllLines(FileHelper.ProdPath, Encoding.UTF8);
                if (Lines != null && Lines.Length == 2)
                {
                    TempStr = Lines[0].Split('=');
                    if (TempStr != null && TempStr.Length == 2)
                    {
                        IsNeckStart = Convert.ToInt32(TempStr[1]);
                    }
                    TempStr = Lines[1].Split('=');
                    if (TempStr != null && TempStr.Length == 2)
                    {
                        NeckLimitTime = Convert.ToInt32(TempStr[1]);
                    }
                }
            }
        }
        public void WriteProdPara()
        {
            string[] TempStr;
            string[] Lines = File.ReadAllLines(FileHelper.ProdPath, Encoding.UTF8);
            if (Lines != null && Lines.Length == 2)
            {
                TempStr = Lines[0].Split('=');
                if (TempStr != null && TempStr.Length == 2)
                {
                    Lines[0] = string.Concat(TempStr[0], "=", IsNeckStart.ToString());
                }
                TempStr = Lines[1].Split('=');
                if (TempStr != null && TempStr.Length == 2)
                {
                    Lines[1] = string.Concat(TempStr[0], "=", NeckLimitTime.ToString());
                }
            }
            File.WriteAllLines(FileHelper.ProdPath, Lines);
        }
    }
}
