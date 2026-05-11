using System.Reflection;

namespace TaskManager.Extensions
{
    public static class ControlsExtension
    {

        public static void EnableDoubleBuffering(this Control control)
        {
            try
            {
                var prop = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                prop?.SetValue(control, true);
            }
            catch { }
        }
    }
}
