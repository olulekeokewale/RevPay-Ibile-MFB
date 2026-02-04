namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class TransactionReceipt
	{
		public TransactionReceipt()
		{

		}

		public Int64 ReceiptID { get; set; }
		public string PayerID { get; set; }
		public string PayerName { get; set; }
		public string BillReferenceNo { get; set; }
		public string RetrievalReference { get; set; }
		public string ReceiptUrl { get; set; }
		public string TransactionAmount { get; set; }
		public string TransID { get; set; }
		public string TransCode { get; set; }
		public string Remark { get; set; }
		public string Currency { get; set; }
		public string CollectedBy { get; set; }
		public string AuthorizedBy { get; set; }
	}
}
