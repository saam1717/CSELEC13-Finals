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
    public partial class AccessibilityUC : UserControl
    {
        utility.PaintUtility paint_util = new utility.PaintUtility();
        public AccessibilityUC()
        {
            InitializeComponent();
            //vision
            TextSizeBtn.Paint += TextSizeBtn_Paint;
            VisualEffectsBtn.Paint += VisualEffectsBtn_Paint;
            MousePtrTouchBtn.Paint += MousePtrTouchBtn_Paint;
            TextCursorBtn.Paint += TextCursorBtn_Paint;
            MagnifierBtn.Paint += MagnifierBtn_Paint;
            ColorFiltersBtn.Paint += ColorFiltersBtn_Paint;
            ScreenTintBtn.Paint += ScreenTintBtn_Paint;
            ContrastThemesBtn.Paint += ContrastThemesBtn_Paint;
            NarratorBtn.Paint += NarratorBtn_Paint;

            // hearing
            AudioBtn.Paint += AudioBtn_Paint;
            HearingDevicesBtn.Paint += HearingDevicesBtn_Paint;
            CaptionsBtn.Paint += CaptionsBtn_Paint;

            // interaction
            SpeechBtn.Paint += SpeechBtn_Paint;
            KeyboardBtn.Paint += KeyboardBtn_Paint;
            MouseBtn.Paint += MouseBtn_Paint;
            EyeControlBtn.Paint += EyeControlBtn_Paint;

        }

        // vision
        private void TextSizeBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Text Size", "Text Size that appears throughout Windows and your apps");
        }
        private void VisualEffectsBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Visual effects", "Scroll bars, transparency, animations, notification timeout");
        }
        private void MousePtrTouchBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Mouse pointer and touch", "Mouse pointer color, size");
        }
        private void TextCursorBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Text cursor", "Appearance and thickness, text color indicator");
        }
        private void MagnifierBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Magnifier", "Magnifier reading, zoom increment");
        }
        private void ColorFiltersBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Color filters", "Colorblindness, grayscale, inverted");
        }
        private void ScreenTintBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Screen tint", "Add a subtle color overlay to make your screen more comfortable to view");
        }
        private void ContrastThemesBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Contrast themes", "Color themes for low vision, light sensitivity");
        }
        private void NarratorBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Narrator", "Voice, verbosity, keyboard, braille");
        }

        //hearing
        private void AudioBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Audio", "Mono audio, audio notifications");
        }
        private void HearingDevicesBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Hearing devices", "Presets, environment sound control, audio routing");
        }
        private void CaptionsBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Captions", "Styles, live captions");
        }

        // interactions
        private void SpeechBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Speech", "Voice access, voice typing");
        }
        private void KeyboardBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Keyboard", "Sticky, Filter, and Toggle keys, on-screen keyboard");
        }
        private void MouseBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Mouse", "Mouse keys, speed, acceleration");
        }
        private void EyeControlBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Eye Control", "Eye tracker, text-to-speech");
        }
    }
}
