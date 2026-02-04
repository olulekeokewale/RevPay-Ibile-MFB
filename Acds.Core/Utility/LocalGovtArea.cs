using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.Utility
{
	public class LocalGovtArea : IEntity<Int64>
	{
		[Key]
		public long Id { get; set; }
		public DateTime Created { get; set; }

		public string LGAName { get; set; }

		[ForeignKey(nameof(State))]

		public int StateId { get; set; }

		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
	}
}
