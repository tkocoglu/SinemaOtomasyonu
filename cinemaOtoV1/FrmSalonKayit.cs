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
    public partial class FrmSalonKayit : Form
    {
        public FrmSalonKayit()
        {
            InitializeComponent();
        }
        //connectinstring
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-NJ57M3S;Initial Catalog=cinemaOtoVT;Integrated Security=True");
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKoltukKaydet_Click(object sender, EventArgs e)
        {
            
            if (txtSalonAdi.Text != "" && cbKoltukSayisi.Text != "")
            {
                baglanti.Open();
                SqlCommand kaydet = new SqlCommand("insert into Tbl_Salonlar (SALONADI, KOLTUKSAYISI) VALUES (@P1,@P2) ", baglanti);
                kaydet.Parameters.AddWithValue("@P1", txtSalonAdi.Text.ToString().ToUpper());
                kaydet.Parameters.AddWithValue("@P2", cbKoltukSayisi.Text.ToString());
                kaydet.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Salon Kaydı Başarıyla Gerçekleşti.", "Kayıt Başarılı");
                txtSalonAdi.Clear();
                cbKoltukSayisi.Text = "";
                txtSalonAdi.Focus();

                listeGetir();
            }
            else
            {
                MessageBox.Show("Lütfen Boş Alan Bırakmayınız.", "Eksik Bilgi");
            }
        }

        private void FrmSalonKayit_Load(object sender, EventArgs e)
        {
            kOlustur();
            listeGetir();
        }
        void kOlustur()
        {
            for (int i=1; i<= 200; i++)
            {
                cbKoltukSayisi.Items.Add(i);
            }
        }

        void listeGetir()
        {
            pnlListeSalon.Controls.Clear();
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from Tbl_Salonlar ORDER BY SALONADI ASC ", baglanti);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                SalonListesi arac = new SalonListesi();
                arac.lblId.Text = oku["ID"].ToString();
                arac.lblSalonAdi.Text = oku["SALONADI"].ToString();
                arac.lblKoltukSayisi.Text = oku["KOLTUKSAYISI"].ToString();
                pnlListeSalon.Controls.Add(arac);
            }
            baglanti.Close();
        }
    }
}
