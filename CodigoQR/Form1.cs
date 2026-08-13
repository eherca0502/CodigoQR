using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Windows.Forms;

using AForge.Video;
using AForge.Video.DirectShow;

using ZXing;
using QRCoder;

namespace CodigoQR
{
    public partial class Form1 : Form
    {

        private FilterInfoCollection dispositivos;
        private VideoCaptureDevice camara;

      

        private bool qrDetectado = false;
        private bool urlAbierta = false;

       

        public Form1()
        {
            InitializeComponent();

            ActualizarEstado(
                "Listo",
                false
            );

            ActualizarEstadoCamara(
                "Cámara inactiva"
            );
        }

       

       

        private void Form1_Load(
            object sender,
            EventArgs e)
        {
            CargarCamaras();

            ActualizarEstado(
                "Listo",
                false
            );

            ActualizarEstadoCamara(
                "Cámara inactiva"
            );
        }


        private void CargarCamaras()
        {
            try
            {
                dispositivos =
                    new FilterInfoCollection(
                        FilterCategory.VideoInputDevice
                    );

                cmbCamaras.Items.Clear();

                foreach (FilterInfo dispositivo
                    in dispositivos)
                {
                    cmbCamaras.Items.Add(
                        dispositivo.Name
                    );
                }

                if (cmbCamaras.Items.Count > 0)
                {
                    cmbCamaras.SelectedIndex = 0;

                    ActualizarEstadoCamara(
                        "Cámara disponible"
                    );
                }
                else
                {
                    ActualizarEstadoCamara(
                        "Sin cámaras"
                    );

                    MessageBox.Show(
                        "No se detectó ninguna cámara conectada.",
                        "Cámara",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                ActualizarEstadoCamara(
                    "Error de cámara"
                );

                MessageBox.Show(
                    "No se pudieron cargar las cámaras.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnEscanear_Click(
            object sender,
            EventArgs e)
        {
            if (dispositivos == null ||
                dispositivos.Count == 0)
            {
                MessageBox.Show(
                    "No hay cámaras disponibles.",
                    "Cámara",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbCamaras.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Selecciona una cámara.",
                    "Cámara",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            try
            {
                DetenerCamara();

                camara =
                    new VideoCaptureDevice(
                        dispositivos[
                            cmbCamaras.SelectedIndex
                        ].MonikerString
                    );

                camara.NewFrame +=
                    Camara_NuevoFrame;

                camara.Start();

                qrDetectado = false;
                urlAbierta = false;

                lblResultado.Text =
                    "Buscando código QR...";

                timer1.Start();

                ActualizarEstado(
                    "Escaneando...",
                    true
                );

                ActualizarEstadoCamara(
                    "Cámara activa"
                );
            }
            catch (Exception ex)
            {
                ActualizarEstado(
                    "Error",
                    false
                );

                ActualizarEstadoCamara(
                    "Cámara detenida"
                );

                MessageBox.Show(
                    "No se pudo iniciar la cámara.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

      

        private void Camara_NuevoFrame(
            object sender,
            NewFrameEventArgs eventArgs)
        {
            try
            {
                Bitmap nuevaImagen =
                    (Bitmap)eventArgs.Frame.Clone();

                if (pictureCam.InvokeRequired)
                {
                    pictureCam.BeginInvoke(
                        new Action(() =>
                        {
                            ActualizarImagenCamara(
                                nuevaImagen
                            );
                        })
                    );
                }
                else
                {
                    ActualizarImagenCamara(
                        nuevaImagen
                    );
                }
            }
            catch
            {
               
            }
        }

       

        private void ActualizarImagenCamara(
            Bitmap nuevaImagen)
        {
            if (pictureCam.IsDisposed)
            {
                nuevaImagen.Dispose();
                return;
            }

            Image imagenAnterior =
                pictureCam.Image;

            pictureCam.Image =
                nuevaImagen;

            if (imagenAnterior != null)
            {
                imagenAnterior.Dispose();
            }
        }

        

        private void timer1_Tick(
            object sender,
            EventArgs e)
        {
            if (pictureCam.Image == null)
                return;

            try
            {
                Bitmap imagenParaAnalizar;

                lock (pictureCam)
                {
                    if (pictureCam.Image == null)
                        return;

                    imagenParaAnalizar =
                        new Bitmap(
                            pictureCam.Image
                        );
                }

                using (imagenParaAnalizar)
                {
                    BarcodeReader lector =
                        new BarcodeReader();

                    Result resultado =
                        lector.Decode(
                            imagenParaAnalizar
                        );

                    if (resultado != null)
                    {
                        lblResultado.Text =
                            resultado.Text;

                        qrDetectado = true;

                        ActualizarEstado(
                            "QR detectado",
                            true
                        );

                        if (!urlAbierta)
                        {
                            urlAbierta = true;

                            AbrirURLSegura(
                                resultado.Text
                            );
                        }
                    }
                    else
                    {
                        qrDetectado = false;

                        ActualizarEstado(
                            "Escaneando...",
                            false
                        );
                    }
                }
            }
            catch
            {
             
            }
        }

       

        private void btnEscanearImagen_Click(
            object sender,
            EventArgs e)
        {
            DetenerCamara();

            using (OpenFileDialog ofd =
                new OpenFileDialog())
            {
                ofd.Title =
                    "Seleccionar imagen con código QR";

                ofd.Filter =
                    "Imágenes|*.png;*.jpg;*.jpeg;*.bmp";

                ofd.Multiselect = false;

                if (ofd.ShowDialog() !=
                    DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (Bitmap imagen =
                        new Bitmap(ofd.FileName))
                    {
                        BarcodeReader lector =
                            new BarcodeReader();

                        Result resultado =
                            lector.Decode(imagen);

                        if (resultado != null)
                        {
                            lblResultado.Text =
                                resultado.Text;

                            qrDetectado = true;

                            ActualizarEstado(
                                "QR detectado",
                                true
                            );

                            ActualizarEstadoCamara(
                                "Imagen analizada"
                            );

                            AbrirURLSegura(
                                resultado.Text
                            );
                        }
                        else
                        {
                            qrDetectado = false;

                            lblResultado.Text =
                                "No se encontró ningún QR.";

                            ActualizarEstado(
                                "Sin resultado",
                                false
                            );

                            MessageBox.Show(
                                "No se detectó ningún código QR en la imagen.",
                                "QR no encontrado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo analizar la imagen.\n\n" +
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

   

        private void AbrirURLSegura(
            string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

           
            if (!url.StartsWith(
                    "http://",
                    StringComparison.OrdinalIgnoreCase)
                &&
                !url.StartsWith(
                    "https://",
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Código QR detectado:\n\n" +
                    url,
                    "Contenido del QR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            try
            {
                Uri uri =
                    new Uri(url);

             
                if (uri.Scheme !=
                    Uri.UriSchemeHttps)
                {
                    DialogResult respuesta =
                        MessageBox.Show(
                            "El enlace no utiliza HTTPS.\n\n" +
                            "¿Deseas abrirlo de todas formas?",
                            "Advertencia de seguridad",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );

                    if (respuesta !=
                        DialogResult.Yes)
                    {
                        return;
                    }
                }

                Process.Start(
                    new ProcessStartInfo
                    {
                        FileName =
                            uri.AbsoluteUri,

                        UseShellExecute =
                            true
                    }
                );
            }
            catch
            {
                MessageBox.Show(
                    "No se pudo abrir el enlace.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

      

        private void btnApagarCamara_Click_1(
            object sender,
            EventArgs e)
        {
            DetenerCamara();

            lblResultado.Text = "";

            ActualizarEstado(
                "Listo",
                false
            );

            ActualizarEstadoCamara(
                "Cámara inactiva"
            );
        }


        private void DetenerCamara()
        {
            try
            {
                timer1.Stop();

                if (camara != null)
                {
                    camara.NewFrame -=
                        Camara_NuevoFrame;

                    if (camara.IsRunning)
                    {
                        camara.SignalToStop();
                        camara.WaitForStop();
                    }

                    camara = null;
                }
            }
            catch
            {
            
            }

            try
            {
                if (pictureCam.Image != null)
                {
                    Image anterior =
                        pictureCam.Image;

                    pictureCam.Image = null;

                    anterior.Dispose();
                }
            }
            catch
            {
               
            }

            qrDetectado = false;
            urlAbierta = false;
        }

        private void btnGenerarQR_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                txtGenerar.Text))
            {
                MessageBox.Show(
                    "Ingrese un texto o URL para generar el QR.",
                    "Generar QR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtGenerar.Focus();

                return;
            }

            try
            {
               
                if (picQR.Image != null)
                {
                    Image anterior =
                        picQR.Image;

                    picQR.Image = null;

                    anterior.Dispose();
                }

              

                QRCoder.QRCodeGenerator qrGenerator =
                    new QRCoder.QRCodeGenerator();

                QRCoder.QRCodeData qrCodeData =
                    qrGenerator.CreateQrCode(
                        txtGenerar.Text.Trim(),
                        QRCoder.QRCodeGenerator.ECCLevel.Q
                    );

                
                QRCoder.QRCode qrCode =
                    new QRCoder.QRCode(
                        qrCodeData
                    );

                Bitmap qrImage =
                    qrCode.GetGraphic(
                        20,
                        Color.Black,
                        Color.White,
                        false
                    );

                if (picLogo.Image != null)
                {
                    using (Bitmap logo =
                        new Bitmap(
                            picLogo.Image
                        ))
                    {
                        Bitmap qrConLogo =
                            InsertLogo(
                                qrImage,
                                logo
                            );

                        qrImage.Dispose();

                        qrImage =
                            qrConLogo;
                    }
                }

                picQR.Image =
                    qrImage;

                ActualizarEstado(
                    "QR generado",
                    true
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo generar el código QR.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private Bitmap InsertLogo(
            Bitmap qr,
            Bitmap logo)
        {
            if (qr == null)
                return null;

            if (logo == null)
                return new Bitmap(qr);

            Bitmap finalImage =
                new Bitmap(
                    qr.Width,
                    qr.Height
                );

            using (Graphics g =
                Graphics.FromImage(finalImage))
            {
                g.SmoothingMode =
                    SmoothingMode.AntiAlias;

                g.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

             
                g.DrawImage(
                    qr,
                    0,
                    0,
                    qr.Width,
                    qr.Height
                );

               
                int logoSize =
                    qr.Width / 5;

               
                int x =
                    (qr.Width - logoSize) / 2;

                int y =
                    (qr.Height - logoSize) / 2;

               
                using (SolidBrush brush =
                    new SolidBrush(
                        Color.White))
                {
                    g.FillRectangle(
                        brush,
                        x - 6,
                        y - 6,
                        logoSize + 12,
                        logoSize + 12
                    );
                }

                
                using (Bitmap resizedLogo =
                    new Bitmap(
                        logo,
                        new Size(
                            logoSize,
                            logoSize
                        )
                    ))
                {
                    g.DrawImage(
                        resizedLogo,
                        x,
                        y,
                        logoSize,
                        logoSize
                    );
                }
            }

            return finalImage;
        }

       

        private void btnCambiarLogo_Click(
            object sender,
            EventArgs e)
        {
            using (OpenFileDialog ofd =
                new OpenFileDialog())
            {
                ofd.Title =
                    "Seleccionar logo";

                ofd.Filter =
                    "Imágenes|*.png;*.jpg;*.jpeg;*.bmp";

                ofd.Multiselect =
                    false;

                if (ofd.ShowDialog() !=
                    DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (Image temp =
                        Image.FromFile(
                            ofd.FileName))
                    {
                        Bitmap nuevaImagen =
                            new Bitmap(temp);

                        
                        if (picLogo.Image != null)
                        {
                            Image anterior =
                                picLogo.Image;

                            picLogo.Image = null;

                            anterior.Dispose();
                        }

                        picLogo.Image =
                            nuevaImagen;

                        picLogo.Visible =
                            true;
                    }

                    lblLogoTitulo.Text =
                        "Logo personalizado ✓";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo cargar el logo.\n\n" +
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }


        private void btnQuitarLogo_Click(
            object sender,
            EventArgs e)
        {
            if (picLogo.Image != null)
            {
                Image imagen =
                    picLogo.Image;

                picLogo.Image = null;

                imagen.Dispose();
            }

            picLogo.Visible =
                false;

            lblLogoTitulo.Text =
                "Logo personalizado";
        }

       

        private void btnGuardarQR_Click(
            object sender,
            EventArgs e)
        {
            if (picQR.Image == null)
            {
                MessageBox.Show(
                    "Genera un QR primero.",
                    "Guardar QR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            using (SaveFileDialog sfd =
                new SaveFileDialog())
            {
                sfd.Title =
                    "Guardar código QR";

                sfd.Filter =
                    "Imagen PNG|*.png";

                sfd.DefaultExt =
                    "png";

                sfd.AddExtension =
                    true;

                sfd.FileName =
                    "codigo-qr.png";

                if (sfd.ShowDialog() !=
                    DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (Bitmap imagen =
                        new Bitmap(
                            picQR.Image))
                    {
                        imagen.Save(
                            sfd.FileName,
                            System.Drawing.Imaging.ImageFormat.Png
                        );
                    }

                    MessageBox.Show(
                        "El código QR se guardó correctamente.",
                        "QR guardado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo guardar el QR.\n\n" +
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }


        private void btnQRWifi_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using (FrmWifiQR f =
                    new FrmWifiQR())
                {
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el generador QR WiFi.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void ActualizarEstado(
            string estado,
            bool activo)
        {
            if (lblEstado == null ||
                panelEstado == null)
            {
                return;
            }

            lblEstado.Text =
                "●  " + estado;

            if (activo)
            {
                panelEstado.BackColor =
                    Color.FromArgb(
                        220,
                        252,
                        231
                    );

                lblEstado.ForeColor =
                    Color.FromArgb(
                        22,
                        101,
                        52
                    );
            }
            else
            {
                panelEstado.BackColor =
                    Color.FromArgb(
                        243,
                        244,
                        246
                    );

                lblEstado.ForeColor =
                    Color.FromArgb(
                        75,
                        85,
                        99
                    );
            }
        }

       

        private void ActualizarEstadoCamara(
            string estado)
        {
            if (lblCamaraEstado == null)
                return;

            lblCamaraEstado.Text =
                estado;
        }

       

        private void Form1_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
           
            DetenerCamara();

            
            if (picQR != null &&
                picQR.Image != null)
            {
                Image imagen =
                    picQR.Image;

                picQR.Image = null;

                imagen.Dispose();
            }

            if (picLogo != null &&
                picLogo.Image != null)
            {
                Image imagen =
                    picLogo.Image;

                picLogo.Image = null;

                imagen.Dispose();
            }
        }
    }
}