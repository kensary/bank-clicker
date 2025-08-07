using System.ComponentModel;

namespace casino
{
    public partial class FormBalance : Form
    {
        private double click  = 1;
        private double upgrate = 100;

        public FormBalance()
        {
            InitializeComponent();
            label1.Text = UserData.Balance.ToString() + "$";
            label2.Text = click.ToString() + "$ за клик";
            label3.Text = $"upgrade({upgrate.ToString()})";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            UserData.Balance += click;
            label1.Text = UserData.Balance.ToString() + "$";
        }

        private void label3_Click(object sender, EventArgs e)
        {
            if (UserData.Balance < upgrate)
            {
                return;
            }
            UserData.Balance -= upgrate;
            click *= 2;
            upgrate *= 2;
            label1.Text = UserData.Balance.ToString() + "$";
            label2.Text = click.ToString() + "$ за клик";
            label3.Text = $"upgrade({upgrate.ToString()})";
            if (click >= 256)
            {
                label3.Enabled = false;
                label3.Visible = false;
            }
        }

        private void buttonCasino_Click(object sender, EventArgs e)
        {
            CasinoForm form = new CasinoForm();
            this.Hide();
            form.ShowDialog();
            this.Show();
        }
    }
}
