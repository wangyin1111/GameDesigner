namespace HttpFileServer
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(params string[] args)
        {
            var path = string.Empty;
            if (args != null && args.Length > 0)
                path = args[0];
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(path));
        }
    }
}