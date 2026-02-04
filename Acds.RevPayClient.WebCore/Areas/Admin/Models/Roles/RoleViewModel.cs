using Microsoft.AspNetCore.Mvc.Rendering;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Models.Roles
{
	public class RoleViewModel
	{
		public string SNo { get; set; }
		public string Id { get; set; }
		public string IsSystemRole { get; set; }
		public string IsBranchRole { get; set; }
		public string RoleName { get; set; }
		public string AreaName { get; set; }
		public string Description { get; set; }
		public string Active { get; set; }
		public string Created { get; set; }
		public string Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }

		public IList<SelectListItem> ActiveOptionList { get; set; }
		public IList<SelectListItem> IsSystemAcctOptionList { get; set; }
		public IList<SelectListItem> IsBranchRoleOptionList { get; set; }

		public RoleViewModel()
		{
			this.ActiveOptionList = new List<SelectListItem>();
			this.ActiveOptionList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.ActiveOptionList.Add(new SelectListItem() { Text = "No", Value = "No" });
			this.IsSystemAcctOptionList = new List<SelectListItem>();
			this.IsSystemAcctOptionList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.IsSystemAcctOptionList.Add(new SelectListItem() { Text = "No", Value = "No" });

			this.IsBranchRoleOptionList = new List<SelectListItem>();
			this.IsBranchRoleOptionList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.IsBranchRoleOptionList.Add(new SelectListItem() { Text = "No", Value = "No" });
		}
	}
}
