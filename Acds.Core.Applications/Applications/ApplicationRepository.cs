

namespace Acds.Core.Applications.Applications
{
	using Acds.Core.Data;

	internal class ApplicationRepository : Repository<Application, int>, IApplicationRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ApplicationRepository));

		public ApplicationRepository(ApplicationsDbContext context)
			: base(context, context.Applications)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created ApplicationRepository");
		}

	}
}
