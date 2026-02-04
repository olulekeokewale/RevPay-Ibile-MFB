using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Users;
using Acds.Core.Applications.Services;
using Acds.Core.Cryptography;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;

namespace Acds.Core.AccessManagement.Services
{
	public class UserPasswordsService : IUserPasswordsService
	{

		#region Fields

		protected readonly IApplicationServices _applicationServices;
		protected readonly IUserRepository _userRepository;
		protected readonly IUserPasswordRepository _userPasswordRepository;
		protected readonly IUserPasswordChangeRequestRepository _userPasswordChangeRequestRepository;
		private readonly UserSettings _userSettings;
		private readonly IUserService _userService;
		private readonly IEncryptionService _encryptionService;
		private readonly IConfiguration _configuration;
		#endregion

		#region Ctor

		public UserPasswordsService(
			IApplicationServices applicationServices,
			IConfiguration configuration,
			IUserService userService,
			IEncryptionService encryptionService,
			IUserRepository userRepository,
			IUserPasswordRepository userPasswordRepository,
			IUserPasswordChangeRequestRepository userPasswordChangeRequestRepository,
			UserSettings userSettings
			)
		{
			_applicationServices = applicationServices;
			_configuration = configuration;
			_userService = userService;
			_encryptionService = encryptionService;
			_userRepository = userRepository;
			_userPasswordRepository = userPasswordRepository;
			_userPasswordChangeRequestRepository = userPasswordChangeRequestRepository;
			_userSettings = userSettings;
		}

		#endregion


		#region User passwords

		/// <summary>
		/// Check whether the entered password matches with a saved one
		/// </summary>
		/// <param name="UserPassword">User password</param>
		/// <param name="enteredPassword">The entered password</param>
		/// <returns>True if passwords match; otherwise false</returns>
		protected bool PasswordsMatch(UserPassword userPassword, string enteredPassword)
		{

			var encedPassword = _encryptionService.EncryptText(enteredPassword);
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


		/// <summary>
		/// Change Password
		/// </summary>
		/// <param name="email">User Email or User Name</param>
		/// <param name="password">The new password</param>
		/// <returns>True if passwords match; otherwise false</returns>
		public async Task<UserPasswordChangeRequestResult> ChangePassword(string email, string password)
		{

			var result = new UserPasswordChangeRequestResult();
			if (string.IsNullOrWhiteSpace(email))
			{
				result.Status = "Failed";
				result.StatusMessage = "Account.ChangePassword.Errors.EmailIsNotProvided.";
				result.AddError("Account.ChangePassword.Errors.EmailIsNotProvided");
				return result;
			}

			if (string.IsNullOrWhiteSpace(password))
			{
				result.Status = "Failed";
				result.StatusMessage = "Account.ChangePassword.Errors.PasswordIsNotProvided.";
				result.AddError("Account.ChangePassword.Errors.PasswordIsNotProvided");
				return result;
			}


			var user = await _userService.GetUserByUsernameAsync(email);
			if (user == null)
			{
				user = await _userService.GetUserByEmailAsync(email);
			}
			if (user == null)
			{
				result.Status = "Failed";
				result.StatusMessage = "Username does not exist.";
				return result;
			}

			//check for duplicates
			if (_userSettings.UnduplicatedPasswordsNumber > 0)
			{
				//get some of previous passwords
				var previousPasswords = await this.GetUserPasswords(user.Id, passwordsToReturn: _userSettings.UnduplicatedPasswordsNumber);

				var newPasswordMatchesWithPrevious = previousPasswords.Any(p => PasswordsMatch(p, password));
				if (newPasswordMatchesWithPrevious)
				{
					result.Status = "Failed";
					result.StatusMessage = "Password already used. Choose a new password.";

					result.AddError("Account.ChangePassword.Errors.PasswordMatchesWithPrevious");
					return result;
				}
			}

			//at this point request is valid
			var userPassword = new UserPassword
			{
				// User = user,
				UserId = user.Id,
				PasswordFormat = (int)_userSettings.DefaultPasswordFormat,
				RecordStatus = RecordStatusEnum.Active,
				LastModifiedBy = user.Id,
				CreatedBy = user.Id,
				PasswordSalt = "",

				Created = DateTime.UtcNow,
				Updated = DateTime.UtcNow
			};
			switch (_userSettings.DefaultPasswordFormat)
			{
				case PasswordFormatEnum.Clear:
					userPassword.Password = password;
					break;
				case PasswordFormatEnum.Encrypted:
					userPassword.Password = _encryptionService.EncryptText(password);
					break;
				case PasswordFormatEnum.Hashed:
					var saltKey = _encryptionService.CreateSaltKey(UserServiceDefaults.PasswordSaltKeySize);
					userPassword.PasswordSalt = saltKey;
					userPassword.Password = _encryptionService.CreatePasswordHash(password, saltKey, _userSettings.HashedPasswordFormat);
					break;
			}


			var existingPasswords = await this.GetUserPasswords(user.Id);
			foreach (var pass in existingPasswords)
			{
				pass.RecordStatus = RecordStatusEnum.Deleted;
				this.UpdateUserPassword(pass);
			}
			this.InsertUserPassword(userPassword);
			// var save = _identityDbContext.SaveChangesAsync(CancellationToken.None);

			result.Status = "Success";
			result.StatusMessage = "Password changed successfully";

			return result;
		}
		/// <summary>
		/// Returns current user password
		/// </summary>
		/// <param name="userId">The   Id of User to check</param>
		/// <returns>
		/// A task that represents the asynchronous operation 
		/// </returns>
		public async virtual Task<IList<UserPassword>> GetUserPasswords(string userId = null, PasswordFormatEnum? passwordFormat = null, int? passwordsToReturn = null)
		{
			var query = _userPasswordRepository.Table.ToList();
			//var list = query.ToList();
			//filter by User
			if (userId != null)
				query = await query.Where(password => password.UserId == userId).ToListAsync();

			//filter by password format
			if (passwordFormat.HasValue)
				query = await query.Where(password => password.PasswordFormat == (int)passwordFormat.Value).ToListAsync();

			//get the latest passwords
			if (passwordsToReturn.HasValue)
				query = await query.OrderByDescending(password => password.Created).Take(passwordsToReturn.Value).ToListAsync();

			return await query.ToListAsync();
		}
		public async virtual Task<UserPassword> GetCurrentPassword(string userId)
		{
			if (userId == null)
				return null;

			//return the latest password
			return GetUserPasswords(userId, passwordsToReturn: 1).Result.FirstOrDefault();
		}

		/// <summary>
		/// Insert a User password
		/// </summary>
		/// <param name="UserPassword">User password</param>
		public virtual void InsertUserPassword(UserPassword userPassword)
		{
			if (userPassword == null)
				throw new ArgumentNullException(nameof(userPassword));
			var passwordList = _userPasswordRepository.FindAll(p => p.UserId == userPassword.UserId);

			foreach (var password in passwordList)
			{
				password.RecordStatus = RecordStatusEnum.Deleted;
				_userPasswordRepository.Update(password);
			}


			_userPasswordRepository.Add(userPassword);

			//event notification
			//  _eventPublisher.EntityInserted(UserPassword);
		}

		/// <summary>
		/// Update a User password
		/// </summary>
		/// <param name="UserPassword">User password</param>
		public virtual void UpdateUserPassword(UserPassword userPassword)
		{
			if (userPassword == null)
				throw new ArgumentNullException(nameof(userPassword));

			_userPasswordRepository.Update(userPassword, userPassword.Id);

			//event notification
			// _eventPublisher.EntityUpdated(UserPassword);
		}

		/// <summary>
		/// Check whether password recovery token is valid
		/// </summary>
		/// <param name="User">User</param>
		/// <param name="token">Token to validate</param>
		/// <returns>Result</returns>
		public virtual bool IsPasswordRecoveryTokenValid(User user, string token)
		{
			if (user == null)
				throw new ArgumentNullException(nameof(user));

			var cPrt = _userPasswordChangeRequestRepository.GetAll().Where(p => p.UserId == user.Id
				&& p.Token.Equals(token, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
			if (cPrt != null)
				return true;


			return false;
		}

		/// <summary>
		/// Check whether password recovery link is expired
		/// </summary>
		/// <param name="User">User</param>
		/// <returns>Result</returns>
		public virtual bool IsPasswordRecoveryLinkExpired(User user)
		{
			if (user == null)
				throw new ArgumentNullException(nameof(user));

			if (_userSettings.PasswordRecoveryLinkDaysValid == 0)
				return false;
			var pRr = _userPasswordChangeRequestRepository.Table.Where(p => p.UserId == user.Id
						   && p.RequestStatus == (int)PasswordRequesStatusEnum.NewRequest).OrderBy(p => p.Created).FirstOrDefault();

			var daysPassed = (DateTime.UtcNow - pRr.RequestTime).TotalDays;
			if (daysPassed > _userSettings.PasswordRecoveryLinkDaysValid)
				return true;

			return false;
		}

		/// <summary>
		/// Check whether user password is expired 
		/// </summary>
		/// <param name="user">user</param>
		/// <returns>True if password is expired; otherwise false</returns>
		public virtual bool PasswordIsExpired(User user)
		{
			if (user == null)
				throw new ArgumentNullException(nameof(user));

			//setting disabled for all
			if (_userSettings.PasswordLifetime == 0)
				return false;

			var userPassword = this.GetCurrentPassword(user.Id).Result;
			if (userPassword == null)
				return true;

			int currentLifetime = (DateTime.UtcNow - userPassword.Created).Days;
			return currentLifetime >= _userSettings.PasswordLifetime;
		}


		public async Task<UserPasswordChangeRequestResult> SubmitPasswordChangeRequest(UserPasswordChangeRequest request)
		{
			var result = new UserPasswordChangeRequestResult();
			//validate that email exist
			var user = await _userService.GetUserByIdAsync(request.UserId);


			if (user == null)
			{
				result = new UserPasswordChangeRequestResult() { StatusMessage = "User Does not exist", Status = "Failed" };

				return result;
			}
			if (!user.Active)
			{
				result = new UserPasswordChangeRequestResult() { StatusMessage = "User is not Active", Status = "Failed" };
				return result;
			}
			if (user.Deleted)
			{
				result = new UserPasswordChangeRequestResult() { StatusMessage = "User is deleted", Status = "Failed" };
				return result;
			}
			if (user.LockedOut)
			{
				result = new UserPasswordChangeRequestResult() { StatusMessage = "User is locked out", Status = "Failed" };
				return result;
			}

			//generate activation token


			string token = "";
			string encryptedEmail = "";

			if (this._userSettings.PasswordResetCodeFormat == PasswordFormatEnum.Encrypted)
			{
				encryptedEmail = WebEncoders.Base64UrlEncode(Convert.FromBase64String(_encryptionService.EncryptText(user.Email.Trim())));
			}
			//var _configuration = EngineContext.Current.Resolve<IConfiguration>();

			string encryptedToken = _encryptionService.GenerateEncryptedString();
			Console.WriteLine($"Original encrypted token: {encryptedToken}");

			// Use WebEncoders instead of HttpUtility for better Base64 URL encoding
			string urlSafeToken = WebEncoders.Base64UrlEncode(Convert.FromBase64String(encryptedToken));
			Console.WriteLine($"URL safe token: {urlSafeToken}");




			// Store original token for activation
			token = _encryptionService.DecryptText(encryptedToken);


			var app = _applicationServices.GetDefaultApplication();

			var appPath = app.BaseUrl;

			string passwordUrl = "";
			if (user.Email != null && user.Email != "")
			{

				passwordUrl = appPath + string.Format("changepassword?requestCode={0}&email={1}", urlSafeToken, encryptedEmail);
				Console.WriteLine($"Full URL: {passwordUrl}");
			}
			//else if (request.MobileNumber != null || request.MobileNumber != "")
			//{
			//    activattionUrl = appPath + string.Format("Account/ResetPassword?requestCode={0}&mobilenumber={1}", encryptedToken, request.MobileNumber);
			//}

			// appPath = _configuration.GetSection("AppUrl").GetSection("WebApp").Path;
			try
			{
				var resetRequest = _userPasswordChangeRequestRepository.Table.Where(up => up.UserId == user.Id && up.Status == 0).FirstOrDefault();

				if (resetRequest == null)
				{
					resetRequest = new UserPasswordChangeRequest(user.Id, passwordUrl, token, DateTime.Now, _userSettings.PasswordRecoveryLinkMinsValid);
					_userPasswordChangeRequestRepository.Add(resetRequest);
				}
				else
				{
					resetRequest.PasswordRequestStatus = PasswordRequesStatusEnum.ResetExpired;
					resetRequest.ExpireDateTime = DateTime.Now;
					resetRequest.Updated = DateTime.Now;
					resetRequest.RequestStatus = (int)PasswordRequesStatusEnum.ResetExpired;
					_userPasswordChangeRequestRepository.Update(resetRequest);

					resetRequest = new UserPasswordChangeRequest(user.Id, passwordUrl, token, DateTime.Now, _userSettings.PasswordRecoveryLinkMinsValid);
					_userPasswordChangeRequestRepository.Add(resetRequest);

				}

			}
			catch (Exception ex)
			{

			}
			//Generate Notification To User For Activation     SendUserEmailValidationMessage
			//_workflowMessageService.SendUserPasswordRecoveryMessage(user, activattionUrl, _workContext.WorkingLanguage.Id);
			//_workflowMessageService.SendUserPasswordRecoverySms(user, token, _workContext.WorkingLanguage.Id);
			result.UserName = user.Email;
			result.Status = "Success";
			result.StatusMessage = "Password Request submitted successfully";
			result.Token = encryptedToken;
			result.MobileNumber = user.PhoneNumber;
            result.Url = passwordUrl;
            return result;
		}

		public UserPasswordChangeRequestResult ValidateToken(string userId, string token)
		{
			var request = _userPasswordChangeRequestRepository.Find(r => r.UserId == userId && r.Token.Equals(token));
			var result = new UserPasswordChangeRequestResult();

			if (request == null)
			{
				return new UserPasswordChangeRequestResult
				{
					Status = "Failed",
					StatusMessage = "Invalid password change request!",
					Errors = { "Request does not exist!" }
				};
			}

			if (!request.Token.Equals(token, StringComparison.InvariantCultureIgnoreCase))
			{
				return new UserPasswordChangeRequestResult
				{
					Status = "Failed",
					StatusMessage = "Token cannot be matched!",
					Errors = { "Request does not exist or token cannot be matched!" }
				};
			}

			var requestStatus = (PasswordRequesStatusEnum)request.RequestStatus;
			switch (requestStatus)
			{
				case PasswordRequesStatusEnum.NewRequest:
					if (request.ExpireDateTime >= DateTime.Now)
					{
						return new UserPasswordChangeRequestResult { Status = "Success", StatusMessage = "Success" };
					}
					else
					{
						request.PasswordRequestStatus = PasswordRequesStatusEnum.ResetExpired;
						request.ExpireDateTime = DateTime.Now;
						request.Updated = DateTime.Now;
						_userPasswordChangeRequestRepository.Update(request);
						//_userPasswordChangeRequestRepository.SaveChanges();

						return new UserPasswordChangeRequestResult
						{
							Status = "Failed",
							StatusMessage = "Token has expired!",
							Errors = { "Token has expired!" }
						};
					}

				case PasswordRequesStatusEnum.ResetExpired:
					return new UserPasswordChangeRequestResult
					{
						Status = "Failed",
						StatusMessage = "Token has expired!",
						Errors = { "Token has expired!" }
					};

				default:
					return new UserPasswordChangeRequestResult
					{
						Status = "Failed",
						StatusMessage = "Invalid request status!",
						Errors = { "Unexpected request status encountered." }
					};
			}
		}

        public void InvalidateRequestLink(string decryptedToken)
        {
    
			var request = _userPasswordChangeRequestRepository.Find(r => r.Token.Equals(decryptedToken) && r.Status==0);
            request.PasswordRequestStatus = PasswordRequesStatusEnum.ResetSuccessful;
            request.ExpireDateTime = DateTime.Now;
            request.Updated = DateTime.Now;
            _userPasswordChangeRequestRepository.Update(request);

        }

        #endregion
    }
}
