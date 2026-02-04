using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.Sweeps
{
	public class Sweep : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public DateTime SweepDate { get; set; }
		public int SweepType { get; set; } //IntraBank, InterBank 
		public string SourceAccount { get; set; }
		public string DestinationAccount { get; set; }
		public decimal AccountClosingBalance { get; set; }
		public string SourceBank { get; set; }
		public decimal DebitAmount { get; set; }
		public string DebitRRN { get; set; }
		public string DebitBillReferenceNo { get; set; }
		public string DebitNarration { get; set; }
		public int DebitStatus { get; set; }
		public string CreditRRN { get; set; }
		public string CreditBillReferenceNo { get; set; }
		public string CreditNarration { get; set; }
		public int CreditStatus { get; set; }
		public decimal CreditAmount { get; set; }
		public string DestinationBank { get; set; }
		public string TellerID { get; set; }
		public int Status { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

		public Sweep ()
		{
		}
		public Sweep ( DateTime sweepDate, int sweepTypeId, string sourceAccount, string destinationAccount, string sourceBank, string destinationBank, decimal closingBalance, string tellerId , string createdBy)
		{
			this.SweepDate = sweepDate;
			this.SweepType = sweepTypeId;
			this.AccountClosingBalance = closingBalance;
			this.SourceAccount = sourceAccount;
			this.DestinationAccount = destinationAccount;
			this.SourceBank = sourceBank;
			this.DestinationBank = destinationBank;
			this.Status = 0;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.Created = this.Updated = DateTime.Now;
			this.CreditAmount = this.DebitAmount = 0;
			this.CreditStatus = this.DebitStatus = 0;
			this.CreditNarration = this.DebitNarration = "";
			this.CreditBillReferenceNo = this.DebitBillReferenceNo = "";
			this.CreditRRN = this.DebitRRN = "";
			this.TellerID = tellerId;

		}
	}
}
