using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Controllers
{
	[Area("admin")]
	[AuditLogAction]
	//[ExpiredClaimsCheck]
	[SessionExpire]

	public class SweepController : Controller
	{
		public SweepController ( IWebHelper webHelper )// : base(webHelper)
		{
		}
		[HttpGet("/sweep")]
		public IActionResult Sweep ()
		{
			return View();
		}

		[HttpGet("/sweepin")]
		public IActionResult IntrabankSweep ()
		{
			return View();
		}


		[HttpGet("/sweepout")]
		public IActionResult InterbankSweep ()
		{
			return View();
		}
	}
}
