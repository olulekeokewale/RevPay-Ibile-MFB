namespace Acds.RevPayClient.WebCore.Areas.Admin.Models.Audit
{
	public class AuditReportFilterViewModel
	{

		public string UserId { get; set; }

		public DateTime? StartDate { get; set; }
		public DateTime? EndDate { get; set; }

		public AuditReportFilterViewModel()
		{



		}
	}
}
