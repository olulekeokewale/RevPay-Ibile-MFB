using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.AccessManagement.Users
{
	public class UserProfile : IEntity<Int64>
	{


		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		public string UserId { get; set; }
		public string Firstname { get; set; }
		public string Middlename { get; set; }
		public string Surname { get; set; }
		public string Email { get; set; }
		public string MobilePhoneNo { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
	}
}
