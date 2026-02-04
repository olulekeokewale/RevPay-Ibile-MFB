using Acds.Core.AccessManagement.Users;

namespace Acds.Core.AccessManagement.Workflows
{
	public interface IUserMgmtFlows
	{

		/// <summary>
		/// Sends password recovery message to a User
		/// </summary>
		/// <param name="User">User instance</param>
		/// <param name="Url">url parameter</param>
		/// <param name="languageId">Message language identifier</param>
		/// <returns>Queued email identifier</returns>
		IList<long>  SendUserPasswordRecoveryMessage(User user, string url, int languageId);
		/// <summary>
		/// Sends password recovery message to a User
		/// </summary>
		/// <param name="User">User instance</param>
		/// <param name="token">token parameter</param>
		/// <param name="languageId">Message language identifier</param>
		/// <returns>Queued email identifier</returns>
		Task<IList<Int64>> SendUserPasswordRecoverySms(User user, string token, int languageId);
		/// <summary>
		/// Sends password recovery message to a User
		/// </summary>
		/// <param name="User">User instance</param>
		/// <param name="languageId">Message language identifier</param>
		/// <returns>Queued email identifier</returns>
		IList<Int64> SendUserActivationEmailMessage(User user, string activationUrl, string userRole, string branchName, string tellerID, int languageId);
	}
}
