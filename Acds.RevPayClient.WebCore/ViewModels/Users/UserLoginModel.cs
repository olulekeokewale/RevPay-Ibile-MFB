namespace Acds.RevPayClient.WebCore.ViewModels.Users
{
	public class UserLoginModel
	{
		public string UserName { get; set; }
		public string UserEmail { get; set; }
		public string FullNames { get; set; }
		public string UserRole { get; set; }
		public Guid UserId { get; set; }

		public UserLoginModel()
		{
			UserName = string.Empty;
			UserEmail = string.Empty;
			FullNames = string.Empty;
			UserRole = string.Empty;
			UserId = Guid.Empty;

		}
	}
}
