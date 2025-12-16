using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CrystalGrowth.Unities
{
    internal static class MultiLang
    {
        private static readonly Dictionary<string, Atr1> DictValue = new Dictionary<string, Atr1>();
        private static readonly Dictionary<int, string[]> NameList = new Dictionary<int, string[]>();
        // private static readonly List<string> NoTransList = new List<string>();
        public static string[] TypeValue = { "中文", "英文", "其它" };
        public static int Status = 0;
        public static void Initial(string path)
        {
            if (!File.Exists(path)) { return; }
            XElement loadElement = XElement.Load(path);
            char[] SplitChar = new char[] { '-' };
            string[] TempStr;
            string[] ValueList = (from element in loadElement.Descendants("Options").Elements() select element.Value).ToArray();
            for (int i = 0; i < ValueList.Length; i++)
            {
                TempStr = ValueList[i].Split(SplitChar);
                NameList.Add(i, TempStr);
            }
        }
        public static void Read()
        {
            StateChange(ConfigurationManager.AppSettings["LanguageFlag"]);
        }

        private static void StateChange(string strTemp)
        {
            if (strTemp == "1")
            {
                TypeValue[0] = NameList[1][0];
                TypeValue[1] = NameList[1][1];
                TypeValue[2] = NameList[1][2];
                Status = 1;
            }
            else if (strTemp == "2")
            {
                if (NameList[2][0] != "")
                {
                    TypeValue[0] = NameList[2][0];
                    TypeValue[1] = NameList[2][1];
                    TypeValue[2] = NameList[2][2];
                    Status = 2;
                }
            }
            else
            {
                TypeValue[0] = NameList[0][0];
                TypeValue[1] = NameList[0][1];
                TypeValue[2] = NameList[0][2];
                Status = 0;
            }
        }
        public static void Change(string indexStr)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            StateChange(indexStr);
            if (indexStr == "1")
            {
                config.AppSettings.Settings["LanguageFlag"].Value = "1";
            }
            else if (indexStr == "2")
            {
                if (NameList[2][0] != "")
                {
                    config.AppSettings.Settings["LanguageFlag"].Value = "2";
                }
            }
            else
            {
                config.AppSettings.Settings["LanguageFlag"].Value = "0";
            }
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
        public static void Change(string formName, Control.ControlCollection ctrls)
        {
            if (MultiLangHandle.DicValue.ContainsKey(formName))
            {
                DefaultForm(ctrls.Owner, formName);
                ControlLoop(formName, ctrls);
            }
        }
        private static void ControlLoop(string formName, Control.ControlCollection ctrls)
        {
            foreach (Control ctrl in ctrls)
            {
                switch (ctrl.GetType().Name)
                {
                    case "GroupBox":
                        GroupBoxControls(ctrl, formName);
                        break;
                    case "Panel":
                        PanelControls(ctrl, formName);
                        break;
                    case "TabControl":
                        TabControls(ctrl, formName);
                        break;
                    case "DataGridView":
                        DataGridViewControls(ctrl, formName);
                        break;
                    case "ComboBox":
                        ComBoxControls(ctrl, formName);
                        break;
                    default:
                        DefaultControls(ctrl, formName);
                        break;
                }
            }
        }
        private static void DefaultForm(Control ctrl, string formName)
        {
            string[] str = { "Text", "Font" };
            string[] strOut = { "", "" };
            if (MultiLangHandle.GetStr(formName, str, Status, ref strOut)) { ctrl.Text = strOut[0]; }
            strOut[0] = "";
            strOut[1] = "";
        }
        private static void DefaultControls(Control ctrl, string formName)
        {
            string[] str = { "Text", "Font" };
            string[] strOut = { "", "" };
            if (!MultiLangHandle.DicValue[formName].CtrlDict.ContainsKey(ctrl.Name)) { return; }
            if (MultiLangHandle.GetStr(formName, ctrl.Name, str, Status, ref strOut)) { ctrl.Text = strOut[0]; }
            if (!string.IsNullOrEmpty(strOut[1])) { ctrl.Font = new Font(ctrl.Font.FontFamily, Single.Parse(strOut[1]), ctrl.Font.Style); }
            strOut[0] = "";
            strOut[1] = "";
        }
        private static void GroupBoxControls(Control ctrl, string formName)
        {
            GroupBox gb = (GroupBox)ctrl;
            if (!MultiLangHandle.DicValue[formName].CtrlDict.ContainsKey(gb.Name)) { return; }
            string[] str = { "Text", "Font" };
            string[] strOut = { "", "" };//0-Text 1-Font  
            if (MultiLangHandle.GetStr(formName, gb.Name, str, Status, ref strOut)) { gb.Text = strOut[0]; }
            if (!string.IsNullOrEmpty(strOut[1])) { gb.Font = new Font(gb.Font.FontFamily, Single.Parse(strOut[1])); }
            strOut[0] = "";
            strOut[1] = "";
            if (gb.Controls.Count >= 1) { ControlLoop(formName, gb.Controls); }
        }
        private static void ComBoxControls(Control ctrl, string formName)
        {
            ComboBox comBx = (ComboBox)ctrl;
            string[] str = { "" };
            string[] strOut = { "", "" };
            for (int i = 0; i < comBx.Items.Count; i++)
            {
                if (!MultiLangHandle.DicValue[formName].CtrlDict.ContainsKey(comBx.Name)) { continue; }
                str[0] = $"Item{i}";
                if (MultiLangHandle.GetStr(formName, comBx.Name, str, Status, ref strOut)) { comBx.Items[i] = strOut[0]; }
                strOut[0] = "";
                strOut[1] = "";
            }
        }
        private static void PanelControls(Control ctrl, string formName)
        {
            Panel pa = (Panel)ctrl;
            if (pa.Controls.Count >= 1) { ControlLoop(formName, pa.Controls); }
        }
        private static void TabControls(Control ctrl, string formName)
        {
            TabControl tcl = (TabControl)ctrl;
            string[] str = { "" };
            string[] strOut = { "", "" };
            for (int i = 0; i < tcl.TabPages.Count; i++)
            {
                if (!MultiLangHandle.DicValue[formName].CtrlDict.ContainsKey(tcl.Name)) { continue; }
                str[0] = tcl.TabPages[i].Name;
                if (MultiLangHandle.GetStr(formName, tcl.Name, str, Status, ref strOut)) { tcl.TabPages[i].Text = strOut[0]; }
                strOut[0] = "";
                strOut[1] = "";
                var Ctrls = tcl.TabPages[i].Controls;
                if (Ctrls.Count >= 1) { ControlLoop(formName, Ctrls); }
            }
        }
        private static void DataGridViewControls(Control ctrl, string formName)
        {
            DataGridView dgv = (DataGridView)ctrl;
            if (!MultiLangHandle.DicValue[formName].CtrlDict.ContainsKey(dgv.Name)) { return; }
            Dictionary<string, Atr> AtrName = MultiLangHandle.DicValue[formName].CtrlDict[dgv.Name];
            string[] str;
            int index;
            char[] charArray = new char[] { ',' };
            int cellIndex = 0;
            foreach (string key in AtrName.Keys)
            {
                try
                {
                    str = key.Split(charArray);
                    if (string.IsNullOrEmpty(AtrName[key].EN) || string.IsNullOrEmpty(AtrName[key].CN) || str.Length < 2) { continue; }
                    index = int.Parse(str[1]);
                    if (str.Length > 2)
                    {
                        cellIndex = int.Parse(str[2]);
                    }
                    switch (str[0])
                    {
                        case "RowHeaderText":
                            if (Status == 1)
                            {
                                dgv.Rows[index].HeaderCell.Value = AtrName[key].EN;
                            }
                            else if (Status == 2)
                            {
                                dgv.Rows[index].HeaderCell.Value = AtrName[key].OTHER;
                            }
                            else
                            {
                                dgv.Rows[index].HeaderCell.Value = AtrName[key].CN;
                            }
                            break;
                        case "RowHeaderFont":
                            if (Status == 1)
                            {
                                dgv.Rows[index].Height = int.Parse(AtrName[key].EN);
                            }
                            else if (Status == 2)
                            {
                                dgv.Rows[index].Height = int.Parse(AtrName[key].OTHER);
                            }
                            else
                            {
                                dgv.Rows[index].Height = int.Parse(AtrName[key].CN);
                            }
                            break;
                        case "ColumnHeaderText":
                            if (Status == 1)
                            {
                                dgv.Columns[index].HeaderCell.Value = AtrName[key].EN;
                            }
                            else if (Status == 2)
                            {
                                dgv.Columns[index].HeaderCell.Value = AtrName[key].OTHER;
                            }
                            else
                            {
                                dgv.Columns[index].HeaderCell.Value = AtrName[key].CN;
                            }
                            break;
                        case "ColumnHeaderFont":
                            if (Status == 1)
                            {
                                dgv.ColumnHeadersHeight = int.Parse(AtrName[key].EN);
                            }
                            else if (Status == 2)
                            {
                                dgv.ColumnHeadersHeight = int.Parse(AtrName[key].OTHER);
                            }
                            else
                            {
                                dgv.ColumnHeadersHeight = int.Parse(AtrName[key].CN);
                            }
                            break;
                        case "RowCellsText":
                            if (Status == 1)
                            {
                                dgv.Rows[index].Cells[cellIndex].Value = AtrName[key].EN;
                            }
                            else if (Status == 2)
                            {
                                dgv.Rows[index].Cells[cellIndex].Value = AtrName[key].OTHER;
                            }
                            else
                            {
                                dgv.Rows[index].Cells[cellIndex].Value = AtrName[key].CN;
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Log.Record($"MultiLang for datagrid view controls with error,err: {ex}");
                }
            }
        }

        public static string Trans(this string SrcStr)
        {
            if (string.IsNullOrEmpty(SrcStr)) { return SrcStr; }
            string[] vals = SrcStr.Split('(');
            if (DictValue.ContainsKey(vals[0]))
            {
                string otherVal = string.Empty;
                if (vals.Length>1)
                    otherVal = string.Concat("(", vals[1]);
                if (Status == 1)
                {
                    return  string.Concat(DictValue[vals[0]].EN, otherVal) ;
                }
                else if (Status == 2)
                {
                    return string.Concat(DictValue[vals[0]].OTHER, otherVal);
                }
                else
                {
                    return SrcStr;
                }
            }
            //else
            //{
            //    NoTrans(SrcStr);//测试开启
            //}
            return SrcStr;
        }
        public static void Trans(this DataGridViewRowCollection Dgvrc, int RowCount, int flag = 0)
        {
            for (int i = 0; i < RowCount; i++)
            {
                if (Dgvrc != null && Dgvrc.Count >= 1)
                {
                    if (Dgvrc[i].Cells[0].Value != null && flag == 0)
                    {
                        Dgvrc[i].Cells[0].Value = Dgvrc[i].Cells[0].Value.ToString().Trans();
                    }
                    else if (Dgvrc[i].HeaderCell.Value != null && flag == 1)
                    {
                        Dgvrc[i].HeaderCell.Value = Dgvrc[i].HeaderCell.Value.ToString().Trans();
                    }
                }
            }
        }
        public static void SetHeight(this DataGridViewRowCollection Dgvrc, int rowsNum, int height)
        {
            if (Dgvrc[rowsNum] != null && Status == 1)
            {
                Dgvrc[rowsNum].Height = height;
            }
        }
        internal static void GrowRecordCheckLanguage(ref string RecArrayName, ref string RecArrayValue)
        {
            string EnRecArrayName = RecArrayName.Trans();
            string EnRecArrayValue = RecArrayValue.Trans();
            RecArrayName = RecArrayName == EnRecArrayName ? RecArrayName.AlarmTrans() : EnRecArrayName;
            RecArrayValue = RecArrayValue == EnRecArrayValue ? RecArrayValue.AlarmTrans() : EnRecArrayValue;
        }
        /// <summary>
        /// 用于记录没有进行翻译的信息
        /// </summary>
        //private static void NoTrans(string str)
        //{
        //    if (!NoTransList.Contains(str))
        //    {
        //        NoTransList.Add(str);
        //        using (StreamWriter sw = new StreamWriter(FileHelper.NoTransLanguageFile, false, Encoding.UTF8))
        //        {
        //            sw.WriteLine(string.Concat(str, "", ""));
        //        }
        //    }
        //}
        /// <summary>
        /// 登录加载翻译数据
        /// </summary>
        public static void Load()
        {
            if (!File.Exists(FileHelper.LanguageFile)) { return; }
            using (FileStream fStream = new FileStream(FileHelper.LanguageFile, FileMode.Open, FileAccess.Read))
            {
                using (StreamReader SReader = new StreamReader(fStream, Encoding.UTF8))
                {
                    string tmp;
                    string[] strs;
                    while ((tmp = SReader.ReadLine()) != null)
                    {
                        strs = tmp.Split(',');
                        if (strs.Length == 3)
                        {
                            Atr1 atr = new Atr1
                            {
                                EN = strs[1],
                                OTHER = strs[2]
                            };
                            if (!DictValue.ContainsKey(strs[0]))
                            {
                                DictValue.Add(strs[0], atr);
                            }
                        }
                    }
                }
            }
        }
        internal struct Atr1
        {
            public string EN;
            public string OTHER;
        }
    }
    internal class MultiLangHandle
    {
        public static Dictionary<string, FormAtr> DicValue = new Dictionary<string, FormAtr>();
        public static void Load(string path)
        {
            if (!File.Exists(path)) { return; }
            XElement loadElement = XElement.Load(path);
            var reasons = loadElement.Descendants("Form").ToList();
            foreach (var element in reasons)
            {
                FormAtr formAtr = new FormAtr();
                formAtr.atr.CN = element.Element("Item").Attribute("CN").Value;
                formAtr.atr.EN = element.Element("Item").Attribute("EN").Value;
                formAtr.atr.OTHER = element.Element("Item").Attribute("OTHER").Value;
                AddChildNode(element, ref formAtr);
                if (!DicValue.ContainsKey(element.Attribute("Name").Value))
                {
                    DicValue.Add(element.Attribute("Name").Value, formAtr);
                }
            }
        }
        private static void AddChildNode(XElement element, ref FormAtr formAtr)
        {
            var reasons1 = element.Descendants("Ctrl").ToList();
            foreach (var element1 in reasons1)
            {
                var reasons2 = element1.Descendants("Item").ToList();
                Dictionary<string, Atr> atrDict = new Dictionary<string, Atr>();
                foreach (var element2 in reasons2)
                {
                    Atr atr = new Atr
                    {
                        CN = element2.Attribute("CN").Value,
                        EN = element2.Attribute("EN").Value,
                        OTHER = element2.Attribute("OTHER").Value
                    };
                    if (!atrDict.ContainsKey(element2.Attribute("ATR").Value))
                    {
                        atrDict.Add(element2.Attribute("ATR").Value, atr);
                    }
                }
                if (!formAtr.CtrlDict.ContainsKey(element1.Attribute("Name").Value))
                {
                    formAtr.CtrlDict.Add(element1.Attribute("Name").Value, atrDict);
                }
            }
        }
        public static bool GetStr(string formName, string ctrlName, string[] atr, int status, ref string[] strOut)
        {
            try
            {
                int count = DicValue[formName].CtrlDict[ctrlName].Count;
                if (status == 1)
                {
                    strOut[0] = DicValue[formName].CtrlDict[ctrlName][atr[0]].EN;
                    if (count == 2 && atr.Length == 2) { strOut[1] = DicValue[formName].CtrlDict[ctrlName][atr[1]].EN; }
                    return true;
                }
                else if (status == 2)
                {
                    strOut[0] = DicValue[formName].CtrlDict[ctrlName][atr[0]].OTHER;
                    if (count == 2 && atr.Length == 2) { strOut[1] = DicValue[formName].CtrlDict[ctrlName][atr[1]].OTHER; }
                    return true;
                }
                else
                {
                    strOut[0] = DicValue[formName].CtrlDict[ctrlName][atr[0]].CN;
                    if (count == 2 && atr.Length == 2) { strOut[1] = DicValue[formName].CtrlDict[ctrlName][atr[1]].CN; }
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public static bool GetStr(string formName, string[] atr, int status, ref string[] strOut)
        {
            try
            {
                if (status == 1)
                {
                    strOut[0] = DicValue[formName].atr.EN;
                    return true;
                }
                else if (status == 2)
                {
                    strOut[0] = DicValue[formName].atr.OTHER;
                    return true;
                }
                else
                {
                    strOut[0] = DicValue[formName].atr.CN;
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        internal class FormAtr
        {
            public Atr atr;
            public Dictionary<string, Dictionary<string, Atr>> CtrlDict;
            public FormAtr()
            {
                atr = new Atr();
                CtrlDict = new Dictionary<string, Dictionary<string, Atr>>();
            }
        }
    }
    internal struct Atr
    {
        public string CN;
        public string EN;
        public string OTHER;
    }
}
