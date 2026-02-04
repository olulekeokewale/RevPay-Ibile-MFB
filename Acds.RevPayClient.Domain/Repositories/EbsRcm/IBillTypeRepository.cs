using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.EbsRcm;

namespace Acds.RevPayClient.Domain.Repositories.EbsRcm
{


	public interface IBillTypeRepository : IRepository<BillType, Int64>
	{
		//roject FindByName(string name);
	}

}
