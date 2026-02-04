using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.AccessManagement.Users
{
	public class Page : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		public string ActionName { get; set; }
		public string ControllerName { get; set; }
		public string ShortenUrl { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
		public Page() { }
		public Page(Int64 id) { }
	}
}
