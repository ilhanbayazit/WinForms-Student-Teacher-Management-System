using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisualProje.Sınav_Çalışması.Çalışma2;
using VisualProje.Sınav_Çalışması.Çalışma3;

namespace VisualProje
{
    internal static class Program
    {
      //  string connStr = @"Data Source=C:\Users\Lenovo\source\repos\VisualProje\UniObsDb.db";

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Test1());
        }
    }
}
