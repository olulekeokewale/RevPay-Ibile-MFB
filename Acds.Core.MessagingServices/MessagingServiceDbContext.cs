

using Acds.Core.MessagingServices.Email;
using Acds.Core.MessagingServices.Messages;
using Acds.Core.MessagingServices.Sms;
using Microsoft.EntityFrameworkCore;


namespace Acds.Core.MessagingServices
{
	/// <summary>
	/// Database context
	/// </summary>
	public class MessagingServiceDbContext : DbContext
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(MessagingServiceDbContext));

		/// <summary>
		/// Constructor
		/// </summary>


		public MessagingServiceDbContext(DbContextOptions<MessagingServiceDbContext> options)
		: base(options)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created MessagingServiceDbContext");

		}

		public DbSet<EmailAccount> EmailAccounts { get; set; }
		public DbSet<QueuedEmail> QueuedEmails { get; set; }
		public DbSet<MessageTemplate> MessageTemplates { get; set; }
		//public DbSet<MessageTemplatesSetting> MessageTemplatesSettings { get; set; }

		//MessageTemplate

		//SmsTemplate
		public DbSet<QueuedSms> QueuedSmss { get; set; }
		public DbSet<SmsTemplate> SmsTemplates { get; set; }
		public DbSet<SmsAccount> SmsAccounts { get; set; }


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
