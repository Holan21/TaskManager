using System.Diagnostics;
using System.Globalization;
using System.Text;
using TaskManager.Data;

namespace TaskManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ResourceProvider.SetLanguage("ne");
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}