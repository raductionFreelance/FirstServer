using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

IPAddress ipAddr = IPAddress.Parse("127.0.0.1");

IPEndPoint remoteEP = new IPEndPoint(ipAddr, 11000);

Socket sender = new Socket(ipAddr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

try
{
    sender.Connect(remoteEP);
    Console.WriteLine($"Підключено до {sender.RemoteEndPoint}");

    //1
    /*
    string message = "Привіт сервере!";
    byte[] msg = Encoding.UTF8.GetBytes(message);
    int byteSent = sender.Send(msg);

    byte[] bytes = new byte[1024];
    int byteRec = sender.Receive(bytes);
    Console.WriteLine($"Відповідь сервера: {Encoding.UTF8.GetString(bytes, 0, byteRec)}");
    */
    
    Console.WriteLine("Що Ви хочите отримати: дату(1) чи час(2)");
    string choice = Console.ReadLine();
    byte[] msg = Encoding.UTF8.GetBytes(choice);
    int byteSent = sender.Send(msg);
    
    byte[] bytes = new byte[1024];
    int byteRec = sender.Receive(bytes);
    Console.WriteLine($"Відповідь сервера: {Encoding.UTF8.GetString(bytes, 0, byteRec)}");

    sender.Shutdown(SocketShutdown.Both);
    sender.Close();
}
catch (Exception e)
{
    Console.WriteLine(e.ToString());
}