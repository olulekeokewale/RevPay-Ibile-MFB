using Acds.Core.AccessManagement.Users;

namespace Acds.Core.Workflows.UserMgmt
{
	public interface IUserMgmtWorkflowServices
	{

		/// <summary>
		/// Sends password recovery message to a User
		/// </summary>
		/// <param name="User">user instance</param>
		/// <param name="languageId">Message language identifier</param>
		/// <returns>Queued email identifier</returns>
		IList<Int64> SendUserPasswordRecoveryMessage(User user, int languageId);
		/// <summary>
		/// Sends password recovery message to a User
		/// </summary>
		/// <param name="User">user instance</param>
		/// <param name="url">hyperlink identifier</param>
		/// <param name="languageId">Message language identifier</param>
		/// <returns>Queued email identifier</returns>
		IList<Int64> SendUserPasswordRecoveryMessage(User user, string url, int languageId);
	}
}
