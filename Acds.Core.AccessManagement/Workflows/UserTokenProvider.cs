using Acds.Core.AccessManagement.Users;
using Acds.Core.MessagingServices.Tokens;

namespace Acds.Core.AccessManagement.Workflows
{
	public class UserTokenProvider : IUserTokenProvider
	{
		public void AddAccountActivationTokens(IList<Token> tokens, string activationUrl)
		{


			tokens.Add(new Token("Application.ActivationUrl", activationUrl));
		}

		public void AddPasswordRecoveryTokens(IList<Token> tokens, string hyperlink)
		{
			tokens.Add(new Token("Application.ChangePasswordRequestLink", hyperlink));

		}

		public void AddUserTokens(IList<Token> tokens, User user, string userRole, string branchName, string tellerID)
		{

			//<%User.UserFullName%>
			tokens.Add(new Token("User.Email", user.Email));
			tokens.Add(new Token("User.UserName", user.UserName));
			tokens.Add(new Token("User.UserFullName", user.FullNames));
			tokens.Add(new Token("User.FirstName", user.Firstname));
			tokens.Add(new Token("User.UserRole", userRole));
			tokens.Add(new Token("User.UserBranchName", branchName));
			tokens.Add(new Token("User.TellerID", tellerID));
		}

		public void AddUserTokens(IList<Token> tokens, User user)
		{
			tokens.Add(new Token("User.Email", user.Email));
			tokens.Add(new Token("User.UserName", user.UserName));
			tokens.Add(new Token("User.UserFullName", user.FullNames));
			tokens.Add(new Token("User.FirstName", user.Firstname));


		}
	}
}
