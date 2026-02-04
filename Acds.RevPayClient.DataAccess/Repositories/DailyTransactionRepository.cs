
using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Collections;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class DailyTransactionRepository : Repository<DailyTransaction, Int64>, IDailyTransactionRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(DailyTransactionRepository));

		public DailyTransactionRepository(RevPayClientDbContext context)
			: base(context, context.DailyTransactions)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created DailyTransactionRepository");
		}


	}
}