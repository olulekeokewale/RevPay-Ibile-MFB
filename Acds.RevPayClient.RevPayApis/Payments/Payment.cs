namespace Acds.RevPayClient.RevPayApis.Payments
{
	public class Payment
	{
		public string PaymentRefNo { get; set; }
		public string CreditAccount { get; set; }
		public string PaymentDate { get; set; }
		public string PaymentChannel { get; set; }
		public string TellerName { get; set; }
		public string TellerID { get; set; }
		public string BankNote { get; set; }
	}

	//   =[string] paymentref =[string] creditaccount =[string] date

	//=[datetime] paymentchannel

	//=[string] tellername =[string] hash=[string] state=[string] clientid=[integer] tellerid=[string] banknote=[string]

}
