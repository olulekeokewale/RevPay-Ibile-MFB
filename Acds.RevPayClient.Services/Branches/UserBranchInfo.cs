namespace Acds.RevPayClient.Services.Branches
{
	public class UserBranchInfo
	{
		public UserBranchInfo () { }
		public string BranchName { get; set; }
		public string BranchCode { get; set; }
		public string TellerID { get; set; }
		public Int64 BranchId { get; set; }
		public string RoleId { get; set; }
		public string Status { get; set; }
		public decimal TellerLimit { get; set; }
		public string StatusMessage { get; set; }
		public string FullNames { get; set; }
	}
}
