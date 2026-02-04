using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;



namespace Acds.Core.AccessManagement.Data
{
	internal class MenuPermissionRepository : Repository<MenuPermission, Int64>, IMenuPermissionRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(MenuPermissionRepository));

		public MenuPermissionRepository(AccessMgmtDbContext context)
			: base(context, context.MenuPermissions)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created MenuPermissionRepository");
		}


	}
}