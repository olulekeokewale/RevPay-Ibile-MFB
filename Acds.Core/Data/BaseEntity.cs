using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.Data
{
	public abstract class BaseEntity : IEntity<Int64>
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		[StringLength(50)]
		public string CreatedBy { get; set; }
		[StringLength(50)]
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }
	}
}
