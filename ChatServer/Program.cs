using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static TcpListener server;
    static List<TcpClient> clients = new List<TcpClient>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        server = new TcpListener(IPAddress.Any, 5000);
        server.Start();

        Console.WriteLine("Server đang chạy tại port 5000...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            clients.Add(client);

            Console.WriteLine("Client kết nối!");

            Thread t = new Thread(() => HandleClient(client));
            t.IsBackground = true;
            t.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        while (true)
        {
            try
            {
                int bytes = stream.Read(buffer, 0, buffer.Length);
                if (bytes == 0) break;

                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);

                Console.WriteLine(msg);

                Broadcast(msg, client);
            }
            catch
            {
                clients.Remove(client);
                Console.WriteLine("Client ngắt kết nối");
                break;
            }
        }
    }

    static void Broadcast(string msg, TcpClient sender)
    {
        foreach (var c in clients)
        {
            if (c == sender) continue; // không gửi lại cho chính nó, nếu gửi lại nó sẽ lặp 2 lần

            try
            {
                NetworkStream s = c.GetStream();
                byte[] data = Encoding.UTF8.GetBytes(msg);
                s.Write(data, 0, data.Length);
            }
            catch { }
        }
    }
}