namespace Acds.RevPayClient.Qore.Requests
{
	public class StatmentEnqRequest
	{
		public string AuthToken { get; set; }
		public string AccountNumber { get; set; }
		public string FromDate { get; set; }
		public string ToDate { get; set; }
		public bool IsPdf { get; set; }
		public bool ArrangeAsc { get; set; }
		public bool ShowSerialNumber { get; set; }
		public bool ShowTransactionDate { get; set; }
		public bool ShowReversedTransactions { get; set; }
		public bool ShowInstrumentNumber { get; set; }
		public string InstitutionCode { get; set; }
	}
}
