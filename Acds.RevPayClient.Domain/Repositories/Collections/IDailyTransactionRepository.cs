using Acds.Core.Data;

namespace Acds.RevPayClient.Domain.BusinessObjects.Collections
{
	public interface IDailyTransactionRepository : IRepository<DailyTransaction, Int64>
	{
		//roject FindByName(string name);
	}

}
