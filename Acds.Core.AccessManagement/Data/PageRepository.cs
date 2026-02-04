using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;



namespace Acds.Core.AccessManagement.Data
{
	internal class PageRepository : Repository<Page, Int64>, IPageRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(PageRepository));

		public PageRepository(AccessMgmtDbContext context)
			: base(context, context.Pages)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created PageRepository");
		}


	}
}