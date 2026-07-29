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
    public partial class TimeLangUC : UserControl
    {
        utility.PaintUtility paint_util = new utility.PaintUtility();
        public TimeLangUC()
        {
            InitializeComponent();
            DateTimeBtn.Paint += DateTimeBtn_Paint;
            LangRegBtn.Paint += LangRegBtn_Paint;
            TypingBtn.Paint += TypingBtn_Paint;
            SpeechBtn.Paint += SpeechBtn_Paint;

        }

        private void DateTimeBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Date & Time", "Time zones, automatic clock settings, calendar display");
        }
        private void LangRegBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Language & Region", "Windows display language, preferred languages, regional formats");
        }
        private void TypingBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Typing", "Touch keyboard, text suggestions, preferences");
        }
        private void SpeechBtn_Paint(object sender, PaintEventArgs e)
        {
            paint_util.DrawButtonWithSubtext(e.Graphics, (Button)sender, "Speech", "Speech language, speech recognition microphone setup, voices");
        }
    }
}
