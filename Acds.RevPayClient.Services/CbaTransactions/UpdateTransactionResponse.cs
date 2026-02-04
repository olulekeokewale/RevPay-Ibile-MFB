namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class UpdateTransactionResponse
	{
		public UpdateTransactionResponse()
		{
			this.BillReferenceNo = "";
			this.AssessmentRefNo = string.Empty;
			this.Status = string.Empty;
			this.StatusMessage = string.Empty;
			this.RetrievalReferenceNo = string.Empty;
			this.BillType = string.Empty;
		}

		public UpdateTransactionResponse(string billReferenceNo, string retrievalReferenceNo, string status)
		{
			BillReferenceNo = billReferenceNo;
			Status = status;
			RetrievalReferenceNo = retrievalReferenceNo;
		}

		public string BillReferenceNo { get; set; }
		public string AssessmentRefNo { get; set; }
		public string BillType { get; set; }

		public string Status { get; set; }
		public string StatusMessage { get; set; }
		public string RetrievalReferenceNo { get; set; }


	}
}
