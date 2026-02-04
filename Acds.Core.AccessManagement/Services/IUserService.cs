using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
    public interface IUserService
    {
        #region Users

        /// <summary>
        /// Gets all Users
        /// </summary>
        /// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
        /// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
        /// <param name="lastActivityFromUtc">Last activity date from (UTC); null to load all records</param>
        /// <param name="lastActivityToUtc">Last activity date to (UTC); null to load all records</param>

        /// <param name="userRoleIds">A list of User role identifiers to filter by (at least one match); pass null or empty list in order to load all Users; </param>
        /// <param name="email">Email; null to load all Users</param>
        /// <param name="username">Username; null to load all Users</param>
        /// <param name="firstName">First name; null to load all Users</param>
        /// <param name="lastName">Last name; null to load all Users</param>
        /// <param name="dayOfBirth">Day of birth; 0 to load all Users</param>
        /// <param name="monthOfBirth">Month of birth; 0 to load all Users</param>
        /// <param name="company">Company; null to load all Users</param>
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
        Task<IPagedList<User>> GetAllUsersAsync ( DateTime? createdFromUtc = null, DateTime? createdToUtc = null,
            DateTime? lastActivityFromUtc = null, DateTime? lastActivityToUtc = null, string[] userRoleIds = null,
            string email = null, string username = null, string firstName = null, string lastName = null, string phone = null, string zipPostalCode = null, string ipAddress = null,
            int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false );


        /// <summary>
        /// Delete a User
        /// </summary>
        /// <param name="User">User</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteUserAsync ( User User );



        /// <summary>
        /// Gets a User
        /// </summary>
        /// <param name="UserId">User identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a User
        /// </returns>
        Task<User> GetUserByIdAsync ( string userId );

        /// <summary>
        /// Get Users by identifiers
        /// </summary>
        /// <param name="UserIds">User identifiers</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Users
        /// </returns>
        Task<IList<User>> GetUsersByIdsAsync ( string[] userIds );

        /// <summary>
        /// Get Users by guids
        /// </summary>
        /// <param name="UserGuids">User guids</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Users
        /// </returns>
        Task<IList<User>> GetUsersByGuidsAsync ( Guid[] userGuids );

        /// <summary>
        /// Gets a User by GUID
        /// </summary>
        /// <param name="UserGuid">User GUID</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a User
        /// </returns>
        Task<User> GetUserByGuidAsync ( Guid userGuid );

        /// <summary>
        /// Get User by email
        /// </summary>
        /// <param name="email">Email</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the User
        /// </returns>
        Task<User> GetUserByEmailAsync ( string email );

        /// <summary>
        /// Get User by system role
        /// </summary>
        /// <param name="systemName">System name</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the User
        /// </returns>
        Task<User> GetUserBySystemNameAsync ( string systemName );

        /// <summary>
        /// Get User by username
        /// </summary>
        /// <param name="username">Username</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the User
        /// </returns>
        Task<User> GetUserByUsernameAsync ( string username );



        /// <summary>
        /// Insert a User
        /// </summary>
        /// <param name="user">user</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertUserAsync ( User user );

        /// <summary>
        /// Updates the User
        /// </summary>
        /// <param name="User">User</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task UpdateUserAsync ( User User );



        /// <summary>
        /// Get full name
        /// </summary>
        /// <param name="User">User</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the User full name
        /// </returns>
        Task<string> GetUserFullNameAsync ( User User );

        /// <summary>
        /// Formats the User name
        /// </summary>
        /// <param name="User">Source</param>
        /// <param name="stripTooLong">Strip too long User name</param>
        /// <param name="maxLength">Maximum User name length</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the formatted text
        /// </returns>
        Task<string> FormatUsernameAsync ( User User, bool stripTooLong = false, int maxLength = 0 );

        /// <summary>
        /// Get full name
        /// </summary>
        /// <param name="User">User</param>
        /// </returns>
        string GetUserFullName ( User user );


        /// <summary>
        /// Returns a list of Roles for an existing User
        /// </summary>
        /// <param name="user">The   Users to check</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        Task<IList<Role>> GetUserRoles ( User user );

        /// <summary>
        /// Unlock a locked User
        /// </summary>
        /// <param name="user">The   Users to unlock</param>
        /// <returns>
        /// A task that represents the asynchronous operation 
        /// </returns>
        Task UnlockUser ( string userId, string modifiedById );

        /// <summary>
        /// Get User by phoneNumber
        /// </summary>
        /// <param name="phoneNumber">phoneNumber</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the User
        /// </returns>
        Task<User> GetUserbyPhoneNo ( string phoneNumber );

        /// <summary>
        /// Lock a  User
        /// </summary>
        /// <param name="user">The user to lock</param>
        /// <returns>
        /// A task that represents the asynchronous operation 
        /// </returns>

        Task LockUser ( string userId, string modifiedById );
        #endregion

    }
}
