using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace VisualProje
{
    public partial class RegisterPage : Form
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        #region db bağlantısı
        string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db;";
        #endregion

        #region txtboxları temizleme metodu
        void clear()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtMail.Clear();
            txtSifre.Clear();
        }
        #endregion

        #region text tıklayınca yazı gitme eventi
        private void txtName_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "Ad : ")
            {
                txtAd.Clear();
                txtAd.ForeColor = Color.Black;
            }
        }

        private void txtSoyad_Click(object sender, EventArgs e)
        {
            if (txtSoyad.Text == "Soyad : ")
            {
                txtSoyad.Clear();
                txtSoyad.ForeColor = Color.Black;
            }
        }

        private void txtMail_Click(object sender, EventArgs e)
        {
            if (txtMail.Text == "Mail : ")
            {
                txtMail.Clear();
                txtMail.ForeColor = Color.Black;
            }
        }

        private void txtSifre_Click(object sender, EventArgs e)
        {
            if (txtSifre.Text == "Şifre : ")
            {
                txtSifre.Clear();
                txtSifre.ForeColor = Color.Black;
            }
        }

        #endregion

        #region mause ile renk değiştirme eventi
        private void bunifuLabel1_MouseEnter(object sender, EventArgs e)
        {
            bunifuLabel1.ForeColor = Color.DarkOrange;
        }

        private void bunifuLabel1_MouseLeave(object sender, EventArgs e)
        {
            bunifuLabel1.ForeColor = Color.Orange;
        }

        #endregion

        #region ObsDb veri ekleme

        private void btnEnter_Click(object sender, EventArgs e)
        {

            #region textboxlar boş bırakılamaz

            errorAd.Clear();
            errorSoyad.Clear();
            errorMail.Clear();
            errorPassword.Clear();

            if (string.IsNullOrEmpty(txtAd.Text))
            {
                errorAd.SetError(txtAd, "Ad boş bırakılmaz"); ; return;
            }
            if (string.IsNullOrEmpty(txtSoyad.Text))
            {
                errorSoyad.SetError(txtSoyad, "Soyad boş bırakılamaz"); ; return;
            }

            if (string.IsNullOrEmpty(txtMail.Text))
            {
                errorMail.SetError(txtMail, "Mail boş bırakılmaz"); ; return;
            }
            if (string.IsNullOrEmpty(txtSifre.Text))
            {
                errorPassword.SetError(txtSifre, "Şifre boş bırakılamaz"); ; return;
            }

            #endregion

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                string Role;

                if (rdbtnOgrenci.Checked)
                {
                    Role = "Student";
                }
                else if (rdbtnOgretmen.Checked)
                {
                    Role = "Teacher";


                }
                else { MessageBox.Show("lütfen seçeneklerden birini seçin", "sistem", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }


                conn.Open();

                string sql = @"Insert into Users (Name,Surname,Mail,Password,Role) VALUES (@name,@surname,@mail,@password,@role)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", txtAd.Text);
                    cmd.Parameters.AddWithValue("@surname", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@mail", txtMail.Text);
                    cmd.Parameters.AddWithValue("@password", txtSifre.Text);
                    cmd.Parameters.AddWithValue("@role", Role);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Kayıt başarıyla oluşturuldu", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.None);

                clear();
            }
        }

        #endregion

        #region RegisterPage -> LoginPage
        private void bunifuLabel1_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }


        #endregion


    }
}
