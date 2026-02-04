namespace Acds.RevPayClient.WebCore.ViewModels.Users
{
	public class UserPasswordChangeRequest
	{
		public string UserNameOrEmail { get; set; }
		//public string UserId { get; set; }


        public UserPasswordChangeRequest()
		{
			UserNameOrEmail = string.Empty;

		}
	}
}
