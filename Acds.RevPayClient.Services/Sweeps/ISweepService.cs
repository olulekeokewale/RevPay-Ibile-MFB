using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Qore.Responses;
using Acds.RevPayClient.RevPayApis.Payments;

namespace Acds.RevPayClient.Services.Sweeps
{
	public interface ISweepService
	{
		Task<IList<Account>> GetInternalAccounts ();
		Task<NameEnquiryResponse> ValidateExternalAccount ( string bankCode, string accountNo );
		Task<decimal> GetAccountBalance ( string accountNo );
		Task<BalanceEnqResponse> GetAccountInfo ( string accountNo );
		Task<SweepStatus> SweepIntraBank ( DateTime sweepDate, string tellerId, string userId );
		Task<SweepStatus> SweepIntraBank ( string sourceAccountNo, string destinationAccountNo, decimal amount, string tellerId, string userId );
		Task<SweepStatus> SweepInterBank ( string sourceAccountNo, string destinationAccountNo, string destinationBankCode, decimal amount, string tellerId, string userId );
		string GenerateSweepNarration ( string sourceAccount, string sourceBank, string destinationAccount, string destinationBank, string revenueCode, string payerId, string billReferenceNo, string payerName );
		Task<Int64> CreateSweepEntry ( DateTime sweepDate, int sweepTypeId, string sourceAccount, string sourceBank, string destinationAccount, string destinationBank, decimal closingBalance, string tellerId, string userId );
		Task<NotificationResponse> PushSweepNotification ( string payerID, string billReferenceNo, decimal amount, string rrn, string creditAccount, DateTime dateAuth, string channel,
				string branchFullNames, string notes, string tellerID );


		Task<IList<SweepModel>> GetSweeps ( DateTime? sweepDate, int? sweepTypeId = null, string sourceAccount = null, string sourceBank = null, string destinationAccount = null, string destinationBank = null );
	}
}
