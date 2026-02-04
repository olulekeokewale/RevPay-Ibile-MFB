using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;

namespace Acds.RevPayClient.Services.Accounts
{
    public interface IAccountService
    {
        Task<IList<Account>> GetListOfAccounts ();
        Task CreateAccount ( string accountName, string accountNo, string description, string createdBy );
        Task UpdateAccount ( int id, string accountName, string accountNo, string description, string lastModifiedBy );
        Task DeleteAccount ( int id, string lastModifiedBy );
        Task<bool> AccountNameExist ( string accountName );
        Task<bool> AccountNoExist ( string accountNo );
        Task<Account> GetAccountById ( Int64 id );

    }
}
