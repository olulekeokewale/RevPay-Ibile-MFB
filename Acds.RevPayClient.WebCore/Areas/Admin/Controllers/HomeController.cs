using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("admin" + "/[controller]")]
	[AuditLogAction]
	[ExpiredClaimsCheck]
	[SessionExpire]
	public class HomeController : Controller
	{
		public HomeController ( IWebHelper webHelper ) //: base(webHelper)
		{
		}
		[HttpGet("/admin")]
		public IActionResult Index ()
		{
			return View();
		}



    }
}
