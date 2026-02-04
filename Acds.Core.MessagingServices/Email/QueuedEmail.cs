

namespace Acds.Core.MessagingServices.Email
{
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public partial class QueuedEmail : BaseEntity, IEntity<Int64>//, ICreateAuthorisation, IModifyAuthorisation
	{

		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(QueuedEmail));
		public int Priority { get; set; }
		public string From { get; set; }
		public string FromName { get; set; }
		public string To { get; set; }
		public string ToName { get; set; }
		public string CC { get; set; }
		public string Bcc { get; set; }
		public string Subject { get; set; }
		public string Body { get; set; }

		public string AttachmentFileName { get; set; }
		public string AttachmentFilePath { get; set; }
		public int SentTries { get; set; }
		public int EmailAccountId { get; set; }

		public int Status { get; set; }
		public DateTime? SentOnUtc { get; set; }

		public string ReplyTo { get; set; }
		public string ReplyToName { get; set; }
		public int AttachedDownloadId { get; set; }
		public DateTime? DontSendBeforeDateUtc { get; set; }

		public virtual EmailAccount EmailAccount { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

		public QueuedEmail()
		{
			this.Status = 0;
			this.Created = this.Updated = DateTime.Now;
			this.AttachmentFileName = "";
			this.AttachmentFilePath = "";
			this.AttachedDownloadId = 0;
		}
		public QueuedEmail(int priority, string from, string fromName, string toEmailAddress, string toName, string replyToEmailAddress,
			string replyToName, string cc, string bcc, string subject, string body, string attachmentFilePath,
			string attachmentFileName, int? attachedDownloadId = null, int? emailAccountId = null, DateTime? dontSendBeforeDateUtc = null)
		{
			this.Status = 0;
			this.Created = this.Updated = DateTime.Now;
			this.CreatedBy = LastModifiedBy = "SYSTEM";
			this.AttachedDownloadId = !attachedDownloadId.HasValue ? 0 : AttachedDownloadId;
			this.Priority = priority;
			this.From = from;
			this.FromName = fromName == null ? "" : fromName;
			this.To = toEmailAddress == null ? "" : toEmailAddress;
			this.ToName = toName == null ? "" : toName;
			this.ReplyTo = toEmailAddress == null ? "" : toEmailAddress;
			this.ReplyToName = replyToName == null ? "" : replyToName;
			this.CC = cc == null ? "" : cc;
			this.Bcc = bcc == null ? "" : bcc; ;
			this.Subject = subject == null ? "" : subject;
			this.Body = body;
			this.AttachmentFileName = AttachmentFileName == null ? "" : AttachmentFileName;
			this.AttachmentFilePath = attachmentFilePath == null ? "" : attachmentFilePath;
			this.AttachedDownloadId = attachedDownloadId == null ? 0 : attachedDownloadId.Value;
			this.EmailAccountId = emailAccountId == null ? 0 : emailAccountId.Value;
			this.DontSendBeforeDateUtc = dontSendBeforeDateUtc;
		}

	}
}
