

namespace Acds.Core.AccessManagement.Users
{

	using System.ComponentModel;
	public enum PasswordRequesStatusEnum
	{
		[Description("New Request")]
		NewRequest = 0,
		[Description("Reset Successful")]
		ResetSuccessful = 1,
		[Description("Reset Expired")]
		ResetExpired = -1
	}
}
