using Dixatrix.Fiscal.Trade;

namespace Dixatrix.FiscalDemo
{
    internal class Program
    {
        internal static void Main()
        {
            var client = new FiscalTradeClient();
            client.Connect("http://my.dixatrix.com:9880/fisctrade", "app", "wasea2023");
            client.Authenticate("demo", "wasea", "2ce25078-ab21-4402-8205-962e6344760b", "Library C# demo");
            System.Console.WriteLine(client.GetGoodsAsJson());
        }
    }
}