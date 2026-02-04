namespace Acds.RevPayClient.WebCore.Areas.Teller.Models.Payments
{
	public class ViewPaymentRequest
	{
		public string RequestToken { get; set; }
		public string TransactionToken { get; set; }
		public string BillReferenceNo { get; set; }
		public string BillAmount { get; set; }
		public decimal AmountToPay { get; set; }
		public string PaymentFlag { get; set; }
		public string BankNote { get; set; }
		public string TransactionNo { get; set; }
		public string Currency { get; set; }
		public string BillType { get; set; }
		public string UserId { get; set; }
		public string Remark { get; set; }
		public Int64 TransactionId { get; set; }

		public bool IsAuthorized { get; set; }
        public bool IsCompleted { get; set; }
        public ViewPaymentRequest ()
		{

		}

		public ViewPaymentRequest ( string billReferenceNo )
		{
			BillReferenceNo = billReferenceNo;

		}
		public string ToString ()
        {
            return $"BillReferenceNo: {BillReferenceNo}, AmountToPay: {AmountToPay}, TransactionId: {TransactionId} , RequestToken: {RequestToken}, TransactionToken: {TransactionToken}";
        }
    }
}
