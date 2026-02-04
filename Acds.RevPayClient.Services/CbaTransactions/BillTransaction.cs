namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class BillTransaction
	{
		public string PayerID { get; set; }
		public string PayerNames { get; set; }
		public Int64 TransactionId { get; set; }
		public string BillReferenceNo { get; set; }
		public string AssessmentRefNo { get; set; }
		public string CurrencyCode { get; set; }
		public string BillType { get; set; }
		public string AgencyCode { get; set; }
		public string RevenueCode { get; set; }
		public string AppliedDate { get; set; }
		public string BillStatus { get; set; }
		public string BillAmount { get; set; }
		public string TransactionAmount { get; set; }
		public string BranchCode { get; set; }
		public string RetrievalReferenceNo { get; set; }
		public string Narration { get; set; }
		public string BankNote { get; set; }
		public string IsAuthorized { get; set; }
		public string PaymentPushed { get; set; }

		public string TransactionStatus { get; set; }// NEW, AUTHORIZED, COMPLETED ,PAYMENT PENDING
		public string CreatedBy { get; set; }
		public string AuthorizedBy { get; set; }
		public string LastModifiedBy { get; set; }
		public string DateCreated { set; get; }
		public string DateSuccessful { set; get; }
		public string DateAuthorized { set; get; }
		public string Created { set; get; }
		public string IsAuthorizer { get; set; }
	}
}
