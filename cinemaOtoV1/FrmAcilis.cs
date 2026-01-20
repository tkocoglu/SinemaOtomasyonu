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
    public partial class FrmAcilis : Form
    {
        public FrmAcilis()
        {
            InitializeComponent();
        }
        //connectionstring dediğimiz veritabanımızı yolunu projemize eklememiz gerekiyor. Ve verritebenımızın yolunu programımıza söylememiz gerekiyor.
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            SqlCommand sorgula = new SqlCommand("select * from Tbl_Kullanicilar where KADI=@username and KSIFRE=@password", baglanti);


            sorgula.Parameters.AddWithValue("@username", txtKulaniciAdi.Text);
            sorgula.Parameters.AddWithValue("@password", txtSifre.Text);
            SqlDataReader oku = sorgula.ExecuteReader();
            if (oku.Read())//eğer kullanıcı adı ve şifre doğruysa okuma işlemi başarılı ise yani girilen bilgiler veeri tabanında mevcut ise
            {
                FrmAnaForm frm = new FrmAnaForm();
                frm.kisiAdiSoyadi = oku["ADSOYAD"].ToString(); //FrmAnaFormdaki kişiAdıSoyadı değişkenine veritabanından gelen adı soyadı atıyoruz.
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı Adı veya Şifre Hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            baglanti.Close();

            txtKulaniciAdi.Text = "";
            txtSifre.Text = "";
            txtKulaniciAdi.Focus();

        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            FrmAcilisKayit frm = new FrmAcilisKayit();
            frm.ShowDialog();
            
        }
    }
}
