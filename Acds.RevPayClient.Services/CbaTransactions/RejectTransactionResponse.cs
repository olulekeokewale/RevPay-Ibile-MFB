namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class RejectTransactionResponse
	{
		public RejectTransactionResponse()
		{
			this.BillReferenceNo = "";
			this.AssessmentRefNo = string.Empty;
			this.Status = string.Empty;
			this.StatusMessage = string.Empty;
		}
		public string BillReferenceNo { get; set; }
		public string AssessmentRefNo { get; set; }
		public string BillType { get; set; }
		public string Currency { get; set; }

		public string Status { get; set; }
		public string StatusMessage { get; set; }


	}
}
