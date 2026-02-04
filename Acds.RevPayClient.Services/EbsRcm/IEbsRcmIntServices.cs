using Acds.RevPayClient.Domain.BusinessObjects.EbsRcm;


namespace Acds.RevPayClient.Services.EbsRcm
{
	public interface IEbsRcmIntServices
	{
		Task<bool> PullEbsRcmServices ();

		Task<IList<Agency>> GetAllAgencies ();
		Task<IList<string>> GetAllAgencies ( string search );
		Task<IList<Revenue>> GetRevenuesByAgencyCode ( string agencyCode );
		Task<IList<Revenue>> GetRevenuesByAgencyCode ( string agencyHead, string revenue );
		Task<IList<BillType>> GetAllBillTypes ();
	}
}
