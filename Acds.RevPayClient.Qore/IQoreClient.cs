using Acds.RevPayClient.Qore.Requests;
using Acds.RevPayClient.Qore.Responses;

namespace Acds.RevPayClient.Qore
{
    public interface IQoreClient
    {
        //Debit API
        Task<DebitResponse> PostDebit ( DebitRequest request );
        //Credit API
        Task<CreditResponse> PostCredit ( CreditRequest request );
        //Webhook
        //Transaction status query
        Task<TransactionResponse> GetTransaction ( TransactionRequest request );
        //Reversal Api
        Task<ReversalResponse> PostReversal ( ReversalRequest request );
        //BankOne Balance enquiry API
        Task<BalanceEnqResponse> GetBalance ( BalanceEnqRequest request );
        //Account Statement API
        Task<StatmentEnqResponse> GetAccountStatement ( StatmentEnqRequest request );

        //Transaction Status Query
        //Task<TransactionResponse> GetTransactionStatus ( StatmentEnqRequest request );

        Task<TransactionResponse> PostTransaction ( TransactionRequest request );

        string GenerateRetrievalReferenceNo ( string code );
        string GenerateNarration ( string revenueCode, string payerId, string billReferenceNo, string payerName );
        Task<BanksResponse> GetAllBanks ();
        Task<NameEnquiryResponse> NameEnquiry ( NameEnquiryRequest request );

        Task<InterBankResponse> PostInterBankTransfer(InterBankRequest request);
	}
}
