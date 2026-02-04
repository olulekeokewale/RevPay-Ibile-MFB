
namespace Acds.Core.Data
{

	using System.ComponentModel.DataAnnotations;

	public interface IEntity<T>
	{
		T Id { get; set; }
		DateTime Created { get; set; }
		DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] byte[] RowVersion { get; set; }
	}
}
