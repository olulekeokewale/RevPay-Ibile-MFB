using Acds.RevPayClient.Qore;
using Acds.RevPayClient.Qore.Requests;
using Acds.RevPayClient.Services.BillManagement;
using Acds.RevPayClient.Services.CbaTransactions;
using Acds.RevPayClient.WebApi.Models.Qore;
using Microsoft.AspNetCore.Mvc;

namespace Acds.RevPayClient.WebApi.Controllers
{
	[ApiVersion("0.0.1")]
	[ApiController]
	[Route("/Qore/")]
	public class QoreController : Controller
	{
		private readonly IQoreClient _qoreClient;
		private readonly QoreSetting _qoreSettings;
		public readonly ITransactionService _transactionService;
		public readonly IBillMgmtService _billMgmtService;
		public QoreController(IQoreClient qoreClient, QoreSetting qoreSettings, ITransactionService transactionService, IBillMgmtService billMgmtService)
		{
			_qoreClient = qoreClient;
			_qoreSettings = qoreSettings;
			_transactionService = transactionService;
			_billMgmtService = billMgmtService;
		}

		[HttpGet("getbalance")]
		public async Task<JsonResult> BalanceEnquiry(string accountNo)
		{
			var request = new BalanceEnqRequest();
			request.ComputeWithdrawableBalance = true;
			request.AuthToken = _qoreSettings.AuthenticationKey;
			request.AccountNumber = accountNo;
			var response = await _qoreClient.GetBalance(request);

			return Json(response);
		}

		[HttpPost("postdebit")]
		public async Task<JsonResult> PostDebit(BillPaymentRequest request)
		{
			var qrtransaction = new Qore.Requests.TransactionRequest();
			var bill = _billMgmtService.GetBillGenerated(request.BillReferenceNo);
			var tranxs = _transactionService.GetDailyTransaction(request.TransactionId);

			qrtransaction.RetrievalReference = _transactionService.GenerateRetrievalReferenceNo(bill.RevenueCode);
			qrtransaction.Narration = _transactionService.GenerateNarration(bill.RevenueCode, bill.PayerID, bill.BillReferenceNo, bill.PayerName);
			qrtransaction.Amount = tranxs.Amount.Value;


			var debitRequest = new DebitRequest(_qoreSettings.AuthenticationKey, qrtransaction.RetrievalReference, _qoreSettings.DrGLAccount, _qoreSettings.NibssCode, qrtransaction.Amount, 0, _qoreSettings.DrGLAccount, qrtransaction.Narration);

			var response = await _qoreClient.PostDebit(debitRequest);
			return Json(response);
		}


		[HttpPost("postcredit")]
		public async Task<JsonResult> PostCredit(BillPaymentRequest request)
		{
			var qrtransaction = new Qore.Requests.TransactionRequest();
			var bill = _billMgmtService.GetBillGenerated(request.BillReferenceNo);
			var tranxs = _transactionService.GetDailyTransaction(request.TransactionId);

			qrtransaction.RetrievalReference = _transactionService.GenerateRetrievalReferenceNo(bill.RevenueCode);
			qrtransaction.Narration = _transactionService.GenerateNarration(bill.RevenueCode, bill.PayerID, bill.BillReferenceNo, bill.PayerName);
			qrtransaction.Amount = tranxs.Amount.Value;


			var creditRequest = new CreditRequest(_qoreSettings.AuthenticationKey, qrtransaction.RetrievalReference, _qoreSettings.SourceGL, _qoreSettings.NibssCode, qrtransaction.Amount, 0, _qoreSettings.DrGLAccount, qrtransaction.Narration);

			var response = await _qoreClient.PostCredit(creditRequest);
			return Json(response);
		}
	}
}
