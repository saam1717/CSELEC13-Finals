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
    public partial class TimeLangUC : UserControl
    {

        private bool Filipino = false;


        public TimeLangUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;

            timeandlanguageLabel.Text = filipino ? "Oras at Wika" : "Time and Language";

            timezoneLabel.Text = filipino ? " Zonang Oras" : " Time zone";
            regionLabel.Text = filipino ? "Rehiyon" : "Region";
            dateLabel.Text = filipino ? "Sabado, Augusto 1, 2026" : "Saturday, August 1, 2026";
       

            SecondLayerDateTimetBtn.Text = filipino
                ? "   \U0001F552  Petsa at Oras\r\n          Mga time zone, awtomatikong setting ng orasan, calendar di" +
                  "splay"
                : "   \U0001F552  Date and time\r\n          Time zones, automatic clock settings, calendar di" +
                  "splay";

            SecondLayerLanguageRegionBtn.Text = filipino
                ? "   \U0001F30D  Wika at Rehiyon\r\n          Wika ng display ng Windows, mga ginustong wika, regional na format"
                : "   \U0001F30D  Language and region\r\n          Windows display language, preferred languag" +
                  "es, regional formats";

            SecondLayerTypingBtn.Text = filipino
                ? "   \u2328\uFE0F  Pag-type\r\n          Touch keyboard, mga suhestyon sa text, kagustuhan"
                : "   \u2328\uFE0F  Typing\r\n          Touch keyboard, text suggestions, preferences";

            SecondLayerSpeechBtn.Text = filipino
                ? "   \U0001F5E3\uFE0F  Pagsasalita\r\n          Wika ng pagsasalita, setup ng mikropono para sa speech recognition, mga boses"
                : "   \U0001F5E3\uFE0F  Speech\r\n          Speech language, speech recognition microphone setup, v" +
                  "oices";

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }
    }
}
