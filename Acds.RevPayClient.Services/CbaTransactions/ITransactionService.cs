using Acds.RevPayClient.Domain.BusinessObjects.Collections;

namespace Acds.RevPayClient.Services.CbaTransactions
{
	public interface ITransactionService
	{
		CreateTransactionResponse CreateTransaction ( CreateTransactionRequest request );
		RejectTransactionResponse RejectTransaction ( AuthorizeTransactionRequest request );
		AuthorizeTransactionResponse AuthorizedTransaction ( AuthorizeTransactionRequest request );
		UpdateTransactionResponse UpdateTransaction ( TransactionRequest request );
		string GenerateRetrievalReferenceNo ( string code );
		string GenerateNarration ( string revenueCode, string payerId, string billReferenceNo, string payerName );
        string GenerateNarration(string revenueCode, string payerId, string billReferenceNo, string payerName, string tellerID);
        IList<BillTransaction> GetTransactions ();
		BillTransaction? GetTransaction ( Int64 trxnId );
		DailyTransaction? GetDailyTransaction ( Int64 trxnId );
		DailyTransaction? GetDailyTransaction ( string billRef );
        DailyTransaction? GetTransaction(string transRef);
        Task<DailyTransaction?> GetUnAuthTransactionByBillRef ( string billReferenceNo );
		Task SaveReceipt ( long transactionId, string payerID, string billReferenceNo, string retrievalReferenceNo, string transID, string transCode, string receiptNumber, string createdBy );
		Task UpdatePushNoticationStatus ( long transactionId, string? userId );
		TransactionReceipt GetReceipt ( long transactionId );
		TransactionReceipt GetReceiptByReceiptId ( long receiptId );
		Task<TransactionResponse> AuthorizeTransactionAsync ( TransactionRequest request, string userId, string tellerId );
        Task<TransactionResponse?> GetTransactionEnquiry ( string tranRef, string transactionType, string accountNo );
		Task<TransactionResponse?> RetryAuthorization ( Int64 transactionId, string transType, string userId, string tellerId );

    }
}
