using Acds.Core;
using Acds.Core.AccessManagement.Services;
using Acds.Core.Web.Framework.Controllers;

using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.RevPayApis.Payers;
using Acds.RevPayClient.Services.BillManagement;
using Acds.RevPayClient.Services.CbaTransactions;
using Acds.RevPayClient.Services.EbsRcm;
using Acds.RevPayClient.WebCore.Areas.Teller.Models.Bills;
using log4net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Acds.RevPayClient.WebCore.Areas.Teller.Controllers
{
	[Area("Teller")]
	[Route("teller" + "/[controller]")]

	public class BillingsController : BaseController
	{
		private readonly IBillMgmtService _billMgmtService;
		private readonly IEbsRcmService _ebsRcmService;
		private readonly IEbsRcmIntServices _ebsRcmIntServices;
		private readonly IRoleService _roleService;
		private readonly ITransactionService _transactionService;
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(BillingsController));

        public BillingsController ( IBillMgmtService billMgmtService, ITransactionService transactionService, IRoleService roleService,
			IEbsRcmIntServices ebsRcmIntServices, IEbsRcmService ebsRcmService, IWebHelper webHelper ) : base(webHelper)
		{
			_billMgmtService = billMgmtService;
			_ebsRcmService = ebsRcmService;
			_roleService = roleService;
			_transactionService = transactionService;
			_ebsRcmIntServices = ebsRcmIntServices;
		}

		[HttpGet("/newbill")]
		public IActionResult ViewNewBill ()
		{

			return View();
		}
		[HttpGet("/generatebill")]
		public async Task<IActionResult> ViewGenerateNewBill ( string number )
		{
			var token = Guid.NewGuid().ToString();
			TempData["RequestToken"] = token; // Store in TempData
											  //return View(new MyModel { RequestToken = token });

			var model = new BillViewModel(number);
			var billTypes = await _ebsRcmIntServices.GetAllBillTypes();
			model.BillTypes = billTypes.Select(x => new SelectListItem { Value = x.Type, Text = x.Type }).ToList();
			var payer = await _ebsRcmService.ValidatePayerId(number);
			model.PayerType = await _ebsRcmService.ExtractType(payer.Pid);
			model.PayerName = payer.Fullname;
			model.RequestToken = token;
			return View(model);
		}
		[HttpPost("/generatenewbill")]
		//[ValidateAntiForgeryToken]
		public IActionResult GenerateNewBill ( [FromBody] BillViewModel model )
		{
			var token = TempData["RequestToken"]?.ToString();

			if (token != model.RequestToken)
			{
				return RedirectToAction("Error");
			}
			if (model == null)
			{
				return Json(new { Status = "Failed", StatusMessage = "Information supplied is invalid" });
			}
			if (string.IsNullOrEmpty(model.PayerId))
			{
				return Json(new { Status = "Failed", StatusMessage = "Payer ID is required!" });
			}

			if (string.IsNullOrEmpty(model.AgencyCode))
			{
				return Json(new { Status = "Failed", StatusMessage = "Select Revenue Agency!" });
			}

			if (string.IsNullOrEmpty(model.RevenueCode))
			{
				return Json(new { Status = "Failed", StatusMessage = "Select Revenue!" });
			}

			if (string.IsNullOrEmpty(model.AppliedDate))
			{
				return Json(new { Status = "Failed", StatusMessage = "Select Applied Date!" });
			}
			if (string.IsNullOrEmpty(model.Amount) && Convert.ToDecimal(model.Amount) == 0)
			{
				return Json(new { Status = "Failed", StatusMessage = "Amount is required!" });
			}
			if (string.IsNullOrEmpty(model.BillType))
			{
				return Json(new { Status = "Failed", StatusMessage = "Bill Type is required!" });
			}
			if (string.IsNullOrEmpty(model.BillType))
			{
				return Json(new { Status = "Failed", StatusMessage = "Bill Type is required!" });
			}
			if (string.IsNullOrEmpty(model.Currency))
			{
				return Json(new { Status = "Failed", StatusMessage = "Currency is required!" });
			}

			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var branchId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;

			string payerId = model.PayerId;
			string agencyCode = model.AgencyCode.Split(" ")[0];
			string revenueCode = model.RevenueCode.Split(" ")[0];
			decimal amount = Convert.ToDecimal(model.Amount);
			string appliedDate = model.AppliedDate;
			var payer = _ebsRcmService.ValidatePayerId(payerId).Result;
			model.PayerName = payer.Fullname;
            if (Log.IsDebugEnabled)
            {
                Log.Debug("GenerateNewBill=> Request :::::GenerateBillReference :::: " + model.ToString());
            }
            var billGenResp = _billMgmtService.GenerateBillReference(payerId, model.PayerName, agencyCode, revenueCode, appliedDate, model.Currency, model.BillType, amount, userId);

			if (billGenResp.Status == "Success")
			{
                //post to EBS-RCM
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("GenerateNewBill=> Request :::::=> " + model.ToString());
                }
                var billPushResponse = _ebsRcmService.GenerateBillReference(payerId, billGenResp.BillReferenceNo, agencyCode, revenueCode, amount, appliedDate, billGenResp.AssessmentRefNo).Result;
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("GenerateNewBill=> Response :::::=> " + billPushResponse.ToString());
                }
                if (billPushResponse.Status.ToUpper() == "SUCCESS")
				{
                   

                    _billMgmtService.UpdateBillReferenceStatus(billGenResp.BillReferenceNo, billPushResponse.BillReferenceNo, "Generated", userId);
					TempData.Remove("RequestToken");

					return Json(new { Status = "Success", StatusMessage = "Bill Generated Successfully", BillReferenceNo = billPushResponse.BillReferenceNo });
				}
				else
				{
                  
                    return Json(new { Status = "Failed", StatusMessage = "Failed to generate bill on Central database. Please try again later", BillReferenceNo = billGenResp.BillReferenceNo });
				}


				// Remove the token to prevent reuse

			}
			else
			{
				return Json(billGenResp);
			}

		}

		[HttpGet("/confirmbill")]
		public async Task<IActionResult> ViewBillGenerated ( string billRefNo )
		{
			var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var tellerId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.GroupSid)?.Value;
			var branchId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.PrimarySid)?.Value;

			var trnx = await _transactionService.GetUnAuthTransactionByBillRef(billRefNo);

			var role = await _roleService.GetRoleById(userRole);

			BillViewModel model = new BillViewModel();
			var token = Guid.NewGuid().ToString();
			TempData["RequestToken"] = token; // Store in TempData
			model.RequestToken = token;

			var bill = _billMgmtService.GetBillGenerated(billRefNo);

			var billValidation = await _ebsRcmService.ValidateReference(billRefNo, bill.BillType, null, tellerId, bill.Currency, "");

			if (string.IsNullOrEmpty(billValidation.CreditAccount))
				model.Authorized = 0;
			else
				model.Authorized = 1;

			model.PayerId = bill.PayerID;
			model.PayerName = bill.PayerName;
			model.AgencyCode = bill.AgencyCode;
			model.RevenueCode = bill.RevenueCode;
			model.Amount = billValidation.AmountDue.ToString("N");
			model.AppliedDate = bill.AppliedDate;
			model.DateCreated = bill.Created;
			model.LastModifiedBy = bill.LastModifiedBy;
			model.LastModifiedDate = bill.Updated;
			model.CreatedBy = bill.CreatedBy;
			model.BillReferenceNo = bill.BillReferenceNo;
			model.BillStatus = bill.BillStatus;
			model.ViewRights = role.Elevation;
            //model.TransactionId = trnx.Id;

           
            if (trnx != null)
			{
				model.TransactionId = trnx.Id;
				if (role.Elevation > 1 && trnx != null)
				{
					if (trnx.TransactionStatus == "NEW")
					{
						model.ViewRights = role.Elevation;
					}
					else
					{
						model.ViewRights = 0;
					}
				}
			}
            var tranxs = _transactionService.GetDailyTransaction(bill.BillReferenceNo);
            if (tranxs != null)
            {
                model.TransactionId = tranxs.Id;
                model.IsAuthorized = tranxs.IsAuthorized;
                model.IsCompleted = tranxs.TransactionStatus == "COMPLETED" ? true : false;
                model.TransactionToken = tranxs.RetrievalReferenceNo;

				if (model.ViewRights ==1)
				{

				}
            }
            else
            {
                model.TransactionToken = _transactionService.GenerateRetrievalReferenceNo(bill.RevenueCode);
            }

            return View(model);

		}

		[HttpGet("/validatebill")]
		public IActionResult ValidateExistingBill ()
		{
			BillViewModel model = new BillViewModel();


			return View(model);

		}

		[HttpPost("/postbill")]
		public async Task<IActionResult> PostValidateBill ( [FromBody] BillValidationRequest request )
		{
			var userRole = HttpContext.User.Claims.Where(c => c.Type == ClaimTypes.Role).First()?.Value;
			var userId = HttpContext.User.Claims.Where(c => c.Type == ClaimTypes.Sid).FirstOrDefault()?.Value;
			var tellerId = HttpContext.User.Claims.Where(c => c.Type == ClaimTypes.GroupSid).FirstOrDefault()?.Value;
			var branchId = HttpContext.User.Claims.Where(c => c.Type == ClaimTypes.PrimarySid).FirstOrDefault()?.Value;
            //if (string.IsNullOrEmpty(request.BillReferenceNo))
            //{
            //	return Json(new { Status = "Failed", StatusMessage = "Payer ID is required!" });
            //}

            if (Log.IsDebugEnabled)
            {
                Log.Debug("PostValidateBill=> Request :::::=> " + request.ToString());
            }

            var billResponse = await _ebsRcmService.ValidateReference(request.BillReferenceNo, request.Type, null, tellerId, request.Currency, "");

			if (billResponse != null)
			{
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("PostValidateBill=> Validate Bill Reference :::::=> " + billResponse.ToString());
                }
                if (billResponse.Status.Trim().ToUpper() == "SUCCESS")
				{
                    if (Log.IsDebugEnabled)
                    {
                        Log.Debug("PostValidateBill=> checking if Bill is already registered :::::=> " + request.BillReferenceNo);
                    }

					if(billResponse.AmountDue <1)
					{
                        return Json(new { Status = "Failed", StatusMessage = "Bill Amount due is zero!", BillReferenceNo = request.BillReferenceNo, Bill = billResponse });
                    }
                    var billExist = _billMgmtService.GetBillGenerated(request.BillReferenceNo) != null;

					if (!billExist)
					{
                        if (Log.IsDebugEnabled)
                        {
                            Log.Debug("PostValidateBill=> checking if Bill is not registered! Registering... :::::=> " + request.BillReferenceNo);
                        }

                        var bill = _billMgmtService.GetBillGenerated(request.BillReferenceNo);

						if (bill != null) 
						{
                            var names = billResponse.Fullname != null ? billResponse.Fullname : billResponse.PayerName;
                            _billMgmtService.UpdateBill(bill.Id,request.BillReferenceNo, names, request.BillReferenceNo, billResponse.Pid, billResponse.AgencyCode, billResponse.RevenueCode, billResponse.AppliedDate, billResponse.Currency, request.Type, billResponse.AmountDue, userId);

                            if (Log.IsDebugEnabled)
                            {
                                Log.Debug("PostValidateBill=> Bill Registration Successful... :::::=> " + request.BillReferenceNo);
                            }
                            return Json(new { Status = "Success", StatusMessage = "Bill Exist", BillReferenceNo = request.BillReferenceNo, Bill = billResponse });
                        }
						else
						{
                            var names = billResponse.Fullname != null ? billResponse.Fullname : billResponse.PayerName;
							var payerType = "";
                            if (billResponse.Pid.StartsWith("N-")) payerType = "N";
                            if (billResponse.Pid.StartsWith("J-")) payerType = "J";
                            if (billResponse.Pid.StartsWith("C-")) payerType = "C";


                            var billGenResponse = _billMgmtService.AddBill(payerType, request.BillReferenceNo, names, request.BillReferenceNo, billResponse.Pid, billResponse.AgencyCode, billResponse.RevenueCode, billResponse.AppliedDate, billResponse.Currency, request.Type, billResponse.AmountDue, userId);

                            if (billGenResponse.Status == "Success")
                            {
                                if (Log.IsDebugEnabled)
                                {
                                    Log.Debug("PostValidateBill=> Bill Registration Successful... :::::=> " + request.BillReferenceNo);
                                }
                                return Json(new { Status = "Success", StatusMessage = "Bill Exist", BillReferenceNo = request.BillReferenceNo, Bill = billResponse });
                            }
                            else
                            {
                                if (Log.IsDebugEnabled)
                                {
                                    Log.Debug(string.Format("PostValidateBill=> Bill Registration failed... :::::=> {0 }, {1}", request.BillReferenceNo, billGenResponse.StatusMessage));
                                }
                                return Json(new { Status = "Failed", BillReferenceNo = request.BillReferenceNo, StatusMessage = billGenResponse.StatusMessage });
                            }

                        }


                    }
					else
					{
                        if (Log.IsDebugEnabled)
                        {
                            Log.Debug(string.Format("PostValidateBill=> Bill already  registered... :::::=> {0 }, {1}", request.BillReferenceNo, "Bill Exist"));
                        }

                        return Json(new { Status = "Success", BillReferenceNo = request.BillReferenceNo, StatusMessage = "Bill Exist", Bill = billResponse });
					}
				}
				else
				{
                    if (Log.IsDebugEnabled)
                    {
                        Log.Debug(string.Format("PostValidateBill=> Bill not  registered... :::::=> {0 }, {1}", request.BillReferenceNo, billResponse.StatusMessage));
                    }

                    return Json(new { Status = "Failed", BillReferenceNo = request.BillReferenceNo, StatusMessage = billResponse.StatusMessage });
				}

			}
			else
			{
                if (Log.IsDebugEnabled)
                {
                    Log.Debug(string.Format("PostValidateBill=> Bill already  registered... :::::=> {0 }, {1}", request.BillReferenceNo, "Bill cannot be validated. Please, contact support.")); 
                }
                return Json(new { Status = "Failed", StatusMessage = "Bill cannot be validated. Please, contact support." });
			}


		}

		[HttpGet("/billlist")]
		public IActionResult ViewListOfBills ()
		{


			return View();
		}


		[HttpPost]
		public JsonResult GetBills ()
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

				var bills = _billMgmtService.GetBillsGenerated();





				var data = bills.AsQueryable();

				//Search  
				if (!string.IsNullOrEmpty(searchValue))
				{
					data = data.Where(p =>
					 (
						 p.RevenueCode != null && p.RevenueCode.ToUpper().Contains(searchValue.ToUpper()))
						 || (p.AgencyCode != null && p.AgencyCode.ToUpper().Contains(searchValue.ToUpper()))
						 || (p.BillReferenceNo != null && p.BillReferenceNo.ToUpper().Contains(searchValue.ToUpper()))
						 || (p.BillStatus != null && p.BillStatus.ToUpper().Contains(searchValue.ToUpper()))
						 || (p.PayerID != null && p.PayerID.ToUpper().Contains(searchValue.ToUpper()))
					 );
				}


				//total number of rows count   
				recordsTotal = data.ToList().Count();
				//Paging   
				var billsView = data.Skip(skip).Take(pageSize).ToList().Select(( u, id ) => new BillViewModel()
				{

					SNo = (id + 1).ToString(),
					Amount = u.BillAmount.ToString("N"),
					AgencyCode = u.AgencyCode,
					RevenueCode = u.RevenueCode,
					PayerId = u.PayerID,
					BillReferenceNo = u.BillReferenceNo,

					BillStatus = u.BillStatus,
					AppliedDate = u.AppliedDate,
					CreatedBy = u.CreatedBy,
					DateCreated = u.Created,
					LastModifiedBy = u.LastModifiedBy,
					LastModifiedDate = u.Updated,



				}).ToList();
				//Returning Json Data  
				return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = billsView });
				//  return Json(new DataTablesResponse(requestModel.Draw, data, filteredCount, totalCount), JsonRequestBehavior.AllowGet);

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}

		[HttpGet("/Receipt")]
		public IActionResult Receipt ()
		{

			return View();
		}


		[HttpGet("/ReceiptValidation")]
		public IActionResult ReceiptValidation ()

		{

			return View();
		}

		[HttpGet("/Report")]
		public IActionResult Report ()

		{

			return View();
		}

	}
}
