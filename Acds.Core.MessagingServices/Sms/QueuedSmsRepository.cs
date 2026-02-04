namespace Acds.Core.MessagingServices.Sms
{
	using Acds.Core.Data;
	using System;

	internal class QueuedSmsRepository : Repository<QueuedSms, Int64>, IQueuedSmsRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(QueuedSmsRepository));

		public QueuedSmsRepository(MessagingServiceDbContext context)
			: base(context, context.QueuedSmss)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created QueuedSmsRepository");
		}

	}

}
