

namespace Acds.Core.AccessManagement.Users
{
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;
	public class UserActivation : IEntity<Int64>
	{
		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }

		public string UserId { get; set; }
		public DateTime RequestTime { get; set; }
		[MaxLength(4000)]
		public string RequestUrl { get; set; }
		[MaxLength(200)]
		public string Token { get; set; }
		public int Status { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }

		public UserActivation()
		{

		}
		public UserActivation(string userId, DateTime requestTime, string requestUrl, string token, string createdBy)
		{
			this.UserId = userId;
			this.RequestTime = requestTime;
			this.Token = token;
			this.RequestUrl = requestUrl;
			this.Status = 0;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.Created = this.Updated = DateTime.UtcNow;
		}

	}
}
