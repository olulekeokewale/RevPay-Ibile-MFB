namespace Acds.Core.AccessManagement.Services
{
	/// <summary>
	/// Represents default values related to User services
	/// </summary>
	public static partial class UserServiceDefaults
	{
		#region User attributes

		/// <summary>
		/// Gets a key for caching
		/// </summary>
		public static string UserAttributesAllCacheKey => "Acds.Core.Authentication.userattribute.all";

		/// <summary>
		/// Gets a key for caching
		/// </summary>
		/// <remarks>
		/// {0} : User attribute ID
		/// </remarks>
		public static string UserAttributesByIdCacheKey => "Acds.Core.Authentication.userattribute.id-{0}";

		/// <summary>
		/// Gets a key for caching
		/// </summary>
		/// <remarks>
		/// {0} : User attribute ID
		/// </remarks>
		public static string UserAttributeValuesAllCacheKey => "Acds.Core.Authentication.userattributevalue.all-{0}";

		/// <summary>
		/// Gets a key for caching
		/// </summary>
		/// <remarks>
		/// {0} : User attribute value ID
		/// </remarks>
		public static string UserAttributeValuesByIdCacheKey => "Acds.Core.Authentication.userattributevalue.id-{0}";

		/// <summary>
		/// Gets a key pattern to clear cache
		/// </summary>
		public static string UserAttributesPatternCacheKey => "Acds.Core.Authentication.userattribute.";

		/// <summary>
		/// Gets a key pattern to clear cache
		/// </summary>
		public static string UserAttributeValuesPatternCacheKey => "Acds.Core.Authentication.userattributevalue.";

		#endregion

		#region User roles

		/// <summary>
		/// Gets a key for caching
		/// </summary>
		/// <remarks>
		/// {0} : show hidden records?
		/// </remarks>
		public static string UserRolesAllCacheKey => "Acds.Core.Authentication.userrole.all-{0}";

		/// <summary>
		/// Gets a key for caching
		/// </summary>
		/// <remarks>
		/// {0} : system name
		/// </remarks>
		public static string UserRolesBySystemNameCacheKey => "Acds.Core.Authentication.userrole.systemname-{0}";

		/// <summary>
		/// Gets a key pattern to clear cache
		/// </summary>
		public static string UserRolesPatternCacheKey => "Acds.Core.Authentication.userrole.";

		#endregion

		/// <summary>
		/// Gets a key for caching current User password lifetime
		/// </summary>
		/// <remarks>
		/// {0} : User identifier
		/// </remarks>
		public static string UserPasswordLifetimeCacheKey => "Acds.Core.Authentication.user.passwordlifetime-{0}";
		public static string UserActivationTokenLifetimeCacheKey => "Acds.Core.Authentication.user.activationtokenlifetime-{0}";
		/// <summary>
		/// Gets a password salt key size
		/// </summary>
		public static int PasswordSaltKeySize => 5;

		/// <summary>
		/// Gets a max username length
		/// </summary>
		public static int UsernameLength => 100;
	}

}
