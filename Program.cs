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
            ResourceProvider.SetLanguage("en");
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}