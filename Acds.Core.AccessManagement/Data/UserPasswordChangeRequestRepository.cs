using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;


namespace Acds.Core.AccessManagement.Data
{
	internal class UserPasswordChangeRequestRepository : Repository<UserPasswordChangeRequest, Int64>, IUserPasswordChangeRequestRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(UserPasswordChangeRequestRepository));

		public UserPasswordChangeRequestRepository(AccessMgmtDbContext context)
			: base(context, context.UserPasswordChangeRequests)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created UserPasswordChangeRequestRepository");
		}


	}
}