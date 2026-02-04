using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;

namespace Acds.Core.Utility
{
	public class Country : IEntity<Int64>
	{
		[Key]
		public long Id { get; set; }

		public String CountryName { get; set; }
		public String CountryCode { get; set; }
		public String CurrencyCode { get; set; }
		public String CallingCode { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
	}
}
