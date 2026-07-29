using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSELEC13_Finals.UIControl.category
{
    public partial class GameModeUC : UserControl
    {
        utility.PaintUtility paint_util = new utility.PaintUtility();
        public GameModeUC()
        {
            InitializeComponent();
            XboxModeBtn.Paint += XboxModeBtn_Paint;
            GameBarBtn.Paint += GameBarBtn_Paint;
            CapturesBtn.Paint += CapturesBtn_Paint;
            GameModeInternalBtn.Paint += GameModeInternalBtn_Paint;
        }

        private void XboxModeBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Xbox mode", "Enable, accessibility control hints");
        }
        private void GameBarBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Game Bar", "Controller and keyboard shortcuts");
        }
        private void CapturesBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Captures", "Save location, recording preferences");
        }
        private void GameModeInternalBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "GameMode", "Optimize your PC for play");
        }
    }
}
