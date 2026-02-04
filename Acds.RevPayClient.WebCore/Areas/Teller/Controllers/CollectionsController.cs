using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AccessManagement.Services;
using Acds.Core.AuditManagement.Filters;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.Services.BillManagement;
using Acds.RevPayClient.Services.Branches;
using Acds.RevPayClient.Services.CbaTransactions;
using Acds.RevPayClient.Services.EbsRcm;
using Acds.RevPayClient.WebCore.Areas.Teller.Models.Payments;
using Acds.RevPayClient.WebCore.Areas.Teller.Models.Transactions;
using Azure.Core;
using log4net;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Acds.RevPayClient.WebCore.Areas.Teller.Controllers
{
	[Area("Teller")]
	[Route("teller" + "/[controller]")]
	[AuditLogAction]
	//[ExpiredClaimsCheck]
	[SessionExpire]
	public class CollectionsController : Controller
	{
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(CollectionsController));

        private readonly IBillMgmtService _billMgmtService;
		private readonly IBranchService _branchService;
		private readonly ITransactionService _transactionService;
		private readonly IQoreClient _qoreClient;
		private readonly IEbsRcmService _ebsRcmService;
		private readonly IUserService _userService;
        private readonly EbsRcmSettings _ebsRcmSettings;

        public CollectionsController ( IUserService userService, IBranchService branchService, IBillMgmtService billMgmtService, IEbsRcmService ebsRcmService, ITransactionService transactionService, IQoreClient qoreClient, EbsRcmSettings ebsRcmSettings, IWebHelper webHelper )// : base(webHelper)
		{
			_userService = userService;
			_transactionService = transactionService;
			_qoreClient = qoreClient;
			_billMgmtService = billMgmtService;
			_ebsRcmService = ebsRcmService;
			_branchService = branchService;
			_ebsRcmSettings = ebsRcmSettings;


        }

		public IActionResult Index ()
		{
			return View();
		}

		[HttpGet("/collect")]
		public async Task<IActionResult> ViewCollectBill ( string billRefNo )
		{
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			ViewPaymentRequest model = new ViewPaymentRequest();
			var token = Guid.NewGuid().ToString();
			TempData["RequestToken"] = token; // Store in TempData
            if (Log.IsDebugEnabled)
            {
                Log.Debug(string.Format("ViewCollectBill=> checking for bill already registered ... :::::=> {0 }", billRefNo));
            }
            var bill = _billMgmtService.GetBillGenerated(billRefNo);
            if (bill == null)
			{
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("ViewCollectBill=> Bill not found :::::=> {0 }", billRefNo));
                }
                return RedirectToAction("Error", "Home", new { area = "" });
            }
			Log.Debug(string.Format("ViewCollectBill=> Bill found :::::=> {0 }", bill.ToString()));
            if (Log.IsDebugEnabled)
            {
                Log.Debug(string.Format("ViewCollectBill=> validating bill against EBS-RCM :::::=> {0 } - {1}", billRefNo, bill.BillType));
            }
            var billValidation = await _ebsRcmService.ValidateReference(billRefNo, bill.BillType, null, tellerId, bill.Currency, "");
			if (billValidation.Status.ToUpper() != "SUCCESS")
            {
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("ViewCollectBill=> Bill validation failed :::::=> {0 } - {1} - {2}", billRefNo, bill.BillType, billValidation.ToString()));
                }
                return RedirectToAction("ViewTransactions", "Collections", new { area = "Teller" });
            }
          
			if (billValidation.PaymentFlag != "PartPayment")
			{
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("ViewCollectBill=> validating bill against EBS-RCM succesful :::::=> {0 } - {1}", billRefNo, bill.BillType));
                }
                model.AmountToPay = billValidation.AmountDue;

			}

			model.BillReferenceNo = bill.BillReferenceNo;
            model.AmountToPay = 0;
            model.PaymentFlag = billValidation.PaymentFlag;
            model.BillAmount = billValidation.AmountDue.ToString("N");
			model.Currency = bill.Currency;
			model.BillType = bill.BillType;
			model.RequestToken = token;
            //Get Transaction 

			var tranxs = _transactionService.GetDailyTransaction(bill.BillReferenceNo);
            if (tranxs != null)
			{
                model.TransactionId = tranxs.Id;
                model.IsAuthorized = tranxs.IsAuthorized;
                model.IsCompleted = tranxs.TransactionStatus == "COMPLETED" ? true : false;
                model.TransactionToken = tranxs.TransactionToken;
				model.AmountToPay = tranxs.Amount.HasValue ? tranxs.Amount.Value : 0;
            }
			else
			{
                model.TransactionToken = _transactionService.GenerateRetrievalReferenceNo(bill.RevenueCode);
            }
				
			return View(model);

		}


        [HttpGet("/retrypayment")]
        public async Task<IActionResult> RetryPayment ( Int64 transID )
        {
            var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
            ViewPaymentRequest model = new ViewPaymentRequest();
            var token = Guid.NewGuid().ToString();
            TempData["RequestToken"] = token; // Store in TempData
            if (Log.IsDebugEnabled)
            {
                Log.Debug(string.Format("RetryPayment=> get transaction id ... :::::=> {0 }", transID.ToString()));
            }

            var transaction = _transactionService.GetTransaction(transID);
            if (transaction == null)
            {
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("RetryPayment=> Transaction not found :::::=> {0 }", transID.ToString()));
                }
                return RedirectToAction("ViewTransactions", "Collections", new { area = "Teller" });
            }

            var billRefNo = transaction.BillReferenceNo;	
            var bill = _billMgmtService.GetBillGenerated(billRefNo);
            if (bill == null)
            {
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("RetryPayment=> Bill not found :::::=> {0 }", billRefNo));
                }
                return RedirectToAction("Error", "Home", new { area = "" });
            }
            Log.Debug(string.Format("RetryPayment=> Bill found :::::=> {0 }", bill.ToString()));
            if (Log.IsDebugEnabled)
            {
                Log.Debug(string.Format("RetryPayment=> validating bill against EBS-RCM :::::=> {0 } - {1}", billRefNo, bill.BillType));
            }
            var billValidation = await _ebsRcmService.ValidateReference(billRefNo, bill.BillType, null, tellerId, bill.Currency, "");
            if (billValidation.Status != "Success")
            {
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("RetryPayment=> Bill validation failed :::::=> {0 } - {1} - {2}", billRefNo, bill.BillType, billValidation.ToString()));
                }
                return RedirectToAction("ViewTransactions", "Collections", new { area = "Teller" });
            }

            if (billValidation.PaymentFlag != "PartPayment")
            {
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("RetryPayment=> validating bill against EBS-RCM succesful :::::=> {0 } - {1}", billRefNo, bill.BillType));
                }
                model.AmountToPay = billValidation.AmountDue;

            }

            model.BillReferenceNo = bill.BillReferenceNo;
            model.AmountToPay = 0;
            model.PaymentFlag = billValidation.PaymentFlag;
            model.BillAmount = billValidation.AmountDue.ToString("N");
            model.Currency = bill.Currency;
            model.BillType = bill.BillType;
            model.RequestToken = token;
            //Get Transaction 

            var tranxs = _transactionService.GetDailyTransaction(bill.BillReferenceNo);
            if (tranxs != null)
            {
                model.TransactionId = tranxs.Id;
                model.IsAuthorized = tranxs.IsAuthorized;
                model.IsCompleted = tranxs.TransactionStatus == "COMPLETED" ? true : false;
                model.TransactionToken = tranxs.RetrievalReferenceNo;
            }
            else
            {
                model.TransactionToken = _transactionService.GenerateRetrievalReferenceNo(bill.RevenueCode);
            }

            return View(model);

        }



        [HttpGet("/transactions")]
		public IActionResult ViewTransactions ()
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var branchCode = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;



			return View();

		}

		[HttpPost("/posttrxn")]
		public async Task<IActionResult> PostTransaction ( [FromBody] ViewPaymentRequest request )
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var branchCode = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;
			if (request == null)
			{
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("Bill cannot be submitted for authorization! Please validate the Bill Reference to ensure it exist.");
                }
                return Json(new { Status = "Failed", StatusMessage = "Bill cannot be submitted for authorization! Please validate the Bill Reference to ensure it exist." });
			}
			var token = TempData["RequestToken"]?.ToString();
			if (token != request.RequestToken)
			{
				return RedirectToAction("Error");
			}



			var teller = await _branchService.GetUserTellerInfo(tellerId);
			if (teller == null)
			{
				return Json(new { Status = "Failed", StatusMessage = "Bill cannot be submitted for authorization! Teller profile not found!" });
			}
			var bill = _billMgmtService.GetBillGenerated(request.BillReferenceNo);

			if (bill == null)
			{
				return Json(new { Status = "Failed", StatusMessage = "Bill cannot be submitted for authorization! Please validate the Bill Reference to ensure it exist." });
			}
			//"billRefNo": billRefNo,
			//"billType": billType,
			//"currency": currency,
			//"bankNote": bankNote,
			//"amountToPay": amountToPay

			var ctRequest = new CreateTransactionRequest(request.TransactionId,bill.Id, branchCode, bill.PayerID, request.BillReferenceNo, request.BillType, request.Currency, userId, request.AmountToPay, request.BankNote, request.TransactionToken);

			var ctResponse = _transactionService.CreateTransaction(ctRequest);

			if (ctResponse.Status == "Success")
			{
				if (teller.TellerLimit >= request.AmountToPay)
				{
					var billValidation = await _ebsRcmService.ValidateReference(bill.BillReferenceNo, bill.BillType, null, tellerId, bill.Currency, "");
					if (billValidation.CreditAccount == null)
					{
						return Json(new { Status = "Failed", StatusMessage = "You cannot collect this bill. Credit Account not available!" });
					}

					var tranxs = _transactionService.GetDailyTransaction(ctResponse.TransactionId);
					var authRequest = new AuthorizeTransactionRequest(tranxs.Id, bill.BillReferenceNo, request.Remark, bill.RevenueCode, bill.PayerID, bill.PayerName, userId);
					tellerId = tellerId.Replace("N-", "");
					int tellerIDLength = tellerId.Length;
                    //Post to Bank One
                    Log.Debug("PostTransaction :::> Post to Bank One");
                    var qrtransaction = new Qore.Requests.TransactionRequest();
					qrtransaction.AccountToCredit = billValidation.CreditAccount;
					qrtransaction.RetrievalReference = _transactionService.GenerateRetrievalReferenceNo(bill.RevenueCode);
					qrtransaction.Narration = _transactionService.GenerateNarration(bill.RevenueCode, bill.PayerID, bill.BillReferenceNo, bill.PayerName.Substring(0,bill.PayerName.Length-tellerIDLength-1), tellerId);
					qrtransaction.Amount = tranxs.Amount == null ? 0 : tranxs.Amount.Value;

					var tranResponse = await _qoreClient.PostTransaction(qrtransaction);
                   // tranResponse.Status = "Success";

                    if (tranResponse.Status == "Success") {
                        Log.Debug("PostTransaction :::> Authorizing Transaction ...");
                        //var bill = _billMgmtService.GetBillGenerated(tranxs.BillReferenceNo);
                        var branchUser = _branchService.GetUserBranchInfo(userId);
                        var authResponse = _transactionService.AuthorizedTransaction(authRequest);
                        Log.Debug("PostTransaction :::>  Transaction Authorized ...");
                        if (authResponse != null)
                        {
                            var billTransaction = new TransactionRequest();

                            _transactionService.UpdateTransaction(billTransaction);
                            Log.Debug("PostTransaction :::> Transaction updated...");
                        }

                        tranxs = _transactionService.GetTransaction(authResponse.RetrievalReferenceNo);
                        Log.Debug("PostTransaction :::> Pushing Notification to EBS-RCM ...");
                        var billNotification = await _ebsRcmService.PushPaymentNotification(billValidation.Pid, bill.BillReferenceNo, qrtransaction.Amount.ToString(),
                            qrtransaction.RetrievalReference, billValidation.CreditAccount, tranxs.DateAuthorized.Value.ToString("dd/MMM/yyyy"), _ebsRcmSettings.PaymentChannel,
                            branchUser.FullNames, tranxs.BankNote, tellerId);
                        Log.Debug("PostTransaction :::> Pushing Notification successfull ...");
                       
                        if (billNotification.Status.ToUpper() == "SUCCESS")
                        {
                            //update transaction status
                            Log.Debug("PostTransaction :::>  update transaction status ...");
                            await _transactionService.UpdatePushNoticationStatus(tranxs.Id, userId);
                            Log.Debug("PostTransaction :::>  saving receipt ...");
                            await _transactionService.SaveReceipt(tranxs.Id, bill.PayerID, bill.BillReferenceNo, tranxs.RetrievalReferenceNo, billNotification.TransID, billNotification.TransCode, billNotification.ReceiptNumber, userId);
                            Log.Debug("PostTransaction :::>   receipt saved...");

                            //return Json(new { Status = "Success", StatusMessage = "Transaction Authorized!", ReceiptUrl = billNotification.ReceiptNumber });

                            TempData.Remove("RequestToken");

                            return Json(new { Status = authResponse.Status, StatusMessage = authResponse.StatusMessage });
                        }
                        else
                        {
                            TempData.Remove("RequestToken");
                            return Json(new { Status = billNotification.Status, StatusMessage = billNotification.StatusMessage });
                        }

                      

						
					}
					else
					{
                        TempData.Remove("RequestToken");
                        return Json(new { Status = tranResponse.Status, StatusMessage = tranResponse.StatusMessage });
					}
				}
				else
				{
					TempData.Remove("RequestToken");
					return Json(new { Status = "Success", StatusMessage = "Transaction Submitted for Authorization!" });
				}

				//return Json(new { Status = "Success", StatusMessage = "Transaction Submitted for Authorization!" });
			}
			else
			{
				return Json(new { Status = ctResponse.Status, StatusMessage = ctResponse.StatusMessage });
			}
			//return Json(new { Status="Success" , StatusMessage ="Transaction Processed!" });

		}


		//GetCollections
		[HttpPost]
		public JsonResult GetCollections ()
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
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

				var bills = _transactionService.GetTransactions();





				var data = bills.AsQueryable();

				//Search  
				if (!string.IsNullOrEmpty(searchValue))
				{
					data = data.Where(p =>
					 (p.RevenueCode != null && p.RevenueCode.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.AgencyCode != null && p.AgencyCode.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.BillReferenceNo != null && p.BillReferenceNo.ToUpper().Contains(searchValue.ToUpper()))
					   || (p.BillStatus != null && p.BillStatus.ToUpper().Contains(searchValue.ToUpper()))
						 || (p.PayerID != null && p.PayerID.ToUpper().Contains(searchValue.ToUpper()))
										);
				}


				//total number of rows count   
				recordsTotal = data.ToList().Count();
				//Paging   
				var billsView = data.ToList().Select(( u, id ) => new TransactionViewModel()
				{

					SNo = (id + 1).ToString(),
					BillAmount = u.BillAmount,
					AgencyCode = u.AgencyCode,
					RevenueCode = u.RevenueCode,
					PayerID = u.PayerID,
					BillReferenceNo = u.BillReferenceNo,
					BillStatus = u.BillStatus,
					AppliedDate = u.AppliedDate,
					CreatedBy = u.CreatedBy,
					DateCreated = u.DateCreated,
					TransactionAmount = u.TransactionAmount,
					CurrencyCode = u.CurrencyCode,
					BranchCode = u.BranchCode,
					BillType = u.BillType,
					BankNote = u.BankNote,
					AuthorizedBy = u.AuthorizedBy,
					TransactionStatus = u.TransactionStatus,
					AssessmentRefNo = u.AssessmentRefNo,
					DateAuthorized = u.DateAuthorized,
					DateSuccessful = u.DateSuccessful,
					IsAuthorized = u.IsAuthorized,
					PaymentPushed = u.PaymentPushed,
					Narration = u.Narration,
					RetrievalReferenceNo = u.RetrievalReferenceNo,
					IsAuthorizer = userRole == "95C6AB08-6854-4453-B0AD-69B2DA465402" ? 1 : 0,
					TransactionId = u.TransactionId,
					LastModifiedBy = u.LastModifiedBy == null ? "" : _userService.GetUserByIdAsync(u.LastModifiedBy).Result.UserName,


				}).ToList()
					.Skip(skip)
						.Take(pageSize);
				//Returning Json Data  
				return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = billsView });
				//  return Json(new DataTablesResponse(requestModel.Draw, data, filteredCount, totalCount), JsonRequestBehavior.AllowGet);

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}

	}
}
