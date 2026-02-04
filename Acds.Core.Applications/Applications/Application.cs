namespace Acds.Core.Applications.Applications
{
	using Acds.Core;
	using Acds.Core.Data;
	using System;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;

	public partial class Application : IEntity<int>//, ICreateAuthorisation, IModifyAuthorisation
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public Int64 TenantId { get; set; }
		public string AplicationName { get; set; }
		public string Description { get; set; }
		public string ApplicationCode { get; set; }
		public string BaseUrl { get; set; }
		public string SupportEmail { get; set; }
		public string SupportPhoneNo { get; set; }
		public int Status { get; private set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[NotMapped]
		public RecordStatusEnum RecordStatus
		{
			get { return (RecordStatusEnum)Status; }
			private set { Status = (int)value; }
		}

		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		[Timestamp]
		public byte[] RowVersion { get; set; }

		public Application()
		{

		}
		public Application(string appName, string description, string applicationCode, string baseUrl)
		{
			AplicationName = appName;
			Description = description;
			RecordStatus = RecordStatusEnum.New;
			ApplicationCode = applicationCode;
			BaseUrl = baseUrl;
		}

		public Application(string appName, string description, string applicationCode, string baseUrl, string supportEmail, string supportPhone)
		{
			AplicationName = appName;
			Description = description;
			RecordStatus = RecordStatusEnum.New;
			ApplicationCode = applicationCode;
			BaseUrl = baseUrl;
			SupportEmail = supportEmail;
			SupportPhoneNo = supportPhone;
		}
	}
}
