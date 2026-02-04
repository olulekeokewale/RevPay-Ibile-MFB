using Acds.Core;
using Acds.Core.AccessManagement.Data;
using Acds.Core.AccessManagement.Services;
using Acds.Core.AccessManagement.Users;
using Acds.Core.CommonHelper;
using Acds.RevPayClient.DataAccess.Repositories;
using Acds.RevPayClient.Domain.BusinessObjects.Bills;
using Acds.RevPayClient.Domain.BusinessObjects.Collections;
using Acds.RevPayClient.Domain.Repositories.Bills;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.RevPayApis.Bills;
using Acds.RevPayClient.Services.BillManagement;
using Acds.RevPayClient.Services.Branches;
using Azure.Core;
using FluentMigrator.Runner.Processors.Firebird;
using log4net;
using System.Security.Claims;


namespace Acds.RevPayClient.Services.CbaTransactions
{
	public class TransactionService : ITransactionService
	{
		private static readonly ILog Log = LogManager.GetLogger(typeof(TransactionService));
		public readonly ITransactionRepository _transactionRepository;
		public readonly IBillRepository _billRepository;
		public readonly IDailyTransactionRepository _dailyTransactionRepository;
		public readonly IUserRepository _userRepository;
		private readonly IReceiptRepository _receiptRepository;
		private readonly RevPayClientDbContext _dbContext;
		private readonly IQoreClient _qoreClient;

        private readonly IBillMgmtService _billMgmtService;
        private readonly IEbsRcmService _ebsRcmService;
        private readonly IUserService _userService;
        private readonly IBranchService _branchService;
        private readonly EbsRcmSettings _ebsRcmSettings;

        public TransactionService ( IReceiptRepository receiptRepository, IBillRepository billRepository, ITransactionRepository transactionRepository, IDailyTransactionRepository dailyTransactionRepository, IUserRepository userRepository, IUserService userService, IBranchService branchService, IBillMgmtService billMgmtService,
            IEbsRcmService ebsRcmService,  EbsRcmSettings ebsRcmSettings, IQoreClient qoreClient, RevPayClientDbContext dbContext )
		{
			_transactionRepository = transactionRepository;
			_dailyTransactionRepository = dailyTransactionRepository;
			_billRepository = billRepository;
			_receiptRepository = receiptRepository;
			_userRepository = userRepository;
			_qoreClient = qoreClient;
			_dbContext = dbContext;

            _userService = userService;
            _branchService = branchService;
            _billMgmtService = billMgmtService;
            _ebsRcmService = ebsRcmService;
            _ebsRcmSettings = ebsRcmSettings;
        }
		public AuthorizeTransactionResponse AuthorizedTransaction ( AuthorizeTransactionRequest request )
		{
			var response = new AuthorizeTransactionResponse();
			var trans = _dailyTransactionRepository
							.Table.Where(t => t.Id == request.TransactionID
								).FirstOrDefault();

			var exist = trans != null;

			if (!exist)
			{
				response.StatusMessage = "Transaction cannot be found.";
				response.Status = "Failed";
				return response;
			}

			if (trans != null && trans.TransactionStatus == "NEW")
				trans.RetrievalReferenceNo = GenerateRetrievalReferenceNo(DateTime.Now.ToString("ddMMyyyy"));
			trans.Narration = GenerateNarration(request.RevenueCode, request.PayerId, request.BillReferenceNo, request.PayerName);
			trans.LastModifiedBy = trans.AuthorizedBy = request.ApproverID;
			trans.BankNote += request.Remark;
			trans.DateAuthorized = trans.Updated = DateTime.Now;
			trans.TransactionStatus = "APPROVED";
			trans.IsAuthorized = true;

			_dailyTransactionRepository.Update(trans);
			response.TransactionAmount = trans.Amount.Value.ToString("N");
			response.DateAuthorized = trans.DateAuthorized.Value.ToString("dd/MMM/yyyy");
			response.Status = "Success";
			response.StatusMessage = "Transaction Approved";
			response.RetrievalReferenceNo = trans.RetrievalReferenceNo;

			return response;
		}

		public CreateTransactionResponse CreateTransaction ( CreateTransactionRequest request )
		{
			var response = new CreateTransactionResponse();

			if (request.TransactionId > 0)
			{
                var exist = _dailyTransactionRepository
                            .Table.Where(t => t.Id == request.TransactionId
                                       )
                                .FirstOrDefault() != null;

				if (exist)
				{
					var trans = _dailyTransactionRepository.Table.Where(t => t.Id == request.TransactionId).FirstOrDefault();
					if (trans.TransactionStatus != "NEW")
					{
						response.TransactionId = trans.Id;
						response.StatusMessage = "Transaction cannot be duplicated.";
						response.Status = "Failed";
						response.TransactionReferenceNo = trans.RetrievalReferenceNo;
						return response;
					}
                    else if (request.Amount != trans.Amount)
                    {
                        //update the new amount to be paid
                        trans.Amount = request.Amount;
						trans.LastModifiedBy = request.RequestBy;
						trans.Updated = DateTime.Now;
                        _dailyTransactionRepository.Update( trans );
                        response.TransactionId = trans.Id;
                        response.StatusMessage = "Transaction saved";
                        response.Status = "Success";
                    }
					else
					{
                        response.TransactionId = trans.Id;
                        response.StatusMessage = "Transaction saved";
                        response.Status = "Success";
                    }

                }
				else
				{
                    var transaction = new DailyTransaction(request.BillId, request.BillReferenceNo, request.BillType, request.TransactionToken, request.Narration, request.CurrencyCode, request.BankNote, request.Amount, request.RequestBy, request.BranchCode);
                    var trxn = _dailyTransactionRepository.Insert(transaction);
                    //_dbContext.SaveChanges();
                    response.TransactionId = trxn.Id;
                    response.StatusMessage = "Transaction saved";
                    response.Status = "Success";

                }

            }
			else
			{
                var transaction = new DailyTransaction(request.BillId, request.BillReferenceNo, request.BillType, request.TransactionToken, request.Narration, request.CurrencyCode, request.BankNote, request.Amount, request.RequestBy, request.BranchCode);

                var trxn = _dailyTransactionRepository.Insert(transaction);
                //_dbContext.SaveChanges();
                response.TransactionId = trxn.Id;
                response.StatusMessage = "Transaction saved";
                response.Status = "Success";
            }


		

            //response.TransactionReferenceNo = trans.RetrievalReferenceNo;


            return response;
		}

		public IList<BillTransaction> GetTransactions ()
		{
			try
			{
				//var bills = _billRepository.TableNoTracking.ToList();																	
				var users = _userRepository.TableNoTracking.ToList();
				var tempMerger = (from b in _billRepository.TableNoTracking
								  join t in _dailyTransactionRepository.TableNoTracking
										 on b.BillReferenceNo equals t.BillReferenceNo
										 orderby t.Created descending
                                  select new BillTransaction
								  {

									  AgencyCode = b.AgencyCode,
									  AppliedDate = b.AppliedDate,
									  AssessmentRefNo = b.AssessmentRefNo,
									  BillReferenceNo = b.BillReferenceNo,
									  BillType = b.BillType,
									  CreatedBy = t.CreatedBy,
									  BillAmount = b.BillAmount.ToString("N"),
									  CurrencyCode = b.Currency,
									  LastModifiedBy = b.LastModifiedBy,
									  PayerID = b.PayerID,
									  PayerNames = b.PayerName,
									  RevenueCode = b.RevenueCode,
									  Created = t.Created.ToString("dd/MMM/yyyy hh:mm:ss"),
									  // = b.Updated.ToString("dd/MMM/yyyy hh:mm:ss"),
									  BillStatus = b.BillStatus,
                                      TransactionAmount = t.Amount == null ? "0.00" : t.Amount.Value.ToString("N"),
									  TransactionId =t.Id,
                                      //Trxn = new DailyTransaction
                                      //{
                                      // //Id = t.Id,
                                      // //Created = t.Created,
                                      // //CreatedBy = t.CreatedBy,
                                      // //Amount = t.Amount,
                                      AuthorizedBy = t.AuthorizedBy,
                                      // //BankNote = t.BankNote,
                                      // //BillId = t.BillId,
                                      // //BillReferenceNo = t.BillReferenceNo,
                                      // //BillType = t.BillType,
                                      // //BranchCode = t.BranchCode,
                                      // //CurrencyCode = t.CurrencyCode,

                                      DateAuthorized = t.DateAuthorized.HasValue ? t.DateAuthorized.Value.ToString("dd/MMM/yyyy hh:mm:ss"): "",
                                      DateSuccessful = t.DateSuccessful.HasValue ? t.DateSuccessful.Value.ToString("dd/MMM/yyyy hh:mm:ss") : "",
                                      IsAuthorized = t.IsAuthorized ?"Yes":"No",
                                      // //LastModifiedBy = t.LastModifiedBy,
                                      Narration = t.Narration,
                                      // //PayerID = t.PayerID,
                                      PaymentPushed = t.PaymentPushed ? "Yes" : "No",
                                      RetrievalReferenceNo = t.RetrievalReferenceNo,
                                      TransactionStatus = t.TransactionStatus,
                                      //TransactionToken = t.TransactionStatus

                                      //}
                                  }).ToList();

				var results = tempMerger.Select(( trx ) => new BillTransaction
				{
					PayerID = trx.PayerID,
					TransactionId = trx.TransactionId  ,
					BillReferenceNo = trx.BillReferenceNo,
					AssessmentRefNo = trx.AssessmentRefNo,
					CurrencyCode = trx.CurrencyCode,
					BillType = trx.BillType,
					AgencyCode = trx.AgencyCode,
					RevenueCode = trx.RevenueCode,
					AppliedDate = trx.AppliedDate,
					BillStatus = trx.BillStatus,
					BillAmount = trx.BillAmount.ToString(),
					CreatedBy = users.Where(u => u.Id.ToUpper() == trx.CreatedBy.ToUpper()).FirstOrDefault() == null ? "" :
								  users.Where(u => u.Id.ToUpper() == trx.CreatedBy.ToUpper()).FirstOrDefault().UserName,
					BranchCode = trx.BranchCode,
					TransactionAmount =  trx.TransactionAmount == null ? "0.00" : trx.TransactionAmount,
					RetrievalReferenceNo = trx.RetrievalReferenceNo == null ? "" : trx.RetrievalReferenceNo == null ? "" : trx.RetrievalReferenceNo,
					Narration = trx.Narration == null ? "" : trx.Narration,
					//BankNote = trx.Trxn == null ? "" : trx.Trxn.BankNote,
					IsAuthorized = trx.IsAuthorized  ,
					PaymentPushed = trx.PaymentPushed ,
					TransactionStatus = trx.TransactionStatus,// NEW, AUTHORIZED, COMPLETED ,PAYMENT PENDING
					DateCreated = trx.Created,
					AuthorizedBy = trx.AuthorizedBy == null ? "" : users.Where(u => u.Id.ToUpper() == trx.AuthorizedBy.Trim().ToUpper()).FirstOrDefault() == null ? "" : 
					users.Where(u => u.Id.ToUpper() == trx.AuthorizedBy.Trim().ToUpper()).FirstOrDefault().UserName,
					DateSuccessful = trx.DateSuccessful ,
					DateAuthorized =  trx.DateAuthorized ,
					//Created = trx.Trxn == null ? "" : trx.Trxn.Created.ToString("dd/MMM/yyyy hh:MM:ss tt"),
				}).ToList();


				// results = results.OrderByDescending(o => o.DateCreated).ToList();
				return results;
			}
			catch (Exception ex)
			{
				//throw new AcdsException("Error getting transactions", ex);
				Log.Error(ex);

            }
			return new List<BillTransaction>();
		}
		public BillTransaction? GetTransaction ( Int64 trxnId )
		{
			return (from b in _billRepository.TableNoTracking
					join t in _dailyTransactionRepository.TableNoTracking
				   on b.BillReferenceNo equals t.BillReferenceNo
					where t.Id == trxnId
					select new BillTransaction
					{
						PayerID = b.PayerID,
						PayerNames = b.PayerName,
						TransactionId = t.Id,
						BillReferenceNo = b.BillReferenceNo,
						AssessmentRefNo = b.AssessmentRefNo,
						CurrencyCode = b.Currency,
						BillType = b.BillType,
						AgencyCode = b.AgencyCode,
						RevenueCode = b.RevenueCode,
						AppliedDate = b.AppliedDate,
						BillStatus = b.BillStatus,
						BillAmount = b.BillAmount.ToString("N"),
						BranchCode = t.BranchCode,
						TransactionAmount = t.Amount == null ? "0.00" : t.Amount.Value.ToString("N"),
						RetrievalReferenceNo = t.RetrievalReferenceNo == null ? "" : t.RetrievalReferenceNo,
						Narration = t.Narration,
						BankNote = t.BankNote,
						IsAuthorized = t.IsAuthorized ? "Yes" : "No",
						PaymentPushed = t.PaymentPushed ? "Yes" : "No",
						TransactionStatus = t.TransactionStatus,// NEW, AUTHORIZED, COMPLETED ,PAYMENT PENDING
						DateCreated = t.Created.ToString("dd/MMM/yyyy"),
						CreatedBy = t.CreatedBy,
						AuthorizedBy = t.AuthorizedBy == null ? "" : t.AuthorizedBy,
						DateSuccessful = t.DateSuccessful == null ? "" : t.DateSuccessful.Value.ToString("dd/MMM/yyyy"),
						DateAuthorized = t.DateAuthorized == null ? "" : t.DateAuthorized.Value.ToString("dd/MMM/yyyy"),
						Created = t.Created.ToString("dd/MMM/yyyy"),

					})?.FirstOrDefault();
		}

		public DailyTransaction? GetDailyTransaction ( Int64 trxnId )
		{
			return (from t in _dailyTransactionRepository.TableNoTracking
					where t.Id == trxnId
					select t)?.FirstOrDefault();
		}
		public DailyTransaction? GetDailyTransaction ( string billRef )
		{
			return (from t in _dailyTransactionRepository.TableNoTracking
					where t.BillReferenceNo == billRef && t.TransactionStatus == "NEW"
					select t)?.FirstOrDefault();
		}

		public RejectTransactionResponse RejectTransaction ( AuthorizeTransactionRequest request )
		{
			var response = new RejectTransactionResponse();
			var trans = _dailyTransactionRepository
							.Table.Where(t => t.BillReferenceNo == request.BillReferenceNo
												&& t.TransactionStatus == "NEW"
								).FirstOrDefault();
			var exist = true;

			if (trans != null && trans.TransactionStatus == "NEW")
				exist = false;


			if (!exist)
			{
				response.StatusMessage = "Transaction cannot be found.";
				response.Status = "Failed";
				return response;
			}
			//trans.RetrievalReferenceNo = GenerateRetrievalReferenceNo(DateTime.Now.ToString("ddMMyyyy"));
			//trans.Narration = GenerateNarration (trans.PayerID, trans.BillReferenceNo)
			trans.LastModifiedBy = trans.AuthorizedBy = request.ApproverID;
			trans.BankNote += request.Remark;

			trans.Updated = DateTime.Now;
			trans.TransactionStatus = "REJECTED";
			_dailyTransactionRepository.Update(trans);

			return response;
		}

		public UpdateTransactionResponse UpdateTransaction ( TransactionRequest request )
		{
			var response = new UpdateTransactionResponse();


			return response;
		}

		public string GenerateRetrievalReferenceNo ( string code )
		{
			string refNo = CommonHelper.EnsureMaximumLength(code + CommonHelper.GenerateRandomDigitCode(6), 12);

			return refNo;
		}

		public string GenerateNarration ( string revenueCode, string payerId, string billReferenceNo, string payerName )
		{
			//B.   4010001 by C-1172544 / 11725441 - 3708968 - 160 / A - STAR HOTEL
			//	4010001: The Revenue Code
			//	C - 1172444: Payer Id
			//	11725441 - 3708968 - 160: Bill Reference
			//	A STAR HOTEL: Name of the Payer

			var name = payerName.Length > 50 ? payerName.Substring(0, 50) : payerName;

            return $"{revenueCode} by {payerId}/{billReferenceNo}/{name}";
		}


		public string GenerateNarration ( string revenueCode, string payerId, string billReferenceNo, string payerName, string tellerID )
		{
            //B.   4010001 by C-1172544 / 11725441 - 3708968 - 160 / A - STAR HOTEL
            //	4010001: The Revenue Code
            //	C - 1172444: Payer Id
            //	11725441 - 3708968 - 160: Bill Reference
            //	A STAR HOTEL: Name of the Payer
            var name = payerName.Length > 50 ? payerName.Substring(0, 50) : payerName;
            return $"{revenueCode} by {payerId}/{billReferenceNo}/{name}/{tellerID}";
		}

		public async Task<DailyTransaction?> GetUnAuthTransactionByBillRef ( string billReferenceNo )
		{
			if (string.IsNullOrEmpty(billReferenceNo))
				return null;

			return await (from t in _dailyTransactionRepository.TableNoTracking
						  where t.BillReferenceNo == billReferenceNo && t.TransactionStatus == "NEW"
						  select t)?.FirstOrDefaultAsync();
		}

		public async Task SaveReceipt ( long transactionId, string payerID, string billReferenceNo, string retrievalReferenceNo, string transID, string transCode, string receiptNumber, string createdBy )
		{
			try
			{
				var receiptExist = _receiptRepository.TableNoTracking.Where(r => r.TransactionId == transactionId).FirstOrDefault();
				if (receiptExist != null)
					throw new AcdsException("Receipt already exist for this transaction");

				receiptExist = _receiptRepository.TableNoTracking.Where(r => r.BillReferenceNo == billReferenceNo && r.TransID.Equals(transID) && r.TransCode.Equals(transCode)).FirstOrDefault();
				if (receiptExist != null)
					throw new AcdsException("Receipt already exist for this transaction");

				var receipt = new Receipt(transactionId, payerID, billReferenceNo, transID, transCode, receiptNumber, createdBy);

				await _receiptRepository.InsertAsync(receipt);
			}
			catch (Exception ex)
			{
				throw new AcdsException("Error saving receipt", ex);
			}



		}

		public async Task UpdatePushNoticationStatus ( long transactionId, string? userId )
		{
			var transExist = _dailyTransactionRepository.Table.Where(r => r.Id == transactionId).FirstOrDefault();
			if (transExist == null)
				throw new AcdsException("Transaction does not exist for this transaction id");

			transExist.PaymentPushed = true;
			transExist.LastModifiedBy = userId;
			transExist.DateSuccessful = transExist.Updated = DateTime.Now;
			transExist.TransactionStatus = "COMPLETED";
			await _dailyTransactionRepository.UpdateAsync(transExist);




		}

		public TransactionReceipt GetReceipt ( long transactionId )
		{
			var receiptExist = _receiptRepository.TableNoTracking.Where(r => r.TransactionId == transactionId).FirstOrDefault();
			if (receiptExist == null)
				throw new AcdsException("Receipt does not exist for this transaction");

			var receipt = new TransactionReceipt();
			var bill = _billRepository.TableNoTracking.Where(b => b.BillReferenceNo == receiptExist.BillReferenceNo).FirstOrDefault();
			var dtrnx = _dailyTransactionRepository.TableNoTracking.Where(b => b.Id == transactionId).FirstOrDefault();

			if (dtrnx == null)
			{
				var trnx = _transactionRepository.TableNoTracking.Where(b => b.Id == transactionId).FirstOrDefault();
				receipt.RetrievalReference = trnx.RetrievalReferenceNo;
				receipt.TransactionAmount = trnx.Amount.ToString("N");
				receipt.Currency = trnx.CurrencyCode;
				receipt.CollectedBy = trnx.CreatedBy;
				receipt.AuthorizedBy = trnx.AuthorizedBy;

			}
			else
			{
				receipt.RetrievalReference = dtrnx.RetrievalReferenceNo;
				receipt.TransactionAmount = dtrnx.Amount == null ? "0.00" : dtrnx.Amount.Value.ToString("N");
				receipt.Currency = dtrnx.CurrencyCode;
				receipt.CollectedBy = dtrnx.CreatedBy;
				receipt.AuthorizedBy = dtrnx.AuthorizedBy;
			}
			receipt.ReceiptID = receiptExist.Id;
			receipt.TransID = receiptExist.TransID;
			receipt.TransCode = receiptExist.TransCode;
			receipt.PayerID = receiptExist.PayerID;
			receipt.PayerName = bill.PayerName;
			receipt.BillReferenceNo = receiptExist.BillReferenceNo;
			receipt.ReceiptUrl = receiptExist.ReceiptNumber;
			return receipt;
		}

		public TransactionReceipt GetReceiptByReceiptId ( long receiptId )
		{
			var receiptExist = _receiptRepository.TableNoTracking.Where(r => r.Id == receiptId).FirstOrDefault();
			if (receiptExist == null)
				throw new AcdsException("Receipt does not exist for this transaction");

			var receipt = new TransactionReceipt();
			var bill = _billRepository.TableNoTracking.Where(b => b.BillReferenceNo == receiptExist.BillReferenceNo).FirstOrDefault();
			var dtrnx = _dailyTransactionRepository.TableNoTracking.Where(b => b.Id == receiptExist.TransactionId).FirstOrDefault();

			if (dtrnx == null)
			{
				var trnx = _transactionRepository.TableNoTracking.Where(b => b.Id == receiptExist.TransactionId).FirstOrDefault();
				receipt.RetrievalReference = trnx.RetrievalReferenceNo;
				receipt.TransactionAmount = trnx.Amount.ToString("N");
				receipt.Currency = trnx.CurrencyCode;
				receipt.CollectedBy = trnx.CreatedBy;
				receipt.AuthorizedBy = trnx.AuthorizedBy;

			}
			else
			{
				receipt.RetrievalReference = dtrnx.RetrievalReferenceNo;
				receipt.TransactionAmount = dtrnx.Amount == null ? "0:00" : dtrnx.Amount.Value.ToString("N");
				receipt.Currency = dtrnx.CurrencyCode;
				receipt.CollectedBy = dtrnx.CreatedBy;
				receipt.AuthorizedBy = dtrnx.AuthorizedBy;
			}
			receipt.ReceiptID = receiptExist.Id;
			receipt.TransID = receiptExist.TransID;
			receipt.TransCode = receiptExist.TransCode;
			receipt.PayerID = receiptExist.PayerID;
			receipt.PayerName = bill.PayerName;
			receipt.BillReferenceNo = receiptExist.BillReferenceNo;
			receipt.ReceiptUrl = receiptExist.ReceiptNumber;
			return receipt;
		}

		public DailyTransaction? GetTransaction ( string transRef )
		{
			return _dailyTransactionRepository
							 .Table.Where(t => t.RetrievalReferenceNo == transRef
								 ).FirstOrDefault();
		}

		public async Task<TransactionResponse?> GetTransactionEnquiry ( string tranRef, string transactionType , string accountNo)
		{

			var transaction = this.GetTransaction(tranRef);


			if (transaction == null)
			{
				//Transaction is null
				Log.Debug(string.Format("GetTransactionEnquiry=> Transaction not found :::::=> {0 }", tranRef));
				return new TransactionResponse() { RetrievalReferenceNo = tranRef, Status = "Failed", StatusMessage = "Transaction not found" };
			}

			//post enquiry to Qore here to get latest status

			var enqReuest = new Qore.Requests.TransactionRequest()
			{
				TransactionDate = transaction.Created.ToString("yyyy-MM-dd"),
				RetrievalReference = transaction.RetrievalReferenceNo,
				TransactionType = transactionType,
                AccountToCredit = accountNo,
				//AuthToken = _qoreClient.Aut
            };

			var response = await _qoreClient.GetTransaction(enqReuest);

			if (response == null)
			{
				Log.Debug(string.Format("GetTransactionEnquiry=> Qore response is null :::::=> {0}", tranRef));
				return new TransactionResponse() { RetrievalReferenceNo = tranRef, Status = "Failed", StatusMessage = "No response from bank" };
			}



			return new TransactionResponse()
			{
				RetrievalReferenceNo = tranRef,
				Status = response.Status,
				StatusMessage = response.StatusMessage
			};
		}
        public async Task<TransactionResponse> AuthorizeTransactionAsync ( TransactionRequest request, string userId, string tellerId )
        {
       

            var tranxs = this.GetDailyTransaction(request.TransactionId);
            if (tranxs == null)
            {
                Log.Debug("Transactions => AuthorizeTransactionAsync :::>  Authorization not successful ..." + "Unknown Transaction. Transaction not found!");
                return new TransactionResponse { Status = "Failed", StatusMessage = "Unknown Transaction. " };
            }

            var postingTeller = await _branchService.GetUserTellerByUserID(tranxs.CreatedBy);
            var bill = _billMgmtService.GetBillGenerated(tranxs.BillReferenceNo);
            var billValidation = await _ebsRcmService.ValidateReference(
                bill.BillReferenceNo, bill.BillType, null, tellerId, bill.Currency, "");

            if (billValidation.CreditAccount == null)
            {
                Log.Debug("Transactions => AuthorizeTransactionAsync :::>  Authorization not successful ..." + "You cannot collect this bill. Credit Account not available!");
                return new TransactionResponse { Status = "Failed", StatusMessage = "You cannot collect this bill. Credit Account not available!" };
            }

            

            var tellerIDLength = postingTeller.TellerID.Length;

            // Build BankOne transaction
            var qrTransaction = new Qore.Requests.TransactionRequest
            {
                AccountToCredit = billValidation.CreditAccount,
                RetrievalReference = this.GenerateRetrievalReferenceNo(bill.RevenueCode),
                Narration = this.GenerateNarration(
                    bill.RevenueCode,
                    bill.PayerID,
                    bill.BillReferenceNo,
                    bill.PayerName[..^(tellerIDLength + 1)],
                    postingTeller.TellerID),
                Amount = tranxs.Amount ?? 0
            };

            Log.Debug("Posting transaction to BankOne...");
            var bankResponse = await _qoreClient.PostTransaction(qrTransaction);

            if (!bankResponse.Status.Equals("Success", StringComparison.OrdinalIgnoreCase))
            {
                Log.Debug("Transactions => AuthorizeTransactionAsync :::>  Authorization not successful ... " + $"Posting to BankOne failed: {bankResponse.StatusMessage}");
                return new TransactionResponse { Status = "Failed", StatusMessage = $"Posting to BankOne failed: {bankResponse.StatusMessage}" };
            }


            Log.Debug("BankOne post successful. Proceeding with authorization...");

            var authRequest = new AuthorizeTransactionRequest(
                tranxs.Id, bill.BillReferenceNo, request.Remark,
                bill.RevenueCode, bill.PayerID, bill.PayerName, userId);

            var authResponse = this.AuthorizedTransaction(authRequest);

            if (!authResponse.Status.Equals("Success", StringComparison.OrdinalIgnoreCase))
            {
                Log.Debug("Transactions => AuthorizeTransactionAsync :::>  Authorization not successful ... " + $"Authorization on RevPayClient failed: {authResponse.StatusMessage}");
                return new TransactionResponse { Status = "Failed", StatusMessage = $"Posting to BankOne failed: {authResponse.StatusMessage}" };
            }
            //  return Fail($"Authorization failed: {authResponse.StatusMessage}");

            Log.Debug("Authorization successful. Pushing payment notification...");

            var notification = await _ebsRcmService.PushPaymentNotification(
                bill.PayerID, bill.BillReferenceNo, authResponse.TransactionAmount,
                authResponse.RetrievalReferenceNo, billValidation.CreditAccount,
                authResponse.DateAuthorized, _ebsRcmSettings.PaymentChannel,
                postingTeller.FullNames, tranxs.BankNote, postingTeller.TellerID);

            if (!notification.Status.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase))
            {
                Log.Debug("Transactions => AuthorizeTransactionAsync :::>  Authorization not successful ... " + $"Payment Notification to EBS-RCM Failed failed: {notification.StatusMessage}");
                return new TransactionResponse { Status = "Failed", StatusMessage = $"Payment Notification failed: {notification.StatusMessage}" };
            }
          

            await this.UpdatePushNoticationStatus(tranxs.Id, userId);
            await this.SaveReceipt(
                tranxs.Id, bill.PayerID, bill.BillReferenceNo, authResponse.RetrievalReferenceNo,
                notification.TransID, notification.TransCode, notification.ReceiptNumber, userId);


            Log.Debug(string.Format("Authorization completed successfully for TransactionId {0}", tranxs.Id.ToString()));

            return new TransactionResponse { Status = "Success", StatusMessage = $"Payment Notification  Successful: {notification.StatusMessage}" };
        }
        public async Task<TransactionResponse?> RetryAuthorization ( Int64 transactionId, string transType, string userId, string tellerId )
		{
            var tranxs =   this.GetDailyTransaction(transactionId);
            if (tranxs == null)
			{
                Log.Debug("Transaction => RetryAuthorization ==> AuthorizedTransaction :::>  Authorization not successful ..." + "Unknown Transaction. Transaction not found!");
                return new TransactionResponse { Status = "Failed", StatusMessage = "Unknown Transaction. " };
            }

            var postingTeller = await _branchService.GetUserTellerByUserID(tranxs.CreatedBy); 
            var bill = _billMgmtService.GetBillGenerated(tranxs.BillReferenceNo);
            var billValidation = await _ebsRcmService.ValidateReference(bill.BillReferenceNo, bill.BillType, null, postingTeller.TellerID.Replace("N-",""), bill.Currency, "");
            if (billValidation.CreditAccount == null)
            {
                Log.Debug("RetryAuthorization ==> ValidateReference :::>  This amount is above your allowed limit. Kindly contact your authorizer...");
                return  new TransactionResponse { Status = "Failed", StatusMessage = "This amount is above your allowed limit. Kindly contact your authorizer!" };
            }
			if (postingTeller.TellerLimit < tranxs.Amount)
			{
                Log.Debug("RetryAuthorization ==> ValidateReference :::>  You cannot collect this bill. Amount is higher than your limit...");
                return new TransactionResponse { Status = "Failed", StatusMessage = "You cannot collect this bill. Amount is higher than your limit!" };
            }
			if (tranxs.RetrievalReferenceNo != null)
			{
                var bankOneStatus = await this.GetTransactionEnquiry(tranxs.RetrievalReferenceNo, transType, billValidation.CreditAccount);
                if (bankOneStatus.Status.ToUpper().Equals("SUCCESS", StringComparison.OrdinalIgnoreCase))
                {
                    Log.Debug("Transaction already on BankOne. Proceeding to authorize...");
                    return await AuthorizeAndNotifyAsync(tranxs, bill, billValidation, postingTeller.TellerID.Replace("N-", ""), postingTeller.FullNames, userId);
                }
            }
                

            Log.Debug("Transaction not found on BankOne. Reposting...");
			var bankOneResponse= HandleBankOneTransactionAsync(tranxs, bill, billValidation, postingTeller.TellerID.Replace("N-", ""),  userId);

            if (!bankOneResponse.Result.Status.Equals("Success", StringComparison.OrdinalIgnoreCase))
            {
                Log.Debug("RetryAuthorization ==> HandleBankOneTransactionAsync :::> " + bankOneResponse.Result.StatusMessage);
                return new TransactionResponse { Status = "Failed", StatusMessage = $"Posting to BankOne failed: {bankOneResponse.Result.StatusMessage}" };
            }

            Log.Debug("Posting to BankOne successful. Proceeding to authorize...");
            return await AuthorizeAndNotifyAsync(tranxs, bill, billValidation, postingTeller.TellerID.Replace("N-", ""), postingTeller.FullNames, userId);
        }
        private async Task<TransactionResponse> AuthorizeAndNotifyAsync ( DailyTransaction tranxs, Bill bill, BillReference billValidation, string postingTeller, string tellerName,string userId )
        {
            var authRequest = new AuthorizeTransactionRequest(tranxs.Id, bill.BillReferenceNo, tranxs.BankNote, bill.RevenueCode, bill.PayerID, bill.PayerName, userId);
            var authResponse = this.AuthorizedTransaction(authRequest);

            if (!authResponse.Status.Equals("Success", StringComparison.OrdinalIgnoreCase))
			{
                Log.Debug("RetryAuthorization ==> AuthorizeAndNotifyAsync :::> " + authResponse.StatusMessage);
                return new TransactionResponse { Status = "Failed", StatusMessage = $"Authorization failed: {authResponse.StatusMessage}" };
            }
                

            Log.Debug("Authorization successful. Pushing payment notification...");
            var notification = await _ebsRcmService.PushPaymentNotification(
                bill.PayerID,
                bill.BillReferenceNo,
                authResponse.TransactionAmount,
                authResponse.RetrievalReferenceNo,
                billValidation.CreditAccount,
                authResponse.DateAuthorized,
                _ebsRcmSettings.PaymentChannel,
                tellerName,
                tranxs.BankNote,
                postingTeller);

            if (!notification.Status.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase))
            {
                Log.Debug("RetryAuthorization ==> AuthorizeAndNotifyAsync :::> " + notification.StatusMessage);
                return new TransactionResponse { Status = "Failed", StatusMessage = $"Payment Notification  failed: {notification.StatusMessage}" };
            }
           
            await this.UpdatePushNoticationStatus(tranxs.Id, userId);
            await this.SaveReceipt(
                tranxs.Id,
                bill.PayerID,
                bill.BillReferenceNo,
                authResponse.RetrievalReferenceNo,
                notification.TransID,
                notification.TransCode,
                notification.ReceiptNumber,
                userId);

            //var receipt = _transactionService.GetReceipt(tranxs.Id);
            Log.Debug("RetryAuthorization ==> AuthorizeAndNotify :::> " + notification.StatusMessage);
            return new TransactionResponse { Status = "Success", StatusMessage = $"Payment Notification  Successful: {notification.StatusMessage}" };
        }
        private async Task<TransactionResponse> HandleBankOneTransactionAsync ( DailyTransaction tranxs, Bill bill, BillReference billValidation, string postingTeller, string userId )
        {
            var tellerIDLength = postingTeller.Length;
            var qrTransaction = new Qore.Requests.TransactionRequest
            {
                AccountToCredit = billValidation.CreditAccount,
                RetrievalReference = this.GenerateRetrievalReferenceNo(bill.RevenueCode),
                Narration = this.GenerateNarration(
                    bill.RevenueCode,
                    bill.PayerID,
                    bill.BillReferenceNo,
                    bill.PayerName[..^(tellerIDLength + 1)],
                   postingTeller),
                Amount = tranxs.Amount.Value 
            };

            var postResponse = await _qoreClient.PostTransaction(qrTransaction);
            if (!postResponse.Status.Equals("Success", StringComparison.OrdinalIgnoreCase))
            {
                Log.Debug("RetryAuthorization ==> AuthorizeAndNotifyAsync :::> Posting to BankOne failed" + postResponse.StatusMessage);
                return new TransactionResponse { Status = "Failed", StatusMessage = $"Posting to BankOne failed: {postResponse.StatusMessage}" };
            }
           

            Log.Debug("Transaction posted successfully to BankOne. Proceeding to authorization...");
            return new TransactionResponse { Status = "Success", StatusMessage = $"Posting to BankOne Successful: {postResponse.StatusMessage}" };
        }
    }
}