using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class UserRepository : Repository<User, string>, IUserRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(UserRepository));

		public UserRepository(AccessMgmtDbContext context)
			: base(context, context.Users)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created UserRepository");
		}


	}
}