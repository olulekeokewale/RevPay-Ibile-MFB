using Acds.RevPayClient.DataAccess.Repositories;
using Acds.RevPayClient.Domain.BusinessObjects.EbsRcm;
using Acds.RevPayClient.Domain.Repositories.EbsRcm;
using Acds.RevPayClient.RevPayApis;
using Microsoft.EntityFrameworkCore;


namespace Acds.RevPayClient.Services.EbsRcm
{
	public class EbsRcmIntServices : IEbsRcmIntServices
	{
		private readonly IEbsRcmService _ebsRcmService;
		private readonly IRevenueRepository _revenueRepository;
		private readonly IAgencyRepository _agencyRepository;
		private readonly IBillTypeRepository _billTypeRepository;
		private readonly RevPayClientDbContext _revPayClientDbContext;
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(EbsRcmIntServices));

		public EbsRcmIntServices ( IEbsRcmService ebsRcmService, IRevenueRepository revenueRepository, IAgencyRepository agencyRepository,
			IBillTypeRepository billTypeRepository, RevPayClientDbContext revPayClientDbContext )
		{
			this._ebsRcmService = ebsRcmService;
			this._revenueRepository = revenueRepository;
			this._agencyRepository = agencyRepository;
			this._billTypeRepository = billTypeRepository;
			this._revPayClientDbContext = revPayClientDbContext;
		}

		public async Task<bool> PullEbsRcmServices ()
		{

			try
			{
				_revPayClientDbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.BillTypes");
				_revPayClientDbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.Agencies");
				_revPayClientDbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.Revenues");

				// Get the list of bill types
				var billTypes = await _ebsRcmService.GetBillTypes();
				if (billTypes != null)
				{
					foreach (var billType in billTypes)
					{
						var type = new Domain.BusinessObjects.EbsRcm.BillType(billType.Type, "SYSTEM");
						_billTypeRepository.Add(type);
					}
				}

				// Get the list of agencies
				var agencies = await _ebsRcmService.GetAgencyCode();
				if (agencies != null)
				{
					foreach (var agency in agencies)
					{
						var agencyEntity = new Agency(agency.AgencyOrcFullName, agency.AgencyRef, agency.FullName, agency.HeadRef, agency.OrcAgency, "SYSTEM");
						_agencyRepository.Add(agencyEntity);

						// Get the list of revenues
						var revenues = await _ebsRcmService.GetRevenueCodes(agency.AgencyRef);
						foreach (var rev in revenues)
						{
							var revenue = new Revenue(agency.AgencyRef, rev.RevCode, rev.RevName, rev.OrcRev, rev.AgencyOrcRevName, "SYSTEM");
							_revenueRepository.Add(revenue);
						}

					}
				}




			}
			catch (Exception ex)
			{
				// Log the exception
				Log.Error("Error occurred while pulling EBS-RCM services", ex);
				return false;
			}

			return true;
		}

		public async Task<IList<string>> GetAllAgencies ( string search )
		{
			return await _agencyRepository.TableNoTracking.Where(s => s.AgencyOrcFullName.Contains(search))
				.Select(p => p.AgencyOrcFullName)
			.Take(10).ToListAsync();
		}

		public async Task<IList<Agency>> GetAllAgencies ()
		{
			return await _agencyRepository.TableNoTracking.ToListAsync();
		}

		public async Task<IList<Revenue>> GetRevenuesByAgencyCode ( string agencyCode )
		{
			return await _revenueRepository.TableNoTracking.Where(r => r.AgencyHead == agencyCode).ToListAsync();
		}
		public async Task<IList<Revenue>> GetRevenuesByAgencyCode ( string agencyCode, string revenue )
		{
			return await _revenueRepository.TableNoTracking.Where(r => r.AgencyHead == agencyCode && r.AgencyOrcRevName.Contains(revenue)).ToListAsync();
		}

		public async Task<IList<Domain.BusinessObjects.EbsRcm.BillType>> GetAllBillTypes ()
		{
			return await _billTypeRepository.TableNoTracking.ToListAsync();
		}
	}

}
