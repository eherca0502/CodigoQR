using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;

namespace CodigoQR
{
    public partial class FrmWifiQR : Form
    {
        public FrmWifiQR()
        {
            InitializeComponent();
        }

        private void btnGenerarWifi_Click(object sender, EventArgs e)
        {
            string ssid = txtSSID.Text.Trim();
            string password = txtPassword.Text.Trim();
            bool esWPA = rbWPA.Checked;
            bool oculto = chkOculto.Checked;

            if (string.IsNullOrEmpty(ssid))
            {
                MessageBox.Show("Ingresa el nombre de la red (SSID).", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = "WPA";
            if (rbWEP.Checked) tipo = "WEP";
            if (!rbWPA.Checked && !rbWEP.Checked) tipo = "WPA";


            string wifiPayload = string.Format("WIFI:T:{0};S:{1};P:{2};H:{3};", tipo, ssid, password, oculto ? "true" : "false");

            try
            {
                var writer = new BarcodeWriter
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new EncodingOptions
                    {
                        Height = 300,
                        Width = 300,
                        Margin = 1
                    }
                };

                var bmp = writer.Write(wifiPayload);

                picWifiQR.Image?.Dispose();
                picWifiQR.Image = bmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generando el QR: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarWifiQR_Click(object sender, EventArgs e)
        {
            if (picWifiQR.Image == null)
            {
                MessageBox.Show("Genera un QR primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog s = new SaveFileDialog())
            {
                s.Filter = "PNG (*.png)|*.png";
                s.FileName = "wifi_qr.png";
                if (s.ShowDialog() == DialogResult.OK)
                {
                    picWifiQR.Image.Save(s.FileName);
                    MessageBox.Show("QR guardado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
