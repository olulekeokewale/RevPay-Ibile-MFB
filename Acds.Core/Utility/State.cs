using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.Utility
{
	public class State : IEntity<Int64>
	{
		[Key]
		public long Id { get; set; }

		public string StateName { get; set; }

		public string Capital { get; set; }

		[ForeignKey(nameof(Country))]
		public int CountryId { get; set; }

		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
	}
}
