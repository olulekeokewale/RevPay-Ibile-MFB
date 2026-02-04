
using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Domain.Repositories.Sweeps;


namespace Acds.RevPayClient.DataAccess.Repositories
{
	internal class SweepRepository : Repository<Sweep, Int64>, ISweepRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(SweepRepository));

		public SweepRepository ( RevPayClientDbContext context )
			: base(context, context.Sweeps)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created SweepRepository");
		}


	}
}