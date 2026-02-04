using Acds.Core.Data;

namespace Acds.Core.AuditManagement.Audit
{
	public interface IAuditLogRepository : IRepository<AuditLog, Int64>
	{
	}
}
