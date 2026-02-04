namespace Acds.RevPayClient.WebCore.Areas.Admin.Models.Roles
{
	public class AuditViewModel
	{
		public string SNo { get; set; }
		public Int64 Id { get; set; }
		public string UserId { get; set; }
		public string UserFullname { get; set; }
		public string ActionName { get; set; }
		public string ControllerName { get; set; }
		public Int64 TenantId { get; set; }
		public string Activity { get; set; }
		public string EntityName { get; set; }
		public Int64 EntityId { get; set; }
		public string OldValue { get; set; }
		public string NewValue { get; set; }
		public string Created { get; set; }
		public string Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }



		public AuditViewModel()
		{

		}
	}
}
