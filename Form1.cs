using CSELEC13_Finals.UIControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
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
        UIControl.BtUC bluetooth = new UIControl.BtUC();
        UIControl.NetUC network = new UIControl.NetUC();
        UIControl.PersonaUC personalization = new UIControl.PersonaUC();
        UIControl.HomeUC home = new UIControl.HomeUC();
        UIControl.AppUC app = new UIControl.AppUC();
        UIControl.AccessibilityUC accessibility = new UIControl.AccessibilityUC();
        UIControl.GamingUC gaming = new UIControl.GamingUC();
        UIControl.TimeLangUC time = new UIControl.TimeLangUC();


        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

        }



        private void Form1_Load(object sender, EventArgs e)
        {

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
            mainPanel.Controls.Add(app);
            app.Dock = DockStyle.Fill;
        }

        private void CategoryPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CategorySystemBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(system);
            system.Dock = DockStyle.Fill;
        }

        private void CategoryBluetoothBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(bluetooth);
            bluetooth.Dock = DockStyle.Fill;
        }

        private void CategoryNetworkBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(network);
            network.Dock = DockStyle.Fill;
        }

        private void CategoryPersonalizationBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(personalization);
            personalization.Dock = DockStyle.Fill;
        }

        private void FirstLayerHomeBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(home);
            home.Dock = DockStyle.Fill;

            // keep Home in sync in case the language was changed while another page was active
            home.SetLanguage(globalizationComboBox.SelectedIndex == 1);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(accessibility);
            accessibility.Dock = DockStyle.Fill;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(gaming);
            gaming.Dock = DockStyle.Fill;
        }

        private void settingsPicturebox_Click(object sender, EventArgs e)
        {

        }

        private void FirstLayerTimeBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(time);
            time.Dock = DockStyle.Fill;
        }

        private void globalizationComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool filipino = globalizationComboBox.SelectedIndex == 1;


            // Labels

            settingsLabel.Text = filipino ? "Mga Setting" : "Settings";
            localAccountName.Text = filipino ? "Lokal na Account" : "Local Account";



            // First Layer
            settingsLabel.Text = filipino ? "Mga Setting" : "Settings";
            localAccountName.Text = filipino ? "Lokal na Account" : "Local Account";

            FirstLayerSystemBtn.Text = "        " + (filipino ? "Sistema" : "System");
            FirstLayerBluetoothBtn.Text = "        " + (filipino ? "Bluetooth at mga Device" : "Bluetooth and Devices");
            FirstLayerNetworkBtn.Text = "        " + (filipino ? "Network at Internet" : "Network and Internet");
            FirstLayerPersonalizationBtn.Text = "        " + (filipino ? "Personalisasyon" : "Personalization");
            FirstLayerAppsBtn.Text = "        " + (filipino ? "Mga App" : "Apps");
            FirstLayerAccessibilityBtn.Text = "        " + (filipino ? "Accessibility" : "Accessibility");
            FirstLayerGamingBtn.Text = "        " + (filipino ? "Gaming" : "Gaming");
            FirstLayerTimeBtn.Text = "        " + (filipino ? "Oras at Wika" : "Time and Language");

            // localization to user controls
            home.SetLanguage(filipino);
            system.SetLanguage(filipino);
            bluetooth.SetLanguage(filipino);
            network.SetLanguage(filipino);
            personalization.SetLanguage(filipino);
            app.SetLanguage(filipino);
            time.SetLanguage(filipino);
            accessibility.SetLanguage(filipino);
            gaming.SetLanguage(filipino);
            
        }
    }
}