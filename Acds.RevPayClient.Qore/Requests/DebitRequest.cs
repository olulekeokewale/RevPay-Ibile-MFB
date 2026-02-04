namespace Acds.RevPayClient.Qore.Requests
{
	public class DebitRequest
	{
		public string AuthToken { get; set; }
		public string RetrievalReference { get; set; }
		public string AccountNumber { get; set; }
		public string NibssCode { get; set; }
		public decimal Amount { get; set; }
		public decimal Fee { get; set; }
		public string Narration { get; set; }
		public string GLCode { get; set; }
		public DebitRequest()
		{
			AuthToken = string.Empty;
			RetrievalReference = string.Empty;
			AccountNumber = string.Empty;
			NibssCode = string.Empty;
			Amount = 0;
			Fee = 0;
			Narration = string.Empty;
			GLCode = string.Empty;
		}

		public DebitRequest(string token, string rrn, string account, string nibssCode, decimal amount, decimal fee, string glCode, string narration)
		{
			AuthToken = token;
			RetrievalReference = rrn;
			AccountNumber = account;
			NibssCode = nibssCode;
			Amount = amount;
			Fee = fee;
			Narration = narration;
			GLCode = glCode;

		}
	}
}
