using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace otoyıkama1
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }
        // Bağlantı sınıfımızdan nesne türetiyoruz
        MySqlBaglantisi bgl = new MySqlBaglantisi();

        private void button1_Click(object sender, EventArgs e)
        {
            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                MySqlConnection baglan = bgl.Baglanti();
                MySqlCommand komut = new MySqlCommand("SELECT * FROM personeller WHERE KullaniciAdi=@p1 AND Sifre=@p2", baglan);
                komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text.Trim());
                komut.Parameters.AddWithValue("@p2", txtSifre.Text.Trim());

                MySqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    // Giriş başarılıysa Ana Menüye geç
                    FormAnaMenu anaMenu = new FormAnaMenu();
                    anaMenu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                baglan.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
