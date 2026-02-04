

namespace Acds.Core.TaskManager.Tasks
{
	public interface ITask
	{
		Task ExecuteAsync(CancellationToken cancellationToken);
	}

}
