

using Acds.Core.SettingsManagement.Settings;
using Microsoft.EntityFrameworkCore;

namespace Acds.Core.SettingsManagement
{
	/// <summary>
	/// Database context
	/// </summary>
	public class SettingsDbContext : DbContext
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(SettingsDbContext));

		/// <summary>
		/// Constructor
		/// </summary>


		public SettingsDbContext(DbContextOptions<SettingsDbContext> options)
		: base(options)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created SettingsDbContext");

		}

		public DbSet<Setting> Settings { get; set; }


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
