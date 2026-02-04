using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.EbsRcm
{
	public class BillType : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public string Type { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

		public BillType () { }
		public BillType ( string type, string createdBy )
		{
			Type = type;
			Created = Updated = DateTime.Now;
			CreatedBy = LastModifiedBy = createdBy;
		}
	}


}
