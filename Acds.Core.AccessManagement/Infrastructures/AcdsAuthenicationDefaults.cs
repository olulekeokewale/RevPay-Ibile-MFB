namespace Acds.Core.AccessManagement.Infrastructures
{
	/// <summary>
	/// Represents default values related to cookies
	/// </summary>
	public static partial class AcdsAuthenicationDefaults
	{
		/// <summary>
		/// Gets the cookie name prefix
		/// </summary>
		public static string Prefix => ".Acds";

		/// <summary>
		/// Gets the cookie name prefix
		/// </summary>
		public static string ClaimsIssuer => "AcdsApp";
		/// <summary>
		/// Gets a cookie name of the user
		/// </summary>
		public static string UserCookie => ".User";

		public static string AuthenticationScheme => "Authentication";

		public static string AuthenticationCookie => ".Authentication";

		/// <summary>
		/// Gets a cookie name of the antiforgery
		/// </summary>
		public static string AntiforgeryCookie => ".Antiforgery";

		/// <summary>
		/// Gets a cookie name of the session state
		/// </summary>
		public static string SessionCookie => ".Session";

		/// <summary>
		/// Gets a cookie name of the culture
		/// </summary>
		public static string CultureCookie => ".Culture";

		/// <summary>
		/// Gets a cookie name of the temp data
		/// </summary>
		public static string TempDataCookie => ".TempData";

		/// <summary>
		/// Gets a Claim Issuer
		/// </summary>
		public static string ClaimIssuer => ".Acds";


		/// <summary>
		/// Gets a Login Path
		/// </summary>
		public static string LoginPath => "/signin";


		/// <summary>
		/// Gets a Access Denied Path
		/// </summary>
		public static string AccessDeniedPath => "/forbidden";

		/// <summary>
		/// Gets a Access Denied Path
		/// </summary>
		public static string PageNotFoundPath => "/pagenotfound";


		/// <summary>
		/// Gets a cookie name of the external authentication
		/// </summary>
		public static string ExternalAuthenticationCookie => ".ExternalAuthentication";


		/// <summary>
		/// Gets a cookie name of the external authentication
		/// </summary>
		public static string? ExternalAuthenticationScheme => "ExternalAuthenticationcheme";

		/// <summary>
		/// Gets a cookie name of the Eu Cookie Law Warning
		/// </summary>
		public static string IgnoreEuCookieLawWarning => ".IgnoreEuCookieLawWarning";

		public static int MaxIdleTime { get; set; } = 35;
	}
}