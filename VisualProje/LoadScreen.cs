using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisualProje
{
    public partial class LoadScreen : Form
    {
        public LoadScreen()
        {
            InitializeComponent();
        }

        private void LoadScreen_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }


        bool loginAcildi = false;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (loginAcildi) return;

            if (progressbar.Value < 100)
            {
                progressbar.Value += 4;
                return;
            }

            loginAcildi = true;
            timer1.Stop();

            var login = new LoginPage();
            login.Show();
            this.Hide();
        }







        //private void timer1_Tick(object sender, EventArgs e)
        //{

        //    if (progressbar.Value != 100)
        //    {
        //        progressbar.Value += 5;
        //    }



        //    if (progressbar.Value == 100)
        //    {

        //        loginPage1.Show();
        //        this.Hide();
        //    }

        //}


    }
}
