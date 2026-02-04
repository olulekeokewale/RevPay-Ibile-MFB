namespace Acds.Core.AccessManagement.Authentications
{
	public class LoginResponse
	{
		public string Status { get; set; }
		public string StatusMessage { get; set; }
		public string RoleId { get; set; }
		public string RoleName { get; set; }
		public string UserId { get; set; }
		public string TellerId { get; set; }
		public string BranchCode { get; set; }
		public string UserName { get; set; }
		public string FullName { get; set; }
		public string AreaName { get; set; }
	}
}
