using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemkaHELP
{
    public partial class MainForm : Form
    {
        public string UserRole { get; set; }
        public string UserName { get; set; }
        public string Filter { get; set; }
        public string Postav { get; set; }
        public string FilterZ { get; set; }
        public string Search { get; set; }
        public int skidka = 0;
        public int skidka1 = 100;
        public MainForm(string userrolename, string usernamee)
        {
            InitializeComponent();
            comboBox1.Text = "Все поставщики";
            LoadTovar("", "", "");
            LoadData("");
            Bitmap bmp = Properties.Resources.иконка_мебель_1_вариант;
            IntPtr hIcon = bmp.GetHicon();
            this.Icon = Icon.FromHandle(hIcon);
            UserName = usernamee;
            UserRole = userrolename;
            label1.Text = userrolename;
            label2.Text = usernamee;
            Filter = "";
            Search = "";
            FilterZ = "";


            radioButton1.Checked = true;
        }

        public void LoadTovar(string orderby, string search, string postav)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query = $@"SELECT tovar_article, tovar_name, edinic_izm, tovar_price, tovars_postav_name.tovar_postav_name, tovars_proizvod_name.tovar_proizvod_name, 
                                    tovars_category_name.tovar_category_name, tovar_active_discount, tovar_quantity, tovar_opisanie, tovar_picture,
                                    ROUND (tovar_price * (100 - tovar_active_discount) / 100, 2) AS tovar_final_price
                                    FROM public.tovars
                                    JOIN public.tovars_postav_name ON tovars_postav_name.id = tovars.tovar_postav
                                    JOIN public.tovars_proizvod_name ON tovars_proizvod_name.id = tovars.tovar_proizvod
                                    JOIN public.tovars_category_name ON tovars_category_name.id = tovars.tovar_category                             
                                    WHERE 1 = 1";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    try
                    // 🔎 Поиск
                    {if (!string.IsNullOrWhiteSpace(search))
                        {
                            query += @" AND (
                            tovars.tovar_name ILIKE @search OR
                            tovars_postav_name.tovar_postav_name ILIKE @search OR
                            tovars_proizvod_name.tovar_proizvod_name ILIKE @search OR
                            tovars_category_name.tovar_category_name ILIKE @search OR
                            tovar_opisanie ILIKE @search
                         )";

                            cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                        }
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    if (!string.IsNullOrWhiteSpace(postav))
                    {
                        query += @" AND (        
                            tovars_postav_name.tovar_postav_name ILIKE @postav)";

                        cmd.Parameters.AddWithValue("@postav", postav);
                    }
                    query += @" AND tovars.tovar_active_discount BETWEEN @skidka AND @skidka1";
                    cmd.Parameters.AddWithValue("@skidka", skidka);
                    cmd.Parameters.AddWithValue("@skidka1", skidka1);
                    if (orderby == "PRICE_ASC")
                        query += " ORDER BY tovar_final_price ASC";

                    else if (orderby == "PRICE_DESC")
                        query += " ORDER BY tovar_final_price DESC";

                    else if (orderby == "QUANTITY_ASC")
                        query += " ORDER BY tovar.tovar_quantity ASC";

                    else if (orderby == "QUANTITY_DESC")
                        query += " ORDER BY tovars.tovar_quantity DESC";

                    else if (orderby == "DISCOUNT_ASC")
                        query += " ORDER BY tovars.tovar_active_discount ASC";

                    else if (orderby == "DISCOUNT_DESC")
                        query += " ORDER BY tovars.tovar_active_discount DESC";


                    cmd.CommandText = query;

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        flowLayoutPanel1.Controls.Clear();
                        while (reader.Read())
                        {
                            TovarControl tovarControl = new TovarControl();
                            tovarControl.ArticleTovar = reader.GetString(0);
                            tovarControl.NameTovar = reader.GetString(1);
                            tovarControl.EdinicizmTovar = reader.GetString(2);
                            tovarControl.PriceTovar = reader.GetInt32(3);
                            tovarControl.PostavTovar = reader.GetString(4);
                            tovarControl.ProizvodTovar = reader.GetString(5);
                            tovarControl.CategoryTovar = reader.GetString(6);
                            tovarControl.ActiveDiscountTovar = reader.GetInt32(7);
                            tovarControl.QuantityTovar = reader.GetInt32(8);
                            tovarControl.OpisanieTovar = reader.GetString(9);
                            tovarControl.Picture1 = reader.IsDBNull(10) ? "picture.png" : reader.GetString(10);
                            tovarControl.FinalPriceTovar = reader.GetDouble(11);
                            tovarControl.SetLabels();
                            flowLayoutPanel1.Controls.Add(tovarControl);
                        }
                    }
                }
            }
        }

        public void LoadZakaz(string orderby1)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query1 = @"SELECT order_number, order_date, order_delivery_date, pvz_adress.pvz_adress, kod_poluch, orders_status.orders_status, users.user_name
                                        FROM public.orders
                                        JOIN public.orders_status ON orders_status.id = orders.order_status
                                        JOIN public.users ON users.id = orders.username
                                        JOIN pvz_adress ON pvz_adress.id = orders.pvz_adress";


                using (NpgsqlCommand cmd = new NpgsqlCommand(query1, con))
                {
                    if (orderby1 == "ASC" || orderby1 == "DESC")
                    {
                        query1 += $" ORDER BY orders.order_number {orderby1}";
                    }
                    else
                    {
                        query1 += $" ORDER BY orders.order_number ASC";
                    }

                    cmd.CommandText = query1;
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        flowLayoutPanel1.Controls.Clear();
                        while (reader.Read())
                        {
                            ZakazControl zakazControl = new ZakazControl();
                            zakazControl.ArticleZakaz = reader.GetInt32(0);
                            zakazControl.DateZakaz = reader.GetDateTime(1);
                            zakazControl.DeliveryDateZakaz = reader.GetDateTime(2);
                            zakazControl.AdressPVZZakaz = reader.GetString(3);
                            zakazControl.StatusZakaz = reader.GetString(5);
                            zakazControl.SetLabels();
                            flowLayoutPanel1.Controls.Add(zakazControl);
                        }
                    }
                }
            }
        }

        public void LoadData(string postav)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query = @"SELECT tovar_postav_name
	                            FROM public.tovars_postav_name;";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    postav = comboBox1.Text;
                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboBox1.Items.Add(reader.GetString(0));
                        }
                    }
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            AuthForm authForm = new AuthForm();
            authForm.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "Все поставщики";
            textBox1.Text = "";
            radioButton2.Checked = true;
            LoadTovar("", "", "");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                Filter = "PRICE_DESC";
                LoadTovar(Filter, Search, Postav);
            }

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                Filter = "PRICE_ASC"; 
                LoadTovar(Filter, Search, Postav);
            }
        }

        private void textBox1_KeyUp(object sender, KeyEventArgs e)
        {
            Search = textBox1.Text;
            LoadTovar(Filter, Search, Postav);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            textBox1.Text = "";
            radioButton3.Checked = true;
            LoadZakaz("");
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton4.Checked)
            {
                FilterZ = "ASC";
                LoadZakaz(FilterZ);
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked)
            {
                FilterZ = "DESC";
                LoadZakaz(FilterZ);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Postav = comboBox1.Text;
            if (comboBox1.Text == "Все поставщики")
            {
                Postav = "";
            }
            else
            {
                LoadTovar(Filter, Search, Postav);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {        
            AddRedactTovarForm addRedactTovarForm = new AddRedactTovarForm();
            addRedactTovarForm.ShowDialog();         
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddRedactZakazForm addRedactZakazForm = new AddRedactZakazForm();
            addRedactZakazForm.ShowDialog();
            this.Close();
        }


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                skidka = 0;
                skidka1 = 100;
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                skidka = 1;
                skidka1 = 10;
            }
            else if (comboBox2.SelectedIndex == 2)
            {
                skidka = 11;
                skidka1 = 20;
            }
            LoadTovar(Filter, Search, Postav);
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton6.Checked == true)
            {
                FilterZ = "QUANTITY_ASC"; 
                LoadTovar(FilterZ, Search, Postav);
            }
            else
            {
                FilterZ = "QUANTITY_DESC";
                LoadTovar(FilterZ, Search, Postav);
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton5.Checked == true)
            {
                FilterZ = "PRICE_ASC";
                LoadTovar(FilterZ, Search, Postav);
            }
            else
            {
                FilterZ = "PRICE_DESC";
                LoadTovar(FilterZ, Search, Postav);
            }
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton7.Checked == true)
            {
                FilterZ = "DISCOUNT_ASC";
                LoadTovar(FilterZ, Search, Postav);
            }
            else
            {
                FilterZ = "DISCOUNT_DESC";
                LoadTovar(FilterZ, Search, Postav);
            }
        }
    }
}
    

