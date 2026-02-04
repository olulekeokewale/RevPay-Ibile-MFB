namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class TransactionRequest
	{
		public TransactionRequest()
		{
			this.BillReferenceNo = "";
			this.ApproverID = string.Empty;
			this.Remark = string.Empty;
		}

		public TransactionRequest(string billRefNo, string remarks, string userID)
		{
			this.BillReferenceNo = billRefNo;
			this.ApproverID = userID;
			this.Remark = remarks;
		}
		public Int64 TransactionId { get; set; }	
        public string BillReferenceNo { get; set; }
		public string ApproverID { get; set; }
		public string Remark { get; set; }


	}
}
