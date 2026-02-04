using Acds.Core.Data;

namespace Acds.Core.Utility
{
	public class Address : IEntity<Int64>
	{
		public long Id { get; set; }
		public string HouseNo { get; set; }
		public string StreetName { get; set; }
		public string City { get; set; }
		public long LocalGovernmentAreaId { get; set; }
		public long StateId { get; set; }
		public long CountryId { get; set; }

		public string NearestLandMark { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		public byte[] RowVersion { get; set; }
	}
}
