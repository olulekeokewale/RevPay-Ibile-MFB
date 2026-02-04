using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public interface IUserRoleService
	{
		Task<IList<UserRole>> GetAllUserRoles();
		Task<IList<UserRole>> GetAllUserRoles(string userId);
		Task<IList<UserRole>> GetAllUserRoles(string userId, string roleId);
		Task<Role> GetUserActiveRole(string userId);

		void InsertUserRoleMapping(UserRole roleMapping);
		void RemoveUserRoleMapping(UserRole roleMapping);
	}
}
