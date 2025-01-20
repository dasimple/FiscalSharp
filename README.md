For COM:

COMObject - Dixatrix.Fiscal.Trade.FiscalTradeClient

com.Connect("url"[, "httpUser"][, "httpPassword"][, timeoutSecs])
com.Authenticate("username", "password", "clientId"[, "notes"])

com.ExecuteAsJson("action")
com.ExecuteAsJson("action", "{...}")

com.GetGoodsAsJson()
com.AddFiscalReceiptAsJson(“{...}”)
com.GetFiscalReceiptsAsJson()
com.GetFiscalReceiptByCustomIdAsJson(“eguid”)
com.GetFiscalReceiptContentAsJson(“guid”)
com.OutputFiscalReceipt(“guid”, “type”)
com.SendFiscalReceipt(“guid”, “type”, “recipient”)

com.AddFiscalReportAsJson(“{...}”)
com.GetFiscalReportsAsJson()
com.OutputFiscalReport(“guid”, “type”)
com.SendFiscalReport(“guid”, “type”, “recipient”)

com.AddReportAsJson(“{...}”)
com.GetReportsAsJson()
com.GetReportByCustomIdAsJson(“eguid”)
com.GetReportContentAsJson(“guid”)
com.OutputReport(“guid”, “type”)
com.SendReport(“guid”, “type”, “recipient”)

com.AddServiceReceiptAsJson(“{...}”)
com.GetServiceReceiptsAsJson()
com.GetServiceReceiptByCustomIdAsJson(“eguid”)
com.GetServiceReceiptContentAsJson(“guid”)
com.OutputServiceReceipt(“guid”, “type”)
com.SendServiceReceipt(“guid”, “type”, “recipient”)
