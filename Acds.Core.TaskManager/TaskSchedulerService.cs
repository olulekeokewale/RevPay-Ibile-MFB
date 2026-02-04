using Acds.Core.DependencyInjection;
using Acds.Core.TaskManager.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Acds.Core.TaskManager
{
	public class TaskSchedulerService : BackgroundService
	{
		private readonly IServiceProvider _serviceProvider;
		private readonly IDependencyManager _dependencyManager;
		private readonly ILogger<TaskSchedulerService> _logger;

		public TaskSchedulerService ( IServiceProvider serviceProvider, IDependencyManager dependencyManager, ILogger<TaskSchedulerService> logger )
		{
			_serviceProvider = serviceProvider;
			_dependencyManager = dependencyManager;
			_logger = logger;
		}

		protected override async Task ExecuteAsync ( CancellationToken stoppingToken )
		{
			_logger.LogInformation("Task Scheduler Service started.");

			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					await ExecuteScheduledTasksAsync(stoppingToken);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error occurred while executing scheduled tasks.");
				}

				await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
			}

			_logger.LogInformation("Task Scheduler Service stopped.");
		}
		private async Task ExecuteScheduledTasksAsync ( CancellationToken stoppingToken )
		{
			using (var scope = _serviceProvider.CreateScope())
			{
				var dbContext = scope.ServiceProvider.GetRequiredService<ScheduleTaskDbContext>();
				var tasks = await dbContext.ScheduleTasks
					.Where(t => t.Enabled && !t.IsRunning)
					.ToListAsync(stoppingToken);

				foreach (var task in tasks)
				{
					if (stoppingToken.IsCancellationRequested) break;

					var shouldExecute = false;
					var nowUtc = DateTime.UtcNow;

					// Determine if the task should execute
					if (task.ExecutionTime.HasValue)
					{
						var nextExecution = GetNextExecutionDateTime(task.LastSuccessUtc ?? DateTime.MinValue, task.ExecutionTime.Value);
						var currTime = TimeOnly.FromDateTime(nowUtc).ToString("HH:mm");
						var execTime = TimeOnly.FromDateTime(nextExecution).ToString("HH:mm");
						shouldExecute = currTime == execTime;
					}
					else
					{
						var lastExecution = task.LastSuccessUtc ?? DateTime.MinValue;
						shouldExecute = (nowUtc - lastExecution).TotalSeconds >= task.Seconds;
					}

					if (!task.IsRunning)
					{
						if (shouldExecute && await LockTaskAsync(task.Id))
						{
							try
							{
								await ExecuteTaskWithLockAsync(task, _serviceProvider, stoppingToken);
							}
							catch (Exception ex)
							{
								_logger.LogError(ex, $"Error executing task {task.Name}");
								if (task.StopOnError)
								{
									task.Enabled = false;
									dbContext.ScheduleTasks.Update(task);
									await dbContext.SaveChangesAsync();
								}
								await UnlockTaskAsync(task.Id);
							}
						}
					}
					else
					{
						_logger.LogError($"Task {task.Name} is still executing ");
					}

				}
			}
		}

		private DateTime GetNextExecutionDateTime ( DateTime lastExecution, TimeSpan executionTime )
		{
			var baseDate = lastExecution == DateTime.MinValue ? DateTime.UtcNow.Date : lastExecution;
			var todayExecution = baseDate + executionTime;

			// If last execution was today and the execution time has passed, schedule for tomorrow
			if (baseDate.Date == DateTime.UtcNow.Date && DateTime.UtcNow.TimeOfDay > executionTime)
			{
				return todayExecution.AddDays(1);
			}

			// If the calculated time is in the past, schedule for today/tomorrow as appropriate
			return todayExecution < DateTime.UtcNow ? todayExecution.AddDays(1) : todayExecution;
		}

		private async Task ExecuteTaskWithLockAsync ( ScheduleTask task, IServiceProvider serviceProvider, CancellationToken stoppingToken )
		{
			try
			{
				var taskType = Type.GetType(task.Type) ??
					AppDomain.CurrentDomain.GetAssemblies()
					.Select(a => a.GetType(task.Type))
					.FirstOrDefault(t => t != null);

				if (taskType != null)
				{
					await RegisterAndExecuteTaskAsync(task.Type, stoppingToken);
					await UpdateTaskSuccessAsync(task.Id);
				}
				else
				{
					_logger.LogError($"Task type not found: {task.Type}");
				}
			}
			finally
			{
				await UnlockTaskAsync(task.Id);
			}
		}


		private async Task<bool> LockTaskAsync ( long taskId )
		{

			using (var scope = _serviceProvider.CreateScope())
			{
				var dbContext = scope.ServiceProvider.GetRequiredService<ScheduleTaskDbContext>();
				var task = await dbContext.ScheduleTasks.FindAsync(taskId);

				if (task != null && !task.IsRunning)
				{
					_logger.LogInformation($"Locking  task {task.Name} for execution");
					task.IsRunning = true;
					task.LastStartUtc = DateTime.UtcNow;
					task.LastModifiedBy = "SERVICE";
					dbContext.ScheduleTasks.Update(task);
					await dbContext.SaveChangesAsync();
					_logger.LogInformation($"Task {task.Name} locked for execution");
					return true;
				}
			}
			return false;
		}

		private async Task UnlockTaskAsync ( long taskId )
		{
			using (var scope = _serviceProvider.CreateScope())
			{
				var dbContext = scope.ServiceProvider.GetRequiredService<ScheduleTaskDbContext>();
				var task = await dbContext.ScheduleTasks.FindAsync(taskId);

				if (task != null)
				{
					_logger.LogInformation($"Freeing  task {task.Name} after execution");
					task.LastEndUtc = DateTime.UtcNow;
					task.IsRunning = false;
					task.LastModifiedBy = "SERVICE";
					dbContext.ScheduleTasks.Update(task);
					await dbContext.SaveChangesAsync();
					_logger.LogInformation($"Task {task.Name} freed for another execution");
				}
			}
		}

		private async Task UpdateTaskSuccessAsync ( long taskId )
		{
			using (var scope = _serviceProvider.CreateScope())
			{
				var dbContext = scope.ServiceProvider.GetRequiredService<ScheduleTaskDbContext>();
				var task = await dbContext.ScheduleTasks.FindAsync(taskId);

				if (task != null)
				{
					_logger.LogInformation($"Updating task {task.Name} successfully executed");
					task.LastSuccessUtc = DateTime.UtcNow;
					task.LastModifiedBy = "SERVICE";
					dbContext.ScheduleTasks.Update(task);
					await dbContext.SaveChangesAsync();
					_logger.LogInformation("Task successfully executed.");
				}
			}
		}


		private DateTime GetNextExecutionDateTime ( DateTime nowUtc, int intervalType, int interval )
		{
			return intervalType switch
			{
				0 => nowUtc.AddSeconds(interval),
				1 => nowUtc.AddMinutes(interval),
				2 => nowUtc.AddHours(interval),
				3 => nowUtc.AddDays(interval),
				4 => nowUtc.AddMonths(interval),
				_ => nowUtc
			};
		}

		public async Task RegisterAndExecuteTaskAsync ( string taskType, CancellationToken stoppingToken )
		{
			try
			{
				using (var scope = _serviceProvider.CreateScope())
				{
					_logger.LogInformation($"Executing  task {taskType} for execution");
					var scopedProvider = scope.ServiceProvider;
					var taskFactory = scopedProvider.GetRequiredService<ITaskFactory>();
					var task = taskFactory.CreateTask(taskType);
					await task.ExecuteAsync(stoppingToken);
					_logger.LogInformation($"Task {taskType} for executed successfully");
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"Error registering or executing task of type: {taskType}");
			}
		}

	}
}