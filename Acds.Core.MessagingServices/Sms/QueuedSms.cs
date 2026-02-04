

namespace Acds.Core.MessagingServices.Sms
{
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public partial class QueuedSms : BaseEntity, IEntity<Int64>//, ICreateAuthorisation, IModifyAuthorisation
	{
		public QueuedSms()
		{
			this.Status = 0;
		}
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(QueuedSms));
		public int Priority { get; set; }
		public string From { get; set; }
		public string FromName { get; set; }
		public string ToNumber { get; set; }
		public string ToName { get; set; }
		public string Body { get; set; }
		public int SentTries { get; set; }
		public int SmsAccountId { get; set; }
		public virtual SmsAccount SmsAccount { get; set; }
		public int Status { get; set; }
		public DateTime? SentOnUtc { get; set; }
		public DateTime? DontSendBeforeDateUtc { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

	}
}
