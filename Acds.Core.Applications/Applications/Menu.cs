

namespace Acds.Core.Applications
{
	using Acds.Core.Data;
	using System;
	using System.Collections.Generic;
	using System.ComponentModel.DataAnnotations;
	using System.ComponentModel.DataAnnotations.Schema;
	public class Menu : IEntity<Int64>, ISettings
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		public Int64 TenantId { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public string SystemName { get; set; }
		public string Icon { get; set; }
		public string Action { get; set; }
		public string Controller { get; set; }
		public int Order { get; set; }
		public bool Visible { get; set; }
		public Int64 ParentMenuId { get; set; }
		public IList<Menu> Children { get; set; }

		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
	}
}
