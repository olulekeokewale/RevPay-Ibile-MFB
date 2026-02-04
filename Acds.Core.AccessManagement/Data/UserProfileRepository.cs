using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class UserProfileRepository : Repository<UserProfile, Int64>, IUserProfileRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(UserProfileRepository));

		public UserProfileRepository(AccessMgmtDbContext context)
			: base(context, context.UserProfiles)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created UserProfileRepository");
		}


	}
}