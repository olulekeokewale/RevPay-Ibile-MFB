
using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Branches;
using Acds.RevPayClient.Domain.Repositories.Branches;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class BranchRepository : Repository<Branch, Int64>, IBranchRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(BranchRepository));

		public BranchRepository(RevPayClientDbContext context)
			: base(context, context.Branches)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created BranchRepository");
		}


	}
}