using Acds.Core.TaskManager.Tasks;

namespace Acds.RevPayClient.Services.EbsRcm
{
	/// <summary>
	/// Represents a task for sending queued message 
	/// </summary>
	public partial class EbsRcmTableRefreshTask : ITask
	{

		//Acds.RevPayClient.Services.EbsRcm.EbsRcmTableRefreshTask, Acds.RevPayClient.Services
		#region Fields
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(EbsRcmTableRefreshTask));
		private readonly IEbsRcmIntServices _ebsRcmIntServices;
		#endregion

		#region Ctor

		public EbsRcmTableRefreshTask ( IEbsRcmIntServices ebsRcmIntServices )

		{
			_ebsRcmIntServices = ebsRcmIntServices;
			if (Log.IsDebugEnabled) Log.Debug("EBS - RCM Refresh Job fired!");
		}

		#endregion

		#region Methods

		/// <summary
		/// Executes a task
		/// </summary>
		public virtual async Task ExecuteAsync ( CancellationToken cancellationToken )
		{

			try
			{
				if (Log.IsDebugEnabled) Log.Debug("Executing EBS-RCM Refresh  Job...");
				await _ebsRcmIntServices.PullEbsRcmServices();

			}
			catch (Exception ex)
			{
				if (Log.IsDebugEnabled) Log.Error("Error occurred while executing  EBS-RCM Refresh Job!", ex);

			}
		}

		#endregion
	}
}