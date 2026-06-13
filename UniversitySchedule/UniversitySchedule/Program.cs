using System;
using System.Windows.Forms;
using UniversitySchedule.Forms;

namespace UniversitySchedule
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
