using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Users;
//using Microsoft.EntityFrameworkCore;
//using System.Linq;

namespace Acds.Core.AccessManagement.Services
{
    public class UserService : IUserService
    {
        #region Fields


        protected readonly IUserRepository _userRepository;
        protected readonly IUserRoleRepository _userRoleRepository;
        protected readonly IUserPasswordRepository _userPasswordRepository;
        protected readonly IRoleRepository _roleRepository;


        #endregion

        #region Ctor

        public UserService (
            IUserRepository userRepository,
            IUserRoleRepository userRoleRepository,
            IUserPasswordRepository userPasswordRepository,
            IRoleRepository roleRepository
            )
        {
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _userPasswordRepository = userPasswordRepository;
            _roleRepository = roleRepository;

        }

        #endregion

        #region Users

        /// <summary>
        /// Gets all Users
        /// </summary>
        /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
        /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
        /// <param name="lastActivityFromUtc">Last activity date from (UTC); null to load all records</param>
        /// <param name="lastActivityToUtc">Last activity date to (UTC); null to load all records</param>
        /// <param name="userRoleIds">A list of user role identifiers to filter by (at least one match); pass null or empty list in order to load all Users; </param>
        /// <param name="email">Email; null to load all Users</param>
        /// <param name="username">Username; null to load all Users</param>
        /// <param name="firstName">First name; null to load all Users</param>
        /// <param name="lastName">Last name; null to load all Users</param>

        /// <param name="phone">Phone; null to load all Users</param>
        /// <param name="zipPostalCode">Phone; null to load all Users</param>
        /// <param name="ipAddress">IP address; null to load all Users</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="getOnlyTotalCount">A value in indicating whether you want to load only total number of records. Set to "true" if you don't want to load data from database</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Users
        /// </returns>
        public virtual async Task<IPagedList<User>> GetAllUsersAsync ( DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
            DateTime? lastActivityFromUtc = null, DateTime? lastActivityToUtc = null, string[] userRoleIds = null,
            string email = null, string username = null, string firstName = null, string lastName = null, string phone = null, string zipPostalCode = null, string ipAddress = null,
            int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false )
        {

            //   return ;
            //}, pageIndex, pageSize);
            var query = await _userRepository.GetAllPagedAsync(query =>
            {
                if (createdFromUtc.HasValue)
                    query = query.Where(c => createdFromUtc.Value <= c.Created);
                if (createdToUtc.HasValue)
                    query = query.Where(c => createdToUtc.Value >= c.Created);
                if (lastActivityFromUtc.HasValue)
                    query = query.Where(c => lastActivityFromUtc.Value <= c.LastActivityDate);
                if (lastActivityToUtc.HasValue)
                    query = query.Where(c => lastActivityToUtc.Value >= c.LastActivityDate);

                query = query.Where(c => !c.Deleted);

                //if (userRoleIds != null && userRoleIds.Length > 0)
                //{
                //    query = query.Join(_customerCustomerRoleMappingRepository.Table, x => x.Id, y => y.CustomerId,
                //            (x, y) => new { Customer = x, Mapping = y })
                //        .Where(z => customerRoleIds.Contains(z.Mapping.CustomerRoleId))
                //        .Select(z => z.Customer)
                //        .Distinct();
                //}

                if (!string.IsNullOrWhiteSpace(email))
                    query = query.Where(c => c.Email.Contains(email));
                if (!string.IsNullOrWhiteSpace(username))
                    query = query.Where(c => c.UserName.Contains(username));
                if (!string.IsNullOrWhiteSpace(firstName))
                    query = query.Where(c => c.Firstname.Contains(firstName));
                if (!string.IsNullOrWhiteSpace(lastName))
                    query = query.Where(c => c.Surname.Contains(lastName));

                if (!string.IsNullOrWhiteSpace(phone))
                    query = query.Where(c => c.PhoneNumber.Contains(phone));

                //search by IpAddress
                if (!string.IsNullOrWhiteSpace(ipAddress) && CommonHelper.CommonHelper.IsValidIpAddress(ipAddress))
                {
                    query = query.Where(w => w.LastIpAddress == ipAddress);
                }

                query = query.OrderByDescending(c => c.Created);

                return query;

            }, pageIndex, pageSize, getOnlyTotalCount);


            return query;
        }


        /// <summary>
        /// Delete a user
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteUserAsync ( User user )
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (user.IsSystemAccount)
                throw new AcdsException($"System user account ({user.SystemName}) could not be deleted");

            user.Deleted = true;
            user.Active = true;

            if (!string.IsNullOrEmpty(user.Email))
                user.Email += "-DELETED";
            if (!string.IsNullOrEmpty(user.PhoneNumber))
                user.PhoneNumber += "-DELETED";
            if (!string.IsNullOrEmpty(user.UserName))
                user.UserName += "-DELETED";
            if (!string.IsNullOrEmpty(user.SystemName))
                user.SystemName += "-DELETED";

            _userRepository.Update(user);
            //await _userRepository.DeleteAsync(user);
        }

        /// <summary>
        /// Gets a user
        /// </summary>
        /// <param name="userId">user identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a user
        /// </returns>
        public virtual async Task<User> GetUserByIdAsync ( string userId )
        {
            return _userRepository.Table.Where(u => u.Id.Equals(userId)).FirstOrDefault();
        }

        /// <summary>
        /// Get Users by identifiers
        /// </summary>
        /// <param name="userIds">user identifiers</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Users
        /// </returns>
        public virtual async Task<IList<User>> GetUsersByIdsAsync ( string[] userIds )
        {
            return _userRepository.FindAll(u => userIds.Contains(u.Id)).ToList();
        }

        /// <summary>
        /// Get Users by guids
        /// </summary>
        /// <param name="userGuids">user guids</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Users
        /// </returns>
        public virtual async Task<IList<User>> GetUsersByGuidsAsync ( Guid[] userGuids )
        {
            if (userGuids == null)
                return null;

            var query = from c in _userRepository.Table
                        where userGuids.Contains(c.UserGuid.Value)
                        select c;
            var Users = await query.ToListAsync();

            return Users;
        }

        /// <summary>
        /// Gets a user by GUID
        /// </summary>
        /// <param name="userGuid">user GUID</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a user
        /// </returns>
        public virtual async Task<User> GetUserByGuidAsync ( Guid userGuid )
        {
            if (userGuid == Guid.Empty)
                return null;

            var query = from c in _userRepository.Table
                        where c.UserGuid == userGuid
                        orderby c.Id
                        select c;



            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Get user by email
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the user
        /// </returns>
        public virtual async Task<User> GetUserByEmailAsync ( string email )
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            var query = from c in _userRepository.Table
                        orderby c.Id
                        where c.Email == email
                        select c;
            var user = await query.FirstOrDefaultAsync();

            return user;
        }

        /// <summary>
        /// Get user by phoneNumber
        /// </summary>
        /// <param name="phoneNumber">phoneNumber</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the user
        /// </returns>
        public virtual async Task<User> GetUserbyPhoneNo ( string phoneNumber )
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return null;

            var query = from c in _userRepository.Table
                        orderby c.Id
                        where c.PhoneNumber == phoneNumber
                        select c;

            var user = await query.FirstOrDefaultAsync();

            return user;
        }
        /// <summary>
        /// Get user by system name
        /// </summary>
        /// <param name="systemName">System name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the user
        /// </returns>
        public virtual async Task<User> GetUserBySystemNameAsync ( string systemName )
        {
            if (string.IsNullOrWhiteSpace(systemName))
                return null;


            var query = from c in _userRepository.Table
                        orderby c.Id
                        where c.SystemName == systemName
                        select c;

            var user = await query.FirstOrDefaultAsync();

            return user;
        }



        /// <summary>
        /// Get user by username
        /// </summary>
        /// <param name="username">Username</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the user
        /// </returns>
        public virtual async Task<User> GetUserByUsernameAsync ( string username )
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            //var query = from c in _userRepository.Table
            //            orderby c.Id
            //            where c.UserName == username
            //            select c;


            var query = from ur in _userRepository.Table
                        where ur.UserName.Equals(username)
                        select ur;



            var user = await query.FirstOrDefaultAsync();

            return user;
        }


        /// <summary>
        /// Insert a user
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertUserAsync ( User user )
        {
            await _userRepository.InsertAsync(user);
        }

        /// <summary>
        /// Updates the user
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateUserAsync ( User user )
        {
            _userRepository.Update(user);
        }

        /// <summary>
        /// Updates the user
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UnlockUser ( string userId, string modifiedById )
        {
            if (string.IsNullOrWhiteSpace(userId))
                return;

            var user = await this.GetUserByIdAsync(userId);
            if (user != null)
            {
                user.LockoutEnd = DateTime.Now;
                user.LockedOut = false;
                user.Active = true;
                user.Updated = DateTime.Now;
                user.CannotLoginUntilDateUtc = null ;
                user.LastModifiedBy = modifiedById;
                await this.UpdateUserAsync(user);

            }

        }
        /// <summary>
        /// Updates the user
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task LockUser ( string userId, string modifiedById )
        {
            if (string.IsNullOrWhiteSpace(userId))
                return;

            var user = await this.GetUserByIdAsync(userId);
            if (user != null)
            {
                user.LockoutEnd = DateTime.Now.AddMinutes(30);
                user.LockedOut = true;
                user.Active = false;
                user.Updated = DateTime.Now;
                user.LastModifiedBy = modifiedById;
                await this.UpdateUserAsync(user);

            }

        }

        /// <summary>
        /// Get full name
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the user full name
        /// </returns>
        public virtual async Task<string> GetUserFullNameAsync ( User user )
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var firstName = user.Firstname;
            var lastName = user.Surname;

            var fullName = string.Empty;

            if (!string.IsNullOrWhiteSpace(firstName))
                fullName = firstName;

            if (!string.IsNullOrWhiteSpace(lastName))
                fullName = lastName;

            return fullName;
        }

        /// <summary>
        /// Get full name
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the user full name
        /// </returns>
        public virtual string GetUserFullName ( User user )
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var firstName = user.Firstname;
            var lastName = user.Surname;

            var fullName = string.Empty;

            if (!string.IsNullOrWhiteSpace(firstName))
                fullName = firstName;

            if (!string.IsNullOrWhiteSpace(lastName))
                fullName = lastName;

            return fullName;
        }

        /// <summary>
        /// Formats the user name
        /// </summary>
        /// <param name="user">Source</param>
        /// <param name="stripTooLong">Strip too long user name</param>
        /// <param name="maxLength">Maximum user name length</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the formatted text
        /// </returns>
        public virtual async Task<string> FormatUsernameAsync ( User user, bool stripTooLong = false, int maxLength = 0 )
        {
            if (user == null)
                return string.Empty;


            var result = await GetUserFullNameAsync(user);


            if (stripTooLong && maxLength > 0)
                result = CommonHelper.CommonHelper.EnsureMaximumLength(result, maxLength);

            return result;
        }

        public virtual async Task<IList<Role>> GetUserRoles ( User user )
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));



            var query = from c in _userRepository.Table
                        join ur in _userRoleRepository.Table
                        on c.Id equals ur.UserId
                        join r in _roleRepository.Table
                        on ur.RoleId equals r.Id
                        orderby c.Id
                        where c.UserName == user.UserName && ur.RecordStatus == 1
                        select r;

            return query.ToList();
        }




        #endregion
    }
}
