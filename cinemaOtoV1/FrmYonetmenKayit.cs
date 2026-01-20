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
    public partial class FrmYonetmenKayit : Form
    {
        public FrmYonetmenKayit()
        {
            InitializeComponent();
        }
        //connectinstring
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public string resimYolu = "";
        private void btnResimYukle_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "RESİM SEÇME EKRANI";
            ofd.Filter = "PNG|*.png|JPG-JPEG|*.jpg;*.jpeg|GIF|*.gif|BMP|*.bmp|TÜM DOSYALAR|*.*";
            ofd.FilterIndex = 2;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // resim alma işlemini burada yapacağız.
                pbResim.Image = new Bitmap(ofd.FileName);
                resimYolu = ofd.FileName.ToString();
            }
        }

        private void rbErkek_CheckedChanged(object sender, EventArgs e)
        {
            cinsiyet = "E";
        }

        private void rbKadın_CheckedChanged(object sender, EventArgs e)
        {
            cinsiyet = "K";
        }
        public string cinsiyet = "E";

        private void btnKayit_Click(object sender, EventArgs e)
        {
            yasHesaplama();
            if (txtAd.Text != "" && txtSoyad.Text != "" && resimYolu != "" && txtBiografi.Text != "")
            {
                string adSoyad = txtAd.Text.ToString().ToUpper() + " " + txtSoyad.Text.ToString().ToUpper();
                baglanti.Open();
                SqlCommand kayit = new SqlCommand("insert into Tbl_Yonetmenler (ADSOYAD, CINSIYET,YAS,BIYOGRAFI,RESIM) VALUES (@P1,@P2,@P3,@P4,@P5) ", baglanti);
                kayit.Parameters.AddWithValue("@P1", adSoyad);
                kayit.Parameters.AddWithValue("@P2", cinsiyet);
                kayit.Parameters.AddWithValue("@P3", bYas);
                kayit.Parameters.AddWithValue("@P4", txtBiografi.Text.ToString().ToUpper());
                kayit.Parameters.AddWithValue("@P5", resimYolu);
                kayit.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Yönetmen Kaydı Başarıyla Gerçekleşti!", "Kayıt Başarılı");
                aracTemizle();
            }
            else
            {
                MessageBox.Show("Lütfen Tüm Alanları Doldurunuz!", "Eksik Bilgi");
            }

        }

        void aracTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtBiografi.Clear();
            pbResim.Image = null;
            pbResim.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\noFotoLogo.png";
            nAy.Value = 1;
            nGun.Value = 1;
            nYil.Value = 2025;
            lblKarakter.Text = "300";
            rbErkek.Checked = true;
            rbKadın.Checked = false;
            cinsiyet = "e";
            bYas = "00";
            txtAd.Focus();
        }

        public string bYas = "00";
        void yasHesaplama()
        {
            string doğum = nGun.Value.ToString() + "-" + nAy.Value.ToString() + "-" + nYil.Value.ToString();

            DateTime doğumTarihi = Convert.ToDateTime(doğum);
            DateTime bugun = DateTime.Today;
            int yas = bugun.Year - doğumTarihi.Year;
            

            //if (yas < 0)
            //{
            //    MessageBox.Show("Yasınız negatif olamaz!");
            //}
            //else if (yas < 18)
            //{ 
            //    MessageBox.Show("Yasınız 18 den küçük!");
            //}
            //else
            //{
            //    MessageBox.Show(yas.ToString());
            //}

            bYas = yas.ToString();
        }

        private void txtBiografi_TextChanged(object sender, EventArgs e)
        {
            int karakterSayisi = txtBiografi.Text.Length;
            int geri = 300 - karakterSayisi;
            lblKarakter.Text = geri.ToString();

            if (geri > 20)
            {
                lblKarakter.ForeColor = Color.Green;
            }
            if ( geri <= 20)
            {
                lblKarakter.ForeColor = Color.Orange;
            }
             if (geri <= 10)
            {
                lblKarakter.ForeColor = Color.Red;
            }
        }

    }
}
