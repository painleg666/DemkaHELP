namespace DemkaHELP
{
    partial class AuthForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            checkBox1 = new CheckBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Print", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(71, 11);
            label1.Name = "label1";
            label1.Size = new Size(164, 37);
            label1.TabIndex = 0;
            label1.Text = "Авторизация";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.MistyRose;
            checkBox1.Font = new Font("Segoe Print", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            checkBox1.Location = new Point(71, 225);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(176, 32);
            checkBox1.TabIndex = 1;
            checkBox1.Text = "Показать пароль";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.SlateGray;
            textBox1.Font = new Font("Segoe Print", 11.25F, FontStyle.Bold);
            textBox1.ForeColor = Color.Purple;
            textBox1.Location = new Point(44, 96);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(213, 38);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.SlateGray;
            textBox2.Font = new Font("Segoe Print", 11.25F, FontStyle.Bold);
            textBox2.ForeColor = Color.Purple;
            textBox2.Location = new Point(44, 167);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(213, 38);
            textBox2.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = Color.SlateGray;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe Print", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.Purple;
            button1.Location = new Point(71, 288);
            button1.Name = "button1";
            button1.Size = new Size(176, 37);
            button1.TabIndex = 4;
            button1.Text = "Войти";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.SlateGray;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe Print", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button2.ForeColor = Color.Purple;
            button2.Location = new Point(71, 341);
            button2.Name = "button2";
            button2.Size = new Size(176, 37);
            button2.TabIndex = 5;
            button2.Text = "Войти как гость";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MistyRose;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(34, 32);
            panel1.Name = "panel1";
            panel1.Size = new Size(307, 411);
            panel1.TabIndex = 6;
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(368, 461);
            Controls.Add(panel1);
            Name = "AuthForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ООО \"Мир мебели\"";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private CheckBox checkBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
        private Panel panel1;
    }
}
