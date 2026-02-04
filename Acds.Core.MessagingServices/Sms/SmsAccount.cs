

namespace Acds.Core.MessagingServices.Sms
{


	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public partial class SmsAccount : BaseEntity, IEntity<int>//, ICreateAuthorisation, IModifyAuthorisation
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public new int Id { get; set; }
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(SmsAccount));
		public string SmsGateway { get; set; }
		public string DisplayName { get; set; }
		public string SendSmsEndPoint { get; set; }
		public string BalanceEnqEndPoint { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
		public int? PasswordFormat { get; set; }
		public string PasswordSalt { get; set; }

		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

		/// <summary>
		/// Gets a friendly email account name
		/// </summary>
		public string FriendlyName
		{
			get
			{
				if (!String.IsNullOrWhiteSpace(this.DisplayName))
					return this.DisplayName + " (" + this.SendSmsEndPoint + ")";
				return this.SendSmsEndPoint;
			}
		}
	}
}
