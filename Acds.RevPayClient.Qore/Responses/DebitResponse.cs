namespace Acds.RevPayClient.Qore.Responses
{
	public class DebitResponse
	{
		//      "IsSuccessful": true,
		//"ResponseMessage": "Approved by Financial Institution",
		//"ResponseCode": "00",
		//"Reference": "A2009160002"

		public DebitResponse() { }
		public bool IsSuccessful { get; set; }
		public string ResponseMessage { get; set; }
		public string ResponseCode { get; set; }
		public string Reference { get; set; }
		public string Status { get; set; }
		public string StatusMessage { get; set; }
	}
}
