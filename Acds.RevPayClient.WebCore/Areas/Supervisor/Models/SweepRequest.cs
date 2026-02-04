namespace Acds.RevPayClient.Web.Areas.Supervisor.Models
{
	public class SweepRequest
	{
		public string SourceAccountNo { get; set; }
		public string DestinationAccountNo { get; set; }
		public string Amount { get; set; }
		public string DestinationBankCode { get; set; }
		public string RequestCode { get; set; }

		public string ToString ()
        {
            return $"SweepRequest: SourceAccountNo={SourceAccountNo}, DestinationAccountNo={DestinationAccountNo}, Amount={Amount}, DestinationBankCode={DestinationBankCode}, RequestCode={RequestCode}";
        }
    }
}
