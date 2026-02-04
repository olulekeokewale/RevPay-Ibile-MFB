namespace Acds.RevPayClient.WebCore.ViewModels.Users
{
	public class ChangePasswordViewModel
	{
        public string Token { get; set; }
        public string UserId { get; set; }
		public string UserName { get; set; }
		public string Password { get; set; }
		public string ConfirmPassword { get; set; }
	}
}
