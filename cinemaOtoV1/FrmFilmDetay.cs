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
    public partial class FrmFilmDetay : Form
    {

        public FrmFilmDetay()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");

        public string idNo = "";
        private void FrmFilmDetay_Load(object sender, EventArgs e)
        {
            string sorgu = "Select * From Tbl_Filmler Where ID=@p1";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@p1", idNo);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read())
            {
                pbResim.ImageLocation = oku["AFIS"].ToString();
                lblAd.Text = oku["ADI"].ToString();
                lblTur.Text = oku["TURU"].ToString();
                lblYonetmen.Text = oku["YONETMEN"].ToString();
                lblOyuncu.Text = oku["OYUNCU"].ToString();
                lblDetay.Text = oku["DETAY"].ToString();
                lblPuan.Text = oku["PUAN"].ToString();
                lblVTarih.Text = oku["VTARIHI"].ToString();
                lblDurum.Text = oku["DURUM"].ToString();
                lblOzellik.Text = oku["OZELIKLER"].ToString();
                lblBicim.Text = oku["BICIM"].ToString();
            }
            baglanti.Close();
        }
    }
}
