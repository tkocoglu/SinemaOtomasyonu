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
    public partial class FrmOyuncuHakkında : Form
    {
        public FrmOyuncuHakkında()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");

        public string idNo = "";

        private void FrmOyuncuHakkında_Load(object sender, EventArgs e)
        {
            string sorgu1 = "Select * From Tbl_Oyuncular Where ID=@p1";
            baglanti.Open();
            SqlCommand komut1 = new SqlCommand(sorgu1, baglanti);
            komut1.Parameters.AddWithValue("@p1", idNo);
            SqlDataReader oku1 = komut1.ExecuteReader();
            if (oku1.Read())
            {
                pbResim.ImageLocation = oku1["RESIM"].ToString();
                lblAdSoyad.Text = oku1["ADSOYAD"].ToString();
                lblYas.Text = oku1["YAS"].ToString();
                lblBiyografi.Text = oku1["BIYOGRAFI"].ToString();

            }
            baglanti.Close();

            fOynananFilmlerPnl.Controls.Clear();
            string sorgu2 = "select * from Tbl_Filmler f inner join Tbl_Oyuncu_Film_Eslesme ofe on f.ID = ofe.FILM_ID where ofe.OYUNCU_ID=@p1";
            baglanti.Open();
            SqlCommand komut2 = new SqlCommand(sorgu2, baglanti);
            komut2.Parameters.AddWithValue("@p1", idNo);
            SqlDataReader oku2 = komut2.ExecuteReader();
            while (oku2.Read())
            {
                FilmListesi arac = new FilmListesi();
                arac.lblFilmAdi.Text = oku2["ADI"].ToString();
                arac.pbResim.ImageLocation = oku2["AFIS"].ToString();
                arac.lblIdNo.Text = oku2["ID"].ToString();
                fOynananFilmlerPnl.Controls.Add(arac);
            }
            baglanti.Close(); 
        }
    }
}
