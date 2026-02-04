using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class UserActivationRepository : Repository<UserActivation, Int64>, IUserActivationRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(UserActivationRepository));

		public UserActivationRepository(AccessMgmtDbContext context)
			: base(context, context.UserActivations)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created UserActivationRepository");
		}


	}
}