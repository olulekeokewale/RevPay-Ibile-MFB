using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public interface IPermissionService
	{

		/// <summary>
		/// Gets all permissions
		/// </summary>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the permissions
		/// </returns>
		Task<IList<Permission>> GetAllPermissionsAsync();

		/// <summary>
		/// Inserts a permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task InsertPermissionAsync(Permission permission);

		/// <summary>
		/// Gets a permission record by identifier
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains a permission record
		/// </returns>
		Task<Permission> GetPermissionByIdAsync(Int64 permissionId);

		/// <summary>
		/// Updates the permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task UpdatePermissionAsync(Permission permission);

		/// <summary>
		/// Deletes the permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task DeletePermissionAsync(Permission permission);


		///// <summary>
		///// Authorize permission
		///// </summary>
		///// <param name="permission">Permission record</param>
		///// <returns>
		///// A task that represents the asynchronous operation
		///// The task result contains the rue - authorized; otherwise, false
		///// </returns>
		//Task<bool> AuthorizeAsync(Permission permission);

		/// <summary>
		/// Authorize permission
		/// </summary>
		/// <param name="permission">Permission record</param>
		/// <param name="user">User</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the rue - authorized; otherwise, false
		/// </returns>
		Task<bool> AuthorizeAsync(Permission permission, User user);


		/// <summary>
		/// Authorize permission
		/// </summary>
		/// <param name="action">Action record</param>
		/// <param name="controller">Controller record</param>
		/// <param name="roleId">User Role</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the rue - authorized; otherwise, false
		/// </returns>
		Task<bool> AuthorizeAsync(string action, string controller, string roleId);

		/// <summary>
		/// Delete a permission record-customer role mapping
		/// </summary>
		/// <param name="permissionId">Permission identifier</param>
		/// <param name="userRoleId">User role identifier</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		//  Task DeletePermissionUserRoleMappingAsync(Int16 permissionId, string userRoleId);

		/// <summary>
		/// Authorize permission
		/// </summary>
		/// <param name="permissionSystemName">Permission record system name</param>
		/// <param name="userRoleId">User role identifier</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the true - authorized; otherwise, false
		/// </returns>
		Task<bool> AuthorizeAsync(string permissionSystemName, string userRoleId);

	}
}
