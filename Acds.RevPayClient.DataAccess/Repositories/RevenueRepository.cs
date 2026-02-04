using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.EbsRcm;
using Acds.RevPayClient.Domain.Repositories.EbsRcm;
namespace Acds.RevPayClient.DataAccess.Repositories
{

	internal class RevenueRepository : Repository<Revenue, Int64>, IRevenueRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(RevenueRepository));

		public RevenueRepository ( RevPayClientDbContext context )
			: base(context, context.Revenues)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created RevenueRepository");
		}


	}
}
