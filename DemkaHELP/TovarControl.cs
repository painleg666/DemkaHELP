using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Resources;
using Npgsql;

namespace DemkaHELP
{
    public partial class TovarControl : UserControl
    {
        public string ArticleTovar { get; set; }
        public string CategoryTovar { get; set; }
        public string NameTovar { get; set; }
        public string OpisanieTovar { get; set; }
        public string ProizvodTovar { get; set; }
        public string PostavTovar { get; set; }
        public int PriceTovar { get; set; }
        public double FinalPriceTovar { get; set; }
        public string EdinicizmTovar { get; set; }
        public int QuantityTovar { get; set; }
        public int ActiveDiscountTovar { get; set; }
        public string Picture1 { get; set; }

        public TovarControl()
        {
            InitializeComponent();
        }

        public void SetLabels()
        {
            categorylabel.Text = "Категория: " + CategoryTovar;
            namelabel.Text = "Наименование: " + NameTovar;
            opisanielabel.Text = "Описание: " + OpisanieTovar;
            proizvodlabel.Text = "Производитель: " + ProizvodTovar;
            postavlabel.Text = "Поставщик: " + PostavTovar;
            pricelabel.Text = "Цена: " + PriceTovar.ToString();
            finalpricelabel.Text = "Итоговая цена: " + FinalPriceTovar.ToString();
            edinicizmlabel.Text = "Единица измерения: " + EdinicizmTovar;
            quantitylabel.Text = "Кол-во на складе: " + QuantityTovar.ToString();
            activediscountlabel.Text = "Действующая скидка: " + ActiveDiscountTovar.ToString();
            tovarpicturebox.ImageLocation = Path.Combine(Application.StartupPath, @"../../../Properties", Picture1);


            tovarpicturebox.ImageLocation = Path.Combine(Application.StartupPath, @"../../../Properties", Picture1);
            if (ActiveDiscountTovar <= 0)
            {
                finalpricelabel.Visible = false;
                label11.Visible = false;
            }
            else
            {
                pricelabel.Font = new Font(Font, FontStyle.Strikeout);
                pricelabel.ForeColor = Color.Red;
                finalpricelabel.Font = new Font(Font, FontStyle.Underline);
            }
            if (ActiveDiscountTovar > 18)
            {
                activediscountlabel.ForeColor = Color.DarkOrange;
                this.BackColor = Color.DarkOrange;
                panel1.BackColor = Color.DarkOrange;
                activediscountlabel.BackColor = Color.Gainsboro;
            }

            if (QuantityTovar <= 0)
            {
                quantitylabel.ForeColor = Color.DarkCyan;
                quantitylabel.Font = new Font(Font, FontStyle.Bold | FontStyle.Underline);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                con.Open();
                string query = @$"SELECT * FROM public.orders_article WHERE tovar_article = '{ArticleTovar}';";
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    int orderCount = Convert.ToInt32(cmd.ExecuteScalar());
                    if (orderCount > 1)
                    {
                        MessageBox.Show("Внимание , невозможножно удалить товар, так как он используется в заказах", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    else
                    {
                        if (MessageBox.Show("Вы дeйствительно хотите удалить заказ?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                        {
                            MessageBox.Show(ArticleTovar, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            string delete = @$"DELETE FROM public.tovars
	                                           WHERE tovar_article = '{ArticleTovar}';";
                            using (NpgsqlCommand cmd1 = new NpgsqlCommand(delete, con))
                            {
                                cmd1.ExecuteNonQuery();
                                {
                                    con.Close();
                                }
                                this.Parent.Controls.Remove(this);
                                return;
                            }
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var addform = new AddRedactTovarForm(true,ArticleTovar);
            addform.DataTovar();
            addform.Show();
        }
    }
}
