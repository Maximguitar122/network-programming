using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Cleint
{
    const int BUFFER = 512;
    const int PORT = 27015;

    static void Main()
    {
        var clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        var serverPoint = new IPEndPoint(IPAddress.Loopback, PORT);
        clientSocket.Connect(serverPoint);
        Console.WriteLine("Підключено до сервера!");
        Console.WriteLine("вводеіть число");
        string num = Console.ReadLine();  
        
        clientSocket.Send(Encoding.UTF8.GetBytes(num));
        Console.WriteLine($"Клієнт надіслав{num}");

        var buffer = new byte[BUFFER];
        int bytesReceived = clientSocket.Receive(buffer);

        if (bytesReceived > 0) {
            string transformation = Encoding.UTF8.GetString(buffer, 0, bytesReceived);
            Console.WriteLine($"Відповідь сервера: {transformation}");

        }
        clientSocket.Close();
        Console.WriteLine("Клієнт завершив роботу.");
    }
   
}