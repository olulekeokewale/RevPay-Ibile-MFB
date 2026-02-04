using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Domain.Repositories.Sweeps;
using log4net;

namespace Acds.RevPayClient.Services.Accounts
{
	public class AccountService : IAccountService
	{
		private readonly IAccountRepository _accountRepository;
		private static readonly ILog Log = LogManager.GetLogger(typeof(AccountService));

		public AccountService ( IAccountRepository accountRepository )
		{
			_accountRepository = accountRepository;
		}

		public async Task<bool> AccountNameExist ( string accountName )
		{
			var exist = await _accountRepository.TableNoTracking.Where(x => x.AccountName.ToUpper() == accountName.ToUpper()).FirstOrDefaultAsync() != null;
			return exist;
		}

		public async Task<bool> AccountNoExist ( string accountNo )
		{
			var exist = await _accountRepository.TableNoTracking.Where(x => x.AccountNo.ToUpper() == accountNo.ToUpper()).FirstOrDefaultAsync() != null;
			return exist;
		}

		public async Task CreateAccount ( string accountName, string accountNo, string description, string createdBy )
		{
			try
			{
				if (string.IsNullOrEmpty(accountName))
					throw new ArgumentNullException(nameof(accountName));

				if (string.IsNullOrEmpty(accountNo))
					throw new ArgumentNullException(nameof(accountNo));

				if (await this.AccountNoExist(accountNo))
				{
					throw new ArgumentNullException("Account No already exist!", new Exception("Account Number cannot be duplicated"));
				}

				if (await this.AccountNameExist(accountName))
				{
					throw new ArgumentNullException("Account Name already exist!", new Exception("Account Number Name be duplicated"));
				}

				await _accountRepository.InsertAsync(new Account(accountName, accountNo, description, createdBy));
			}
			catch (Exception ex)
			{
				if (Log.IsErrorEnabled) Log.Error("Error in AccountService.CreateAccount", ex);
				throw new Exception(ex.ToString());
			}

		}

		public async Task DeleteAccount ( int id, string lastModifiedBy )
		{
			try
			{
				if (id == null || id < 1)
					throw new ArgumentNullException(nameof(id));

				var account = await _accountRepository.Table.Where(a => a.Id == id).FirstOrDefaultAsync();
				account.Status = -1;
				account.LastModifiedBy = lastModifiedBy;
				account.Updated = DateTime.Now;
				_accountRepository.Update(account);
			}
			catch (Exception ex)
			{
				if (Log.IsErrorEnabled) Log.Error("Error in AccountService.DeleteAccount", ex);
				throw new Exception(ex.ToString());
			}

		}

		public async Task<Account> GetAccountById ( long id )
		{

			if (id == null || id < 1)
				throw new ArgumentNullException(nameof(id));

			var account = await _accountRepository.Table.Where(a => a.Id == id).FirstOrDefaultAsync();

			return account;
		}

		public async Task<IList<Account>> GetListOfAccounts ()
		{
			return await _accountRepository.TableNoTracking.ToListAsync();
		}

		public async Task UpdateAccount ( int id, string accountName, string accountNo, string description, string lastModifiedBy )
		{
			try
			{
				if (id == null || id < 1)
					throw new ArgumentNullException(nameof(id));

				Account? account = _accountRepository.Table.Where(a => a.Id == id).FirstOrDefault();

				if (account == null)
					throw new ArgumentNullException(nameof(account));

				account.AccountName = accountName;
				account.AccountNo = accountNo;
				account.Description = description;
				account.LastModifiedBy = lastModifiedBy;
				account.Updated = DateTime.Now;

				_accountRepository.Update(account);
			}
			catch (Exception ex)
			{
				if (Log.IsErrorEnabled) Log.Error("Error in AccountService.UpdateAccount", ex);
				throw new Exception(ex.ToString());
			}

		}
	}

}
