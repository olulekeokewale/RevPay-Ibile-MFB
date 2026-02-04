namespace Acds.RevPayClient.Services.Reports
{
	public class ReportItem
	{
		public string SNo { get; set; }
        public string PayerType { get; set; }
        public string TaxPayerId { get; set; }
		public string TaxPayerName { get; set; }
		public string AgencyCode { get; set; }
		public string RevenueCode { get; set; }
		public string BillReferenceNo { get; set; }
		public string Currency { get; set; }
		public string BillAmount { get; set; }
		public string BranchCode { get; set; }
		public string BranchName { get; set; }
		public string TellerID { get; set; }
		public string TellerName { get; set; }
		public string BillGenDate { get; set; }
		public string TransReference { get; set; }
		public string? TransNarration { get; set; }
		public string? AmountPaid { get; set; }
        public string PaymentInitDate { get; set; }
        public string PaymentDate { get; set; }
		public string PaymentStatus { get; set; }
		public string? ReceiptNo { get; set; }
	}
}
