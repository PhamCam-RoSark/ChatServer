using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form

    {
        TcpClient client;
        NetworkStream stream;
        public Form1()
        {
            InitializeComponent();
        }

        // ===== BUTTON CONNECT =====
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient("127.0.0.1", 5000);
                stream = client.GetStream();

                Thread t = new Thread(Receive);
                t.IsBackground = true;
                t.Start();

                // gửi thông báo vào phòng
                string joinMsg = txtName.Text + " đã tham gia!";
                byte[] data = Encoding.UTF8.GetBytes(joinMsg);
                stream.Write(data, 0, data.Length);

                MessageBox.Show("Kết nối thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        // ===== BUTTON SEND =====
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (stream == null)
            {
                MessageBox.Show("Chưa kết nối!");
                return;
            }

            if (txtMessage.Text.Trim() == "") return;

            string time = DateTime.Now.ToString("HH:mm");
            string msg = "[" + time + "] " + txtName.Text + ": " + txtMessage.Text;

            // 👉 HIỂN THỊ LUÔN TRÊN MÀN HÌNH
            rtbChat.AppendText(msg + "\n");

            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);

            txtMessage.Clear();
        }
        // ===== BUTTON FILE =====
        private void btnFile_Click(object sender, EventArgs e)
        {
            if (stream == null)
            {
                MessageBox.Show("Chưa kết nối!");
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] fileData = File.ReadAllBytes(ofd.FileName);

                string header = "FILE|" + Path.GetFileName(ofd.FileName) + "|";
                byte[] headerData = Encoding.UTF8.GetBytes(header);

                stream.Write(headerData, 0, headerData.Length);
                stream.Write(fileData, 0, fileData.Length);
            }
        }
        // ===== TEXTBOX =====
        private void txtName_TextChanged(object sender, EventArgs e) { }

        private void txtMessage_TextChanged(object sender, EventArgs e) { }

        // ===== RICHTEXTBOX =====
        private void rtbChat_TextChanged(object sender, EventArgs e) { }

        // ===== FORM LOAD =====
        private void Form1_Load(object sender, EventArgs e) { }

        // ===== LABEL (nếu có) =====
        private void label1_Click(object sender, EventArgs e) { }

        private void Receive()
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                try
                {
                    int bytes = stream.Read(buffer, 0, buffer.Length);
                    if (bytes <= 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                    //Hiển Thị Dữ liệu Đẹp Hơn
                    Invoke(new Action(() =>
                    {
                        rtbChat.AppendText(msg + "\n");
                        rtbChat.SelectionStart = rtbChat.Text.Length;
                        rtbChat.ScrollToCaret();
                    }));
                }
                catch
                {
                    break;
                }
            }
        }
    }
}