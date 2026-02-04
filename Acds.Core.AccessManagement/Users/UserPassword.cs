

namespace Acds.Core.AccessManagement.Users
{
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public class UserPassword : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		public string UserId { get; set; }
		public string Password { get; set; }
		public int PasswordFormat { get; set; }
		public string PasswordSalt { get; set; }
		public int Status { get; set; }
		[NotMapped]
		public PasswordFormatEnum PasswordType
		{
			get => (PasswordFormatEnum)PasswordFormat;
			set => PasswordFormat = (int)value;
		}

		[NotMapped]
		public RecordStatusEnum RecordStatus
		{
			get { return (RecordStatusEnum)Status; }
			set { Status = (int)value; }
		}
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
	}
}
