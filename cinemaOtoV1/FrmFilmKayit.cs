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
    public partial class FrmFilmKayit : Form
    {
        public FrmFilmKayit()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

            secilenleriTemizle();
        }

        void secilenleriTemizle()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("delete from Tbl_Secilenler", baglanti);
            komut.ExecuteNonQuery();
            baglanti.Close();
        }


        private void rb1_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "1";
        }

        private void rb2_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "2";
        }

        private void rb3_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "3";
        }

        private void rb4_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "4";
        }

        private void rb5_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "5";
        }

        private void rb6_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "6";
        }

        private void rb7_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "7";
        }

        private void rb8_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "8";
        }

        private void rb9_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "9";
        }

        private void rb10_CheckedChanged(object sender, EventArgs e)
        {
            lblRadioB.Text = "10";
        }
        string resimYolu = "";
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

        private void txtFilmDetayi_TextChanged(object sender, EventArgs e)
        {
            int karakterSayisi = txtFilmDetayi.Text.Length;
            int geri = 300 - karakterSayisi;
            lblKarakter.Text = geri.ToString();

            if (geri > 20)
            {
                lblKarakter.ForeColor = Color.Green;
            }
            if (geri <= 20)
            {
                lblKarakter.ForeColor = Color.Orange;
            }
            if (geri <= 10)
            {
                lblKarakter.ForeColor = Color.Red;
            }
        }

        private void FrmFilmKayit_Load(object sender, EventArgs e)
        {
            yListesiGetir();
            oListesiGetir();
            bugununTarihi();
            txtFilmAdi.Focus(); // imleci getir.
        }

        void bugununTarihi()
        {
            nGun.Value = DateTime.Today.Day;
            nAy.Value = DateTime.Today.Month;
            nYil.Value = DateTime.Today.Year;
        }

        void yListesiGetir()
        {
            string sorgu = "select * from Tbl_Yonetmenler ORDER BY ADSOYAD ASC";
            fYonetmenPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                yListeAraci arac = new yListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fYonetmenPaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }

        void oListesiGetir()
        {
            string sorgu = "select * from Tbl_Oyuncular ORDER BY ADSOYAD ASC";
            fOyuncuPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                oListeAraci arac = new oListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fOyuncuPaneli.Controls.Add(arac);
            }
            baglanti.Close();
        }

        private void txtYonetmenAra_MouseLeave(object sender, EventArgs e)
        {
            lblYonetmenAra.Visible = false;
        }

        private void txtYonetmenAra_MouseMove(object sender, MouseEventArgs e)
        {
            lblYonetmenAra.Visible = true;
        }

        private void txtOyuncuAra_MouseLeave(object sender, EventArgs e)
        {
            lblOyuncuAra.Visible = false;
        }

        private void txtOyuncuAra_MouseMove(object sender, MouseEventArgs e)
        {
            lblOyuncuAra.Visible = true;
        }
        private void txtYonetmenAra_TextChanged(object sender, EventArgs e)
        {
            yonetmenAra();
        }

        void yonetmenAra()
        {
            string sorgu = "select * from Tbl_Yonetmenler Where ADSOYAD LIKE '%" + txtYonetmenAra.Text + "%' collate Turkish_CI_AS ORDER BY ADSOYAD ASC";
            fYonetmenPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                yListeAraci arac = new yListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fYonetmenPaneli.Controls.Add(arac);

            }

            baglanti.Close();
        }

        private void txtOyuncuAra_TextChanged(object sender, EventArgs e)
        {
            oyuncuAra();
        }

        void oyuncuAra()
        {
            string sorgu = "select * from Tbl_Oyuncular Where ADSOYAD LIKE '%" + txtOyuncuAra.Text + "%' collate Turkish_CI_AS ORDER BY ADSOYAD ASC";
            fOyuncuPaneli.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                oListeAraci arac = new oListeAraci();
                arac.lblAdi.Text = oku["ADSOYAD"].ToString();
                fOyuncuPaneli.Controls.Add(arac);
            }

            baglanti.Close();
        }

        private void lblAksiyon_Click(object sender, EventArgs e)
        {
            if (lblAksiyon.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblAksiyon.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblAksiyon.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblKorku_Click(object sender, EventArgs e)
        {
            if (lblKorku.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblKorku.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblKorku.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblDrama_Click(object sender, EventArgs e)
        {
            if (lblDrama.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblDrama.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblDrama.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblAsk_Click(object sender, EventArgs e)
        {
            if (lblAsk.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblAsk.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblAsk.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblGerilim_Click(object sender, EventArgs e)
        {
            if (lblGerilim.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblGerilim.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblGerilim.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblKomedi_Click(object sender, EventArgs e)
        {
            if (lblKomedi.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblKomedi.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblKomedi.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblKorkuSiddet_Click(object sender, EventArgs e)
        {
            if (lblKorkuSiddet.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblKorkuSiddet.ForeColor = Color.FromArgb(249, 164, 26);
                pb1.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\unlock.png";
            }
            else
            {
                lblKorkuSiddet.ForeColor = Color.FromArgb(84, 110, 122);
                pb1.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\lock.png";
            }
        }

        private void lblOlumsuz_Click(object sender, EventArgs e)
        {
            if (lblOlumsuz.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblOlumsuz.ForeColor = Color.FromArgb(249, 164, 26);
                pb2.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\unlock.png";
            }
            else
            {
                lblOlumsuz.ForeColor = Color.FromArgb(84, 110, 122);
                pb2.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\lock.png";
            }
        }

        private void lblGenel_Click(object sender, EventArgs e)
        {
            if (lblGenel.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblGenel.ForeColor = Color.FromArgb(249, 164, 26);
                pb3.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\unlock.png";
            }
            else
            {
                lblGenel.ForeColor = Color.FromArgb(84, 110, 122);
                pb3.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\lock.png";
            }
        }

        private void lblArti18_Click(object sender, EventArgs e)
        {
            if (lblArti18.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblArti18.ForeColor = Color.FromArgb(249, 164, 26);
                pb4.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\unlock.png";
            }
            else
            {
                lblArti18.ForeColor = Color.FromArgb(84, 110, 122);
                pb4.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\lock.png";
            }
        }

        private void lblArti7_Click(object sender, EventArgs e)
        {
            if (lblArti7.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblArti7.ForeColor = Color.FromArgb(249, 164, 26);
                pb5.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\unlock.png";
            }
            else
            {
                lblArti7.ForeColor = Color.FromArgb(84, 110, 122);
                pb5.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\lock.png";
            }
        }

        private void lblArti13_Click(object sender, EventArgs e)
        {
            if (lblArti13.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblArti13.ForeColor = Color.FromArgb(249, 164, 26);
                pb6.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\unlock.png";
            }
            else
            {
                lblArti13.ForeColor = Color.FromArgb(84, 110, 122);
                pb6.ImageLocation = @"C:\Users\Tayyip Koçoğlu\Downloads\lock.png";
            }
        }

        


        private void lblTurkce_Click(object sender, EventArgs e)
        {
            if (lblTurkce.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblTurkce.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblTurkce.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblİngilizce_Click(object sender, EventArgs e)
        {
            if (lblİngilizce.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblİngilizce.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblİngilizce.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

        private void lblAltYazi_Click(object sender, EventArgs e)
        {
            if (lblAltYazi.ForeColor == Color.FromArgb(84, 110, 122))
            {
                lblAltYazi.ForeColor = Color.FromArgb(249, 164, 26);
            }
            else
            {
                lblAltYazi.ForeColor = Color.FromArgb(84, 110, 122);
            }
        }

       

        private void btnTarihSec_Click(object sender, EventArgs e)
        {
            vizyonTarihiHesapla();
        }

        string vTarih = "";
        string durum = "";
        void vizyonTarihiHesapla()
        {
            vTarih = nGun.Value + "/" + nAy.Value + "/" + nYil.Value;
            DateTime dVTarih = Convert.ToDateTime(vTarih);
            DateTime bugunTarih = DateTime.Today;

            //timeSpan __> iki tarih arasındaki farkı bulur
            TimeSpan tSpan = dVTarih - bugunTarih;

            if (tSpan.TotalDays < 0)
            {
                MessageBox.Show("Geçmiş tarihlere ait film elemesi yapılamaz!");
                bugununTarihi();
            }
            else if (tSpan.TotalDays == 0)
            {
                durum = "1";
                MessageBox.Show(txtFilmAdi.Text.ToUpper() + " Filmi bugün vizyonda!");
                bugununTarihi();
            }
            else
            {
                durum = "0";
                MessageBox.Show(txtFilmAdi.Text.ToUpper() + " " + tSpan.TotalDays.ToString() + " Gün sonra vizyona girecek!");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToShortDateString();
            lblSaat.Text = DateTime.Now.ToShortTimeString();
        }


        string yonetmen = "";
        string oyuncu = "";

        void secilenYonetmenler()
        {
            string sorgu = "select * from Tbl_Secilenler WHERE TUR = 'YONETMEN'";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);

            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                yonetmen += " ,"+ oku["KISI"].ToString().Trim();
            }

            baglanti.Close();
        }

        void secilenOyunclar()
        {
            string sorgu = "select * from Tbl_Secilenler WHERE TUR = 'OYUNCU'";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);

            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                oyuncu += " ," +  oku["KISI"].ToString().Trim();
            }

            baglanti.Close();
        }

        void temizlemeMethodu()
        {
            this.Controls.Clear();
            this.InitializeComponent();

            txtFilmAdi.Focus();
            secilenleriTemizle();
            yListesiGetir();
            oListesiGetir();
            bugununTarihi();
        }
        private void btnKayit_Click(object sender, EventArgs e)
        {
            

            secilenYonetmenler();
            secilenOyunclar();

            tur();
            ozelikler();
            bicim();
            // if ile gerekli alanların dolu olup olmadığını kontrol etme

            if (txtFilmAdi.Text != "" && txtFilmDetayi.Text != "" && yonetmen != "" && oyuncu != "" && resimYolu != "" && vTarih != "" && secilenBicim != "" && secilenOzelik != "" && secilenTur != "")
            {
                //insert işlemleri ile veri tabnına kayıt yapılacak.

                string sorgu = "insert into Tbl_Filmler (ADI,TURU,OZELIKLER,BICIM,YONETMEN,OYUNCU,DETAY,PUAN,AFIS,VTARIHI,DURUM) VALUES (@P1,@P2,@P3,@P4,@P5,@P6,@P7,@P8,@P9,@P10,@P11); SELECT SCOPE_IDENTITY();";
                baglanti.Open();
                SqlCommand komut = new SqlCommand(sorgu, baglanti);


                komut.Parameters.AddWithValue("@p1", txtFilmAdi.Text.ToUpper());
                if (secilenTur.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p2", secilenTur.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p2", secilenTur);
                }

                if (secilenOzelik.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p3", secilenOzelik.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p3", secilenOzelik);
                }

                if (secilenBicim.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p4", secilenBicim.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p4", secilenBicim);
                }
                if (yonetmen.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p5", yonetmen.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p5", yonetmen);
                }
                if (oyuncu.Length > 2)
                {
                    komut.Parameters.AddWithValue("@p6", oyuncu.Substring(2));
                }
                else
                {
                    komut.Parameters.AddWithValue("@p6", oyuncu);
                }
                komut.Parameters.AddWithValue("@p7", txtFilmDetayi.Text.ToUpper());
                komut.Parameters.AddWithValue("@p8", lblRadioB.Text);
                komut.Parameters.AddWithValue("@p9", resimYolu);
                komut.Parameters.AddWithValue("@p10", vTarih);
                komut.Parameters.AddWithValue("@p11", durum);
                //**YENİ EKLENEN KISIM**//
                int yeniFilmID = Convert.ToInt32(komut.ExecuteScalar());

                // 2. ADIM: Oyuncu ve Film İlişkisini Ara Tabloya Kaydet
                // Tbl_Secilenler tablosundaki isimler üzerinden gerçek ID'leri bulup eşleştiriyoruz
                string oyuncuIliskiSorgusu = @"INSERT INTO Tbl_Oyuncu_Film_Eslesme (FILM_ID, OYUNCU_ID) 
                                 SELECT @filmID, ID FROM Tbl_Oyuncular 
                                 WHERE ADSOYAD IN (SELECT KISI FROM Tbl_Secilenler WHERE TUR='OYUNCU')";

                SqlCommand komutOyuncu = new SqlCommand(oyuncuIliskiSorgusu, baglanti);
                komutOyuncu.Parameters.AddWithValue("@filmID", yeniFilmID);
                komutOyuncu.ExecuteNonQuery();


                string yonetmenIliskiSorgusu = @"INSERT INTO Tbl_Yonetmen_Film_Eslesme (FILM_ID, YONETMEN_ID) 
                                 SELECT @filmID, ID FROM Tbl_Yonetmenler 
                                 WHERE ADSOYAD IN (SELECT KISI FROM Tbl_Secilenler WHERE TUR='YONETMEN')";
                SqlCommand komutYonetmen = new SqlCommand(yonetmenIliskiSorgusu, baglanti);
                komutYonetmen.Parameters.AddWithValue("@filmID", yeniFilmID);
                komutYonetmen.ExecuteNonQuery();
                //**YENİ EKLENEN KISIM SON**//
                // komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Film Kaydı Başarıyla Gerçekleşti!");
                temizlemeMethodu();
            }
            else
            {
                MessageBox.Show("Lütfen Gerekli Alanları Doldurun!");
            }  
        }
        string secilenTur = "";
        string secilenOzelik = "";
        string secilenBicim = "";
        void tur()
        {

            foreach (Control arac in grbTur.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.FromArgb(84, 110, 122))
                    {

                    }
                    else
                    {
                        //secilmiş ise 
                        secilenTur += " ," + arac.Text.ToString();
                    }
                }
            }
        }

        void ozelikler()
        {
            foreach (Control arac in grbOzelikler.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.FromArgb(84, 110, 122))
                    {
                    }
                    else
                    {
                        //secilmiş ise 
                        secilenOzelik += " ," + arac.Text.ToString();
                    }
                }
            }
        }

        void bicim()
        {
            foreach (Control arac in grbBicim.Controls)
            {
                if (arac is Label)
                {
                    if (arac.ForeColor == Color.FromArgb(84, 110, 122))
                    {
                    }
                    else
                    {
                        //secilmiş ise 
                        secilenBicim += " ," + arac.Text.ToString();
                    }
                }
            }
        }
    }
}
