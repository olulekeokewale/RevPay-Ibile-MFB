

namespace Acds.RevPayClient.Domain.BusinessObjects.Bills
{
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public class Bill : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public long Id { get; set; }
        public string PayerType { get; set; }
        public string PayerID { get; set; }
		public string PayerName { get; set; }
		public string BillReferenceNo { get; set; }
		public string AssessmentRefNo { get; set; }
		public string Currency { get; set; }
		public string BillType { get; set; }
		public string AgencyCode { get; set; }
		public string RevenueCode { get; set; }
		public string AppliedDate { get; set; }
		public string BillStatus { get; set; }
		public decimal BillAmount { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }


		public Bill() { }

		public Bill(string payerType,string payerId, string payerName, string billReferenceNo, string assessmentRefNo, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy)
		{
			this.PayerType = payerType;
			this.PayerID = payerId;
			this.PayerName = payerName;
			this.BillReferenceNo = billReferenceNo;
			this.AssessmentRefNo = assessmentRefNo;
			this.AgencyCode = agencyCode;
			this.RevenueCode = revenueCode;
			this.Currency = currency;
			this.BillType = billType;
			this.AppliedDate = appliedDate == null ? "" : appliedDate;
			this.Created = this.Updated = DateTime.Now;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.BillAmount = amount;
			this.BillStatus = "Not Generated";


		}

	}
}