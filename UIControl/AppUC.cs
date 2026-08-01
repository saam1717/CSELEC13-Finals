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
    public partial class AppUC : UserControl
    {
        private bool Filipino = false;
        public AppUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;

            appsLabel.Text = filipino ? "Mga Apps" : "Apps";

            SecondLayerInstalledAppsBtn.Text = filipino
                ? "   \U0001F4CB   Mga Naka-install na App\r\n           I-uninstall at pamahalaan ang mga app sa iyong PC"
                : "   \U0001F4CB   Installed apps\r\n           Uninstall and manage apps on your PC";

            SecondLayerAdvancedBtn.Text = filipino
                ? "   \u2699\uFE0F   Advanced na Setting ng App\r\n           Piliin kung saan kukuha ng app, i-archive ang app," +
                  " i-uninstall ang update"
                : "   \u2699\uFE0F   Advanced app settings\r\n           Choose where to get apps, archive apps," +
                  " uninstall updates";

            SecondLayerDefaultBtn.Text = filipino
                ? "   \U0001FA9F   Mga Default na App\r\n           Default para sa file at link types, iba pang default" +
                  "\r\n"
                : "   \U0001FA9F   Default apps\r\n           Defaults for file and link types, other defaults" +
                  "\r\n";

            SecondLayerActionsBtn.Text = filipino
                ? "   \u2728   Mga Aksyon\r\n           Maaaring magrekomenda ang Windows ng mga aksyon mula sa mga app na ito."
                : "   \u2728   Actions\r\n           Windows can recommend actions from these apps.";

            SecondLayerOfflineBtn.Text = filipino
                ? "   \U0001F5FA\uFE0F   Offline na Mapa\r\n           Mga download, lokasyon ng storage, update ng mapa"
                : "   \U0001F5FA\uFE0F   Offline maps\r\n           Downloads, storage location, map updates";

            SecondLayerAppsWebBtn.Text = filipino
                ? "   \u2197\uFE0F   Mga App para sa Website\r\n         Mga website na maaaring buksan sa app sa halip na browser"
                : "   \u2197\uFE0F   Apps for websites\r\n         Websites that can open in an app instead of a" +
                  " browser";

            SecondLayerVideoBtn.Text = filipino
                ? "   \U0001F4F9 Video Playback\r\n         Mga pagsasaayos ng video, HDR streaming, opsyon sa baterya"
                : "   \U0001F4F9 Video playback\r\n         Video adjustments, HDR streaming, battery options";

            SecondLayerStartupBtn.Text = filipino
                ? "   \u2B06\uFE0F   Startup\r\n        Mga app na awtomatikong nagsisimula kapag nag-sign in ka"
                : "   \u2B06\uFE0F   Startup\r\n        Apps that start automatically when you sign in";

            SecondLayerResumeBtn.Text = filipino
                ? " \U0001F4F1 Resume\r\n       Ituloy ang trabaho sa iba't ibang device"
                : " \U0001F4F1 Resume\r\n       Continue work across devices";
        }
    }
}
