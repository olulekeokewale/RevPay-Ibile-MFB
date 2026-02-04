namespace Acds.Core.AccessManagement.Services
{
	public class UserPasswordChangeRequestResult
	{
		public UserPasswordChangeRequestResult()
		{
			Errors = new List<string>();
		}

		public bool Success => !Errors.Any();
		public IList<string> Errors { get; set; }
		public string UserName { get; set; }
		public string Status { get; set; }
		public string StatusMessage { get; set; }
		public string Token { get; set; }
		public string MobileNumber { get; set; }
		public string Url { get; set; }

		public void AddError(string error)
		{
			Errors.Add(error);
		}
	}
}
