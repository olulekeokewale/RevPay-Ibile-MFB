namespace Acds.Core.MessagingServices.Sms
{
	using Acds.Core.Data;
	using Acds.Core.MessagingServices.Email;
	using System;

	internal class EmailAccountRepository : Repository<EmailAccount, Int64>, IEmailAccountRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(EmailAccount));

		public EmailAccountRepository(MessagingServiceDbContext context)
			: base(context, context.EmailAccounts)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created EmailAccountRepository");
		}

	}

}
