using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Acds.Core.CommonHelper;
using Acds.RevPayClient.Services.Accounts;
using Acds.RevPayClient.WebCore.Areas.Admin.Models.Roles;
using log4net;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("admin")]
	[AuditLogAction]
	//[ExpiredClaimsCheck]
	[SessionExpire]
	public class AccountController : Controller
	{
		private static readonly ILog Log = LogManager.GetLogger(typeof(AccountController));
		private readonly IAccountService _accountService;

		public AccountController ( IAccountService accountService, IWebHelper webHelper ) //: base(webHelper)
		{
			_accountService = accountService;
		}
		[HttpGet("/createaccount")]
		public IActionResult CreateAccount ()
		{
			var model = new AccountViewModel();
			var token = Guid.NewGuid().ToString();
			TempData["RequestToken"] = token; // Store in TempData
			model.RequestToken = token;      //return View(new MyModel { RequestToken = token });

			return View(model);
		}

		[HttpPost("/addaccount")]
		public async Task<IActionResult> AddNewAccount ( [FromBody] AccountViewModel model )
		{
			var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var token = TempData["RequestToken"]?.ToString();

			if (token != model.RequestToken)
			{
				return RedirectToAction("Error");
			}
			try
			{
				if (string.IsNullOrEmpty(model.AccountName))
				{
					return Json(new { success = false, message = "Account Name are required." });
				}

				if (string.IsNullOrEmpty(model.AccountNo))
				{
					return Json(new { success = false, message = "Account No. are required." });
				}

				if (await _accountService.AccountNameExist(model.AccountName))
				{
					return Json(new { success = false, message = "Account Name already exists." });
				}

				if (await _accountService.AccountNoExist(model.AccountNo))
				{
					return Json(new { success = false, message = "Account No. already exists." });
				}
				if (string.IsNullOrEmpty(model.Description))
				{
					model.Description = model.AccountNo;
				}
				await _accountService.CreateAccount(model.AccountName, model.AccountNo, model.Description, loggedInId);
				TempData.Remove("RequestToken");

				return Json(new { success = true, message = "Account No Added successfully!" });
			}
			catch (Exception ex)
			{
				if (Log.IsErrorEnabled)
					Log.Error("Error while updating Account No", ex);
				// Handle exception
				return Json(new { success = false, message = "An error while updating the Account No. Please contact your administrator" });
				//return View(model);
			}

		}

		//editaccount
		[HttpGet("/editaccount")]
		public async Task<IActionResult> EditAccount ( Int64 id )
		{
			var model = new AccountViewModel();
			var account = await _accountService.GetAccountById(id);
			if (account != null)
			{
				model.Id = account.Id;
				model.AccountName = account.AccountName;
				model.AccountNo = account.AccountNo;
				model.Description = account.Description;
				model.Status = ((RecordStatusEnum)account.Status).GetDescription();
				model.Created = account.Created.ToString();
				model.Updated = account.Updated.ToString();
				model.CreatedBy = account.CreatedBy;
				model.LastModifiedBy = account.LastModifiedBy;
				var token = Guid.NewGuid().ToString();
				TempData["RequestToken"] = token; // Store in TempData
				model.RequestToken = token;      //return View(new MyModel { RequestToken = token });

			}
			else
			{
				return NotFound();
			}

			return View(model);
		}

		[HttpPost("/updateaccount")]
		public IActionResult UpdateAccount ( [FromBody] AccountViewModel model )
		{
			var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var token = TempData["RequestToken"]?.ToString();
			if (token != model.RequestToken)
			{
				return RedirectToAction("Error");
			}
			try
			{
				if (string.IsNullOrEmpty(model.AccountName))
				{
					return Json(new { success = false, message = "Account Name are required." });
				}

				if (string.IsNullOrEmpty(model.AccountNo))
				{
					return Json(new { success = false, message = "Account No. are required." });
				}

				if (string.IsNullOrEmpty(model.Description))
				{
					model.Description = model.AccountNo;
				}
				_accountService.UpdateAccount(model.Id, model.AccountName, model.AccountNo, model.Description, loggedInId);
				TempData.Remove("RequestToken");

				return Json(new { success = true, message = "Account No updated successfully!" });
			}
			catch (Exception ex)
			{
				if (Log.IsErrorEnabled)
					Log.Error("Error while updating Account No", ex);
				// Handle exception
				return Json(new { success = false, message = "An error while updating the Account No. Please contact your administrator" });
				//return View(model);
			}

		}

		[HttpGet("/viewaccount")]
		public async Task<IActionResult> ViewAccount ( Int64 id )
		{
			var model = new AccountViewModel();
			var account = await _accountService.GetAccountById(id);
			if (account != null)
			{
				model.Id = account.Id;
				model.AccountName = account.AccountName;
				model.AccountNo = account.AccountNo;
				model.Description = account.Description;
				model.Status = ((RecordStatusEnum)account.Status).GetDescription();
				model.Created = account.Created.ToString();
				model.Updated = account.Updated.ToString();
				model.CreatedBy = account.CreatedBy;
				model.LastModifiedBy = account.LastModifiedBy;
			}
			else
			{
				return NotFound();
			}

			return View(model);
		}

		[HttpGet("/accounts")]
		public IActionResult Account ()
		{
			return View();
		}

		[HttpPost("getaccounts")]
		public async Task<JsonResult> GetAccounts ()
		{

			try
			{
				var draw = HttpContext.Request.Form["draw"].FirstOrDefault();
				// Skiping number of Rows count  
				var start = Request.Form["start"].FirstOrDefault();
				// Paging Length 10,20  
				var length = Request.Form["length"].FirstOrDefault();
				// Sort Column Name  
				var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
				// Sort Column Direction ( asc ,desc)  
				var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
				// Search Value from (Search box)  
				var searchValue = Request.Form["search[value]"].FirstOrDefault();


				//Paging Size (10,20,50,100)  
				int pageSize = length != null ? Convert.ToInt32(length) : 0;
				int skip = start != null ? Convert.ToInt32(start) : 0;
				int recordsTotal = 0;

				var accounts = await _accountService.GetListOfAccounts();



				var accountList = (from al in accounts
								   orderby al.Created descending  // Order the results by the Created date in descending order
								   select new
								   {
									   al.Id,
									   al.AccountName,
									   al.AccountNo,
									   al.Description,
									   al.Created,
									   al.Updated,
									   Status = ((RecordStatusEnum)al.Status).GetDescription(),
									   al.CreatedBy,
									   al.LastModifiedBy
								   });

				recordsTotal = accountList.Count();

				//Search  
				// Search filter
				if (!string.IsNullOrEmpty(searchValue))
				{
					accountList = accountList.Where(p =>
						(p.AccountName != null && p.AccountName.ToUpper().Contains(searchValue.ToUpper())) ||
						(p.AccountNo != null && p.AccountNo.ToUpper().Contains(searchValue.ToUpper())) ||
						(p.Description != null && p.Description.ToUpper().Contains(searchValue.ToUpper()))
					);
				}

				//total number of rows count   
				var recordsFiltered = accountList.Count();

				//Paging   
				var accountListView = accountList.Skip(skip)
									.Take(pageSize).ToList().Select(( u, id ) => new AccountViewModel()
									{
										SNo = (skip + id + 1).ToString(),
										Id = u.Id,
										AccountName = u.AccountName,
										AccountNo = u.AccountNo,
										Description = u.Description,
										Status = u.Status,
										Created = u.Created.ToString(),
										Updated = u.Updated.ToString(),
										CreatedBy = u.CreatedBy,
										LastModifiedBy = u.LastModifiedBy,

									}).ToList();
				//Returning Json Data  
				return Json(new { draw = draw, recordsFiltered = recordsFiltered, recordsTotal = recordsTotal, data = accountListView });

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}

	}
}
