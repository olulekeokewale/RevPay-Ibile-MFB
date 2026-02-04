
using Acds.Core.MessagingServices.Tokens;


namespace Acds.Core.Applications.Services
{
	/// <summary>
	/// Message token provider
	/// </summary>
	public partial interface IAppTokenProvider
	{
		/// <summary>
		/// Add store tokens
		/// </summary>
		/// <param name="tokens">List of already added tokens</param>
		/// <param name="emailAccount">Email account</param>

		void AddApplicationInfoTokens(IList<Token> tokens, string appName, string appUrl, string supportEmail, string phoneNo);

	}
}