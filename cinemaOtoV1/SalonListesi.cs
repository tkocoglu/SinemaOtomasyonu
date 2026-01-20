using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cinemaOtoV1
{
    public partial class SalonListesi : UserControl
    {
        public SalonListesi()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");
        private void cikis(object sender, EventArgs e)
        {
            this.BackColor = Color.WhiteSmoke;
        }

        private void giris(object sender, MouseEventArgs e)
        {
            this.BackColor = Color.FromArgb(220, 235, 240);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sil = new SqlCommand("DELETE FROM Tbl_Salonlar WHERE ID=@P1", baglanti);
            sil.Parameters.AddWithValue("@P1", lblId.Text);
            sil.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show(lblSalonAdi.Text + " " + "adlı salon SİLİNDİ.");
            this.Hide();
        }
    }
}
