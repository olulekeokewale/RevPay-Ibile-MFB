using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Acds.Core.Web.Framework.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace Acds.RevPayClient.WebCore.Areas.Teller.Controllers
{
	[Area("Teller")]
	[Route("teller" + "/[controller]")]
	public class ReceiptController : BaseController
    {

		public ReceiptController ( IWebHelper webHelper )  : base(webHelper) 
		{ }

		public IActionResult Index ()
		{
			return View();
		}
	}
}
