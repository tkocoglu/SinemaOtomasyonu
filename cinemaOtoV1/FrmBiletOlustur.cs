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
    public partial class FrmBiletOlustur : Form
    {
        public FrmBiletOlustur()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");
        private void FrmBiletOlustur_Load(object sender, EventArgs e)
        {
            filmAdiGetir();
            biletNoOlustur();
        }

        void biletNoOlustur()
        {
            Random rastgele = new Random();
            string karakterler = "12345678998765432112345678900987654321";
            string kod = "";

            for (int i = 0; i < 10; i++)
            {
                kod += karakterler[rastgele.Next(karakterler.Length)];
            }
            txtBiletNo.Text = kod.ToString();
        }
        void filmAdiGetir()
        {
            string sorgu = "select * from Tbl_Filmler ORDER BY ADI ASC";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                string gelenTarih = oku["VTARIHI"].ToString();

                DateTime fTarih = Convert.ToDateTime(gelenTarih);
                DateTime bugun = DateTime.Today;

                TimeSpan timeSpan = fTarih - bugun;
                if (timeSpan.TotalDays >= 0)
                {
                    cbFilmAdi.Items.Add(oku["ADI"].ToString());
                }
            }
            baglanti.Close();
        }



        private void cbFilmAdi_SelectedIndexChanged(object sender, EventArgs e)
        {
            filmTarihi();
        }

        void filmTarihi()
        {
            cbTarih.Items.Clear();
            baglanti.Open();
            string sorgu = "select DISTINCT TARIH from Tbl_Kontrol where FILMADI=@filmadi";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                cbTarih.Items.Add(oku["TARIH"].ToString());

            }
            baglanti.Close();
        }
        private void cbTarih_SelectedIndexChanged(object sender, EventArgs e)
        {
            filmSaati();
        }
        void filmSaati()
        {
            string saatler = "";
            pnlSeans.Controls.Clear();
            baglanti.Open();
            string sorgu = "select DISTINCT SAAT from Tbl_Kontrol where FILMADI=@filmadi and TARIH=@tarih";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            komut.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                saatler = oku["SAAT"].ToString();
                RadioButton rnd = new RadioButton();
                rnd.Text = saatler;
                rnd.Width = 68;
                rnd.ForeColor = Color.Red;
                rnd.FlatStyle = FlatStyle.Flat;
                rnd.Font = new System.Drawing.Font("Segoe UI Semibold", 12);
                rnd.CheckedChanged += new EventHandler(SeansSaatler);
                pnlSeans.Controls.Add(rnd);

            }
            baglanti.Close();
        }

        void SeansSaatler(object sender, EventArgs e)
        {
            foreach (RadioButton item in pnlSeans.Controls)
            {
                if (item.Checked)
                {
                    lblSeansSec.Text = item.Text;
                    cbSalonAdi.Items.Clear();

                    baglanti.Open();
                    string sorgu = "select * from Tbl_Kontrol where FILMADI=@filmadi and TARIH=@tarih and SAAT=@saat";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
                    komut.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
                    komut.Parameters.AddWithValue("@saat", lblSeansSec.Text.ToString());
                    SqlDataReader oku = komut.ExecuteReader();
                    while (oku.Read())
                    {
                        cbSalonAdi.Items.Add(oku["SALONADI"].ToString());

                    }
                    baglanti.Close();
                }
            }
        }

        private void cbSalonAdi_SelectedIndexChanged(object sender, EventArgs e)
        {
            koltukSayisi(); 
        }

        void doldurKoltuklar()
        {
            pnlKoltuk.Controls.Clear();
            int koltukSayisi = Convert.ToInt32(lblKoltukSayisi.Text);
            for (int i = 1; i <= koltukSayisi; i++)
            {
                Button btn = new Button();
                btn.Width = 40;
                btn.Height = 40;
                //-----------------------
                if (i <= 10)
                {
                    btn.Text = "A" + i.ToString();
                    btn.Name = "A" + i.ToString();
                }
                else if (i <= 20)
                {
                    btn.Text = "B" + (i - 10).ToString();
                    btn.Name = "B" + (i - 10).ToString();
                }
                else if (i <= 30)
                {
                    btn.Text = "C" + (i - 20).ToString();
                    btn.Name = "C" + (i - 20).ToString();
                }
                else if (i <= 40)
                {
                    btn.Text = "D" + (i - 30).ToString();
                    btn.Name = "D" + (i - 30).ToString();
                }
                else if (i <= 50)
                {
                    btn.Text = "E" + (i - 40).ToString();
                    btn.Name = "E" + (i - 40).ToString();
                }
                else if (i <= 60)
                {
                    btn.Text = "F" + (i - 50).ToString();
                    btn.Name = "F" + (i - 50).ToString();
                }
                else if (i <= 70)
                {
                    btn.Text = "G" + (i - 60).ToString();
                    btn.Name = "G" + (i - 60).ToString();
                }
                else if (i <= 80)
                {
                    btn.Text = "H" + (i - 70).ToString();
                    btn.Name = "H" + (i - 70).ToString();
                }
                else if (i <= 90)
                {
                    btn.Text = "I" + (i - 80).ToString();
                    btn.Name = "I" + (i - 80).ToString();
                }
                else if (i <= 100)
                {
                    btn.Text = "J" + (i - 90).ToString();
                    btn.Name = "J" + (i - 90).ToString();
                }
                //-----------------------
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Width = 50;
                btn.Height = 50;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new System.Drawing.Font("Segoe UI Semibold", 10);
                btn.Click += KoltukSec;

                if (listeGelenKoltuk.Items.Contains(btn.Text))
                {
                    btn.Image = (System.Drawing.Image)(Properties.Resources.krmKoltuk);
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.ForeColor = Color.Black;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Tag = "DOLU";
                }
                else
                {
                    btn.Image = (System.Drawing.Image)(Properties.Resources.yslKoltuk);
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.ForeColor = Color.Black;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Tag = "BOS";
                }
                pnlKoltuk.Controls.Add(btn);
            }
        }
        
        void koltukSayisi()
        {
            baglanti.Open();
            string sorgu = "select * from Tbl_Salonlar where SALONADI=@salonadi";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@salonadi", cbSalonAdi.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                lblKoltukSayisi.Text = oku["KOLTUKSAYISI"].ToString();

            }
            baglanti.Close();
            koltukGetir();//seçili koltukları veritabanından alır
            doldurKoltuklar();
        }

        void koltukGetir()
        {
            lblGelenKoltuk.Text = "";
            string saatler = "";
            pnlSeans.Controls.Clear();
            baglanti.Open();
            string sorgu = "select * from Tbl_Kontrol where FILMADI=@filmadi and TARIH=@tarih and SAAT=@saat and SALONADI=@salonadi";
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            komut.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
            komut.Parameters.AddWithValue("@saat", lblSeansSec.Text.ToString());
            komut.Parameters.AddWithValue("@salonadi", cbSalonAdi.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                lblGelenKoltuk.Text += " ," + oku["KOLTUKLAR"].ToString();
                if(lblGelenKoltuk.Text.Length > 2)
                {
                    lblGelenKoltuk.Text = lblGelenKoltuk.Text.Substring(2);
                }
                else
                {
                    lblGelenKoltuk.Text = "";
                }
            }
            baglanti.Close();

            koltukAyirma(); //seçili koltukları listeye atar
        }

        void koltukAyirma()
        {
            listeGelenKoltuk.Items.Clear();
            string no = "";
            string[] sec;
            no = lblGelenKoltuk.Text.ToString();
            sec = no.Split(',');

            foreach (string bulunan in sec)
            {
                listeGelenKoltuk.Items.Add(bulunan);
            }
        }

       
        void secilenler()
        {
            txtSecilenKoltuk.Text = "";
            foreach (string item in listeBelirlenen.Items)
            {
                txtSecilenKoltuk.Text += "," + item;
            }
            if (txtSecilenKoltuk.Text.Length > 1)
            {
                txtSecilenKoltuk.Text = txtSecilenKoltuk.Text.Substring(1);
            }
            
        }
        void KoltukSec(object sender, EventArgs e)
        {
            //Tıklama Olayı ile Butonun Textini Alır ve Textboxa Yazar
            Button btn = (Button)sender;
           
            if (btn.Tag == "DOLU")
            {
                MessageBox.Show("Bu koltuk dolu!");
            }
            else
            {
                if (btn.Tag == "BOS")
                {
                    btn.Image = Properties.Resources.srKoltuk;
                    btn.Tag = "SECILDI";
                    listeBelirlenen.Items.Add(btn.Text);
                    secilenler();
                    
                } 
                else if (btn.Tag == "SECILDI")
                {
                    btn.Image = Properties.Resources.yslKoltuk;
                    btn.Tag = "BOS";
                    listeBelirlenen.Items.Remove(btn.Text);
                    secilenler();
                }

                btn.ImageAlign = ContentAlignment.MiddleCenter;
                btn.ForeColor = Color.Black;
                btn.TextAlign = ContentAlignment.MiddleCenter;
                secilenler();
            }
        }
        void biletNoSorgula()
        {
            string sorgu = "select * from Tbl_Bilet where BKOD=@biletno";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            komut.Parameters.AddWithValue("@biletno", txtBiletNo.Text.ToString());
            SqlDataReader oku = komut.ExecuteReader();
            if (!oku.Read())
            {
                biletKayit();
            }
            else
            {
                biletNoOlustur();
                baglanti.Close();
                biletNoSorgula();
            }
            baglanti.Close();
        }

        void biletKayit()
        {
            baglanti.Close();
            baglanti.Open();
            string sorgu = "insert into Tbl_Bilet (ADSOYAD,BKOD,KOLTUKNO,TELNO,TUR,FILMADI,SALON,TARIH,SAAT,ISLEMSAATI) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10)";
            SqlCommand kayit = new SqlCommand(sorgu, baglanti);
            kayit.Parameters.AddWithValue("@p1", txtAdSoyad.Text.ToUpper().ToString());
            kayit.Parameters.AddWithValue("@p2", txtBiletNo.Text.ToString());
            kayit.Parameters.AddWithValue("@p3", txtSecilenKoltuk.Text.ToString());
            kayit.Parameters.AddWithValue("@p4", txtTelNo.Text.ToString());
            kayit.Parameters.AddWithValue("@p5", cbBiletTuru.Text.ToString());
            kayit.Parameters.AddWithValue("@p6", cbFilmAdi.Text.ToString());
            kayit.Parameters.AddWithValue("@p7", cbSalonAdi.Text.ToString());
            kayit.Parameters.AddWithValue("@p8", cbTarih.Text.ToString());
            kayit.Parameters.AddWithValue("@p9", lblSeansSec.Text.ToString());
            kayit.Parameters.AddWithValue("@p10", DateTime.Now.ToString());
            kayit.ExecuteNonQuery();
            baglanti.Close();

            //update - seçilen koltukları kontrol tablosuna ekleme
            baglanti.Open();
            string sorgu2 = "UPDATE Tbl_Kontrol SET KOLTUKLAR=@koltuklar where FILMADI=@filmadi and SALONADI=@salonadi and TARIH=@tarih and SAAT=@saat";
            SqlCommand guncelle = new SqlCommand(sorgu2, baglanti);
            if (lblGelenKoltuk.Text.ToString() == "")
            {
                guncelle.Parameters.AddWithValue("@koltuklar", txtSecilenKoltuk.Text.ToString());
            }
            else
            {
                guncelle.Parameters.AddWithValue("@koltuklar", lblGelenKoltuk.Text.ToString() + "," + txtSecilenKoltuk.Text.ToString());
            }

            guncelle.Parameters.AddWithValue("@filmadi", cbFilmAdi.Text.ToString());
            guncelle.Parameters.AddWithValue("@salonadi", cbSalonAdi.Text.ToString());
            guncelle.Parameters.AddWithValue("@tarih", cbTarih.Text.ToString());
            guncelle.Parameters.AddWithValue("@saat", lblSeansSec.Text.ToString());
            guncelle.ExecuteNonQuery();
            baglanti.Close();




            
            MessageBox.Show("Satış Başarılı Bir Şekilde Gerçekleşti. ");
            koltukSayisi();
        }
        private void btnBiletOlustur_Click(object sender, EventArgs e)
        {
            if (txtAdSoyad.Text != "" && txtBiletNo.Text != "" && txtSecilenKoltuk.Text != "" && txtTelNo.Text != "" && cbBiletTuru.Text != "" && cbFilmAdi.Text != "" && cbSalonAdi.Text != "" && cbTarih.Text != "")
            {
                
                biletNoSorgula();//bilet no sorgulama sonucunda var olan no veritabanına kayıtlı değil ise kaydedilir yada eklenir.
                
            }
            else
            {
                MessageBox.Show("Tüm Alanları eksiksiz doldurunuz.");  
            }
        }

        private void aracTemizle_Click(object sender, EventArgs e)
        {
            txtBiletNo.Text = "";
            txtAdSoyad.Text = "";
            txtSecilenKoltuk.Text = "";
            txtTelNo.Text = "";
            cbBiletTuru.Items.Clear();
            cbFilmAdi.Items.Clear();
            cbSalonAdi.Items.Clear();
            cbTarih.Items.Clear();
            pnlSeans.Controls.Clear();  
            pnlKoltuk.Controls.Clear();
            lblGelenKoltuk.Text = "";
            listeBelirlenen.Items.Clear();
            listeGelenKoltuk.Items.Clear();
            biletNoOlustur();
            filmAdiGetir();
            cbBiletTuru.Items.Add("YETİŞKİN");
            cbBiletTuru.Items.Add("ÖĞRENCİ");
            txtAdSoyad.Focus();
        }
    }
}
