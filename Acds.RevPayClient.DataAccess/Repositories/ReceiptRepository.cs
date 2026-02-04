
using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Collections;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class ReceiptRepository : Repository<Receipt, Int64>, IReceiptRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ReceiptRepository));

		public ReceiptRepository(RevPayClientDbContext context)
			: base(context, context.Receipts)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created ReceiptRepository");
		}


	}
}