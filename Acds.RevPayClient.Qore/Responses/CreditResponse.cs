namespace Acds.RevPayClient.Qore.Responses
{
	public class CreditResponse
	{
		public CreditResponse () { }
		public bool IsSuccessful { get; set; }
		public string ResponseDescription { get; set; }
		public string ResponseMessage { get; set; }

		public string ResponseCode { get; set; }
		public string Reference { get; set; }
		public string StatusMessage { get; set; }
		public string Status { get; set; }
	}
}
