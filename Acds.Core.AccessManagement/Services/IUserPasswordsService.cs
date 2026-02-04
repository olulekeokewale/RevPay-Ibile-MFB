using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{
	public interface IUserPasswordsService
	{


		//  bool PasswordsMatch(UserPassword userPassword, string enteredPassword);


		Task<UserPasswordChangeRequestResult> ChangePassword(string email, string password);
		/// <summary>
		/// Returns current user password
		/// </summary>
		/// <param name="userId">The   Id of User to check</param>
		/// <returns>
		/// A task that represents the asynchronous operation 
		/// </returns>
		Task<UserPassword> GetCurrentPassword(string userId);

		/// <summary>
		/// Returns a list of user passwords
		/// </summary>
		/// <param name="userId">The   Id of User to check</param>
		/// <param name="passwordFormat">The   Id of User to check</param>
		/// <param name="passwordsToReturn">The   Id of User to check</param>
		/// <returns>
		/// A task that represents the asynchronous operation 
		/// </returns>
		Task<IList<UserPassword>> GetUserPasswords(string userId = null,
			PasswordFormatEnum? passwordFormat = null, int? passwordsToReturn = null);
		/// <summary>
		/// Insert a User password
		/// </summary>
		/// <param name="UserPassword">User password</param>
		void InsertUserPassword(UserPassword userPassword);

		/// <summary>
		/// Update a User password
		/// </summary>
		/// <param name="UserPassword">User password</param>
		void UpdateUserPassword(UserPassword userPassword);
		/// <summary>
		/// Check whether password recovery token is valid
		/// </summary>
		/// <param name="User">User</param>
		/// <param name="token">Token to validate</param>
		/// <returns>Result</returns>
		bool IsPasswordRecoveryTokenValid(User user, string token);
		/// <summary>
		/// Check whether password recovery link is expired
		/// </summary>
		/// <param name="User">User</param>
		/// <returns>Result</returns>
		bool IsPasswordRecoveryLinkExpired(User user);
		/// <summary>
		/// Check whether user password is expired 
		/// </summary>
		/// <param name="user">user</param>
		/// <returns>True if password is expired; otherwise false</returns>
		bool PasswordIsExpired(User user);
		/// <summary>
		/// Submit request to change password
		/// </summary>
		/// <param name="UserPasswordChangeRequest">request</param>
		/// <returns>True if password is expired; otherwise false</returns>
		Task<UserPasswordChangeRequestResult> SubmitPasswordChangeRequest(UserPasswordChangeRequest request);
		/// <summary>
		/// Validate reset request token
		/// </summary>
		/// <param name="email">email</param>
		/// <param name="token">token</param>
		/// <returns>True if password is expired; otherwise false</returns>
		UserPasswordChangeRequestResult ValidateToken(string email, string token);
        void InvalidateRequestLink(string decryptedToken);
    }
}
