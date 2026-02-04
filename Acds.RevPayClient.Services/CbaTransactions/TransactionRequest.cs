namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class AuthorizeTransactionRequest
	{
		public AuthorizeTransactionRequest()
		{
			this.BillReferenceNo = "";
			this.ApproverID = string.Empty;
			this.Remark = string.Empty;
		}

		public AuthorizeTransactionRequest(Int64 tranId, string billRefNo, string remarks, string revenueCode, string payerId, string payerName, string authorizedBy)
		{
			this.BillReferenceNo = billRefNo;
			this.ApproverID = authorizedBy;
			this.Remark = remarks;
			this.RevenueCode = revenueCode;
			this.PayerId = payerId;
			this.PayerName = payerName;
			TransactionID = tranId;

		}

		public Int64 TransactionID { get; set; }
		public string RevenueCode { get; set; }
		public string PayerId { get; set; }
		public string PayerName { get; set; }
		public string BillReferenceNo { get; set; }
		public string ApproverID { get; set; }
		public string Remark { get; set; }


	}
}
