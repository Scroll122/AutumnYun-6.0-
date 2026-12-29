using System;
using System.Windows.Forms;

namespace AutumnYun
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Game());
        }
    }
}
