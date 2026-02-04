namespace Acds.RevPayClient.WebApi.Models.Qore
{
	public class BillPaymentRequest
	{
		public string BillReferenceNo { get; set; }
		public Int64 TransactionId { get; set; }
		public BillPaymentRequest()
		{

		}

		public BillPaymentRequest(string billReferenceNo)
		{
			BillReferenceNo = billReferenceNo;

		}
	}
}
