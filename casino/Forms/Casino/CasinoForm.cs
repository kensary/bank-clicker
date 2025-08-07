using casino.Forms;
using casino.Forms.Casino;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace casino
{
    public partial class CasinoForm : Form
    {
        public CasinoForm()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            DiceForm diceForm = new DiceForm();
            this.Hide();
            diceForm.ShowDialog();
            this.Show();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            SapperForm Form = new SapperForm();
            this.Hide();
            Form.ShowDialog();
            this.Show();
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            RocketForm Form = new RocketForm();
            this.Hide();
            Form.ShowDialog();
            this.Show();
        }
    }
}
