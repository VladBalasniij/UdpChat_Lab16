using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UdpChat
{
    public partial class Form1 : Form
    {
        bool alive = false;
        UdpClient? client;

        // Параметри — можна змінити через вікно налаштувань
        int    localPort    = 8001;
        int    remotePort   = 8001;
        int    ttl          = 20;
        string host         = "235.5.5.1";
        string logFilePath  = "chat_log.txt";

        IPAddress groupAddress = IPAddress.Parse("235.5.5.1");
        string userName = "";

        public Form1()
        {
            InitializeComponent();
            loginButton.Enabled  = true;
            logoutButton.Enabled = false;
            sendButton.Enabled   = false;
            chatTextBox.ReadOnly = true;
            groupAddress = IPAddress.Parse(host);
        }

        // ── Вхід ─────────────────────────────────────────────────────────────
        private void loginButton_Click(object sender, EventArgs e)
        {
            userName = userNameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Введіть ім'я!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            userNameTextBox.ReadOnly = true;
            try
            {
                groupAddress = IPAddress.Parse(host);
                client = new UdpClient(localPort);
                client.JoinMulticastGroup(groupAddress, ttl);

                Task receiveTask = new Task(ReceiveMessages);
                receiveTask.Start();

                string message = userName + " увійшов у чат";
                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, host, remotePort);

                loginButton.Enabled  = false;
                logoutButton.Enabled = true;
                sendButton.Enabled   = true;
                settingsButton.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення:\n" + ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                userNameTextBox.ReadOnly = false;
            }
        }

        // ── Приймання повідомлень ─────────────────────────────────────────────
        private void ReceiveMessages()
        {
            alive = true;
            try
            {
                while (alive)
                {
                    IPEndPoint? remoteIp = null;
                    byte[] data = client!.Receive(ref remoteIp);
                    string message = Encoding.Unicode.GetString(data);

                    this.Invoke(new MethodInvoker(() =>
                    {
                        string time = DateTime.Now.ToString("HH:mm:ss");
                        string line = time + "  " + message;
                        chatTextBox.AppendText(line + "\r\n");
                        chatTextBox.ScrollToCaret();

                        // Зберегти у лог
                        try { File.AppendAllText(logFilePath, line + Environment.NewLine); }
                        catch { /* не критично */ }
                    }));
                }
            }
            catch (ObjectDisposedException)
            {
                if (!alive) return;
                throw;
            }
            catch (Exception ex)
            {
                if (alive)
                    this.Invoke(new MethodInvoker(() =>
                        MessageBox.Show(ex.Message, "Помилка прийому")));
            }
        }

        // ── Відправка повідомлення ────────────────────────────────────────────
        private void sendButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(messageTextBox.Text)) return;
            try
            {
                string message = $"{userName}: {messageTextBox.Text}";
                byte[] data = Encoding.Unicode.GetBytes(message);
                client!.Send(data, data.Length, host, remotePort);
                messageTextBox.Clear();
                messageTextBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка відправки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Enter у полі повідомлення — відправляє
        private void messageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && sendButton.Enabled)
            {
                e.SuppressKeyPress = true;
                sendButton_Click(sender, e);
            }
        }

        // ── Вихід ─────────────────────────────────────────────────────────────
        private void logoutButton_Click(object sender, EventArgs e) => ExitChat();

        private void ExitChat()
        {
            try
            {
                string message = userName + " покинув чат";
                byte[] data = Encoding.Unicode.GetBytes(message);
                client!.Send(data, data.Length, host, remotePort);
                client.DropMulticastGroup(groupAddress);
            }
            catch { }
            finally
            {
                alive = false;
                client?.Close();
                loginButton.Enabled      = true;
                logoutButton.Enabled     = false;
                sendButton.Enabled       = false;
                settingsButton.Enabled   = true;
                userNameTextBox.ReadOnly = false;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (alive) ExitChat();
        }

        // ── Налаштування ──────────────────────────────────────────────────────
        private void settingsButton_Click(object sender, EventArgs e)
        {
            using var dlg = new SettingsForm(host, localPort, remotePort, ttl,
                                             chatTextBox.Font, logFilePath);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                host        = dlg.Host;
                localPort   = dlg.LocalPort;
                remotePort  = dlg.RemotePort;
                ttl         = dlg.Ttl;
                logFilePath = dlg.LogFilePath;
                chatTextBox.Font = dlg.ChatFont;
                groupAddress = IPAddress.Parse(host);
            }
        }

        // ── Очистити чат ──────────────────────────────────────────────────────
        private void clearButton_Click(object sender, EventArgs e)
        {
            chatTextBox.Clear();
        }
    }
}
