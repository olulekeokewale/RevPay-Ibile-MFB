
using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Collections;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class TransactionRepository : Repository<Transaction, Int64>, ITransactionRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(TransactionRepository));

		public TransactionRepository(RevPayClientDbContext context)
			: base(context, context.Transactions)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created TransactionRepository");
		}


	}
}