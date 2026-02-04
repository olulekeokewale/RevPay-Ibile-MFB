
using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Users;
using Acds.Core.Applications;


namespace Acds.Core.AccessManagement.Services
{
	/// <summary>
	/// Permission service
	/// </summary>
	public partial class MenuPermissionService : IMenuPermissionService
	{
		#region Fields

		protected readonly IUserService _userService;
		protected readonly IPermissionRepository _permissionRepository;
		protected readonly IMenuPermissionRepository _menuPermissionRepository;
		protected readonly IMenuRepository _menuRepository;
		protected readonly IPageRepository _pageRepository;
		protected readonly IUserRoleRepository _userRoleRepository;

		#endregion

		#region Ctor

		public MenuPermissionService(IUserService userService,
			IPermissionRepository permissionRepository, IMenuRepository menuRepository,

			IMenuPermissionRepository menuPermissionRepository,
			IPageRepository pageRepository,
			IUserRoleRepository userRoleRepository)
		{
			_userService = userService;
			_permissionRepository = permissionRepository;
			_menuPermissionRepository = menuPermissionRepository;
			_userRoleRepository = userRoleRepository;
			_pageRepository = pageRepository;
			_menuRepository = menuRepository;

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
		protected virtual async Task<IList<PermittedMenu>> GetPermissionsByUserRoleIdAsync(string userRoleId)
		{

			var query = from mp in _menuPermissionRepository.Table
						join m in _menuRepository.Table on mp.MenuId equals m.Id

						where mp.RoleId == userRoleId && mp.Status == 1
						orderby m.Order
						select new PermittedMenu
						{
							Name = m.Name,
							Description = m.Description,
							Action = m.Action,
							Controller = m.Controller,
							Icon = m.Icon,
							ParentId = m.ParentMenuId

						};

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
		protected virtual async Task<PermittedMenu> GetPermissionBySystemNameAsync(string systemName)
		{
			if (string.IsNullOrWhiteSpace(systemName))
				return null;

			var query = from mp in _menuPermissionRepository.Table
						join m in _menuRepository.Table on mp.MenuId equals m.Id

						where m.SystemName == systemName && mp.Status == 1
						orderby m.Order
						select new PermittedMenu
						{
							Name = m.Name,
							Description = m.Description,
							Action = m.Action,
							Controller = m.Controller,
							Icon = m.Icon,
							ParentId = m.ParentMenuId

						};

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
		public virtual async Task<IList<MenuPermission>> GetAllPermissionsAsync()
		{
			var permissions = _menuPermissionRepository.Table.OrderBy(p => p.RoleId).ToList();

			return permissions;
		}

		/// <summary>
		/// Inserts a permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task InsertPermissionAsync(MenuPermission permission)
		{
			_menuPermissionRepository.Insert(permission);
		}

		/// <summary>
		/// Gets a permission record by identifier
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains a permission record
		/// </returns>
		public virtual async Task<MenuPermission> GetPermissionByIdAsync(Int64 permissionId)
		{
			return _menuPermissionRepository.GetById(permissionId);
		}

		/// <summary>
		/// Updates the permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task UpdatePermissionAsync(MenuPermission permission)
		{
			_menuPermissionRepository.Update(permission);
		}



		public async Task<IList<PermittedMenu>> GetPermissionsByUserRoleAsync(string roleId)
		{
			return await this.GetPermissionsByUserRoleIdAsync(roleId);
		}

		public Task DeletePermissionAsync(MenuPermission permission)
		{
			throw new NotImplementedException();
		}

		#endregion
	}
}