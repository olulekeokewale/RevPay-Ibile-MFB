using Acds.Core.Data;

namespace Acds.RevPayClient.Domain.Repositories.Bills
{
	using Acds.RevPayClient.Domain.BusinessObjects.Bills;

	public interface IBillRepository : IRepository<Bill, Int64>
	{
		//roject FindByName(string name);
	}
}
