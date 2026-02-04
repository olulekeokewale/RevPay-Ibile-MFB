
using Acds.Core.Data;

namespace Acds.RevPayClient.Domain.BusinessObjects.Collections
{



	public interface ITransactionRepository : IRepository<Transaction, Int64>
	{
		//roject FindByName(string name);
	}

}
