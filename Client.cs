using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TCP_client;
class Program
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        Console.WriteLine("Отримати дату або час(час - 1, дата - 2)?: ");
        string request = Console.ReadLine();
        byte[] data = Encoding.UTF8.GetBytes(request);
        stream.Write(data, 0, data.Length);
        byte[] buffer = new byte[1024];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);
        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
        Console.WriteLine(response);
        stream.Close();
        client.Close();
        Console.ReadKey();
    }
}
