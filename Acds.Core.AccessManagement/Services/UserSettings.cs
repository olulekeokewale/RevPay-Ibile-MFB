using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Services
{

	/// <summary>
	/// User settings
	/// </summary>
	public class UserSettings : ISettings
	{
		/// <summary>
		/// Gets or sets a value indicating whether usernames are used instead of emails
		/// </summary>
		public bool UsernamesEnabled { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether users can check the availability of usernames (when registering or changing on the 'My Account' page)
		/// </summary>
		public bool CheckUsernameAvailabilityEnabled { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether users are allowed to change their usernames
		/// </summary>
		public bool AllowUsersToChangeUsernames { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether username will be validated (when registering or changing on the 'My Account' page)
		/// </summary>
		public bool UsernameValidationEnabled { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether username will be validated using regex (when registering or changing on the 'My Account' page)
		/// </summary>
		public bool UsernameValidationUseRegex { get; set; }

		/// <summary>
		/// Gets or sets a username validation rule
		/// </summary>
		public string UsernameValidationRule { get; set; }

		/// <summary>
		/// Default password format for Users
		/// </summary>
		public PasswordFormatEnum DefaultPasswordFormat { get; set; }

		/// <summary>
		/// Default password format for Users
		/// </summary>
		public PasswordFormatEnum PasswordResetCodeFormat { get; set; }

		/// <summary>
		/// Gets or sets a User password format (SHA1, MD5) when passwords are hashed (DO NOT edit in production environment)
		/// </summary>
		public string HashedPasswordFormat { get; set; }

		/// <summary>
		/// Gets or sets a minimum password length
		/// </summary>
		public int PasswordMinLength { get; set; }

		/// <summary>
		/// Gets or sets a number of passwords that should not be the same as the previous one; 0 if the User can use the same password time after time
		/// </summary>
		public int UnduplicatedPasswordsNumber { get; set; }

		/// <summary>
		/// Gets or sets a number of days for password recovery link. Set to 0 if it doesn't expire.
		/// </summary>
		public int PasswordRecoveryLinkDaysValid { get; set; }

		public int PasswordRecoveryLinkMinsValid { get; set; }
		/// <summary>
		/// Gets or sets a number of days for password expiration
		/// </summary>
		public int PasswordLifetime { get; set; }

		/// <summary>
		/// Gets or sets a number of minutes for password expiration
		/// </summary>
		public int ActivationTokenLifeTime { get; set; }




		/// <summary>
		/// Gets or sets maximum login failures to lockout account. Set 0 to disable this feature
		/// </summary>
		public int FailedPasswordAllowedAttempts { get; set; }

		/// <summary>
		/// Gets or sets a number of minutes to lockout users (for login failures).
		/// </summary>
		public int FailedPasswordLockoutMinutes { get; set; }

		/// <summary>


		/// <summary>
		/// Gets or sets a value indicating whether Users are allowed to upload avatars.
		/// </summary>
		public bool AllowUserToUploadAvatars { get; set; }

		/// <summary>
		/// Gets or sets a maximum avatar size (in bytes)
		/// </summary>
		public int AvatarMaximumSizeBytes { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to display default user avatar.
		/// </summary>
		public bool DefaultAvatarEnabled { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether Users location is shown
		/// </summary>
		public bool ShowUsersLocation { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to show Users join date
		/// </summary>
		public bool ShowUsersJoinDate { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether Users are allowed to view profiles of other Users
		/// </summary>
		public bool AllowViewingProfiles { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether 'New User' notification message should be sent to a store owner
		/// </summary>
		public bool NotifyNewUserRegistration { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to hide 'Downloadable products' tab on 'My account' page
		/// </summary>
		public bool HideDownloadableProductsTab { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to hide 'Back in stock subscriptions' tab on 'My account' page
		/// </summary>
		public bool HideBackInStockSubscriptionsTab { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to validate user when downloading products
		/// </summary>
		public bool DownloadableProductsValidateUser { get; set; }



		/// <summary>
		/// Gets or sets a value indicating whether 'Newsletter' form field is enabled
		/// </summary>
		public bool NewsletterEnabled { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether 'Newsletter' checkbox is ticked by default on the registration page
		/// </summary>
		public bool NewsletterTickedByDefault { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to hide newsletter box
		/// </summary>
		public bool HideNewsletterBlock { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether newsletter block should allow to unsubscribe
		/// </summary>
		public bool NewsletterBlockAllowToUnsubscribe { get; set; }

		/// <summary>
		/// Gets or sets a value indicating the number of minutes for 'online Users' module
		/// </summary>
		public int OnlineUserMinutes { get; set; }

		/// <summary>
		/// Gets or sets a value indicating we should store last visited page URL for each User
		/// </summary>
		public bool SaveLastVisitedPage { get; set; }

		/// <summary>
		/// Gets or sets a value indicating we should store IP addresses of Users
		/// </summary>
		public bool SaveIpAddresses { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether deleted User records should be prefixed suffixed with "-DELETED"
		/// </summary>
		public bool SuffixDeletedUsers { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to force entering email twice
		/// </summary>
		public bool EnteringEmailTwice { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether registration is required for downloadable products
		/// </summary>
		public bool RequireRegistrationForDownloadableProducts { get; set; }





	}
}