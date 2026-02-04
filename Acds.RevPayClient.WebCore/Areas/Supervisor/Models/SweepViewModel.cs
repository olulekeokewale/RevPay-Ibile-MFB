namespace Acds.RevPayClient.Web.Areas.Supervisor.Models
{
	public class SweepViewModel
	{
		public Int64 Id { get; set; }
		public string SNo { get; set; }
		public string SweepDate { get; set; }
		public string SweepType { get; set; }
		public string SourceAccount { get; set; }
		public string SourceAccountName { get; set; }
		public string SourceBank { get; set; }
		public string AccountClosingBalance { get; set; }
		public string DebitAmount { get; set; }
		public string DebitRRN { get; set; }
		public string DebitBillReferenceNo { get; set; }
		public string DebitNarration { get; set; }
		public string DebitStatus { get; set; }
		public string CreditAmount { get; set; }
		public string CreditRRN { get; set; }
		public string CreditBillReferenceNo { get; set; }
		public string CreditNarration { get; set; }
		public string CreditStatus { get; set; }
		public string DestinationAccount { get; set; }
		public string DestinationAccountName { get; set; }
		public string DestinationBank { get; set; }
		public string TellerID { get; set; }
		public string Status { get; set; }
		public string Created { get; set; }
		public string Updated { get; set; }
		public string CreatedBy { get; set; }
		public string RowVersion { get; set; }

	}
}
