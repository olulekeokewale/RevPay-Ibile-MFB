using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class PermissionRepository : Repository<Permission, Int64>, IPermissionRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(PermissionRepository));

		public PermissionRepository(AccessMgmtDbContext context)
			: base(context, context.Permissions)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created PermissionRepository");
		}


	}
}