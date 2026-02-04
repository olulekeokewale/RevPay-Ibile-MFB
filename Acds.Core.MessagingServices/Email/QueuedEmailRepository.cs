namespace Acds.Core.MessagingServices.Sms
{
	using Acds.Core.Data;
	using Acds.Core.MessagingServices.Email;
	using System;

	internal class QueuedEmailRepository : Repository<QueuedEmail, Int64>, IQueuedEmailRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(QueuedSmsRepository));

		public QueuedEmailRepository(MessagingServiceDbContext context)
			: base(context, context.QueuedEmails)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created QueuedEmailRepository");
		}

	}

}
