using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace casino.Forms.Casino
{
    public partial class RocketForm : Form
    {
        double h = 1;
        Random ran = new Random();
        double Result = 0;
        public RocketForm()
        {
            InitializeComponent();
            label2.Text = $"баланс: {UserData.Balance.ToString()}$";
            button2.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            h += 0.1;
            label1.Text = Math.Round(h, 2).ToString() + "X";
            if (5 == ran.Next(1, 60))
            {
                button2.Enabled = false;
                timer1.Enabled = false;
                h = 1;
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int result))
            {
                return;
            }
            if (result > UserData.Balance)
            {
                return;
            }
            Result = result;

            button2.Enabled = true;
            timer1.Enabled = true;

            UserData.Balance -= result;
            label2.Text = $"баланс: {UserData.Balance}$";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            timer1.Enabled= false;
            UserData.Balance = Math.Round(UserData.Balance + (Result * h),2);
            h = 1;
            label2.Text = $"баланс: {UserData.Balance}$";
        }
    }
}
