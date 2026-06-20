namespace DemkaHELP
{
    partial class ZakazControl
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
            panel1 = new Panel();
            panel2 = new Panel();
            button1 = new Button();
            DataZakazLabel = new Label();
            AdressPvzZakazLabel = new Label();
            ArticleZakazLabel = new Label();
            StatusZakazLabel = new Label();
            DateDeliveryLabel = new Label();
            button2 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Gainsboro;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(DateDeliveryLabel);
            panel1.Location = new Point(4, 7);
            panel1.Name = "panel1";
            panel1.Size = new Size(722, 166);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(DataZakazLabel);
            panel2.Controls.Add(AdressPvzZakazLabel);
            panel2.Controls.Add(ArticleZakazLabel);
            panel2.Controls.Add(StatusZakazLabel);
            panel2.Location = new Point(13, 14);
            panel2.Name = "panel2";
            panel2.Size = new Size(541, 127);
            panel2.TabIndex = 5;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe Print", 9F);
            button1.Location = new Point(395, 84);
            button1.Name = "button1";
            button1.Size = new Size(121, 30);
            button1.TabIndex = 4;
            button1.Text = "Удалить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // DataZakazLabel
            // 
            DataZakazLabel.AutoSize = true;
            DataZakazLabel.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DataZakazLabel.Location = new Point(2, 101);
            DataZakazLabel.Name = "DataZakazLabel";
            DataZakazLabel.Size = new Size(104, 23);
            DataZakazLabel.TabIndex = 3;
            DataZakazLabel.Text = "Дата заказа:";
            // 
            // AdressPvzZakazLabel
            // 
            AdressPvzZakazLabel.AutoSize = true;
            AdressPvzZakazLabel.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AdressPvzZakazLabel.Location = new Point(2, 68);
            AdressPvzZakazLabel.Name = "AdressPvzZakazLabel";
            AdressPvzZakazLabel.Size = new Size(161, 23);
            AdressPvzZakazLabel.TabIndex = 2;
            AdressPvzZakazLabel.Text = "Адрес пункта выдачи";
            // 
            // ArticleZakazLabel
            // 
            ArticleZakazLabel.AutoSize = true;
            ArticleZakazLabel.Font = new Font("Segoe Print", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ArticleZakazLabel.Location = new Point(-1, 0);
            ArticleZakazLabel.Name = "ArticleZakazLabel";
            ArticleZakazLabel.Size = new Size(142, 26);
            ArticleZakazLabel.TabIndex = 0;
            ArticleZakazLabel.Text = "Артикул заказа";
            // 
            // StatusZakazLabel
            // 
            StatusZakazLabel.AutoSize = true;
            StatusZakazLabel.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            StatusZakazLabel.Location = new Point(2, 33);
            StatusZakazLabel.Name = "StatusZakazLabel";
            StatusZakazLabel.Size = new Size(117, 23);
            StatusZakazLabel.TabIndex = 1;
            StatusZakazLabel.Text = "Статус заказа";
            // 
            // DateDeliveryLabel
            // 
            DateDeliveryLabel.BorderStyle = BorderStyle.FixedSingle;
            DateDeliveryLabel.Font = new Font("Segoe Print", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DateDeliveryLabel.Location = new Point(574, 14);
            DateDeliveryLabel.Name = "DateDeliveryLabel";
            DateDeliveryLabel.Size = new Size(134, 127);
            DateDeliveryLabel.TabIndex = 4;
            DateDeliveryLabel.Text = "Дата доставки:";
            DateDeliveryLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe Print", 9F);
            button2.Location = new Point(395, 49);
            button2.Name = "button2";
            button2.Size = new Size(121, 29);
            button2.TabIndex = 5;
            button2.Text = "Редактировать";
            button2.UseVisualStyleBackColor = true;
            // 
            // ZakazControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "ZakazControl";
            Size = new Size(733, 177);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label StatusZakazLabel;
        private Label ArticleZakazLabel;
        private Panel panel2;
        private Label DataZakazLabel;
        private Label AdressPvzZakazLabel;
        private Label DateDeliveryLabel;
        private Button button1;
        private Button button2;
    }
}
