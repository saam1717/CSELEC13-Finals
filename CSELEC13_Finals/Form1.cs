using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSELEC13_Finals
{
    public partial class Form1 : Form
    {
        UIControl.SysUC system = new UIControl.SysUC();
        UIControl.AppsUC installed_apps = new UIControl.AppsUC();
        UIControl.category.TimeLangUC timelang = new UIControl.category.TimeLangUC();
        UIControl.category.GameModeUC gamemode = new UIControl.category.GameModeUC();
        UIControl.category.AccessibilityUC accessibility = new UIControl.category.AccessibilityUC();

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void FirstLayerDisplayBtn_Click(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(installed_apps);
            installed_apps.Dock = DockStyle.Fill;
        }

        private void CategorySystemBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(system);
            system.Dock = DockStyle.Fill;
        }

        private void TimeLangBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(timelang);
            timelang.Dock = DockStyle.Fill;
        }

        private void GameModeBtn_Click(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(gamemode);
            gamemode.Dock = DockStyle.Fill;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(accessibility);
            accessibility.Dock = DockStyle.Fill;
        }
    }
}
