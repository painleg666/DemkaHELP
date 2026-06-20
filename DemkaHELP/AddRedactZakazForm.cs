using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemkaHELP
{
    public partial class AddRedactZakazForm : Form
    {
        public bool Result {  get; set; }
        public AddRedactZakazForm()
        {
            InitializeComponent();
            LoadData();
        }
        public void Insert()
        {
            try{using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
                {
                    con.Open();
                    string insert = @"INSERT INTO public.orders(
	                                order_date, order_delivery_date, pvz_adress, kod_poluch, order_status, username)
	                                VALUES (@order_date, 
	                                @order_delivery_date,
	                                (SELECT id FROM public.pvz_adress WHERE pvz_adress = @pvz_adress),
	                                @kod_poluch, 
	                                (SELECT id FROM public.orders_status WHERE orders_status = @order_status),
	                                (SELECT id FROM public.users WHERE user_name = @user_name));";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(insert, con))
                    {
                        // cmd.Parameters.AddWithValue("@order_date", Convert.ToDateTime("").dateTimePicker1.Text);
                        cmd.Parameters.AddWithValue("@order_delivery_date", dateTimePicker2.Text);
                        cmd.Parameters.AddWithValue("@pvz_adress", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@kod_poluch", maskedTextBox1.Text);
                        cmd.Parameters.AddWithValue("@order_status", comboBox2.Text);
                        cmd.Parameters.AddWithValue("@user_name", comboBox3.Text);
                        cmd.ExecuteNonQuery();
                        Result = true;
                    }
                }
            }
            catch(Exception ex)
            {
                Result = false;
                MessageBox.Show("Ошибка, проверьте заполненные поля, заполните пустые поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
       
        public void LoadData()
        {
            using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query = @"SELECT pvz_adress
	                            FROM public.pvz_adress;
                                SELECT orders_status 
                                FROM public.orders_status;
                                SELECT user_name 
                                FROM public.users;";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboBox1.Items.Add(reader.GetString(0));
                        }
                        if (reader.NextResult()) // повторить
                        {
                            while (reader.Read())
                            {
                                comboBox2.Items.Add(reader.GetString(0));
                            }
                            if (reader.NextResult())
                            {
                                while (reader.Read())
                                {
                                    comboBox3.Items.Add(reader.GetString(0));
                                }
                            }
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Insert();
            if(Result == true)
            {MessageBox.Show("Успешно", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MainForm mainForm = (MainForm)Application.OpenForms["MainForm"];
                mainForm.LoadZakaz("");
            }
            else
            {
                return;
            }
        }
    }
}
