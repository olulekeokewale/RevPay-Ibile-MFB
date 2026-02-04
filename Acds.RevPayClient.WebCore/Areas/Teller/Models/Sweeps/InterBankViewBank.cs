using Microsoft.AspNetCore.Mvc.Rendering;

namespace Acds.RevPayClient.WebCore.Areas.Teller.Models.Sweeps
{
	public class InterBankViewBank
	{
		public string RequestCode { get; set; }
		public int SourceAccountId { get; set; }
		public IList<SelectListItem> SourceAccountList { get; set; }

		public string DestinationBankCode { get; set; }
		public IList<SelectListItem> DestinationBankList { get; set; }
		public string DestinationAccount { get; set; }


		public InterBankViewBank ()
		{
		}
	}
}
