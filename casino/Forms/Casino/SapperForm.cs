using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace casino.Forms.Casino
{
    public partial class SapperForm : Form
    {
        bool[] bools = new bool[9];
        int balanceX = 1;
        double Result = 0;

        private void placeUpdate()
        {
            FalseEnabledImages(false);

            GoodImageButtons();

            button2.Enabled = false;
        }
        private void FalseEnabledImages(bool value)
        {
            pictureBox12.Enabled = value;
            pictureBox22.Enabled = value;
            pictureBox32.Enabled = value;
            pictureBox42.Enabled = value;
            pictureBox52.Enabled = value;
            pictureBox62.Enabled = value;
            pictureBox72.Enabled = value;
            pictureBox82.Enabled = value;
            pictureBox92.Enabled = value;
        }
        private void clickBad(PictureBox pic,int num)
        {
            if (bools[num])
            {
                pic.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperbad.png");

                pictureBox12.Enabled = false;
                pictureBox22.Enabled = false;
                pictureBox32.Enabled = false;
                pictureBox42.Enabled = false;
                pictureBox52.Enabled = false;
                pictureBox62.Enabled = false;
                pictureBox72.Enabled = false;
                pictureBox82.Enabled = false;
                pictureBox92.Enabled = false;

                button1.Enabled = true;
                button2.Enabled = false;

                balanceX = 1;
            }
            else
            {
                pic.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperluck.png");

                balanceX += 1;
            }
        }
        private void GoodImageButtons()
        {
            pictureBox12.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox22.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox32.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox42.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox52.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox62.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox72.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox82.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
            pictureBox92.BackgroundImage = Image.FromFile("C:\\Users\\youra\\source\\repos\\casino\\casino\\Forms\\Casino\\imageSapper\\sapperGood.png");
        }
        public SapperForm()
        {
            InitializeComponent();
            labelBalance.Text = $"баланс: {UserData.Balance}$";
            placeUpdate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bools[0] = false;
            bools[1] = false;
            bools[2] = false;
            bools[3] = false;
            bools[4] = false;
            bools[5] = false;
            bools[6] = false;
            bools[7] = false;
            bools[8] = false;

            GoodImageButtons();

            if (!int.TryParse(textBox1.Text, out int result))
            {
                return;
            }
            if (result > UserData.Balance)
            {
                return;
            }
            Random random = new Random();

            bools[random.Next(0, 9)] = true;

            while(true)
            {
                int a = random.Next(0, 9);
                if (bools[a] == false)
                {
                    bools[a] = true;
                    break;
                }
            }

            UserData.Balance -= result;
            labelBalance.Text = UserData.Balance.ToString();

            FalseEnabledImages(true);
            button2.Enabled = true;
            Result = result;
            button1.Enabled = false;
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox12,0);
        }

        private void pictureBox22_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox22,1);
        }

        private void pictureBox32_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox32,2);
        }

        private void pictureBox42_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox42,3);
        }

        private void pictureBox52_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox52,4);
        }

        private void pictureBox62_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox62,5);
        }

        private void pictureBox72_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox72,6);
        }

        private void pictureBox82_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox82,7);
        }

        private void pictureBox92_Click(object sender, EventArgs e)
        {
            clickBad(pictureBox92,8);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserData.Balance += balanceX * Result;
            button2.Enabled = false;
            FalseEnabledImages(false);

            balanceX = 1;

            button1.Enabled = true;

            labelBalance.Text = UserData.Balance.ToString();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
