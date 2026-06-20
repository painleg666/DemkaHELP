namespace DemkaHELP
{
    partial class MainForm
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
            label1 = new Label();
            label2 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            label4 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label5 = new Label();
            button2 = new Button();
            button3 = new Button();
            label6 = new Label();
            radioButton3 = new RadioButton();
            radioButton4 = new RadioButton();
            button4 = new Button();
            button5 = new Button();
            label7 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            label8 = new Label();
            radioButton5 = new RadioButton();
            radioButton6 = new RadioButton();
            radioButton7 = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Print", 11.25F, FontStyle.Bold);
            label1.Location = new Point(104, 46);
            label1.Name = "label1";
            label1.Size = new Size(57, 26);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe Print", 11.25F, FontStyle.Bold);
            label2.Location = new Point(505, 46);
            label2.Name = "label2";
            label2.Size = new Size(57, 26);
            label2.TabIndex = 1;
            label2.Text = "label2";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.MistyRose;
            flowLayoutPanel1.Location = new Point(12, 75);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.RightToLeft = RightToLeft.No;
            flowLayoutPanel1.Size = new Size(759, 431);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.иконка_мебель_1_вариант;
            pictureBox1.Location = new Point(12, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(86, 68);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe Print", 11.25F, FontStyle.Bold);
            label3.Location = new Point(104, 1);
            label3.Name = "label3";
            label3.Size = new Size(167, 26);
            label3.TabIndex = 4;
            label3.Text = "ООО \"Мир мебели\"";
            // 
            // button1
            // 
            button1.BackColor = Color.SlateGray;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            button1.ForeColor = Color.Purple;
            button1.Location = new Point(777, 7);
            button1.Name = "button1";
            button1.Size = new Size(121, 37);
            button1.TabIndex = 5;
            button1.Text = "Товары";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(777, 70);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(121, 23);
            textBox1.TabIndex = 6;
            textBox1.KeyUp += textBox1_KeyUp;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe Print", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(777, 47);
            label4.Name = "label4";
            label4.Size = new Size(50, 21);
            label4.TabIndex = 7;
            label4.Text = "Поиск:";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            radioButton1.Location = new Point(777, 183);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(100, 23);
            radioButton1.TabIndex = 8;
            radioButton1.TabStop = true;
            radioButton1.Text = "По убыванию";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            radioButton2.Location = new Point(777, 208);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(121, 23);
            radioButton2.TabIndex = 9;
            radioButton2.TabStop = true;
            radioButton2.Text = "По возрастанию";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe Print", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.Location = new Point(777, 164);
            label5.Name = "label5";
            label5.Size = new Size(91, 21);
            label5.TabIndex = 10;
            label5.Text = "Сортировка:";
            // 
            // button2
            // 
            button2.BackColor = Color.SlateGray;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            button2.ForeColor = Color.Purple;
            button2.Location = new Point(777, 234);
            button2.Name = "button2";
            button2.Size = new Size(121, 55);
            button2.TabIndex = 11;
            button2.Text = "Добавить товары";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.SlateGray;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            button3.ForeColor = Color.Purple;
            button3.Location = new Point(777, 404);
            button3.Name = "button3";
            button3.Size = new Size(121, 48);
            button3.TabIndex = 16;
            button3.Text = "Добавить заказы";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe Print", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(777, 331);
            label6.Name = "label6";
            label6.Size = new Size(91, 21);
            label6.TabIndex = 15;
            label6.Text = "Сортировка:";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            radioButton3.Location = new Point(777, 375);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(121, 23);
            radioButton3.TabIndex = 14;
            radioButton3.TabStop = true;
            radioButton3.Text = "По возрастанию";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            radioButton4.Location = new Point(777, 350);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(100, 23);
            radioButton4.TabIndex = 13;
            radioButton4.TabStop = true;
            radioButton4.Text = "По убыванию";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += radioButton4_CheckedChanged;
            // 
            // button4
            // 
            button4.BackColor = Color.SlateGray;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            button4.ForeColor = Color.Purple;
            button4.Location = new Point(777, 293);
            button4.Name = "button4";
            button4.Size = new Size(121, 37);
            button4.TabIndex = 12;
            button4.Text = "Заказы";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.SlateGray;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            button5.ForeColor = Color.Purple;
            button5.Location = new Point(777, 458);
            button5.Name = "button5";
            button5.Size = new Size(121, 48);
            button5.TabIndex = 17;
            button5.Text = "Назад";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe Print", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(777, 96);
            label7.Name = "label7";
            label7.Size = new Size(118, 42);
            label7.TabIndex = 18;
            label7.Text = "Сортировка \r\nпо поставщикам\r\n";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Все поставщики" });
            comboBox1.Location = new Point(777, 141);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 19;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Все скидки", "от 1 до 10", "от 11 до 20" });
            comboBox2.Location = new Point(650, 7);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 20;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe Print", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label8.Location = new Point(277, 5);
            label8.Name = "label8";
            label8.Size = new Size(91, 21);
            label8.TabIndex = 21;
            label8.Text = "Сортировка:";
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            radioButton5.Location = new Point(374, 28);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(69, 23);
            radioButton5.TabIndex = 23;
            radioButton5.TabStop = true;
            radioButton5.Text = "По цене";
            radioButton5.UseVisualStyleBackColor = true;
            radioButton5.CheckedChanged += radioButton5_CheckedChanged;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            radioButton6.Location = new Point(374, 7);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(83, 23);
            radioButton6.TabIndex = 22;
            radioButton6.TabStop = true;
            radioButton6.Text = "По кол-ву";
            radioButton6.UseVisualStyleBackColor = true;
            radioButton6.CheckedChanged += radioButton6_CheckedChanged;
            // 
            // radioButton7
            // 
            radioButton7.AutoSize = true;
            radioButton7.Font = new Font("Segoe Print", 8.25F, FontStyle.Bold);
            radioButton7.Location = new Point(374, 49);
            radioButton7.Name = "radioButton7";
            radioButton7.Size = new Size(82, 23);
            radioButton7.TabIndex = 24;
            radioButton7.TabStop = true;
            radioButton7.Text = "По скидке";
            radioButton7.UseVisualStyleBackColor = true;
            radioButton7.CheckedChanged += radioButton7_CheckedChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(903, 512);
            Controls.Add(radioButton7);
            Controls.Add(radioButton5);
            Controls.Add(radioButton6);
            Controls.Add(label8);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label7);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(label6);
            Controls.Add(radioButton3);
            Controls.Add(radioButton4);
            Controls.Add(button4);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ООО \"Мир Мебели\"";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox pictureBox1;
        private Label label3;
        private Button button1;
        private TextBox textBox1;
        private Label label4;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label5;
        private Button button2;
        private Button button3;
        private Label label6;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private Button button4;
        private Button button5;
        private Label label7;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label label8;
        private RadioButton radioButton5;
        private RadioButton radioButton6;
        private RadioButton radioButton7;
    }
}