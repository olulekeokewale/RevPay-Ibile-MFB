using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public interface IMenuPermissionService
	{

		/// <summary>
		/// Gets all permissions
		/// </summary>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the permissions
		/// </returns>
		Task<IList<MenuPermission>> GetAllPermissionsAsync();
		/// <summary>
		/// Gets all permissions by Role
		/// </summary>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the PermittedMenu
		/// </returns>
		Task<IList<PermittedMenu>> GetPermissionsByUserRoleAsync(string roleId);
		/// <summary>
		/// Inserts a permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task InsertPermissionAsync(MenuPermission permission);

		/// <summary>
		/// Gets a permission record by identifier
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains a permission record
		/// </returns>
		Task<MenuPermission> GetPermissionByIdAsync(Int64 permissionId);

		/// <summary>
		/// Updates the permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task UpdatePermissionAsync(MenuPermission permission);

		/// <summary>
		/// Deletes the permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task DeletePermissionAsync(MenuPermission permission);




	}
}
