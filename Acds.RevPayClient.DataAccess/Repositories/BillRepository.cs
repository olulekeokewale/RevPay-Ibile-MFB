using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Bills;
using Acds.RevPayClient.Domain.Repositories.Bills;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class BillRepository : Repository<Bill, Int64>, IBillRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(BillRepository));

		public BillRepository(RevPayClientDbContext context)
			: base(context, context.Bills)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created BillRepository");
		}


	}
}