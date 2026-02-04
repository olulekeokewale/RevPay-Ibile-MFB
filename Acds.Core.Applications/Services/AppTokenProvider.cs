using Acds.Core.MessagingServices.Tokens;

namespace Acds.Core.Applications.Services
{
	public class AppTokenProvider : IAppTokenProvider
	{
		public void AddApplicationInfoTokens(IList<Token> tokens, string appName, string appUrl, string supportEmail, string phoneNo)
		{
			tokens.Add(new Token("Application.ApplicationName", appName));
			tokens.Add(new Token("Application.ApplicationUrl", appUrl));
			tokens.Add(new Token("Application.ApplicationSupportEmail", supportEmail));
			tokens.Add(new Token("Application.PhoneNo", phoneNo));
		}
	}
}
