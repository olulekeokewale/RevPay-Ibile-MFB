using Acds.Core.Data;


namespace Acds.Core.AuditManagement.Audit
{
	internal class AuditLogRepository : Repository<AuditLog, Int64>, IAuditLogRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(AuditLogRepository));

		public AuditLogRepository(AuditDbContext context)
			: base(context, context.AuditLogs)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created AuditLogRepository");
		}


	}
}