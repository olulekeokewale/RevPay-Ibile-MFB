using Acds.Core.AccessManagement.Users;
using Acds.Core.MessagingServices.Tokens;


namespace Acds.Core.AccessManagement.Workflows
{
	/// <summary>
	/// Message token provider
	/// </summary>
	public partial interface IUserTokenProvider
	{
		/// <summary>
		/// Add user tokens
		/// </summary>
		/// <param name="tokens">List of already added tokens</param>
		/// <param name="user">User</param>

		void AddUserTokens(IList<Token> tokens, User user, string userRole, string branchName, string tellerID);

		/// <summary>
		/// Add user tokens
		/// </summary>
		/// <param name="tokens">List of already added tokens</param>
		/// <param name="user">user</param>

		void AddUserTokens(IList<Token> tokens, User user);

		/// <summary>
		/// Add Password Recovery Link tokens
		/// </summary>
		/// <param name="tokens">List of already added tokens</param>
		/// <param name="user">User</param>
		void AddPasswordRecoveryTokens(IList<Token> tokens, string hyperlink);

		/// <summary>
		/// Add Account Activation tokens
		/// </summary>
		/// <param name="tokens">List of already added tokens</param>
		/// <param name="user">User</param>
		void AddAccountActivationTokens(IList<Token> tokens, string hyperlink);
	}
}