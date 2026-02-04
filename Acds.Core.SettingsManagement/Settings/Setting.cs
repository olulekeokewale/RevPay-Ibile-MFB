using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace Acds.Core.SettingsManagement.Settings
{
	public class Setting : IEntity<Int64>, ISettings
	{
		/// <summary>
		///  Identity
		/// </summary>
		public Int64 Id { get; set; }

		/// <summary>
		///  set or get Tenant Id
		/// </summary>
		public Int64 TenantId { get; set; }

		public Setting()
		{
		}

		/// <summary>
		/// Ctor
		/// </summary>
		/// <param name="name">Name</param>
		/// <param name="value">Value</param>
		/// <param name="createdBy">CreatedBy</param>
		public Setting(Int64 tenantId, string name, string value, string createdBy)
		{
			Name = name;
			Value = value;
			this.Created = this.Updated = DateTime.Now;
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.RowVersion = new byte[8]; // Assuming 8 bytes for the timestamp
			this.TenantId = tenantId;

		}

		/// <summary>
		/// Gets or sets the name
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the value
		/// </summary>
		public string Value { get; set; }

		/// <summary>
		/// Gets or sets the Created Date
		/// </summary>
		public DateTime Created { get; set; }
		/// <summary>
		/// Gets or sets the Updated Date
		/// </summary>
		public DateTime Updated { get; set; }
		/// <summary>
		/// Gets or sets the Created By
		/// </summary>
		public string CreatedBy { get; set; }
		/// <summary>
		/// Gets or sets the Last Updated Bt
		/// </summary>
		public string LastModifiedBy { get; set; }
		/// <summary>
		/// Gets or sets the Timestamp
		/// </summary>
		[Timestamp] public byte[] RowVersion { get; set; }

		/// <summary>
		/// To string
		/// </summary>
		/// <returns>Result</returns>
		public override string ToString()
		{
			return Name;
		}
	}
}
