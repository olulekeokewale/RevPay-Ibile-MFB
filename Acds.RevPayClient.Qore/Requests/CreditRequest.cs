namespace Acds.RevPayClient.Qore.Requests
{
	public class CreditRequest
	{
		public string AuthToken { get; set; }
		public string RetrievalReference { get; set; }
		public string AccountNumber { get; set; }
		public string NibssCode { get; set; }
		public decimal Amount { get; set; }
		public decimal Fee { get; set; }
		public string Narration { get; set; }
		public string GLCode { get; set; }

		public CreditRequest () { }
		public CreditRequest ( string token, string rrn, string account, string nibssCode, decimal amount, decimal fee, string glCode, string narration )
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
