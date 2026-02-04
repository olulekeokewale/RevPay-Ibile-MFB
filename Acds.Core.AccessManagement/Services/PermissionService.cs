
using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Users;


namespace Acds.Core.AccessManagement.Services
{
	/// <summary>
	/// Permission service
	/// </summary>
	public partial class PermissionService : IPermissionService
	{
		#region Fields

		protected readonly IUserService _userService;
		protected readonly IPermissionRepository _permissionRepository;
		protected readonly IPageRepository _pageRepository;
		protected readonly IUserRoleRepository _userRoleRepository;

		#endregion

		#region Ctor

		public PermissionService(IUserService userService,
			IPermissionRepository permissionRepository,
			IPageRepository pageRepository,
			IUserRoleRepository userRoleRepository)
		{
			_userService = userService;
			_permissionRepository = permissionRepository;
			_userRoleRepository = userRoleRepository;
			_pageRepository = pageRepository;
		}

		#endregion

		#region Utilities

		/// <summary>
		/// Get permission records by user role identifier
		/// </summary>
		/// <param name="userRoleId">User role identifier</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the permissions
		/// </returns>
		protected virtual async Task<IList<Permission>> GetPermissionsByUserRoleIdAsync(string userRoleId)
		{

			var query = from pr in _permissionRepository.Table

						where pr.RoleId == userRoleId && pr.Status == 1
						orderby pr.Id
						select pr;

			return query.ToList();
		}

		/// <summary>
		/// Gets a permission
		/// </summary>
		/// <param name="systemName">Permission system name</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the permission
		/// </returns>
		protected virtual async Task<Permission> GetPermissionBySystemNameAsync(string systemName)
		{
			if (string.IsNullOrWhiteSpace(systemName))
				return null;

			var query = from pr in _permissionRepository.Table
						where pr.SystemName == systemName
						orderby pr.Id
						select pr;

			var permission = query.FirstOrDefault();
			return permission;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets all permissions
		/// </summary>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the permissions
		/// </returns>
		public virtual async Task<IList<Permission>> GetAllPermissionsAsync()
		{
			var permissions = _permissionRepository.Table.OrderBy(p => p.RoleId).ToList();

			return permissions;
		}

		/// <summary>
		/// Inserts a permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task InsertPermissionAsync(Permission permission)
		{
			_permissionRepository.Insert(permission);
		}

		/// <summary>
		/// Gets a permission record by identifier
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains a permission record
		/// </returns>
		public virtual async Task<Permission> GetPermissionByIdAsync(Int64 permissionId)
		{
			return _permissionRepository.GetById(permissionId);
		}

		/// <summary>
		/// Updates the permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task UpdatePermissionAsync(Permission permission)
		{
			_permissionRepository.Update(permission);
		}

		/// <summary>
		/// Delete a permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task DeletePermissionAsync(Permission permission)
		{
			_permissionRepository.Delete(permission);
		}



		/// <summary>
		/// Authorize permission
		/// </summary>
		/// <param name="permission">Permission record</param>
		/// <param name="customer">User</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the true - authorized; otherwise, false
		/// </returns>
		public virtual async Task<bool> AuthorizeAsync(Permission permission, User user)
		{
			if (permission == null)
				return false;

			if (user == null)
				return false;

			return await AuthorizeAsync(permission.SystemName, user);
		}



		/// <summary>
		/// Authorize permission
		/// </summary>
		/// <param name="permissionSystemName">Permission record system name</param>
		/// <param name="user">User</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the true - authorized; otherwise, false
		/// </returns>
		public virtual async Task<bool> AuthorizeAsync(string permissionSystemName, User user)
		{
			if (string.IsNullOrEmpty(permissionSystemName))
				return false;

			var userRoles = await _userService.GetUserRoles(user);
			foreach (var role in userRoles)
				if (await AuthorizeAsync(permissionSystemName, role.Id))
					//yes, we have such permission
					return true;

			//no permission found
			return false;
		}

		/// <summary>
		/// Authorize permission
		/// </summary>
		/// <param name="permissionSystemName">Permission record system name</param>
		/// <param name="userRoleId">User role identifier</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the true - authorized; otherwise, false
		/// </returns>
		public virtual async Task<bool> AuthorizeAsync(string permissionSystemName, string userRoleId)
		{
			if (string.IsNullOrEmpty(permissionSystemName))
				return false;

			if (string.IsNullOrEmpty(userRoleId))
				return false;

			var permissions = await GetPermissionsByUserRoleIdAsync(userRoleId);
			foreach (var permission in permissions)
				if (permission.SystemName.Equals(permissionSystemName, StringComparison.InvariantCultureIgnoreCase))
					return true;

			return false;


		}

		/// <summary>
		/// Authorize permission
		/// </summary>
		/// <param name="permissionSystemName">Permission record system name</param>
		/// <param name="userRoleId">User role identifier</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the true - authorized; otherwise, false
		/// </returns>
		public virtual async Task<bool> AuthorizeAsync(string action, string controller, string roleId)
		{
			if (string.IsNullOrEmpty(action))
				return false;
			if (string.IsNullOrEmpty(controller))
				return false;
			if (string.IsNullOrEmpty(roleId))
				return false;

			var permissions = await GetPermissionsByUserRoleIdAsync(roleId);

			Page? page = _pageRepository.Table.Where(p => p.ActionName.Equals(action) && p.ControllerName.Equals(controller)).FirstOrDefault();
			if (page != null)
			{
				foreach (var permission in permissions)
					if (permission.PageId.Equals(page.Id))
						return true;
			}


			return false;


		}

		#endregion
	}
}