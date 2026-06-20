namespace DemkaHELP
{
    partial class TovarControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            categorylabel = new Label();
            label2 = new Label();
            namelabel = new Label();
            opisanielabel = new Label();
            proizvodlabel = new Label();
            postavlabel = new Label();
            pricelabel = new Label();
            edinicizmlabel = new Label();
            quantitylabel = new Label();
            finalpricelabel = new Label();
            label11 = new Label();
            activediscountlabel = new Label();
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            tovarpicturebox = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tovarpicturebox).BeginInit();
            SuspendLayout();
            // 
            // categorylabel
            // 
            categorylabel.AutoSize = true;
            categorylabel.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold);
            categorylabel.Location = new Point(137, 5);
            categorylabel.Name = "categorylabel";
            categorylabel.Size = new Size(142, 23);
            categorylabel.TabIndex = 1;
            categorylabel.Text = "Категория товара";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold);
            label2.Location = new Point(286, 5);
            label2.Name = "label2";
            label2.Size = new Size(14, 23);
            label2.TabIndex = 2;
            label2.Text = "|";
            // 
            // namelabel
            // 
            namelabel.AutoSize = true;
            namelabel.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold);
            namelabel.Location = new Point(306, 5);
            namelabel.Name = "namelabel";
            namelabel.Size = new Size(163, 23);
            namelabel.TabIndex = 3;
            namelabel.Text = "Наименование товара";
            // 
            // opisanielabel
            // 
            opisanielabel.AutoSize = true;
            opisanielabel.Font = new Font("Segoe Print", 9F);
            opisanielabel.Location = new Point(137, 28);
            opisanielabel.Name = "opisanielabel";
            opisanielabel.Size = new Size(125, 21);
            opisanielabel.TabIndex = 4;
            opisanielabel.Text = "Описание товара:";
            // 
            // proizvodlabel
            // 
            proizvodlabel.AutoSize = true;
            proizvodlabel.Font = new Font("Segoe Print", 9F);
            proizvodlabel.Location = new Point(137, 51);
            proizvodlabel.Name = "proizvodlabel";
            proizvodlabel.Size = new Size(109, 21);
            proizvodlabel.TabIndex = 5;
            proizvodlabel.Text = "Производитель:";
            // 
            // postavlabel
            // 
            postavlabel.AutoSize = true;
            postavlabel.Font = new Font("Segoe Print", 9F);
            postavlabel.Location = new Point(137, 74);
            postavlabel.Name = "postavlabel";
            postavlabel.Size = new Size(86, 21);
            postavlabel.TabIndex = 6;
            postavlabel.Text = "Поставщик:";
            // 
            // pricelabel
            // 
            pricelabel.AutoSize = true;
            pricelabel.Font = new Font("Segoe Print", 9F);
            pricelabel.Location = new Point(137, 97);
            pricelabel.Name = "pricelabel";
            pricelabel.Size = new Size(45, 21);
            pricelabel.TabIndex = 7;
            pricelabel.Text = "Цена:";
            // 
            // edinicizmlabel
            // 
            edinicizmlabel.AutoSize = true;
            edinicizmlabel.Font = new Font("Segoe Print", 9F);
            edinicizmlabel.Location = new Point(137, 120);
            edinicizmlabel.Name = "edinicizmlabel";
            edinicizmlabel.Size = new Size(133, 21);
            edinicizmlabel.TabIndex = 8;
            edinicizmlabel.Text = "Единица измерения:";
            // 
            // quantitylabel
            // 
            quantitylabel.AutoSize = true;
            quantitylabel.Font = new Font("Segoe Print", 9F);
            quantitylabel.Location = new Point(137, 139);
            quantitylabel.Name = "quantitylabel";
            quantitylabel.Size = new Size(160, 21);
            quantitylabel.TabIndex = 9;
            quantitylabel.Text = "Колличество на складе:";
            // 
            // finalpricelabel
            // 
            finalpricelabel.AutoSize = true;
            finalpricelabel.Font = new Font("Segoe Print", 9F);
            finalpricelabel.Location = new Point(274, 97);
            finalpricelabel.Name = "finalpricelabel";
            finalpricelabel.Size = new Size(108, 21);
            finalpricelabel.TabIndex = 10;
            finalpricelabel.Text = "Итоговая цена:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe Print", 9F);
            label11.Location = new Point(243, 97);
            label11.Name = "label11";
            label11.Size = new Size(14, 21);
            label11.TabIndex = 11;
            label11.Text = "|";
            // 
            // activediscountlabel
            // 
            activediscountlabel.BorderStyle = BorderStyle.Fixed3D;
            activediscountlabel.Font = new Font("Segoe Print", 9F);
            activediscountlabel.Location = new Point(595, 5);
            activediscountlabel.Name = "activediscountlabel";
            activediscountlabel.Size = new Size(120, 163);
            activediscountlabel.TabIndex = 12;
            activediscountlabel.Text = "Действующая скидка:";
            activediscountlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(tovarpicturebox);
            panel1.Controls.Add(activediscountlabel);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(finalpricelabel);
            panel1.Controls.Add(quantitylabel);
            panel1.Controls.Add(edinicizmlabel);
            panel1.Controls.Add(pricelabel);
            panel1.Controls.Add(postavlabel);
            panel1.Controls.Add(proizvodlabel);
            panel1.Controls.Add(opisanielabel);
            panel1.Controls.Add(namelabel);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(categorylabel);
            panel1.Location = new Point(7, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(718, 168);
            panel1.TabIndex = 0;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe Print", 9F);
            button2.Location = new Point(468, 93);
            button2.Name = "button2";
            button2.Size = new Size(121, 29);
            button2.TabIndex = 7;
            button2.Text = "Редактировать";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe Print", 9F);
            button1.Location = new Point(468, 128);
            button1.Name = "button1";
            button1.Size = new Size(121, 30);
            button1.TabIndex = 6;
            button1.Text = "Удалить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tovarpicturebox
            // 
            tovarpicturebox.Location = new Point(3, 5);
            tovarpicturebox.Name = "tovarpicturebox";
            tovarpicturebox.Size = new Size(128, 155);
            tovarpicturebox.SizeMode = PictureBoxSizeMode.StretchImage;
            tovarpicturebox.TabIndex = 13;
            tovarpicturebox.TabStop = false;
            // 
            // TovarControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "TovarControl";
            Size = new Size(733, 177);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tovarpicturebox).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label categorylabel;
        private Label label2;
        private Label namelabel;
        private Label opisanielabel;
        private Label proizvodlabel;
        private Label postavlabel;
        private Label pricelabel;
        private Label edinicizmlabel;
        private Label quantitylabel;
        private Label finalpricelabel;
        private Label label11;
        private Label activediscountlabel;
        private Panel panel1;
        private PictureBox tovarpicturebox;
        private Button button2;
        private Button button1;
    }
}
