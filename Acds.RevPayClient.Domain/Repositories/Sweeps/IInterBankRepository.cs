using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;

namespace Acds.RevPayClient.Domain.Repositories.Sweeps
{
	public interface IInterBankRepository : IRepository<InterBank, Int64>
	{
		//roject FindByName(string name);
	}
}
