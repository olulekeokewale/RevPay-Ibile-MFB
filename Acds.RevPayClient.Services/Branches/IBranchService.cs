using Acds.RevPayClient.Domain.BusinessObjects.Branches;

namespace Acds.RevPayClient.Services.Branches
{
	public interface IBranchService
	{
		Task<IList<Branch>> GetBranches ();
		UserBranchInfo GetUserBranchInfo ( string userId );
		Task<Branch> GetBranchByBranchId ( Int64 branchId );

		Task<UserBranchInfo> GetUserTellerInfo ( string tellerId );
		Task<UserBranchInfo> GetUserTellerByUserID(string userID);

        Task<BranchUser> GetBranchUserById ( string userId );
		Task AddBranchUser ( BranchUser branchUser );
		Task UpdateBranchUser ( BranchUser branchUser );
	}
}
