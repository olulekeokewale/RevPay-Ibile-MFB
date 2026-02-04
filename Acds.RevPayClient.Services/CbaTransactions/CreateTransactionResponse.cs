namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class CreateTransactionResponse
	{
		public CreateTransactionResponse ()
		{
			this.BillReferenceNo = "";
			this.AssessmentRefNo = string.Empty;
			this.Status = string.Empty;
			this.StatusMessage = string.Empty;
		}
		public string BillReferenceNo { get; set; }
		public string AssessmentRefNo { get; set; }
		public string TransactionReferenceNo { get; set; }
		public string BillType { get; set; }
		public string Currency { get; set; }

		public string Status { get; set; }
		public string StatusMessage { get; set; }
		public long TransactionId { get; set; }
	}
}
