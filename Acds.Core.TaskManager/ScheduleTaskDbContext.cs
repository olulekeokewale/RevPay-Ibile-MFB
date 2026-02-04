using Acds.Core.TaskManager.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Acds.Core.TaskManager
{
	public class ScheduleTaskDbContext : DbContext
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ScheduleTaskDbContext));

		/// <summary>
		/// Constructor
		/// </summary>


		public ScheduleTaskDbContext ( DbContextOptions<ScheduleTaskDbContext> options )
		: base(options)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created ScheduleTaskDbContext");

		}

		public DbSet<ScheduleTask> ScheduleTasks { get; set; }


		public void Save ()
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
