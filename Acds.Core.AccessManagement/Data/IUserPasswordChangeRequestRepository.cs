using Acds.Core.AccessManagement.Users;
using Acds.Core.Data;

namespace Acds.Core.AccessManagement.Data
{
	public interface IUserPasswordChangeRequestRepository : IRepository<UserPasswordChangeRequest, Int64>
	{
	}
}
