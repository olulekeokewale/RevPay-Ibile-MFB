using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.Collections
{
	public class DailyTransaction : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public string? PayerID { get; set; }
		public long BillId { get; set; }
		public string BranchCode { get; set; }
		public string TransactionToken { get; set; }
		public string? RetrievalReferenceNo { get; set; }
		public string BillType { get; set; }
		public string BillReferenceNo { get; set; }
		public decimal? Amount { get; set; }
		public string Narration { get; set; }
		public string BankNote { get; set; }
		public bool IsAuthorized { get; set; }
		public bool PaymentPushed { get; set; }
		public string CurrencyCode { get; set; }
		public string TransactionStatus { get; set; }// NEW, AUTHORIZED, COMPLETED
		public string CreatedBy { get; set; }
		public string? AuthorizedBy { get; set; }
		public string LastModifiedBy { get; set; }
		public DateTime? DateSuccessful { set; get; }
		public DateTime? DateAuthorized { set; get; }
		public DateTime Created { set; get; }
		public DateTime Updated { set; get; }
		[Timestamp] public byte[] RowVersion { get; set; }


		public DailyTransaction ()
		{
			this.TransactionStatus = "NEW";
		}


		public DailyTransaction ( Int64 billId, string payerId, string billReferenceNo, string billType, string ttoken, string currency, string narration, string bankNote, decimal amountToPay, string createdBy, string branchCode )
		{
			this.BillId = billId;
			this.PayerID = payerId;
			this.BillReferenceNo = billReferenceNo;
			this.BillType = billType;
			this.CurrencyCode = currency;
			this.BankNote = bankNote;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.BranchCode = branchCode;
			this.Created = this.Updated = DateTime.Now;
			this.Amount = amountToPay;
			this.IsAuthorized = false;
			this.TransactionStatus = "NEW";
			this.Narration = narration;
			this.TransactionToken = ttoken;
			this.PaymentPushed = false;

		}
		public DailyTransaction ( Int64 billId, string billReferenceNo, string billType, string ttoken, string narration, string currency, string bankNote, decimal amountToPay, string createdBy, string branchCode )
		{
			this.BillId = billId;
			this.BillReferenceNo = billReferenceNo;
			this.BillType = billType;
			this.CurrencyCode = currency;
			this.BankNote = bankNote;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.BranchCode = branchCode;
			this.Created = this.Updated = DateTime.Now;
			this.Amount = amountToPay;
			this.IsAuthorized = false;
			this.PaymentPushed = false;
			this.TransactionStatus = "NEW";
			this.Narration = narration;
			this.TransactionToken = ttoken;
		}
	}

}
