namespace CSELEC13_Finals.UIControl
{
    partial class NetUC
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
            this.NetworkPanel = new System.Windows.Forms.Panel();
            this.publicNetworkTxt = new System.Windows.Forms.Label();
            this.propertiesLabel = new System.Windows.Forms.Label();
            this.propertiesIcon = new System.Windows.Forms.Button();
            this.networkIcon = new System.Windows.Forms.Button();
            this.connectedLabel = new System.Windows.Forms.Label();
            this.ethernetLabel = new System.Windows.Forms.Label();
            this.EthernetImageIcon = new System.Windows.Forms.Button();
            this.networkLabel = new System.Windows.Forms.Label();
            this.NetworkFlowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SecondLayerEthernetBtn = new System.Windows.Forms.Button();
            this.SecondLayerVPNBtn = new System.Windows.Forms.Button();
            this.SecondLayerAirplaneBtn = new System.Windows.Forms.Button();
            this.SecondLayerProxyBtn = new System.Windows.Forms.Button();
            this.SecondLayerDialBtn = new System.Windows.Forms.Button();
            this.SecondLayerAdvancedBtn = new System.Windows.Forms.Button();
            this.NetworkPanel.SuspendLayout();
            this.NetworkFlowLayoutPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // NetworkPanel
            // 
            this.NetworkPanel.AutoScroll = true;
            this.NetworkPanel.Controls.Add(this.publicNetworkTxt);
            this.NetworkPanel.Controls.Add(this.propertiesLabel);
            this.NetworkPanel.Controls.Add(this.propertiesIcon);
            this.NetworkPanel.Controls.Add(this.networkIcon);
            this.NetworkPanel.Controls.Add(this.connectedLabel);
            this.NetworkPanel.Controls.Add(this.ethernetLabel);
            this.NetworkPanel.Controls.Add(this.EthernetImageIcon);
            this.NetworkPanel.Controls.Add(this.networkLabel);
            this.NetworkPanel.Controls.Add(this.NetworkFlowLayoutPanel);
            this.NetworkPanel.Location = new System.Drawing.Point(0, 0);
            this.NetworkPanel.Name = "NetworkPanel";
            this.NetworkPanel.Size = new System.Drawing.Size(1635, 1251);
            this.NetworkPanel.TabIndex = 0;
            // 
            // publicNetworkTxt
            // 
            this.publicNetworkTxt.AutoSize = true;
            this.publicNetworkTxt.Font = new System.Drawing.Font("Segoe UI Variable Text Semiligh", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.publicNetworkTxt.Location = new System.Drawing.Point(1425, 246);
            this.publicNetworkTxt.Name = "publicNetworkTxt";
            this.publicNetworkTxt.Size = new System.Drawing.Size(151, 28);
            this.publicNetworkTxt.TabIndex = 29;
            this.publicNetworkTxt.Text = "Public Network";
            // 
            // propertiesLabel
            // 
            this.propertiesLabel.AutoSize = true;
            this.propertiesLabel.Font = new System.Drawing.Font("Segoe UI Variable Display", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.propertiesLabel.Location = new System.Drawing.Point(1424, 199);
            this.propertiesLabel.Name = "propertiesLabel";
            this.propertiesLabel.Size = new System.Drawing.Size(147, 36);
            this.propertiesLabel.TabIndex = 28;
            this.propertiesLabel.Text = "Properties";
            // 
            // propertiesIcon
            // 
            this.propertiesIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.propertiesIcon;
            this.propertiesIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.propertiesIcon.Enabled = false;
            this.propertiesIcon.FlatAppearance.BorderSize = 0;
            this.propertiesIcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.propertiesIcon.Location = new System.Drawing.Point(1353, 204);
            this.propertiesIcon.Name = "propertiesIcon";
            this.propertiesIcon.Size = new System.Drawing.Size(65, 70);
            this.propertiesIcon.TabIndex = 27;
            this.propertiesIcon.UseVisualStyleBackColor = true;
            // 
            // networkIcon
            // 
            this.networkIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.networkIcon;
            this.networkIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.networkIcon.Enabled = false;
            this.networkIcon.FlatAppearance.BorderSize = 0;
            this.networkIcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.networkIcon.Location = new System.Drawing.Point(203, 251);
            this.networkIcon.Name = "networkIcon";
            this.networkIcon.Size = new System.Drawing.Size(50, 55);
            this.networkIcon.TabIndex = 26;
            this.networkIcon.UseVisualStyleBackColor = true;
            // 
            // connectedLabel
            // 
            this.connectedLabel.AutoSize = true;
            this.connectedLabel.Font = new System.Drawing.Font("Segoe UI Variable Text Semiligh", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.connectedLabel.Location = new System.Drawing.Point(259, 263);
            this.connectedLabel.Name = "connectedLabel";
            this.connectedLabel.Size = new System.Drawing.Size(112, 28);
            this.connectedLabel.TabIndex = 25;
            this.connectedLabel.Text = "Connected";
            // 
            // ethernetLabel
            // 
            this.ethernetLabel.AutoSize = true;
            this.ethernetLabel.Font = new System.Drawing.Font("Segoe UI Variable Small Semibol", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ethernetLabel.Location = new System.Drawing.Point(203, 199);
            this.ethernetLabel.Name = "ethernetLabel";
            this.ethernetLabel.Size = new System.Drawing.Size(168, 49);
            this.ethernetLabel.TabIndex = 24;
            this.ethernetLabel.Text = "Ethernet";
            // 
            // EthernetImageIcon
            // 
            this.EthernetImageIcon.BackgroundImage = global::CSELEC13_Finals.Properties.Resources.EthernetIcon;
            this.EthernetImageIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.EthernetImageIcon.Enabled = false;
            this.EthernetImageIcon.FlatAppearance.BorderSize = 0;
            this.EthernetImageIcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EthernetImageIcon.Location = new System.Drawing.Point(15, 145);
            this.EthernetImageIcon.Name = "EthernetImageIcon";
            this.EthernetImageIcon.Size = new System.Drawing.Size(182, 207);
            this.EthernetImageIcon.TabIndex = 23;
            this.EthernetImageIcon.UseVisualStyleBackColor = true;
            // 
            // networkLabel
            // 
            this.networkLabel.AutoSize = true;
            this.networkLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.networkLabel.Location = new System.Drawing.Point(12, 25);
            this.networkLabel.Name = "networkLabel";
            this.networkLabel.Size = new System.Drawing.Size(550, 71);
            this.networkLabel.TabIndex = 22;
            this.networkLabel.Text = "Network and Internet";
            // 
            // NetworkFlowLayoutPanel
            // 
            this.NetworkFlowLayoutPanel.AutoScroll = true;
            this.NetworkFlowLayoutPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.NetworkFlowLayoutPanel.Controls.Add(this.SecondLayerEthernetBtn);
            this.NetworkFlowLayoutPanel.Controls.Add(this.SecondLayerVPNBtn);
            this.NetworkFlowLayoutPanel.Controls.Add(this.SecondLayerAirplaneBtn);
            this.NetworkFlowLayoutPanel.Controls.Add(this.SecondLayerProxyBtn);
            this.NetworkFlowLayoutPanel.Controls.Add(this.SecondLayerDialBtn);
            this.NetworkFlowLayoutPanel.Controls.Add(this.SecondLayerAdvancedBtn);
            this.NetworkFlowLayoutPanel.Location = new System.Drawing.Point(0, 358);
            this.NetworkFlowLayoutPanel.Name = "NetworkFlowLayoutPanel";
            this.NetworkFlowLayoutPanel.Size = new System.Drawing.Size(1635, 896);
            this.NetworkFlowLayoutPanel.TabIndex = 0;
            // 
            // SecondLayerEthernetBtn
            // 
            this.SecondLayerEthernetBtn.BackColor = System.Drawing.Color.White;
            this.SecondLayerEthernetBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.SecondLayerEthernetBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.SecondLayerEthernetBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SecondLayerEthernetBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SecondLayerEthernetBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SecondLayerEthernetBtn.Location = new System.Drawing.Point(3, 3);
            this.SecondLayerEthernetBtn.Name = "SecondLayerEthernetBtn";
            this.SecondLayerEthernetBtn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.SecondLayerEthernetBtn.Size = new System.Drawing.Size(1601, 120);
            this.SecondLayerEthernetBtn.TabIndex = 0;
            this.SecondLayerEthernetBtn.Text = "   🌐   Ethernet\r\n           Authentication, IP, DNS settings, metered network\r\n";
            this.SecondLayerEthernetBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SecondLayerEthernetBtn.UseVisualStyleBackColor = false;
            // 
            // SecondLayerVPNBtn
            // 
            this.SecondLayerVPNBtn.BackColor = System.Drawing.Color.White;
            this.SecondLayerVPNBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.SecondLayerVPNBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.SecondLayerVPNBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SecondLayerVPNBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SecondLayerVPNBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SecondLayerVPNBtn.Location = new System.Drawing.Point(3, 129);
            this.SecondLayerVPNBtn.Name = "SecondLayerVPNBtn";
            this.SecondLayerVPNBtn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.SecondLayerVPNBtn.Size = new System.Drawing.Size(1601, 120);
            this.SecondLayerVPNBtn.TabIndex = 1;
            this.SecondLayerVPNBtn.Text = "   🛡️   VPN\r\n           Add, connect, manage virtual private networks";
            this.SecondLayerVPNBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SecondLayerVPNBtn.UseVisualStyleBackColor = false;
            // 
            // SecondLayerAirplaneBtn
            // 
            this.SecondLayerAirplaneBtn.BackColor = System.Drawing.Color.White;
            this.SecondLayerAirplaneBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.SecondLayerAirplaneBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.SecondLayerAirplaneBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SecondLayerAirplaneBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SecondLayerAirplaneBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SecondLayerAirplaneBtn.Location = new System.Drawing.Point(3, 255);
            this.SecondLayerAirplaneBtn.Name = "SecondLayerAirplaneBtn";
            this.SecondLayerAirplaneBtn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.SecondLayerAirplaneBtn.Size = new System.Drawing.Size(1601, 120);
            this.SecondLayerAirplaneBtn.TabIndex = 2;
            this.SecondLayerAirplaneBtn.Text = "   ✈️   Airplane Mode\r\n           Stop wireless communication";
            this.SecondLayerAirplaneBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SecondLayerAirplaneBtn.UseVisualStyleBackColor = false;
            // 
            // SecondLayerProxyBtn
            // 
            this.SecondLayerProxyBtn.BackColor = System.Drawing.Color.White;
            this.SecondLayerProxyBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.SecondLayerProxyBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.SecondLayerProxyBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SecondLayerProxyBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SecondLayerProxyBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SecondLayerProxyBtn.Location = new System.Drawing.Point(3, 381);
            this.SecondLayerProxyBtn.Name = "SecondLayerProxyBtn";
            this.SecondLayerProxyBtn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.SecondLayerProxyBtn.Size = new System.Drawing.Size(1601, 120);
            this.SecondLayerProxyBtn.TabIndex = 3;
            this.SecondLayerProxyBtn.Text = "   🔗   Proxy   \r\n           Set up a proxy server for Wi-Fi or Ethernet";
            this.SecondLayerProxyBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SecondLayerProxyBtn.UseVisualStyleBackColor = false;
            // 
            // SecondLayerDialBtn
            // 
            this.SecondLayerDialBtn.BackColor = System.Drawing.Color.White;
            this.SecondLayerDialBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.SecondLayerDialBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.SecondLayerDialBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SecondLayerDialBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SecondLayerDialBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SecondLayerDialBtn.Location = new System.Drawing.Point(3, 507);
            this.SecondLayerDialBtn.Name = "SecondLayerDialBtn";
            this.SecondLayerDialBtn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.SecondLayerDialBtn.Size = new System.Drawing.Size(1601, 120);
            this.SecondLayerDialBtn.TabIndex = 4;
            this.SecondLayerDialBtn.Text = "   ☎️   Dial-up\r\n           Set up a dial-up internet connection";
            this.SecondLayerDialBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SecondLayerDialBtn.UseVisualStyleBackColor = false;
            // 
            // SecondLayerAdvancedBtn
            // 
            this.SecondLayerAdvancedBtn.BackColor = System.Drawing.Color.White;
            this.SecondLayerAdvancedBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(225)))), ((int)(((byte)(225)))));
            this.SecondLayerAdvancedBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.SecondLayerAdvancedBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SecondLayerAdvancedBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SecondLayerAdvancedBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.SecondLayerAdvancedBtn.Location = new System.Drawing.Point(3, 633);
            this.SecondLayerAdvancedBtn.Name = "SecondLayerAdvancedBtn";
            this.SecondLayerAdvancedBtn.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.SecondLayerAdvancedBtn.Size = new System.Drawing.Size(1601, 120);
            this.SecondLayerAdvancedBtn.TabIndex = 5;
            this.SecondLayerAdvancedBtn.Text = "   📺   Advanced network settings\r\n           Adapters, sharing, DNS";
            this.SecondLayerAdvancedBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.SecondLayerAdvancedBtn.UseVisualStyleBackColor = false;
            // 
            // NetUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.NetworkPanel);
            this.Name = "NetUC";
            this.Size = new System.Drawing.Size(1635, 1251);
            this.NetworkPanel.ResumeLayout(false);
            this.NetworkPanel.PerformLayout();
            this.NetworkFlowLayoutPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel NetworkPanel;
        private System.Windows.Forms.FlowLayoutPanel NetworkFlowLayoutPanel;
        private System.Windows.Forms.Button SecondLayerEthernetBtn;
        private System.Windows.Forms.Button SecondLayerVPNBtn;
        private System.Windows.Forms.Button SecondLayerAirplaneBtn;
        private System.Windows.Forms.Button SecondLayerProxyBtn;
        private System.Windows.Forms.Button SecondLayerDialBtn;
        private System.Windows.Forms.Button SecondLayerAdvancedBtn;
        private System.Windows.Forms.Label networkLabel;
        private System.Windows.Forms.Button EthernetImageIcon;
        private System.Windows.Forms.Label connectedLabel;
        private System.Windows.Forms.Label ethernetLabel;
        private System.Windows.Forms.Button networkIcon;
        private System.Windows.Forms.Button propertiesIcon;
        private System.Windows.Forms.Label publicNetworkTxt;
        private System.Windows.Forms.Label propertiesLabel;
    }
}