using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.RevPayClient.Domain.BusinessObjects.Collections
{
	public class Receipt : IEntity<Int64>
	{

		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
		public long TransactionId { get; set; }
		public string PayerID { get; set; }
		public string BillReferenceNo { get; set; }
		public string TransID { get; set; }
		public string TransCode { get; set; }
		public string ReceiptNumber { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		public DateTime Created { set; get; }
		public DateTime Updated { set; get; }
		[Timestamp] public byte[] RowVersion { get; set; }


		public Receipt()
		{

		}


		public Receipt(Int64 transactionId, string payerID, string billReferenceNo, string transID, string transCode, string receiptNumber, string createdBy)
		{
			this.TransactionId = transactionId;
			this.PayerID = payerID;
			this.BillReferenceNo = billReferenceNo;
			this.TransID = transID;
			this.TransCode = transCode;
			this.ReceiptNumber = receiptNumber;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.Created = this.Updated = DateTime.Now;


		}

	}
}
