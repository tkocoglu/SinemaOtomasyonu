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
    public partial class FrmSalonAtama : Form
    {
        public FrmSalonAtama()
        {
            InitializeComponent();
        }

        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void bugununTarihi()
        {
            nGun.Value = DateTime.Today.Day;
            nAy.Value = DateTime.Today.Month;
            nYil.Value = DateTime.Today.Year;
        }

        private void FrmSalonAtama_Load(object sender, EventArgs e)
        {
            filmAdiGetir();
            salonAdiGetir();
            bugununTarihi();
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

        void salonAdiGetir()
        {
            string sorgu = "select * from Tbl_Salonlar ORDER BY SALONADI ASC";
            baglanti.Open();
            SqlCommand komut = new SqlCommand(sorgu, baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {

                cbSalonAdi.Items.Add(oku["SALONADI"].ToString());

            }
            baglanti.Close();
        }

        private void btnBiletAyari_Click(object sender, EventArgs e)
        {
            if (btnBiletAyari.Text == "TAMAMLA")
            {
                string sorgu = "select distinct SAAT from Tbl_Kontrol where TARIH=@tarih and SALONADI=@salonadi";
                string tarih = nGun.Value + "-" + nAy.Value + "-" + nYil.Value;
                baglanti.Open();
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@tarih", tarih);
                komut.Parameters.AddWithValue("@salonadi", cbSalonAdi.Text);
                SqlDataReader oku = komut.ExecuteReader();
                cbDoluSaatler.Items.Clear();//dolu saatleri temizle
                while (oku.Read())
                {
                    cbDoluSaatler.Items.Add(oku["SAAT"].ToString());
                }
                baglanti.Close();

                seansKontrol();

                btnBiletAyari.Text = "OLUSTUR";
                btnBiletAyari.BackColor = Color.FromArgb(255, 140, 0);
            }
            else
            {
                //
                if (string.IsNullOrWhiteSpace(cbSalonAdi.Text) || string.IsNullOrWhiteSpace(cbFilmAdi.Text) )
                {
                    MessageBox.Show("Lütfen tüm alanları eksiksiz doldurunuz!");
                    return; 
                }
                //

                kaydet();
                temizle();
                btnBiletAyari.Text = "TAMAMLA";
                btnBiletAyari.BackColor = Color.FromArgb(60, 179, 113);
            }
        }

        void kaydet()
        {
            string tarih = nGun.Value + "-" + nAy.Value + "-" + nYil.Value;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("insert into Tbl_Kontrol (TARIH,SALONADI,FILMADI,SAAT) values (@tarih,@salon,@film,@saat)", baglanti);
            komut.Parameters.AddWithValue("@tarih", tarih);
            komut.Parameters.AddWithValue("@salon", cbSalonAdi.Text);
            komut.Parameters.AddWithValue("@film", cbFilmAdi.Text);
            komut.Parameters.AddWithValue("@saat", lblSecilen.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Seans Başarıyla Oluşturuldu.");
        }

        void seansKontrol()
        {
            pnlSeans.Controls.Clear();
            for (int i = 10; i <= 22; i++)// saat 10.00
            {
                for (int j = 0; j <= 30; j += 30)//dakika 10.30
                {
                    RadioButton rnd = new RadioButton();
                    rnd.Width = 68;
                    rnd.ForeColor = Color.Red;
                    rnd.FlatStyle = FlatStyle.Flat;
                    rnd.Font = new System.Drawing.Font("Segoe UI Semibold", 12);
                    rnd.CheckedChanged += new EventHandler(SeansSaatler);
                    if (j == 0)
                    {
                        rnd.Text = i.ToString() + ":" + j.ToString() + "0";
                    }
                    else
                    {
                        rnd.Text = i.ToString() + ":" + j.ToString();
                    }
                    if (cbDoluSaatler.Items.Contains(rnd.Text))
                    {
                        rnd.Visible = false;
                    }
                    pnlSeans.Controls.Add(rnd);
                }
            }
        }
        private void SeansSaatler(object sender, EventArgs e)
        {
            foreach (RadioButton item in pnlSeans.Controls)
            {
                if (item.Checked)
                {
                    lblSecilen.Text = item.Text;
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            temizle();
        }
        void temizle()
        {
            cbDoluSaatler.Items.Clear();
            cbFilmAdi.Items.Clear();
            cbSalonAdi.Items.Clear();
            lblSecilen.Text = "";
            bugununTarihi();
            filmAdiGetir();
            salonAdiGetir();
            pnlSeans.Controls.Clear();
            btnBiletAyari.Text = "TAMAMLA";
            btnBiletAyari.BackColor = Color.FromArgb(60, 179, 113);
        }
    }
}
