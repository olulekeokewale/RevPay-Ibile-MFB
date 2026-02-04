

using Acds.Core.AccessManagement.Users;
using Microsoft.EntityFrameworkCore;

namespace Acds.Core.AccessManagement
{
	/// <summary>
	/// Database context
	/// </summary>
	public class AccessMgmtDbContext : DbContext
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(AccessMgmtDbContext));

		/// <summary>
		/// Constructor
		/// </summary>


		public AccessMgmtDbContext(DbContextOptions<AccessMgmtDbContext> options)
		: base(options)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created AccessMgmtDbContext");

		}

		public DbSet<User> Users { get; set; }
		public DbSet<Role> Roles { get; set; }
		public DbSet<UserActivation> UserActivations { get; set; }
		public DbSet<UserPassword> UserPasswords { get; set; }
		public DbSet<UserProfile> UserProfiles { get; set; }
		public DbSet<UserRole> UserRoles { get; set; }
		public DbSet<UserPasswordChangeRequest> UserPasswordChangeRequests { get; set; }

		public DbSet<Permission> Permissions { get; set; }
		public DbSet<Page> Pages { get; set; }
		public DbSet<MenuPermission> MenuPermissions { get; set; }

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
