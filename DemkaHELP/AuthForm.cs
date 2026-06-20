using Npgsql;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DemkaHELP
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            Bitmap bmp = Properties.Resources.иконка_мебель_1_вариант;
            IntPtr hIcon = bmp.GetHicon();
            this.Icon = Icon.FromHandle(hIcon);
        }

        public void Auth()
        {
            using(NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query = @"SELECT users.id, users_role.users_role, user_name, user_login, user_password
	                            FROM public.users
                                JOIN public.users_role ON users_role.id = users.user_role_name                              
                                WHERE user_login = @login AND user_password= @password;";
                using(NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@login", textBox1.Text);
                    cmd.Parameters.AddWithValue("@password",textBox2.Text);
                    using(NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        

                        if (reader.Read())
                        {
                            string rolename = reader.GetString(1);
                            string username = reader.GetString(2);
                            MessageBox.Show("Успешно!", "Авторизация успешна.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            MainForm mainForm = new MainForm(rolename,username);
                            mainForm.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ошибка!", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Auth();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm mainForm = new MainForm("Гость","");
            mainForm.ShowDialog();
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar= false;
            }
        }
    }
}
