using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Domain.Repositories.Sweeps;

namespace Acds.RevPayClient.DataAccess.Repositories
{

	internal class AccountRepository : Repository<Account, int>, IAccountRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(AccountRepository));

		public AccountRepository ( RevPayClientDbContext context )
			: base(context, context.Accounts)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created AccountRepository");
		}


	}
}
