using Acds.Core.AccessManagement.Services;
using Acds.Core.AccessManagement.Users;
using Acds.Core.Applications.Services;
using Acds.Core.MessagingServices.Email;
using Acds.Core.MessagingServices.Messages;
using Acds.Core.MessagingServices.Services;
using Acds.Core.MessagingServices.Sms;
using Acds.Core.MessagingServices.Tokens;
using log4net;

namespace Acds.Core.AccessManagement.Workflows
{
	public class UserMgmtFlows : WorkflowMsgServiceBase, IUserMgmtFlows
	{
		#region Fields
		private static readonly ILog Log = LogManager.GetLogger(typeof(WorkflowMsgServiceBase));
		protected readonly IEmailAccountService _emailAccountService;
		protected readonly IUserService _userService;
		protected readonly IQueuedEmailService _queuedEmailService;
		protected readonly IQueuedSmsService _queuedSmsService;
		protected readonly IApplicationServices _applicationServices;
		protected readonly ITokenizer _tokenizer;
		protected readonly IMessageTemplateService _messageTemplateService;
		protected readonly IUserTokenProvider _userTokenProvider;
		protected readonly IAppTokenProvider _appTokenProvider;

		#endregion

		public UserMgmtFlows(
				IUserTokenProvider userTokenProvider,
				IAppTokenProvider appTokenProvider,
			   IEmailAccountService emailAccountService,
			   IUserService userService,
			   IQueuedEmailService queuedEmailService,
			   IApplicationServices applicationServices,
			   ITokenizer tokenizer,
			   IMessageTemplateService messageTemplateService
			)
			: base(emailAccountService, queuedEmailService, applicationServices, tokenizer, messageTemplateService)
		{
			_emailAccountService = emailAccountService;
			_userService = userService;
			_queuedEmailService = queuedEmailService;
			_applicationServices = applicationServices;
			_tokenizer = tokenizer;
			_messageTemplateService = messageTemplateService;
			_userTokenProvider = userTokenProvider;
			_appTokenProvider = appTokenProvider;
		}




		public IList<Int64> SendUserActivationEmailMessage(User user, string activationUrl, string userRole, string branchName, string tellerID, int languageId)
		{
			if (user == null)
				throw new ArgumentNullException(nameof(user));

			languageId = EnsureLanguageIsActive(languageId);

			var messageTemplates = GetActiveMessageTemplates(MessageTemplateSystemNames.UserEmailValidationMessage).Result;
			if (!messageTemplates.Any())
				return new List<Int64>();

			//tokens
			var commonTokens = new List<Token>();

			return messageTemplates.Select(messageTemplate =>
			{
				//email account
				var emailAccount = GetEmailAccountOfMessageTemplate(messageTemplate, languageId);

				var commonTokens = new List<Token>();
				_userTokenProvider.AddUserTokens(commonTokens, user, userRole, branchName, tellerID);
				_userTokenProvider.AddAccountActivationTokens(commonTokens, activationUrl);
				var application = _applicationServices.GetDefaultApplication();
				_appTokenProvider.AddApplicationInfoTokens(commonTokens, application.AplicationName, application.BaseUrl, application.SupportEmail, application.SupportPhoneNo);

				var tokens = new List<Token>(commonTokens);


				var toEmail = user.Email;
				var toName = _userService.GetUserFullName(user);

				return SendEmailNotification(messageTemplate, emailAccount, tokens, toEmail, toName).Result;
			}).ToList();
		}

		 

		public   IList<long>  SendUserPasswordRecoveryMessage(User user, string url, int languageId)
		{
			if (user == null)
				throw new ArgumentNullException(nameof(user));

			// Ensure language is active
			languageId = EnsureLanguageIsActive(languageId);

            // Get active message templates
            var messageTemplates = GetActiveMessageTemplates(MessageTemplateSystemNames.UserPasswordRecoveryMessage).Result;
            if (!messageTemplates.Any())
                return new List<Int64>();

            //messageTemplates = await GetActiveMessageTemplates(MessageTemplateSystemNames.UserPasswordRecoveryMessage);
            //if (!messageTemplates.Any())
            //	return new List<long>();

            //tokens
            var commonTokens = new List<Token>();

            // Prepare a list of tasks using a lambda expression
            
			//// Execute all tasks in parallel and wait for completion
			//var results = await Task.WhenAll(tasks);

			//// Return results as a list
		

            return messageTemplates.Select(messageTemplate =>
            {
                //email account
                var emailAccount = GetEmailAccountOfMessageTemplate(messageTemplate, languageId);

                var commonTokens = new List<Token>();
                _userTokenProvider.AddUserTokens(commonTokens, user);
                _userTokenProvider.AddPasswordRecoveryTokens(commonTokens, url);
                var application = _applicationServices.GetDefaultApplication();
                _appTokenProvider.AddApplicationInfoTokens(commonTokens, application.AplicationName, application.BaseUrl, application.SupportEmail, application.SupportPhoneNo);

                var tokens = new List<Token>(commonTokens);


                var toEmail = user.Email;
                var toName = _userService.GetUserFullName(user);

                return SendEmailNotification(messageTemplate, emailAccount, tokens, toEmail, toName).Result;
            }).ToList();


        }

        public async Task<IList<long>> SendUserPasswordRecoverySms(User user, string token, int languageId)
		{
			throw new NotImplementedException();
		}

	}
}
