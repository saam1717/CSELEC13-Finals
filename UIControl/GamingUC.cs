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
    public partial class GamingUC : UserControl
    {
        private bool Filipino = false;

        public GamingUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;


            SecondLayerXboxBtn.Text = filipino
                ? "   \u274E  Xbox mode\r\n          I-enable, mga hint sa accessibility control"
                : "   \u274E  Xbox mode\r\n          Enable, accessibility control hints";

            SecondLayerGamebarBtn.Text = filipino
                ? "   \U0001F3AE  Game Bar\r\n          Mga shortcut ng controller at keyboard\r\n"
                : "   \U0001F3AE  Game Bar\r\n          Controller and keyboard shortcuts\r\n";

            SecondLayerCapturesBtn.Text = filipino
                ? "   \U0001F3A5 Mga Capture\r\n         Lokasyon ng pag-save, mga kagustuhan sa pagre-record\r\n"
                : "   \U0001F3A5 Captures\r\n         Save location, recording preferences\r\n";

            SecondLayerGamemodeBtn.Text = filipino
                ? "   \U0001F680 Game Mode\r\n         I-optimize ang iyong PC para sa paglalaro"
                : "   \U0001F680 Game Mode\r\n         Optimize your PC for play";
        }
    }
}
 
   
