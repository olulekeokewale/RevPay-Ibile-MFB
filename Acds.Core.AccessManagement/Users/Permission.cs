using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.AccessManagement.Users
{
	public class Permission : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		public string SystemName { get; set; }
		public Int64 PageId { get; set; }
		public string RoleId { get; set; }
		public string Description { get; set; }
		public int Status { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }


		public Permission() { }
		public Permission(Int64 id) { }
	}
}
