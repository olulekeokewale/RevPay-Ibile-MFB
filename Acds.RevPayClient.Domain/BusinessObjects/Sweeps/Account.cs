using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.Sweeps
{
	public class Account : IEntity<int>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public string AccountName { get; set; }
		public string AccountNo { get; set; }

		public string Description { get; set; }
		public int Status { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

		public Account ()
		{
		}
		public Account ( string accountName, string accountNo, string description, string createdBy )
		{
			this.AccountName = accountName;
			this.AccountNo = accountNo;
			this.Description = description;
			this.Status = 0;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.Created = this.Updated = DateTime.Now;


		}
	}
}
