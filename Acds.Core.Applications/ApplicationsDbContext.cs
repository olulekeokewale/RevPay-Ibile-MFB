

using Acds.Core.Applications.Applications;
using Microsoft.EntityFrameworkCore;


namespace Acds.Core.Applications
{
	/// <summary>
	/// Database context
	/// </summary>
	public class ApplicationsDbContext : DbContext
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ApplicationsDbContext));

		/// <summary>
		/// Constructor
		/// </summary>


		public ApplicationsDbContext(DbContextOptions<ApplicationsDbContext> options)
		: base(options)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created ApplicationsDbContext");

		}

		public DbSet<Menu> Menus { get; set; }
		public DbSet<Application> Applications { get; set; }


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
