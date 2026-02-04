using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.EbsRcm
{
	public class Revenue : IEntity<Int64>
	{
		////{\"AgencyHead\":\"425\",\"RevCode\":\"0008049\",\"RevName\":\"Unclaimed Salaries\",\"OrcRev\":\"33345\",\"AgencyOrcRevName\":\"0008049 -- 33345 -- Unclaimed Salaries\"}

		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public string AgencyHead { get; set; }
		public string RevCode { get; set; }
		public string RevName { get; set; }
		public string OrcRev { get; set; }
		public string AgencyOrcRevName { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }
		public Revenue () { }
		public Revenue ( string agencyHead, string revCode, string revName, string orcRev, string agencyOrcRevName, string createdBy )
		{
			AgencyHead = agencyHead;
			RevCode = revCode;
			RevName = revName;
			OrcRev = orcRev;
			AgencyOrcRevName = agencyOrcRevName;
			Created = Updated = DateTime.Now;
			CreatedBy = LastModifiedBy = createdBy;
		}
	}
}
