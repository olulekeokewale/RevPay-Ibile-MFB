using Acds.Core.Data;


namespace Acds.Core.Applications
{
	internal class MenuRepository : Repository<Menu, Int64>, IMenuRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(MenuRepository));

		public MenuRepository(ApplicationsDbContext context)
			: base(context, context.Menus)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created MenuRepository");
		}


	}
}