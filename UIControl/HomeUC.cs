using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSELEC13_Finals.UIControl
{
    public partial class HomeUC : UserControl
    {
        private bool Filipino = false;

        public HomeUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;

            homeLabel.Text = filipino ? "Home" : "Home";
            windows11Label.Text = filipino ? "Windows 11" : "Windows 11";
            renameLabel.Text = filipino ? "Palitan ang Pangalan" : "Rename";

            ethernetLabel.Text = filipino ? "Ethernet" : "Ethernet";
            connectedLabel.Text = filipino ? "Nakakonekta" : "Connected";

            windowsLabel.Text = filipino ? "Windows Update" : "Windows Update";
            updateCheckLabel.Text = filipino ? "Huling sinuri: 4 na oras ang nakalipas" : "Last checked: 4 hours ago";

            microsoftLabel.Text = filipino ? "Nasa Microsoft account na ang lahat" : "It's all here with Microsoft account";
            microsoftDesc.Text = filipino ? "Mag-sign in para ikonekta ang Microsoft apps sa device mo"
                : "Sign in to connect your favorite Microsoft apps to your device";
            SignInBtn.Text = filipino ? "Mag-sign in" : "Sign in";

            personalizeLabel.Text = filipino ? "I-personalize ang iyong device" : "Personalize your device";
            colorModeBtn.Text = filipino ? "Mode ng Kulay" : "Color Mode";

            recommendedLabel.Text = filipino ? "Mga Inirerekomendang Setting" : "Recommended settings";
            recommendedDesc.Text = filipino ? "Kamakailan at karaniwang ginagamit na setting" : "Recent and commonly used settings";
            installedAppsBtn.Text = filipino ? "Mga Naka-install na App" : "Installed apps";
            powerBtn.Text = filipino ? "Power at Baterya" : "Power and battery";
            mousePointerBtn.Text = filipino ? "Mouse Pointer at Touch" : "Mouse pointer and touch";

            getHelpLabel.Text = filipino ? "Humingi ng Tulong" : "Get help";
            giveFeedbackLabel.Text = filipino ? "Magbigay ng Feedback" : "Give feedback";

            int selectedIndex = colorComboBox.SelectedIndex; 

            colorComboBox.Items.Clear();
            if (filipino)
            {
                colorComboBox.Items.Add("Liwanag");
                colorComboBox.Items.Add("Dilim");

                colorComboBox.SelectedIndex = 0;
            }
            else
            {
                colorComboBox.Items.Add("Light");
                colorComboBox.Items.Add("Dark");
            }

            if (selectedIndex >= 0)
            {
                colorComboBox.SelectedIndex = selectedIndex;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void homeLabel_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ethernetLabel_Click(object sender, EventArgs e)
        {

        }

        private void connectedLabel_Click(object sender, EventArgs e)
        {

        }

        private void windowsLabel_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void microsoftLabel_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void SignInBtn_Click(object sender, EventArgs e)
        {

        }

        private void recommendedLabel_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void personalizeLabel_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}