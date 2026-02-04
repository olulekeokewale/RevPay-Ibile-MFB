using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AccessManagement.Services;
using Acds.Core.AuditManagement.Filters;
using Acds.Core.Web.Framework.Controllers;
using Acds.RevPayClient.Domain.BusinessObjects.Branches;
using Acds.RevPayClient.Domain.BusinessObjects.Collections;



//using Microsoft.AspNetCore.Mvc;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.Services.BillManagement;
using Acds.RevPayClient.Services.Branches;
using Acds.RevPayClient.Services.CbaTransactions; 
using Acds.RevPayClient.WebCore.Areas.Teller.Models.Payments;
using Acds.RevPayClient.WebCore.Areas.Teller.Models.Transactions;
using log4net;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace Acds.RevPayClient.Web.Areas.Supervisor.Controllers
{
	[Area("Supervisor")]
	[Route("Supervisor" + "/[controller]")]

	public class TransactionController : BaseController
	{
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(TransactionController));

        private readonly IBillMgmtService _billMgmtService;
		private readonly ITransactionService _transactionService;
		private readonly IQoreClient _qoreClient;
		private readonly IEbsRcmService _ebsRcmService;
		private readonly IUserService _userService;
		private readonly IBranchService _branchService;
		private readonly EbsRcmSettings _ebsRcmSettings;

		public TransactionController ( IWebHelper webHelper, IUserService userService, IBranchService branchService, IBillMgmtService billMgmtService,
			IEbsRcmService ebsRcmService, ITransactionService transactionService, EbsRcmSettings ebsRcmSettings, IQoreClient qoreClient ) : base(webHelper)
		{
			_userService = userService;
			_branchService = branchService;
			_transactionService = transactionService;
			_qoreClient = qoreClient;
			_billMgmtService = billMgmtService;
			_ebsRcmService = ebsRcmService;
			_ebsRcmSettings = ebsRcmSettings;

		}
		public IActionResult Index ()
		{
			return View();
		}
		[HttpGet("/viewtran")]
		public IActionResult ViewTransaction ( Int64 transId )
		{
			var token = Guid.NewGuid().ToString();
			TempData["RequestToken"] = token; // Store in TempData

			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var tranxs = _transactionService.GetTransaction(transId);
			var model = new TransactionViewModel();
			if (tranxs != null)
			{
				model.BillAmount = tranxs.BillAmount;
				model.AgencyCode = tranxs.AgencyCode;
				model.RevenueCode = tranxs.RevenueCode;
				model.PayerNames = tranxs.PayerNames;
				model.PayerID = tranxs.PayerID;
				model.BillReferenceNo = tranxs.BillReferenceNo;
				model.BillStatus = tranxs.BillStatus;
				model.AppliedDate = tranxs.AppliedDate;
				model.CreatedBy = _userService.GetUserByIdAsync(tranxs.CreatedBy).Result.UserName;
				model.DateCreated = tranxs.DateCreated;
				model.TransactionAmount = tranxs.TransactionAmount;
				model.CurrencyCode = tranxs.CurrencyCode;
				model.BranchCode = tranxs.BranchCode;
				model.BillType = tranxs.BillType;
				model.BankNote = tranxs.BankNote;
				model.AuthorizedBy = tranxs.AuthorizedBy == "" ? "" : _userService.GetUserByIdAsync(tranxs.AuthorizedBy).Result.UserName;
				model.TransactionStatus = tranxs.TransactionStatus;
				model.AssessmentRefNo = tranxs.AssessmentRefNo;
				model.DateAuthorized = tranxs.DateAuthorized;
				model.DateSuccessful = tranxs.DateSuccessful;
				model.IsAuthorized = tranxs.IsAuthorized;
				model.PaymentPushed = tranxs.PaymentPushed;
				model.Narration = tranxs.Narration;
				model.RetrievalReferenceNo = tranxs.RetrievalReferenceNo;
				model.IsAuthorizer = userRole == "95C6AB08-6854-4453-B0AD-69B2DA465402" ? 1 : 0;
				model.TransactionId = tranxs.TransactionId;
				model.RequestToken = token;


			}
			return View(model);
		}

		
        [HttpPost("/authtrxn")]
        public async Task<IActionResult> AuthorizeTransaction ( [FromBody] ViewPaymentRequest request )
        {
            if (request == null)
                return BadRequest(new { Status = "Failed", StatusMessage = "Invalid request payload." });

            var token = TempData["RequestToken"]?.ToString();
            if (token != request.RequestToken)
                return RedirectToAction("Error");

            try
            {
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
                var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
                var branchId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;

				var transRequest = new TransactionRequest() { ApproverID = userId, TransactionId = request.TransactionId, Remark = request.Remark };	

                var result = await _transactionService.AuthorizeTransactionAsync(transRequest, userId, tellerId);
                if (result.Status != "Success")
                {
                    Log.Error(string.Format("AuthorizeTransaction failed for TransactionId {0} with message {1}", request.TransactionId, result.StatusMessage));
                    return Json(new { Status = result.Status, StatusMessage = result.StatusMessage });
                }
                else
                {
                    var receipt = _transactionService.GetReceipt(request.TransactionId);
                    Log.Debug("/authtrxn/AuthorizeTransaction :::> receipt saved...");


                    return Json(new { Status = "Success", ReceiptId = receipt.ReceiptID, StatusMessage = "Transaction Authorized!", PushNotified = 1, Authorized = 1, BankOne = 1 });
                }
                
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("AuthorizeTransaction failed for TransactionId {0}", request.TransactionId), ex);
              //  Log.Error(ex, "AuthorizeTransaction failed for TransactionId {TransactionId}", request.TransactionId);

                return Json(new { Status = "Error", StatusMessage = "An unexpected error occurred during authorization." });
            }
        }

        [HttpPost("/retryauth")]
        public async Task<IActionResult> RetryAuthorizeTransaction ( [FromBody] TransactionRequestModel request )
        {
            if (request == null || request.TransactionId<1)
                return Json(new { Status = "Failed", StatusMessage = "Invalid transaction request." });

            try
            {
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
                var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
                var branchId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;

                var result = await _transactionService.RetryAuthorization(request.TransactionId, "Credit",userId, tellerId);

                if (result == null)
                {
                    Log.Error(string.Format("RetryAuthorizeTransaction failed for TransactionId {0}", request.TransactionId));
                    return Json(new { Status = "Error", StatusMessage = "An unexpected error occurred. Please retry." });
                }
                else
                {
                    if (result.Status != "Success")
                    {
                        Log.Error(string.Format("RetryAuthorizeTransaction failed for TransactionId {0} with message {1}", request.TransactionId, result.StatusMessage));
                        return Json(new { Status = result.Status, StatusMessage = result.StatusMessage });
                    }
                    else
                    {
                        var receipt = _transactionService.GetReceipt(request.TransactionId);
                        Log.Debug("/retryauth/RetryAuthorizeTransaction :::> receipt saved...");


                        return Json(new { Status = "Success", ReceiptId = receipt.ReceiptID, StatusMessage = "Transaction Authorized!", PushNotified = 1, Authorized = 1, BankOne = 1 });
                    }
                }
               

               // return Json(result);
            }
            catch (Exception ex)
            {
                Log.Error( string.Format( "RetryAuthorizeTransaction failed for TransactionId {0}", request.TransactionId));
                return Json(new { Status = "Error", StatusMessage = "An unexpected error occurred. Please retry." }, ex);
            }
        }

        [HttpPost("/pushnotification")]
		public async Task<IActionResult> PushNotification ( [FromBody] ViewPaymentRequest request )
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var branchId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;

			var tranxs = _transactionService.GetDailyTransaction(request.TransactionId);

			if (tranxs != null)
			{
				var bill = _billMgmtService.GetBillGenerated(tranxs.BillReferenceNo);
				var branchUser = _branchService.GetUserBranchInfo(bill.CreatedBy);

                Log.Debug("/pushnotification/Bill Validation in progress ...");
                var billEnq = await _ebsRcmService.ValidateReference(bill.BillReferenceNo, bill.BillType);

				if (billEnq == null || billEnq.Status.ToUpper() == "FAILED")
				{
					if (billEnq != null)
						Log.Debug("/pushnotification/ Bill Validation failed ...." + billEnq.StatusMessage);
					else
                        Log.Debug("/pushnotification/ Bill Validation failed .... empty or null response" );

                    return Json(new { Status = "Failed", StatusMessage = billEnq.StatusMessage });
				}

				if (billEnq.CreditAccount == null || billEnq.CreditAccount == "")
				{
                    Log.Debug("/pushnotification/ Bill Validation failed! Credit Account Required. ...." + billEnq.StatusMessage);
                    return Json(new { Status = "Failed", StatusMessage = "Invalid Credit Account. " });
				}

                Log.Debug("/pushnotification/Pushing Payment Notification to EBS ...");
                var billNotification = await _ebsRcmService.PushPaymentNotification(bill.PayerID, bill.BillReferenceNo, tranxs.Amount.ToString(),
					tranxs.RetrievalReferenceNo, billEnq.CreditAccount, tranxs.DateAuthorized.Value.ToString("dd/MMM/yyyy"), _ebsRcmSettings.PaymentChannel,
					branchUser.FullNames, tranxs.BankNote, branchUser.TellerID);

				if (billNotification.Status.ToUpper() == "SUCCESS")
				{
                    Log.Debug("/pushnotification/Pushing Payment Notification to EBS ... Success");
                    //update transaction status
                    Log.Debug("/pushnotification/Updating Transaction With Push Notification Status ...");
                    await _transactionService.UpdatePushNoticationStatus(request.TransactionId, userId);
                    Log.Debug("/pushnotification/Updating Transaction With Push Notification Status ... Success");
                    
					Log.Debug("/pushnotification/Saving Receipt...");
                    await _transactionService.SaveReceipt(request.TransactionId, bill.PayerID, bill.BillReferenceNo, tranxs.RetrievalReferenceNo, billNotification.TransID, billNotification.TransCode, billNotification.ReceiptNumber, userId);
                    Log.Debug("/pushnotification/Saving Receipt :::> receipt saved...");
                  
					var receipt = _transactionService.GetReceipt(request.TransactionId);

                    return Json(new { Status = "Success", ReceiptId = receipt.ReceiptID, StatusMessage = "Push Notification Successful!", PushNotified = 1, Authorized = 1, BankOne = 1 });
                   // return Json(new { Status = "Success", StatusMessage = "Transaction Authorized!", ReceiptUrl = billNotification.ReceiptNumber });
				}
				else
				{
                    Log.Debug("/pushnotification/Pushing Payment Notification to EBS ... Failed" + billNotification.StatusMessage);
                    return Json(new { Status = billNotification.Status, StatusMessage = billNotification.StatusMessage, ReceiptId = -1,  PushNotified = -1, Authorized = -1, BankOne = -1 });
				}
			}
			else
			{
				return Json(new { Status = "Failed", StatusMessage = "Unknown Transaction. " });
			}
			//return Json(new { Status="Success" , StatusMessage ="Transaction Processed!" });

		}

		[HttpPost("/printreceipt")]
		public async Task<IActionResult> PrintReceipt ( [FromBody] ViewPaymentRequest request )
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var branchId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;

			var receipt = _transactionService.GetReceipt(request.TransactionId);

			if (receipt != null)
			{

				return Json(new { Status = "Success", StatusMessage = "Transaction Authorized!", Receipt = receipt });

			}
			else
			{
				return Json(new { Status = "Failed", StatusMessage = "Unknown Transaction. " });
			}
			//return Json(new { Status="Success" , StatusMessage ="Transaction Processed!" });

		}

		//viewreceipt

		[HttpGet("/viewreceipt")]
		public async Task<IActionResult> ViewReceipt ( Int64 receiptId )
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var branchId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;

			var receipt = _transactionService.GetReceiptByReceiptId(receiptId);

			//if (receipt != null)
			//{

			//    return  View(receipt);  

			//}
			//else
			//{
			//    return Json(new { Status = "Failed", StatusMessage = "Unknown Transaction. " });
			//}
			//return Json(new { Status="Success" , StatusMessage ="Transaction Processed!" });
			return View(receipt);
		}

	}
}
