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
    public partial class YonetmenListesi : UserControl
    {
        public YonetmenListesi()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");
        private void YonetmenListesi_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            string sorgu = "SELECT * FROM Tbl_Yonetmenler WHERE ID=@P1";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@P1", lblId.Text);
            SqlDataReader oku = komut.ExecuteReader();
            if (oku.Read())
            {
                lblCinsiyet.Text = oku["CINSIYET"].ToString();
            }
            baglanti.Close();
            if (lblCinsiyet.Text == "E")
            {
                lblCinsiyet.ForeColor = Color.LightBlue;
            }
            else
            {
                lblCinsiyet.ForeColor = Color.Pink;
            }
        }

        

        private void btnSil_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sil = new SqlCommand("DELETE FROM Tbl_Yonetmenler WHERE ID=@P1", baglanti);
            sil.Parameters.AddWithValue("@P1", lblId.Text);
            sil.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show(lblAdSoyad.Text + " " + "kişisine ait kayıt Silindi.");
            this.Hide();
        }

        private void btnBiyografi_Click(object sender, EventArgs e)
        {
            //baglanti.Open();
            //string sorgu = "SELECT * FROM Tbl_Yonetmenler WHERE ID=@P1";
            //SqlCommand komut = new SqlCommand(sorgu, baglanti);
            //komut.Parameters.AddWithValue("@P1", lblId.Text);
            //SqlDataReader oku = komut.ExecuteReader();
            //if (oku.Read())
            //{
            //    MessageBox.Show("BİYOGRAFİ: " + oku["BIYOGRAFI"].ToString(), oku["ADSOYAD"].ToString());
            //}
            //baglanti.Close();
            FrmYonetmenHakkında frm = new FrmYonetmenHakkında();
            frm.idNo = lblId.Text;
            frm.ShowDialog();
        }
    }
}
