

using Acds.RevPayClient.RevPayApis.Bills;
using Acds.RevPayClient.RevPayApis.Payers;
using Acds.RevPayClient.RevPayApis.Payments;

namespace Acds.RevPayClient.RevPayApis
{
	public interface IEbsRcmService
	{
		Task<IList<BillType>> GetBillTypes ();
		Task<IList<AgencyCode>> GetAgencyCode ();
		Task<IList<RevenueCode>> GetRevenueCodes ( string agencyHead );

		Task<BillReference> ValidateReference ( string referenceNo, string type, string? date = null, string? tellerId = null, string? currency = null, string? cbnCode = null );
		Task<Payer> ValidatePayerId ( string payerId );
		Task<BillResponse> GenerateBillReference ( string payerId, string referenceNo, string agencyCode, string revenueCode, decimal amount, string appliedDate,
			string assessRfNo );
		Task<NotificationResponse> PushPaymentNotification ( string payerId, string referenceNo, string amountpaid, string paymentref, string creditaccount, string tranDate, string paymentChannel, string tellerName, string bankNote, string tellerID );
		// Task<CreatePayerResult> CreatePayerID();
		Task<ReceiptResponse> ReceiptReprint ( string paymentRef );

		Task<string> ExtractType(string payerId);

	}
}
