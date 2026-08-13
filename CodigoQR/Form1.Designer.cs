using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CodigoQR
{
    partial class Form1
    {
        private IContainer components = null;

       

        private Panel panelMenu;
        private Label lblLogo;
        private Label lblSubLogo;

        private Button btnGenerar;
        private Button btnEscanearImagen;
        private Button btnApagarCamara;
        private Button btnEscanear;
        private Button btnCambiarLogo;
        private Button btnQuitarLogo;
        private Button btnQRWifi;

    

        private Panel panelHeader;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblEstado;
        private Panel panelEstado;


        private Panel panelCamaraCard;
        private Label lblCamaraTitulo;
        private Label lblCamaraEstado;
        private Panel panelCam;
        private PictureBox pictureCam;

        private ComboBox cmbCamaras;
        private Label lblSeleccionCamara;

        private Label lblResultadoTitulo;
        private Panel panelResultado;
        private Label lblResultado;

        private Timer timer1;


        private Panel panelGenerador;
        private Label lblGeneradorTitulo;
        private Label lblGeneradorSubtitulo;

        private TextBox txtGenerar;
        private Button btnGenerarQR;
        private Button btnGuardarQR;

        private PictureBox picQR;

        private Label lblLogoTitulo;
        private PictureBox picLogo;

       

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                    components = null;
                }

                try
                {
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
                catch
                {
                 
                }
            }

            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblSubLogo = new System.Windows.Forms.Label();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnEscanearImagen = new System.Windows.Forms.Button();
            this.btnApagarCamara = new System.Windows.Forms.Button();
            this.btnEscanear = new System.Windows.Forms.Button();
            this.separator = new System.Windows.Forms.Panel();
            this.btnCambiarLogo = new System.Windows.Forms.Button();
            this.btnQuitarLogo = new System.Windows.Forms.Button();
            this.btnQRWifi = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.panelEstado = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.panelCamaraCard = new System.Windows.Forms.Panel();
            this.lblCamaraTitulo = new System.Windows.Forms.Label();
            this.lblCamaraEstado = new System.Windows.Forms.Label();
            this.panelCam = new System.Windows.Forms.Panel();
            this.pictureCam = new System.Windows.Forms.PictureBox();
            this.lblSeleccionCamara = new System.Windows.Forms.Label();
            this.cmbCamaras = new System.Windows.Forms.ComboBox();
            this.lblResultadoTitulo = new System.Windows.Forms.Label();
            this.panelResultado = new System.Windows.Forms.Panel();
            this.lblResultado = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panelGenerador = new System.Windows.Forms.Panel();
            this.lblGeneradorTitulo = new System.Windows.Forms.Label();
            this.lblGeneradorSubtitulo = new System.Windows.Forms.Label();
            this.txtGenerar = new System.Windows.Forms.TextBox();
            this.btnGenerarQR = new System.Windows.Forms.Button();
            this.picQR = new System.Windows.Forms.PictureBox();
            this.lblLogoTitulo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.btnGuardarQR = new System.Windows.Forms.Button();
            this.panelMenu.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelEstado.SuspendLayout();
            this.panelCamaraCard.SuspendLayout();
            this.panelCam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCam)).BeginInit();
            this.panelResultado.SuspendLayout();
            this.panelGenerador.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.panelMenu.Controls.Add(this.lblLogo);
            this.panelMenu.Controls.Add(this.lblSubLogo);
            this.panelMenu.Controls.Add(this.btnGenerar);
            this.panelMenu.Controls.Add(this.btnEscanearImagen);
            this.panelMenu.Controls.Add(this.btnApagarCamara);
            this.panelMenu.Controls.Add(this.btnEscanear);
            this.panelMenu.Controls.Add(this.separator);
            this.panelMenu.Controls.Add(this.btnCambiarLogo);
            this.panelMenu.Controls.Add(this.btnQuitarLogo);
            this.panelMenu.Controls.Add(this.btnQRWifi);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(220, 650);
            this.panelMenu.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(20, 28);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(180, 40);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "▣  QR CODE";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubLogo
            // 
            this.lblSubLogo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblSubLogo.Location = new System.Drawing.Point(22, 68);
            this.lblSubLogo.Name = "lblSubLogo";
            this.lblSubLogo.Size = new System.Drawing.Size(175, 35);
            this.lblSubLogo.TabIndex = 1;
            this.lblSubLogo.Text = "QR Scanner & Generator";
            this.lblSubLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnGenerar
            // 
            this.btnGenerar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnGenerar.FlatAppearance.BorderSize = 0;
            this.btnGenerar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerar.ForeColor = System.Drawing.Color.White;
            this.btnGenerar.Location = new System.Drawing.Point(12, 125);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnGenerar.Size = new System.Drawing.Size(196, 46);
            this.btnGenerar.TabIndex = 2;
            this.btnGenerar.Text = "▣   Generar QR";
            this.btnGenerar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGenerar.UseVisualStyleBackColor = false;
           
            // 
            // btnEscanearImagen
            // 
            this.btnEscanearImagen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEscanearImagen.FlatAppearance.BorderSize = 0;
            this.btnEscanearImagen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnEscanearImagen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEscanearImagen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEscanearImagen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnEscanearImagen.Location = new System.Drawing.Point(12, 177);
            this.btnEscanearImagen.Name = "btnEscanearImagen";
            this.btnEscanearImagen.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnEscanearImagen.Size = new System.Drawing.Size(196, 46);
            this.btnEscanearImagen.TabIndex = 3;
            this.btnEscanearImagen.Text = "▧   Escanear imagen";
            this.btnEscanearImagen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEscanearImagen.UseVisualStyleBackColor = false;
            this.btnEscanearImagen.Click += new System.EventHandler(this.btnEscanearImagen_Click);
            // 
            // btnApagarCamara
            // 
            this.btnApagarCamara.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnApagarCamara.FlatAppearance.BorderSize = 0;
            this.btnApagarCamara.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnApagarCamara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApagarCamara.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnApagarCamara.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnApagarCamara.Location = new System.Drawing.Point(12, 229);
            this.btnApagarCamara.Name = "btnApagarCamara";
            this.btnApagarCamara.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnApagarCamara.Size = new System.Drawing.Size(196, 46);
            this.btnApagarCamara.TabIndex = 4;
            this.btnApagarCamara.Text = "■   Apagar cámara";
            this.btnApagarCamara.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnApagarCamara.UseVisualStyleBackColor = false;
            this.btnApagarCamara.Click += new System.EventHandler(this.btnApagarCamara_Click_1);
            // 
            // btnEscanear
            // 
            this.btnEscanear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEscanear.FlatAppearance.BorderSize = 0;
            this.btnEscanear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnEscanear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEscanear.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnEscanear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnEscanear.Location = new System.Drawing.Point(12, 281);
            this.btnEscanear.Name = "btnEscanear";
            this.btnEscanear.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnEscanear.Size = new System.Drawing.Size(196, 46);
            this.btnEscanear.TabIndex = 5;
            this.btnEscanear.Text = "▣   Escanear QR";
            this.btnEscanear.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEscanear.UseVisualStyleBackColor = false;
            this.btnEscanear.Click += new System.EventHandler(this.btnEscanear_Click);
            // 
            // separator
            // 
            this.separator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.separator.Location = new System.Drawing.Point(20, 342);
            this.separator.Name = "separator";
            this.separator.Size = new System.Drawing.Size(180, 1);
            this.separator.TabIndex = 6;
            // 
            // btnCambiarLogo
            // 
            this.btnCambiarLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCambiarLogo.FlatAppearance.BorderSize = 0;
            this.btnCambiarLogo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnCambiarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCambiarLogo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCambiarLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnCambiarLogo.Location = new System.Drawing.Point(12, 365);
            this.btnCambiarLogo.Name = "btnCambiarLogo";
            this.btnCambiarLogo.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnCambiarLogo.Size = new System.Drawing.Size(196, 42);
            this.btnCambiarLogo.TabIndex = 6;
            this.btnCambiarLogo.Text = "◎   Cambiar logo";
            this.btnCambiarLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCambiarLogo.UseVisualStyleBackColor = false;
            this.btnCambiarLogo.Click += new System.EventHandler(this.btnCambiarLogo_Click);
            // 
            // btnQuitarLogo
            // 
            this.btnQuitarLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnQuitarLogo.FlatAppearance.BorderSize = 0;
            this.btnQuitarLogo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnQuitarLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarLogo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnQuitarLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnQuitarLogo.Location = new System.Drawing.Point(12, 413);
            this.btnQuitarLogo.Name = "btnQuitarLogo";
            this.btnQuitarLogo.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnQuitarLogo.Size = new System.Drawing.Size(196, 42);
            this.btnQuitarLogo.TabIndex = 7;
            this.btnQuitarLogo.Text = "×   Quitar logo";
            this.btnQuitarLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuitarLogo.UseVisualStyleBackColor = false;
            this.btnQuitarLogo.Click += new System.EventHandler(this.btnQuitarLogo_Click);
            // 
            // btnQRWifi
            // 
            this.btnQRWifi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnQRWifi.FlatAppearance.BorderSize = 0;
            this.btnQRWifi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.btnQRWifi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQRWifi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnQRWifi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnQRWifi.Location = new System.Drawing.Point(12, 480);
            this.btnQRWifi.Name = "btnQRWifi";
            this.btnQRWifi.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnQRWifi.Size = new System.Drawing.Size(196, 46);
            this.btnQRWifi.TabIndex = 8;
            this.btnQRWifi.Text = "⌁   QR WiFi";
            this.btnQRWifi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQRWifi.UseVisualStyleBackColor = false;
            this.btnQRWifi.Click += new System.EventHandler(this.btnQRWifi_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Controls.Add(this.lblSubtitulo);
            this.panelHeader.Controls.Add(this.panelEstado);
            this.panelHeader.Location = new System.Drawing.Point(220, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(980, 92);
            this.panelHeader.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitulo.Location = new System.Drawing.Point(30, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(159, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "QR Scanner";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(32, 58);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(246, 17);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Escanea y genera códigos QR fácilmente";
            // 
            // panelEstado
            // 
            this.panelEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.panelEstado.Controls.Add(this.lblEstado);
            this.panelEstado.Location = new System.Drawing.Point(810, 30);
            this.panelEstado.Name = "panelEstado";
            this.panelEstado.Size = new System.Drawing.Size(120, 34);
            this.panelEstado.TabIndex = 2;
            // 
            // lblEstado
            // 
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblEstado.Location = new System.Drawing.Point(0, 0);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(120, 34);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "●  Listo";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelCamaraCard
            // 
            this.panelCamaraCard.BackColor = System.Drawing.Color.White;
            this.panelCamaraCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCamaraCard.Controls.Add(this.lblCamaraTitulo);
            this.panelCamaraCard.Controls.Add(this.lblCamaraEstado);
            this.panelCamaraCard.Controls.Add(this.panelCam);
            this.panelCamaraCard.Controls.Add(this.lblSeleccionCamara);
            this.panelCamaraCard.Controls.Add(this.cmbCamaras);
            this.panelCamaraCard.Controls.Add(this.lblResultadoTitulo);
            this.panelCamaraCard.Controls.Add(this.panelResultado);
            this.panelCamaraCard.Location = new System.Drawing.Point(250, 115);
            this.panelCamaraCard.Name = "panelCamaraCard";
            this.panelCamaraCard.Size = new System.Drawing.Size(570, 500);
            this.panelCamaraCard.TabIndex = 2;
            // 
            // lblCamaraTitulo
            // 
            this.lblCamaraTitulo.AutoSize = true;
            this.lblCamaraTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblCamaraTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCamaraTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblCamaraTitulo.Name = "lblCamaraTitulo";
            this.lblCamaraTitulo.Size = new System.Drawing.Size(142, 25);
            this.lblCamaraTitulo.TabIndex = 0;
            this.lblCamaraTitulo.Text = "Vista de cámara";
            // 
            // lblCamaraEstado
            // 
            this.lblCamaraEstado.AutoSize = true;
            this.lblCamaraEstado.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCamaraEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCamaraEstado.Location = new System.Drawing.Point(410, 23);
            this.lblCamaraEstado.Name = "lblCamaraEstado";
            this.lblCamaraEstado.Size = new System.Drawing.Size(92, 15);
            this.lblCamaraEstado.TabIndex = 1;
            this.lblCamaraEstado.Text = "Cámara inactiva";
            // 
            // panelCam
            // 
            this.panelCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.panelCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCam.Controls.Add(this.pictureCam);
            this.panelCam.Location = new System.Drawing.Point(20, 55);
            this.panelCam.Name = "panelCam";
            this.panelCam.Padding = new System.Windows.Forms.Padding(4);
            this.panelCam.Size = new System.Drawing.Size(528, 315);
            this.panelCam.TabIndex = 2;
            // 
            // pictureCam
            // 
            this.pictureCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pictureCam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureCam.Location = new System.Drawing.Point(4, 4);
            this.pictureCam.Name = "pictureCam";
            this.pictureCam.Size = new System.Drawing.Size(518, 305);
            this.pictureCam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureCam.TabIndex = 0;
            this.pictureCam.TabStop = false;
            // 
            // lblSeleccionCamara
            // 
            this.lblSeleccionCamara.AutoSize = true;
            this.lblSeleccionCamara.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSeleccionCamara.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblSeleccionCamara.Location = new System.Drawing.Point(20, 390);
            this.lblSeleccionCamara.Name = "lblSeleccionCamara";
            this.lblSeleccionCamara.Size = new System.Drawing.Size(47, 15);
            this.lblSeleccionCamara.TabIndex = 3;
            this.lblSeleccionCamara.Text = "Cámara";
            // 
            // cmbCamaras
            // 
            this.cmbCamaras.BackColor = System.Drawing.Color.White;
            this.cmbCamaras.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCamaras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCamaras.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCamaras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.cmbCamaras.Location = new System.Drawing.Point(20, 414);
            this.cmbCamaras.Name = "cmbCamaras";
            this.cmbCamaras.Size = new System.Drawing.Size(528, 25);
            this.cmbCamaras.TabIndex = 4;
            // 
            // lblResultadoTitulo
            // 
            this.lblResultadoTitulo.AutoSize = true;
            this.lblResultadoTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultadoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblResultadoTitulo.Location = new System.Drawing.Point(20, 455);
            this.lblResultadoTitulo.Name = "lblResultadoTitulo";
            this.lblResultadoTitulo.Size = new System.Drawing.Size(59, 15);
            this.lblResultadoTitulo.TabIndex = 5;
            this.lblResultadoTitulo.Text = "Resultado";
            // 
            // panelResultado
            // 
            this.panelResultado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panelResultado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelResultado.Controls.Add(this.lblResultado);
            this.panelResultado.Location = new System.Drawing.Point(105, 450);
            this.panelResultado.Name = "panelResultado";
            this.panelResultado.Size = new System.Drawing.Size(443, 35);
            this.panelResultado.TabIndex = 6;
            // 
            // lblResultado
            // 
            this.lblResultado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblResultado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblResultado.Location = new System.Drawing.Point(0, 0);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblResultado.Size = new System.Drawing.Size(441, 33);
            this.lblResultado.TabIndex = 0;
            this.lblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panelGenerador
            // 
            this.panelGenerador.BackColor = System.Drawing.Color.White;
            this.panelGenerador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGenerador.Controls.Add(this.lblGeneradorTitulo);
            this.panelGenerador.Controls.Add(this.lblGeneradorSubtitulo);
            this.panelGenerador.Controls.Add(this.txtGenerar);
            this.panelGenerador.Controls.Add(this.btnGenerarQR);
            this.panelGenerador.Controls.Add(this.picQR);
            this.panelGenerador.Controls.Add(this.lblLogoTitulo);
            this.panelGenerador.Controls.Add(this.picLogo);
            this.panelGenerador.Controls.Add(this.btnGuardarQR);
            this.panelGenerador.Location = new System.Drawing.Point(840, 115);
            this.panelGenerador.Name = "panelGenerador";
            this.panelGenerador.Size = new System.Drawing.Size(330, 500);
            this.panelGenerador.TabIndex = 3;
            // 
            // lblGeneradorTitulo
            // 
            this.lblGeneradorTitulo.AutoSize = true;
            this.lblGeneradorTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblGeneradorTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblGeneradorTitulo.Location = new System.Drawing.Point(20, 18);
            this.lblGeneradorTitulo.Name = "lblGeneradorTitulo";
            this.lblGeneradorTitulo.Size = new System.Drawing.Size(141, 25);
            this.lblGeneradorTitulo.TabIndex = 0;
            this.lblGeneradorTitulo.Text = "Generar código";
            // 
            // lblGeneradorSubtitulo
            // 
            this.lblGeneradorSubtitulo.AutoSize = true;
            this.lblGeneradorSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblGeneradorSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblGeneradorSubtitulo.Location = new System.Drawing.Point(22, 46);
            this.lblGeneradorSubtitulo.Name = "lblGeneradorSubtitulo";
            this.lblGeneradorSubtitulo.Size = new System.Drawing.Size(152, 15);
            this.lblGeneradorSubtitulo.TabIndex = 1;
            this.lblGeneradorSubtitulo.Text = "Introduce un texto o enlace";
            // 
            // txtGenerar
            // 
            this.txtGenerar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenerar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGenerar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtGenerar.Location = new System.Drawing.Point(20, 73);
            this.txtGenerar.Name = "txtGenerar";
            this.txtGenerar.Size = new System.Drawing.Size(288, 24);
            this.txtGenerar.TabIndex = 2;
            // 
            // btnGenerarQR
            // 
            this.btnGenerarQR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnGenerarQR.FlatAppearance.BorderSize = 0;
            this.btnGenerarQR.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnGenerarQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarQR.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerarQR.ForeColor = System.Drawing.Color.White;
            this.btnGenerarQR.Location = new System.Drawing.Point(20, 108);
            this.btnGenerarQR.Name = "btnGenerarQR";
            this.btnGenerarQR.Size = new System.Drawing.Size(288, 38);
            this.btnGenerarQR.TabIndex = 3;
            this.btnGenerarQR.Text = "▣   Generar QR";
            this.btnGenerarQR.UseVisualStyleBackColor = false;
            this.btnGenerarQR.Click += new System.EventHandler(this.btnGenerarQR_Click);
            // 
            // picQR
            // 
            this.picQR.BackColor = System.Drawing.Color.White;
            this.picQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQR.Location = new System.Drawing.Point(65, 165);
            this.picQR.Name = "picQR";
            this.picQR.Size = new System.Drawing.Size(200, 200);
            this.picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQR.TabIndex = 4;
            this.picQR.TabStop = false;
            // 
            // lblLogoTitulo
            // 
            this.lblLogoTitulo.AutoSize = true;
            this.lblLogoTitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLogoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLogoTitulo.Location = new System.Drawing.Point(20, 380);
            this.lblLogoTitulo.Name = "lblLogoTitulo";
            this.lblLogoTitulo.Size = new System.Drawing.Size(110, 15);
            this.lblLogoTitulo.TabIndex = 5;
            this.lblLogoTitulo.Text = "Logo personalizado";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(20, 402);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(55, 55);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 6;
            this.picLogo.TabStop = false;
            this.picLogo.Visible = false;
            // 
            // btnGuardarQR
            // 
            this.btnGuardarQR.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGuardarQR.FlatAppearance.BorderSize = 0;
            this.btnGuardarQR.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnGuardarQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarQR.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardarQR.ForeColor = System.Drawing.Color.White;
            this.btnGuardarQR.Location = new System.Drawing.Point(20, 463);
            this.btnGuardarQR.Name = "btnGuardarQR";
            this.btnGuardarQR.Size = new System.Drawing.Size(288, 34);
            this.btnGuardarQR.TabIndex = 7;
            this.btnGuardarQR.Text = "↓   Guardar código QR";
            this.btnGuardarQR.UseVisualStyleBackColor = false;
            this.btnGuardarQR.Click += new System.EventHandler(this.btnGuardarQR_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.panelGenerador);
            this.Controls.Add(this.panelCamaraCard);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 620);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QR Code Scanner";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelEstado.ResumeLayout(false);
            this.panelCamaraCard.ResumeLayout(false);
            this.panelCamaraCard.PerformLayout();
            this.panelCam.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureCam)).EndInit();
            this.panelResultado.ResumeLayout(false);
            this.panelGenerador.ResumeLayout(false);
            this.panelGenerador.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel separator;
    }
}