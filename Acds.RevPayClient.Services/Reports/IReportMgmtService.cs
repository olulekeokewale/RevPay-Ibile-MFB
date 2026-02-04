namespace Acds.RevPayClient.Services.Reports
{
	public interface IReportMgmtService
	{
		IList<ReportItem> GetBillGenerationReports(DateTime? startTime = null, DateTime? endTime = null);
		IList<ReportItem> GetBillCollectionReports(DateTime? startTime = null, DateTime? endTime = null);
	}
}
