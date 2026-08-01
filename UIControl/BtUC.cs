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
    public partial class BtUC : UserControl
    {
        private bool Filipino = false;
        public BtUC()
        {
            InitializeComponent();
        }

        public void SetLanguage(bool filipino)
        {
            Filipino = filipino;

            bluetoothLabel.Text = filipino ? "Bluetooth at mga Device" : "Bluetooth and Devices";

            SecondLayerDevicesBtn.Text = filipino
                ? "   \r\n   \U0001F4BB   Mga Device\r\n           Bluetooth, printer, mouse                      " +
                  "                                                                            \r\n \r" +
                  "\n"
                : "   \r\n   \U0001F4BB   Devices\r\n           Bluetooth, printers, mouse                      " +
                  "                                                                            \r\n \r" +
                  "\n";

            SecondLayerPrintersBtn.Text = filipino
                ? "   \U0001F5A8\uFE0F   Mga Printer at Scanner\r\n           Mga printer, scanner, mga downloadable na printer add-in"
                : "   \U0001F5A8\uFE0F   Printers and Scanners\r\n           Printers, scanners, downloadable printer add-ins";

            SecondLayerMobileBtn.Text = filipino
                ? "   \U0001F4F1   Mga Mobile Device\r\n           I-link ang iyong Android o iPhone"
                : "   \U0001F4F1   Mobile Devices\r\n           Link your Android or iPhone";

            SecondLayerCamerasBtn.Text = filipino
                ? "   \U0001F4F7   Mga Camera\r\n           Pamahalaan ang mga camera, kumonekta ng bagong camera"
                : "   \U0001F4F7   Cameras\r\n           Manage cameras, connect a new camera";

            SecondLayerMouseBtn.Text = filipino
                ? "   \U0001F5B1\uFE0F   Mouse\r\n           Bilis ng cursor, pangunahing button, pag-scroll"
                : "   \U0001F5B1\uFE0F   Mouse\r\n           Cursor speed, primary button, scrolling";

            SecondLayerKeyboardBtn.Text = filipino
                ? "   \u2328\uFE0F   Keyboard\r\n           Pag-type, autocorrect, touch keyboard"
                : "   \u2328\uFE0F   Keyboard\r\n           Typing, autocorrect, touch keyboard";

            SecondLayerPenWindowsBtn.Text = filipino
                ? "   \U0001F58B\uFE0F   Pen at Windows Ink\r\n           Mga shortcut ng pen, visual effects, sulat-kamay"
                : "   \U0001F58B\uFE0F   Pen and Windows Ink\r\n           Pen shortcuts, visual effects, handwriting";

            SecondLayerAutoplayBtn.Text = filipino
                ? "   \u25B6\uFE0F    Autoplay\r\n          Baguhin ang default na tugon para sa media at device"
                : "   \u25B6\uFE0F    Autoplay\r\n          Change default responses for media and devices";

            SecondLayerUsbBtn.Text = filipino
                ? "  \U0001F50C   USB\r\n          Koneksyon ng USB at mga setting ng notification"
                : "  \U0001F50C   USB\r\n          USB connection and notification settings";
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BluetoohFlowLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
