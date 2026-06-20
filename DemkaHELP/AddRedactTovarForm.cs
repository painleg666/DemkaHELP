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
    public partial class AddRedactTovarForm : Form
    {
        public bool IsRedact { get; set; }
        public bool Result { get; set; }
        public string IdArticle { get; set; }
        public string FilterImage { get; set; }
        public AddRedactTovarForm(bool isRedact,string idArticle)
        {
            InitializeComponent();
            this.IsRedact = isRedact;
            isRedact = true;
            label11.Text = "Редактирование товара";
            button1.Text = "Редактировать";
            LoadData();
            IdArticle = idArticle;
        }
        public AddRedactTovarForm()
        {
            InitializeComponent();
            LoadData();
        }
        public void Insert()
        {
            {
                using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
                    try
                    {
                        con.Open();
                        string query = @"INSERT INTO public.tovars(
	                            tovar_article, tovar_name, edinic_izm, tovar_price, tovar_postav, 
	                            tovar_proizvod, tovar_category, tovar_active_discount, tovar_quantity, tovar_opisanie, tovar_picture)
	                            VALUES (@id_article, 
	                            @tovar_name, 
	                            @edinic_izm, 
	                            @tovar_price, 
	                            (SELECT id FROM public.tovars_postav_name WHERE tovar_postav_name = @postav_name), 
	                            (SELECT id FROM public.tovars_proizvod_name WHERE tovar_proizvod_name = @proizvod_name), 
	                            (SELECT id FROM public.tovars_category_name WHERE tovar_category_name = @category_name), 
	                            @discount, 
	                            @quantity, 
	                            @opisanie, 
	                            @picture);";
                        using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id_article", maskedTextBoxArticle.Text);
                            cmd.Parameters.AddWithValue("@tovar_name", comboBoxName.Text);
                            cmd.Parameters.AddWithValue("@edinic_izm", textBoxEdinicEzm.Text);
                            cmd.Parameters.AddWithValue("@tovar_price", Convert.ToDouble(maskedTextBoxPrice.Text));
                            cmd.Parameters.AddWithValue("@postav_name", comboBoxPostav.Text);
                            cmd.Parameters.AddWithValue("@proizvod_name", comboBoxProizvod.Text);
                            cmd.Parameters.AddWithValue("@category_name", comboBoxCategory.Text);
                            cmd.Parameters.AddWithValue("@discount", Convert.ToInt32(maskedTextBoxDiscount.Text));
                            cmd.Parameters.AddWithValue("@quantity", numericUpDownQuantity.Value);
                            cmd.Parameters.AddWithValue("@opisanie", textBoxOpisanie.Text);
                            if (button2.Text == "Загрузить фото")
                            {
                                cmd.Parameters.AddWithValue("@picture", DBNull.Value);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@picture", button2.Text);
                            }
                            Result = true;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        Result = false;

                        MessageBox.Show("Ошибка! Заполните все пустые поля или проверьте заполненные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
            }
        }

        public void DataTovar()
        {
            using(NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query = @$"SELECT tovar_article, tovar_name, edinic_izm, tovar_price, tovars_postav_name.tovar_postav_name, tovars_proizvod_name.tovar_proizvod_name, 
                                    tovars_category_name.tovar_category_name, tovar_active_discount, tovar_quantity, tovar_opisanie, tovar_picture
                                    FROM public.tovars
                                    JOIN public.tovars_postav_name ON tovars_postav_name.id = tovars.tovar_postav
                                    JOIN public.tovars_proizvod_name ON tovars_proizvod_name.id = tovars.tovar_proizvod
                                    JOIN public.tovars_category_name ON tovars_category_name.id = tovars.tovar_category                             
                                    WHERE tovar_article = '{IdArticle}'";
                using(NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    using(NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            maskedTextBoxArticle.Text = reader.GetString(0);
                            comboBoxName.Text = reader.GetString(1);
                            textBoxEdinicEzm.Text = reader.GetString(2);
                            maskedTextBoxPrice.Text = reader.GetInt32(3).ToString();
                            comboBoxPostav.Text = reader.GetString(4);
                            comboBoxProizvod.Text = reader.GetString(5);
                            comboBoxCategory.Text = reader.GetString(6);
                            maskedTextBoxDiscount.Text = reader.GetInt32(7).ToString();
                            numericUpDownQuantity.Value = reader.GetInt32(8);
                            textBoxOpisanie.Text = reader.GetString(9);                   
                            pictureBox1.ImageLocation = reader.IsDBNull(10) ? null : Path.Combine(Application.StartupPath, @"../../../Properties") + '\\' + reader.GetString(10);
                            button2.Text = reader.IsDBNull(10) ? "Загрузить фото" : reader.GetString(10);
                        }
                    }
                }
            }
        }

        public void UpdateTovar()
        {
            try{using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
                {
                    con.Open();
                    string query = @$"UPDATE public.tovars
	                                SET
                                tovar_article= @id_article, 
                                tovar_name= @tovar_name,
                                edinic_izm= @edinic_izm,
                                tovar_price=@tovar_price, 
                                tovar_postav= (SELECT id FROM public.tovars_postav_name WHERE tovar_postav_name = @postav_name),
                                tovar_proizvod=(SELECT id FROM public.tovars_proizvod_name WHERE tovar_proizvod_name = @proizvod_name),
                                tovar_category=(SELECT id FROM public.tovars_category_name WHERE tovar_category_name = @category_name), 
                                tovar_active_discount=@discount, 
                                tovar_quantity=@quantity,
                                tovar_opisanie=@opisanie, 
                                tovar_picture=@picture
	                        WHERE tovar_article = '{IdArticle}';";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id_article", maskedTextBoxArticle.Text);
                        cmd.Parameters.AddWithValue("@tovar_name", comboBoxName.Text);
                        cmd.Parameters.AddWithValue("@edinic_izm", textBoxEdinicEzm.Text);
                        cmd.Parameters.AddWithValue("@tovar_price", Convert.ToDouble(maskedTextBoxPrice.Text));
                        cmd.Parameters.AddWithValue("@postav_name", comboBoxPostav.Text);
                        cmd.Parameters.AddWithValue("@proizvod_name", comboBoxProizvod.Text);
                        cmd.Parameters.AddWithValue("@category_name", comboBoxCategory.Text);
                        cmd.Parameters.AddWithValue("@discount", Convert.ToInt32(maskedTextBoxDiscount.Text));
                        cmd.Parameters.AddWithValue("@quantity", numericUpDownQuantity.Value);
                        cmd.Parameters.AddWithValue("@opisanie", textBoxOpisanie.Text);
                        if (button2.Text == "Загрузить фото")
                        {
                            cmd.Parameters.AddWithValue("@picture", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@picture", button2.Text);
                        }
                        Result = true;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch(Exception ex)
            {
                Result = false;
                MessageBox.Show("Ошибка! Заполните все пустые поля или проверьте заполненные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadData()
        {
            using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query = @"SELECT tovar_name FROM tovars;
                                 SELECT tovar_postav_name
	                           FROM public.tovars_postav_name;
                                SELECT tovar_proizvod_name
	                                FROM public.tovars_proizvod_name;
                                SELECT tovar_category_name
	                                FROM public.tovars_category_name;";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {

                    using (NpgsqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboBoxName.Items.Add(reader.GetString(0));
                        }
                        if (reader.NextResult()) // повторить
                        {
                            while (reader.Read())
                            {
                                comboBoxPostav.Items.Add(reader.GetString(0));
                            }
                            if (reader.NextResult())
                            {
                                while (reader.Read())
                                {
                                    comboBoxProizvod.Items.Add(reader.GetString(0));
                                }
                                if (reader.NextResult())
                                {
                                    while (reader.Read())
                                    {
                                        comboBoxCategory.Items.Add(reader.GetString(0));
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (IsRedact == true)
            {
                UpdateTovar();
                if (Result == true)
                {
                    
                    MessageBox.Show("Товар обновлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MainForm main = (MainForm)Application.OpenForms["MainForm"];// повторить
                    main.LoadTovar("", "", "");
                    this.Close();
                }
                else
                {
                    return;
                }
            }
            else
            {
                Insert();
                if (Result == true)
                {
                    
                    MessageBox.Show("Успешно", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MainForm main = (MainForm)Application.OpenForms["MainForm"];// повторить
                    main.LoadTovar("", "", "");
                    this.Close();
                }
                else
                {
                    return;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog() { Filter = "ImagesFile |*.jpg;*.png" };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                var image = Path.Combine(Path.Combine(Application.StartupPath, @"../../../Properties"), dialog.SafeFileName);
                File.Copy(dialog.FileName, image, true);
                pictureBox1.Image = Image.FromFile(image);
                button2.Text = dialog.SafeFileName;
            }
        }
    }
}
