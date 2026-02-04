using Microsoft.AspNetCore.Mvc.Rendering;

namespace Acds.RevPayClient.WebCore.Areas.Admin.Models.Users
{
	public class UserViewModel
	{
		public string SNo { get; set; }
		public string Id { get; set; }
		public string UserGuid { get; set; }
		public string IsSystemAccount { get; set; }
		public string UserName { get; set; }
		public string NormalizedUserName { get; set; }
		public string Firstname { get; set; }
		public string Middlename { get; set; }
		public string Surname { get; set; }
		public string SystemName { get; set; }
		public string PhoneNumber { get; set; }
		public string PhoneNumberConfirmed { get; set; }
		public string Email { get; set; }
		public string EmailConfirmed { get; set; }
		public string NormalizedEmail { get; set; }
		public string RequireReLogin { get; set; }
		public int FailedLoginAttempts { get; set; }

		public int PasswordRecoveryLinkDaysValid { get; set; }
		public int FailedPasswordAllowedAttempts { get; set; }
		public int FailedPasswordLockoutMinutes { get; set; }
		public string EmailToRevalidate { get; set; }

		public string LastActivityDate { get; set; }
		public string LastLoginDateUtc { get; set; }
		public string LastIpAddress { get; set; }
		public string CannotLoginUntilDateUtc { get; set; }
		public int AccessFailedCount { get; set; }
		public string TwoFactorEnabled { get; set; }
		public string UnduplicatedPasswordsNumber { get; set; }
		public string PasswordHash { get; set; }
		public int PasswordLifetime { get; set; }

		public string SecurityStamp { get; set; }
		public string ConcurrencyStamp { get; set; }
		public string Active { get; set; }
		public string LockoutEnabled { get; set; }
		public string LockedOut { get; set; }
		public string LockoutEnd { get; set; }
		public string Deleted { get; set; }
		public string Created { get; set; }
		public string Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		public string RowVersion { get; set; }

		public string RoleId { get; set; }
		public string TellerId { get; set; }
		public decimal TellerLimit { get; set; }
		public string TellerLimitStr { get; set; }
		public Int64? BranchId { get; set; }
		public string RoleName { get; set; }
		public string BranchName { get; set; }
		public string BranchCode { get; set; }
		public IList<SelectListItem> BranchList { get; set; }
		public IList<SelectListItem> RoleList { get; set; }
		public IList<SelectListItem> IsActiveList { get; set; }
		public IList<SelectListItem> IsDeletedList { get; set; }
		public IList<SelectListItem> IsLockoutEnabledList { get; set; }
		public IList<SelectListItem> LockedOutList { get; set; }
		public IList<SelectListItem> IsSystemAccountList { get; set; }
		public IList<SelectListItem> PhoneNumberConfirmedList { get; set; }
		public IList<SelectListItem> EmailConfirmedList { get; set; }
		public IList<SelectListItem> UnduplicatedPasswordsNumberList { get; set; }



		public UserViewModel ()
		{
			this.TellerLimit = 0;
			this.IsActiveList = new List<SelectListItem>();
			this.IsActiveList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.IsActiveList.Add(new SelectListItem() { Text = "No", Value = "No" });

			this.IsLockoutEnabledList = new List<SelectListItem>();
			this.IsLockoutEnabledList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.IsLockoutEnabledList.Add(new SelectListItem() { Text = "No", Value = "No" });

			this.LockedOutList = new List<SelectListItem>();
			this.LockedOutList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.LockedOutList.Add(new SelectListItem() { Text = "No", Value = "No" });

			this.IsDeletedList = new List<SelectListItem>();
			this.IsDeletedList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.IsDeletedList.Add(new SelectListItem() { Text = "No", Value = "No" });

			this.IsSystemAccountList = new List<SelectListItem>();
			this.IsSystemAccountList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.IsSystemAccountList.Add(new SelectListItem() { Text = "No", Value = "No" });
			this.PhoneNumberConfirmedList = new List<SelectListItem>();
			this.PhoneNumberConfirmedList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.PhoneNumberConfirmedList.Add(new SelectListItem() { Text = "No", Value = "No" });
			this.EmailConfirmedList = new List<SelectListItem>();
			this.EmailConfirmedList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.EmailConfirmedList.Add(new SelectListItem() { Text = "No", Value = "No" });

			this.UnduplicatedPasswordsNumberList = new List<SelectListItem>();
			this.UnduplicatedPasswordsNumberList.Add(new SelectListItem() { Text = "Yes", Value = "Yes" });
			this.UnduplicatedPasswordsNumberList.Add(new SelectListItem() { Text = "No", Value = "No" });

			this.BranchList = new List<SelectListItem>();
			this.RoleList = new List<SelectListItem>();


		}
	}
}
