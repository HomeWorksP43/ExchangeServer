// See https://aka.ms/new-console-template for more information

using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using ExchangeServer;
Console.OutputEncoding = Encoding.UTF8;
const string USERNAME = "admin";
const string PASSWORD = "admin1111";


HttpClient clientHttp = new HttpClient();
int port = 3800;
Console.Write("Enter limit of clients:");
int? maxClients = int.Parse(Console.ReadLine());
int currentClients = 0;
TcpListener listener = new TcpListener(IPAddress.Any, port);
listener.Start();
Console.WriteLine("Server is listening........");
while (true)
{
    TcpClient client = listener.AcceptTcpClient();
    NetworkStream ns = client.GetStream();
    StreamReader reader = new StreamReader(ns);
    StreamWriter writer = new StreamWriter(ns);
    writer.AutoFlush = true;
    writer.WriteLine("Enter username:");
    string? username = reader.ReadLine();
    writer.WriteLine("Enter password:");
    string? password = reader.ReadLine();
    if (Interlocked.CompareExchange(ref currentClients, 0, 0) < maxClients && password == PASSWORD && username == USERNAME)
    {
        writer.WriteLine("Welcome to Exchange Server!");
        _ = Task.Run(() => HandleConnect(client,reader, writer));
    }
    else
    {
        writer.WriteLine("Server is busy now.Try again later");
        client.Close();
    }
}

async Task HandleConnect(TcpClient client,StreamReader reader, StreamWriter writer)
{
    Interlocked.Increment(ref currentClients);
    
    int limit = 4;
    Console.WriteLine($"[{DateTime.Now}]|Client:{client.Client.RemoteEndPoint}|-connected");
try
{

    while (true)
    {
            string? message = reader.ReadLine();
            if (message == null)
            {
                Console.WriteLine($"[{DateTime.Now}]|Client:{client.Client.RemoteEndPoint}|-disconnected");
                break;
            }
            

            if (message == "exit")
            {
                Console.WriteLine($"[{DateTime.Now}]|Client:{client.Client.RemoteEndPoint}|-disconnected");
                break;
            }
            
            if (limit == 0)
            {
                writer.WriteLine($"[{DateTime.Now}]:limit reached,try again in one minute");
                await Task.Delay(TimeSpan.FromMinutes(1));
                limit = 4;
                continue;
            }
            
            
            
            Console.WriteLine($"[{client.Client.RemoteEndPoint},{DateTime.Now.ToShortTimeString()}]:{message}");
            if (message == "USD EURO")
            {
                limit--;
                try
                {
                    var response = await clientHttp.GetStringAsync("https://api.exchangerate-api.com/v4/latest/USD");
                    var data = JsonSerializer.Deserialize<ResponseData>(response);
                    decimal usdToEur = data.Rates["EUR"];
                    writer.WriteLine($"(Date:${data.Date})| 1 USD = {usdToEur} EURO");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }
            }
            else if (message == "EURO USD")
            {
                limit--;
                try
                {
                    var response = await clientHttp.GetStringAsync("https://api.exchangerate-api.com/v4/latest/USD");
                    var data = JsonSerializer.Deserialize<ResponseData>(response);
                    decimal eurToUsd = 1 / data.Rates["EUR"];
                    writer.WriteLine($"(Date:${data.Date})| 1 EURO = {eurToUsd} USD");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    throw;
                }
            }
            else
            {
                limit--;
                writer.WriteLine("Unknown currency");
            }
    }

} catch (Exception e)
{
        Console.WriteLine(e);
        throw;
}
finally{
        client.Close();
        Interlocked.Decrement(ref currentClients);
    }    
}
