using Opc.Ua.Server;
using Opc.UaFx;
using Opc.UaFx.Server;
using System.Runtime.InteropServices;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("OPC Server!");


var tempNode = new OpcDataVariableNode<double>(
    name: "Temperature",
    value: 25.0);

using var server = new OpcServer(tempNode);
server.Start();

while (true)
{
    if(tempNode.Value == 110)
        tempNode.Value = 50;
    else
        tempNode.Value++;
    
    Console.WriteLine($"Temperature: {tempNode.Value}");
    Thread.Sleep(1000);
}





