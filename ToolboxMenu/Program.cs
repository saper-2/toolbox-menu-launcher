using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Xml;

namespace ToolboxMenu
{
    static class Program
    {

        
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // started from taskbar Jump List: ToolboxMenu.exe --run KEY
            if (args.Length >= 2 && string.Equals(args[0], ConfigLoader.RunSwitch, StringComparison.OrdinalIgnoreCase))
            {
                JumpListManager.RunFromCommandLine(args[1]);
                return;
            }
            Application.Run(new Form1());
        }
    }
}
