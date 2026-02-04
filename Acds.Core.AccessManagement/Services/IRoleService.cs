using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public interface IRoleService
	{
		#region User roles
		void DeleteRole(Role role);
		Task<Role> GetRoleById(string roleId);
		Task<IList<Role>> GetRoleByName(string roleName);
		Task<bool> IsExistRoleByName(string roleName);
		Task<bool> IsExistRoleById(string roleName);
		/// <returns>User roles</returns>
		Task<IList<Role>> GetAllRoles(bool showHidden = false);
		void InsertRole(Role role);
		void UpdateRole(Role role);



		#endregion

	}
}
