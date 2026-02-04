using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace Acds.Core.AccessManagement.Users
{
	public class Role : IEntity<string>
	{
		[Key]
		public string Id { get; set; }
		public bool IsSystemRole { get; set; }
		public bool IsBranchUser { get; set; } // True or False
		public int Elevation { get; set; } // 0,1,2
		public string RoleName { get; set; }
		public string AreaName { get; set; }
		public string Description { get; set; }
		public bool Active { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
		public Role() { }
		public Role(string id) { }
		public Role(string roleName, string areaName, string description, bool isActive, bool isSysRole, bool isBranchRole, string createdby)
		{
			this.RoleName = roleName;
			this.AreaName = areaName;
			this.Description = description;
			this.IsSystemRole = IsSystemRole;
			this.IsBranchUser = isBranchRole;

			this.Active = isActive;

			this.CreatedBy = this.LastModifiedBy = createdby;
			this.Created = this.Updated = DateTime.Now;
		}
	}
}
