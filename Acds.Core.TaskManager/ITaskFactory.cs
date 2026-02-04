using Acds.Core.TaskManager.Tasks;

namespace Acds.Core.TaskManager
{
	public interface ITaskFactory
	{
		ITask CreateTask(string taskType);
	}
}
