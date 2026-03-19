using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using Vsi.Sync.Custom;

namespace Vsi.Sync.UI
{
    public partial class MainUI : Form
    {
        private Worker worker;
        public MainUI()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            worker = Worker.GetInstance();

            this.Visible = false;
            this.ShowInTaskbar = false;
            this.WindowState = FormWindowState.Minimized;
            this.Text = worker.AppName;

            notifyIcon1.Text = worker.AppName;
            notifyIcon1.Visible = true;
        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notifyIcon1.Visible = false;

            Environment.Exit(0);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(worker.About);
        }

        private void viewLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(worker.LogFileName);
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //this.Visible = true;
            //this.WindowState = FormWindowState.Normal;
            //this.BringToFront();
            //this.Focus();
        }

        private void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            abrirToolStripMenuItem.PerformClick();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;

            this.Visible = false;
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            new ImportUI().Show();
        }
    }
}