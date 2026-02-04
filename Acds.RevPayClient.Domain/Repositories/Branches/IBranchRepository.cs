using Acds.Core.Data;

namespace Acds.RevPayClient.Domain.Repositories.Branches
{

	using Acds.RevPayClient.Domain.BusinessObjects.Branches;

	public interface IBranchRepository : IRepository<Branch, Int64>
	{
		//roject FindByName(string name);
	}
}
