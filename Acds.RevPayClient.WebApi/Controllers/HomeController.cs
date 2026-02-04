using Acds.Core.Cryptography;
using Acds.RevPayClient.WebApi.Models.Encryption;
using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.WebApi.Controllers
{
	[ApiVersion("1.0")] // Changed from "0.0.1"
	[ApiController]
	[Route("/")]
	public class HomeController : Controller
	{
		private readonly IEncryptionService _encryptionService;

		public HomeController(IEncryptionService encryptionService)
		{
			_encryptionService = encryptionService;
		}

		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpPost("encrypttext")]
		public Task<JsonResult> EncryptText([FromBody] EncModel model)
		{
			var response = _encryptionService.EncryptText(model.EncryptionText);
			return Task.FromResult(Json(response)); // No async needed
		}

		[HttpPost("decrypttext")]
		public Task<JsonResult> DecryptText([FromBody] EncModel model)
		{
			var response = _encryptionService.DecryptText(model.EncryptionText);
			return Task.FromResult(Json(response)); // No async needed
		}
	}
}
