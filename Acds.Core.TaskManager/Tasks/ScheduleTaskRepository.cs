

namespace Acds.Core.TaskManager.Tasks
{
	using Acds.Core.Data;
	using System;

	public class ScheduleTaskRepository : Repository<ScheduleTask, Int64>, IScheduleTaskRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ScheduleTaskRepository));

		public ScheduleTaskRepository(ScheduleTaskDbContext context)
			: base(context, context.ScheduleTasks)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created ScheduleTaskRepository");
		}

	}
}
