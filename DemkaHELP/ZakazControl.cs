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
    public partial class ZakazControl : UserControl
    {
        public int ArticleZakaz { get; set; }
        public string StatusZakaz { get; set; }
        public string AdressPVZZakaz { get; set; }
        public DateTime DateZakaz { get; set; }
        public DateTime DeliveryDateZakaz { get; set; }
        public ZakazControl()
        {
            InitializeComponent();
        }
        public void SetLabels()
        {
            ArticleZakazLabel.Text = "Артикул заказа: " + ArticleZakaz.ToString();
            StatusZakazLabel.Text = "Статус заказа: " + StatusZakaz;
            AdressPvzZakazLabel.Text = "Адрес пункта выдачи: " + AdressPVZZakaz;
            DataZakazLabel.Text = "Дата заказа: " + DateZakaz.ToString("mm.dd.yyyy");
            DateDeliveryLabel.Text = "Дата доставки: " + DeliveryDateZakaz.ToString("mm.dd.yyyy");
        }

        private void button1_Click(object sender, EventArgs e)
        {

            using(NpgsqlConnection con = new NpgsqlConnection(Properties.Resources.conDB))
            {
                DialogResult dialogResult = MessageBox.Show("Вы дeйствительно хотите удалить заказ?", "Внимание", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if ( dialogResult == DialogResult.OK)
                {
                    
                    con.Open();
                    string query = @$"DELETE FROM public.orders
	                            WHERE order_number = {ArticleZakaz};";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Удаление успешно!", "Успешно", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                        var main = (MainForm)Application.OpenForms["MainForm"];
                        main.LoadZakaz("");
                    }
                }
                else
                {
                    return;
                }
            }
        }
    }
}
