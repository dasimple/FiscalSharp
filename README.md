For COM:

COMObject - Dixatrix.Fiscal.Trade.FiscalTradeClient

com.Connect("url"[, "httpUser"][, "httpPassword"][, timeoutSecs])
com.Authenticate("username", "password", "clientId"[, "notes"][, "retries"])

com.ExecuteAsJson("action")
com.ExecuteWithAsJson("action", "{...}")

com.GetGoodsAsJson()
com.AddFiscalReceiptAsJson(“{...}”)
com.GetFiscalReceiptsAsJson()
com.GetFiscalReceiptsByAsJson(type, start, end)
com.GetFiscalReceiptByCustomIdAsJson(“eguid”)
com.GetFiscalReceiptContentAsJson(“guid”)
com.OutputFiscalReceipt(“guid”, “type”)
com.SendFiscalReceipt(“guid”, “type”, “recipient”)

com.AddFiscalReportAsJson(type, start, end, comment)
com.GetFiscalReportsAsJson()
com.OutputFiscalReport(“guid”, “type”)
com.SendFiscalReport(“guid”, “recipient”)

com.AddReportAsJson(type, notes, comment)
com.GetReportsAsJson()
com.GetReportsByAsJson(type, start, end)
com.GetReportByCustomIdAsJson(“eguid”)
com.GetReportContentAsJson(“guid”)
com.OutputReport(“guid”, “type”)
com.SendReport(“guid”, “recipient”)

com.AddServiceReceiptAsJson(type, total, comment)
com.GetServiceReceiptsAsJson()
com.GetServiceReceiptsByAsJson(type, start, end)
com.GetServiceReceiptByCustomIdAsJson(“eguid”)
com.GetServiceReceiptContentAsJson(“guid”)
com.OutputServiceReceipt(“guid”, “type”)
com.SendServiceReceipt(“guid”, “recipient”)

com.CreateQrDraft(json)

# Test (PowerShell)

```
# Load the assembly
Add-Type -Path ".\Dixatrix.Fiscal.dll"

# Create the client instance
$client = New-Object Dixatrix.Fiscal.Trade.FiscalTradeClient

# Setup
$client.Connect(
    "https://my.dixatrix.com:9443/fisctrade/",
    "app",
    "wasea2023"
)
$client.Authenticate(
    "demo",
    "wasea",
    "2ce25078-ab21-4402-8205-962e6344760b",
    "Library C# demo"
)

# Get fiscal receipts
$client.GetFiscalReceiptsAsJson()
$client.GetGoodsAsJson()
$client.GetReportsAsJson()
# $client.AddReportAsJson('{"type":"2","notes":"","comment":"Andrusha testeaza po vtoromu"}')
# $client.OutputReport("...", "pdf")
# $client.OutputServiceReceipt("...", "html")
```
