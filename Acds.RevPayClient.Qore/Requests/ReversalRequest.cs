namespace Acds.RevPayClient.Qore.Requests
{
	public class ReversalRequest
	{
		public string AuthToken { get; set; }
		public string RetrievalReference { get; set; }
		public string TransactionDate { get; set; }
		public string TransactionType { get; set; }
		public string Amount { get; set; }
	}
}
