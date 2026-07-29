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
    public partial class AppsUC : UserControl
    {
        utility.PaintUtility paint_util = new utility.PaintUtility(); // this
        
        public AppsUC()
        {
            InitializeComponent();
            InstalledAppsBtn.Paint += installedAppsBtn_Paint; // this
            AdvancedAppsBtn.Paint += AdvancedAppsBtn_Paint; // this
            DefaultAppsBtn.Paint += DefaultAppsBtn_Paint;
            ActionsBtn.Paint += ActionsBtn_Paint;
            OfflineMapsBtn.Paint += OfflineMapsBtn_Paint;
            AppsForWebsitesBtn.Paint += AppsForWebsitesBtn_Paint;
            VideoPlaybackBtn.Paint += VidePlaybackBtn_Paint;
            StartupBtn.Paint += StartupBtn_Paint;
            ResumeBtn.Paint += ResumeBtn_Paint;
        }


        // call it
        private void installedAppsBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Installed Apps", "Uninstall and manage apps on your PC");
        }

        private void AdvancedAppsBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Advanced App Settings", "Choose where to get apps, archive apps, uninstall updates");
        }
        private void DefaultAppsBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Default apps", "Defaults for file and link types, other defaults");
        }
        private void ActionsBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Actions", "Windows can recommend actions from these apps");
        }
        private void OfflineMapsBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Offline maps", "Downloads, storage location, map updates");
        }
        private void AppsForWebsitesBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Apps for websites", "Websites that can open in an app instead of a browser");
        }
        private void VidePlaybackBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Video playback", "Video adjustments, HDR streaming, battery options");
        }
        private void StartupBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Startup", "Apps that start automatically when you sign in");
        }
        private void ResumeBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Resume", "Continue work accross devices");
        }
    }
}
