
using Acds.Core.Applications.Services;
using Acds.Core.MessagingServices.Email;
using Acds.Core.MessagingServices.Messages;
using Acds.Core.MessagingServices.Sms;
using Acds.Core.MessagingServices.Tokens;
using log4net;

namespace Acds.Core.MessagingServices.Services
{
	public abstract class WorkflowMsgServiceBase
	{
		#region Fields
		private static readonly ILog Log = LogManager.GetLogger(typeof(WorkflowMsgServiceBase));
		protected readonly IEmailAccountService _emailAccountService;

		protected readonly IQueuedEmailService _queuedEmailService;
		protected readonly IQueuedSmsService _queuedSmsService;
		protected readonly IApplicationServices _applicationServices;
		protected readonly ITokenizer _tokenizer;
		protected readonly IMessageTemplateService _messageTemplateService;
		#endregion

		protected WorkflowMsgServiceBase(
			IEmailAccountService emailAccountService,
			IQueuedEmailService queuedEmailService,
			IApplicationServices applicationServices,
			ITokenizer tokenizer,
			IMessageTemplateService messageTemplateService)
		{
			_emailAccountService = emailAccountService;
			_queuedEmailService = queuedEmailService;
			_applicationServices = applicationServices;
			_tokenizer = tokenizer;
			_messageTemplateService = messageTemplateService;
		}


		#region Utilities

		/// <summary>
		/// Get active message templates by the name
		/// </summary>
		/// <param name="messageTemplateName">Message template name</param> 
		/// <returns>List of message templates</returns>
		protected virtual async Task<IList<MessageTemplate>> GetActiveMessageTemplates(string messageTemplateName)
		{
			//get message templates by the name
			if (Log.IsDebugEnabled) Log.Debug(string.Format("Getting Message Template by Name {0}", messageTemplateName));

			var messageTemplates = await _messageTemplateService.GetMessageTemplatesByName(messageTemplateName);

			//no template found
			if (!messageTemplates?.Any() ?? true)
			{
				if (Log.IsDebugEnabled) Log.Debug(string.Format("Message Template by Name {0} not found!", messageTemplateName));
				return new List<MessageTemplate>();

			}


			//filter active templates
			messageTemplates = messageTemplates.Where(messageTemplate => messageTemplate.IsActive).ToList();
			if (Log.IsDebugEnabled) Log.Debug(string.Format("Message Template by Name {0} found! Count ::: {1}", messageTemplateName, messageTemplates.Count.ToString()));

			return messageTemplates;
		}


		/// <summary>
		/// Get EmailAccount to use with a message templates
		/// </summary>
		/// <param name="messageTemplate">Message template</param>
		/// <param name="languageId">Language identifier</param>
		/// <returns>EmailAccount</returns>
		protected virtual EmailAccount GetEmailAccountOfMessageTemplate(MessageTemplate messageTemplate, int languageId)
		{

			var emailAccountId = messageTemplate.EmailAccountId;
			if (Log.IsDebugEnabled) Log.Debug(string.Format("Getting E-Mail Template by Name {0} ", emailAccountId));

			//some 0 validation (for localizable "Email account" dropdownlist which saves 0 if "Standard" value is chosen)
			if (emailAccountId == 0)
				emailAccountId = messageTemplate.EmailAccountId;

			var emailAccount = _emailAccountService.GetEmailAccountById(emailAccountId);

			if (emailAccount != null)
			{
				if (Log.IsDebugEnabled) Log.Debug(string.Format("Getting E-Mail Account found ::: {0} ", emailAccount.FriendlyName));

			}

			return emailAccount;
		}


		/// <summary>
		/// Ensure language is active
		/// </summary>
		/// <param name="languageId">Language identifier</param>
		/// <param name="storeId">Store identifier</param>
		/// <returns>Return a value language identifier</returns>
		protected virtual int EnsureLanguageIsActive(int languageId)
		{

			return 1;
		}

		#endregion

		public virtual async Task<long> SendEmailNotification(
			MessageTemplate messageTemplate, EmailAccount emailAccount, IEnumerable<Token> tokens, string toEmailAddress, string toName, string attachmentFilePath = null, string attachmentFileName = null, string replyToEmailAddress = null, string replyToName = null, string fromEmail = null, string fromName = null, string subject = null)
		{
			if (messageTemplate == null)
				throw new ArgumentNullException(nameof(messageTemplate));

			if (emailAccount == null)
				throw new ArgumentNullException(nameof(emailAccount));

			Log.Info($"Sending email to {toEmailAddress} with subject: {subject}");

			// Retrieve localized message template data
			var bcc = messageTemplate.BccEmailAddresses;
			if (string.IsNullOrEmpty(subject))
				subject = messageTemplate.Subject;
			var body = messageTemplate.Body;

			// Replace subject and body tokens 
			var subjectReplaced = _tokenizer.Replace(subject, tokens, false);
			var bodyReplaced = _tokenizer.Replace(body, tokens, true);

			// Limit name length
			toName = CommonHelper.CommonHelper.EnsureMaximumLength(toName, 300);

			var email = new QueuedEmail((int)QueuedEmailPriority.High, !string.IsNullOrEmpty(fromEmail) ? fromEmail : emailAccount.Email, !string.IsNullOrEmpty(fromName) ? fromName : emailAccount.DisplayName, toEmailAddress, toName,
				replyToEmailAddress, replyToName, string.Empty, bcc, subjectReplaced, bodyReplaced, attachmentFilePath,
				attachmentFileName, messageTemplate.AttachedDownloadId, emailAccount.Id, !messageTemplate.DelayBeforeSend.HasValue ? null
					: DateTime.UtcNow + TimeSpan.FromHours(messageTemplate.DelayPeriod.ToHours(messageTemplate.DelayBeforeSend.Value))
			);

			await _queuedEmailService.InsertQueuedEmailAsync(email);
			Log.Info($"Email queued successfully with ID: {email.Id}");

			return email.Id;
		}

		public virtual long SendSmsNotification(
		 SmsTemplate smsTemplate,
		 SmsAccount smsAccount,
		 int languageId,
		 IEnumerable<Token> tokens,
		 string toPhone,
		 string toName,
		 string fromPhone = null,
		 string fromName = null,
		 string subject = null)
		{
			if (smsTemplate == null)
				throw new ArgumentNullException(nameof(smsTemplate));

			if (smsAccount == null)
				throw new ArgumentNullException(nameof(smsAccount));

			Log.Info($"Sending SMS to {toPhone} with subject: {subject}");

			// Retrieve localized message template data
			if (string.IsNullOrEmpty(subject))
				subject = smsTemplate.Subject;
			var body = smsTemplate.Body;

			// Replace subject and body tokens 
			var subjectReplaced = _tokenizer.Replace(subject, tokens, false);
			var bodyReplaced = _tokenizer.Replace(body, tokens, true);

			// Limit name length
			toName = CommonHelper.CommonHelper.EnsureMaximumLength(toName, 300);

			var sms = new QueuedSms
			{
				Priority = (int)QueuedEmailPriority.High,
				From = !string.IsNullOrEmpty(fromPhone) ? fromPhone : smsAccount.SmsGateway,
				FromName = !string.IsNullOrEmpty(fromName) ? fromName : smsAccount.DisplayName,
				ToNumber = toPhone,
				ToName = toName,
				Body = bodyReplaced,
				Created = DateTime.UtcNow,
				Updated = DateTime.UtcNow,
				SmsAccountId = smsAccount.Id,
				DontSendBeforeDateUtc = !smsTemplate.DelayBeforeSend.HasValue ? null
					: DateTime.UtcNow + TimeSpan.FromHours(smsTemplate.DelayPeriod.ToHours(smsTemplate.DelayBeforeSend.Value))
			};

			_queuedSmsService.InsertQueuedSms(sms);
			Log.Info($"SMS queued successfully with ID: {sms.Id}");
			return sms.Id;
		}
	}
}