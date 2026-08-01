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
    public partial class PersonaUC : UserControl
    {

        private bool Filipino = false;
        
        public PersonaUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;

            personalizationLabel.Text = filipino ? "Personalisasyon" : "Personalization";
            themeSelectLabel.Text = filipino ? "Pumili ng theme na ilalapat" : "Select a theme to apply";

            FirstLayerBackgroundBtn.Text = filipino
                ? "   \U0001F5BC\uFE0F   Background\r\n           I-personalize ang iyong background gamit ang mga larawan, solid " +
                  "na kulay, slideshow"
                : "   \U0001F5BC\uFE0F   Background\r\n           Personalize your background with pictures, solid " +
                  "colors, slideshow";

            FirstLayerColorsBtn.Text = filipino
                ? "   \U0001F3A8   Mga Kulay\r\n           Accent color, mga epekto ng transparency, dark at light mod" +
                  "e"
                : "   \U0001F3A8   Colors\r\n           Accent color, transparency effects, dark and light mod" +
                  "e";

            SecondLayerThemesBtn.Text = filipino
                ? "   \U0001F58C\uFE0F   Mga Tema\r\n           Magkatugmang background, tunog, at setting ng kulay"
                : "   \U0001F58C\uFE0F   Themes\r\n           Coordinated background, sound and color settings";

            SecondLayerDynamicBtn.Text = filipino
                ? "   \u2600\uFE0F   Dynamic Lighting\r\n           Kontrolin ang mga epekto ng ilaw sa mga suportadong device" +
                  "s"
                : "   \u2600\uFE0F   Dynamic Lighting\r\n           Control lighting effects on supported device" +
                  "s";

            SecondLayerLockBtn.Text = filipino
                ? "   \U0001F512   Lock Screen\r\n           I-personalize ang iyong lock screen"
                : "   \U0001F512   Lock screen\r\n           Personalize your lock screen";

            SecondLayerTextBtn.Text = filipino
                ? "   \u2328\uFE0F   Text Input\r\n           Pag-type, spelling, mga setting ng autocorrect"
                : "   \u2328\uFE0F   Text input\r\n           Typing, spelling, autocorrect settings";

            SecondLayerStartBtn.Text = filipino
                ? "   \U0001F39B\uFE0F   Start\r\n           Mga folder, kamakailang idinagdag na app, mga rekomendasyon"
                : "   \U0001F39B\uFE0F   Start\r\n           Folders, recently added apps, recommendations";

            SecondLayerTaskbarBtn.Text = filipino
                ? "   \U0001F5B2\uFE0F   Taskbar\r\n           Mga item sa taskbar, corner icon, mga behavior ng taskbar"
                : "   \U0001F5B2\uFE0F   Taskbar\r\n           Taskbar items, corner icons, taskbar behaviors";

            SecondLayerFontsBtn.Text = filipino
                ? "   \U0001F524   Mga Font\r\n           Pamahalaan ang mga naka-install na font para sa app at website"
                : "   \U0001F524   Fonts\r\n           Manage installed fonts for apps and websites";

            SecondLayerDeviceUsageBtn.Text = filipino
                ? "   \u2705   Paggamit ng Device\r\n           Kumuha ng mga naka-customize na rekomendasyon at alok"
                : "   \u2705   Device Usage\r\n           Get customized recommendations and offers";
        }
    }
}
 
