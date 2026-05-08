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
    public partial class StudentPanel : Form
    {
        string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db";
        string aktifMail;

        public StudentPanel()
        {
            InitializeComponent();
        }

        public StudentPanel(string mail) : this()
        {
            aktifMail = mail;
            lblMail.Text = mail;

            if (ucSinavlar == null)
                ucSinavlar = new Uc0Sinavlar();


            ucSinavlar.AktifMailAyarla(aktifMail);
        }
        #region panelleri tanımlama ve metot
        UcOHome ucHome;
        Uc0Sinavlar ucSinavlar;

        void Yukle(UserControl uc)
        {
            if (!panel2.Controls.Contains(uc))
            {
                uc.Dock = DockStyle.Fill;
                panel2.Controls.Add(uc);
            }
            uc.BringToFront();
        }
        #endregion
       
        #region hesabı kapat
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginPage loginPage = new LoginPage();
            loginPage.Show();
            this.Hide();
        }
        #endregion

        #region hesabı sil
        private void bunifuButton2_Click(object sender, EventArgs e)
        {

          DialogResult sonuc =  MessageBox.Show("Bu hesabı silmek istediğinze emin misiniz","Uyarı",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (sonuc ==DialogResult.Yes)
            {
                using (SQLiteConnection conn = new SQLiteConnection(connStr))
                {
                    conn.Open();

                    string delet = @"DELETE FROM Users WHERE Mail = @mail;";

                    using (SQLiteCommand cmd = new SQLiteCommand(delet, conn))
                    {
                        cmd.Parameters.AddWithValue("@mail", aktifMail);
                        cmd.ExecuteNonQuery();

                    }
                }
                LoginPage loginPage = new LoginPage();
                loginPage.Show();
                this.Hide();
            }
            else
            {

            }
          
        }
        #endregion

        #region EXİT
        private void btnExit_Click(object sender, EventArgs e)
        {

            DialogResult sonuc = MessageBox.Show("Çıkış yapmak istiyorum", "Sistem", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);

            if(sonuc ==DialogResult.Yes) { Application.Exit(); }
            else { }
        }
        #endregion

        #region merhaba yazısı
        private void StudentPanel_Load(object sender, EventArgs e)
        {

            #region home sayfası
            if (ucHome == null)
                ucHome = new UcOHome();

            Yukle(ucHome);
            #endregion

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();

                string getir = @"Select Name,Surname From Users Where Mail=@mail;";

                using (SQLiteCommand cmd = new SQLiteCommand(getir, conn))
                {
                    cmd.Parameters.AddWithValue("@mail", aktifMail);

                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string ad = dr["Name"].ToString();
                            string soyad = dr["Surname"].ToString();

                            lblisim.Text = "Hoş geldiniz , " + " " + ad + " " + soyad;
                        }
                    }
                }
            }
        }
        #endregion

        #region home
        private void btnHome_Click(object sender, EventArgs e)
        {
            
            if (ucHome == null)
                ucHome = new UcOHome();

            Yukle(ucHome);
            
        }
        private void btnExams_Click(object sender, EventArgs e)
        {
            if (ucSinavlar == null)
                ucSinavlar = new Uc0Sinavlar();

            Yukle(ucSinavlar);
        }

        #endregion
        private void kosepanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
