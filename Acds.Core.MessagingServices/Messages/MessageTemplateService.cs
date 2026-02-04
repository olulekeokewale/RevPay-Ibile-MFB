namespace Acds.Core.MessagingServices.Messages
{
	/// <summary>
	/// Message template service
	/// </summary>
	public partial class MessageTemplateService : IMessageTemplateService
	{
		#region Fields



		private readonly IMessageTemplateRepository _messageTemplateRepository;
		private readonly string _entityName;

		#endregion

		#region Ctor

		public MessageTemplateService(IMessageTemplateRepository messageTemplateRepository)
		{


			this._messageTemplateRepository = messageTemplateRepository;
			this._entityName = typeof(MessageTemplate).Name;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Delete a message template
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		public virtual void DeleteMessageTemplate(MessageTemplate messageTemplate)
		{
			if (messageTemplate == null)
				throw new ArgumentNullException(nameof(messageTemplate));

			_messageTemplateRepository.Delete(messageTemplate);

			// _cacheManager.RemoveByPattern(IbileHubMessageDefaults.MessageTemplatesPatternCacheKey);

			//event notification
			// _eventPublisher.EntityDeleted(messageTemplate);
		}

		/// <summary>
		/// Inserts a message template
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		public virtual void InsertMessageTemplate(MessageTemplate messageTemplate)
		{
			if (messageTemplate == null)
				throw new ArgumentNullException(nameof(messageTemplate));

			_messageTemplateRepository.Add(messageTemplate);


		}

		/// <summary>
		/// Updates a message template
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		public virtual void UpdateMessageTemplate(MessageTemplate messageTemplate)
		{
			if (messageTemplate == null)
				throw new ArgumentNullException(nameof(messageTemplate));

			_messageTemplateRepository.UpdateAsync(messageTemplate);

			//  _cacheManager.RemoveByPattern(IbileHubMessageDefaults.MessageTemplatesPatternCacheKey);

			//event notification
			// _eventPublisher.EntityUpdated(messageTemplate);
		}

		/// <summary>
		/// Gets a message template
		/// </summary>
		/// <param name="messageTemplateId">Message template identifier</param>
		/// <returns>Message template</returns>
		public virtual async Task<MessageTemplate> GetMessageTemplateById(int messageTemplateId)
		{
			if (messageTemplateId == 0)
				return null;

			return _messageTemplateRepository.Find(m => m.Id == messageTemplateId);
		}

		/// <summary>
		/// Gets message templates by the name
		/// </summary>
		/// <param name="messageTemplateName">Message template name</param>
		/// <param name="storeId">Store identifier; pass null to load all records</param>
		/// <returns>List of message templates</returns>
		public virtual async Task<IList<MessageTemplate>> GetMessageTemplatesByName(string messageTemplateName)
		{
			if (string.IsNullOrWhiteSpace(messageTemplateName))
				throw new ArgumentException(nameof(messageTemplateName));
			try
			{
				var msgqry = from mt in _messageTemplateRepository.TableNoTracking
							 where mt.Name.ToUpper().Trim().Equals( messageTemplateName.ToUpper().Trim())
							 orderby mt.Id
							 select mt;



				//var user = await query.FirstOrDefaultAsync();

                return await msgqry.ToListAsync();
				//return await _messageTemplateRepository.TableNoTracking
				//  .Where(mt => mt.Name.ToUpper().Trim() == (messageTemplateName.ToUpper().Trim()))
				//  .OrderBy(messageTemplate => messageTemplate.Id).ToListAsync();
			}
			catch (Exception ex)
			{
				return null;
			}



		}

		/// <summary>
		/// Gets all message templates
		/// </summary>
		/// <param name="tenantId">Tenant identifier; pass 0 to load all records</param>
		/// <returns>Message template list</returns>
		public virtual async Task<IList<MessageTemplate>> GetAllMessageTemplates(Int64 tenantId = 0)
		{

			return await _messageTemplateRepository.TableNoTracking.OrderBy(mt => mt.Name).ToListAsync();


		}

		/// <summary>
		/// Create a copy of message template with all depended data
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		/// <returns>Message template copy</returns>
		public virtual MessageTemplate CopyMessageTemplate(MessageTemplate messageTemplate)
		{
			if (messageTemplate == null)
				throw new ArgumentNullException(nameof(messageTemplate));

			var mtCopy = new MessageTemplate
			{
				Name = messageTemplate.Name,
				BccEmailAddresses = messageTemplate.BccEmailAddresses,
				Subject = messageTemplate.Subject,
				Body = messageTemplate.Body,
				IsActive = messageTemplate.IsActive,
				AttachedDownloadId = messageTemplate.AttachedDownloadId,
				EmailAccountId = messageTemplate.EmailAccountId,

				DelayBeforeSend = messageTemplate.DelayBeforeSend,
				DelayPeriod = messageTemplate.DelayPeriod
			};

			InsertMessageTemplate(mtCopy);

			// var languages = _languageService.GetAllLanguages(true);

			//localization


			return mtCopy;
		}

		#endregion
	}
}