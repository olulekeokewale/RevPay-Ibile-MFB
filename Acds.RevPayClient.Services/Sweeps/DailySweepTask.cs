using Acds.Core.TaskManager.Tasks;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.Services.BillManagement;

namespace Acds.RevPayClient.Services.Sweeps
{
	/// <summary>
	/// Represents a task for sending queued message 
	/// </summary>
	public partial class DailySweepTask : ITask
	{
		#region Fields
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(DailySweepTask));
		private readonly SweepSettings _sweepSettings;
		private readonly ISweepService _sweepService;
		private readonly IQoreClient _qoreClient;
		private readonly QoreSetting _qoreSetting;
		private readonly IEbsRcmService _ebsRcmService;
		private readonly IBillMgmtService _billMgmtService;
		//Acds.RevPayClient.Services.Sweeps.DailySweepTask, Acds.RevPayClient.Services
		//Acds.Core.MessagingServices.Email.QueuedMessagesSendTask, Acds.Core.MessagingServices
		#endregion

		#region Ctor

		public DailySweepTask ( SweepSettings sweepSettings, QoreSetting qoreSetting, IQoreClient qoreClient, IBillMgmtService billMgmtService, IEbsRcmService ebsRcmService, ISweepService sweepService )

		{
			_sweepSettings = sweepSettings;
			_sweepService = sweepService;
			_qoreClient = qoreClient;
			_billMgmtService = billMgmtService;
			_ebsRcmService = ebsRcmService;
			_qoreSetting = qoreSetting;

			if (Log.IsDebugEnabled) Log.Debug("Sweep Job fired!");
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
				if (Log.IsDebugEnabled) Log.Debug("Executing Sweep Job...");

				await _sweepService.SweepIntraBank(DateTime.Now,"", "SYSTEM");

			}
			catch (Exception ex)
			{
				if (Log.IsDebugEnabled) Log.Error("Error occurred while executing Sweep Job!", ex);
			}
		}

		#endregion
	}
}