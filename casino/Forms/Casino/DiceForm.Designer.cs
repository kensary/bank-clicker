namespace casino.Forms
{
    partial class DiceForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiceForm));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            LabelValue = new Label();
            label1 = new Label();
            labelBalance = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            textBox2 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(59, 76);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = Casino.Properties.Resources.dice6;
            pictureBox2.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox2.Location = new Point(103, 94);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(215, 153);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // LabelValue
            // 
            LabelValue.AutoSize = true;
            LabelValue.BackColor = Color.Transparent;
            LabelValue.Font = new Font("Cascadia Code SemiBold", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LabelValue.ForeColor = Color.White;
            LabelValue.Location = new Point(194, 45);
            LabelValue.Name = "LabelValue";
            LabelValue.Size = new Size(38, 43);
            LabelValue.TabIndex = 3;
            LabelValue.Text = "6";
            LabelValue.Click += LabelValue_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Cascadia Code SemiBold", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.White;
            label1.Location = new Point(93, 250);
            label1.Name = "label1";
            label1.Size = new Size(247, 43);
            label1.TabIndex = 4;
            label1.Text = "x7 множитель";
            // 
            // labelBalance
            // 
            labelBalance.AutoSize = true;
            labelBalance.BackColor = Color.Transparent;
            labelBalance.Font = new Font("Cascadia Code SemiBold", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelBalance.ForeColor = Color.White;
            labelBalance.Location = new Point(103, 2);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(209, 43);
            labelBalance.TabIndex = 5;
            labelBalance.Text = "баланс: 0$";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.LightSteelBlue;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Cascadia Mono", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(106, 286);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(215, 39);
            textBox1.TabIndex = 6;
            textBox1.Text = "ставка";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // button1
            // 
            button1.Font = new Font("Cascadia Code SemiBold", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(106, 376);
            button1.Name = "button1";
            button1.Size = new Size(215, 43);
            button1.TabIndex = 7;
            button1.Text = "играть";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.LightSteelBlue;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Cascadia Mono", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBox2.Location = new Point(103, 331);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(215, 39);
            textBox2.TabIndex = 8;
            textBox2.Text = "число";
            textBox2.TextAlign = HorizontalAlignment.Center;
            // 
            // DiceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(434, 431);
            Controls.Add(textBox2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(labelBalance);
            Controls.Add(label1);
            Controls.Add(LabelValue);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "DiceForm";
            Text = "DiceForm";
            Load += DiceForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label LabelValue;
        private Label label1;
        private Label labelBalance;
        private TextBox textBox1;
        private Button button1;
        private TextBox textBox2;
    }
}