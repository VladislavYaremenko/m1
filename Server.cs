using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace TCP_Client;
class Program
{
    static void Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Сервер запущено. Очiкування пiдключення...");

        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine(request);
            string response = "помилка";
            if (request == "1")
            {
                response = $"{DateTime.Now:HH:mm}";
            }
            else if (request == "2")
            {
                response = $"{DateTime.Now:d}";
            }
            
            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);
            stream.Close();
            client.Close();
        }
    }
}
