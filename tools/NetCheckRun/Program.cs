using System;
using System.Text;
using DnsDegistirici;

static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine(NetCheck.Run(new Bypass()));
    }
}
