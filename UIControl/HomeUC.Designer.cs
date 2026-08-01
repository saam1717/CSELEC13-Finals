namespace CSELEC13_Finals.UIControl
{
    partial class HomeUC
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeUC));
            this.homePanel = new System.Windows.Forms.Panel();
            this.renameLabel = new System.Windows.Forms.Label();
            this.giveFeedbackLabel = new System.Windows.Forms.Label();
            this.feedbackIcon = new System.Windows.Forms.Button();
            this.getHelpLabel = new System.Windows.Forms.Label();
            this.helpIcon = new System.Windows.Forms.Button();
            this.updateCheckLabel = new System.Windows.Forms.Label();
            this.windowsUpdateIcon = new System.Windows.Forms.Button();
            this.windowsLabel = new System.Windows.Forms.Label();
            this.ethernetIcon = new System.Windows.Forms.Button();
            this.connectedLabel = new System.Windows.Forms.Label();
            this.ethernetLabel = new System.Windows.Forms.Label();
            this.recommendedPanel = new System.Windows.Forms.Panel();
            this.installedAppsBtn = new System.Windows.Forms.Button();
            this.powerBtn = new System.Windows.Forms.Button();
            this.mousePointerBtn = new System.Windows.Forms.Button();
            this.recommendedDesc = new System.Windows.Forms.Label();
            this.recommendedLabel = new System.Windows.Forms.Label();
            this.personalizePanel = new System.Windows.Forms.Panel();
            this.colorComboBox = new System.Windows.Forms.ComboBox();
            this.colorModeBtn = new System.Windows.Forms.Button();
            this.winIcon6 = new System.Windows.Forms.Button();
            this.winIcon5 = new System.Windows.Forms.Button();
            this.winIcon4 = new System.Windows.Forms.Button();
            this.winIcon2 = new System.Windows.Forms.Button();
            this.winIcon3 = new System.Windows.Forms.Button();
            this.winIcon1 = new System.Windows.Forms.Button();
            this.personalizeLabel = new System.Windows.Forms.Label();
            this.ownerPCLabel = new System.Windows.Forms.Label();
            this.windows11Label = new System.Windows.Forms.Label();
            this.windows11Icon = new System.Windows.Forms.Button();
            this.microsoftPanel = new System.Windows.Forms.Panel();
            this.SignInBtn = new System.Windows.Forms.Button();
            this.microsoftApps = new System.Windows.Forms.Button();
            this.microsoftDesc = new System.Windows.Forms.Label();
            this.microsoftIcon = new System.Windows.Forms.Button();
            this.microsoftLabel = new System.Windows.Forms.Label();
            this.homeLabel = new System.Windows.Forms.Label();
            this.homePanel.SuspendLayout();
            this.recommendedPanel.SuspendLayout();
            this.personalizePanel.SuspendLayout();
            this.microsoftPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // homePanel
            // 
            resources.ApplyResources(this.homePanel, "homePanel");
            this.homePanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.homePanel.Controls.Add(this.renameLabel);
            this.homePanel.Controls.Add(this.giveFeedbackLabel);
            this.homePanel.Controls.Add(this.feedbackIcon);
            this.homePanel.Controls.Add(this.getHelpLabel);
            this.homePanel.Controls.Add(this.helpIcon);
            this.homePanel.Controls.Add(this.updateCheckLabel);
            this.homePanel.Controls.Add(this.windowsUpdateIcon);
            this.homePanel.Controls.Add(this.windowsLabel);
            this.homePanel.Controls.Add(this.ethernetIcon);
            this.homePanel.Controls.Add(this.connectedLabel);
            this.homePanel.Controls.Add(this.ethernetLabel);
            this.homePanel.Controls.Add(this.recommendedPanel);
            this.homePanel.Controls.Add(this.personalizePanel);
            this.homePanel.Controls.Add(this.ownerPCLabel);
            this.homePanel.Controls.Add(this.windows11Label);
            this.homePanel.Controls.Add(this.windows11Icon);
            this.homePanel.Controls.Add(this.microsoftPanel);
            this.homePanel.Controls.Add(this.homeLabel);
            this.homePanel.Name = "homePanel";
            this.homePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // renameLabel
            // 
            resources.ApplyResources(this.renameLabel, "renameLabel");
            this.renameLabel.ForeColor = System.Drawing.Color.MediumBlue;
            this.renameLabel.Name = "renameLabel";
            // 
            // giveFeedbackLabel
            // 
            resources.ApplyResources(this.giveFeedbackLabel, "giveFeedbackLabel");
            this.giveFeedbackLabel.ForeColor = System.Drawing.Color.MediumBlue;
            this.giveFeedbackLabel.Name = "giveFeedbackLabel";
            // 
            // feedbackIcon
            // 
            this.feedbackIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.feedbackIcon;
            resources.ApplyResources(this.feedbackIcon, "feedbackIcon");
            this.feedbackIcon.FlatAppearance.BorderSize = 0;
            this.feedbackIcon.Name = "feedbackIcon";
            this.feedbackIcon.UseVisualStyleBackColor = true;
            // 
            // getHelpLabel
            // 
            resources.ApplyResources(this.getHelpLabel, "getHelpLabel");
            this.getHelpLabel.ForeColor = System.Drawing.Color.MediumBlue;
            this.getHelpLabel.Name = "getHelpLabel";
            // 
            // helpIcon
            // 
            this.helpIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.gethelpIcon;
            resources.ApplyResources(this.helpIcon, "helpIcon");
            this.helpIcon.FlatAppearance.BorderSize = 0;
            this.helpIcon.Name = "helpIcon";
            this.helpIcon.UseVisualStyleBackColor = true;
            // 
            // updateCheckLabel
            // 
            resources.ApplyResources(this.updateCheckLabel, "updateCheckLabel");
            this.updateCheckLabel.Name = "updateCheckLabel";
            this.updateCheckLabel.Click += new System.EventHandler(this.label3_Click);
            // 
            // windowsUpdateIcon
            // 
            this.windowsUpdateIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.WindoewsUpdateIcon;
            resources.ApplyResources(this.windowsUpdateIcon, "windowsUpdateIcon");
            this.windowsUpdateIcon.FlatAppearance.BorderSize = 0;
            this.windowsUpdateIcon.Name = "windowsUpdateIcon";
            this.windowsUpdateIcon.UseVisualStyleBackColor = true;
            this.windowsUpdateIcon.Click += new System.EventHandler(this.button3_Click);
            // 
            // windowsLabel
            // 
            resources.ApplyResources(this.windowsLabel, "windowsLabel");
            this.windowsLabel.Name = "windowsLabel";
            this.windowsLabel.Click += new System.EventHandler(this.windowsLabel_Click);
            // 
            // ethernetIcon
            // 
            this.ethernetIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.EthernetIcon;
            resources.ApplyResources(this.ethernetIcon, "ethernetIcon");
            this.ethernetIcon.FlatAppearance.BorderSize = 0;
            this.ethernetIcon.Name = "ethernetIcon";
            this.ethernetIcon.UseVisualStyleBackColor = true;
            this.ethernetIcon.Click += new System.EventHandler(this.button2_Click);
            // 
            // connectedLabel
            // 
            resources.ApplyResources(this.connectedLabel, "connectedLabel");
            this.connectedLabel.Name = "connectedLabel";
            this.connectedLabel.Click += new System.EventHandler(this.connectedLabel_Click);
            // 
            // ethernetLabel
            // 
            resources.ApplyResources(this.ethernetLabel, "ethernetLabel");
            this.ethernetLabel.Name = "ethernetLabel";
            this.ethernetLabel.Click += new System.EventHandler(this.ethernetLabel_Click);
            // 
            // recommendedPanel
            // 
            this.recommendedPanel.BackColor = System.Drawing.Color.White;
            this.recommendedPanel.Controls.Add(this.installedAppsBtn);
            this.recommendedPanel.Controls.Add(this.powerBtn);
            this.recommendedPanel.Controls.Add(this.mousePointerBtn);
            this.recommendedPanel.Controls.Add(this.recommendedDesc);
            this.recommendedPanel.Controls.Add(this.recommendedLabel);
            resources.ApplyResources(this.recommendedPanel, "recommendedPanel");
            this.recommendedPanel.Name = "recommendedPanel";
            this.recommendedPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // installedAppsBtn
            // 
            resources.ApplyResources(this.installedAppsBtn, "installedAppsBtn");
            this.installedAppsBtn.Name = "installedAppsBtn";
            this.installedAppsBtn.UseVisualStyleBackColor = true;
            this.installedAppsBtn.Click += new System.EventHandler(this.button7_Click);
            // 
            // powerBtn
            // 
            resources.ApplyResources(this.powerBtn, "powerBtn");
            this.powerBtn.Name = "powerBtn";
            this.powerBtn.UseVisualStyleBackColor = true;
            this.powerBtn.Click += new System.EventHandler(this.button6_Click);
            // 
            // mousePointerBtn
            // 
            resources.ApplyResources(this.mousePointerBtn, "mousePointerBtn");
            this.mousePointerBtn.Name = "mousePointerBtn";
            this.mousePointerBtn.UseVisualStyleBackColor = true;
            this.mousePointerBtn.Click += new System.EventHandler(this.button9_Click);
            // 
            // recommendedDesc
            // 
            resources.ApplyResources(this.recommendedDesc, "recommendedDesc");
            this.recommendedDesc.Name = "recommendedDesc";
            this.recommendedDesc.Click += new System.EventHandler(this.label5_Click);
            // 
            // recommendedLabel
            // 
            resources.ApplyResources(this.recommendedLabel, "recommendedLabel");
            this.recommendedLabel.Name = "recommendedLabel";
            this.recommendedLabel.Click += new System.EventHandler(this.recommendedLabel_Click);
            // 
            // personalizePanel
            // 
            this.personalizePanel.BackColor = System.Drawing.Color.White;
            this.personalizePanel.Controls.Add(this.colorComboBox);
            this.personalizePanel.Controls.Add(this.colorModeBtn);
            this.personalizePanel.Controls.Add(this.winIcon6);
            this.personalizePanel.Controls.Add(this.winIcon5);
            this.personalizePanel.Controls.Add(this.winIcon4);
            this.personalizePanel.Controls.Add(this.winIcon2);
            this.personalizePanel.Controls.Add(this.winIcon3);
            this.personalizePanel.Controls.Add(this.winIcon1);
            this.personalizePanel.Controls.Add(this.personalizeLabel);
            resources.ApplyResources(this.personalizePanel, "personalizePanel");
            this.personalizePanel.Name = "personalizePanel";
            this.personalizePanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // colorComboBox
            // 
            resources.ApplyResources(this.colorComboBox, "colorComboBox");
            this.colorComboBox.FormattingEnabled = true;
            this.colorComboBox.Items.AddRange(new object[] {
            resources.GetString("colorComboBox.Items"),
            resources.GetString("colorComboBox.Items1")});
            this.colorComboBox.Name = "colorComboBox";
            // 
            // colorModeBtn
            // 
            resources.ApplyResources(this.colorModeBtn, "colorModeBtn");
            this.colorModeBtn.Name = "colorModeBtn";
            this.colorModeBtn.UseVisualStyleBackColor = true;
            // 
            // winIcon6
            // 
            this.winIcon6.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.wallpaperIcon6;
            resources.ApplyResources(this.winIcon6, "winIcon6");
            this.winIcon6.Name = "winIcon6";
            this.winIcon6.UseVisualStyleBackColor = true;
            // 
            // winIcon5
            // 
            this.winIcon5.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.wallpaperIcon5;
            resources.ApplyResources(this.winIcon5, "winIcon5");
            this.winIcon5.Name = "winIcon5";
            this.winIcon5.UseVisualStyleBackColor = true;
            this.winIcon5.Click += new System.EventHandler(this.button13_Click);
            // 
            // winIcon4
            // 
            this.winIcon4.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.wallpaperIcon4;
            resources.ApplyResources(this.winIcon4, "winIcon4");
            this.winIcon4.Name = "winIcon4";
            this.winIcon4.UseVisualStyleBackColor = true;
            this.winIcon4.Click += new System.EventHandler(this.button12_Click);
            // 
            // winIcon2
            // 
            this.winIcon2.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.wallpaperIcon2;
            resources.ApplyResources(this.winIcon2, "winIcon2");
            this.winIcon2.Name = "winIcon2";
            this.winIcon2.UseVisualStyleBackColor = true;
            this.winIcon2.Click += new System.EventHandler(this.button11_Click);
            // 
            // winIcon3
            // 
            this.winIcon3.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.wallpaperIcon3;
            resources.ApplyResources(this.winIcon3, "winIcon3");
            this.winIcon3.Name = "winIcon3";
            this.winIcon3.UseVisualStyleBackColor = true;
            this.winIcon3.Click += new System.EventHandler(this.button10_Click);
            // 
            // winIcon1
            // 
            this.winIcon1.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.wallpaperIcon1;
            resources.ApplyResources(this.winIcon1, "winIcon1");
            this.winIcon1.Name = "winIcon1";
            this.winIcon1.UseVisualStyleBackColor = true;
            this.winIcon1.Click += new System.EventHandler(this.button8_Click);
            // 
            // personalizeLabel
            // 
            resources.ApplyResources(this.personalizeLabel, "personalizeLabel");
            this.personalizeLabel.Name = "personalizeLabel";
            this.personalizeLabel.Click += new System.EventHandler(this.personalizeLabel_Click);
            // 
            // ownerPCLabel
            // 
            resources.ApplyResources(this.ownerPCLabel, "ownerPCLabel");
            this.ownerPCLabel.Name = "ownerPCLabel";
            this.ownerPCLabel.Click += new System.EventHandler(this.label2_Click);
            // 
            // windows11Label
            // 
            resources.ApplyResources(this.windows11Label, "windows11Label");
            this.windows11Label.Name = "windows11Label";
            this.windows11Label.Click += new System.EventHandler(this.label1_Click);
            // 
            // windows11Icon
            // 
            this.windows11Icon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.WindowsHomeIcon;
            resources.ApplyResources(this.windows11Icon, "windows11Icon");
            this.windows11Icon.Name = "windows11Icon";
            this.windows11Icon.UseVisualStyleBackColor = true;
            this.windows11Icon.Click += new System.EventHandler(this.button1_Click);
            // 
            // microsoftPanel
            // 
            this.microsoftPanel.BackColor = System.Drawing.Color.White;
            this.microsoftPanel.Controls.Add(this.SignInBtn);
            this.microsoftPanel.Controls.Add(this.microsoftApps);
            this.microsoftPanel.Controls.Add(this.microsoftDesc);
            this.microsoftPanel.Controls.Add(this.microsoftIcon);
            this.microsoftPanel.Controls.Add(this.microsoftLabel);
            resources.ApplyResources(this.microsoftPanel, "microsoftPanel");
            this.microsoftPanel.Name = "microsoftPanel";
            this.microsoftPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // SignInBtn
            // 
            resources.ApplyResources(this.SignInBtn, "SignInBtn");
            this.SignInBtn.Name = "SignInBtn";
            this.SignInBtn.UseVisualStyleBackColor = true;
            this.SignInBtn.Click += new System.EventHandler(this.SignInBtn_Click);
            // 
            // microsoftApps
            // 
            this.microsoftApps.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.MicrosoftSelectionIcon;
            resources.ApplyResources(this.microsoftApps, "microsoftApps");
            this.microsoftApps.FlatAppearance.BorderSize = 0;
            this.microsoftApps.Name = "microsoftApps";
            this.microsoftApps.UseVisualStyleBackColor = true;
            this.microsoftApps.Click += new System.EventHandler(this.button5_Click);
            // 
            // microsoftDesc
            // 
            resources.ApplyResources(this.microsoftDesc, "microsoftDesc");
            this.microsoftDesc.Name = "microsoftDesc";
            this.microsoftDesc.Click += new System.EventHandler(this.label4_Click);
            // 
            // microsoftIcon
            // 
            this.microsoftIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.MicrosoftIcon;
            resources.ApplyResources(this.microsoftIcon, "microsoftIcon");
            this.microsoftIcon.Name = "microsoftIcon";
            this.microsoftIcon.UseVisualStyleBackColor = true;
            this.microsoftIcon.Click += new System.EventHandler(this.button4_Click);
            // 
            // microsoftLabel
            // 
            resources.ApplyResources(this.microsoftLabel, "microsoftLabel");
            this.microsoftLabel.Name = "microsoftLabel";
            this.microsoftLabel.Click += new System.EventHandler(this.microsoftLabel_Click);
            // 
            // homeLabel
            // 
            resources.ApplyResources(this.homeLabel, "homeLabel");
            this.homeLabel.Name = "homeLabel";
            this.homeLabel.Click += new System.EventHandler(this.homeLabel_Click);
            // 
            // HomeUC
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.homePanel);
            this.Name = "HomeUC";
            this.homePanel.ResumeLayout(false);
            this.homePanel.PerformLayout();
            this.recommendedPanel.ResumeLayout(false);
            this.recommendedPanel.PerformLayout();
            this.personalizePanel.ResumeLayout(false);
            this.personalizePanel.PerformLayout();
            this.microsoftPanel.ResumeLayout(false);
            this.microsoftPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel homePanel;
        private System.Windows.Forms.Panel microsoftPanel;
        private System.Windows.Forms.Label homeLabel;
        private System.Windows.Forms.Button windows11Icon;
        private System.Windows.Forms.Label ownerPCLabel;
        private System.Windows.Forms.Label windows11Label;
        private System.Windows.Forms.Label ethernetLabel;
        private System.Windows.Forms.Panel recommendedPanel;
        private System.Windows.Forms.Panel personalizePanel;
        private System.Windows.Forms.Button ethernetIcon;
        private System.Windows.Forms.Label connectedLabel;
        private System.Windows.Forms.Label windowsLabel;
        private System.Windows.Forms.Button windowsUpdateIcon;
        private System.Windows.Forms.Label updateCheckLabel;
        private System.Windows.Forms.Button microsoftIcon;
        private System.Windows.Forms.Label microsoftLabel;
        private System.Windows.Forms.Label microsoftDesc;
        private System.Windows.Forms.Button microsoftApps;
        private System.Windows.Forms.Button SignInBtn;
        private System.Windows.Forms.Label recommendedDesc;
        private System.Windows.Forms.Label recommendedLabel;
        private System.Windows.Forms.Button mousePointerBtn;
        private System.Windows.Forms.Button installedAppsBtn;
        private System.Windows.Forms.Button powerBtn;
        private System.Windows.Forms.Label personalizeLabel;
        private System.Windows.Forms.Button winIcon1;
        private System.Windows.Forms.Button winIcon5;
        private System.Windows.Forms.Button winIcon4;
        private System.Windows.Forms.Button winIcon2;
        private System.Windows.Forms.Button winIcon3;
        private System.Windows.Forms.Button winIcon6;
        private System.Windows.Forms.Button colorModeBtn;
        private System.Windows.Forms.ComboBox colorComboBox;
        private System.Windows.Forms.Button helpIcon;
        private System.Windows.Forms.Button feedbackIcon;
        private System.Windows.Forms.Label getHelpLabel;
        private System.Windows.Forms.Label giveFeedbackLabel;
        private System.Windows.Forms.Label renameLabel;
    }
}
