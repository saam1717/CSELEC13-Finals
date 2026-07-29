using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSELEC13_Finals
{
    public partial class Form1 : Form
    {
        UIControl.SysUC system = new UIControl.SysUC();
        UIControl.AppsUC installed_apps = new UIControl.AppsUC();

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

        }



        private void Form1_Load(object sender, EventArgs e)
        {

            //FirstLayerDisplayBtn.Text = "Display\n Monitors, brightness, night light, display profile";
            //FirstLayerDisplayBtn.TextAlign = ContentAlignment.MiddleLeft;
      
            //FirstLayerSoundBtn.Text = "Sound\n Volume levels, output, input, sound devices";
            //FirstLayerSoundBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerNotificationsBtn.Text = "Notifications\n Alert from apps and systems, do not disturb";
            //FirstLayerNotificationsBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerFocusBtn.Text = "Focus\n Reduce distractions";
            //FirstLayerFocusBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerPowerBtn.Text = "Power and Battery\n Screen and sleep, battery usage, power mode, energy saver";
            //FirstLayerPowerBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerStorageBtn.Text = "Storage\n Storage space, drives, configuration rules";
            //FirstLayerStorageBtn.TextAlign = ContentAlignment.MiddleLeft;

            //button7.Text = "Nearby sharing\n Discoverability, received files location";
            //button7.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerMultitaskingBtn.Text = "Multitasking\n Snap windows, desktops, task switching";
            //FirstLayerMultitaskingBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerDevelopersBtn.Text = "For developers\n These settings are intended for development use only";
            //FirstLayerDevelopersBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerActivationBtn.Text = "Activation\n Activation state, subscriptions, product key";
            //FirstLayerActivationBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerTroubleshootBtn.Text = "Troubleshoot\n Recommended troubleshooters, preferences, history";
            //FirstLayerTroubleshootBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerRecoveryBtn.Text = "Recovery\n Reset, advanced startup, go back";
            //FirstLayerRecoveryBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerProjectingBtn.Text = "Projecting to this PC\n Permissions, pairing PIN, discoverability";
            //FirstLayerProjectingBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerRemoteBtn.Text = "Remote Desktop\n Remote Desktop users, connection permissions";
            //FirstLayerRemoteBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerClipboardBtn.Text = "Clipboard\n Cut and copy history, sync, clear";
            //FirstLayerClipboardBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerSystemCompBtn.Text = "System Components\n Manage system components that are preinstalled on Windows";
            //FirstLayerSystemCompBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerAICompBtn.Text = "AI Components\n View AI Components that are installed on your PC";
            //FirstLayerAICompBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerOptionalBtn.Text = "Optional features\n Extra functionality for your device";
            //FirstLayerOptionalBtn.TextAlign = ContentAlignment.MiddleLeft;

            //FirstLayerAboutBtn.Text = "About\n Device specifications, rename PC, Windows Specifications ";
            //FirstLayerAboutBtn.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void FirstLayerDisplayBtn_Click(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(installed_apps);
            installed_apps.Dock = DockStyle.Fill;
        }

        private void CategorySystemBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(system);
            system.Dock = DockStyle.Fill;
        }
    }
}
