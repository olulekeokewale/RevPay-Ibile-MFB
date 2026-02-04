using Microsoft.AspNetCore.Mvc.Rendering;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Models.Users
{
	public class UserRoleViewModel
	{
		public string SNo { get; set; }
		public string Id { get; set; }
		public string IsSystemAccount { get; set; }
		public string UserName { get; set; }
		public string Firstname { get; set; }
		public string Middlename { get; set; }
		public string Surname { get; set; }
		public string SystemName { get; set; }
		public string RoleName { get; set; }
		public string RoleId { get; set; }
		public string UserBranchCode { get; set; }
		public string UserBranchName { get; set; }

		public string Deleted { get; set; }
		public string Created { get; set; }
		public string Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		public string RowVersion { get; set; }
		public string TellerID { get; set; }
		public decimal TellerLimit { get; set; }

		public IList<SelectListItem> RoleList { get; set; }
		public IList<SelectListItem> BranchList { get; set; }
		public UserRoleViewModel()
		{
			this.TellerLimit = 0;
			this.RoleList = new List<SelectListItem>();
			this.BranchList = new List<SelectListItem>();

		}
	}
}
