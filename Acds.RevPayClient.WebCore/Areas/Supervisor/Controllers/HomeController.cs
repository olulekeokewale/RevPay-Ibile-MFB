using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Acds.Core.Web.Framework.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.WebCore.Areas.Supervisor.Controllers
{
	[Area("Supervisor")]
	[Route("Supervisor" + "/[controller]")]
 
	public class HomeController : BaseController
	{
		public HomeController ( IWebHelper webHelper )  : base(webHelper)
		{
		}

		[HttpGet("/supervisor")]
		public IActionResult Index ()
		{
			return View();
		}
	}
}
