
using Acds.Core.Data;

namespace Acds.Core.MessagingServices.Messages
{

	internal class MessageTemplateRepository : Repository<MessageTemplate, int>, IMessageTemplateRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(MessageTemplateRepository));

		public MessageTemplateRepository(MessagingServiceDbContext context)
			: base(context, context.MessageTemplates)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created MessageTemplateRepository");
		}

	}
}
