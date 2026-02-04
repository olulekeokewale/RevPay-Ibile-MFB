using Acds.Core.TaskManager.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.Core.TaskManager
{
	// Implement the factory
	public class TaskFactory : ITaskFactory
	{
		private readonly IServiceProvider _serviceProvider;

		public TaskFactory ( IServiceProvider serviceProvider )
		{
			_serviceProvider = serviceProvider;
		}

		public ITask CreateTask ( string taskType )
		{
			// Use reflection to find the task type
			var type = Type.GetType(taskType);
			if (type == null)
			{
				throw new ArgumentException($"Task type '{taskType}' not found.");
			}

			// Resolve the constructor parameters
			var constructor = type.GetConstructors().First();
			var parameters = constructor.GetParameters()
				.Select(p => _serviceProvider.GetRequiredService(p.ParameterType))
				.ToArray();

			// Create an instance of the task
			return (ITask)Activator.CreateInstance(type, parameters);
		}
	}
}
