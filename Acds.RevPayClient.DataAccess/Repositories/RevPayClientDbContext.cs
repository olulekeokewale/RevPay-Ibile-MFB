
using Acds.Core.AccessManagement.Users;
using Acds.Core.Persistence;
using Acds.RevPayClient.Domain.BusinessObjects.Bills;
using Acds.RevPayClient.Domain.BusinessObjects.Branches;
using Acds.RevPayClient.Domain.BusinessObjects.Collections;
using Acds.RevPayClient.Domain.BusinessObjects.EbsRcm;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Microsoft.EntityFrameworkCore;

namespace Acds.RevPayClient.DataAccess.Repositories
{
	/// <summary>
	/// Database context
	/// </summary>
	public class RevPayClientDbContext : DbContext, IUnitOfWork
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(RevPayClientDbContext));

		/// <summary>
		/// Constructor
		/// </summary>
		public RevPayClientDbContext ( DbContextOptions<RevPayClientDbContext> options )
		: base(options)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created RevPayClientDbContext");
		}

		public DbSet<Bill> Bills { get; set; }
		public DbSet<BillType> BillTypes { get; set; }
		public DbSet<Agency> Agencies { get; set; }
		public DbSet<Revenue> Revenues { get; set; }

		public DbSet<Transaction> Transactions { get; set; }
		public DbSet<DailyTransaction> DailyTransactions { get; set; }
		public DbSet<InterBank> InterBanks { get; set; }
		public DbSet<Receipt> Receipts { get; set; }
		//Sweeps
		public DbSet<Account> Accounts { get; set; }
		public DbSet<Sweep> Sweeps { get; set; }
		public DbSet<Branch> Branches { get; set; }
		public DbSet<BranchUser> BranchUsers { get; set; }


		public DbSet<User> Users { get; set; }
		public DbSet<UserRole> UserRoles { get; set; }
		public DbSet<UserActivation> UserActivation { get; set; }
		public DbSet<UserProfile> UserProfiles { get; set; }
		public DbSet<UserPassword> UserPassword { get; set; }
		public DbSet<UserPasswordChangeRequest> UserPasswordChangeRequests { get; set; }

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
