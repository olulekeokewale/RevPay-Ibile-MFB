namespace Acds.Core.AuditManagement.Audit
{
	public class AuditLogService : IAuditLogService
	{
		#region Fields

		protected readonly IAuditLogRepository _auditLogRepository;
		private readonly AuditDbContext _dbContext;
		#endregion

		#region Ctor

		public AuditLogService(IAuditLogRepository auditLogRepository, AuditDbContext dbContext)
		{
			_auditLogRepository = auditLogRepository;
			_dbContext = dbContext;
		}


		#endregion

		#region Methods
		public bool AuditLogExists(AuditLog auditLog, long tenantId = 0)
		{
			throw new NotImplementedException();
		}

		public Task<bool> AuditLogExistsAsync(AuditLog auditLog, long tenantId = 0)
		{
			throw new NotImplementedException();
		}

		public void DeleteAuditLog(AuditLog auditLog)
		{
			throw new NotImplementedException();
		}

		public Task DeleteAuditLogAsync(AuditLog auditLog)
		{
			throw new NotImplementedException();
		}

		public Task DeleteAuditLogsAsync(IList<AuditLog> auditLogs)
		{
			throw new NotImplementedException();
		}

		public IList<AuditLog> GetAllAuditLogs()
		{
			return _auditLogRepository.TableNoTracking.ToList();
		}

		public async Task<IList<AuditLog>> GetAllAuditLogsAsync()
		{

			return await _auditLogRepository.TableNoTracking.ToListAsync();

		}

		public AuditLog GetAuditLog(string key, long tenantId = 0, bool loadSharedValueIfNotFound = false)
		{
			throw new NotImplementedException();
		}

		public Task<AuditLog> GetAuditLogAsync(string key, long tenantId = 0, bool loadSharedValueIfNotFound = false)
		{
			throw new NotImplementedException();
		}

		public AuditLog GetAuditLogById(long auditLogId)
		{
			throw new NotImplementedException();
		}

		public async Task<AuditLog> GetAuditLogByIdAsync(long auditLogId)
		{
			return await _auditLogRepository.TableNoTracking.Where(a => a.Id == auditLogId).FirstOrDefaultAsync();
		}

		public Task<IList<AuditLog>> LoadAuditLog(long tenantId = 0)
		{
			throw new NotImplementedException();
		}

		public Task<IList<AuditLog>> LoadAuditLogAsync(long tenantId = 0)
		{
			throw new NotImplementedException();
		}

		public void SaveAuditLog(AuditLog auditLog, long tenantId = 0)
		{
			if (tenantId != 0)
			{
				auditLog.TenantId = tenantId;
			}
			if (auditLog == null)
			{
				throw new ArgumentNullException(nameof(auditLog), "Audit log cannot be null.");
			}

			try
			{

				_auditLogRepository.Add(auditLog);
				_dbContext.SaveChanges();

			}
			catch (Exception ex)
			{
				// Handle exceptions
				Console.WriteLine($"Error saving audit log: {ex.Message}");
				throw;
			}

		}

		public async Task SaveAuditLogAsync(AuditLog auditLog, long tenantId = 0)
		{
			if (tenantId != 0)
			{
				auditLog.TenantId = tenantId;
			}
			if (auditLog == null)
			{
				throw new ArgumentNullException(nameof(auditLog), "Audit log cannot be null.");
			}

			try
			{

				_auditLogRepository.Add(auditLog);
				await _dbContext.SaveChangesAsync();

			}
			catch (Exception ex)
			{
				// Handle exceptions
				Console.WriteLine($"Error saving audit log: {ex.Message}");
				throw;
			}

		}

		#endregion

	}
}
