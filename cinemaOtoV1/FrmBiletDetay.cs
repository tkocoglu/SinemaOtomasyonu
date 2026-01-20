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
    public partial class FrmBiletDetay : Form
    {
        public FrmBiletDetay()
        {
            InitializeComponent();
        }

        public string biletNo = "";
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");

        private void FrmBiletDetay_Load(object sender, EventArgs e)
        {
            lblBiletNo.Text = biletNo;
            lblBiletNo2.Text = biletNo;
            barkodNoOlustur();
            bilgiGetir();
        }

        void bilgiGetir()
        {
            string sorgu = "select * from Tbl_Bilet where BKOD=@biletNo";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@biletNo", biletNo);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read())
            {
                lblAdSoyad.Text = oku["ADSOYAD"].ToString();
                lblFilmAdi.Text = oku["FILMADI"].ToString();
                lblFilmAdi2.Text = oku["FILMADI"].ToString();
                lblSalon.Text = oku["SALON"].ToString();
                lblSalon2.Text = oku["SALON"].ToString();
                lblTarih1.Text = oku["TARIH"].ToString() + " " + oku["SAAT"].ToString();
                lblTarih2.Text = oku["TARIH"].ToString() + " " + oku["SAAT"].ToString();
                lblBiletTuru.Text = oku["TUR"].ToString();
                lblKoltuk.Text = oku["KOLTUKNO"].ToString();
                lblKoltuk2.Text = oku["KOLTUKNO"].ToString();
                lblTelNo.Text = oku["TELNO"].ToString();
                lblIslemSaati.Text = oku["ISLEMSAATI"].ToString();
            }
            baglanti.Close();
        }

        void barkodNoOlustur()
        {
            Random rastgele = new Random();
            string karakterler = "12345678998765432112345678900987654321";
            string kod = "";

            for (int i = 0; i < 10; i++)
            {
                kod += karakterler[rastgele.Next(karakterler.Length)];
            }
            lblBarkod1.Text = kod.ToString();
            lblBarkod2.Text = kod.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
