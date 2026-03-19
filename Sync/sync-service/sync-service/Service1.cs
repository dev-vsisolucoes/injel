using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.IO;
using Vsi.Sync.Custom;

namespace sync_service
{
    public partial class Service1 : ServiceBase
    {
        private Timer timer1;

        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                StreamWriter vWriter = new StreamWriter(@"c:\temp\log.txt", true);

                vWriter.WriteLine("Servico Iniciado: " + DateTime.Now.ToString());
                vWriter.Flush();
                vWriter.Close();
            }
            catch (Exception e)
            {

            }

            timer1 = new System.Threading.Timer(new TimerCallback(timer1_Tick), null, 0, 60000 * 5);
        }

        protected override void OnStop()
        {
            try
            {
                StreamWriter vWriter = new StreamWriter(@"c:\temp\log.txt", true);

                vWriter.WriteLine("Servico Parado: " + DateTime.Now.ToString());
                vWriter.Flush();
                vWriter.Close();
            }
            catch (Exception e)
            {
                
            }
        }
        private void timer1_Tick(object sender)
        {
            try
            {
                StreamWriter vWriter = new StreamWriter(@"c:\temp\log.txt", true);
                vWriter.WriteLine("Servico Rodando: " + DateTime.Now.ToString());
                vWriter.Flush();
                vWriter.Close();
            }
            catch (Exception e)
            {
                
            }

            Worker worker = Worker.GetInstance();
            if (worker != null)
            {
                worker.Run();
            }
        }
    }
}
