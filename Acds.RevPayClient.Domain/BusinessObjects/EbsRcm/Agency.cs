using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.EbsRcm
{
	public class Agency : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public string AgencyOrcFullName { get; set; }
		public string AgencyRef { get; set; }
		public string FullName { get; set; }
		public string HeadRef { get; set; }
		public string OrcAgency { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

		public Agency () { }

		public Agency ( string agencyOrcFullName, string agencyRef, string fullName, string headRef, string orcAgency, string createdBy )
		{
			AgencyOrcFullName = agencyOrcFullName;
			AgencyRef = agencyRef;
			FullName = fullName;
			HeadRef = headRef;
			OrcAgency = orcAgency;
			Created = Updated = DateTime.Now;
			CreatedBy = LastModifiedBy = createdBy;
		}
	}
}
