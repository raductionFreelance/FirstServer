using System.Net;
using System.Net.Sockets;
using System.Text;

using System;
using System.Text;
using System.Net;
using System.Net.Sockets;


IPAddress ipAddr = IPAddress.Parse("127.0.0.1");
IPEndPoint localEndPoint = new IPEndPoint(ipAddr, 11000);

Socket listener = new Socket(ipAddr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

try
{
    listener.Bind(localEndPoint);
    listener.Listen(10);
    Console.WriteLine("Сервер запущено!!!");

    Socket handler = listener.Accept();
    Console.WriteLine("Клієнт під'єднався!");

    byte[] bytes = new byte[1024];
    int bytesRec = handler.Receive(bytes);
    string data = Encoding.UTF8.GetString(bytes, 0, bytesRec);

    //1
    /*
    
    Console.WriteLine($"О {TimeOnly.FromDateTime(DateTime.Now).ToString("HH:mm")} було отримано: {data}");


    string response = "Повідомлення отримано";
    byte[] msg = Encoding.UTF8.GetBytes(response);
    handler.Send(msg);

    */

    //2

    if (data == "1")
    {
        string response = DateTime.Now.ToString("dd.MM.yyyy");
        byte[] msg = Encoding.UTF8.GetBytes(response);
        handler.Send(msg);
    }
    else if (data == "2") {
        string response = TimeOnly.FromDateTime(DateTime.Now).ToString("HH:mm");
        byte[] msg = Encoding.UTF8.GetBytes(response);
        handler.Send(msg);
    }
    else
    {
        string response = "Було введено некоректний запит!";
        byte[] msg = Encoding.UTF8.GetBytes(response);
        handler.Send(msg);
    }

    

    handler.Shutdown(SocketShutdown.Both);
    handler.Close();

    Console.WriteLine("Запит виведено");
}

catch (Exception e)
{
    Console.WriteLine(e.ToString());
}
