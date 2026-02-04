

namespace Acds.Core.MessagingServices.Sms
{
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public partial class SmsTemplate : BaseEntity, IEntity<int>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(SmsTemplate));
		public string Name { get; set; }
		public string BccPhoneNumber { get; set; }
		public string Subject { get; set; }
		public string Body { get; set; }
		public bool IsActive { get; set; }
		public int? DelayBeforeSend { get; set; }
		public int DelayPeriodId { get; set; }
		public int SmsAccountId { get; set; }
		public MessageDelayPeriod DelayPeriod
		{
			get => (MessageDelayPeriod)DelayPeriodId;
			set => DelayPeriodId = (int)value;
		}
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

	}
}
