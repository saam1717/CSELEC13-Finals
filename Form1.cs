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
            LoadUserControls();
            this.Load += Form1_Load;

        }

        private void LoadUserControls()
        {
            system = new UIControl.SysUC();
            bluetooth = new UIControl.BtUC();
            network = new UIControl.NetUC();
            personalization = new UIControl.PersonaUC();
            home = new UIControl.HomeUC();
            app = new UIControl.AppUC();
            accessibility = new UIControl.AccessibilityUC();
            gaming = new UIControl.GamingUC();
            time = new UIControl.TimeLangUC();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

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

            FirstLayerSystemBtn.FlatStyle = FlatStyle.Flat;
            FirstLayerSystemBtn.FlatAppearance.BorderSize = 2;   // thickness
            FirstLayerSystemBtn.FlatAppearance.BorderColor = Color.Blue;
        }

        private void CategoryBluetoothBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(bluetooth);
            system.Dock = DockStyle.Fill;
        }

        private void CategoryNetworkBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(network);
            system.Dock = DockStyle.Fill;
        }

        private void CategoryPersonalizationBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(personalization);
            system.Dock = DockStyle.Fill;
        }

        private void FirstLayerHomeBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(home);
            system.Dock = DockStyle.Fill;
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

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            string culture;
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    culture = "en";
                    break;
                case 1:
                    culture = "fil";
                    break;
                default:
                    culture = "en";
                    break;
            }

            Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(culture);
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(culture);

            this.Controls.Clear();
            InitializeComponent();
            LoadUserControls(); // <-- rebuild UserControls under the new culture
        }
    }
}
