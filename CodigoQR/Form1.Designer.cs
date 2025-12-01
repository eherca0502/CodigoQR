using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CodigoQR
{
    partial class Form1
    {
        private IContainer components = null;

        // Controles
        private Panel panelMenu;
        private Button btnEscanear;
        private Button btnApagarCamara;
        private Button btnEscanearImagen;
        private Button btnGenerar;
        private Panel panelCam;
        private PictureBox pictureCam;
        private Timer timer1;
        private ComboBox cmbCamaras;
        private Label lblResultado;

        private Panel panelGenerador;
        private TextBox txtGenerar;
        private Button btnGenerarQR;
        private Button btnGuardarQR;
        private PictureBox picQR;

        private Button btnCambiarLogo;
        private Button btnQuitarLogo;
        private PictureBox picLogo;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                    components = null;
                }

                // Dispose de imágenes si existen
                if (pictureCam?.Image != null)
                {
                    pictureCam.Image.Dispose();
                    pictureCam.Image = null;
                }

                if (picQR?.Image != null)
                {
                    picQR.Image.Dispose();
                    picQR.Image = null;
                }

                if (picLogo?.Image != null)
                {
                    picLogo.Image.Dispose();
                    picLogo.Image = null;
                }
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnQuitarLogo = new System.Windows.Forms.Button();
            this.btnCambiarLogo = new System.Windows.Forms.Button();
            this.btnEscanear = new System.Windows.Forms.Button();
            this.btnApagarCamara = new System.Windows.Forms.Button();
            this.btnEscanearImagen = new System.Windows.Forms.Button();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.panelCam = new System.Windows.Forms.Panel();
            this.pictureCam = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.cmbCamaras = new System.Windows.Forms.ComboBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.panelGenerador = new System.Windows.Forms.Panel();
            this.txtGenerar = new System.Windows.Forms.TextBox();
            this.btnGenerarQR = new System.Windows.Forms.Button();
            this.btnGuardarQR = new System.Windows.Forms.Button();
            this.picQR = new System.Windows.Forms.PictureBox();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnQRWifi = new System.Windows.Forms.Button();
            this.panelMenu.SuspendLayout();
            this.panelCam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCam)).BeginInit();
            this.panelGenerador.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelMenu.Controls.Add(this.btnQRWifi);
            this.panelMenu.Controls.Add(this.btnQuitarLogo);
            this.panelMenu.Controls.Add(this.btnCambiarLogo);
            this.panelMenu.Controls.Add(this.btnEscanear);
            this.panelMenu.Controls.Add(this.btnApagarCamara);
            this.panelMenu.Controls.Add(this.btnEscanearImagen);
            this.panelMenu.Controls.Add(this.btnGenerar);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 550);
            this.panelMenu.TabIndex = 0;
            // 
            // btnQuitarLogo
            // 
            this.btnQuitarLogo.BackColor = System.Drawing.Color.White;
            this.btnQuitarLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQuitarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarLogo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQuitarLogo.Location = new System.Drawing.Point(0, 240);
            this.btnQuitarLogo.Name = "btnQuitarLogo";
            this.btnQuitarLogo.Size = new System.Drawing.Size(200, 40);
            this.btnQuitarLogo.TabIndex = 0;
            this.btnQuitarLogo.Text = "Quitar logo";
            this.btnQuitarLogo.UseVisualStyleBackColor = false;
            this.btnQuitarLogo.Click += new System.EventHandler(this.btnQuitarLogo_Click);
            // 
            // btnCambiarLogo
            // 
            this.btnCambiarLogo.BackColor = System.Drawing.Color.White;
            this.btnCambiarLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCambiarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarLogo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCambiarLogo.Location = new System.Drawing.Point(0, 200);
            this.btnCambiarLogo.Name = "btnCambiarLogo";
            this.btnCambiarLogo.Size = new System.Drawing.Size(200, 40);
            this.btnCambiarLogo.TabIndex = 1;
            this.btnCambiarLogo.Text = "Cambiar logo";
            this.btnCambiarLogo.UseVisualStyleBackColor = false;
            this.btnCambiarLogo.Click += new System.EventHandler(this.btnCambiarLogo_Click);
            // 
            // btnEscanear
            // 
            this.btnEscanear.BackColor = System.Drawing.Color.White;
            this.btnEscanear.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEscanear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEscanear.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnEscanear.Location = new System.Drawing.Point(0, 150);
            this.btnEscanear.Name = "btnEscanear";
            this.btnEscanear.Size = new System.Drawing.Size(200, 50);
            this.btnEscanear.TabIndex = 2;
            this.btnEscanear.Text = "📷 Escanear QR";
            this.btnEscanear.UseVisualStyleBackColor = false;
            this.btnEscanear.Click += new System.EventHandler(this.btnEscanear_Click);
            // 
            // btnApagarCamara
            // 
            this.btnApagarCamara.BackColor = System.Drawing.Color.White;
            this.btnApagarCamara.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnApagarCamara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApagarCamara.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnApagarCamara.Location = new System.Drawing.Point(0, 100);
            this.btnApagarCamara.Name = "btnApagarCamara";
            this.btnApagarCamara.Size = new System.Drawing.Size(200, 50);
            this.btnApagarCamara.TabIndex = 3;
            this.btnApagarCamara.Text = "⛔ Apagar Cámara";
            this.btnApagarCamara.UseVisualStyleBackColor = false;
            this.btnApagarCamara.Click += new System.EventHandler(this.btnApagarCamara_Click_1);
            // 
            // btnEscanearImagen
            // 
            this.btnEscanearImagen.BackColor = System.Drawing.Color.White;
            this.btnEscanearImagen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEscanearImagen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEscanearImagen.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnEscanearImagen.Location = new System.Drawing.Point(0, 50);
            this.btnEscanearImagen.Name = "btnEscanearImagen";
            this.btnEscanearImagen.Size = new System.Drawing.Size(200, 50);
            this.btnEscanearImagen.TabIndex = 4;
            this.btnEscanearImagen.Text = "🖼 Escanear Imagen";
            this.btnEscanearImagen.UseVisualStyleBackColor = false;
            this.btnEscanearImagen.Click += new System.EventHandler(this.btnEscanearImagen_Click);
            // 
            // btnGenerar
            // 
            this.btnGenerar.BackColor = System.Drawing.Color.White;
            this.btnGenerar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnGenerar.Location = new System.Drawing.Point(0, 0);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(200, 50);
            this.btnGenerar.TabIndex = 5;
            this.btnGenerar.Text = "❐ Generar QR";
            this.btnGenerar.UseVisualStyleBackColor = false;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // panelCam
            // 
            this.panelCam.BackColor = System.Drawing.Color.White;
            this.panelCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCam.Controls.Add(this.pictureCam);
            this.panelCam.Location = new System.Drawing.Point(220, 20);
            this.panelCam.Name = "panelCam";
            this.panelCam.Padding = new System.Windows.Forms.Padding(3);
            this.panelCam.Size = new System.Drawing.Size(450, 350);
            this.panelCam.TabIndex = 1;
            // 
            // pictureCam
            // 
            this.pictureCam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureCam.Location = new System.Drawing.Point(3, 3);
            this.pictureCam.Name = "pictureCam";
            this.pictureCam.Size = new System.Drawing.Size(442, 342);
            this.pictureCam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureCam.TabIndex = 0;
            this.pictureCam.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cmbCamaras
            // 
            this.cmbCamaras.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbCamaras.Location = new System.Drawing.Point(220, 380);
            this.cmbCamaras.Name = "cmbCamaras";
            this.cmbCamaras.Size = new System.Drawing.Size(250, 28);
            this.cmbCamaras.TabIndex = 2;
            // 
            // lblResultado
            // 
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultado.ForeColor = System.Drawing.Color.Black;
            this.lblResultado.Location = new System.Drawing.Point(220, 420);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(600, 40);
            this.lblResultado.TabIndex = 3;
            // 
            // panelGenerador
            // 
            this.panelGenerador.BackColor = System.Drawing.Color.Gainsboro;
            this.panelGenerador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGenerador.Controls.Add(this.txtGenerar);
            this.panelGenerador.Controls.Add(this.btnGenerarQR);
            this.panelGenerador.Controls.Add(this.btnGuardarQR);
            this.panelGenerador.Controls.Add(this.picQR);
            this.panelGenerador.Controls.Add(this.picLogo);
            this.panelGenerador.Location = new System.Drawing.Point(680, 20);
            this.panelGenerador.Name = "panelGenerador";
            this.panelGenerador.Padding = new System.Windows.Forms.Padding(10);
            this.panelGenerador.Size = new System.Drawing.Size(250, 350);
            this.panelGenerador.TabIndex = 4;
            // 
            // txtGenerar
            // 
            this.txtGenerar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtGenerar.Location = new System.Drawing.Point(20, 20);
            this.txtGenerar.Name = "txtGenerar";
            this.txtGenerar.Size = new System.Drawing.Size(200, 27);
            this.txtGenerar.TabIndex = 0;
            // 
            // btnGenerarQR
            // 
            this.btnGenerarQR.BackColor = System.Drawing.Color.White;
            this.btnGenerarQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarQR.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGenerarQR.Location = new System.Drawing.Point(20, 60);
            this.btnGenerarQR.Name = "btnGenerarQR";
            this.btnGenerarQR.Size = new System.Drawing.Size(200, 23);
            this.btnGenerarQR.TabIndex = 1;
            this.btnGenerarQR.Text = "Generar QR";
            this.btnGenerarQR.UseVisualStyleBackColor = false;
            this.btnGenerarQR.Click += new System.EventHandler(this.btnGenerarQR_Click);
            // 
            // btnGuardarQR
            // 
            this.btnGuardarQR.BackColor = System.Drawing.Color.White;
            this.btnGuardarQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarQR.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGuardarQR.Location = new System.Drawing.Point(20, 300);
            this.btnGuardarQR.Name = "btnGuardarQR";
            this.btnGuardarQR.Size = new System.Drawing.Size(200, 23);
            this.btnGuardarQR.TabIndex = 2;
            this.btnGuardarQR.Text = "💾 Guardar";
            this.btnGuardarQR.UseVisualStyleBackColor = false;
            this.btnGuardarQR.Click += new System.EventHandler(this.btnGuardarQR_Click);
            // 
            // picQR
            // 
            this.picQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQR.Location = new System.Drawing.Point(20, 100);
            this.picQR.Name = "picQR";
            this.picQR.Size = new System.Drawing.Size(200, 200);
            this.picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picQR.TabIndex = 3;
            this.picQR.TabStop = false;
            // 
            // picLogo
            // 
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(200, 130);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(150, 150);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 4;
            this.picLogo.TabStop = false;
            this.picLogo.Visible = false;
            // 
            // btnQRWifi
            // 
            this.btnQRWifi.BackColor = System.Drawing.Color.White;
            this.btnQRWifi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQRWifi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQRWifi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQRWifi.Location = new System.Drawing.Point(0, 280);
            this.btnQRWifi.Name = "btnQRWifi";
            this.btnQRWifi.Size = new System.Drawing.Size(200, 40);
            this.btnQRWifi.TabIndex = 6;
            this.btnQRWifi.Text = "QRWifi";
            this.btnQRWifi.UseVisualStyleBackColor = false;
            this.btnQRWifi.Click += new System.EventHandler(this.btnQRWifi_Click);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(950, 550);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelCam);
            this.Controls.Add(this.cmbCamaras);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.panelGenerador);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form1";
            this.Text = "QR Scanner Modern - Claro";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelCam.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureCam)).EndInit();
            this.panelGenerador.ResumeLayout(false);
            this.panelGenerador.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Button btnQRWifi;
    }
}
