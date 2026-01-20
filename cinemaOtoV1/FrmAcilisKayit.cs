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
    public partial class FrmAcilisKayit : Form
    {
        public FrmAcilisKayit()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if(txtKulaniciAdi.Text == "" || txtSifre.Text == "" || txtAdSoyad.Text == "")
            {
                MessageBox.Show("Lütfen Tüm Alanları Doldurunuz!");
            }
            else
            {
                string sorgu = "insert into Tbl_Kullanicilar (KADI,KSIFRE,ADSOYAD) values (@kadi,@ksifre,@adsoyad)";
                baglanti.Open();
                SqlCommand ekle = new SqlCommand(sorgu, baglanti);
                ekle.Parameters.AddWithValue("@kadi", txtKulaniciAdi.Text);
                ekle.Parameters.AddWithValue("@ksifre", txtSifre.Text);
                ekle.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
                ekle.ExecuteNonQuery();
                MessageBox.Show("Kayıt Başarılı! Giriş Yapabilirsiniz");
                baglanti.Close();
                this.Close();
            }
        }
    }
}
