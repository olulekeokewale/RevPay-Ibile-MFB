using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public class RoleService : IRoleService
	{
		private readonly IRoleRepository _roleRepository;
		private readonly UserSettings _userSettings;
		public RoleService(IRoleRepository roleRepository, UserSettings userSettings)
		{
			_roleRepository = roleRepository;
			_userSettings = userSettings;
		}


		#region User roles

		/// <summary>
		/// Delete a   role
		/// </summary>
		/// <param name="UserRole">  role</param>
		public virtual void DeleteRole(Role role)
		{
			if (role == null)
				throw new ArgumentNullException(nameof(role));

			if (role.IsSystemRole)
				throw new AcdsException("System role could not be deleted");

			_roleRepository.Delete(role);

			// _cacheManager.RemoveByPattern(UserServiceDefaults.UserRolesPatternCacheKey);

			//event notification
			// _eventPublisher.EntityDeleted(UserRole);
		}

		/// <summary>
		/// Gets a User role
		/// </summary>
		/// <param name="UserRoleId">User role identifier</param>
		/// <returns>User role</returns>
		public async virtual Task<Role> GetRoleById(string roleId)
		{
			if (roleId == null)
				return null;

			return _roleRepository.Find(r => r.Id == roleId);
		}

		///// <summary>
		///// Gets a User role
		///// </summary>
		///// <param name="systemName">User role system name</param>
		///// <returns>User role</returns>
		//public virtual Role GetUserRoleBySystemName(string systemName)
		//{
		//    if (string.IsNullOrWhiteSpace(systemName))
		//        return null;

		//    var key = string.Format(UserServiceDefaults.UserRolesBySystemNameCacheKey, systemName);
		//    return _cacheManager.Get(key, () =>
		//    {
		//        var query = from cr in _userRoleRepository.GetAll() 
		//                    orderby cr.Id
		//                    where cr.SystemName == systemName
		//                    select cr;
		//        var UserRole = query.FirstOrDefault();
		//        return UserRole;
		//    });
		//}

		/// <summary>
		/// Gets all User roles
		/// </summary>
		/// <param name="showHidden">A value indicating whether to show hidden records</param>
		/// <returns>User roles</returns>
		public async virtual Task<IList<Role>> GetAllRoles(bool showHidden = false)
		{
			if (showHidden)
			{
				return await _roleRepository.TableNoTracking.OrderBy(r => r.RoleName).ToListAsync();
			}
			else
			{
				return await _roleRepository.FindAll(r => r.Active == true).OrderBy(r => r.RoleName).ToListAsync();
			}


		}

		/// <summary>
		/// Inserts a user role
		/// </summary>
		/// <param name="userRoles">User role</param>
		public virtual void InsertRole(Role role)
		{
			if (role == null)
				throw new ArgumentNullException(nameof(role));

			_roleRepository.Add(role);


		}

		/// <summary>
		/// Updates the User role
		/// </summary>
		/// <param name="role">User role</param>
		public virtual void UpdateRole(Role role)
		{
			if (role == null)
				throw new ArgumentNullException(nameof(role));

			_roleRepository.Update(role, role.Id);


		}


		public async virtual Task<IList<Role>> GetRoleByName(string roleName)
		{
			return await _roleRepository.FindAll(r => r.RoleName.ToUpper().Equals(roleName.ToUpper())).OrderBy(r => r.RoleName).ToListAsync();

		}

		public async virtual Task<bool> IsExistRoleByName(string roleName)
		{
			bool exist = false;

			var roles = await GetRoleByName(roleName);

			if (roles.Count > 1) exist = true;

			return exist;
		}

		public async Task<bool> IsExistRoleById(string roleId)
		{
			bool exist = false;

			var role = GetRoleById(roleId);

			if (role != null) exist = true;

			return exist;

		}

		#endregion
	}
}
