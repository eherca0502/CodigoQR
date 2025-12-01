using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using QRCoder;
using System;
using System.Drawing;
using System.IO;
using ZXing;
using System.Diagnostics;
using ZXing.Common;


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
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
           
        }

        private Bitmap InsertLogo(Bitmap qr, Bitmap logo)
        {
            Bitmap finalImage = new Bitmap(qr.Width, qr.Height);
            using (Graphics g = Graphics.FromImage(finalImage))
            {
                g.DrawImage(qr, 0, 0);

          
                int logoSize = qr.Width / 5;
                Bitmap resizedLogo = new Bitmap(logo, new Size(logoSize, logoSize));

               
                int x = (qr.Width - logoSize) / 2;
                int y = (qr.Height - logoSize) / 2;

                g.DrawImage(resizedLogo, x, y, logoSize, logoSize);
            }
            return finalImage;
        }

        private void btnCambiarLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagen|*.png;*.jpg;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picLogo.Image = Image.FromFile(ofd.FileName);
            }

        }

        private void btnQuitarLogo_Click(object sender, EventArgs e)
        {
            picLogo.Image = null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            try
            {
                dispositivos = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                cmbCamaras.Items.Clear();

                foreach (FilterInfo x in dispositivos)
                    cmbCamaras.Items.Add(x.Name);

                if (cmbCamaras.Items.Count > 0)
                    cmbCamaras.SelectedIndex = 0;
                else
                    MessageBox.Show("No se detectó ninguna cámara.", "Aviso");
            }
            catch
            {
                MessageBox.Show("Error al cargar las cámaras.");
            }
        }

        private void btnEscanearImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagen|*.png;*.jpg;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                Bitmap img = new Bitmap(ofd.FileName);
                BarcodeReader lector = new BarcodeReader();
                var res = lector.Decode(img);

                if (res != null)
                {
                    lblResultado.Text = res.Text;
                    AbrirURLSegura(res.Text);
                }
                else
                {
                    MessageBox.Show("No se detectó código QR en la imagen.");
                }
            }
        }
        private void Camara_NuevoFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap imagen = (Bitmap)eventArgs.Frame.Clone();
            pictureCam.Image = imagen;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (pictureCam.Image == null)
                return;

            BarcodeReader lector = new BarcodeReader();
            Result res = lector.Decode((Bitmap)pictureCam.Image);

            if (res != null)
            {
                lblResultado.Text = res.Text;
                qrDetectado = true;

                if (!urlAbierta)
                {
                    urlAbierta = true;
                    AbrirURLSegura(res.Text);
                }
            }
            else
            {
                qrDetectado = false;
            }
        }
        private void AbrirURLSegura(string url)
        {
            if (!url.StartsWith("http"))
            {
                MessageBox.Show("Código QR detectado:\n" + url);
                return;
            }

            try
            {
                Uri uri = new Uri(url);

                if (uri.Scheme != Uri.UriSchemeHttps)
                {
                    MessageBox.Show("El enlace no es HTTPS. Puede ser inseguro.", "Advertencia");
                }

                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch
            {
                MessageBox.Show("No se pudo abrir el enlace.");
            }
        }

        private void btnApagarCamara_Click(object sender, EventArgs e)
        {
            if (camara != null && camara.IsRunning)
            {
                camara.SignalToStop();
                camara.Stop();
            }

            timer1.Stop();
            pictureCam.Image = null;
            lblResultado.Text = "";
        }

        private void btnApagarCamara_Click_1(object sender, EventArgs e)
        {
            if (camara != null && camara.IsRunning)
            {
                camara.SignalToStop();
                camara.Stop();
            }

            timer1.Stop();
            pictureCam.Image = null;
            lblResultado.Text = "";
        }

        private void btnGenerarQR_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtGenerar.Text))
            {
                MessageBox.Show("Ingrese un texto o URL para generar el QR.");
                return;
            }

            
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(txtGenerar.Text, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            Bitmap qrImage = qrCode.GetGraphic(20, Color.Black, Color.White, false);

          
            if (picLogo.Image != null)
            {
                Bitmap logo = new Bitmap(picLogo.Image);
                int logoSize = qrImage.Width / 4;

                
                using (Graphics g = Graphics.FromImage(qrImage))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                    
                    int x = (qrImage.Width - logoSize) / 2;
                    int y = (qrImage.Height - logoSize) / 2;

                    g.DrawImage(logo, new Rectangle(x, y, logoSize, logoSize));
                }
            }

            picQR.Image = qrImage;
        }

        private void btnGuardarQR_Click(object sender, EventArgs e)
        {
            if (picQR.Image == null)
            {
                MessageBox.Show("Genera un QR primero.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG|*.png";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                picQR.Image.Save(sfd.FileName);
                MessageBox.Show("Guardado correctamente.");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (camara != null && camara.IsRunning)
                camara.Stop();
        }

        private void btnEscanear_Click(object sender, EventArgs e)
        {
            if (cmbCamaras.SelectedIndex < 0)
            {
                MessageBox.Show("Selecciona una cámara.");
                return;
            }

            if (camara != null && camara.IsRunning)
                camara.Stop();

            camara = new VideoCaptureDevice(dispositivos[cmbCamaras.SelectedIndex].MonikerString);
            camara.NewFrame += Camara_NuevoFrame;
            camara.Start();

            timer1.Start();
            urlAbierta = false;
        }

        private void btnQRWifi_Click(object sender, EventArgs e)
        {
            using (var f = new FrmWifiQR())
            {
                f.ShowDialog();
            }
        }
    }
}