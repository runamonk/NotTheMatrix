namespace NotTheMatrix
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            string arg = args.Length > 0 ? args[0].ToLower() : string.Empty;
            var settings = Settings.Load();

            if (arg.StartsWith("/p"))
            {
                // windows passes the preview window as "/p 1234" or "/p:1234", bare "/p" is a test window
                string handle = arg.Length > 3 ? arg.Substring(3) : args.Length > 1 ? args[1] : string.Empty;
                long.TryParse(handle, out long hwnd);
                Application.Run(new NotTheMatrix("preview", settings, new IntPtr(hwnd)));
            }
            else
            if (arg == "/s")
            {
                Application.Run(new NotTheMatrix("fullscreen", settings));
            }
            else
            if (arg == string.Empty || arg.StartsWith("/c"))
            {
                // "/c" is the Settings button, no args is a double click on the .scr
                // follow the system light/dark theme, still marked experimental in .NET 9
#pragma warning disable WFO5001
                Application.SetColorMode(SystemColorMode.System);
#pragma warning restore WFO5001
                Application.Run(new SettingsForm(settings));
            }
        }
    }
}