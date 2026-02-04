using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace Acds.Core.AuditManagement.Audit
{
	public class AuditLog : IEntity<Int64>
	{
		public long Id { get; set; }
		public long TenantId { get; set; } = 0;
		public string UserId { get; set; }
		public string ActionName { get; set; }
		public string ControllerName { get; set; }
		public string Activity { get; set; } // PAGE_ACCESS, UPDATE, INSERT
		public string EntityName { get; set; }
		public Int64 EntityId { get; set; }
		public string OldValue { get; set; }
		public string NewValue { get; set; }
		public string IpAddress { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		/// Gets or sets the Timestamp
		/// </summary>
		[Timestamp] public byte[] RowVersion { get; set; }

		public AuditLog() { }

		public AuditLog(string userId, string action, string ipAddress)
		{
			UserId = userId;
			ActionName = action;
			EntityName = "";
			EntityId = -1;
			OldValue = "";
			NewValue = "";
			IpAddress = ipAddress;
			this.Created = this.Updated = DateTime.Now;
			this.CreatedBy = this.LastModifiedBy = "System";

		}
		public AuditLog(string userId, string action, string controller, string ipAddress)
		{
			UserId = userId;
			ActionName = action;
			ControllerName = controller;
			Activity = "PAGE_ACCESS";
			EntityName = "";
			EntityId = -1;
			OldValue = "";
			NewValue = "";
			IpAddress = ipAddress;
			this.Created = this.Updated = DateTime.Now;
			this.CreatedBy = this.LastModifiedBy = "System";

		}
		public AuditLog(string userId, string action, string controller, string activityName, string entityName, Int64 entityId, string oldValue, string newValue, string ipAddress)
		{
			UserId = userId;
			ActionName = action;
			ControllerName = controller;
			Activity = activityName;
			EntityName = entityName;
			EntityId = entityId;
			OldValue = oldValue;
			NewValue = newValue;
			IpAddress = ipAddress;
			this.Created = this.Updated = DateTime.Now;
			this.CreatedBy = this.LastModifiedBy = "System";

		}


	}
}
