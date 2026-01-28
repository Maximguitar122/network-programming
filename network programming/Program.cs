using System;
using System.Diagnostics.Metrics;
using System.Net; 
using System.Net.Sockets; 
using System.Text; 
class Server
{
    const int BUFFER = 512;
    const int PORT = 27015;

    static void Main()
    {
        var ipAddress = IPAddress.Any;
        var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        
        var localEndPoint = new IPEndPoint(IPAddress.Any, PORT);
        listener.Bind(localEndPoint);
        Console.WriteLine("Сервер прив'язано");

        listener.Listen(10);
        var ClientSocket = listener.Accept();
        Console.WriteLine("Підключення з клієнтською програмою встановлено успішно!");

        listener.Close();
        var Buffer = new byte[BUFFER];
        int bytesReceived = ClientSocket.Receive(Buffer);
        if (bytesReceived > 0)
        {
            string message = Encoding.UTF8.GetString(Buffer, 0, bytesReceived);
            Console.WriteLine($"Процес клієнта надіслав повідомлення: {message}"); 
            int number = int.Parse(message);
            int result = number + 1;

            string transformation = result.ToString();
            ClientSocket.Send(Encoding.UTF8.GetBytes(transformation));
            Console.WriteLine($"Сервер надіслав: {transformation}");
        }
        ClientSocket.Close();
        Console.WriteLine("З'єднання закрито");
    }
}