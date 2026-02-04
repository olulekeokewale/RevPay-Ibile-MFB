using Acds.Core.Cryptography;
using Acds.Core.Enums;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace Acds.Core.MessagingServices.Email
{
	public class EmailSender : IEmailSender
	{
		private readonly string _apiKey;
		private readonly IEncryptionService _encryptionService;
		public EmailSender(IEncryptionService encryptionService)
		{
			_encryptionService = encryptionService;

		}

		public async Task SendEmailAsync(EmailAccount emailAccount, string subject, string body, string fromAddress, string fromName, string toAddresses, string toName,
			string replyToAddress = null, string replyToName = null, IEnumerable<string> bcc = null, IEnumerable<string> cc = null, string attachmentFilePath = null,
			string attachmentFileName = null, int attachedDownloadId = 0, IDictionary<string, string> headers = null)
		{
			if (string.IsNullOrWhiteSpace(fromAddress))
			{
				throw new ArgumentException("From email cannot be null or empty.", nameof(fromAddress));
			}

			if (toAddresses == null)
			{
				throw new ArgumentException("Recipient email list cannot be null or empty.", nameof(toAddresses));
			}

			var toAddressArray = toAddresses.Split(";");
			var tos = toAddressArray.Select(email => new EmailAddress(email)).ToList();



			IList<EmailAddress> ccs = null;
			IList<EmailAddress> bccs = null;
			if (cc != null) ccs = cc.Select(email => new EmailAddress(email)).ToList();
			if (bcc != null) bccs = bcc.Select(email => new EmailAddress(email)).ToList();



			if (string.IsNullOrWhiteSpace(subject))
			{
				throw new ArgumentException("Subject cannot be null or empty.", nameof(subject));
			}

			if (string.IsNullOrWhiteSpace(body))
			{
				throw new ArgumentException("HTML content cannot be null or empty.", nameof(body));
			}

			var message = new MailMessage
			{
				//from, to, reply to
				From = new MailAddress(fromAddress, fromName)
			};

			//content
			message.Subject = subject;
			message.Body = HttpUtility.HtmlDecode(body);
			message.IsBodyHtml = true;

			message.To.Add(string.Join(";", tos.Select(x => x.Email)));

			if (cc != null) message.CC.Add(string.Join(";", ccs.Select(x => x.Email)));
			if (bcc != null) message.Bcc.Add(string.Join(";", bccs.Select(x => x.Email)));

			//headers
			if (headers != null)
				foreach (var header in headers)
				{
					message.Headers.Add(header.Key, header.Value);
				}


			////another attachment?
			//if (attachedDownloadId > 0)
			//{
			//	var download = _downloadService.GetDownloadById(attachedDownloadId);
			//	if (download != null)
			//	{
			//		//we do not support URLs as attachments
			//		if (!download.UseDownloadUrl)
			//		{
			//			var fileName = !string.IsNullOrWhiteSpace(download.Filename) ? download.Filename : download.Id.ToString();
			//			fileName += download.Extension;

			//			var ms = new MemoryStream(download.DownloadBinary);
			//			var attachment = new Attachment(ms, fileName);
			//			//string contentType = !string.IsNullOrWhiteSpace(download.ContentType) ? download.ContentType : "application/octet-stream";
			//			//var attachment = new Attachment(ms, fileName, contentType);
			//			attachment.ContentDisposition.CreationDate = DateTime.UtcNow;
			//			attachment.ContentDisposition.ModificationDate = DateTime.UtcNow;
			//			attachment.ContentDisposition.ReadDate = DateTime.UtcNow;
			//			message.Attachments.Add(attachment);
			//		}
			//	}
			//}



			var password = emailAccount.Password;

			if (emailAccount.PasswordFormat != (int)PasswordFormatEnum.Clear)
			{
				//un-hash
				password = _encryptionService.DecryptText(password);
			}

			//SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
			//{
			//	Credentials = new NetworkCredential("your-email@gmail.com", "your-app-password"),
			//	EnableSsl = true // Use TLS encryption
			//};

			//send email
			//using (var smtpClient = new SmtpClient(emailAccount.Host, emailAccount.Port))
			//{



			//	smtpClient.EnableSsl = emailAccount.EnableSsl;
			//	smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
			//	smtpClient.UseDefaultCredentials = emailAccount.UseDefaultCredentials;
			//	smtpClient.Credentials = emailAccount.UseDefaultCredentials ?
			//		CredentialCache.DefaultNetworkCredentials :
			//		new NetworkCredential(emailAccount.Username, password);
			//	smtpClient.Timeout = 600000;
			//	// smtpClient.Credentials = new NetworkCredential(emailAccount.Username, password);
			//	smtpClient.Send(message);
			//}

			using (var smtpClient = new SmtpClient(emailAccount.Host, emailAccount.Port))
			{
				smtpClient.EnableSsl = emailAccount.EnableSsl;  // Ensure SSL/TLS is enabled
				smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
				smtpClient.UseDefaultCredentials = false;  // Must be false to use manual credentials
				smtpClient.Credentials = new NetworkCredential(emailAccount.Email, password); // Use App Password
				smtpClient.Timeout = 600000;

				smtpClient.Send(message);
			}


		}


		/// <summary>
		/// Sends an email using SendGrid.
		/// </summary>
		/// <param name="fromEmail">Sender's email address.</param>
		/// <param name="toEmail">Recipient's email address.</param>
		/// <param name="subject">Email subject.</param>
		/// <param name="htmlContent">HTML content of the email.</param>
		/// <param name="plainTextContent">Plain text content of the email (optional).</param>
		/// <returns>A task representing the asynchronous operation.</returns>
		public async Task SendGridEmailAsync(EmailAccount emailAccount, string subject, string body, string fromAddress, string fromName, string toAddresses, string toName, string replyToAddress = null, string replyToName = null, IEnumerable<string> bccEmails = null, IEnumerable<string> cc = null, string attachments = null, int attachedDownloadId = 0, IDictionary<string, string> headers = null)
		{
			if (string.IsNullOrWhiteSpace(fromAddress))
			{
				throw new ArgumentException("From email cannot be null or empty.", nameof(fromAddress));
			}

			if (toAddresses == null)
			{
				throw new ArgumentException("Recipient email list cannot be null or empty.", nameof(toAddresses));
			}

			var toAddressArray = toAddresses.Split(";");
			var tos = toAddressArray.Select(email => new EmailAddress(email)).ToList();

			if (string.IsNullOrWhiteSpace(subject))
			{
				throw new ArgumentException("Subject cannot be null or empty.", nameof(subject));
			}



			if (string.IsNullOrWhiteSpace(body))
			{
				throw new ArgumentException("HTML content cannot be null or empty.", nameof(body));
			}


			//var apiKey = _configuration["SendGrid:ApiKey"];
			//_sendGridClient = new SendGridClient(apiKey);

			var client = new SendGridClient(emailAccount.Password);
			var from = new EmailAddress(fromAddress);

			var msg = MailHelper.CreateSingleEmailToMultipleRecipients(from, tos, subject, "", body);


			if (bccEmails != null && bccEmails.Any())
			{
				var bccs = bccEmails.Select(email => new EmailAddress(email)).ToList();
				foreach (var bcc in bccs)
				{
					msg.AddBcc(bcc);
				}
			}

			if (!string.IsNullOrEmpty(attachments))
			{
				var fileAttachments = attachments.Split(";");

				if (attachments != null && attachments.Any())
				{
					foreach (var filePath in fileAttachments)
					{
						if (File.Exists(filePath))
						{
							var bytes = await File.ReadAllBytesAsync(filePath);
							var fileContent = Convert.ToBase64String(bytes);
							var fileName = Path.GetFileName(filePath);

							msg.AddAttachment(fileName, fileContent);
						}
						else
						{
							throw new FileNotFoundException($"Attachment file not found: {filePath}");
						}
					}
				}

			}

			var response = await client.SendEmailAsync(msg);

			if (!response.IsSuccessStatusCode)
			{
				throw new Exception($"Failed to send email. Status Code: {response.StatusCode}, Body: {await response.Body.ReadAsStringAsync()}.");
			}
		}


	}
}
