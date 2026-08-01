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
    public partial class NetUC : UserControl
    {
        private bool isFilipino = false;

        public NetUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            isFilipino = filipino;

            networkLabel.Text = filipino ? "Network at Internet" : "Network and Internet";
            ethernetLabel.Text = filipino ? "Ethernet" : "Ethernet";
            connectedLabel.Text = filipino ? "Nakakonekta" : "Connected";
            publicNetworkTxt.Text = filipino ? "Pampublikong Network" : "Public Network";
            propertiesLabel.Text = filipino ? "Mga Katangian" : "Properties";

            SecondLayerEthernetBtn.Text = filipino
                ? "   \U0001F310   Ethernet\r\n           Pagpapatunay, IP, mga setting ng DNS, metered network\r\n"
                : "   \U0001F310   Ethernet\r\n           Authentication, IP, DNS settings, metered network\r\n";

            SecondLayerVPNBtn.Text = filipino
                ? "   \U0001F6E1\uFE0F   VPN\r\n           Magdagdag, kumonekta, pamahalaan ang mga virtual private network"
                : "   \U0001F6E1\uFE0F   VPN\r\n           Add, connect, manage virtual private networks";

            SecondLayerAirplaneBtn.Text = filipino
                ? "   \u2708\uFE0F   Mode ng Eroplano\r\n           Ihinto ang wireless na komunikasyon"
                : "   \u2708\uFE0F   Airplane Mode\r\n           Stop wireless communication";

            SecondLayerProxyBtn.Text = filipino
                ? "   \U0001F517   Proxy   \r\n           I-set up ang proxy server para sa Wi-Fi o Ethernet"
                : "   \U0001F517   Proxy   \r\n           Set up a proxy server for Wi-Fi or Ethernet";

            SecondLayerDialBtn.Text = filipino
                ? "   \u260E\uFE0F   Dial-up\r\n           I-set up ang dial-up internet connection"
                : "   \u260E\uFE0F   Dial-up\r\n           Set up a dial-up internet connection";

            SecondLayerAdvancedBtn.Text = filipino
                ? "   \U0001F4FA   Mga Advanced na Setting ng Network\r\n           Mga adapter, pagbabahagi, DNS"
                : "   \U0001F4FA   Advanced network settings\r\n           Adapters, sharing, DNS";
        }
    }
}