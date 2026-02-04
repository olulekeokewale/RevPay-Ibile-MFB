namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class AuthorizeTransactionResponse
	{
		public AuthorizeTransactionResponse()
		{
			this.BillReferenceNo = "";
			this.AssessmentRefNo = string.Empty;
			this.Status = string.Empty;
			this.StatusMessage = string.Empty;
			this.RetrievalReferenceNo = string.Empty;
			this.BillType = string.Empty;
		}
		public string BillReferenceNo { get; set; }
		public string AssessmentRefNo { get; set; }
		public string BillType { get; set; }

		public string Status { get; set; }
		public string StatusMessage { get; set; }
		public string RetrievalReferenceNo { get; set; }
		public string DateAuthorized { get; set; }
		public string TransactionAmount { get; set; }

    }
}
