using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CodigoQR
{
    partial class FrmWifiQR
    {
        private IContainer components = null;

        // ============================================================
        // CONTROLES
        // ============================================================

        private Panel panelPrincipal;
        private Panel panelFormulario;
        private Panel panelPreview;

        private Label lblTitulo;
        private Label lblSubtitulo;

        private Label lblSSID;
        private TextBox txtSSID;

        private Label lblPass;
        private TextBox txtPassword;

        private Label lblSeguridad;
        private RadioButton rbWPA;
        private RadioButton rbWEP;

        private CheckBox chkOculto;

        private Button btnGenerarWifi;

        private Label lblPreviewTitulo;
        private Label lblPreviewSubtitulo;

        private PictureBox picWifiQR;

        private Button btnGuardarWifiQR;

        private Label lblEstado;

        // ============================================================
        // DISPOSE
        // ============================================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                    components = null;
                }

                if (picWifiQR?.Image != null)
                {
                    picWifiQR.Image.Dispose();
                    picWifiQR.Image = null;
                }
            }

            base.Dispose(disposing);
        }

        // ============================================================
        // INITIALIZE COMPONENT
        // ============================================================

        private void InitializeComponent()
        {
            this.components =
                new System.ComponentModel.Container();

            this.panelPrincipal =
                new System.Windows.Forms.Panel();

            this.panelFormulario =
                new System.Windows.Forms.Panel();

            this.panelPreview =
                new System.Windows.Forms.Panel();

            this.lblTitulo =
                new System.Windows.Forms.Label();

            this.lblSubtitulo =
                new System.Windows.Forms.Label();

            this.lblSSID =
                new System.Windows.Forms.Label();

            this.txtSSID =
                new System.Windows.Forms.TextBox();

            this.lblPass =
                new System.Windows.Forms.Label();

            this.txtPassword =
                new System.Windows.Forms.TextBox();

            this.lblSeguridad =
                new System.Windows.Forms.Label();

            this.rbWPA =
                new System.Windows.Forms.RadioButton();

            this.rbWEP =
                new System.Windows.Forms.RadioButton();

            this.chkOculto =
                new System.Windows.Forms.CheckBox();

            this.btnGenerarWifi =
                new System.Windows.Forms.Button();

            this.lblPreviewTitulo =
                new System.Windows.Forms.Label();

            this.lblPreviewSubtitulo =
                new System.Windows.Forms.Label();

            this.picWifiQR =
                new System.Windows.Forms.PictureBox();

            this.btnGuardarWifiQR =
                new System.Windows.Forms.Button();

            this.lblEstado =
                new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)
                (this.picWifiQR)).BeginInit();

            this.panelPrincipal.SuspendLayout();
            this.panelFormulario.SuspendLayout();
            this.panelPreview.SuspendLayout();

            this.SuspendLayout();

            // ========================================================
            // PANEL PRINCIPAL
            // ========================================================

            this.panelPrincipal.BackColor =
                System.Drawing.Color.FromArgb(
                    245,
                    247,
                    250
                );

            this.panelPrincipal.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.panelPrincipal.Location =
                new System.Drawing.Point(0, 0);

            this.panelPrincipal.Name =
                "panelPrincipal";

            this.panelPrincipal.Padding =
                new System.Windows.Forms.Padding(24);

            this.panelPrincipal.Size =
                new System.Drawing.Size(
                    780,
                    500
                );

            this.panelPrincipal.TabIndex = 0;

            // ========================================================
            // PANEL FORMULARIO
            // ========================================================

            this.panelFormulario.BackColor =
                System.Drawing.Color.White;

            this.panelFormulario.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.panelFormulario.Location =
                new System.Drawing.Point(
                    24,
                    24
                );

            this.panelFormulario.Name =
                "panelFormulario";

            this.panelFormulario.Size =
                new System.Drawing.Size(
                    350,
                    452
                );

            this.panelFormulario.TabIndex = 0;

            // ========================================================
            // TÍTULO
            // ========================================================

            this.lblTitulo.AutoSize =
                true;

            this.lblTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    18F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    17,
                    24,
                    39
                );

            this.lblTitulo.Location =
                new System.Drawing.Point(
                    25,
                    22
                );

            this.lblTitulo.Name =
                "lblTitulo";

            this.lblTitulo.Size =
                new System.Drawing.Size(
                    170,
                    32
                );

            this.lblTitulo.TabIndex = 0;

            this.lblTitulo.Text =
                "QR WiFi";

            // ========================================================
            // SUBTÍTULO
            // ========================================================

            this.lblSubtitulo.AutoSize =
                true;

            this.lblSubtitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F
                );

            this.lblSubtitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    107,
                    114,
                    128
                );

            this.lblSubtitulo.Location =
                new System.Drawing.Point(
                    27,
                    57
                );

            this.lblSubtitulo.Name =
                "lblSubtitulo";

            this.lblSubtitulo.Size =
                new System.Drawing.Size(
                    270,
                    17
                );

            this.lblSubtitulo.TabIndex = 1;

            this.lblSubtitulo.Text =
                "Genera un código para compartir tu WiFi";

            // ========================================================
            // LABEL SSID
            // ========================================================

            this.lblSSID.AutoSize =
                true;

            this.lblSSID.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9.5F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblSSID.ForeColor =
                System.Drawing.Color.FromArgb(
                    55,
                    65,
                    81
                );

            this.lblSSID.Location =
                new System.Drawing.Point(
                    27,
                    100
                );

            this.lblSSID.Name =
                "lblSSID";

            this.lblSSID.Size =
                new System.Drawing.Size(
                    150,
                    17
                );

            this.lblSSID.TabIndex = 2;

            this.lblSSID.Text =
                "Nombre de red (SSID)";

            // ========================================================
            // TEXTBOX SSID
            // ========================================================

            this.txtSSID.BackColor =
                System.Drawing.Color.White;

            this.txtSSID.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtSSID.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10.5F
                );

            this.txtSSID.ForeColor =
                System.Drawing.Color.FromArgb(
                    31,
                    41,
                    55
                );

            this.txtSSID.Location =
                new System.Drawing.Point(
                    27,
                    124
                );

            this.txtSSID.Name =
                "txtSSID";

            this.txtSSID.Size =
                new System.Drawing.Size(
                    292,
                    26
                );

            this.txtSSID.TabIndex = 3;

            // ========================================================
            // LABEL PASSWORD
            // ========================================================

            this.lblPass.AutoSize =
                true;

            this.lblPass.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9.5F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblPass.ForeColor =
                System.Drawing.Color.FromArgb(
                    55,
                    65,
                    81
                );

            this.lblPass.Location =
                new System.Drawing.Point(
                    27,
                    166
                );

            this.lblPass.Name =
                "lblPass";

            this.lblPass.Size =
                new System.Drawing.Size(
                    80,
                    17
                );

            this.lblPass.TabIndex = 4;

            this.lblPass.Text =
                "Contraseña";

            // ========================================================
            // TEXTBOX PASSWORD
            // ========================================================

            this.txtPassword.BackColor =
                System.Drawing.Color.White;

            this.txtPassword.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtPassword.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    10.5F
                );

            this.txtPassword.ForeColor =
                System.Drawing.Color.FromArgb(
                    31,
                    41,
                    55
                );

            this.txtPassword.Location =
                new System.Drawing.Point(
                    27,
                    190
                );

            this.txtPassword.Name =
                "txtPassword";

            this.txtPassword.Size =
                new System.Drawing.Size(
                    292,
                    26
                );

            this.txtPassword.TabIndex = 5;

            this.txtPassword.UseSystemPasswordChar =
                true;

            // ========================================================
            // LABEL SEGURIDAD
            // ========================================================

            this.lblSeguridad.AutoSize =
                true;

            this.lblSeguridad.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    9.5F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblSeguridad.ForeColor =
                System.Drawing.Color.FromArgb(
                    55,
                    65,
                    81
                );

            this.lblSeguridad.Location =
                new System.Drawing.Point(
                    27,
                    232
                );

            this.lblSeguridad.Name =
                "lblSeguridad";

            this.lblSeguridad.Size =
                new System.Drawing.Size(
                    150,
                    17
                );

            this.lblSeguridad.TabIndex = 6;

            this.lblSeguridad.Text =
                "Tipo de seguridad";

            // ========================================================
            // RADIO WPA
            // ========================================================

            this.rbWPA.AutoSize =
                true;

            this.rbWPA.Checked =
                true;

            this.rbWPA.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F
                );

            this.rbWPA.ForeColor =
                System.Drawing.Color.FromArgb(
                    55,
                    65,
                    81
                );

            this.rbWPA.Location =
                new System.Drawing.Point(
                    27,
                    258
                );

            this.rbWPA.Name =
                "rbWPA";

            this.rbWPA.Size =
                new System.Drawing.Size(
                    98,
                    21
                );

            this.rbWPA.TabIndex = 7;

            this.rbWPA.TabStop =
                true;

            this.rbWPA.Text =
                "WPA / WPA2";

            this.rbWPA.UseVisualStyleBackColor =
                true;

            // ========================================================
            // RADIO WEP
            // ========================================================

            this.rbWEP.AutoSize =
                true;

            this.rbWEP.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F
                );

            this.rbWEP.ForeColor =
                System.Drawing.Color.FromArgb(
                    55,
                    65,
                    81
                );

            this.rbWEP.Location =
                new System.Drawing.Point(
                    145,
                    258
                );

            this.rbWEP.Name =
                "rbWEP";

            this.rbWEP.Size =
                new System.Drawing.Size(
                    55,
                    21
                );

            this.rbWEP.TabIndex = 8;

            this.rbWEP.Text =
                "WEP";

            this.rbWEP.UseVisualStyleBackColor =
                true;

            // ========================================================
            // CHECKBOX OCULTO
            // ========================================================

            this.chkOculto.AutoSize =
                true;

            this.chkOculto.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9.5F
                );

            this.chkOculto.ForeColor =
                System.Drawing.Color.FromArgb(
                    55,
                    65,
                    81
                );

            this.chkOculto.Location =
                new System.Drawing.Point(
                    27,
                    294
                );

            this.chkOculto.Name =
                "chkOculto";

            this.chkOculto.Size =
                new System.Drawing.Size(
                    100,
                    21
                );

            this.chkOculto.TabIndex = 9;

            this.chkOculto.Text =
                "Red oculta";

            this.chkOculto.UseVisualStyleBackColor =
                true;

            // ========================================================
            // BOTÓN GENERAR
            // ========================================================

            this.btnGenerarWifi.BackColor =
                System.Drawing.Color.FromArgb(
                    15,
                    118,
                    110
                );

            this.btnGenerarWifi.FlatAppearance.BorderSize =
                0;

            this.btnGenerarWifi.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnGenerarWifi.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10.5F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnGenerarWifi.ForeColor =
                System.Drawing.Color.White;

            this.btnGenerarWifi.Location =
                new System.Drawing.Point(
                    27,
                    342
                );

            this.btnGenerarWifi.Name =
                "btnGenerarWifi";

            this.btnGenerarWifi.Size =
                new System.Drawing.Size(
                    292,
                    42
                );

            this.btnGenerarWifi.TabIndex = 10;

            this.btnGenerarWifi.Text =
                "▣  Generar código QR";

            this.btnGenerarWifi.UseVisualStyleBackColor =
                false;

            this.btnGenerarWifi.Cursor =
                Cursors.Hand;

            this.btnGenerarWifi.Click +=
                new System.EventHandler(
                    this.btnGenerarWifi_Click
                );

            // ========================================================
            // PANEL PREVIEW
            // ========================================================

            this.panelPreview.BackColor =
                System.Drawing.Color.White;

            this.panelPreview.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.panelPreview.Location =
                new System.Drawing.Point(
                    390,
                    24
                );

            this.panelPreview.Name =
                "panelPreview";

            this.panelPreview.Size =
                new System.Drawing.Size(
                    366,
                    452
                );

            this.panelPreview.TabIndex = 1;

            // ========================================================
            // PREVIEW TITLE
            // ========================================================

            this.lblPreviewTitulo.AutoSize =
                true;

            this.lblPreviewTitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    15F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblPreviewTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    17,
                    24,
                    39
                );

            this.lblPreviewTitulo.Location =
                new System.Drawing.Point(
                    28,
                    22
                );

            this.lblPreviewTitulo.Name =
                "lblPreviewTitulo";

            this.lblPreviewTitulo.Size =
                new System.Drawing.Size(
                    135,
                    28
                );

            this.lblPreviewTitulo.TabIndex = 0;

            this.lblPreviewTitulo.Text =
                "Vista previa";

            // ========================================================
            // PREVIEW SUBTITLE
            // ========================================================

            this.lblPreviewSubtitulo.AutoSize =
                true;

            this.lblPreviewSubtitulo.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F
                );

            this.lblPreviewSubtitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    107,
                    114,
                    128
                );

            this.lblPreviewSubtitulo.Location =
                new System.Drawing.Point(
                    30,
                    51
                );

            this.lblPreviewSubtitulo.Name =
                "lblPreviewSubtitulo";

            this.lblPreviewSubtitulo.Size =
                new System.Drawing.Size(
                    250,
                    15
                );

            this.lblPreviewSubtitulo.TabIndex = 1;

            this.lblPreviewSubtitulo.Text =
                "Escanea este código para conectarte";

            // ========================================================
            // QR
            // ========================================================

            this.picWifiQR.BackColor =
                System.Drawing.Color.White;

            this.picWifiQR.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.picWifiQR.Location =
                new System.Drawing.Point(
                    58,
                    82
                );

            this.picWifiQR.Name =
                "picWifiQR";

            this.picWifiQR.Size =
                new System.Drawing.Size(
                    250,
                    250
                );

            this.picWifiQR.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.picWifiQR.TabIndex = 2;

            this.picWifiQR.TabStop = false;

            // ========================================================
            // ESTADO
            // ========================================================

            this.lblEstado.AutoSize =
                true;

            this.lblEstado.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F
                );

            this.lblEstado.ForeColor =
                System.Drawing.Color.FromArgb(
                    107,
                    114,
                    128
                );

            this.lblEstado.Location =
                new System.Drawing.Point(
                    30,
                    346
                );

            this.lblEstado.Name =
                "lblEstado";

            this.lblEstado.Size =
                new System.Drawing.Size(
                    200,
                    15
                );

            this.lblEstado.TabIndex = 3;

            this.lblEstado.Text =
                "QR no generado";

            // ========================================================
            // BOTÓN GUARDAR
            // ========================================================

            this.btnGuardarWifiQR.BackColor =
                System.Drawing.Color.FromArgb(
                    243,
                    244,
                    246
                );

            this.btnGuardarWifiQR.FlatAppearance.BorderColor =
                System.Drawing.Color.FromArgb(
                    209,
                    213,
                    219
                );

            this.btnGuardarWifiQR.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnGuardarWifiQR.Font =
                new System.Drawing.Font(
                    "Segoe UI Semibold",
                    10F,
                    System.Drawing.FontStyle.Bold
                );

            this.btnGuardarWifiQR.ForeColor =
                System.Drawing.Color.FromArgb(
                    31,
                    41,
                    55
                );

            this.btnGuardarWifiQR.Location =
                new System.Drawing.Point(
                    30,
                    377
                );

            this.btnGuardarWifiQR.Name =
                "btnGuardarWifiQR";

            this.btnGuardarWifiQR.Size =
                new System.Drawing.Size(
                    306,
                    40
                );

            this.btnGuardarWifiQR.TabIndex = 4;

            this.btnGuardarWifiQR.Text =
                "💾  Guardar código QR";

            this.btnGuardarWifiQR.UseVisualStyleBackColor =
                false;

            this.btnGuardarWifiQR.Cursor =
                Cursors.Hand;

            this.btnGuardarWifiQR.Click +=
                new System.EventHandler(
                    this.btnGuardarWifiQR_Click
                );

            // ========================================================
            // AGREGAR CONTROLES AL FORMULARIO
            // ========================================================

            this.panelFormulario.Controls.Add(
                this.lblTitulo
            );

            this.panelFormulario.Controls.Add(
                this.lblSubtitulo
            );

            this.panelFormulario.Controls.Add(
                this.lblSSID
            );

            this.panelFormulario.Controls.Add(
                this.txtSSID
            );

            this.panelFormulario.Controls.Add(
                this.lblPass
            );

            this.panelFormulario.Controls.Add(
                this.txtPassword
            );

            this.panelFormulario.Controls.Add(
                this.lblSeguridad
            );

            this.panelFormulario.Controls.Add(
                this.rbWPA
            );

            this.panelFormulario.Controls.Add(
                this.rbWEP
            );

            this.panelFormulario.Controls.Add(
                this.chkOculto
            );

            this.panelFormulario.Controls.Add(
                this.btnGenerarWifi
            );

            this.panelPreview.Controls.Add(
                this.lblPreviewTitulo
            );

            this.panelPreview.Controls.Add(
                this.lblPreviewSubtitulo
            );

            this.panelPreview.Controls.Add(
                this.picWifiQR
            );

            this.panelPreview.Controls.Add(
                this.lblEstado
            );

            this.panelPreview.Controls.Add(
                this.btnGuardarWifiQR
            );

            this.panelPrincipal.Controls.Add(
                this.panelFormulario
            );

            this.panelPrincipal.Controls.Add(
                this.panelPreview
            );

            // ========================================================
            // FORM
            // ========================================================

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(
                    7F,
                    15F
                );

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(
                    245,
                    247,
                    250
                );

            this.ClientSize =
                new System.Drawing.Size(
                    780,
                    500
                );

            this.Controls.Add(
                this.panelPrincipal
            );

            this.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F
                );

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedDialog;

            this.MaximizeBox =
                false;

            this.MinimizeBox =
                false;

            this.Name =
                "FrmWifiQR";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text =
                "QR WiFi | Generador";

            this.panelPreview.ResumeLayout(false);
            this.panelPreview.PerformLayout();

            this.panelFormulario.ResumeLayout(false);
            this.panelFormulario.PerformLayout();

            this.panelPrincipal.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)
                (this.picWifiQR)).EndInit();

            this.ResumeLayout(false);
        }
    }
}