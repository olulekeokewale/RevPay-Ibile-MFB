using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class RoleRepository : Repository<Role, string>, IRoleRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(RoleRepository));

		public RoleRepository(AccessMgmtDbContext context)
			: base(context, context.Roles)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created RoleRepository");
		}


	}
}