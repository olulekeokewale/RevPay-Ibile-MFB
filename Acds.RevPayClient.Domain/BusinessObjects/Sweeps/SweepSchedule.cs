using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.Sweeps
{
	public class SweepSchedule : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public string SourceAccount { get; set; }
		public string DestinationAccount { get; set; }
		public int SweepType { get; set; } //IntraBank, InterBank

		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }
	}
}
