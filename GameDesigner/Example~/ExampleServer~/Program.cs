using System;
using System.Threading;
using System.Windows.Forms;
using System.Threading.Tasks;
using Net;
using Net.Share;
using Net.Event;
using Net.Config;
using Net.System;
using Example2;

namespace ExampleServer
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        //[STAThread]
        static void Main(string[] args)
        {
            App.Setup();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 0)
            {
                Application.Run(new Form3());
                return;
            }
            if (args[0] == "Example1")
            {
                Application.Run(new Form1());
            }
            else if (args[0] == "Example2")
            {
                Application.Run(new Form2());
            }
            else if (args[0] == "Example3")
            {
                Application.Run(new Form3());
            }
            else if (args[0] == "Example4")
            {
                Application.Run(new Form4());
            }
        }
    }
}
