namespace Acds.Core.MessagingServices.Messages
{
	/// <summary>
	/// Message template service
	/// </summary>
	public partial interface IMessageTemplateService
	{
		/// <summary>
		/// Delete a message template
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		void DeleteMessageTemplate(MessageTemplate messageTemplate);

		/// <summary>
		/// Inserts a message template
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		void InsertMessageTemplate(MessageTemplate messageTemplate);

		/// <summary>
		/// Updates a message template
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		void UpdateMessageTemplate(MessageTemplate messageTemplate);

		/// <summary>
		/// Gets a message template by identifier
		/// </summary>
		/// <param name="messageTemplateId">Message template identifier</param>
		/// <returns>Message template</returns>
		Task<MessageTemplate> GetMessageTemplateById(int messageTemplateId);

		/// <summary>
		/// Gets message templates by the name
		/// </summary>
		/// <param name="messageTemplateName">Message template name</param>
		/// <param name="storeId">Store identifier; pass null to load all records</param>
		/// <returns>List of message templates</returns>
		Task<IList<MessageTemplate>> GetMessageTemplatesByName(string messageTemplateName);

		/// <summary>
		/// Gets all message templates
		/// </summary>
		/// <param name="tenantId">tenant identifier; pass 0 to load all records</param>
		/// <returns>Message template list</returns>
		Task<IList<MessageTemplate>> GetAllMessageTemplates(Int64 tenantId = 0);

		/// <summary>
		/// Create a copy of message template with all depended data
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		/// <returns>Message template copy</returns>
		MessageTemplate CopyMessageTemplate(MessageTemplate messageTemplate);
	}
}
