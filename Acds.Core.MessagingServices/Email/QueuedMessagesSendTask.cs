using Acds.Core.TaskManager.Tasks;

namespace Acds.Core.MessagingServices.Email
{
	/// <summary>
	/// Represents a task for sending queued message 
	/// </summary>
	public partial class QueuedMessagesSendTask : ITask
	{
		#region Fields
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(QueuedMessagesSendTask));
		private readonly IEmailSender _emailSender;
		private readonly IQueuedEmailService _queuedEmailService;
		private readonly IEmailAccountService _emailAccountService;
		#endregion

		#region Ctor

		public QueuedMessagesSendTask(IEmailSender emailSender, IEmailAccountService emailAccountService, IQueuedEmailService queuedEmailService)

		{
			_emailSender = emailSender;
			//   _logger = logger;
			_queuedEmailService = queuedEmailService;
			_emailAccountService = emailAccountService;

			if (Log.IsDebugEnabled) Log.Debug("Queued Message Job fired!");
		}

		#endregion

		#region Methods

		/// <summary
		/// Executes a task
		/// </summary>
		public virtual async Task ExecuteAsync(CancellationToken cancellationToken)
		{

			try
			{
				if (Log.IsDebugEnabled) Log.Debug("Executing Queued Message Job...");
				var maxTries = 3;
				var queuedEmails = _queuedEmailService.SearchEmails(null, null, null, null,
					true, true, maxTries, false, 0, 1000);
				if (Log.IsDebugEnabled) Log.Debug(string.Format("Queued Message Count ::: {0}", queuedEmails.Count));
				foreach (var queuedEmail in queuedEmails)
				{
					var bcc = string.IsNullOrWhiteSpace(queuedEmail.Bcc)
								? null
								: queuedEmail.Bcc.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					var cc = string.IsNullOrWhiteSpace(queuedEmail.CC)
								? null
								: queuedEmail.CC.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

					var tos = string.IsNullOrWhiteSpace(queuedEmail.To)
						  ? null
						  : queuedEmail.To.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);


					try
					{
						var emailAcct = _emailAccountService.GetEmailAccountById(queuedEmail.EmailAccountId);

						await _emailSender.SendEmailAsync(emailAcct,
							queuedEmail.Subject,
							queuedEmail.Body,
							queuedEmail.From,
							queuedEmail.FromName,
							queuedEmail.To,
							queuedEmail.ToName,
							queuedEmail.ReplyTo,
							queuedEmail.ReplyToName,
							bcc,
							cc,
							queuedEmail.AttachmentFilePath, null,
							queuedEmail.AttachedDownloadId,
						   null);

						queuedEmail.SentOnUtc = DateTime.UtcNow;
						queuedEmail.Status = 1;
						_queuedEmailService.UpdateQueuedEmail(queuedEmail);
						if (Log.IsErrorEnabled) Log.Debug(string.Format("Queued Message Success "));

					}
					catch (Exception exc)
					{
						if (Log.IsErrorEnabled) Log.Debug(string.Format("Queued Message Error ::: {0}", exc.Message));
						// _logger.Error($"Error sending e-mail. {exc.Message}", exc);
						queuedEmail.SentTries = queuedEmail.SentTries + 1;
					}
					finally
					{

						_queuedEmailService.UpdateQueuedEmail(queuedEmail);
					}
				}
			}
			catch (Exception ex)
			{
				if (Log.IsDebugEnabled) Log.Error("Error occurred while executing Queued Message Job!", ex);

			}
		}

		#endregion
	}
}