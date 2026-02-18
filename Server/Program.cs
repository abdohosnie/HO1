using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        // Setting
        Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        // Bind
        IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, 9090);
        serverSocket.Bind(localEndPoint);

        // Listen
        serverSocket.Listen(5);
        Console.WriteLine("Server is listening on port: 9090");

        // Accept
        Socket clientSocket = serverSocket.Accept();
        Console.WriteLine("Client connected!");

        // Send
        string message = "Hello";
        byte[] data = Encoding.UTF8.GetBytes(message);
        clientSocket.Send(data);

        Console.WriteLine("Message sent.");

        // Close
        clientSocket.Close();
        serverSocket.Close();
    }
}
