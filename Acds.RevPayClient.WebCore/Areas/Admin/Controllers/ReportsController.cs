using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Acds.RevPayClient.Services.Reports;
using Acds.RevPayClient.Services.Sweeps;
using Acds.RevPayClient.WebCore.ViewModels.Reports;
using Acds.RevPayClient.WebCore.ViewModels.Sweeps;
using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("admin" + "/[controller]")]
	[AuditLogAction]
	//[ExpiredClaimsCheck]
	[SessionExpire]
	public class ReportsController : Controller
	{
		private readonly IReportMgmtService _rptMgmtService;
        private readonly ISweepService _sweepService;
        public ReportsController ( IReportMgmtService rptMgmtService, IWebHelper webHelper, ISweepService sweepService ) //: base(webHelper)
		{
			_rptMgmtService = rptMgmtService;
            _sweepService = sweepService;
        }

		public IActionResult Index ()
		{
			return View();
		}

		[HttpGet("/adminreports")]
		public IActionResult ViewReports ()
		{
			var model = new ReportFilterViewModel();

			return View(model);
		}

		[HttpPost("getbillreports")]
		public JsonResult GetBillGenerationReport ( ReportFilterViewModel reportFilter )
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
				//int recordsTotal = 0;

				var bills = _rptMgmtService.GetBillGenerationReports(reportFilter.StartDate, reportFilter.EndDate).AsQueryable(); 

                //Search  
                // Filtering by custom report filter
                if (!string.IsNullOrEmpty(reportFilter.ReportFilterTypeValue))
                {
                    switch (reportFilter.ReportFilterTypeId)
                    {
                        case ReportFilterEnum.PaymentReference:
                            bills = bills.Where(p => p.TransReference != null &&
                                                     p.TransReference.ToUpper().Contains(reportFilter.ReportFilterTypeValue.ToUpper()));
                            break;
                        case ReportFilterEnum.BillReferenceNo:
                            bills = bills.Where(p => p.BillReferenceNo != null &&
                                                     p.BillReferenceNo.ToUpper().Contains(reportFilter.ReportFilterTypeValue.ToUpper()));
                            break;
                        case ReportFilterEnum.TaxPayerId:
                            bills = bills.Where(p => p.TaxPayerId != null &&
                                                     p.TaxPayerId.ToUpper().Contains(reportFilter.ReportFilterTypeValue.ToUpper()));
                            break;
                        case ReportFilterEnum.TellerId:
                            bills = bills.Where(p => p.TellerID != null &&
                                                     p.TellerID.ToUpper().Contains(reportFilter.ReportFilterTypeValue.ToUpper()));
                            break;
                        case ReportFilterEnum.Status:
                            bills = bills.Where(p => p.PaymentStatus != null &&
                                                     p.PaymentStatus.ToUpper().Contains(reportFilter.ReportFilterTypeValue.ToUpper()));
                            break;
                    }
                }

                // Global search
                if (!string.IsNullOrEmpty(searchValue))
                {
                    bills = bills.Where(p =>
                        (p.TellerID != null && p.TellerID.ToUpper().Contains(searchValue.ToUpper())) ||
                        (p.TaxPayerName != null && p.TaxPayerName.ToUpper().Contains(searchValue.ToUpper())) ||
                        (p.TransNarration != null && p.TransNarration.ToUpper().Contains(searchValue.ToUpper())) ||
                        (p.AgencyCode != null && p.AgencyCode.ToUpper().Contains(searchValue.ToUpper())) ||
                        (p.TaxPayerId != null && p.TaxPayerId.ToUpper().Contains(searchValue.ToUpper())) ||
                        (p.TellerName != null && p.TellerName.ToUpper().Contains(searchValue.ToUpper())) ||
                        (p.BillReferenceNo != null && p.BillReferenceNo.ToUpper().Contains(searchValue.ToUpper()))
                    );
                }

                // Total records before paging
                int recordsTotal = bills.Count();

                // Apply paging
                var data = bills
                    .Skip(skip)
                    .Take(pageSize)
                    .Select((c, index) => new ReportItem
                    {
                        SNo = (skip + index + 1).ToString(),
                        AgencyCode = c.AgencyCode,
                        Currency = c.Currency,
                        RevenueCode = c.RevenueCode,
                        BillReferenceNo = c.BillReferenceNo,
                        TaxPayerName = c.TaxPayerName,
                        BillAmount = c.BillAmount,
                        BillGenDate = c.BillGenDate,
                        TaxPayerId = c.TaxPayerId,
                        AmountPaid = c.AmountPaid,
                        ReceiptNo = c.ReceiptNo,
                        PaymentInitDate = c.PaymentInitDate,
                        TransReference = c.TransReference,
                        TellerID = c.TellerID,
                        BranchCode = c.BranchCode,
                        BranchName = c.BranchName,
                        TransNarration = c.TransNarration,
                        PaymentDate = c.PaymentDate,
                        PaymentStatus = c.PaymentStatus,
                    }).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsFiltered = recordsTotal,
                    recordsTotal = recordsTotal,
                    data = data
                });
                //}).ToList();
                //Returning Json Data  
                return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
				//  return Json(new DataTablesResponse(requestModel.Draw, data, filteredCount, totalCount), JsonRequestBehavior.AllowGet);

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}

        [HttpGet("/adminsweeprpt")]
        public IActionResult ViewSweepReports ()
        {
            var model = new ReportFilterViewModel();

            return View(model);
        }


        [HttpPost("/getadminsweeps")]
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

    }
}
