using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class UserPasswordRepository : Repository<UserPassword, Int64>, IUserPasswordRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(UserPasswordRepository));

		public UserPasswordRepository(AccessMgmtDbContext context)
			: base(context, context.UserPasswords)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created UserPasswordRepository");
		}


	}
}