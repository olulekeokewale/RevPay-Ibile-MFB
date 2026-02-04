namespace Acds.RevPayClient.Domain.BusinessObjects.Sweeps
{
	public class SweepSettings
	{
		public string BankName { get; set; }
		public string PayerID { get; set; }
		public string TellerID { get; set; }
		public string PayerName { get; set; }
		public string AgencyCode { get; set; }
		public string IntrabankRevenueCode { get; set; }
		public string InterbankRevenueCode { get; set; }

		public string CRAccount { get; set; }
		public string LUCAccount { get; set; }
		public string RevenueCallAccount { get; set; }


	}
}
