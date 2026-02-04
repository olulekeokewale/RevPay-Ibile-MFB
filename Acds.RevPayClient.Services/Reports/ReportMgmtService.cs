using Acds.RevPayClient.Domain.BusinessObjects.Collections;
using Acds.RevPayClient.Domain.Repositories.Bills;
using Acds.RevPayClient.Domain.Repositories.Branches;

namespace Acds.RevPayClient.Services.Reports
{
	public class ReportMgmtService : IReportMgmtService
	{
		public readonly IBillRepository _billRepository;
		public readonly ITransactionRepository _transactionRepository;
		public readonly IDailyTransactionRepository _dailyTransactionRepository;
		private readonly IReceiptRepository _receiptRepository;
		public readonly IBranchRepository _branchRepository;
		public readonly IBranchUserRepository _branchUserRepository;

		public ReportMgmtService ( IBillRepository billRepository, ITransactionRepository transactionRepository, IDailyTransactionRepository dailyTransactionRepository, IReceiptRepository receiptRepository,
		IBranchRepository branchRepository, IBranchUserRepository branchUserRepository )
		{
			_billRepository = billRepository;
			_transactionRepository = transactionRepository;
			_dailyTransactionRepository = dailyTransactionRepository;
			_receiptRepository = receiptRepository;
			_branchRepository = branchRepository;
			_branchUserRepository = branchUserRepository;
		}
		public IList<ReportItem> GetBillGenerationReports ( DateTime? startTime = null, DateTime? endTime = null )
		{
			var rpt = new List<ReportItem>();
			var strtDate = startTime.HasValue ? startTime.Value.ToString("dd/MMM/yyyy") + " 00:00:00" : "";
			var eDate = endTime.HasValue ? endTime.Value.ToString("dd/MMM/yyyy") + " 23:59:59" : "";


			if (startTime.HasValue && endTime.HasValue)
			{
				rpt = (from b in _billRepository.TableNoTracking
					   join dt in _dailyTransactionRepository.TableNoTracking on b.Id equals dt.BillId into billTrans
					   from dt in billTrans.DefaultIfEmpty()
					   join r in _receiptRepository.TableNoTracking on dt.Id equals r.TransactionId into rcptTrans
					   from r in rcptTrans.DefaultIfEmpty()
					   join bu in _branchUserRepository.TableNoTracking on dt.CreatedBy equals bu.UserId into brUserTrans
					   from bu in brUserTrans.DefaultIfEmpty()
					   join br in _branchRepository.TableNoTracking on bu.BranchId equals br.Id into brUserBranch
					   from br in brUserBranch.DefaultIfEmpty()
					   where dt.Created >= Convert.ToDateTime(strtDate) && dt.Created <= Convert.ToDateTime(eDate)
					   orderby dt.Created descending
					   select new ReportItem
					   {
						   AgencyCode = b.AgencyCode,
						   Currency = b.Currency,
						   RevenueCode = b.RevenueCode,
						   BillReferenceNo = b.BillReferenceNo,
						   TaxPayerName = b.PayerName,
						   BillAmount = b.BillAmount.ToString("N"),
						   BillGenDate = b.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
						   TaxPayerId = b.PayerID,
						   AmountPaid = dt.Amount.HasValue == false ? "0.00" : dt.Amount.Value.ToString("N"),
						   ReceiptNo = r.TransCode == null ? "" : $"{r.TransCode}/{r.TransID}",
						   TransReference = dt.RetrievalReferenceNo == null ? "" : dt.RetrievalReferenceNo,
						   TellerID = bu.TellerId,
                           PaymentInitDate = dt.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),

                           BranchCode = br.BranchCode,
						   BranchName = br.BranchName,
						   TransNarration = dt.Narration,
						   PaymentDate = dt.DateSuccessful.HasValue ? dt.DateSuccessful.Value.ToString("dd/MMM/yyyy hh:MM:ss tt") : "",
						   PaymentStatus = dt.DateSuccessful.HasValue ? "Success" : "Not Completed",

					   }).ToList();
			}
			else if (startTime.HasValue && !endTime.HasValue)
			{
				rpt = (from b in _billRepository.TableNoTracking
					   join dt in _dailyTransactionRepository.TableNoTracking on b.Id equals dt.BillId into billTrans
					   from dt in billTrans.DefaultIfEmpty()
					   join r in _receiptRepository.TableNoTracking on dt.Id equals r.TransactionId into rcptTrans
					   from r in rcptTrans.DefaultIfEmpty()
					   join bu in _branchUserRepository.TableNoTracking on dt.CreatedBy equals bu.UserId into brUserTrans
					   from bu in brUserTrans.DefaultIfEmpty()
					   join br in _branchRepository.TableNoTracking on bu.BranchId equals br.Id into brUserBranch
					   from br in brUserBranch.DefaultIfEmpty()
					   where dt.Created.Date == startTime.Value.Date// && dt.Created <= endTime
					   orderby dt.Created descending
					   select new ReportItem
					   {
						   AgencyCode = b.AgencyCode,
						   Currency = b.Currency,
						   RevenueCode = b.RevenueCode,
						   BillReferenceNo = b.BillReferenceNo,
						   TaxPayerName = b.PayerName,
						   BillAmount = b.BillAmount.ToString("N"),
						   BillGenDate = b.Created.ToString("dd/MMM/yyyy y hh:MM:ss tt"),
						   TaxPayerId = b.PayerID,
						   AmountPaid = dt.Amount.HasValue == false ? "0.00" : dt.Amount.Value.ToString("N"),
						   ReceiptNo = r.TransCode == null ? "" : $"{r.TransCode}/{r.TransID}",
                           PaymentInitDate = dt.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
                           TransReference = dt.RetrievalReferenceNo == null ? "" : dt.RetrievalReferenceNo,
						   TellerID = bu.TellerId,
						   //TellerName = bu.TellerName,
						   BranchCode = br.BranchCode,
						   BranchName = br.BranchName,
						   TransNarration = dt.Narration,
						   PaymentDate = dt.DateSuccessful.HasValue ? dt.DateSuccessful.Value.ToString("dd/MMM/yyyy y hh:MM:ss tt") : "",
						   PaymentStatus = dt.DateSuccessful.HasValue ? "Success" : "Not Completed",

					   }).ToList();
			}
			else if (!startTime.HasValue && endTime.HasValue)
			{
				rpt = (from b in _billRepository.TableNoTracking
					   join dt in _dailyTransactionRepository.TableNoTracking on b.Id equals dt.BillId into billTrans
					   from dt in billTrans.DefaultIfEmpty()
					   join r in _receiptRepository.TableNoTracking on dt.Id equals r.TransactionId into rcptTrans
					   from r in rcptTrans.DefaultIfEmpty()
					   join bu in _branchUserRepository.TableNoTracking on dt.CreatedBy equals bu.UserId into brUserTrans
					   from bu in brUserTrans.DefaultIfEmpty()
					   join br in _branchRepository.TableNoTracking on bu.BranchId equals br.Id into brUserBranch
					   from br in brUserBranch.DefaultIfEmpty()
					   where dt.Created.Date == endTime.Value.Date// && dt.Created <= endTime
					   orderby dt.Created descending
					   select new ReportItem
					   {
						   AgencyCode = b.AgencyCode,
						   Currency = b.Currency,
						   RevenueCode = b.RevenueCode,
						   BillReferenceNo = b.BillReferenceNo,
						   TaxPayerName = b.PayerName,
						   BillAmount = b.BillAmount.ToString("N"),
						   BillGenDate = b.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
						   TaxPayerId = b.PayerID,
						   AmountPaid = dt.Amount.HasValue == false ? "0.00" : dt.Amount.Value.ToString("N"),
						   ReceiptNo = r.TransCode == null ? "" : $"{r.TransCode}/{r.TransID}",
                           PaymentInitDate = dt.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
                           TransReference = dt.RetrievalReferenceNo == null ? "" : dt.RetrievalReferenceNo,
						   TellerID = bu.TellerId,
                           BranchCode = br.BranchCode,
						   BranchName = br.BranchName,
						   TransNarration = dt.Narration,
						   PaymentDate = dt.DateSuccessful.HasValue ? dt.DateSuccessful.Value.ToString("dd/MMM/yyyy hh:MM:ss tt") : "",
						   PaymentStatus = dt.DateSuccessful.HasValue ? "Success" : "Not Completed",

					   }).ToList();
			}
			else
			{
				rpt = (from b in _billRepository.TableNoTracking
					   join dt in _dailyTransactionRepository.TableNoTracking on b.Id equals dt.BillId into billTrans
					   from dt in billTrans.DefaultIfEmpty()
					   join r in _receiptRepository.TableNoTracking on dt.Id equals r.TransactionId into rcptTrans
					   from r in rcptTrans.DefaultIfEmpty()
					   join bu in _branchUserRepository.TableNoTracking on dt.CreatedBy equals bu.UserId into brUserTrans
					   from bu in brUserTrans.DefaultIfEmpty()
					   join br in _branchRepository.TableNoTracking on bu.BranchId equals br.Id into brUserBranch
					   from br in brUserBranch.DefaultIfEmpty()
					   orderby dt.Created descending
					   select new ReportItem
					   {
						   PayerType =b.PayerType,
                           AgencyCode = b.AgencyCode,
						   Currency = b.Currency,
						   RevenueCode = b.RevenueCode,
						   BillReferenceNo = b.BillReferenceNo,
						   TaxPayerName = b.PayerName==null?"": b.PayerName.ToUpper(),
						   BillAmount = b.BillAmount.ToString("N"),
						   BillGenDate = b.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
						   TaxPayerId = b.PayerID,
						   AmountPaid = dt.Amount.HasValue == false ? "0.00" : dt.Amount.Value.ToString("N"),
						   ReceiptNo = r.TransCode == null ? "" : $"{r.TransCode}/{r.TransID}",

						   TransReference = dt.RetrievalReferenceNo == null ? "" : dt.RetrievalReferenceNo,
						   TellerID = bu.TellerId,
						   PaymentInitDate = dt.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
						   BranchCode = br.BranchCode,
						   BranchName = br.BranchName,
						   TransNarration = dt.Narration,
						   PaymentDate = dt.DateSuccessful.HasValue ? dt.DateSuccessful.Value.ToString("dd/MMM/yyyy hh:MM:ss tt") : "",
						   PaymentStatus = dt.DateSuccessful.HasValue ? "Success" : "Not Completed",

					   }).ToList();
			}

			return rpt;
		}
		public IList<ReportItem> GetBillCollectionReports ( DateTime? startTime = null, DateTime? endTime = null )
		{
			var rpt = new List<ReportItem>();

			if (startTime.HasValue && endTime.HasValue)
			{
				rpt = (from b in _billRepository.TableNoTracking
					   join dt in _dailyTransactionRepository.TableNoTracking on b.Id equals dt.BillId into billTrans
					   from dt in billTrans.DefaultIfEmpty()
					   join r in _receiptRepository.TableNoTracking on dt.Id equals r.TransactionId into rcptTrans
					   from r in rcptTrans.DefaultIfEmpty()
					   join bu in _branchUserRepository.TableNoTracking on dt.CreatedBy equals bu.UserId into brUserTrans
					   from bu in brUserTrans.DefaultIfEmpty()
					   join br in _branchRepository.TableNoTracking on bu.BranchId equals br.Id into brUserBranch
					   from br in brUserBranch.DefaultIfEmpty()
					   where dt.DateSuccessful >= startTime && dt.DateSuccessful <= endTime
					   select new ReportItem
					   {
						   AgencyCode = b.AgencyCode,
						   Currency = b.Currency,
						   RevenueCode = b.RevenueCode,
						   BillReferenceNo = b.BillReferenceNo,
						   TaxPayerName = b.PayerName,
						   BillAmount = b.BillAmount.ToString("N"),
						   BillGenDate = b.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
						   TaxPayerId = b.PayerID,
						   AmountPaid = dt.Amount.HasValue == false ? "0.00" : dt.Amount.Value.ToString("N"),
						   ReceiptNo = r.TransCode == null ? "" : $"{r.TransCode}/{r.TransID}",

						   TransReference = dt.RetrievalReferenceNo == null ? "" : dt.RetrievalReferenceNo,
						   TellerID = bu.TellerId,
                           PaymentInitDate = dt.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
                           BranchCode = br.BranchCode,
						   BranchName = br.BranchName,
						   TransNarration = dt.Narration,
						   PaymentDate = dt.DateSuccessful.HasValue ? dt.DateSuccessful.Value.ToString("dd/MMM/yyyy hh:MM:ss tt") : "",


					   }).ToList();

			}
			else
			{
				rpt = (from b in _billRepository.TableNoTracking
					   join dt in _dailyTransactionRepository.TableNoTracking on b.Id equals dt.BillId into billTrans
					   from dt in billTrans.DefaultIfEmpty()
					   join r in _receiptRepository.TableNoTracking on dt.Id equals r.TransactionId into rcptTrans
					   from r in rcptTrans.DefaultIfEmpty()
					   join bu in _branchUserRepository.TableNoTracking on dt.CreatedBy equals bu.UserId into brUserTrans
					   from bu in brUserTrans.DefaultIfEmpty()
					   join br in _branchRepository.TableNoTracking on bu.BranchId equals br.Id into brUserBranch
					   from br in brUserBranch.DefaultIfEmpty()

					   select new ReportItem
					   {
						   AgencyCode = b.AgencyCode,
						   Currency = b.Currency,
						   RevenueCode = b.RevenueCode,
						   BillReferenceNo = b.BillReferenceNo,
						   TaxPayerName = b.PayerName,
						   BillAmount = b.BillAmount.ToString("N"),
						   BillGenDate = b.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
						   TaxPayerId = b.PayerID,
						   AmountPaid = dt.Amount.HasValue == false ? "0.00" : dt.Amount.Value.ToString("N"),
						   ReceiptNo = r.TransCode == null ? "" : $"{r.TransCode}/{r.TransID}",

						   TransReference = dt.RetrievalReferenceNo == null ? "" : dt.RetrievalReferenceNo,
						   TellerID = bu.TellerId,
                           PaymentInitDate = dt.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
                           BranchCode = br.BranchCode,
						   BranchName = br.BranchName,
						   TransNarration = dt.Narration,
						   PaymentDate = dt.DateSuccessful.HasValue ? dt.DateSuccessful.Value.ToString("dd/MMM/yyyy hh:MM:ss tt") : "",


					   }).ToList();

			}


			return rpt;
		}

	}
}
