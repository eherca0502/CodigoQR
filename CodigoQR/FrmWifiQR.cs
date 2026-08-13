using System;
using System.Drawing;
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
            string password = txtPassword.Text;

            bool oculto = chkOculto.Checked;



            if (string.IsNullOrWhiteSpace(ssid))
            {
                MessageBox.Show(
                    "Ingresa el nombre de la red (SSID).",
                    "SSID requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtSSID.Focus();
                return;
            }


            string tipo;

            if (rbWEP.Checked)
            {
                tipo = "WEP";
            }
            else
            {
                tipo = "WPA";
            }


            string ssidEscapado = EscapeWifiValue(ssid);
            string passwordEscapada = EscapeWifiValue(password);



            string wifiPayload =
                $"WIFI:T:{tipo};" +
                $"S:{ssidEscapado};" +
                $"P:{passwordEscapada};" +
                $"H:{(oculto ? "true" : "false")};;";

            try
            {


                var writer = new BarcodeWriter
                {
                    Format = BarcodeFormat.QR_CODE,

                    Options = new EncodingOptions
                    {
                        Width = 300,
                        Height = 300,
                        Margin = 2
                    }
                };

                Bitmap nuevoQR = writer.Write(wifiPayload);



                if (picWifiQR.Image != null)
                {
                    Image imagenAnterior = picWifiQR.Image;

                    picWifiQR.Image = null;

                    imagenAnterior.Dispose();
                }



                picWifiQR.Image = nuevoQR;



                if (lblEstado != null)
                {
                    lblEstado.Text = "✓ Código QR generado correctamente";
                    lblEstado.ForeColor =
                        Color.FromArgb(22, 163, 74);
                }
            }
            catch (Exception ex)
            {
                if (lblEstado != null)
                {
                    lblEstado.Text = "No se pudo generar el código QR";
                    lblEstado.ForeColor =
                        Color.FromArgb(220, 38, 38);
                }

                MessageBox.Show(
                    "Ocurrió un error al generar el código QR.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private string EscapeWifiValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value
                .Replace("\\", "\\\\")
                .Replace(";", "\\;")
                .Replace(",", "\\,")
                .Replace(":", "\\:");

        }



        private void btnGuardarWifiQR_Click(object sender, EventArgs e)
        {
            if (picWifiQR.Image == null)
            {
                MessageBox.Show(
                    "Genera un código QR primero.",
                    "QR no disponible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter =
                    "Imagen PNG (*.png)|*.png";

                sfd.Title =
                    "Guardar código QR WiFi";

                sfd.FileName =
                    "wifi_qr.png";

                sfd.DefaultExt =
                    "png";

                sfd.AddExtension =
                    true;

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {


                    using (Bitmap copia =
                        new Bitmap(picWifiQR.Image))
                    {
                        copia.Save(
                            sfd.FileName,
                            System.Drawing.Imaging.ImageFormat.Png
                        );
                    }

                    if (lblEstado != null)
                    {
                        lblEstado.Text =
                            "✓ QR guardado correctamente";

                        lblEstado.ForeColor =
                            Color.FromArgb(
                                22,
                                163,
                                74
                            );
                    }

                    MessageBox.Show(
                        "El código QR se guardó correctamente.",
                        "Guardado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo guardar el código QR.\n\n" +
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }
    }
}