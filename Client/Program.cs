using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        // Setting
        Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        // Connect
        IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9090);
        clientSocket.Connect(serverEndPoint);

        Console.WriteLine("Connected to server.");

        // Receive
        byte[] clientData = new byte[1024];
        int receivedBytes = clientSocket.Receive(clientData);

        string message = Encoding.UTF8.GetString(clientData, 0, receivedBytes);
        Console.WriteLine("Received: " + message);

        // Close
        clientSocket.Close();
    }
}
