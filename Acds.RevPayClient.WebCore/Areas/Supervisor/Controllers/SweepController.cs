using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Acds.Core.Web.Framework.Controllers;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.Services.Sweeps;
using Acds.RevPayClient.Web.Areas.Supervisor.Models;
using Acds.RevPayClient.WebCore.Areas.Teller.Models.Sweeps;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Acds.RevPayClient.Web.Areas.Supervisor.Controllers
{
	[Area("Supervisor")]
	[Route("Supervisor" + "/[controller]")]

	public class SweepController : BaseController
	{
      
        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(SweepController));
        private readonly IWebHelper _webHelper;
		private readonly ISweepService _sweepService;
		private readonly IQoreClient _qoreClient;
		public SweepController ( IWebHelper webHelper, IQoreClient qoreClient, ISweepService sweepService ) : base(webHelper)
		{
            
            _webHelper = webHelper;
			_qoreClient = qoreClient;
			_sweepService = sweepService;
		}
		[HttpGet("/sweeprpt")]
		public IActionResult Sweep ()
		{
			return View();
		}

		[HttpGet("/supsweepin")]
		public async Task<IActionResult> IntrabankSweep ()
		{
			//IntraBankViewBank
			var model = new IntraBankViewBank();
			//get internal accounts
			var accounts = await _sweepService.GetInternalAccounts();
            if (accounts == null || !accounts.Any())
            {
                // Log this or set a breakpoint here
                _logger.Warn("No accounts returned from GetInternalAccounts");
            }

            model.SourceAccountList = accounts?.Select(x => new SelectListItem
            {
                Text = x.AccountName?.Trim(),
                Value = x.AccountNo?.ToString().Trim()
            }).ToList() ?? new List<SelectListItem>();

            model.DestinationAccountList = accounts?.Select(x => new SelectListItem
            {
                Text = x.AccountName?.Trim(),
                Value = x.AccountNo?.ToString().Trim()
            }).ToList() ?? new List<SelectListItem>();

            var token = Guid.NewGuid().ToString();
            TempData["RequestToken"] = token;
            model.RequestCode = token;

            return View(model);
		}


		[HttpGet("/supsweepout")]
		public async Task<IActionResult> InterbankSweep ()
		{
			//get  list of banks
			var banksResponse = await _qoreClient.GetAllBanks();
			var model = new InterBankViewBank();
			if (banksResponse != null)
			{
				model.DestinationBankList = banksResponse.Banks.Select(x => new SelectListItem { Text = x.Code + " - " + x.Name, Value = x.Code }).ToList();
			}
			//get internal accounts
			var accounts = await _sweepService.GetInternalAccounts();
			model.SourceAccountList = accounts.Select(x => new SelectListItem { Text = x.AccountName, Value = x.AccountNo.ToString() }).ToList();
			var token = Guid.NewGuid().ToString();
			TempData["RequestToken"] = token; // Store in TempData
			model.RequestCode = token;
         
            return View(model);
		}

		[HttpPost("/validateextaccount")]
		public async Task<JsonResult> ValidateExternalAccount ( [FromBody] AccountEnquiry enquiry )
		{
			var resp = await _sweepService.ValidateExternalAccount(enquiry.BankCode, enquiry.AccountNo);
			
			return Json(resp);
		}


		[HttpPost("/sweepintra")]
		public async Task<JsonResult> IntraBankSweep ( [FromBody] SweepRequest request )
		{
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var token = TempData["RequestToken"]?.ToString();

			if (request == null)
			{
				return Json(new { Status = "Failed", StatusMessage = "Invalid request" });
			}
            _logger.Debug(string.Format("SWEEP :::> IntraBankSweep called with request: {0}", request.ToString()));

            if (token == request.RequestCode)
			{
				if (request.SourceAccountNo == null)
				{

                    _logger.Debug(string.Format("IntraBankSweep called with request: {0}", request.ToString()));

                    return Json(new { Status = "Failed", StatusMessage = "Source Account No cannot be null!" });
				}
				if (request.DestinationAccountNo == null)
				{
					return Json(new { Status = "Failed", StatusMessage = "Destination Account No cannot be null!" });
				}

				var resp = await _sweepService.SweepIntraBank(request.SourceAccountNo, request.DestinationAccountNo, Convert.ToDecimal(request.Amount), tellerId, userId);
				TempData.Remove("RequestToken");
				return Json(resp);

			}
			else
			{
				return Json(new { Status = "Failed", StatusMessage = "DUP" });
			}

			//return Json(new { });
		}

		[HttpPost("/postinterbanksweep")]
		public async Task<JsonResult> PostInterBankSweep ( [FromBody] SweepRequest request )
		{ 
            _logger.Debug (string.Format("SWEEP :::> PostInterBankSweep called with request: {0}", request.ToString()));	

            var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var token = TempData["RequestToken"]?.ToString();
			if (token == request.RequestCode)
			{
				if (request == null)
				{
					return Json(new { Status = "Failed", StatusMessage = "Invalid request" });
				}

				if (request.SourceAccountNo == null)
				{
					return Json(new { Status = "Failed", StatusMessage = "Source Account No cannot be null!" });
				}
				if (request.DestinationAccountNo == null)
				{
					return Json(new { Status = "Failed", StatusMessage = "Destination Account No cannot be null!" });
				}

                if (tellerId == null)
                {
                    return Json(new { Status = "Failed", StatusMessage = "Profile does not Teller ID!" });
                }

                var resp = await _sweepService.SweepInterBank(request.SourceAccountNo, request.DestinationAccountNo, request.DestinationBankCode,Convert.ToDecimal(request.Amount), tellerId.Replace("N-", "").Replace("C-", ""), userId);

				TempData.Remove("RequestToken");
				return Json(resp);
			}

            return Json(new { Status = "Failed", StatusMessage = "DUP" });

        }

		[HttpGet("/balanceenquiry")]
		public async Task<JsonResult> GetAvailableBalance ( string bankAccount )
		{
			var resp = await _sweepService.GetAccountBalance(bankAccount);

			return Json(new { AvailableBalance = resp });
		}

		[HttpGet("/validateaccount")]
		public async Task<JsonResult> ValidateAccount ( string accountNo )
		{
			var resp = await _sweepService.GetAccountInfo(accountNo);

			return Json(new { Account = resp });
		}

		[HttpPost("/getsweeps")]
		public async Task<JsonResult> GetSweeps ( SweepReportFilter request )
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

				var sweeps = await _sweepService.GetSweeps(request.sweepDate, request.sweepTypeId, request.SourceAccountNo, request.SourceBank, request.DestinationAccountNo, request.DestinationAccountNo);


				var data = sweeps.AsQueryable();

				//Search  
				if (!string.IsNullOrEmpty(searchValue))
				{
					data = data.Where(p =>
					 (p.SweepType != null && p.SweepType.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.CreditBillReferenceNo != null && p.CreditBillReferenceNo.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.CreditNarration != null && p.CreditNarration.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.CreditRRN != null && p.CreditRRN.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.SourceAccount != null && p.SourceAccount.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.SourceBank != null && p.SourceBank.ToUpper().Contains(searchValue.ToUpper()))

					 || (p.DebitBillReferenceNo != null && p.DebitBillReferenceNo.ToUpper().Contains(searchValue.ToUpper()))
					 || (p.DebitNarration != null && p.DebitNarration.ToUpper().Contains(searchValue.ToUpper()))
					 || (p.DebitRRN != null && p.DebitRRN.ToUpper().Contains(searchValue.ToUpper()))
					 || (p.DestinationAccount != null && p.DestinationAccount.ToUpper().Contains(searchValue.ToUpper()))
					 || (p.DestinationBank != null && p.DestinationBank.ToUpper().Contains(searchValue.ToUpper()))

					);
				}


				//total number of rows count   
				recordsTotal = data.ToList().Count();
				//Paging   
				var sweepView = data.Skip(skip).Take(pageSize).ToList().Select(( u, id ) => new SweepViewModel()
				{

					SNo = (id + 1).ToString(),
                    DebitRRN = u.DebitRRN,
                    DebitNarration = u.DebitNarration,
                    DebitBillReferenceNo = u.DebitBillReferenceNo,
                    DebitAmount = u.DebitAmount,
                    CreditStatus = u.CreditStatus,
                    CreditRRN = u.CreditRRN,
                    CreditNarration = u.CreditNarration,
                    CreditBillReferenceNo = u.CreditBillReferenceNo,
                    CreditAmount = u.CreditAmount,
                    AccountClosingBalance = u.AccountClosingBalance,
                    CreatedBy = u.CreatedBy,
                    DestinationAccount = u.DestinationAccount,
                    DestinationBank = u.DestinationBank,
                    SweepDate = u.SweepDate,
                    SweepType = u.SweepType,
                    SourceAccount = u.SourceAccount,
                    SourceBank = u.SourceBank,
                    Status = u.Status,
                    TellerID = u.TellerID,
                    Updated = u.Updated,
                    Created = u.Created,
                    RowVersion = u.RowVersion,
                    Id = u.Id,
                    DebitStatus = u.DebitStatus,
                    SourceAccountName = u.SourceAccountName,
                    DestinationAccountName = u.DestinationAccountName




                }).ToList();
				//Returning Json Data  
				return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = sweepView });
				//  return Json(new DataTablesResponse(requestModel.Draw, data, filteredCount, totalCount), JsonRequestBehavior.AllowGet);

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}


	public  class AccountEnquiry
     {
            public string AccountNo { get; set; }
            public string BankCode { get; set; }
        
      }
    }
}
