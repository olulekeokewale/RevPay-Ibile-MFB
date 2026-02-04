using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.EbsRcm;
using Acds.RevPayClient.Domain.Repositories.EbsRcm;
namespace Acds.RevPayClient.DataAccess.Repositories
{

	internal class AgencyRepository : Repository<Agency, Int64>, IAgencyRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(AgencyRepository));

		public AgencyRepository ( RevPayClientDbContext context )
			: base(context, context.Agencies)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created AgencyRepository");
		}


	}
}
