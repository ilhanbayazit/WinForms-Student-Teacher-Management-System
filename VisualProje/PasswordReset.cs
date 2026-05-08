using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace VisualProje
{
    public partial class PasswordReset : Form
    {
        public PasswordReset()
        {
            InitializeComponent();
        }

        #region db bağlantısı
        string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db;";
        #endregion

        #region text tıklayınca yazı gitme eventi
        private void txtMailF_Click(object sender, EventArgs e)
        {
            if (txtMailF.Text == "Mail : ")
            {
                txtMailF.Clear();
                txtMailF.ForeColor = Color.Black;
            }
        }

        private void txtNewPassword_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text == "Yeni Şifre :")
            {
                txtNewPassword.Clear();
                txtNewPassword.ForeColor = Color.Black;
            }
        }

        #endregion

        #region mause ile renk değiştirme eventi

        private void lblGoLogin_MouseEnter(object sender, EventArgs e)
        {
            lblGoLogin.ForeColor = Color.Orange;
        }

        private void lblGoLogin_MouseLeave(object sender, EventArgs e)
        {
            lblGoLogin.ForeColor = SystemColors.AppWorkspace;
        }

        #endregion

        #region şifre sıfırlama
        private void btnReset_Click(object sender, EventArgs e)
        {
            
            //string mail = txtMailF.Text.Trim();
            //string newpassword = txtNewPassword.Text;

            #region textboxlar boş bırakılmaz

            errorMail.Clear();
            errorNewPassword.Clear();


            if (string.IsNullOrEmpty(txtMailF.Text))
            {
                errorMail.SetError(txtMailF, "Mail boş bırakılmaz"); ; return;
            }
            if (string.IsNullOrEmpty(txtNewPassword.Text))
            {
                errorNewPassword.SetError(txtNewPassword, "Şifre boş bırakılamaz"); ; return;
            }

            #endregion

            LoginPage loginPage = new LoginPage();

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();

                string sqlCheck = @"SELECT COUNT (1) From Users Where Mail=@mail;";

                using (SQLiteCommand cmdvarmi = new SQLiteCommand(sqlCheck,conn))
                {
                    cmdvarmi.Parameters.AddWithValue("@mail", txtMailF.Text.Trim());
                    cmdvarmi.Parameters.AddWithValue("@password", txtNewPassword.Text);

                    long varMi = (long)cmdvarmi.ExecuteScalar();
                    if (varMi == 0)
                    {
                        MessageBox.Show("Bu mail kayıtlı değil!", "Sistem");
                        return;
                    }



                }
                string sqlUpdate = @"Update Users SET Password = @newPass WHERE Mail = @mail;";

                using (SQLiteCommand cmd = new SQLiteCommand(sqlUpdate,conn))
                {
                    cmd.Parameters.AddWithValue("@newPass", txtNewPassword.Text);
                    cmd.Parameters.AddWithValue("@mail", txtMailF.Text.Trim());

                    int etkilenen = cmd.ExecuteNonQuery();

                    if (etkilenen == 0) { MessageBox.Show("bir hata oluştu lütfen tekrar deneyin", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                    else { MessageBox.Show("şifre güncelleme başarıyla gerçekleşti", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.None);loginPage.Show(); this.Hide(); }



                }
            }




        }
        #endregion

        #region PasswordReset -> LoginPage
        private void lblGoLogin_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }

        #endregion
    }
}
