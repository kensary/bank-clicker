using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace casino.Forms
{
    public partial class DiceForm : Form
    {
        public DiceForm()
        {
            InitializeComponent();
            labelBalance.Text = "баланс: " + UserData.Balance.ToString();
        }

        private void LabelValue_Click(object sender, EventArgs e)
        {

        }

        private void DiceForm_Load(object sender, EventArgs e)
        {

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
            if (!int.TryParse(textBox2.Text, out int resultValue))
            {
                return;
            }
            if (textBox2.Text.Length != 1 || resultValue == 0)
            {
                return;
            }
            if (result > UserData.Balance)
            {
                return;
            }
            Random ranValue = new Random();
            int value = ranValue.Next(1, 7);
            LabelValue.Text = value.ToString();
            switch (value)
            {
                case 1:
                    pictureBox2.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageDice\\dice1.png");
                    break;
                case 2:
                    pictureBox2.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageDice\\dice2.png");
                    break;
                case 3:
                    pictureBox2.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageDice\\dice3.png");
                    break;
                case 4:
                    pictureBox2.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageDice\\dice4.png");
                    break;
                case 5:
                    pictureBox2.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageDice\\dice5.png");
                    break;
                case 6:
                    pictureBox2.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageDice\\dice6.png");
                    break;
            }
            UserData.Balance -= result;
            if (value == resultValue)
            {
                UserData.Balance += result * 7;
            }
            labelBalance.Text = UserData.Balance.ToString();
        }
    }
}
