using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AccessManagement.Services;
using Acds.Core.AuditManagement.Audit;
using Acds.Core.AuditManagement.Filters;
using Acds.RevPayClient.WebCore.Areas.Admin.Models.Audit;
using Acds.RevPayClient.WebCore.Areas.Admin.Models.Roles;
using Microsoft.AspNetCore.Mvc;


namespace Acds.RevPayClient.WebCore.Areas.Admin.Controllers
{
	[Area("admin")]
	[AuditLogAction]
	//[ExpiredClaimsCheck]
	[SessionExpire]
	public class AuditController : Controller
	{
		private readonly IAuditLogService _auditLogService;
		private readonly IUserService _userService;
		public readonly IWebHelper _webHelper;
		public AuditController ( IAuditLogService auditLogService, IUserService userService, IWebHelper webHelper ) //: base(webHelper)
		{
			_auditLogService = auditLogService;
			_userService = userService;
			_webHelper = webHelper;
		}

		public IActionResult Index ()
		{
			return View();
		}

		[HttpGet("/audittrail")]
		public IActionResult ViewAuditTrail ()
		{
			return View();
		}

		[HttpGet("/viewlog")]
		public async Task<IActionResult> ViewLog ( Int64 id )
		{
			var model = new AuditViewModel();
			var log = await _auditLogService.GetAuditLogByIdAsync(id);

			if (log != null)
			{
				var user = await _userService.GetUserByIdAsync(log.UserId);


				model.UserId = log.UserId;
				model.ActionName = log.ActionName;
				model.Activity = log.Activity;
				model.ControllerName = log.ControllerName;
				model.EntityId = log.EntityId;
				model.EntityName = log.EntityName;
				model.NewValue = log.NewValue;
				model.OldValue = log.OldValue;
				model.TenantId = log.TenantId;
				model.UserFullname = user.FullNames;

				model.Created = log.Created.ToString();
				model.Updated = log.Updated.ToString();
				model.CreatedBy = log.CreatedBy;
				model.LastModifiedBy = log.LastModifiedBy;
			}
			return View(model);
		}

		[HttpPost("getlogs")]
		public async Task<JsonResult> GetAuditLogs ( AuditReportFilterViewModel auditFilter )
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


				if (string.IsNullOrEmpty(searchValue)) searchValue = auditFilter.UserId;

				//Paging Size (10,20,50,100)  
				int pageSize = length != null ? Convert.ToInt32(length) : 0;
				int skip = start != null ? Convert.ToInt32(start) : 0;
				int recordsTotal = 0;

				var logs = await _auditLogService.GetAllAuditLogsAsync();

				var users = await _userService.GetAllUsersAsync();

				var loggedUser = (from l in logs
								  join u in users on l.UserId equals u.Id
								  orderby l.Created descending  // Order the results by the Created date in descending order
								  select new
								  {
									  l.Id,
									  l.UserId,
									  l.ActionName,
									  l.Activity,
									  l.ControllerName,
									  l.EntityId,
									  l.EntityName,
									  l.NewValue,
									  l.OldValue,
									  l.TenantId,
									  FullNames = u.Surname + " " + u.Firstname,  // Combine user Surname and Firstname
									  l.Created,
									  l.Updated,
									  l.CreatedBy,
									  l.LastModifiedBy
								  });

				recordsTotal = loggedUser.Count();

				//Search  
				// Search filter
				if (!string.IsNullOrEmpty(searchValue))
				{
					loggedUser = loggedUser.Where(p =>
						(p.ActionName != null && p.ActionName.ToUpper().Contains(searchValue.ToUpper())) ||
						(p.Activity != null && p.Activity.ToUpper().Contains(searchValue.ToUpper())) ||
						(p.ControllerName != null && p.ControllerName.ToUpper().Contains(searchValue.ToUpper())) ||
						(p.OldValue != null && p.OldValue.ToUpper().Contains(searchValue.ToUpper())) ||
						(p.NewValue != null && p.NewValue.ToUpper().Contains(searchValue.ToUpper())) ||
						(p.FullNames != null && p.FullNames.ToUpper().Contains(searchValue.ToUpper()))
					);
				}

				if (auditFilter.UserId != null)
				{
					loggedUser = loggedUser.Where(p => p.FullNames.ToUpper().Contains(auditFilter.UserId.ToUpper()));
				}

				if (auditFilter.StartDate != null && auditFilter.EndDate != null)
				{
					loggedUser = loggedUser.Where(p => p.Created.Date >= auditFilter.StartDate.Value.Date && p.Created.Date <= auditFilter.EndDate.Value.Date);
				}


				//total number of rows count   
				var recordsFiltered = loggedUser.Count();

				//Paging   
				var logsView = loggedUser.Skip(skip)
									.Take(pageSize).ToList().Select(( u, id ) => new AuditViewModel()
									{

										SNo = (skip + id + 1).ToString(),
										Id = u.Id,
										UserId = u.UserId,
										ActionName = u.ActionName,
										Activity = u.Activity,
										ControllerName = u.ControllerName,
										EntityId = u.EntityId,
										EntityName = u.EntityName,
										NewValue = u.NewValue,
										OldValue = u.OldValue,
										TenantId = u.TenantId,
										UserFullname = u.FullNames,

										Created = u.Created.ToString(),
										Updated = u.Updated.ToString(),
										CreatedBy = u.CreatedBy,
										LastModifiedBy = u.LastModifiedBy,

									}).ToList();
				//Returning Json Data  
				return Json(new { draw = draw, recordsFiltered = recordsFiltered, recordsTotal = recordsTotal, data = logsView });
				//  return Json(new DataTablesResponse(requestModel.Draw, data, filteredCount, totalCount), JsonRequestBehavior.AllowGet);

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}

	}
}
