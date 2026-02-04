using Acds.RevPayClient.Domain.BusinessObjects.Bills;

namespace Acds.RevPayClient.Services.BillManagement
{
	public interface IBillMgmtService
	{
		BillResponse AddBill(string payerType, string billRefNo, string payerName, string assessmentRefno, string payerID, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy);

        BillResponse UpdateBill ( Int64 billId, string billRefNo, string payerName, string assessmentRefno, string payerID, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy );
        BillResponse GenerateBillReference(string payerID, string payerName, string agencyCode, string revenueCode, string appliedDate, string currency, string billType, decimal amount, string createdBy);

		BillResponse UpdateBillReferenceStatus(string billRefNo, string sysBillRefNo, string genStatus, string updatedBy);
		Bill GetBillGenerated(string billRefNo);
		IList<Bill> GetBillsGenerated(string status);
		IList<Bill> GetBillsGenerated();
	}
}
