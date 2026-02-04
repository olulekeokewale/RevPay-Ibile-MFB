namespace Acds.Core.Applications.Services
{
	using Acds.Core.Applications.Applications;
	public interface IApplicationServices
	{
		Application GetApplicationById(int applicationId);
		Application GetDefaultApplication();
	}
}
