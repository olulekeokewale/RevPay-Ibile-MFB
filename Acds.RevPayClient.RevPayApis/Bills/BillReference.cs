namespace Acds.RevPayClient.RevPayApis.Bills
{
	public class BillReference
	{
		public string ResponseCode { get; set; }
		public string ResponseDesc { get; set; }
		public string State { get; set; }
		public string Pid { get; set; }
		public string Fullname { get; set; }
		public string Status { get; set; }
		public string StatusMessage { get; set; }
		public decimal AmountDue { get; set; }
		public string CreditAccount { get; set; }
		public string PayerName { get; set; }
		public string AgencyCode { get; set; }
		public string RevenueCode { get; set; }
		public string OraAgencyRev { get; set; }
		public string Currency { get; set; }
		public string AcctCloseDate { get; set; }
		public string ReadOnly { get; set; }
		public string MinAmount { get; set; }
		public string MaxAmount { get; set; }
		public string PaymentFlag { get; set; }
		public string CbnCode { get; set; }
		public string AgencyName { get; set; }
		public string RevName { get; set; }
		public string AppliedDate { get; set; }
	}
}