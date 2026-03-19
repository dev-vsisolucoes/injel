using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using Vsi.Sync.Custom;
using System.Threading;

namespace Vsi.Sync.UI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

#if !DEBUG

            String appName = Application.ProductName;

            bool createdNew;

            Mutex mutex = new Mutex(true, appName, out createdNew);

            if (!createdNew)
            {
                return;
            }
            
#else
            System.Threading.Timer timer1 = new System.Threading.Timer(new TimerCallback(timer1_Tick), null, 0, 60000 * 5);
#endif

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainUI());
        }

        private static void timer1_Tick(object sender)
        {
            Worker worker = Worker.GetInstance();
            if (worker != null)
            {
                worker.Run();
            }
        }
    }
}
