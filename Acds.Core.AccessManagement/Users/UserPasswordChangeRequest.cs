

namespace Acds.Core.AccessManagement.Users
{
	using Acds.Core.Data;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;
	public class UserPasswordChangeRequest : IEntity<Int64>
	{


		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		[MaxLength(80)]
		public string UserId { get; set; }
		public DateTime RequestTime { get; set; }
		public DateTime ExpireDateTime { get; set; }
		[MaxLength(4000)]
		public string RequestUrl { get; set; }
		[MaxLength(200)]
		public string Token { get; set; }
		public int RequestStatus { get; set; }
		public int Status { get; private set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
		[NotMapped]
		public PasswordRequesStatusEnum PasswordRequestStatus
		{
			get { return (PasswordRequesStatusEnum)RequestStatus; }
			set { RequestStatus = (int)value; }
		}
		[NotMapped]
		public RecordStatusEnum RecordStatus
		{
			get { return (RecordStatusEnum)Status; }
			set { Status = (int)value; }
		}



		public UserPasswordChangeRequest()
		{
			// if (Log.IsDebugEnabled) Log.Debug("PasswordResetRequest parameterless constructor");
		}
		public UserPasswordChangeRequest(string userId)
		{
			this.UserId = userId;
		}

		public UserPasswordChangeRequest(string userId, string requestUrl, string token, DateTime requestTime, int passwordRecoveryLinkMinsValid)
		{
			UserId = userId;
			RecordStatus = RecordStatusEnum.New;
			RequestUrl = requestUrl;
			Token = token;
			//PasswordRecoveryLinkMinsValid = passwordRecoveryLinkMinsValid;
			Created = Updated = DateTime.Now;
			RequestTime = requestTime;
			ExpireDateTime = requestTime.AddMinutes(passwordRecoveryLinkMinsValid);
			LastModifiedBy = CreatedBy = userId;


		}
	}
}
