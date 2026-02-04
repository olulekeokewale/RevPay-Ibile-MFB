
using Acds.Core.AccessManagement.Data;


namespace Acds.Core.AccessManagement.Services
{
	/// <summary>
	/// Permission service
	/// </summary>
	public partial class PageService : IPageService
	{
		#region Fields

		protected readonly IUserService _userService;
		protected readonly IPageRepository _pageRepository;
		protected readonly IPermissionRepository _permissionRepository;
		protected readonly IUserRoleRepository _userRoleRepository;

		#endregion

		#region Ctor

		public PageService(IUserService userService,
			IPageRepository pageRepository, IPermissionRepository permissionRepository,
			IUserRoleRepository userRoleRepository)
		{
			_userService = userService;
			_pageRepository = pageRepository;
			_userRoleRepository = userRoleRepository;
			_permissionRepository = permissionRepository;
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
		protected virtual async Task<IList<Users.Page>> GetPagesByUserRoleIdAsync(string userRoleId)
		{

			var query = from pgr in _pageRepository.Table
						join pr in _permissionRepository.Table
						on pgr.Id equals pr.PageId
						where pr.RoleId == userRoleId
						orderby pgr.Id
						select pgr;

			return query.ToList();
		}

		/// <summary>
		/// Gets a pages by permission name
		/// </summary>
		/// <param name="systemName">Permission system name</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the permission
		/// </returns>
		protected virtual async Task<Users.Page> GetPagesByPermissionSystemNameAsync(string systemName)
		{
			if (string.IsNullOrWhiteSpace(systemName))
				return null;

			var query = from pr in _permissionRepository.Table
						join pgr in _pageRepository.Table
						on pr.PageId equals pgr.Id
						where pr.SystemName == systemName
						orderby pr.Id
						select pgr;

			var pages = query.FirstOrDefault();
			return pages;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets all Pages
		/// </summary>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the permissions
		/// </returns>
		public virtual async Task<IList<Users.Page>> GetAllPagesAsync()
		{
			var pages = _pageRepository.Table.OrderBy(p => p.ControllerName).ToList();

			return pages;
		}

		/// <summary>
		/// Inserts a page
		/// </summary>
		/// <param name="permission">page</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task InsertPage(Users.Page page)
		{
			_pageRepository.Insert(page);
		}

		/// <summary>
		/// Gets a Page record by identifier
		/// </summary>
		/// <param name="page">Page</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains a permission record
		/// </returns>
		public virtual async Task<Users.Page> GetPageById(Int64 pageId)
		{
			return _pageRepository.GetById(pageId);
		}

		/// <summary>
		/// Updates the pages
		/// </summary>
		/// <param name="page">c</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task UpdatePage(Users.Page page)
		{
			_pageRepository.Update(page);
		}

		/// <summary>
		/// Delete a permission
		/// </summary>
		/// <param name="permission">Permission</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task DeletePage(Users.Page page)
		{
			_pageRepository.Delete(page);
		}




		#endregion
	}
}