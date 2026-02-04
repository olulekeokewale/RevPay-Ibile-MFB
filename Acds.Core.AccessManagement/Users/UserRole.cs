

namespace Acds.Core.AccessManagement.Users
{
	using Acds.Core.Data;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;
	public class UserRole : IEntity<Int64>
	{


		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		public string UserId { get; set; }
		public string RoleId { get; set; }
		public int RecordStatus { get; set; }

		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
		[NotMapped]
		public RecordStatusEnum Status
		{
			get { return (RecordStatusEnum)RecordStatus; }
			set { RecordStatus = (int)value; }
		}

		public UserRole()
		{

		}

		public UserRole(string userRoleId, string roleId, string createdBy)
		{
			UserId = userRoleId;
			RoleId = roleId;

			this.Status = RecordStatusEnum.Active;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.Created = this.Updated = DateTime.Now;


		}
	}
}
