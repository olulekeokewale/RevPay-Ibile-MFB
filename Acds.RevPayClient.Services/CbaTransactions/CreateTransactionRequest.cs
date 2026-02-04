namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class CreateTransactionRequest
	{
		public CreateTransactionRequest () { }
		public CreateTransactionRequest ( Int64 billId, string branchCode, string payerID, string billRefNo, string billType, string currencyCode, string requestBy, decimal amount, string bankNote, string ttoken )
		{
			this.BranchCode = branchCode;
			this.PayerID = payerID;
			this.BillReferenceNo = billRefNo;
			this.BillType = billType;
			this.CurrencyCode = currencyCode;
			this.RequestBy = requestBy;
			this.Amount = amount;
			this.BankNote = bankNote;
			this.BillId = billId;
			this.TransactionToken = ttoken;


		}

        public CreateTransactionRequest ( Int64 tranId, Int64 billId, string branchCode, string payerID, string billRefNo, string billType, string currencyCode, string requestBy, decimal amount, string bankNote, string ttoken )
        {
			this.TransactionId = tranId;
            this.BranchCode = branchCode;
            this.PayerID = payerID;
            this.BillReferenceNo = billRefNo;
            this.BillType = billType;
            this.CurrencyCode = currencyCode;
            this.RequestBy = requestBy;
            this.Amount = amount;
            this.BankNote = bankNote;
            this.BillId = billId;
            this.TransactionToken = ttoken;


        }
        public Int64 BillId { get; set; }
        public Int64 TransactionId { get; set; }
        public string BranchCode { get; set; } = string.Empty;
		public string TransactionToken { get; set; } = string.Empty;
		public string PayerID { get; set; } = string.Empty;
		public string BillReferenceNo { get; set; } = string.Empty;
		public string BillType { get; set; } = string.Empty;
		public string RetrievalReferenceNo { get; set; } = string.Empty;
		public decimal Amount { get; set; } = 0;
		public string CurrencyCode { get; set; } = string.Empty;
		public string Narration { get; set; } = string.Empty;
		public string BankNote { get; set; } = string.Empty;
		public string RequestBy { get; set; } = string.Empty;
	}
}
