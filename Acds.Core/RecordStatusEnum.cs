

namespace Acds.Core
{
	using System.ComponentModel.DataAnnotations;
	public enum RecordStatusEnum
	{
		[Display(Description = "New Record")] New = 0,
		[Display(Description = "Active/Authorized Record")] Active = 1,
		[Display(Description = "Modified Record")] Modified = 2,
		[Display(Description = "Cancel Record")] CancelRecord = -2,
		[Display(Description = "Deleted Record")] Deleted = -1,
	}


}
