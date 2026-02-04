using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.Branches
{
	public class BranchUser : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public Int64 BranchId { get; set; }
		public string UserId { get; set; }
		public string TellerId { get; set; }
		public decimal TellerLimit { get; set; }
		public int Status { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }

		public BranchUser() { }

		public BranchUser(long branchId, string userId, string tellerId, decimal limit, string createdBy)
		{

			BranchId = branchId;
			UserId = userId;
			TellerId = tellerId;
			TellerLimit = limit;
			Status = 1;
			Created = Updated = DateTime.Now;
			LastModifiedBy = CreatedBy = createdBy;

		}
	}
}
