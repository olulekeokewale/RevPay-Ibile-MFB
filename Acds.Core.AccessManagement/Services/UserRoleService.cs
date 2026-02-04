using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public class UserRoleService : IUserRoleService
	{
		private readonly IRoleRepository _roleRepository;
		private readonly IUserRoleRepository _userRoleRepository;
		private readonly IUserRepository _userRepository;
		private readonly UserSettings _userSettings;

		public UserRoleService(IRoleRepository roleRepository, IUserRoleRepository userRoleRepository, IUserRepository userRepository, UserSettings userSettings)
		{
			_roleRepository = roleRepository;
			_userRoleRepository = userRoleRepository;
			_userRepository = userRepository;
			_userSettings = userSettings;

		}
		public async Task<IList<UserRole>> GetAllUserRoles()
		{
			return await _userRoleRepository.TableNoTracking.ToListAsync();
		}

		public async Task<IList<UserRole>> GetAllUserRoles(string userId)
		{
			return await _userRoleRepository.TableNoTracking
				.Where(ur => ur.UserId == userId).ToListAsync();
		}

		public async Task<IList<UserRole>> GetAllUserRoles(string userId, string roleId)
		{
			return await _userRoleRepository
				.TableNoTracking.Where(ur => ur.UserId == userId && ur.RoleId == roleId).ToListAsync();
		}

		public async Task<Role> GetUserActiveRole(string userId)
		{
			return await (from ur in _userRoleRepository
				  .TableNoTracking
						  join r in _roleRepository.TableNoTracking on ur.RoleId equals r.Id
						  where ur.UserId == userId && ur.RecordStatus == 1
						  select r).FirstOrDefaultAsync();
		}

		public void InsertUserRoleMapping(UserRole userRole)
		{
			_userRoleRepository.Insert(userRole);
		}

		public void RemoveUserRoleMapping(UserRole userRole)
		{
			if (userRole == null)
				throw new ArgumentNullException(nameof(userRole));


			userRole.Status = RecordStatusEnum.Deleted;

			_userRoleRepository.Update(userRole);
		}
	}
}
