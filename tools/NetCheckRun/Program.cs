using System;
using System.Text;
using DnsDegistirici;

static class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var b = new Bypass { Hosts = SiteList.Load, Log = m => Console.WriteLine("erişim: " + m) };
        if (args.Length > 0 && args[0] == "--erisim")
        {
            string err = b.Start();
            Console.WriteLine("Bypass.Start: " + (err ?? "tamam"));
        }
        try { Console.WriteLine(NetCheck.Run(b)); }
        finally { if (b.Running) b.Stop(); }
    }
}
