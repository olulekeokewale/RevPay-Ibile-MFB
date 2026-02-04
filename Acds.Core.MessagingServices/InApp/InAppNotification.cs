using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.MessagingServices.InApp
{
	public class InAppNotification : BaseEntity, IEntity<Int64>  //, ILocalizedEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(InAppNotification));
		public string Title { get; set; }
		/// <summary>
		/// Gets or sets the To Email addresses
		/// </summary>
		public string MessageBody { get; set; }
		public string ToEmailGroupName { get; set; }


		/// <summary>
		/// Gets or sets the body
		/// </summary>
		public string Body { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the template is active
		/// </summary>
		public bool IsActive { get; set; }

		/// <summary>
		/// Gets or sets the delay before sending message
		/// </summary>
		public int? DelayBeforeSend { get; set; }

		/// <summary>
		/// Gets or sets the period of message delay 
		/// </summary>
		public int DelayPeriodId { get; set; }

		/// <summary>
		/// Gets or sets the download identifier of attached file
		/// </summary>
		public int AttachedDownloadId { get; set; }

		/// <summary>
		/// Gets or sets the used email account identifier
		/// </summary>
		public int EmailAccountId { get; set; }


		/// <summary>
		/// Gets or sets the period of message delay
		/// </summary>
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
