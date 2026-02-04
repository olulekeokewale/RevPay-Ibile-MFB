using Acds.Core.AccessManagement.Services;
using Acds.Core.AccessManagement.Users;
using Acds.Core.Cryptography;

namespace Acds.Core.AccessManagement.Authentications
{
	public class AuthenticationService : IAuthenticationService
	{
		private readonly IUserService _userService;
		private readonly IUserPasswordsService _userPasswordService;
		private readonly IEncryptionService _encryptionService;
		private readonly IUserRoleService _userRoleService;
		private readonly UserSettings _userSettings;


		public AuthenticationService(IUserService userService, IUserRoleService userRoleService, IUserPasswordsService userPasswordService, IEncryptionService encryptionService, UserSettings userSettings)
		{
			_userService = userService;
			_userRoleService = userRoleService;
			_encryptionService = encryptionService;
			_userSettings = userSettings;
			_userPasswordService = userPasswordService;
		}

		#region Utilities

		/// <summary>
		/// Check whether the entered password matches with a saved one
		/// </summary>
		/// <param name="UserPassword">User password</param>
		/// <param name="enteredPassword">The entered password</param>
		/// <returns>True if passwords match; otherwise false</returns>
		protected bool PasswordsMatch(UserPassword userPassword, string enteredPassword)
		{

			//var encedPassword = _encryptionService.EncryptText(enteredPassword);
			var hashed = _encryptionService.CreatePasswordHash(enteredPassword, userPassword.PasswordSalt, _userSettings.HashedPasswordFormat);

			if (userPassword == null || string.IsNullOrEmpty(enteredPassword))
				return false;

			var savedPassword = string.Empty;
			switch (userPassword.PasswordType)
			{
				case PasswordFormatEnum.Clear:
					savedPassword = enteredPassword;
					break;
				case PasswordFormatEnum.Encrypted:
					savedPassword = _encryptionService.EncryptText(enteredPassword);
					break;
				case PasswordFormatEnum.Hashed:
					savedPassword = _encryptionService.CreatePasswordHash(enteredPassword, userPassword.PasswordSalt, _userSettings.HashedPasswordFormat);
					break;
			}

			if (userPassword.Password == null)
				return false;

			return userPassword.Password.Equals(savedPassword);
		}


		//




		#endregion
		public virtual async Task<LoginResponse> LoginAsync(string userName, string password)
		{
			var response = new LoginResponse();
			if (string.IsNullOrEmpty(userName))
			{
				response.Status = "Failed";
				response.StatusMessage = "Username cannot be empty.";
				return response;
			}

			if (string.IsNullOrEmpty(password))
			{
				response.Status = "Failed";
				response.StatusMessage = "Password cannot be empty.";
				return response;
			}

			var exist = await _userService.GetUserByUsernameAsync(userName);
			if (exist == null)
			{
				exist = await _userService.GetUserByEmailAsync(userName);
			}
			if (exist == null)
			{
				response.Status = "Failed";
				response.StatusMessage = "Username does not exist.";
				return response;
			}

			//acive
			var active = exist.Active;
			if (!active)
			{
				response.Status = "Failed";
				response.StatusMessage = "User is currently active. Please, contact your System Administrator!";
				return response;
			}

			//locked out
			var lockedout = exist.LockedOut;
			if (lockedout)
			{
				response.Status = "Failed";
				response.StatusMessage = "User is currently locked out. Please, contact your System Administrator!";
				return response;
			}
			var deleted = exist.Deleted;
			if (deleted)
			{
				response.Status = "Failed";
				response.StatusMessage = "Unrecognised User Name/Email supplied. Please, contact your System Administrator!";
				return response;
			}

			if (exist.CannotLoginUntilDateUtc.HasValue && exist.CannotLoginUntilDateUtc.Value > DateTime.UtcNow)
			{
				//f (Log.IsDebugEnabled) Log.Debug("Login in to app... user is lockedout ");
				response.Status = "Failed";
				response.StatusMessage = "User is currently locked out.";
				return response;
			}
			//validate password

			var currentPassword = await _userPasswordService.GetCurrentPassword(exist.Id);


			if (currentPassword == null)
			{
				response.Status = "Failed";
				response.StatusMessage = "User password has not been set";

				return response;
			}
			if (!PasswordsMatch(currentPassword, password))
			{
				//wrong password
				exist.FailedLoginAttempts++;
				if (_userSettings.FailedPasswordAllowedAttempts > 0 &&
					exist.FailedLoginAttempts >= _userSettings.FailedPasswordAllowedAttempts)
				{
					//lock out

					response.Status = "Failed";
					response.StatusMessage = "User is locked out after exceeding maximum allowable wrong password attempt. Pleas, contact your administrator.";


					exist.CannotLoginUntilDateUtc = DateTime.UtcNow.AddMinutes(_userSettings.FailedPasswordLockoutMinutes);
					exist.LockedOut = true;
					//reset the counter
					//  
				}

				await _userService.UpdateUserAsync(exist);
				response.Status = "Failed";
				response.StatusMessage = "Invalid user credentials supplied.";



				// if (Log.IsDebugEnabled) Log.Debug("Login in to app... login successful");
				return response;


			}

			//get User Role 
			var userRole = await _userRoleService.GetUserActiveRole(exist.Id);
			if (userRole == null)
			{
				response.Status = "False";
				response.StatusMessage = "User does not have active role assigned.";
				return response;
			}

			//update login details
			exist.FailedLoginAttempts = 0;
			exist.CannotLoginUntilDateUtc = null;
			exist.RequireReLogin = false;
			exist.LastLoginDateUtc = DateTime.UtcNow;
			await _userService.UpdateUserAsync(exist);

			response.Status = "Success";
			response.StatusMessage = "User logged in successfully.";
			response.RoleId = userRole.Id;
			response.RoleName = userRole.RoleName;
			response.AreaName = userRole.AreaName;
			response.UserId = exist.Id;
			response.UserName = exist.UserName;
			response.FullName = exist.FullNames;

			return response;
		}
	}
}
