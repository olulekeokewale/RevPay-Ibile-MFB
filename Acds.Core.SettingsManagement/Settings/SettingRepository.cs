using Acds.Core.Data;


namespace Acds.Core.SettingsManagement.Settings
{
	internal class SettingRepository : Repository<Setting, Int64>, ISettingRepository
	{
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(SettingRepository));

		public SettingRepository(SettingsDbContext context)
			: base(context, context.Settings)
		{
			if (Log.IsDebugEnabled) Log.Debug("Created SettingRepository");
		}


	}
}