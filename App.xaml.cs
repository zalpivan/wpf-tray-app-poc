using System;
using System.Windows;
using System.Windows.Forms;
using Application = System.Windows.Application;

namespace TrayApp
{
    public partial class App : Application
    {
        private NotifyIcon? _notifyIcon;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _notifyIcon = new NotifyIcon
            {
                Icon = new System.Drawing.Icon("Resources/Icons/launchpad.ico"),
                Visible = true,
                Text = "Launchpad"
            };

            var contextMenu = new ContextMenuStrip();

            var hostItem = new ToolStripMenuItem("V12345 - Running")
            {
                Image = Image.FromFile("Resources/Images/computer.png"),
                Enabled = false
            };

            var vpnItem = new ToolStripMenuItem("VPN: Connected")
            {
                Image = Image.FromFile("Resources/Images/vpn.png"),
                Enabled = false                                  
            };

            var sentryItem = new ToolStripMenuItem("SentryBay: Protected")
            {
                Image = Image.FromFile("Resources/Images/security.png"),
                Enabled = false
            };

            contextMenu.Items.Add(hostItem);
            contextMenu.Items.Add(vpnItem);
            contextMenu.Items.Add(sentryItem);
            contextMenu.Items.Add(new ToolStripSeparator());

            contextMenu.Items.Add("Stop vPAW", null, OnAction1);
            contextMenu.Items.Add("Restart vPAW", null, OnAction2);
            contextMenu.Items.Add(new ToolStripSeparator());

            contextMenu.Items.Add("Full Screen", null, OnAction1);
            contextMenu.Items.Add("Multi Screen", null, OnAction2);
            contextMenu.Items.Add(new ToolStripSeparator());
            
            contextMenu.Items.Add("Large Window", null, OnAction1);
            contextMenu.Items.Add("Medium Window", null, OnAction2);
            contextMenu.Items.Add("Small Window", null, OnAction2);
            contextMenu.Items.Add(new ToolStripSeparator());
            
            contextMenu.Items.Add("Exit", null, OnExit);

            _notifyIcon.ContextMenuStrip = contextMenu;
        }

        private void OnAction1(object? sender, EventArgs e)
        {
            System.Windows.MessageBox.Show("Action 1 executed");
        }

        private void OnAction2(object? sender, EventArgs e)
        {
            System.Windows.MessageBox.Show("Action 2 executed");
        }

        private void OnExit(object? sender, EventArgs e)
        {
            _notifyIcon!.Visible = false;
            _notifyIcon.Dispose();
            Shutdown();
        }
    }
}
