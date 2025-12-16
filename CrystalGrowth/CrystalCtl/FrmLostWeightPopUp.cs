using CrystalGrowth.Unities;
using System;
using System.Threading;
using System.Windows.Forms;

namespace CrystalGrowth.CrystalCtl
{
    internal partial class FrmLostWeightPopUp : Form
    {
        public FrmLostWeightPopUp()
        {
            InitializeComponent();
            MultiLang.Change(Name, Controls);
        }
        private void FrmLostWeightPopUp_Load(object sender, EventArgs e)
        {
            LabTextMsg.Text = "晶体失重保护是否开启？";
            LabTextTime.Text = "00:00:00";
        }
        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnConfirm))
            {
                PLC.SendBit(30, 133, 1);
                Record.WriteIn("失重保护确认", "ON", "Yellow");
                Close();
                Thread.Sleep(2000);
                Alarm.LostWeightFlag = true; //报警取消
                Alarm.LostWeightDlgFlag = false;
            }
        }
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (DouClick.ThreeSec(ref BtnCancel))
            {
                if (BtnCancel.Text == "关  闭")
                {
                    Close();
                }
                else
                {
                    PLC.SendBit(30, 134, 1);
                    Record.WriteIn("失重保护关闭", "ON", "Yellow");
                    Close();
                    Thread.Sleep(2000);
                }
                //报警取消
                Alarm.LostWeightFlag = true;
                Alarm.LostWeightDlgFlag = false;
            }
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            LabTextTime.Text = PLC.ReadOthersValue[31].TimeToStr();
            if (PLC.ReadOthersValue[31] == 0)//倒计时结束，提示自动失重保护
            {
                LabTextMsg.Text = "倒计时结束，已开始自动失重保护！";
                BtnCancel.Text = "关  闭";
                BtnConfirm.Visible = false;
            }
        }
    }
}
