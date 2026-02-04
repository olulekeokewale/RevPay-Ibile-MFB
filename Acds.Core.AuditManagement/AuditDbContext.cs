

using Acds.Core.AuditManagement.Audit;
using Microsoft.EntityFrameworkCore;

namespace Acds.Core.AuditManagement
{
	/// <summary>
	/// Database context
	/// </summary>
	public class AuditDbContext : DbContext
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(AuditDbContext));

		/// <summary>
		/// Constructor
		/// </summary>


		public AuditDbContext(DbContextOptions<AuditDbContext> options)
		: base(options)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created AuditDbContext");

		}

		public DbSet<AuditLog> AuditLogs { get; set; }


		public void Save()
		{

			try
			{
				// Attempt to save changes
				SaveChanges();
			}
			catch (DbUpdateException ex)
			{
				// Handle DbUpdateException
				foreach (var entry in ex.Entries)
				{
					// Handle specific entries, if needed
					//Trace.TraceInformation("Property: {0} Error: {1}", entry., validationError.ErrorMessage);
				}
			}
		}


	}
}
