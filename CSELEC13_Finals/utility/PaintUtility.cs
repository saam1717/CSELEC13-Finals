using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSELEC13_Finals.utility
{
    internal class PaintUtility
    {
        public void DrawButtonWithSubtext(Graphics g, Button btn, string mainText, string subText)
        {
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Font mainFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            Font subFont = new Font("Segoe UI", 7.5F, FontStyle.Regular);

            SizeF mainSize = g.MeasureString(mainText, mainFont);
            SizeF subSize = g.MeasureString(subText, subFont);

            float totalHeight = mainSize.Height + subSize.Height;
            float startY = (btn.Height - totalHeight) / 2;

            float leftPadding = 10f; // adjust as needed
            float mainX = leftPadding;
            float subX = leftPadding;

            g.DrawString(mainText, mainFont, Brushes.Black, mainX, startY);
            g.DrawString(subText, subFont, Brushes.Gray, subX, startY + mainSize.Height);
        }
    }
}
