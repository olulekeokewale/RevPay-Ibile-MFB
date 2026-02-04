using Acds.Core.AccessManagement.Services;
using Acds.RevPayClient.DataAccess.Repositories;
using Acds.RevPayClient.Domain.BusinessObjects.Branches;
using Acds.RevPayClient.Domain.Repositories.Branches;

namespace Acds.RevPayClient.Services.Branches
{
	public class BranchService : IBranchService
	{
		public readonly IBranchRepository _branchRepository;
		public readonly IBranchUserRepository _branchUserRepository;
		public readonly IUserService _userService;
		public readonly IUserRoleService _userRoleService;
		private readonly RevPayClientDbContext _dbContext;

		public BranchService ( IUserService userService, IUserRoleService userRoleService, IBranchRepository branchRepository, IBranchUserRepository branchUserRepository, RevPayClientDbContext dbContext )
		{
			_branchRepository = branchRepository;
			_branchUserRepository = branchUserRepository;
			_userService = userService;
			_dbContext = dbContext;
			_userRoleService = userRoleService;
		}

		public async Task<IList<Branch>> GetBranches ()
		{
			return await _branchRepository.TableNoTracking.ToListAsync();

		}
		public async Task<Branch> GetBranchByBranchId ( Int64 branchId )
		{

			return await _branchRepository.TableNoTracking.Where(bu => bu.Id.Equals(branchId)).FirstOrDefaultAsync();
		}
		public UserBranchInfo GetUserBranchInfo ( string userId )
		{
			var response = new UserBranchInfo();

			var buser = _branchUserRepository.TableNoTracking.Where(bu => bu.UserId.Equals(userId) && bu.Status == 1).FirstOrDefault();
			if (buser != null)
			{
				var branchInfo = _branchRepository.TableNoTracking.Where(b => b.Id == buser.BranchId).FirstOrDefault();
				var userRole = _userRoleService.GetAllUserRoles(userId).Result.FirstOrDefault();
				if (branchInfo != null)
				{
					var user = _userService.GetUserByIdAsync(userId).Result;

					response.Status = "Success";
					response.StatusMessage = "Success";
					response.BranchName = branchInfo.BranchName;
					response.BranchCode = branchInfo.BranchCode;
					response.TellerID = buser.TellerId;
					response.FullNames = user.FullNames;
					response.TellerLimit = buser.TellerLimit;
					response.BranchId = buser.BranchId;
					response.RoleId = userRole != null ? userRole.RoleId.ToString() : "";
				}
				else
				{
					response.Status = "Failed";
					response.StatusMessage = "Branch Information not found!";
				}
			}
			else
			{
				response.Status = "Failed";
				response.StatusMessage = "User not assigned to a branch!";
			}
			return response;
		}

		public async Task<UserBranchInfo> GetUserTellerInfo ( string tellerId )
		{
			var response = new UserBranchInfo();

			var buser = await _branchUserRepository.TableNoTracking.Where(bu => bu.TellerId.Equals(tellerId) && bu.Status == 1).FirstOrDefaultAsync();
			if (buser != null)
			{
				var branchInfo = await _branchRepository.TableNoTracking.Where(b => b.Id == buser.BranchId).FirstOrDefaultAsync();
				if (branchInfo != null)
				{
					response.Status = "Success";
					response.StatusMessage = "Success";
					response.BranchName = branchInfo.BranchName;
					response.BranchCode = branchInfo.BranchCode;
					response.TellerID = buser.TellerId;
					response.TellerLimit = buser.TellerLimit;
				}
				else
				{
					response.Status = "Failed";
					response.StatusMessage = "Teller ID exist, but User Branch Information cannot not found!";
				}
			}
			else
			{
				response.Status = "Failed";
				response.StatusMessage = "Teller ID not assigned to a branch!";
			}
			return response;
		}

        public async Task<UserBranchInfo> GetUserTellerByUserID(string userID)
        {
            var response = new UserBranchInfo();

            var buser = await _branchUserRepository.TableNoTracking.Where(bu => bu.UserId.Equals(userID) && bu.Status == 1).FirstOrDefaultAsync();
            if (buser != null)
            {
                var branchInfo = await _branchRepository.TableNoTracking.Where(b => b.Id == buser.BranchId).FirstOrDefaultAsync();
                if (branchInfo != null)
                {
                    response.Status = "Success";
                    response.StatusMessage = "Success";
                    response.BranchName = branchInfo.BranchName;
                    response.BranchCode = branchInfo.BranchCode;
                    response.TellerID = buser.TellerId;
                    response.TellerLimit = buser.TellerLimit;
                }
                else
                {
                    response.Status = "Failed";
                    response.StatusMessage = "Teller ID exist, but User Branch Information cannot not found!";
                }
            }
            else
            {
                response.Status = "Failed";
                response.StatusMessage = "Teller ID not assigned to a branch!";
            }
            return response;
        }

        public async Task AddBranchUser ( BranchUser branchUser )
		{
			await _branchUserRepository.InsertAsync(branchUser);
		}

		public async Task UpdateBranchUser ( BranchUser branchUser )
		{
			var buser = await _branchUserRepository.Table.Where(bu => bu.Id.Equals(branchUser.Id)).FirstOrDefaultAsync();
			if (buser != null)
			{

				buser.BranchId = branchUser.BranchId;
				buser.TellerLimit = branchUser.TellerLimit;
				buser.TellerId = branchUser.TellerId;
				await _branchUserRepository.UpdateAsync(buser);
			}
			else
			{
				throw new Exception("Branch User not found!");
			}


		}

		public async Task<BranchUser> GetBranchUserById ( string userId )
		{
			return await _branchUserRepository.TableNoTracking.Where(bu => bu.UserId.Equals(userId)).FirstOrDefaultAsync();
		}
	}
}
