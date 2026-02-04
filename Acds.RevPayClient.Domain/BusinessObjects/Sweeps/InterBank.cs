using Acds.Core.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acds.RevPayClient.Domain.BusinessObjects.Sweeps
{
	public class InterBank : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
					 

		public string Payer { get; set; }
		public string PayerAccountNumber { get; set; }
		public string ReceiverAccountNumber { get; set; }
		public string ReceiverAccountType { get; set; }
		public string ReceiverBankCode { get; set; }
		public string ReceiverPhoneNumber { get; set; } 
		public decimal Amount { get; set; }
		public string Narration { get; set; }
		public string TransactionReference { get; set; }
		public string TransactionType { get; set; }
		public string TransactionStatus { get; set; }
		public string StatusDescription { get; set; }
		public string ReferenceID { get; set; }
		public string UniqueIdentifier { get; set; }
		public bool IsSuccessFul { get; set; }
		public string ResponseMessage { get; set; }
		public string ResponseCode { get; set; }
		public string Reference { get; set; }
		public string SessionID { get; set; }
		public string RequestStatus { get; set; }
		public string ResponseDescription { get; set; }
		public string ResponseStatus { get; set; }

		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }
	}
}
