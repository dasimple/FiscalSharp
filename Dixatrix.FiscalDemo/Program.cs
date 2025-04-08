using Dixatrix.Fiscal.Trade;
using System;

namespace Dixatrix.FiscalDemo
{
    internal class Program
    {
        internal static void Main()
        {
            try
            {
                var client = new FiscalTradeClient();
                client.Connect("https://my.dixatrix.com:9443/fisctrade/", "app", "wasea2023");
                client.Authenticate("demo", "wasea", "2ce25078-ab21-4402-8205-962e6344760b", "Library C# demo");
                //Console.WriteLine(client.GetFiscalReceiptsAsJson());
                //Console.WriteLine(client.GetGoodsAsJson());
                //Console.WriteLine(client.GetReportsAsJson());
                Console.WriteLine(client.GetFiscalReceiptsAsJson());
                //Console.WriteLine(client.AddReportAsJson("{\"type\":\"2\",\"notes\":\"\",\"comment\":\"Andrusha testeaza po vtoromu\"}"));
                //Console.WriteLine(client.OutputReport("...", "pdf"));
                //Console.WriteLine(client.OutputServiceReceipt("...", "html));
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: " + ex.ToString());
            }
        }
    }
}