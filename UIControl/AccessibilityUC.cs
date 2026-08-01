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
    public partial class AccessibilityUC : UserControl
    {
        private bool Filipino = false;
        public AccessibilityUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;

            accessibilityLabel.Text = filipino ? "Accessibility" : "Accessibility";
            accessibilityVisionLabel.Text = filipino ? "Paningin" : "Vision";
            accessibilityHearingLabel.Text = filipino ? "Pandinig" : "Hearing";
            accessibilityInteractionLabel.Text = filipino ? "Interaksyon" : "Interaction";

            accessibilityTextSizeBtn.Text = filipino
                ? "   \U0001F520  Laki ng Text\r\n          Laki ng text na lumalabas sa buong Windows at sa iyong mga ap" +
                  "ps"
                : "   \U0001F520  Text size\r\n          Text size that appears throughout Windows and your ap" +
                  "ps";

            accessibilityVisualEffectsBtn.Text = filipino
                ? "   \u2728   Mga Visual Effect\r\n           Mga scroll bar, transparency, animation, notifica" +
                  "tion timeout"
                : "   \u2728   Visual effects\r\n           Scroll bars, transparency, animations, notifica" +
                  "tion timeout";

            accessibilityMousePointerBtn.Text = filipino
                ? "   \U0001F5B1\uFE0F  Mouse Pointer at Touch\r\n          Kulay at laki ng mouse pointer"
                : "   \U0001F5B1\uFE0F  Mouse pointer and touch\r\n          Mouse pointer color, size";

            accessibilityTextCursorBtn.Text = filipino
                ? "   \U0001F4DD  Text Cursor\r\n          Anyo at kapal, indicator ng text cursor"
                : "   \U0001F4DD  Text cursor\r\n          Appearance and thickness, text cursor indicator";

            accessibilityMagnifierBtn.Text = filipino
                ? "   \U0001F50D Magnifier\r\n         Pagbasa ng magnifier, zoom increment"
                : "   \U0001F50D Magnifier\r\n         Magnifier reading, zoom increment";

            accessibilityColorFiltersBtn.Text = filipino
                ? "   \U0001F3A8  Mga Color Filter\r\n          Mga filter para sa colorblindness, grayscale, inverted"
                : "   \U0001F3A8  Color filters\r\n          Colorblindness filters, grayscale, inverted";

            accessibilityScreenTint.Text = filipino
                ? "   \U0001F324\uFE0F  Screen Tint\r\n          Magdagdag ng banayad na color overlay para mas komportableng tingnan ang iyong screen\r\n"
                : "   \U0001F324\uFE0F  Screen tint\r\n          Add a subtle color overlay to make your screen mor" +
                  "e comfortable to view\r\n";

            accessibilityContrastThemesBtn.Text = filipino
                ? "   \u25D0   Mga Contrast Theme\r\n         Mga color theme para sa mahinang paningin, sensitibo sa liwanag"
                : "   \u25D0   Contrast themes\r\n         Color themes for low vision, light sensitivity";

            accessibilityNarratorBtn.Text = filipino
                ? "   \U0001F5E3\uFE0F   Narrator\r\n           Boses, verbosity, keyboard, braille"
                : "   \U0001F5E3\uFE0F   Narrator\r\n           Voice, verbosity, keyboard, braille";

            accessibilityAudioBtn.Text = filipino
                ? "   \U0001F50A  Audio\r\n          Mono audio, mga notification ng audio"
                : "   \U0001F50A  Audio\r\n          Mono audio, audio notifications";

            accessibilityHearingBtn.Text = filipino
                ? "   \U0001F3A7  Mga Hearing Device\r\n          Mga preset, kontrol sa tunog ng kapaligiran, audio routi" +
                  "ng"
                : "   \U0001F3A7  Hearing devices\r\n          Presets, environment sound control, audio routi" +
                  "ng";

            acessibilityCaptionsBtn.Text = filipino
                ? "   \U0001F4AC  Mga Caption\r\n          Mga estilo, live caption"
                : "   \U0001F4AC  Captions\r\n          Styles, live captions";

            accessibilitySpeechBtn.Text = filipino
                ? "   \U0001F3A4  Pagsasalita\r\n          Voice access, voice typing\r\n"
                : "   \U0001F3A4  Speech\r\n          Voice access, voice typing\r\n";

            accessibilityKeyboardBtn.Text = filipino
                ? "   \u2328\uFE0F  Keyboard\r\n          Sticky, Filter, at Toggle keys, on-screen keyboard"
                : "   \u2328\uFE0F  Keyboard\r\n          Sticky, Filter, and Toggle keys, on-screen keyboard";

            accessibilityMouseBtn.Text = filipino
                ? "   \U0001F5B1\uFE0F  Mouse         \r\n          Mouse keys, bilis, acceleration"
                : "   \U0001F5B1\uFE0F  Mouse         \r\n          Mouse keys, speed, acceleration";

            accessibilityEyeControlBtn.Text = filipino
                ? "   \U0001F441\uFE0F  Kontrol ng Mata\r\n          Eye tracker, text-to-speech"
                : "   \U0001F441\uFE0F  Eye control\r\n          Eye tracker, text-to-speech";
        }
    }
}
