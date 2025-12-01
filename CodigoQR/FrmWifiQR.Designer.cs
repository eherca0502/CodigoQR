using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CodigoQR
{
    partial class FrmWifiQR
    {
        private IContainer components = null;

        private Label lblSSID;
        private TextBox txtSSID;
        private Label lblPass;
        private TextBox txtPassword;
        private RadioButton rbWPA;
        private RadioButton rbWEP;
        private CheckBox chkOculto;
        private Button btnGenerarWifi;
        private PictureBox picWifiQR;
        private Button btnGuardarWifiQR;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                    components.Dispose();

                if (picWifiQR?.Image != null)
                {
                    picWifiQR.Image.Dispose();
                    picWifiQR.Image = null;
                }
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblSSID = new System.Windows.Forms.Label();
            this.txtSSID = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.rbWPA = new System.Windows.Forms.RadioButton();
            this.rbWEP = new System.Windows.Forms.RadioButton();
            this.chkOculto = new System.Windows.Forms.CheckBox();
            this.btnGenerarWifi = new System.Windows.Forms.Button();
            this.picWifiQR = new System.Windows.Forms.PictureBox();
            this.btnGuardarWifiQR = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picWifiQR)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSSID
            // 
            this.lblSSID.AutoSize = true;
            this.lblSSID.Location = new System.Drawing.Point(20, 20);
            this.lblSSID.Name = "lblSSID";
            this.lblSSID.Size = new System.Drawing.Size(114, 13);
            this.lblSSID.TabIndex = 0;
            this.lblSSID.Text = "Nombre de red (SSID):";
            // 
            // txtSSID
            // 
            this.txtSSID.Location = new System.Drawing.Point(23, 45);
            this.txtSSID.Name = "txtSSID";
            this.txtSSID.Size = new System.Drawing.Size(250, 20);
            this.txtSSID.TabIndex = 1;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Location = new System.Drawing.Point(20, 85);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(64, 13);
            this.lblPass.TabIndex = 2;
            this.lblPass.Text = "Contraseña:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(23, 110);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(250, 20);
            this.txtPassword.TabIndex = 3;
            // 
            // rbWPA
            // 
            this.rbWPA.AutoSize = true;
            this.rbWPA.Checked = true;
            this.rbWPA.Location = new System.Drawing.Point(23, 150);
            this.rbWPA.Name = "rbWPA";
            this.rbWPA.Size = new System.Drawing.Size(86, 17);
            this.rbWPA.TabIndex = 4;
            this.rbWPA.TabStop = true;
            this.rbWPA.Text = "WPA/WPA2";
            // 
            // rbWEP
            // 
            this.rbWEP.AutoSize = true;
            this.rbWEP.Location = new System.Drawing.Point(140, 150);
            this.rbWEP.Name = "rbWEP";
            this.rbWEP.Size = new System.Drawing.Size(50, 17);
            this.rbWEP.TabIndex = 5;
            this.rbWEP.Text = "WEP";
            // 
            // chkOculto
            // 
            this.chkOculto.AutoSize = true;
            this.chkOculto.Location = new System.Drawing.Point(23, 185);
            this.chkOculto.Name = "chkOculto";
            this.chkOculto.Size = new System.Drawing.Size(78, 17);
            this.chkOculto.TabIndex = 6;
            this.chkOculto.Text = "Red oculta";
            // 
            // btnGenerarWifi
            // 
            this.btnGenerarWifi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarWifi.Location = new System.Drawing.Point(23, 225);
            this.btnGenerarWifi.Name = "btnGenerarWifi";
            this.btnGenerarWifi.Size = new System.Drawing.Size(250, 36);
            this.btnGenerarWifi.TabIndex = 7;
            this.btnGenerarWifi.Text = "Generar QR WiFi";
            this.btnGenerarWifi.Click += new System.EventHandler(this.btnGenerarWifi_Click);
            // 
            // picWifiQR
            // 
            this.picWifiQR.BackColor = System.Drawing.Color.White;
            this.picWifiQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picWifiQR.Location = new System.Drawing.Point(300, 20);
            this.picWifiQR.Name = "picWifiQR";
            this.picWifiQR.Size = new System.Drawing.Size(250, 250);
            this.picWifiQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picWifiQR.TabIndex = 8;
            this.picWifiQR.TabStop = false;
            // 
            // btnGuardarWifiQR
            // 
            this.btnGuardarWifiQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarWifiQR.Location = new System.Drawing.Point(300, 285);
            this.btnGuardarWifiQR.Name = "btnGuardarWifiQR";
            this.btnGuardarWifiQR.Size = new System.Drawing.Size(250, 36);
            this.btnGuardarWifiQR.TabIndex = 9;
            this.btnGuardarWifiQR.Text = "Guardar QR";
            this.btnGuardarWifiQR.Click += new System.EventHandler(this.btnGuardarWifiQR_Click);
            // 
            // FrmWifiQR
            // 
            this.ClientSize = new System.Drawing.Size(580, 340);
            this.Controls.Add(this.lblSSID);
            this.Controls.Add(this.txtSSID);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.rbWPA);
            this.Controls.Add(this.rbWEP);
            this.Controls.Add(this.chkOculto);
            this.Controls.Add(this.btnGenerarWifi);
            this.Controls.Add(this.picWifiQR);
            this.Controls.Add(this.btnGuardarWifiQR);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmWifiQR";
            this.Text = "Generador QR WiFi";
            ((System.ComponentModel.ISupportInitialize)(this.picWifiQR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
