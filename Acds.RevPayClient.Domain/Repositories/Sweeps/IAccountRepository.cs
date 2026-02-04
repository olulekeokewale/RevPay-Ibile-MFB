using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;

namespace Acds.RevPayClient.Domain.Repositories.Sweeps
{
	public interface IAccountRepository : IRepository<Account, int>
	{
		//roject FindByName(string name);
	}
}
