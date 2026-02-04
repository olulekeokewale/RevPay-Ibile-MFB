
using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Branches;
using Acds.RevPayClient.Domain.Repositories.Branches;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class BranchUserRepository : Repository<BranchUser, Int64>, IBranchUserRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(BranchUserRepository));

		public BranchUserRepository(RevPayClientDbContext context)
			: base(context, context.BranchUsers)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created BranchUserRepository");
		}


	}
}