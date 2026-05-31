namespace UdpChat
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblHostH     = new System.Windows.Forms.Label();
            this.tbHost       = new System.Windows.Forms.TextBox();
            this.lblLocPort   = new System.Windows.Forms.Label();
            this.tbLocalPort  = new System.Windows.Forms.TextBox();
            this.lblRemPort   = new System.Windows.Forms.Label();
            this.tbRemotePort = new System.Windows.Forms.TextBox();
            this.lblTtl       = new System.Windows.Forms.Label();
            this.tbTtl        = new System.Windows.Forms.TextBox();
            this.lblFont      = new System.Windows.Forms.Label();
            this.lblFontPreview = new System.Windows.Forms.Label();
            this.btnChooseFont  = new System.Windows.Forms.Button();
            this.lblLog       = new System.Windows.Forms.Label();
            this.tbLogFile    = new System.Windows.Forms.TextBox();
            this.btnBrowseLog = new System.Windows.Forms.Button();
            this.btnOK        = new System.Windows.Forms.Button();
            this.btnCancel    = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.Text            = "Налаштування чату";
            this.Size            = new System.Drawing.Size(430, 320);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Font            = new System.Drawing.Font("Segoe UI", 9.5F);
            this.BackColor       = System.Drawing.Color.FromArgb(245, 247, 250);

            int lx = 14, tx = 170, tw = 160, rh = 36, y = 16;

            // Host
            SetLabel(this.lblHostH, "Multicast адреса:", lx, y);
            SetTextBox(this.tbHost, tx, y, tw);
            y += rh;

            // Local Port
            SetLabel(this.lblLocPort, "Локальний порт:", lx, y);
            SetTextBox(this.tbLocalPort, tx, y, 70);
            y += rh;

            // Remote Port
            SetLabel(this.lblRemPort, "Віддалений порт:", lx, y);
            SetTextBox(this.tbRemotePort, tx, y, 70);
            y += rh;

            // TTL
            SetLabel(this.lblTtl, "TTL:", lx, y);
            SetTextBox(this.tbTtl, tx, y, 50);
            y += rh;

            // Font
            SetLabel(this.lblFont, "Шрифт чату:", lx, y);
            this.lblFontPreview.Location  = new System.Drawing.Point(tx, y + 3);
            this.lblFontPreview.Size      = new System.Drawing.Size(tw - 5, 22);
            this.lblFontPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFontPreview.BackColor   = System.Drawing.Color.White;
            this.btnChooseFont.Text         = "Обрати…";
            this.btnChooseFont.Location     = new System.Drawing.Point(tx + tw + 4, y);
            this.btnChooseFont.Size         = new System.Drawing.Size(72, 26);
            this.btnChooseFont.FlatStyle    = System.Windows.Forms.FlatStyle.Flat;
            this.btnChooseFont.Click       += new System.EventHandler(this.btnChooseFont_Click);
            y += rh;

            // Log file
            SetLabel(this.lblLog, "Файл логу:", lx, y);
            this.tbLogFile.Location = new System.Drawing.Point(tx, y);
            this.tbLogFile.Size     = new System.Drawing.Size(tw - 5, 24);
            this.btnBrowseLog.Text      = "…";
            this.btnBrowseLog.Location  = new System.Drawing.Point(tx + tw + 4, y);
            this.btnBrowseLog.Size      = new System.Drawing.Size(30, 26);
            this.btnBrowseLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseLog.Click    += new System.EventHandler(this.btnBrowseLog_Click);
            y += rh + 6;

            // OK / Cancel
            this.btnOK.Text      = "OK";
            this.btnOK.Location  = new System.Drawing.Point(tx, y);
            this.btnOK.Size      = new System.Drawing.Size(80, 30);
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnOK.Click    += new System.EventHandler(this.btnOK_Click);

            this.btnCancel.Text      = "Скасувати";
            this.btnCancel.Location  = new System.Drawing.Point(tx + 88, y);
            this.btnCancel.Size      = new System.Drawing.Size(90, 30);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Click    += new System.EventHandler(this.btnCancel_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblHostH, this.tbHost,
                this.lblLocPort, this.tbLocalPort,
                this.lblRemPort, this.tbRemotePort,
                this.lblTtl, this.tbTtl,
                this.lblFont, this.lblFontPreview, this.btnChooseFont,
                this.lblLog, this.tbLogFile, this.btnBrowseLog,
                this.btnOK, this.btnCancel,
            });

            this.ResumeLayout(false);
        }

        private void SetLabel(System.Windows.Forms.Label lbl, string text, int x, int y)
        {
            lbl.Text      = text;
            lbl.Location  = new System.Drawing.Point(x, y + 5);
            lbl.Size      = new System.Drawing.Size(150, 20);
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        }
        private void SetTextBox(System.Windows.Forms.TextBox tb, int x, int y, int w)
        {
            tb.Location = new System.Drawing.Point(x, y);
            tb.Size     = new System.Drawing.Size(w, 24);
        }

        private System.Windows.Forms.Label   lblHostH, lblLocPort, lblRemPort, lblTtl, lblFont, lblLog;
        private System.Windows.Forms.Label   lblFontPreview;
        private System.Windows.Forms.TextBox tbHost, tbLocalPort, tbRemotePort, tbTtl, tbLogFile;
        private System.Windows.Forms.Button  btnChooseFont, btnBrowseLog, btnOK, btnCancel;
    }
}
