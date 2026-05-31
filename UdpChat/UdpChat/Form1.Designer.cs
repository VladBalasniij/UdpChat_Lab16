namespace UdpChat
{
    partial class Form1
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

            this.lblName         = new System.Windows.Forms.Label();
            this.userNameTextBox = new System.Windows.Forms.TextBox();
            this.loginButton     = new System.Windows.Forms.Button();
            this.logoutButton    = new System.Windows.Forms.Button();
            this.chatTextBox     = new System.Windows.Forms.RichTextBox();
            this.messageTextBox  = new System.Windows.Forms.TextBox();
            this.sendButton      = new System.Windows.Forms.Button();
            this.settingsButton  = new System.Windows.Forms.Button();
            this.clearButton     = new System.Windows.Forms.Button();
            this.pnlTop          = new System.Windows.Forms.Panel();
            this.pnlBottom       = new System.Windows.Forms.Panel();
            this.statusLabel     = new System.Windows.Forms.Label();

            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // ── FORM ─────────────────────────────────────────────────────────
            this.Text            = "UDP Чат";
            this.Size            = new System.Drawing.Size(620, 520);
            this.MinimumSize     = new System.Drawing.Size(500, 420);
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font            = new System.Drawing.Font("Segoe UI", 9.5F);
            this.BackColor       = System.Drawing.Color.FromArgb(245, 247, 250);
            this.FormClosing    += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            // ── TOP PANEL ────────────────────────────────────────────────────
            this.pnlTop.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height    = 52;
            this.pnlTop.Padding   = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);

            this.lblName.Text      = "Введіть ім'я:";
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location  = new System.Drawing.Point(10, 14);
            this.lblName.Size      = new System.Drawing.Size(90, 22);
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.userNameTextBox.Location    = new System.Drawing.Point(106, 12);
            this.userNameTextBox.Size        = new System.Drawing.Size(180, 26);
            this.userNameTextBox.MaxLength   = 32;
            this.userNameTextBox.Font        = new System.Drawing.Font("Segoe UI", 10F);

            this.loginButton.Text      = "Вхід";
            this.loginButton.Location  = new System.Drawing.Point(294, 11);
            this.loginButton.Size      = new System.Drawing.Size(80, 28);
            this.loginButton.BackColor = System.Drawing.Color.White;
            this.loginButton.ForeColor = System.Drawing.Color.FromArgb(30, 136, 229);
            this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.loginButton.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.loginButton.Click    += new System.EventHandler(this.loginButton_Click);

            this.logoutButton.Text      = "Вихід";
            this.logoutButton.Location  = new System.Drawing.Point(382, 11);
            this.logoutButton.Size      = new System.Drawing.Size(80, 28);
            this.logoutButton.BackColor = System.Drawing.Color.FromArgb(239, 83, 80);
            this.logoutButton.ForeColor = System.Drawing.Color.White;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutButton.FlatAppearance.BorderColor = System.Drawing.Color.Transparent;
            this.logoutButton.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.logoutButton.Click    += new System.EventHandler(this.logoutButton_Click);

            this.settingsButton.Text      = "⚙";
            this.settingsButton.Location  = new System.Drawing.Point(470, 11);
            this.settingsButton.Size      = new System.Drawing.Size(36, 28);
            this.settingsButton.BackColor = System.Drawing.Color.White;
            this.settingsButton.ForeColor = System.Drawing.Color.FromArgb(30, 136, 229);
            this.settingsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingsButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.settingsButton.Font      = new System.Drawing.Font("Segoe UI", 13F);
            this.settingsButton.Click    += new System.EventHandler(this.settingsButton_Click);

            this.clearButton.Text      = "🗑";
            this.clearButton.Location  = new System.Drawing.Point(514, 11);
            this.clearButton.Size      = new System.Drawing.Size(36, 28);
            this.clearButton.BackColor = System.Drawing.Color.White;
            this.clearButton.ForeColor = System.Drawing.Color.Gray;
            this.clearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearButton.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.clearButton.Font      = new System.Drawing.Font("Segoe UI", 11F);
            this.clearButton.Click    += new System.EventHandler(this.clearButton_Click);

            this.pnlTop.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblName, this.userNameTextBox,
                this.loginButton, this.logoutButton,
                this.settingsButton, this.clearButton
            });

            // ── chatTextBox ──────────────────────────────────────────────────
            this.chatTextBox.Dock            = System.Windows.Forms.DockStyle.Fill;
            this.chatTextBox.BackColor       = System.Drawing.Color.White;
            this.chatTextBox.BorderStyle     = System.Windows.Forms.BorderStyle.None;
            this.chatTextBox.ReadOnly        = true;
            this.chatTextBox.ScrollBars      = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.chatTextBox.Font            = new System.Drawing.Font("Segoe UI", 10F);
            this.chatTextBox.Padding         = new System.Windows.Forms.Padding(8);

            // ── BOTTOM PANEL ─────────────────────────────────────────────────
            this.pnlBottom.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Height    = 50;
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(236, 239, 241);
            this.pnlBottom.Padding   = new System.Windows.Forms.Padding(8, 9, 8, 9);

            this.messageTextBox.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.messageTextBox.Font      = new System.Drawing.Font("Segoe UI", 10.5F);
            this.messageTextBox.MaxLength = 512;
            this.messageTextBox.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.messageTextBox_KeyDown);

            this.sendButton.Text      = "Надіслати";
            this.sendButton.Dock      = System.Windows.Forms.DockStyle.Right;
            this.sendButton.Width     = 105;
            this.sendButton.BackColor = System.Drawing.Color.FromArgb(30, 136, 229);
            this.sendButton.ForeColor = System.Drawing.Color.White;
            this.sendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendButton.FlatAppearance.BorderSize = 0;
            this.sendButton.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.sendButton.Click    += new System.EventHandler(this.sendButton_Click);

            this.pnlBottom.Controls.Add(this.messageTextBox);
            this.pnlBottom.Controls.Add(this.sendButton);

            // ── statusLabel ──────────────────────────────────────────────────
            this.statusLabel.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.statusLabel.Height    = 20;
            this.statusLabel.BackColor = System.Drawing.Color.FromArgb(200, 210, 220);
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.statusLabel.Font      = new System.Drawing.Font("Segoe UI", 7.5F);
            this.statusLabel.Text      = "  Лабораторна робота №16 — UDP Чат (Multicast)";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ── Add to Form ──────────────────────────────────────────────────
            this.Controls.Add(this.chatTextBox);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.pnlTop);

            this.pnlTop.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label       lblName;
        private System.Windows.Forms.TextBox     userNameTextBox;
        private System.Windows.Forms.Button      loginButton;
        private System.Windows.Forms.Button      logoutButton;
        private System.Windows.Forms.Button      sendButton;
        private System.Windows.Forms.Button      settingsButton;
        private System.Windows.Forms.Button      clearButton;
        private System.Windows.Forms.RichTextBox chatTextBox;
        private System.Windows.Forms.TextBox     messageTextBox;
        private System.Windows.Forms.Panel       pnlTop;
        private System.Windows.Forms.Panel       pnlBottom;
        private System.Windows.Forms.Label       statusLabel;
    }
}
