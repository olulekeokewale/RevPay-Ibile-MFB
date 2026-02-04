using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class UserRoleRepository : Repository<UserRole, Int64>, IUserRoleRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(UserRoleRepository));

		public UserRoleRepository(AccessMgmtDbContext context)
			: base(context, context.UserRoles)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created UserRoleRepository");
		}


	}
}