
using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Domain.Repositories.Sweeps;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class InterBankRepository : Repository<InterBank, Int64>, IInterBankRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(InterBankRepository));

		public InterBankRepository( RevPayClientDbContext context )
			: base(context, context.InterBanks)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created InterBankRepository");
		}


	}
}