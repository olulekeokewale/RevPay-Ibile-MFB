using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.Api.Controllers
{
	[ApiController]
	[Route("/BankOne")]
	public class BankOneController : Controller
	{
		[HttpGet(Name = "Index")]
		public IActionResult Index()
		{
			return View();
		}
	}
}
