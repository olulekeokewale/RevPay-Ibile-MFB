namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class TransactionResponse
	{
		public TransactionResponse ()
		{
		 
			this.Status = string.Empty;
			this.StatusMessage = string.Empty;
			this.RetrievalReferenceNo = string.Empty;
			this.TransactionType = string.Empty;
		}
 
 
		public string TransactionType { get; set; }

		public string Status { get; set; }
		public string StatusMessage { get; set; }
		public string RetrievalReferenceNo { get; set; }
		public string DateAuthorized { get; set; }
		public string TransactionAmount { get; set; }

    }
}
