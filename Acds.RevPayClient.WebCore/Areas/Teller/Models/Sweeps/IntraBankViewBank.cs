using Microsoft.AspNetCore.Mvc.Rendering;

namespace Acds.RevPayClient.WebCore.Areas.Teller.Models.Sweeps
{
	public class IntraBankViewBank
	{
		public string SourceAccounNo { get; set; }
		public string DestinationAccountNo { get; set; }
		public string RequestCode { get; set; }
		public IList<SelectListItem> SourceAccountList { get; set; }
		public IList<SelectListItem> DestinationAccountList { get; set; }

		public IntraBankViewBank ()
		{
		}
	}
}
