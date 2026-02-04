

namespace Acds.Core.AuditManagement.Audit
{
	/// <summary>
	/// AuditLog service interface
	/// </summary>
	public partial interface IAuditLogService
	{
		/// <summary>
		/// Gets a AuditLog by identifier
		/// </summary>
		/// <param name="AuditLogId">AuditLog identifier</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the AuditLog
		/// </returns>
		Task<AuditLog> GetAuditLogByIdAsync(Int64 auditLogId);

		/// <summary>
		/// Gets a AuditLog by identifier
		/// </summary>
		/// <param name="AuditLogId">AuditLog identifier</param>
		/// <returns>
		/// The AuditLog
		/// </returns>
		AuditLog GetAuditLogById(Int64 auditLogId);

		/// <summary>
		/// Deletes a AuditLog
		/// </summary>
		/// <param name="AuditLog">AuditLog</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task DeleteAuditLogAsync(AuditLog auditLog);

		/// <summary>
		/// Deletes a AuditLog
		/// </summary>
		/// <param name="AuditLog">AuditLog</param>
		void DeleteAuditLog(AuditLog auditLog);

		/// <summary>
		/// Deletes AuditLogs
		/// </summary>
		/// <param name="AuditLogs">AuditLogs</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task DeleteAuditLogsAsync(IList<AuditLog> auditLogs);

		/// <summary>
		/// Get AuditLog by key
		/// </summary>
		/// <param name="key">Key</param>
		/// <param name="tenantId">tenant identifier</param>
		/// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all tenants) value should be loaded if a value specific for a certain is not found</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the AuditLog
		/// </returns>
		Task<AuditLog> GetAuditLogAsync(string key, Int64 tenantId = 0, bool loadSharedValueIfNotFound = false);

		/// <summary>
		/// Get AuditLog by key
		/// </summary>
		/// <param name="key">Key</param>
		/// <param name="tenantId">tenant identifier</param>
		/// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all tenants) value should be loaded if a value specific for a certain is not found</param>
		/// <returns>
		/// The AuditLog
		/// </returns>
		AuditLog GetAuditLog(string key, Int64 tenantId = 0, bool loadSharedValueIfNotFound = false);



		/// <summary>
		/// Gets all AuditLogs
		/// </summary>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the AuditLogs
		/// </returns>
		Task<IList<AuditLog>> GetAllAuditLogsAsync();

		/// <summary>
		/// Gets all AuditLogs
		/// </summary>
		/// <returns>
		/// AuditLogs
		/// </returns>
		IList<AuditLog> GetAllAuditLogs();

		/// <summary>
		/// Determines whether a AuditLog exists
		/// </summary>
		/// <typeparam name="T">Entity type</typeparam>
		/// <typeparam name="TPropType">Property type</typeparam>
		/// <param name="AuditLogs">AuditLogs</param>
		/// <param name="keySelector">Key selector</param>
		/// <param name="tenantId">tenant identifier</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the true -AuditLog exists; false - does not exist
		/// </returns>
		Task<bool> AuditLogExistsAsync(AuditLog auditLog, Int64 tenantId = 0);

		/// <summary>
		/// Determines whether a AuditLog exists
		/// </summary>
		/// <typeparam name="T">Entity type</typeparam>
		/// <typeparam name="TPropType">Property type</typeparam>
		/// <param name="AuditLogs">AuditLogs</param>
		/// <param name="keySelector">Key selector</param>
		/// <param name="tenantId">tenant identifier</param>
		/// <returns>
		/// The true -AuditLog exists; false - does not exist
		/// </returns>
		bool AuditLogExists(AuditLog auditLog, Int64 tenantId = 0);

		/// <summary>
		/// Load AuditLogs
		/// </summary>
		/// <typeparam name="T">Type</typeparam>
		/// <param name="tenantId">tenant identifier for which AuditLogs should be loaded</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task<IList<AuditLog>> LoadAuditLogAsync(Int64 tenantId = 0);

		/// <summary>
		/// Load AuditLogs
		/// </summary>
		/// <typeparam name="T">Type</typeparam>
		/// <param name="tenantId">tenant identifier for which AuditLogs should be loaded</param>
		/// <returns>AuditLogs</returns>
		Task<IList<AuditLog>> LoadAuditLog(Int64 tenantId = 0);


		/// <summary>
		/// Save AuditLogs object
		/// </summary>
		/// <typeparam name="T">Type</typeparam>
		/// <param name="tenantId">tenant identifier</param>
		/// <param name="AuditLogs">AuditLog instance</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task SaveAuditLogAsync(AuditLog auditLog, Int64 tenantId = 0);

		/// <summary>
		/// Save AuditLogs object
		/// </summary>
		/// <typeparam name="T">Type</typeparam>
		/// <param name="tenantId">tenant identifier</param>
		/// <param name="AuditLogs">AuditLog instance</param>
		void SaveAuditLog(AuditLog auditLog, Int64 tenantId = 0);


	}
}