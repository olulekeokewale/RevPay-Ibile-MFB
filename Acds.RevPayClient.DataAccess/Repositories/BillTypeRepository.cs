using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.EbsRcm;
using Acds.RevPayClient.Domain.Repositories.EbsRcm;
namespace Acds.RevPayClient.DataAccess.Repositories
{

	internal class BillTypeRepository : Repository<BillType, Int64>, IBillTypeRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(BillTypeRepository));

		public BillTypeRepository ( RevPayClientDbContext context )
			: base(context, context.BillTypes)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created BillTypeRepository");
		}


	}
}
