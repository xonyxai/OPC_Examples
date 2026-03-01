
using Opc.UaFx;
using Opc.UaFx.Client;


// See https://aka.ms/new-console-template for more information
Console.WriteLine("OPC Client");


using var client = new OpcClient("opc.tcp://localhost:4840");
client.Connect();


while (true)
{
    var value = client.ReadNode("ns=2;s=Temperature").Value;
    Console.WriteLine($"Temperature: {value}");
    Thread.Sleep(1000);
}   