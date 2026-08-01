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
    public partial class SysUC : UserControl
    {
        private bool Filipino = false;
        public SysUC()
        {
            InitializeComponent();


        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;

            systemLabel.Text = filipino ? "Sistema" : "System";
            windowsTextLabel.Text = filipino ? "Windows 11 " : "Windows 11 ";
            renameLabel.Text = filipino ? "Palitan ang Pangalan" : "Rename";
            microsoftLabel.Text = filipino ? "Microsoft 365" : "Microsoft 365";
            benefitLabel.Text = filipino ? "Tingnan mga Benepisyo" : "View benefits";
            windowsLabel.Text = filipino ? "Windows Update" : "Windows Update";
            checkedLabel.Text = filipino ? "Huling sinuri: 4 na oras ang nakalipas" : "Last checked: 4 hours ago";
  

            SecondLayerDisplayBtn.Text = filipino
                ? "   \U0001F4BB   Display\n           Mga monitor, liwanag, night light, display profile"
                : "   \U0001F4BB   Display\n           Monitors, brightness, night light, display profile";

            SecondLayerSoundBtn.Text = filipino
                ? "   \U0001F50A   Tunog\r\n           Antas ng volume, output, input, mga sound device"
                : "   \U0001F50A   Sound\r\n           Volume levels, output, input, sound devices";

            SecondLayerNotificationsBtn.Text = filipino
                ? "   \U0001F514   Mga Notification\r\n           Mga alerto mula sa app at system, huwag istorbohin"
                : "   \U0001F514   Notifications\r\n           Alerts from apps and system, do not disturb";

            SecondLayerFocusBtn.Text = filipino
                ? "   \U0001F300   Focus\r\n           Bawasan ang mga distraksyon"
                : "   \U0001F300   Focus\r\n           Reduce distractions";

            SecondLayerPowerBtn.Text = filipino
                ? "   \u23FB    Power at Baterya\r\n           Screen at sleep, paggamit ng baterya, power mode, energy saver"
                : "   \u23FB    Power and Battery\r\n           Screen and sleep, battery usage, power mode, energy saver";

            SecondLayerStorageBtn.Text = filipino
                ? "   \U0001F4BE   Storage\r\n           Espasyo ng storage, mga drive, configuration rules"
                : "   \U0001F4BE   Storage\r\n           Storage space, drives, configuration rules";

            SecondLayerNearbyBtn.Text = filipino
                ? "   \U0001F4E4   Nearby Sharing\r\n           Discoverability, lokasyon ng mga natanggap na file"
                : "   \U0001F4E4   Nearby Sharing\r\n           Discoverability, received files location";

            SecondLayerMultitaskingBtn.Text = filipino
                ? "   \U0001F5C2\uFE0F   Multitasking           \r\n           Snap windows, mga desktop, task switching"
                : "   \U0001F5C2\uFE0F   Multitasking           \r\n           Snap windows, desktops, task switching";

            SecondLayerAdvancedBtn.Text = filipino
                ? "   \U0001F6E0\uFE0F   Advanced\r\n           Ang mga setting na ito ay para lamang sa paggamit sa pag-develop"
                : "   \U0001F6E0\uFE0F   Advanced\r\n           These settings are intended for development use only";

            SecondLayerActivationBtn.Text = filipino
                ? "   \u2705   Activation\r\n           Katayuan ng activation, mga subscription, product key"
                : "   \u2705   Activation\r\n           Activation state, subscriptions, product key";

            SecondLayerTroubleshootBtn.Text = filipino
                ? "   \U0001F527   Troubleshoot\r\n           Mga inirerekomendang troubleshooter, kagustuhan, kasaysayan"
                : "   \U0001F527   Troubleshoot\r\n           Recommended troubleshooters, preferences, history";

            SecondLayerRecoveryBtn.Text = filipino
                ? "   \u21A9\uFE0F    Recovery\r\n          I-reset, advanced startup, bumalik"
                : "   \u21A9\uFE0F    Recovery\r\n          Reset, advanced startup, go back";

            SecondLayerProjectingBtn.Text = filipino
                ? "  \U0001F5A5\uFE0F   Nagpo-project sa PC na ito\r\n          Mga pahintulot, pairing PIN, discoverability"
                : "  \U0001F5A5\uFE0F   Projecting to this PC\r\n          Permissions, pairing PIN, discoverability";

            SecondLayerRemoteBtn.Text = filipino
                ? "  \U0001F500   Remote Desktop\r\n          Mga user ng Remote Desktop, mga pahintulot sa koneksyon"
                : "  \U0001F500   Remote Desktop\r\n          Remote Desktop users, connection permissions";

            SecondLayerClipboardBtn.Text = filipino
                ? "   \U0001F4CB  Clipboard\r\n          Kasaysayan ng cut at copy, sync, i-clear"
                : "   \U0001F4CB  Clipboard\r\n          Cut and copy history, sync, clear";

            SecondLayerSystemCompBtn.Text = filipino
                ? "   \u2699\uFE0F  Mga Bahagi ng System\r\n          Pamahalaan ang mga bahagi ng system na paunang naka-install sa Windows"
                : "   \u2699\uFE0F  System Components\r\n          Manage system components that are preinstalled on Windows";

            SecondLayerAICompBtn.Text = filipino
                ? "   \u2728 Mga Bahagi ng AI\r\n         Tingnan ang mga bahagi ng AI na naka-install sa iyong PC"
                : "   \u2728 AI Components\r\n         View AI Components that are installed on your PC";

            SecondLayerOptionalBtn.Text = filipino
                ? "   \u2795 Opsyonal na mga Feature\r\n         Karagdagang functionality para sa iyong device"
                : "   \u2795 Optional Features\r\n         Extra functionality for your device";

            SecondLayerAboutBtn.Text = filipino
                ? "   \u2139\uFE0F Tungkol Dito\r\n         Mga detalye ng device, palitan ang pangalan ng PC, Windows Specifications"
                : "   \u2139\uFE0F About\r\n         Device specifications, rename PC, Windows Specifications";
        }

        private void SecondLayerDevelopersBtn_Click(object sender, EventArgs e)
        {

        }

        private void SystemFlowLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SecondLayerDisplayBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerSoundBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerNotificationsBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerFocusBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerPowerBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerStorageBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerNearbyBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerMultitaskingBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerActivationBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerTroubleshootBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerRecoveryBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerProjectingBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerRemoteBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerClipboardBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerSystemCompBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerAICompBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerOptionalBtn_Click(object sender, EventArgs e)
        {

        }

        private void SecondLayerAboutBtn_Click(object sender, EventArgs e)
        {

        }

        private void SystemPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void renameLabel_Click(object sender, EventArgs e)
        {

        }

        private void checkedLabel_Click(object sender, EventArgs e)
        {

        }

        private void windowsUpdateIcon_Click(object sender, EventArgs e)
        {

        }

        private void windowsLabel_Click(object sender, EventArgs e)
        {

        }

        private void microsoftLogo_Click(object sender, EventArgs e)
        {

        }

        private void benefitLabel_Click(object sender, EventArgs e)
        {

        }

        private void microsoftLabel_Click(object sender, EventArgs e)
        {

        }

        private void ownerLabel_Click(object sender, EventArgs e)
        {

        }

        private void windowsTextLabel_Click(object sender, EventArgs e)
        {

        }

        private void windowsIcon_Click(object sender, EventArgs e)
        {

        }

        private void systemLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
