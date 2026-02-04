

namespace Acds.Core.MessagingServices.Email
{
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public partial class EmailAccount : BaseEntity, IEntity<int>//, ICreateAuthorisation, IModifyAuthorisation
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public new int Id { get; set; }
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(EmailAccount));
		public string Email { get; set; }
		public string DisplayName { get; set; }
		public string Host { get; set; }
		public int Port { get; set; }
		public string Username { get; set; }
		public string Password { get; set; }
		public bool EnableSsl { get; set; }

		public int? PasswordFormat { get; set; }
		public string PasswordSalt { get; set; }
		/// <summary>
		/// Gets or sets a value that controls whether the default system credentials of the application are sent with requests.
		/// </summary>
		public bool UseDefaultCredentials { get; set; }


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
					return this.Email + " (" + this.DisplayName + ")";
				return this.Email;
			}
		}
	}
}
