namespace Acds.RevPayClient.RevPayApis.Payments
{
	public class NotificationResponse
	{

		public string WebGuid { get; set; }
		public string ResponseCode { get; set; }
		public string ResponseDesc { get; set; }
		public string ReceiptNumber { get; set; }
		public string State { get; set; }
		public string TransID { get; set; }
		public string TransCode { get; set; }
		public string Status { get; set; }
		public string StatusMessage { get; set; }
		// public string Receipt": [],
		public string PropertyAddress { get; set; }
	}
}
