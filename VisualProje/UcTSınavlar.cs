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
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VisualProje
{
    
    public partial class UcTSınavlar : UserControl
    {
        public UcTSınavlar()
        {
            InitializeComponent();
        }
        #region clear
        void clear()
        {
            txt1Sınav.Clear();
            txt2Sınav.Clear();
            txtId.Clear();
            txtProje.Clear();
        }
        #endregion

        #region mı
        void OrtalamaGrafikKur()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            var ca = new ChartArea();
            ca.AxisY.Minimum = 0;
            ca.AxisY.Maximum = 100;
            ca.AxisX.MajorGrid.Enabled = false;
            ca.AxisY.MajorGrid.Enabled = false;
            chart1.ChartAreas.Add(ca);

            var s = new Series("Ortalama");
            s.ChartType = SeriesChartType.Column;
            s.IsValueShownAsLabel = true;
            chart1.Series.Add(s);
        }
        #endregion




        private void UcTSınavlar_Load(object sender, EventArgs e)
        {
            OrtalamaGrafikKur();
        }
        #region ort
        //void Ortalama()
        //{
        //    if (string.IsNullOrWhiteSpace(txt1Sınav.Text) ||
        //        string.IsNullOrWhiteSpace(txt2Sınav.Text) ||
        //        string.IsNullOrWhiteSpace(txtProje.Text))
        //    {
        //        bunifuCircleProgress1.Value = 0; // istersen sıfırla
        //        return;
        //    }

        //    int s1 = int.Parse(txt1Sınav.Text);
        //    int s2 = int.Parse(txt2Sınav.Text);
        //    int p = int.Parse(txtProje.Text);

        //    int ort = (s1 + s2 + p) / 3;

        //    bunifuCircleProgress1.Minimum = 0;
        //    bunifuCircleProgress1.Maximum = 100;
        //    bunifuCircleProgress1.Value = Math.Max(0, Math.Min(100, ort));
        //}
        #endregion

        #region db bağlantı
        string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db";
        #endregion

        #region listele metot
        void Listele()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(@"
               SELECT u.Id, u.Name, u.Surname, u.Mail,
               COALESCE(n.Sinav1, 0) AS Sinav1,
               COALESCE(n.Sinav2, 0) AS Sinav2,
               COALESCE(n.Proje, 0)  AS Proje
               FROM Users u
               LEFT JOIN Notlar n ON n.OgrenciId = u.Id
               WHERE u.Role = 'Student'
               ORDER BY u.Id;", conn))
            {
                var dt = new DataTable();
                da.Fill(dt);
                bunifuDataGridView1.DataSource = dt;
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();

        }
        #endregion

        #region Idye göre getir
        private void btnIdGetir_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Öğrenci ID giriniz");
                return;
            }

            if (!int.TryParse(txtId.Text, out int ogrenciId))
            {
                MessageBox.Show("Geçerli bir ID giriniz");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            using (SQLiteDataAdapter da = new SQLiteDataAdapter(@"
        SELECT u.Id, u.Name, u.Surname, u.Mail,
               COALESCE(n.Sinav1, 0) AS Sinav1,
               COALESCE(n.Sinav2, 0) AS Sinav2,
               COALESCE(n.Proje, 0)  AS Proje
        FROM Users u
        LEFT JOIN Notlar n ON n.OgrenciId = u.Id
        WHERE u.Role = 'Student' AND u.Id = @id;", conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", ogrenciId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                bunifuDataGridView1.DataSource = dt;
            }
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            using (SQLiteCommand cmd = new SQLiteCommand(
       "SELECT Sinav1, Sinav2, Proje FROM Notlar WHERE OgrenciId=@id;", conn))

            {
                conn.Open();
                cmd.Parameters.AddWithValue("@id", ogrenciId);

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        bunifuCircleProgress1.Value = 0;
                        return;
                    }

                    int s1 = Convert.ToInt32(r["Sinav1"]);
                    int s2 = Convert.ToInt32(r["Sinav2"]);
                    int p = Convert.ToInt32(r["Proje"]);

                    int ort = (s1 + s2 + p) / 3;
                    bunifuCircleProgress1.Value = Math.Max(0, Math.Min(100, ort));

                    chart1.Series["Ortalama"].Points.Clear();
                    chart1.Series["Ortalama"].Points.AddXY("Ortalama", ort);
                }
            }

            clear();

        }
        #endregion

        #region ekle
        private void btnEkle_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txt1Sınav.Text) || string.IsNullOrWhiteSpace(txt2Sınav.Text) || string.IsNullOrWhiteSpace(txtProje.Text))

            {
                MessageBox.Show("Tüm alanları doldurun");
                return;
            }

            if (!int.TryParse(txtId.Text, out int ogrenciId))
            {
                MessageBox.Show("Geçerli bir ID giriniz");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            using (SQLiteCommand cmd = new SQLiteCommand(@" INSERT INTO Notlar (OgrenciId, Sinav1, Sinav2, Proje)  VALUES (@id,@s1,@s2,@p);", conn))

            {
                cmd.Parameters.AddWithValue("@id", ogrenciId);
                cmd.Parameters.AddWithValue("@s1", int.Parse(txt1Sınav.Text));
                cmd.Parameters.AddWithValue("@s2", int.Parse(txt2Sınav.Text));
                cmd.Parameters.AddWithValue("@p", int.Parse(txtProje.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Notlar eklendi.");
            clear();
        }


        #endregion

        #region güncelle
        private void btnGuncelle_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Öğrenci ID giriniz");
                return;
            }

            if (!int.TryParse(txtId.Text, out int ogrenciId))
            {
                MessageBox.Show("Geçerli bir ID giriniz");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt1Sınav.Text) || string.IsNullOrWhiteSpace(txt2Sınav.Text) || string.IsNullOrWhiteSpace(txtProje.Text))

            {
                MessageBox.Show("Tüm not alanlarını doldurun");
                return;
            }
            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            using (SQLiteCommand cmd = new SQLiteCommand(@" UPDATE Notlar SET Sinav1=@s1, Sinav2=@s2, Proje=@p   WHERE OgrenciId=@id;", conn))

            {
                cmd.Parameters.AddWithValue("@id", ogrenciId);
                cmd.Parameters.AddWithValue("@s1", int.Parse(txt1Sınav.Text));
                cmd.Parameters.AddWithValue("@s2", int.Parse(txt2Sınav.Text));
                cmd.Parameters.AddWithValue("@p", int.Parse(txtProje.Text));

                conn.Open();
                int etkilenen = cmd.ExecuteNonQuery();

                MessageBox.Show(etkilenen > 0 ? "Notlar güncellendi." : "Bu ID için not bulunamadı.");
            }

            clear();
        }
        #endregion

        #region sil
        private void btnSil_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Öğrenci ID giriniz");
                return;
            }

            if (!int.TryParse(txtId.Text, out int ogrenciId))
            {
                MessageBox.Show("Geçerli bir ID giriniz");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            using (SQLiteCommand cmd = new SQLiteCommand(
                "DELETE FROM Notlar WHERE OgrenciId=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", ogrenciId);

                conn.Open();
                int etkilenen = cmd.ExecuteNonQuery();

                MessageBox.Show(etkilenen > 0 ? "Notlar silindi." : "Bu ID için not kaydı yok.");
            }
            clear();
        }
        #endregion
    }
}

