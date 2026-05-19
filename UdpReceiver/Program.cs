using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace UdpReceiver
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int listenPort = 5000;

            using UdpClient udpClient = new UdpClient(listenPort);

            Console.WriteLine($"UDP Receiver listening on port {listenPort}...");

            while (true)
            {
                try
                {
                    IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

                    byte[] receivedBytes = udpClient.Receive(ref remoteEndPoint);

                    string json = Encoding.UTF8.GetString(receivedBytes);

                    MapObject? mapObject = JsonSerializer.Deserialize<MapObject>(json);

                    if (mapObject != null)
                    {
                        Console.WriteLine("----- DATA RECEIVED -----");
                        Console.WriteLine($"From      : {remoteEndPoint}");
                        Console.WriteLine($"Id        : {mapObject.Id}");
                        Console.WriteLine($"Name      : {mapObject.Name}");
                        Console.WriteLine($"Latitude  : {mapObject.Lat}");
                        Console.WriteLine($"Longitude : {mapObject.Lon}");
                        Console.WriteLine($"Distance  : {mapObject.Distance:F2} m");
                        Console.WriteLine($"Altitude  : {mapObject.Altitude:F2} m");
                        Console.WriteLine($"Speed     : {mapObject.Speed:F2} m/s");
                        Console.WriteLine();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}