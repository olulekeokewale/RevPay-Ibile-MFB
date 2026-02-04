namespace Acds.RevPayClient.WebCore.ViewModels.Login
{
	public class LoginViewModel
	{
		public string UserName { get; set; }
		public string Password { get; set; }
		public bool RememberMe { get; set; }


		public LoginViewModel()
		{
			UserName = string.Empty;
			Password = string.Empty;


		}
	}
}
