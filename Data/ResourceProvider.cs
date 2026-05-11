using System;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;
using System.Text;

namespace TaskManager.Data
{
    public static class ResourceProvider
    {
        private static readonly ResourceManager rm = new ("TaskManager.MainForm", typeof(Program).Assembly);


        public static void SetLanguage(string cultureCode)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture;
        }

        public static string GetString(string key)
        {
            return rm.GetString(key) ?? string.Empty;
        }
    }
}
