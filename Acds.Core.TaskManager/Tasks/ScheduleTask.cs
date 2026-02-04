using Acds.Core.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Acds.Core.TaskManager.Tasks
{
	public class ScheduleTask : BaseEntity, IEntity<Int64>//, ICreateAuthorisation, IModifyAuthorisation
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ScheduleTask));

		[Key]
		[DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
		public Int64 Id { get; set; }
		/// <summary>
		/// Gets or sets the name
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// Gets or sets the  Execution Time (in dd-MMM-yyyy hh:mm:ss)
		/// </summary>
		public TimeSpan? ExecutionTime { get; set; }
		/// <summary>
		/// Gets or sets the run period (in seconds)
		/// </summary>
		public int Seconds { get; set; }

		/// <summary>
		/// Gets or sets the run period ( seconds, minnutes, daily)
		/// </summary>
		public int IntervalType { get; set; }

		/// <summary>
		/// Gets or sets the type of appropriate IScheduleTask class
		/// </summary>
		public string Type { get; set; }

		/// <summary>
		/// Gets or sets the value indicating whether a task is enabled
		/// </summary>
		public bool Enabled { get; set; }

		/// <summary>
		/// Gets or sets the value indicating whether a task should be stopped on some error
		/// </summary>
		public bool StopOnError { get; set; }

		/// <summary>
		/// Gets or sets the value indicating whether a task should be stopped on some error
		/// </summary>
		public bool IsRunning { get; set; }

		/// <summary>
		/// Gets or sets the datetime when it was started last time
		/// </summary>
		public DateTime? LastStartUtc { get; set; }

		/// <summary>
		/// Gets or sets the datetime when it was finished last time (no matter failed is success)
		/// </summary>
		public DateTime? LastEndUtc { get; set; }

		/// <summary>
		/// Gets or sets the datetime when it was successfully finished last time
		/// </summary>
		public DateTime? LastSuccessUtc { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }



	}
}
