namespace DemkaHELP
{
    partial class AddRedactTovarForm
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
            comboBoxName = new ComboBox();
            comboBoxPostav = new ComboBox();
            comboBoxCategory = new ComboBox();
            comboBoxProizvod = new ComboBox();
            maskedTextBoxArticle = new MaskedTextBox();
            maskedTextBoxPrice = new MaskedTextBox();
            textBoxOpisanie = new TextBox();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            textBoxEdinicEzm = new TextBox();
            numericUpDownQuantity = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            maskedTextBoxDiscount = new MaskedTextBox();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            SuspendLayout();
            // 
            // comboBoxName
            // 
            comboBoxName.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxName.FormattingEnabled = true;
            comboBoxName.Location = new Point(124, 78);
            comboBoxName.Name = "comboBoxName";
            comboBoxName.Size = new Size(129, 23);
            comboBoxName.TabIndex = 0;
            // 
            // comboBoxPostav
            // 
            comboBoxPostav.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPostav.FormattingEnabled = true;
            comboBoxPostav.Location = new Point(124, 187);
            comboBoxPostav.Name = "comboBoxPostav";
            comboBoxPostav.Size = new Size(129, 23);
            comboBoxPostav.TabIndex = 2;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(124, 256);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(129, 23);
            comboBoxCategory.TabIndex = 3;
            // 
            // comboBoxProizvod
            // 
            comboBoxProizvod.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProizvod.FormattingEnabled = true;
            comboBoxProizvod.Location = new Point(124, 220);
            comboBoxProizvod.Name = "comboBoxProizvod";
            comboBoxProizvod.Size = new Size(129, 23);
            comboBoxProizvod.TabIndex = 4;
            // 
            // maskedTextBoxArticle
            // 
            maskedTextBoxArticle.Location = new Point(124, 50);
            maskedTextBoxArticle.Mask = ">L000LL";
            maskedTextBoxArticle.Name = "maskedTextBoxArticle";
            maskedTextBoxArticle.Size = new Size(129, 23);
            maskedTextBoxArticle.TabIndex = 6;
            // 
            // maskedTextBoxPrice
            // 
            maskedTextBoxPrice.Location = new Point(124, 156);
            maskedTextBoxPrice.Mask = "99999";
            maskedTextBoxPrice.Name = "maskedTextBoxPrice";
            maskedTextBoxPrice.Size = new Size(129, 23);
            maskedTextBoxPrice.TabIndex = 7;
            // 
            // textBoxOpisanie
            // 
            textBoxOpisanie.Location = new Point(517, 50);
            textBoxOpisanie.Multiline = true;
            textBoxOpisanie.Name = "textBoxOpisanie";
            textBoxOpisanie.Size = new Size(230, 80);
            textBoxOpisanie.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.иконка_мебель_1_вариант;
            pictureBox1.Location = new Point(598, 220);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(147, 119);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(477, 366);
            button1.Name = "button1";
            button1.Size = new Size(115, 23);
            button1.TabIndex = 10;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(598, 366);
            button2.Name = "button2";
            button2.Size = new Size(149, 23);
            button2.TabIndex = 11;
            button2.Text = "Загрузить фото";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBoxEdinicEzm
            // 
            textBoxEdinicEzm.Location = new Point(124, 116);
            textBoxEdinicEzm.Name = "textBoxEdinicEzm";
            textBoxEdinicEzm.Size = new Size(129, 23);
            textBoxEdinicEzm.TabIndex = 12;
            textBoxEdinicEzm.Text = "шт.";
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Location = new Point(124, 339);
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(129, 23);
            numericUpDownQuantity.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(5, 48);
            label1.Name = "label1";
            label1.Size = new Size(79, 23);
            label1.TabIndex = 14;
            label1.Text = "Артикул ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(5, 78);
            label2.Name = "label2";
            label2.Size = new Size(107, 23);
            label2.TabIndex = 15;
            label2.Text = "Наименование";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(5, 116);
            label3.Name = "label3";
            label3.Size = new Size(97, 23);
            label3.TabIndex = 16;
            label3.Text = "Единица изм";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(5, 154);
            label4.Name = "label4";
            label4.Size = new Size(49, 23);
            label4.TabIndex = 17;
            label4.Text = "Цена ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.Location = new Point(5, 185);
            label5.Name = "label5";
            label5.Size = new Size(90, 23);
            label5.TabIndex = 18;
            label5.Text = "Поставщик";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(5, 220);
            label6.Name = "label6";
            label6.Size = new Size(113, 23);
            label6.TabIndex = 19;
            label6.Text = "Производитель";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(5, 256);
            label7.Name = "label7";
            label7.Size = new Size(86, 23);
            label7.TabIndex = 20;
            label7.Text = "Категория";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label8.Location = new Point(5, 296);
            label8.Name = "label8";
            label8.Size = new Size(58, 23);
            label8.TabIndex = 21;
            label8.Text = "Скидка";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label9.Location = new Point(5, 339);
            label9.Name = "label9";
            label9.Size = new Size(59, 23);
            label9.TabIndex = 22;
            label9.Text = "Кол-во";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label10.Location = new Point(434, 50);
            label10.Name = "label10";
            label10.Size = new Size(77, 23);
            label10.TabIndex = 23;
            label10.Text = "Описание";
            // 
            // maskedTextBoxDiscount
            // 
            maskedTextBoxDiscount.Location = new Point(124, 296);
            maskedTextBoxDiscount.Mask = "000";
            maskedTextBoxDiscount.Name = "maskedTextBoxDiscount";
            maskedTextBoxDiscount.Size = new Size(129, 23);
            maskedTextBoxDiscount.TabIndex = 24;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe Print", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label11.Location = new Point(289, 9);
            label11.Name = "label11";
            label11.Size = new Size(173, 28);
            label11.TabIndex = 25;
            label11.Text = "Добавление товара";
            // 
            // AddRedactTovarForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label11);
            Controls.Add(maskedTextBoxDiscount);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numericUpDownQuantity);
            Controls.Add(textBoxEdinicEzm);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Controls.Add(textBoxOpisanie);
            Controls.Add(maskedTextBoxPrice);
            Controls.Add(maskedTextBoxArticle);
            Controls.Add(comboBoxProizvod);
            Controls.Add(comboBoxCategory);
            Controls.Add(comboBoxPostav);
            Controls.Add(comboBoxName);
            Name = "AddRedactTovarForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddRedactTovarForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxName;
        private ComboBox comboBoxPostav;
        private ComboBox comboBoxCategory;
        private ComboBox comboBoxProizvod;
        private MaskedTextBox maskedTextBoxArticle;
        private MaskedTextBox maskedTextBoxPrice;
        private TextBox textBoxOpisanie;
        private PictureBox pictureBox1;
        private Button button1;
        private Button button2;
        private TextBox textBoxEdinicEzm;
        private NumericUpDown numericUpDownQuantity;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private MaskedTextBox maskedTextBoxDiscount;
        private Label label11;
    }
}