using Acds.Core;
using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AccessManagement.Services;
using Acds.Core.AccessManagement.Users;
using Acds.Core.AccessManagement.Workflows;
using Acds.Core.Applications.Services;
using Acds.Core.AuditManagement.Filters;
using Acds.Core.Cryptography;
using Acds.RevPayClient.Domain.BusinessObjects.Branches;
using Acds.RevPayClient.Services.Branches;
using Acds.RevPayClient.WebCore.Areas.Admin.Models.Roles;
using Acds.RevPayClient.WebCore.Areas.Admin.Models.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using System.Data;
using System.Security.Claims;


namespace Acds.RevPayClient.WebCore.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("admin")]
	[AuditLogAction]
	//[ExpiredClaimsCheck]
	[SessionExpire]
	public class AdminActivityController : Controller
	{
		private readonly IRoleService _roleService;
		private readonly IUserService _userService;
		private readonly IUserRoleService _userRoleService;
		private readonly IUserActivationService _userActivationService;
		private readonly IBranchService _branchService;
		protected readonly IApplicationServices _applicationServices;
		private readonly IEncryptionService _encryptionService;
		private readonly IUserMgmtFlows _userMgmtFlows;

		public AdminActivityController (
			IRoleService roleService,
			IUserService userService,
			IUserRoleService userRoleService,
			IUserActivationService userActivationService,
			IApplicationServices applicationServices,
			IEncryptionService encryptionService,
			IBranchService branchService,
			IUserMgmtFlows userMgmtFlows, IWebHelper webHelper ) //: base(webHelper)
		{
			_roleService = roleService;
			_userService = userService;
			_userRoleService = userRoleService;
			_userActivationService = userActivationService;
			_branchService = branchService;
			_encryptionService = encryptionService;
			_applicationServices = applicationServices;
			_userMgmtFlows = userMgmtFlows;
		}

		#region Roles
		[HttpGet("/roles")]
		public IActionResult ListOfRoles ()
		{
			return View();
		}
		//viewaddrole
		[HttpGet("/viewaddrole")]
		public IActionResult AddRole ()
		{

			var model = new RoleViewModel();



			return View(model);
		}
		//updateuserrole
		[HttpPost("/addRole")]
		public async Task<IActionResult> AddRole ( RoleViewModel model )
		{
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;

			var roleExist = await _roleService.IsExistRoleByName(model.RoleName);

			if (string.IsNullOrEmpty(userId))
			{
				return Json(new { success = false, message = "You cannot add a new role! Sign out and sign in again with a privileged profile", data = model });

			}

			if (roleExist == false)
			{
				var isActive = model.Active == "Yes" ? true : false;
				var isSystemRole = model.IsSystemRole == "Yes" ? true : false;
				var isBranchRole = model.IsBranchRole == "Yes" ? true : false;


				var role = new Role(model.RoleName, model.AreaName, model.Description, isActive, isSystemRole, isBranchRole, userId);

				_roleService.InsertRole(role);
			}
			else
			{
				return Json(new { success = false, message = "Role exist!" });
			}

			return Json(new { success = true, message = "Form submitted successfully!", data = model });


		}


		[HttpGet("/role")]
		public async Task<IActionResult> ViewRole ( string id )
		{
			var role = await _roleService.GetRoleById(id);
			var model = new RoleViewModel();

			if (role != null)
			{
				model.Id = id;
				model.AreaName = role.AreaName;
				model.RoleName = role.RoleName;
				model.Description = role.Description;
				model.Active = role.Active == true ? "Yes" : "No";
				model.IsSystemRole = role.IsSystemRole == true ? "Yes" : "No";
				model.Created = role.Created.ToString();
				model.Updated = role.Updated.ToString();
				model.CreatedBy = role.CreatedBy;
				model.LastModifiedBy = role.LastModifiedBy;
				// Set the selected item
				foreach (var item in model.ActiveOptionList)
				{
					item.Selected = item.Value == model.Active;
				}

				foreach (var item in model.IsSystemAcctOptionList)
				{
					item.Selected = item.Value == model.IsSystemRole;
				}
			}

			return View(model);
		}
		//editrole
		[HttpGet("/editrole")]
		public async Task<IActionResult> EditRole ( string id )
		{
			var role = await _roleService.GetRoleById(id);
			var model = new RoleViewModel();

			if (role != null)
			{
				model.Id = id;
				model.AreaName = role.AreaName;
				model.RoleName = role.RoleName;
				model.Description = role.Description;
				model.Active = role.Active == true ? "Yes" : "No";
				model.IsSystemRole = role.IsSystemRole == true ? "Yes" : "No";
				model.Created = role.Created.ToString();
				model.Updated = role.Updated.ToString();
				model.CreatedBy = role.CreatedBy;
				model.LastModifiedBy = role.LastModifiedBy;

				// Set the selected item
				foreach (var item in model.ActiveOptionList)
				{
					item.Selected = item.Value == model.Active;
				}

				foreach (var item in model.IsSystemAcctOptionList)
				{
					item.Selected = item.Value == model.IsSystemRole;
				}
			}

			return View(model);
		}

		//updateuserrole
		[HttpPost("/updateRole")]
		public async Task<IActionResult> UpdateRole ( RoleViewModel model )
		{
			var userId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var role = await _roleService.GetRoleById(model.Id);

			if (role != null)
			{


				role.AreaName = model.AreaName;
				role.RoleName = model.RoleName;
				role.Description = model.Description;
				if (model.Active == "Yes") role.Active = true;
				else role.Active = false;

				if (model.IsSystemRole == "Yes") role.IsSystemRole = true;
				else role.IsSystemRole = false;
				role.Updated = DateTime.Now;
				role.LastModifiedBy = userId;

				_roleService.UpdateRole(role);
			}
			else
			{
				return Json(new { success = false, message = "Validation failed." });
			}

			return Json(new { success = true, message = "Form submitted successfully!", data = model });





		}
		[HttpPost("getuserroles")]
		public async Task<JsonResult> GetUserRoles ()

		{

			try
			{
				var draw = HttpContext.Request.Form["draw"].FirstOrDefault();
				// Skiping number of Rows count  
				var start = Request.Form["start"].FirstOrDefault();
				// Paging Length 10,20  
				var length = Request.Form["length"].FirstOrDefault();
				// Sort Column Name  
				var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
				// Sort Column Direction ( asc ,desc)  
				var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
				// Search Value from (Search box)  
				var searchValue = Request.Form["search[value]"].FirstOrDefault();

				//Paging Size (10,20,50,100)  
				int pageSize = length != null ? Convert.ToInt32(length) : 0;
				int skip = start != null ? Convert.ToInt32(start) : 0;
				int recordsTotal = 0;

				var roles = await _roleService.GetAllRoles(true);





				var data = roles.AsQueryable();

				//Search  
				if (!string.IsNullOrEmpty(searchValue))
				{
					data = data.Where(p =>
					 (p.AreaName != null && p.AreaName.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.RoleName != null && p.RoleName.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.Description != null && p.Description.ToUpper().Contains(searchValue.ToUpper()))
					   || (p.CreatedBy != null && p.CreatedBy.ToUpper().Contains(searchValue.ToUpper()))

										);
				}


				//total number of rows count   
				recordsTotal = data.ToList().Count();
				//Paging   
				var billsView = data.Skip(skip).Take(pageSize).ToList().Select(( u, id ) => new RoleViewModel()
				{

					SNo = (id + 1).ToString(),
					Id = u.Id,
					AreaName = u.AreaName,
					RoleName = u.RoleName,
					Description = u.Description,
					Active = u.Active == true ? "Yes" : "No",
					IsSystemRole = u.IsSystemRole == true ? "Yes" : "No",
					Created = u.Created.ToString(),
					Updated = u.Updated.ToString(),
					CreatedBy = u.CreatedBy,
					LastModifiedBy = u.LastModifiedBy,

				}).ToList();
				//Returning Json Data  
				return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = billsView });
				//  return Json(new DataTablesResponse(requestModel.Draw, data, filteredCount, totalCount), JsonRequestBehavior.AllowGet);

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}

		#endregion

		#region Users
		[HttpGet("/users")]
		public IActionResult ListOfUsers ()
		{
			return View();
		}

		[HttpPost("/getusers")]
		public async Task<JsonResult> GetUsers ()

		{

			try
			{
				var draw = HttpContext.Request.Form["draw"].FirstOrDefault();
				// Skiping number of Rows count  
				var start = Request.Form["start"].FirstOrDefault();
				// Paging Length 10,20  
				var length = Request.Form["length"].FirstOrDefault();
				// Sort Column Name  
				var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
				// Sort Column Direction ( asc ,desc)  
				var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
				// Search Value from (Search box)  
				var searchValue = Request.Form["search[value]"].FirstOrDefault();

				//Paging Size (10,20,50,100)  
				int pageSize = length != null ? Convert.ToInt32(length) : 0;
				int skip = start != null ? Convert.ToInt32(start) : 0;
				int recordsTotal = 0;

				var users = await _userService.GetAllUsersAsync();





				var data = users.AsQueryable();

				//Search  
				if (!string.IsNullOrEmpty(searchValue))
				{
					data = data.Where(p =>
					 (p.UserName != null && p.UserName.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.Surname != null && p.Surname.ToUpper().Contains(searchValue.ToUpper()))
					  || (p.Firstname != null && p.Firstname.ToUpper().Contains(searchValue.ToUpper()))
						|| (p.PhoneNumber != null && p.PhoneNumber.ToUpper().Contains(searchValue.ToUpper()))
						|| (p.Email != null && p.Email.ToUpper().Contains(searchValue.ToUpper()))
					   || (p.CreatedBy != null && p.CreatedBy.ToUpper().Contains(searchValue.ToUpper()))

										);
				}
				var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
				var user = await _userService.GetUserByIdAsync(loggedInId);


				//total number of rows count   
				recordsTotal = data.ToList().Count();
				//Paging   
				var usersView = data.Skip(skip).Take(pageSize).ToList().Select(( u, id ) => new UserViewModel()
				{

					SNo = (id + 1).ToString(),
					Id = u.Id,
					UserName = u.UserName,
					NormalizedUserName = u.NormalizedUserName,
					UserGuid = u.UserGuid == null ? "" : u.UserGuid.Value.ToString(),
					NormalizedEmail = u.NormalizedEmail,
					Surname = u.Surname,
					Firstname = u.Firstname,
					Middlename = u.Middlename,
					PhoneNumber = u.PhoneNumber,
					Email = u.Email,
					SystemName = u.SystemName,
					AccessFailedCount = u.AccessFailedCount,
					CannotLoginUntilDateUtc = u.CannotLoginUntilDateUtc.HasValue ? u.CannotLoginUntilDateUtc.Value.ToString() : "",
					LastActivityDate = u.LastActivityDate.HasValue ? u.LastActivityDate.Value.ToString() : "",
					LastLoginDateUtc = u.LastLoginDateUtc.HasValue ? u.LastLoginDateUtc.Value.ToString() : "",
					ConcurrencyStamp = u.ConcurrencyStamp,
					EmailToRevalidate = u.EmailToRevalidate,
					FailedPasswordAllowedAttempts = u.FailedPasswordAllowedAttempts,
					FailedPasswordLockoutMinutes = u.FailedPasswordLockoutMinutes,
					FailedLoginAttempts = u.FailedLoginAttempts,
					PasswordLifetime = u.PasswordLifetime,
					PasswordHash = u.PasswordHash,
					LockoutEnd = u.LockoutEnd.HasValue ? u.LockoutEnd.Value.ToString() : "",
					PasswordRecoveryLinkDaysValid = u.PasswordRecoveryLinkDaysValid,
					LastIpAddress = u.LastIpAddress,
					SecurityStamp = u.SecurityStamp,
					RequireReLogin = u.RequireReLogin == true ? "Yes" : "No",
					PhoneNumberConfirmed = u.PhoneNumberConfirmed == true ? "Yes" : "No",
					UnduplicatedPasswordsNumber = u.UnduplicatedPasswordsNumber == true ? "Yes" : "No",
					LockedOut = u.LockedOut == true ? "Yes" : "No",
					TwoFactorEnabled = u.TwoFactorEnabled == true ? "Yes" : "No",
					LockoutEnabled = u.LockoutEnabled == true ? "Yes" : "No",
					Deleted = u.Deleted == true ? "Yes" : "No",
					EmailConfirmed = u.EmailConfirmed == true ? "Yes" : "No",
					Active = u.Active == true ? "Yes" : "No",
					IsSystemAccount = u.IsSystemAccount == true ? "Yes" : "No",
					Created = u.Created.ToString(),
					Updated = u.Updated.ToString(),
					CreatedBy = _userService.GetUserByIdAsync(u.CreatedBy).Result == null ? u.CreatedBy : _userService.GetUserByIdAsync(u.CreatedBy).Result.FullNames,
					LastModifiedBy =

					 _userService.GetUserByIdAsync(u.LastModifiedBy.Trim()).Result == null ? u.LastModifiedBy.Trim() : _userService.GetUserByIdAsync(u.LastModifiedBy.Trim()).Result.FullNames
					,


				}).ToList();
				//Returning Json Data  
				return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = usersView });
				//  return Json(new DataTablesResponse(requestModel.Draw, data, filteredCount, totalCount), JsonRequestBehavior.AllowGet);

			}
			catch (Exception ex)
			{
				return Json(new { recordsFiltered = 0, recordsTotal = 0 });
			}

		}

		[HttpGet("/user")]
		public async Task<IActionResult> ViewUser ( string id )
		{
			var user = await _userService.GetUserByIdAsync(id);
			var model = new UserViewModel();

			if (user != null)
			{

				model.Id = user.Id;
				model.UserName = user.UserName;
				model.NormalizedUserName = user.NormalizedUserName;
				model.UserGuid = user.UserGuid == null ? "" : user.UserGuid.Value.ToString();
				model.NormalizedEmail = user.NormalizedEmail;
				model.Surname = user.Surname;
				model.Firstname = user.Firstname;
				model.Middlename = user.Middlename;
				model.PhoneNumber = user.PhoneNumber;
				model.Email = user.Email;
				model.SystemName = user.SystemName;
				model.AccessFailedCount = user.AccessFailedCount;
				model.CannotLoginUntilDateUtc = user.CannotLoginUntilDateUtc.HasValue ? user.CannotLoginUntilDateUtc.Value.ToString() : "";
				model.LastActivityDate = user.LastActivityDate.HasValue ? user.LastActivityDate.Value.ToString() : "";
				model.LastLoginDateUtc = user.LastLoginDateUtc.HasValue ? user.LastLoginDateUtc.Value.ToString() : "";
				model.ConcurrencyStamp = user.ConcurrencyStamp;
				model.EmailToRevalidate = user.EmailToRevalidate;
				model.FailedPasswordAllowedAttempts = user.FailedPasswordAllowedAttempts;
				model.FailedPasswordLockoutMinutes = user.FailedPasswordLockoutMinutes;
				model.FailedLoginAttempts = user.FailedLoginAttempts;
				model.PasswordLifetime = user.PasswordLifetime;
				model.PasswordHash = user.PasswordHash;
				model.LockoutEnd = user.LockoutEnd.HasValue ? user.LockoutEnd.Value.ToString() : "";
				model.PasswordRecoveryLinkDaysValid = user.PasswordRecoveryLinkDaysValid;
				model.LastIpAddress = user.LastIpAddress;
				model.SecurityStamp = user.SecurityStamp;
				model.RequireReLogin = user.RequireReLogin == true ? "Yes" : "No";
				model.PhoneNumberConfirmed = user.PhoneNumberConfirmed == true ? "Yes" : "No";
				model.UnduplicatedPasswordsNumber = user.UnduplicatedPasswordsNumber == true ? "Yes" : "No";
				model.LockedOut = user.LockedOut == true ? "Yes" : "No";
				model.TwoFactorEnabled = user.TwoFactorEnabled == true ? "Yes" : "No";
				model.LockoutEnabled = user.LockoutEnabled == true ? "Yes" : "No";
				model.Deleted = user.Deleted == true ? "Yes" : "No";
				model.EmailConfirmed = user.EmailConfirmed == true ? "Yes" : "No";
				model.Active = user.Active == true ? "Yes" : "No";
				model.IsSystemAccount = user.IsSystemAccount == true ? "Yes" : "No";
				model.Created = user.Created.ToString();
				model.Updated = user.Updated.ToString();

				model.CreatedBy = user.CreatedBy;
				model.LastModifiedBy = user.LastModifiedBy;

				var branchUser = _branchService.GetUserBranchInfo(id);
				if (branchUser != null)
				{

					model.BranchName = branchUser.BranchName;
					model.BranchCode = branchUser.BranchCode;
					model.TellerId = branchUser.TellerID;
					model.TellerLimitStr = branchUser.TellerLimit.ToString("N");
					model.BranchId = branchUser.BranchId;
					model.RoleName = (await _userRoleService.GetUserActiveRole(id)).RoleName;
				}
				else
				{
					model.BranchCode = "N/A";
					model.BranchName = "N/A";
				}

			}

			return View(model);
		}

		//adduser
		[HttpGet("/adduser")]
		public async Task<IActionResult> AddUser ()
		{
			var model = new UserViewModel();
			var roles = await _roleService.GetAllRoles();
			var branches = await _branchService.GetBranches();

			foreach (var role in roles)
			{
				model.RoleList
					.Add(new SelectListItem()
					{
						Text = role.RoleName,
						Value = role.Id.ToString()
					});
			}

			foreach (var branch in branches)
			{
				model.BranchList
					.Add(new SelectListItem()
					{
						Text = branch.BranchName,
						Value = branch.Id.ToString()
					});
			}
			return View(model);

		}

		//adduser
		[HttpPost("/updateuser")]
		public async Task<IActionResult> UpdateUser ( [FromBody] UserViewModel model )
		{
			var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			//validate user profile 

			if (model == null)
			{
				return Json(new { success = false, message = "Invalid information supplied!" });
			}

			var userExist = await _userService.GetUserByIdAsync(model.Id) != null;
			if (!userExist)
			{
				return Json(new { success = false, message = "Update Failed! Unknown User ID." });
			}

			var user = await _userService.GetUserByEmailAsync(model.Email);
			if (user != null)
			{
				if (user.Id != model.Id)
				{
					return Json(new { success = false, message = "Update Failed! Email is already in use by another user." });
				}
			}

			user = await _userService.GetUserbyPhoneNo(model.PhoneNumber);
			if (user != null)
			{
				if (user.Id != model.Id)
				{
					return Json(new { success = false, message = "Update Failed! Phone No. is already in use by another user." });
				}
			}
			user = await _userService.GetUserByIdAsync(model.Id);
			if (user != null)
			{
				//user.UserName = model.UserName;
				user.Surname = model.Surname;
				user.Firstname = model.Firstname;
				user.Middlename = model.Middlename;
				user.PhoneNumber = model.PhoneNumber;
				user.Email = model.Email;
				user.IsSystemAccount = model.IsSystemAccount == "No" ? false : true;
				user.Active = model.Active == "No" ? false : true;
				user.Updated = DateTime.Now;
				user.LastModifiedBy = loggedInId;

				await _userService.UpdateUserAsync(user);

				var branchUser = _branchService.GetUserBranchInfo(model.Id);
				if (branchUser != null)
				{
					var branchUserInfo = await _branchService.GetBranchUserById(model.Id);
					branchUserInfo.BranchId = model.BranchId.HasValue ? model.BranchId.Value : 0;
					branchUserInfo.TellerLimit = model.TellerLimit;
					branchUserInfo.TellerId = model.TellerId;
					branchUserInfo.Updated = DateTime.Now;
					branchUserInfo.LastModifiedBy = loggedInId;

					await _branchService.UpdateBranchUser(branchUserInfo);
					return Json(new { success = true, message = "User Details modified successfully!" });
				}
				else
				{
					return Json(new { success = false, message = "Validation failed." });
				}
			}
			else
			{
				return Json(new { success = false, message = "Validation failed." });
			}
			//return View(model);

		}


		//adduser
		[HttpPost("/addnewuser")]
		public async Task<IActionResult> AddUser ( [FromBody] UserViewModel model )
		{
			var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			//validate user profile 

			if (model == null)
			{

				return Json(new { success = false, message = "Invalid information supplied!" });
			}

			var userExist = await _userService.GetUserByUsernameAsync(model.UserName) != null;
			if (userExist)
			{

				return Json(new { success = false, message = "User Name already in use." });
			}

			userExist = await _userService.GetUserByEmailAsync(model.Email) != null;

			if (userExist)
			{
				return Json(new { success = false, message = "User Email already in use." });
			}

			userExist = await _userService.GetUserbyPhoneNo(model.PhoneNumber) != null;

			if (userExist)
			{
				return Json(new { success = false, message = "User Phone No. already in use." });
			}

			var isSysAcct = model.IsSystemAccount == "No" ? false : true;

			var role = await _roleService.GetRoleById(model.RoleId);
			if (role == null)
			{
				return Json(new { success = false, message = "Selected Role does not exist." });
			}
			UserBranchInfo tellerInfo = new UserBranchInfo();
			if (role.IsBranchUser)
			{
				if (model.BranchId == null || model.BranchId < 1)
				{
					return Json(new { success = false, message = "Selected Role requires a branch." });
				}
				else
				{
					var branch = await _branchService.GetBranchByBranchId(model.BranchId.Value);

					if (branch == null)
					{
						return Json(new { success = false, message = "Selected Branch does not exist." });
					}
				}



				if (model.TellerId != null && model.TellerId != "")
				{

					tellerInfo = await _branchService.GetUserTellerInfo(model.TellerId);

					if (tellerInfo != null && tellerInfo.Status == "Success")
					{
						return Json(new { success = false, message = "Supplied Teller ID is already in use." });
					}
				}
				if (role.Elevation == 1)
				{
					if (model.TellerLimit < 1)
					{

						return Json(new { success = false, message = "Please, provide the Teller's Limit!" });
					}
				}


			}

			try
			{
				var user = new User(model.UserName, model.Surname, model.Firstname, model.Middlename, model.Email, model.PhoneNumber, isSysAcct, loggedInId);
				await _userService.InsertUserAsync(user);

				//assign role
				var roleMapping = new UserRole(user.Id, model.RoleId, user.Id);
				_userRoleService.InsertUserRoleMapping(roleMapping);


				//assign user to branch
				if (role.IsBranchUser)
				{
					var branchUser = new BranchUser(model.BranchId.Value, user.Id, model.TellerId, model.TellerLimit, loggedInId);

					await _branchService.AddBranchUser(branchUser);
				}


				//generate activation token
				var createdTime = DateTime.Now;

				var app = _applicationServices.GetDefaultApplication();


				string encryptedToken = _encryptionService.GenerateEncryptedString();
				// Use WebEncoders instead of HttpUtility for better Base64 URL encoding
				string urlSafeToken = WebEncoders.Base64UrlEncode(Convert.FromBase64String(encryptedToken));
				string appPath = app.BaseUrl;
				string activationUrl = appPath + string.Format("activateprofile?requestCode={0}", urlSafeToken);


				// Store original token for activation
				string token = _encryptionService.DecryptText(encryptedToken);
				var activation = new UserActivation(user.Id, createdTime, activationUrl, token, user.Id);



				////create user activation
				await _userActivationService.AddUserActivation(activation);

				string branchName = "";
				string tellerID = "";

				tellerInfo = await _branchService.GetUserTellerInfo(model.TellerId);
				if (tellerInfo != null)
				{
					branchName = tellerInfo.BranchName;
					tellerID = tellerInfo.TellerID;
				}
				_userMgmtFlows.SendUserActivationEmailMessage(user, activationUrl, role.RoleName, branchName, tellerID, 1);

				return Json(new { success = true, message = "User created successfully" });

			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = "An Error occurred while creating the user." });

			}


		}

		//unlockuser
		[HttpPost("/unlockuser")]
		public async Task<IActionResult> UnlockUser ( [FromBody] UserViewModel model )
		{
			var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var user = await _userService.GetUserByIdAsync(model.Id);

			if (user != null)
			{

				await _userService.UnlockUser(model.Id, loggedInId);


			}
			else
			{
				return Json(new { success = false, message = "Validation failed." });
			}

			return Json(new { success = true, message = "Form submitted successfully!" });





		}


		///lockuser' 
		[HttpPost("/lockuser")]
		public async Task<IActionResult> LockUser ( [FromBody] UserViewModel model )
		{
			var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var user = await _userService.GetUserByIdAsync(model.Id);

			if (user != null)
			{

				await _userService.LockUser(model.Id, loggedInId);


			}
			else
			{
				return Json(new { success = false, message = "Validation failed." });
			}

			return Json(new { success = true, message = "Form submitted successfully!" });





		}

		[HttpPost("/deleteuser")]
		public async Task<IActionResult> DeleteUser ( [FromBody] UserViewModel model )
		{
			var loggedInId = HttpContext.User.FindFirst(c => c.Type == ClaimTypes.Sid)?.Value;
			var user = await _userService.GetUserByIdAsync(model.Id);

			if (user != null)
			{
				if (user.IsSystemAccount)
				{
					return Json(new { success = false, message = "User Account cannot be deleted." });
				}

				user.Active = false;
				user.Deleted = true;
				user.LastModifiedBy = loggedInId;
				user.Updated = DateTime.Now;

				await _userService.DeleteUserAsync(user);


			}
			else
			{
				return Json(new { success = false, message = "Validation failed." });
			}

			return Json(new { success = true, message = "Form submitted successfully!" });





		}


		//edituser
		[HttpGet("/edituser")]
		public async Task<IActionResult> EditUser ( string id )
		{
			var user = await _userService.GetUserByIdAsync(id);
			var model = new UserViewModel();

			if (user != null)
			{
				model.Id = id;
				var branchUser = _branchService.GetUserBranchInfo(user.Id);
				model.UserName = user.UserName;
				model.Surname = user.Surname;
				model.Firstname = user.Firstname;
				model.Middlename = user.Middlename;
				model.PhoneNumber = user.PhoneNumber;
				model.Email = user.Email;
				model.IsSystemAccount = user.IsSystemAccount == true ? "Yes" : "No";
				model.Active = user.Active == true ? "Yes" : "No";
				model.TellerId = branchUser.TellerID;
				model.TellerLimit = branchUser.TellerLimit;
				model.BranchId = branchUser.BranchId;
				var branches = await _branchService.GetBranches();
				var roles = await _roleService.GetAllRoles();
				foreach (var branch in branches)
				{
					model.BranchList
						.Add(new SelectListItem()
						{
							Text = branch.BranchName,
							Value = branch.Id.ToString(),
							Selected = branch.Id == branchUser.BranchId
						});
				}

				foreach (var role in roles)
				{
					model.RoleList
						.Add(new SelectListItem()
						{
							Text = role.RoleName,
							Value = role.Id.ToString(),
							Selected = role.Id == branchUser.RoleId
						});
				}
			}

			return View(model);
		}


		//assignuserrole
		[HttpGet("/assignuserrole")]
		public async Task<IActionResult> ManageUserRole ( string id )
		{
			var user = await _userService.GetUserByIdAsync(id);
			var model = new UserRoleViewModel();

			if (user != null)
			{
				//Get Assigned User Role
				var userRoles = await _userService.GetUserRoles(user);
				var userRole = userRoles.FirstOrDefault();
				//get role list
				var roleList = await _roleService.GetAllRoles();

				//get user branches
				var userBranch = _branchService.GetUserBranchInfo(user.Id);
				//get list of branches 
				var branchList = await _branchService.GetBranches();

				model.Id = id;
				model.UserName = user.UserName;
				model.Surname = user.Surname;
				model.Firstname = user.Firstname;
				model.Middlename = user.Middlename;
				model.RoleName = userRole == null ? "" : userRole.RoleName;
				model.RoleId = userRole == null ? "" : userRole.Id;
				model.BranchList = await branchList.Select((b => new SelectListItem() { Text = b.BranchName, Value = b.BranchCode })).ToListAsync();
				model.RoleList = await roleList.Select((b => new SelectListItem() { Text = b.RoleName, Value = b.Id })).ToListAsync();

				if (userRole != null)
				{
					foreach (var role in model.RoleList)
					{
						role.Selected = role.Value == userRole.Id;
					}
				}

				if (userBranch.Status == "Success")
				{

					model.UserBranchCode = userBranch.BranchCode;
					model.UserBranchName = userBranch.BranchName;
					model.TellerID = userBranch.TellerID;
					model.TellerLimit = userBranch.TellerLimit;
					foreach (var branch in model.BranchList)
					{
						branch.Selected = branch.Value == model.UserBranchCode;
					}
				}
				model.IsSystemAccount = user.IsSystemAccount == true ? "Yes" : "No";




			}

			return View(model);
		}

		#endregion
		[HttpGet("/permissions")]
		public IActionResult ListOfPermissions ()
		{
			return View();
		}



	}
}
