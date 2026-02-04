using Acds.Core.Data;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;

namespace Acds.RevPayClient.Domain.Repositories.Sweeps
{
	public interface ISweepRepository : IRepository<Sweep, long>
	{
		//roject FindByName(string name);
	}
}
