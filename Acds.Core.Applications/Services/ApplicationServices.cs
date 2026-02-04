namespace Acds.Core.Applications.Services
{
	using Acds.Core.Applications.Applications;
	using System.Linq;

	public partial class ApplicationServices : IApplicationServices
	{
		#region Fields


		private readonly IApplicationRepository _applicationRepository;

		private readonly string _entityName;

		#endregion

		#region Ctor

		public ApplicationServices(

					IApplicationRepository applicationRepository
			)
		{


			_applicationRepository = applicationRepository;
		}

		#endregion


		public Application GetApplicationById(int applicationId)
		{
			return _applicationRepository.Find(a => a.Id == applicationId);
		}

		public Application GetDefaultApplication()
		{
			return _applicationRepository.GetAll().FirstOrDefault();
		}
	}
}
