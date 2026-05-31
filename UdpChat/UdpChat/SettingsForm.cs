using System;
using System.Drawing;
using System.Windows.Forms;

namespace UdpChat
{
    public partial class SettingsForm : Form
    {
        public string Host        { get; private set; }
        public int    LocalPort   { get; private set; }
        public int    RemotePort  { get; private set; }
        public int    Ttl         { get; private set; }
        public Font   ChatFont    { get; private set; }
        public string LogFilePath { get; private set; }

        private Font _previewFont;

        public SettingsForm(string host, int localPort, int remotePort, int ttl,
                            Font chatFont, string logFilePath)
        {
            InitializeComponent();
            // заповнити поточними значеннями
            tbHost.Text        = host;
            tbLocalPort.Text   = localPort.ToString();
            tbRemotePort.Text  = remotePort.ToString();
            tbTtl.Text         = ttl.ToString();
            tbLogFile.Text     = logFilePath;
            _previewFont       = chatFont;
            UpdateFontLabel();

            Host        = host;
            LocalPort   = localPort;
            RemotePort  = remotePort;
            Ttl         = ttl;
            ChatFont    = chatFont;
            LogFilePath = logFilePath;
        }

        private void UpdateFontLabel()
        {
            lblFontPreview.Text = $"{_previewFont.Name}, {(int)_previewFont.Size}pt";
            lblFontPreview.Font = new Font(_previewFont.FontFamily, 10F);
        }

        private void btnChooseFont_Click(object sender, EventArgs e)
        {
            using var dlg = new FontDialog();
            dlg.Font = _previewFont;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _previewFont = dlg.Font;
                UpdateFontLabel();
            }
        }

        private void btnBrowseLog_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog();
            dlg.Filter   = "Text files|*.txt|All files|*.*";
            dlg.FileName = tbLogFile.Text;
            if (dlg.ShowDialog() == DialogResult.OK)
                tbLogFile.Text = dlg.FileName;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbLocalPort.Text, out int lp) || lp < 1 || lp > 65535)
            { MessageBox.Show("Невірний локальний порт (1–65535).", "Помилка"); return; }
            if (!int.TryParse(tbRemotePort.Text, out int rp) || rp < 1 || rp > 65535)
            { MessageBox.Show("Невірний віддалений порт (1–65535).", "Помилка"); return; }
            if (!int.TryParse(tbTtl.Text, out int ttl) || ttl < 1 || ttl > 255)
            { MessageBox.Show("TTL має бути 1–255.", "Помилка"); return; }
            if (string.IsNullOrWhiteSpace(tbHost.Text))
            { MessageBox.Show("Введіть адресу Multicast.", "Помилка"); return; }

            Host        = tbHost.Text.Trim();
            LocalPort   = lp;
            RemotePort  = rp;
            Ttl         = ttl;
            ChatFont    = _previewFont;
            LogFilePath = tbLogFile.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
