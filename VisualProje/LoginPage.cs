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

namespace VisualProje
{
    public partial class LoginPage : Form
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        #region db bağlantısı
        string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db;";
        #endregion

        #region clear

        void clear()
        {
            txtName.Clear();
            txtPassword.Clear();
        }

        #endregion

        #region text tıklayınca yazı gitme eventi

        private void txtName_Click_1(object sender, EventArgs e)
        {
            if (txtName.Text == "Mail : ")
            {
                txtName.Clear();
                txtName.ForeColor = Color.Black;
            }
        }

        private void txtPassword_Click_1(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password")
            {
                txtPassword.Clear();
                txtPassword.ForeColor = Color.Black;
            }
        }
        #endregion

        #region mausela renk değiştirme eventi
        private void bunifuLabel2_MouseEnter(object sender, EventArgs e)
        {
            bunifuLabel2.ForeColor = Color.Orange;
        }

        private void bunifuLabel2_MouseLeave(object sender, EventArgs e)
        {
            bunifuLabel2.ForeColor = SystemColors.ControlDarkDark;

        }

        private void lblSifrem_MouseEnter(object sender, EventArgs e)
        {
            lblSifrem.ForeColor = Color.Orange;
        }

        private void lblSifrem_MouseLeave(object sender, EventArgs e)
        {
            lblSifrem.ForeColor = SystemColors.ButtonShadow;
        }
        #endregion

        #region giriş

        private void btnEnter_Click(object sender, EventArgs e)
        {
           
            //string mail = txtName.Text.Trim();
            //string password = txtPassword.Text;

            #region textboxlar boş bırakılamaz

            errorMail.Clear();
            errorPassword.Clear();


            if (string.IsNullOrEmpty(txtName.Text))
            {
                errorMail.SetError(txtName, "Mail boş bırakılmaz"); ; return; 
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorPassword.SetError(txtPassword, "Şifre boş bırakılamaz"); ; return;
            }

            #endregion

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();

                string dbcheck = @"Select Role From Users Where Mail =@mail AND Password = @password";

                using (SQLiteCommand cmd = new SQLiteCommand(dbcheck, conn))
                {
                    cmd.Parameters.AddWithValue("@mail", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                    var roleObj = cmd.ExecuteScalar();

                    if (roleObj == null)
                    {
                        MessageBox.Show("Mail veya şifre yanlış!", "Sistem");
                        clear();
                        return;
                    }

                    string girisMail = txtName.Text.Trim();
                    string role = roleObj.ToString();

                    if (role == "Student")
                    {
                        new StudentPanel(girisMail).Show();
                    }
                    else
                    {
                        new TeacherPanel(girisMail).Show();
                    }

                    this.Hide();

                    //string role = roleObj.ToString();

                    //StudentPanel studentPanel = new StudentPanel();
                    //TeacherPanel teacherPanel = new TeacherPanel();

                    //if (role == "Student")
                    //{
                    //    studentPanel.Show();

                    //}
                    //else { teacherPanel.Show(); }

                    //this.Hide();

                }
            }



        }

        #endregion

        #region LoginPage -> RegisterPage
        private void bunifuLabel2_Click(object sender, EventArgs e)
        {
            RegisterPage registerPage = new RegisterPage();
            registerPage.Show();
            this.Hide();
        }

        #endregion

        #region LoginPage -> PasswordReset
        private void lblSifrem_Click(object sender, EventArgs e)
        {
            PasswordReset passwordReset = new PasswordReset();
            passwordReset.Show();
            this.Hide();

        }
        #endregion

        #region yanlış
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_Click(object sender, EventArgs e)
        {

        }
        private void txtName_Click(object sender, EventArgs e)
        {

        }

        #endregion

      
    }
}
