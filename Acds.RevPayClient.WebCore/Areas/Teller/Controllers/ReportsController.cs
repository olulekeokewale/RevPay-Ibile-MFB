using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Acds.Core.Web.Framework.Controllers;
using Acds.RevPayClient.Services.Reports;
using Acds.RevPayClient.WebCore.ViewModels.Reports;
using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.WebCore.Areas.Teller.Controllers
{
	[Area("Teller")]
	[Route("teller" + "/[controller]")]
	public class ReportsController : BaseController
    {
		private readonly IReportMgmtService _rptMgmtService;
		public ReportsController ( IReportMgmtService rptMgmtService, IWebHelper webHelper )  : base(webHelper)
		{
			_rptMgmtService = rptMgmtService;
		}

		public IActionResult Index ()
		{
			return View();
		}

		[HttpGet("/reports")]
		public IActionResult ViewReports ()
		{
			var model = new ReportFilterViewModel();

			return View(model);
		}

        [HttpPost("getbillreports")]
        public JsonResult GetBillGenerationReport(ReportFilterViewModel reportFilter)
        {
            try
            {
                var draw = HttpContext.Request.Form["draw"].FirstOrDefault();
                var start = Request.Form["start"].FirstOrDefault();
                var length = Request.Form["length"].FirstOrDefault();
                var searchValue = Request.Form["search[value]"].FirstOrDefault();

                int pageSize = length != null ? Convert.ToInt32(length) : 10;
                int skip = start != null ? Convert.ToInt32(start) : 0;

                // Fetch all bills (you may want to make this IQueryable from DB for efficiency)
                var bills = _rptMgmtService.GetBillGenerationReports(reportFilter.StartDate, reportFilter.EndDate).AsQueryable();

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
                        PayerType = c.PayerType,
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
            }
            catch (Exception ex)
            {
                // log exception
                return Json(new { recordsFiltered = 0, recordsTotal = 0, data = new List<ReportItem>() });
            }
        }



    }
}
