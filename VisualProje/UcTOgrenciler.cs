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
    public partial class UcTOgrenciler : UserControl
    {
        public UcTOgrenciler()
        {
            InitializeComponent();
        }
        #region db bağlantı
        string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db";
        #endregion

        void clear()
        {
            lblHarf.Text = string.Empty;
            lblNot.Text= string.Empty;
        }
        #region HArfnotu metot
        string Harfnotu (double ort)
        {   
            if (ort > 90) return "AA";
            if (ort > 85) return "BA";
            if (ort > 80) return "BB";
            if (ort > 75) return "CB";
            if (ort > 70) return "CC";
            if (ort > 65) return "DC";
            if (ort > 60) return "DD";
            if (ort > 50) return "FD";
            return "FF";
        }
        #endregion

        #region Öğrenci kartı 
        private void bunifuButton21_Click(object sender, EventArgs e)
        {
            clear();

            int Id = int.Parse(bunifuTextBox1.Text);

            using (SQLiteConnection conn = new SQLiteConnection(connStr))
            {
                conn.Open();

                string sql = @"select Name,Mail from Users where Id =@id ;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", Id);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblName.Text = reader["Name"].ToString();
                            lblMail.Text = reader["Mail"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Lütfen Geçerli Bir ID giriniz", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                string sql2 = @"select Sinav1,Sinav2,Proje from Notlar where OgrenciId =@id ; ";

                using (SQLiteCommand cmd2 = new SQLiteCommand(sql2, conn))
                {
                    cmd2.Parameters.AddWithValue("@id", Id);

                    using (SQLiteDataReader reader = cmd2.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int s1 = Convert.ToInt32(reader["Sinav1"]);
                            int s2 = Convert.ToInt32(reader["Sinav2"]);
                            int p = Convert.ToInt32(reader["Proje"]);

                            double ort = (s1 + s2 + p) / 3;
                            lblNot.Text = ort.ToString();

                            lblHarf.Text = Harfnotu(ort);


                        }
                        else { MessageBox.Show("Bu Öğrenciye Henüz Not Girişi Yapılmamış", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
                        
                    }
                }
            }

        }
        #endregion

        #region yanlış
        private void label2_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
