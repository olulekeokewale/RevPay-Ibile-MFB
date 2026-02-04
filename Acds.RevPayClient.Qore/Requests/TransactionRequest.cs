namespace Acds.RevPayClient.Qore.Requests
{
	public class TransactionRequest
	{
		public string AuthToken { get; set; }
		public string RetrievalReference { get; set; }
		public string Narration { get; set; }
		public string TransactionDate { get; set; }
		public string TransactionType { get; set; }
		public string AccountToCredit { get; set; }
		public decimal Amount { get; set; }
	}
}
