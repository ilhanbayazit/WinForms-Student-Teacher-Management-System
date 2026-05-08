using Bunifu.UI.WinForms;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VisualProje
{
    public partial class Uc0Sinavlar : UserControl
    {
        string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db;Version=3;";
        string aktifMail;

        public Uc0Sinavlar()
        {
            InitializeComponent();
        }

        public void AktifMailAyarla(string mail)
        {
            aktifMail = mail;
        }
        #region notlar + ort
        private void btnListele_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(@"
            SELECT u.Id, u.Name, u.Surname, u.Mail,
                   COALESCE(n.Sinav1,0) AS Sinav1,
                   COALESCE(n.Sinav2,0) AS Sinav2,
                   COALESCE(n.Proje,0)  AS Proje
            FROM Users u
            LEFT JOIN Notlar n ON n.OgrenciId = u.Id
            WHERE u.Role='Student' AND TRIM(u.Mail)=TRIM(@mail);", conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@mail", aktifMail);

                DataTable dt = new DataTable();
                da.Fill(dt);
                bunifuDataGridView1.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    bunifuCircleProgress1.Value = 0;
                    return;
                }

                int s1 = Convert.ToInt32(dt.Rows[0]["Sinav1"]);
                int s2 = Convert.ToInt32(dt.Rows[0]["Sinav2"]);
                int p = Convert.ToInt32(dt.Rows[0]["Proje"]);
                int ort = (s1 + s2 + p) / 3;

                bunifuCircleProgress1.Minimum = 0;
                bunifuCircleProgress1.Maximum = 100;
                bunifuCircleProgress1.Value = Math.Max(0, Math.Min(100, ort));
                #endregion
            }
        }
    }

}
