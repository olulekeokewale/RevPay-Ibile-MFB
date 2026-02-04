
using Acds.Core.CommonHelper;
using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Domain.Repositories.Sweeps;
using Acds.RevPayClient.Qore;
using Acds.RevPayClient.Qore.Requests;
using Acds.RevPayClient.Qore.Responses;
using Acds.RevPayClient.RevPayApis;
using Acds.RevPayClient.RevPayApis.Payments;
using Acds.RevPayClient.Services.BillManagement;
using Microsoft.Extensions.Logging;

namespace Acds.RevPayClient.Services.Sweeps
{
	public class SweepService : ISweepService
	{
		private readonly SweepSettings _sweepSettings;
		//	private readonly ISweepService _sweepService;
		private readonly IQoreClient _qoreClient;
		private readonly QoreSetting _qoreSetting;
		private readonly IEbsRcmService _ebsRcmService;
		private readonly IBillMgmtService _billMgmtService;
		private readonly ISweepRepository _sweepRepository;
		private readonly IAccountRepository _accountRepository;

     
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(SweepService));
        public SweepService (  SweepSettings sweepSettings, QoreSetting qoreSetting, IQoreClient qoreClient, IBillMgmtService billMgmtService,
			IEbsRcmService ebsRcmService, ISweepRepository sweepRepository, IAccountRepository accountRepository )
		{
			_sweepSettings = sweepSettings;
			_qoreClient = qoreClient;
			_billMgmtService = billMgmtService;
			_ebsRcmService = ebsRcmService;
			_qoreSetting = qoreSetting;

			_sweepRepository = sweepRepository;
			_accountRepository = accountRepository;

           // Log = logger;

        }

		public async Task<SweepStatus> SweepIntraBank ( DateTime sweepDate, string tellerId, string userId )
		{
			var response = new SweepStatus();
			//get CRA Account
			decimal craClosingBalance = 0;
			// decimal lucClosingBalance = 0;

			var balRequest = new BalanceEnqRequest(_sweepSettings.CRAccount, _qoreSetting.AuthenticationKey, true);
			var balEnqResponse = await _qoreClient.GetBalance(balRequest);
			if (balEnqResponse != null && balEnqResponse.AvailableBalance != null)
			{
				craClosingBalance = balEnqResponse.AvailableBalance.Value;
			}

			if (craClosingBalance != 0)
			{
				var debitLegBill = _billMgmtService.GenerateBillReference(_sweepSettings.PayerID, _sweepSettings.PayerName, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, "SWEEP", "NGN", "SWEEP", -craClosingBalance, userId);
				var creditLegBill = _billMgmtService.GenerateBillReference(_sweepSettings.PayerID, _sweepSettings.PayerName, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, "SWEEP", "NGN", "SWEEP", craClosingBalance, userId);

				var sweepId = await this.CreateSweepEntry(sweepDate, 1, _sweepSettings.CRAccount, _sweepSettings.BankName, _sweepSettings.RevenueCallAccount, _sweepSettings.BankName, craClosingBalance, tellerId, userId);

				if (debitLegBill != null)
				{
					//post bill to EBS-RCM
					if (debitLegBill.Status.ToUpper() == "SUCCESS")
					{
						//post to EBS-RCM
						var billPushResponse = await _ebsRcmService.GenerateBillReference(_sweepSettings.PayerID, debitLegBill.BillReferenceNo, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, -craClosingBalance, null, debitLegBill.AssessmentRefNo);
						if (billPushResponse.Status.ToUpper() == "SUCCESS")
						{
							_billMgmtService.UpdateBillReferenceStatus(debitLegBill.BillReferenceNo, billPushResponse.BillReferenceNo, "Generated", userId);
							//generate RRN
							var rrn = _qoreClient.GenerateRetrievalReferenceNo(_sweepSettings.IntrabankRevenueCode);
							//generate narration
							var narration = "DR: " + this.GenerateSweepNarration(_sweepSettings.CRAccount, "SELF", _sweepSettings.RevenueCallAccount, "SELF", _sweepSettings.IntrabankRevenueCode, _sweepSettings.PayerID, debitLegBill.BillReferenceNo, _sweepSettings.PayerName);
							var debitRequest = new DebitRequest(_qoreSetting.AuthenticationKey, rrn, _sweepSettings.CRAccount, _qoreSetting.NibssCode, craClosingBalance, 0, _qoreSetting.DrGLAccount, narration);

							//post debit to CRA Account
							var debitResponse = await _qoreClient.PostDebit(debitRequest);

							if (debitResponse.Status.ToUpper() == "SUCCESS")
							{
								//UPDATE SWEEP ENTRY
								await this.UpdateSweepDebitLeg(sweepId, -craClosingBalance, rrn, debitLegBill.BillReferenceNo, narration, debitResponse.Status, userId);
								//Sweep debit CRA Account Succeeded
								response.Status = "Success";
								response.StatusMessage = "Qore:> CRA Account Debitted Successfully::: " + debitResponse.StatusMessage;
							}
							else
							{
								response.Status = "Failed";
								response.StatusMessage = "Qore:> Account cannot be debitted ::: " + debitResponse.StatusMessage;
							}

						}
						else
						{
							response.Status = "Failed";
							response.StatusMessage = "EBS-RCM:> Bill cannot be generated for the debit leg ::: " + billPushResponse.StatusMessage;
						}
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = "RevPayClient:> Bill cannot be generated for the debit leg ::: " + debitLegBill.StatusMessage;
					}
				}
				else
				{
					response.Status = "Failed";
					response.StatusMessage = "RevPayClient:> Bill cannot be generated for the debit leg. Uncaught Exception occurred";
				}

				if (creditLegBill.Status.ToUpper() == "SUCCESS")
				{
					var billPushResponse = await _ebsRcmService.GenerateBillReference(_sweepSettings.PayerID, creditLegBill.BillReferenceNo, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, craClosingBalance, null, creditLegBill.AssessmentRefNo);
					if (billPushResponse.Status.ToUpper() == "SUCCESS")
					{
						_billMgmtService.UpdateBillReferenceStatus(creditLegBill.BillReferenceNo, billPushResponse.BillReferenceNo, "Generated", userId);
						//credit Revenue Call Account
						var rrn = _qoreClient.GenerateRetrievalReferenceNo(_sweepSettings.IntrabankRevenueCode);
						var narration = "CR: " + this.GenerateSweepNarration(_sweepSettings.CRAccount, "SELF", _sweepSettings.RevenueCallAccount, "SELF", _sweepSettings.IntrabankRevenueCode, _sweepSettings.PayerID, creditLegBill.BillReferenceNo, _sweepSettings.PayerName);
						var creditRequest = new CreditRequest(_qoreSetting.AuthenticationKey, rrn, _sweepSettings.RevenueCallAccount, _qoreSetting.NibssCode, craClosingBalance, 0, _qoreSetting.CrGLAccount, narration);

						var creditResponse = await _qoreClient.PostCredit(creditRequest);
						if (creditResponse.Status.ToUpper() == "SUCCESS")
						{
							//UPDATE SWEEP ENTRY
							await this.UpdateSweepDebitLeg(sweepId, craClosingBalance, rrn, creditLegBill.BillReferenceNo, narration, creditResponse.Status, userId);

							//Sweep Call Account Succeeded
							response.Status = "Success";
							response.StatusMessage = "Qore:> Account Creditted Successfully::: " + creditResponse.StatusMessage;
						}
						else
						{
							response.Status = "Failed";
							response.StatusMessage = "Qore:> Account cannot be creditted ::: " + creditResponse.StatusMessage;
						}
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = "EBS-RCM:> Bill cannot be generated for the credit leg ::: " + billPushResponse.StatusMessage;
					}

				}
				else
				{
					//Pushing CRA Bill Failed 
					response.Status = "Failed";
					response.StatusMessage = "RevPayClient:> Bill cannot be generated for the credit leg ::: " + creditLegBill.StatusMessage;

				}


			}
			else
			{
				response.Status = "Failed";
				response.StatusMessage = "CRA Account has zero balance";
			}

			return response;
		}

		private async Task UpdateSweepDebitLeg ( long sweepId, decimal amount, string rrn, string billReferenceNo, string narration, string status, string userId )
		{
			var sweep = await _sweepRepository.Table.Where(s => s.Id == sweepId).FirstOrDefaultAsync();
			if (sweep != null)
			{
				sweep.DebitAmount = amount;
				sweep.DebitRRN = rrn;
				sweep.DebitBillReferenceNo = billReferenceNo;
				sweep.DebitNarration = narration;
				sweep.DebitStatus = status.ToUpper() == "SUCCESS" ? 1 : 0;
				sweep.Updated = DateTime.Now;
				sweep.LastModifiedBy = userId;
				await _sweepRepository.UpdateAsync(sweep);

			}
		}
		private async Task UpdateSweepCreditLeg ( long sweepId, decimal amount, string rrn, string billReferenceNo, string narration, string status, string userId )
		{
			var sweep = await _sweepRepository.Table.Where(s => s.Id == sweepId).FirstOrDefaultAsync();
			if (sweep != null)
			{
				sweep.CreditAmount = amount;
				sweep.CreditRRN = rrn;
				sweep.CreditBillReferenceNo = billReferenceNo;
				sweep.CreditNarration = narration;
				sweep.CreditStatus = status.ToUpper() == "SUCCESS" ? 1 : 0;
				sweep.Updated = DateTime.Now;
				sweep.LastModifiedBy = userId;
				_sweepRepository.Update(sweep);

			}
		}
		//Generate Narration
		public string GenerateSweepNarration ( string sourceAccount, string sourceBank, string destinationAccount, string destinationBank, string revenueCode, string payerId, string billReferenceNo, string payerName )
		{
			return $"SWEEP FROM {sourceAccount}/{sourceBank} TO  {destinationAccount}/{destinationBank} ON {revenueCode} BY {payerId}/{billReferenceNo}/{payerName}";
		}
		public async Task<Int64> CreateSweepEntry ( DateTime sweepDate, int sweepTypeId, string sourceAccount, string sourceBank, string destinationAccount, string destinationBank, decimal closingBalance, string tellerId, string userId )
		{
			//create sweep entry
			try
			{

				var sweep = new Sweep(sweepDate, sweepTypeId, sourceAccount, destinationAccount, sourceBank, destinationBank, closingBalance, tellerId, userId);

				await _sweepRepository.InsertAsync(sweep);
				return sweep.Id;


			}
			catch (Exception ex)
			{
			}
			return -1;
		}

		public async Task<NotificationResponse> PushSweepNotification ( string payerID, string billReferenceNo, decimal amount, string rrn, string creditAccount, DateTime dateAuth, string channel,
			string branchFullNames, string notes, string tellerID )
		{
			var notification = await _ebsRcmService.PushPaymentNotification(payerID, billReferenceNo, amount.ToString(), rrn, creditAccount, dateAuth.ToString("dd/MMM/yyyy"), channel,
					branchFullNames, notes, tellerID);

			return notification;
		}

		public async Task<IList<Account>> GetInternalAccounts ()
		{
			return await _accountRepository.TableNoTracking
				.ToListAsync();
		}

		public async Task<NameEnquiryResponse> ValidateExternalAccount ( string bankCode, string accountNo )
		{
			var response = new NameEnquiryResponse();
			var nameEnqRequest = new NameEnquiryRequest(_qoreSetting.AuthenticationKey, accountNo, bankCode);
			try
			{
				response = await _qoreClient.NameEnquiry(nameEnqRequest);
				if (response != null)
				{
					if (response.IsSuccessful == true)
					{
						response.Status = "Success";
						response.StatusMessage = "Account Name Enquiry Successful";
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = "Account Name Enquiry Failed: " + response.StatusMessage;
					}
				}
				else
				{
					response.Status = "Failed";
					response.StatusMessage = "Account Name Enquiry Failed: Response is null";
				}
			}
			catch (Exception ex)
			{
				response.Status = "Failed";
				response.StatusMessage = ex.Message;
			}

			return response;
		}

		public async Task<decimal> GetAccountBalance ( string accountNo )
		{
			var balRequest = new BalanceEnqRequest(accountNo, _qoreSetting.AuthenticationKey, true);
			var balEnqResponse = await _qoreClient.GetBalance(balRequest);
			if (balEnqResponse != null)
			{
				if (balEnqResponse.AvailableBalance.HasValue)
					return balEnqResponse.AvailableBalance.Value;
				else
					return 0;
			}
			else
			{
				return 0;
			}

		}

		public async Task<BalanceEnqResponse> GetAccountInfo ( string accountNo )
		{
			var balRequest = new BalanceEnqRequest(accountNo, _qoreSetting.AuthenticationKey, true);
			var balEnqResponse = await _qoreClient.GetBalance(balRequest);

			return balEnqResponse;

		}

		public async Task<SweepStatus> SweepIntraBank ( string sourceAccountNo, string destinationAccountNo, decimal amount, string tellerId, string userId )
		{
			DateTime sweepDate = DateTime.Now;

			var response = new SweepStatus();
			//get CRA Account
			decimal craClosingBalance = 0;

			var balRequest = new BalanceEnqRequest(sourceAccountNo, _qoreSetting.AuthenticationKey, true);
			var balEnqResponse = await _qoreClient.GetBalance(balRequest);
			if (balEnqResponse != null && balEnqResponse.AvailableBalance != null)
			{
				craClosingBalance = balEnqResponse.AvailableBalance.Value;
			}

			if (craClosingBalance != 0)
			{
				if (craClosingBalance < amount)
				{
					response.Status = "Failed";
					response.StatusMessage = "Source Account has insufficient balance!";
                     Log.Debug(string.Format("Source Account {0} has insufficient balance {1} for amount {2}", sourceAccountNo, craClosingBalance, amount));

                    return response;
				}

                //generate bills for debit and credit 
                 Log.Debug(string.Format("INTRA-BANk SWEEP :::> Generating bill for SWEEP Debit Leg :: {0}",  amount));
                var debitLegBill = _billMgmtService.GenerateBillReference(_sweepSettings.PayerID, _sweepSettings.PayerName, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, "SWEEP", "NGN", "SWEEP", -amount, userId);
                 Log.Debug(string.Format("INTRA-BANk SWEEP :::> Bill {0} for SWEEP generated  Leg :: {1}.", debitLegBill.BillReferenceNo, amount));
                 Log.Debug(string.Format("INTRA-BANk SWEEP :::> Generating bill for SWEEP Credit Leg :: {0}", amount));
                var creditLegBill = _billMgmtService.GenerateBillReference(_sweepSettings.PayerID, _sweepSettings.PayerName, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, "SWEEP", "NGN", "SWEEP", amount, userId);

                 Log.Debug(string.Format("INTRA-BANk SWEEP :::> Bill {1} for SWEEP generated  Leg :: {0}. ", creditLegBill.BillReferenceNo, amount));
                var sweepId = await this.CreateSweepEntry(sweepDate, 1, sourceAccountNo, "SELF", destinationAccountNo, "SELF", amount, tellerId, userId);

                 Log.Debug(string.Format("INTRA-BANk SWEEP :::>   SWEEP Entry Created :: {0}. ", sweepId.ToString()));
                if (debitLegBill != null)
				{
					//post bill to EBS-RCM
					if (debitLegBill.Status.ToUpper() == "SUCCESS")
					{
                        //post to EBS-RCM
                         Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Attempting to push debit leg to EBS-RCm :: {0} {1} {2}. ", _sweepSettings.PayerID, debitLegBill.BillReferenceNo.ToString(), amount.ToString()));

                        var billPushResponse = await _ebsRcmService.GenerateBillReference(_sweepSettings.PayerID, debitLegBill.BillReferenceNo, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, -amount, sweepDate.ToString("dd-MMM-yyyy"), debitLegBill.AssessmentRefNo);
						if (billPushResponse.Status.ToUpper() == "SUCCESS")
						{
                             Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Bill Pushed to EBS-RCM Successful :: {0} {1} {2}. ", debitLegBill.BillReferenceNo, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));

                            _billMgmtService.UpdateBillReferenceStatus(debitLegBill.BillReferenceNo, billPushResponse.BillReferenceNo, "Generated", userId);

                             Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Posting SWEEP  DR Leg :: {0} {1} {2}. ", debitLegBill.BillReferenceNo, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));

                            //generate RRN
                            var rrn = _qoreClient.GenerateRetrievalReferenceNo(_sweepSettings.IntrabankRevenueCode);
							//generate narration
							var narration = CommonHelper.EnsureExactLength("DR: " + this.GenerateSweepNarration(sourceAccountNo, "SELF", destinationAccountNo, "SELF", _sweepSettings.IntrabankRevenueCode, _sweepSettings.PayerID, billPushResponse.BillReferenceNo, _sweepSettings.PayerName), 100);
							var debitRequest = new DebitRequest(_qoreSetting.AuthenticationKey, rrn, sourceAccountNo, _qoreSetting.NibssCode, amount, 0, _qoreSetting.DrGLAccount, narration);

                            //post debit to source Account
                             Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Posting SWEEP Debit Leg to Qore  ::: {0} {1} {2}. ", sourceAccountNo, amount.ToString(), narration));

                            var debitResponse = await _qoreClient.PostDebit(debitRequest);
							if (debitResponse.Status.ToUpper() == "SUCCESS")
							{
                                 Log.Debug(string.Format("INTRA-BANk SWEEP :::>   SWEEP Debit Leg Posted to Qore Successful  :: {0} {1} {2}. ", sourceAccountNo, amount.ToString(), narration));
                                //UPDATE SWEEP ENTRY
                                await this.UpdateSweepDebitLeg(sweepId, -amount, rrn, billPushResponse.BillReferenceNo, narration, debitResponse.Status, userId);
                                //Push Notification
                                 Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Pushing SWEEP Debit Notification  :: {0} {1} {2}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));

								try
								{
                                    //PushSweepNotification
                                    var notification = await this.PushSweepNotification(_sweepSettings.PayerID, billPushResponse.BillReferenceNo, -amount, rrn, sourceAccountNo, sweepDate, "SWEEP", "BRANCH", "SWEEP", tellerId);
                                    //PushSweepNotification
                                    if (notification.Status != "Failed")
                                    {
                                        response.Status = "Success";
                                        response.StatusMessage = "Push Notification for DR Successful::: " + debitResponse.StatusMessage;

                                         Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Pushing SWEEP Debit Notification  :: {0} {1} {2} Successful! ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));

                                    }
                                    else
                                    {
                                        response.Status = "Failed";
                                        response.StatusMessage = "Push Notification for DR Failed: " + notification.StatusMessage;

                                         Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Pushing SWEEP Debit Notification  :: {0} {1} {2} Failed! ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));

                                    }
                                }
								catch (Exception ex)
								{
									Log.Error( string.Format( "INTRA-BANk SWEEP :::>   Push SWEEP Debit Notification Failed  :: {0} {1} {2}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString()), ex);


                                    response.Status = "Failed";
                                    response.StatusMessage = "Push Notification for DR Failed: ";
                                }
                                  

							}
							else
							{
								response.Status = "Failed";
								response.StatusMessage = "Qore:> Account cannot be debitted ::: " + debitResponse.StatusMessage;
                                 Log.Debug(string.Format("INTRA-BANk SWEEP :::>  Qore:>  Account cannot be debitted  :: {0} {1} {2} Failed! ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));
                            }

						}
						else
						{
							response.Status = "Failed";
							response.StatusMessage = "EBS-RCM:> Bill cannot be generated for the debit leg ::: " + billPushResponse.StatusMessage;

                         
                             Log.Debug(string.Format("INTRA-BANk SWEEP :::>  EBS-RCM:> Bill cannot be generated for the debit leg   :: {0} {1} {2} Failed! :::> {3}", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString(), billPushResponse.StatusMessage));
                        }
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = "RevPayClient:> Bill cannot be generated for the debit leg ::: " + debitLegBill.StatusMessage;

                         Log.Debug(string.Format("INTRA-BANk SWEEP :::>  EBS-RCM:> Bill cannot be generated for the debit leg   :: {0} {1} {2} Failed! :::> {3}", _sweepSettings.PayerID, debitLegBill.BillReferenceNo.ToString(), amount.ToString(), debitLegBill.StatusMessage));
                    }
				}
				else
				{
					response.Status = "Failed";
					response.StatusMessage = "RevPayClient:> Bill cannot be generated for the debit leg. Uncaught Exception occurred";

                     Log.Debug(string.Format("INTRA-BANk SWEEP :::>  EBS-RCM:> Bill cannot be generated for the debit leg   :: {0} {1} {2} Failed! :::> {3}", _sweepSettings.PayerID, debitLegBill.BillReferenceNo.ToString(), amount.ToString(), response.StatusMessage));
                }
				if (response.Status != "Failed")
				{
					if (creditLegBill.Status.ToUpper() == "SUCCESS")
					{

                         Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Attempting to push credit leg to EBS-RCm :: {0} {1} {2}. ", _sweepSettings.PayerID, creditLegBill.BillReferenceNo.ToString(), amount.ToString()));

                        var billPushResponse = await _ebsRcmService.GenerateBillReference(_sweepSettings.PayerID, creditLegBill.BillReferenceNo, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, amount, sweepDate.ToString("dd-MMM-yyyy"), creditLegBill.AssessmentRefNo);

						if (billPushResponse.Status.ToUpper() == "SUCCESS")
						{
                             Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Bill Pushed to EBS-RCM Successful :: {0} {1} {2}. ", creditLegBill.BillReferenceNo, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));

                            _billMgmtService.UpdateBillReferenceStatus(creditLegBill.BillReferenceNo, billPushResponse.BillReferenceNo, "Generated", userId);
							//credit Revenue Call Account
							var rrn = _qoreClient.GenerateRetrievalReferenceNo(_sweepSettings.IntrabankRevenueCode);
							var narration = CommonHelper.EnsureExactLength("CR: " + this.GenerateSweepNarration(sourceAccountNo, "SELF", destinationAccountNo, "SELF", _sweepSettings.IntrabankRevenueCode, _sweepSettings.PayerID, billPushResponse.BillReferenceNo, _sweepSettings.PayerName), 100);
							var creditRequest = new CreditRequest(_qoreSetting.AuthenticationKey, rrn, destinationAccountNo, _qoreSetting.NibssCode, amount, 0, _qoreSetting.CrGLAccount, narration);

                             Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Posting SWEEP  CR Leg :: {0} {1} {2}. ", creditLegBill.BillReferenceNo, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));

                            var creditResponse = await _qoreClient.PostCredit(creditRequest);
							if (creditResponse.Status.ToUpper() == "SUCCESS")
							{
                                 Log.Debug(string.Format("INTRA-BANk SWEEP :::>   SWEEP Credit Leg Posted to Qore Successful  :: {0} {1} {2}. ", sourceAccountNo, amount.ToString(), narration));
                                //UPDATE SWEEP ENTRY
                                await this.UpdateSweepCreditLeg(sweepId, -amount, rrn, billPushResponse.BillReferenceNo, narration, creditResponse.Status, userId);
                                //Push Notification
                                 Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Pushing SWEEP Credit Notification  :: {0} {1} {2}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString()));


								try
								{
                                    var notification = await this.PushSweepNotification(_sweepSettings.PayerID, billPushResponse.BillReferenceNo, amount, rrn, destinationAccountNo, sweepDate, "SWEEP", "BRANCH", "SWEEP", tellerId);

                                    //PushSweepNotification
                                    if (notification.Status != "Failed")
                                    {
                                        response.Status = "Success";
                                        response.StatusMessage = "Push Notification for CR Successful::: " + notification.StatusMessage;
                                         Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Pushing SWEEP Credit Notification Successful  :: {0} {1} {2} ::: > {3}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString(), notification.StatusMessage));

                                    }
                                    else
                                    {
                                        response.Status = "Failed";
                                        response.StatusMessage = "Push Notification for CR Failed: " + notification.StatusMessage;
                                        response.StatusMessage = "Push Notification for CR Successful::: " + notification.StatusMessage;
                                         Log.Debug(string.Format("INTRA-BANk SWEEP :::>   Pushing SWEEP Credit Notification Failed  ::: {0} {1} {2} ::: > {3}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString(), notification.StatusMessage));
                                    }

                                }
                                catch (Exception ex) 
								{
                                    Log.Error( string.Format("INTRA-BANk SWEEP :::>   Push SWEEP Credit Notification Failed  :: {0} {1} {2}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString()), ex);


                                    response.Status = "Failed";
                                    response.StatusMessage = "Push Notification for CR Failed: ";

                                }
                     
								
							}
							else
							{
								response.Status = "Failed";
								response.StatusMessage = "Qore:> Account cannot be creditted ::: " + creditResponse.StatusMessage;
                                 Log.Debug(string.Format("INTRA-BANk SWEEP :::>  Qore:> Account cannot be creditted :::: {0} {1} {2} ::: > {3}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString(), creditResponse.StatusMessage));
                            }
						}
						else
						{
							response.Status = "Failed";
							response.StatusMessage = "EBS-RCM:> Bill cannot be generated for the credit leg ::: " + billPushResponse.StatusMessage;

                             Log.Debug(string.Format("INTRA-BANk SWEEP :::>  EBS-RCM:> Bill cannot be generated for the credit leg:::: {PayerID} {BillReferenceNo} {Amount} ::: > {message}. ", _sweepSettings.PayerID, billPushResponse.BillReferenceNo.ToString(), amount.ToString(), billPushResponse.StatusMessage));
                        }

					}
					else
					{
						//Pushing CRA Bill Failed 
						response.Status = "Failed";
						response.StatusMessage = "RevPayClient:> Bill cannot be generated for the credit leg ::: " + creditLegBill.StatusMessage;


                         Log.Debug(string.Format("INTRA-BANk SWEEP :::> RevPayClient:> Bill cannot be generated for the credit leg :::::: {0} {1} {2} ::: > {3}. ", _sweepSettings.PayerID, creditLegBill.BillReferenceNo.ToString(), amount.ToString(), creditLegBill.StatusMessage));

                    }
				}
				else
				{

                     Log.Debug(string.Format("INTRA-BANk SWEEP :::> Internal:> Bill cannot be generated for the debit leg :::::: {0} {1} {2} ::: > {3}. Sweep Attempt failed", _sweepSettings.PayerID, creditLegBill.BillReferenceNo.ToString(), amount.ToString(), response.StatusMessage));
                }


			}
			else
			{
				response.Status = "Failed";
				response.StatusMessage = "CRA Account has zero balance";

                 Log.Debug(string.Format("INTRA-BANk SWEEP :::> Qore:> Source Account Cannot be debitted :::::: {0}  ::: > {1}. Sweep Attempt failed",  sourceAccountNo, response.StatusMessage));
            }

			return response;
		}

		public Task<IList<SweepModel>> GetSweeps ( DateTime? sweepDate, int? sweepTypeId = null, string sourceAccount = null, string sourceBank = null, string destinationAccount = null, string destinationBank = null )
		{
			var sweeps = new List<SweepModel>();

			var sweepQuery = _sweepRepository.TableNoTracking.Select(s => new Sweep()
			{
				SweepDate = s.SweepDate,
				SweepType = s.SweepType,
				AccountClosingBalance = s.AccountClosingBalance,
				Created = s.Created,
				SourceAccount = s.SourceAccount,
                SourceBank = s.SourceBank,
                DebitAmount=s.DebitAmount,
                DebitRRN=s.DebitRRN,
                DebitBillReferenceNo=s.DebitBillReferenceNo,
				CreatedBy=s.CreatedBy,
                DebitNarration=s.DebitNarration,
                DebitStatus=s.DebitStatus,
                CreditAmount= s.CreditAmount,
                CreditRRN=s.CreditRRN,
                CreditBillReferenceNo=s.CreditBillReferenceNo,
                CreditNarration=s.CreditNarration,
                CreditStatus=s.CreditStatus,
                DestinationAccount=s.DestinationAccount,
                DestinationBank =s.DestinationBank,
                TellerID = s.TellerID == null ? "" : s.TellerID,
                Status=s.Status,
                Updated = s.Updated,
                RowVersion = s.RowVersion,

            });

			if (sweepDate.HasValue)
			{
				sweepQuery = sweepQuery.Where(s => s.SweepDate.Date == sweepDate.Value.Date);
			}
			if (sweepTypeId.HasValue)
			{
				sweepQuery = sweepQuery.Where(s => s.SweepType == sweepTypeId.Value);
			}

			if (!string.IsNullOrEmpty(sourceAccount))
			{
				sweepQuery = sweepQuery.Where(s => s.SourceAccount == sourceAccount);
			}

			if (!string.IsNullOrEmpty(sourceBank))
			{
				sweepQuery = sweepQuery.Where(s => s.SourceBank == sourceBank);
			}

			if (!string.IsNullOrEmpty(destinationAccount))
			{
				sweepQuery = sweepQuery.Where(s => s.DestinationAccount == destinationAccount);
			}

			if (!string.IsNullOrEmpty(destinationBank))
			{
				sweepQuery = sweepQuery.Where(s => s.DestinationBank == destinationBank);
			}


			try
			{
				var accounts = _accountRepository.TableNoTracking.ToList();
				sweeps = sweepQuery.OrderByDescending(s => s.Created)
					   .AsEnumerable()
					   .Select(( s, c ) => new SweepModel()
					   {
						   SweepType = s.SweepType == 1 ? "Intra-Bank" : "Inter-Bank",
						   SweepDate = s.SweepDate.ToString("dd-MMM-yyyy"),
						   SourceAccount = s.SourceAccount.ToUpper(),
                           SourceBank = s.SourceBank == null ? "" : s.SourceBank.ToUpper(),
						   SourceAccountName = accounts!=null? (accounts.Where(a => a.AccountNo.Trim() == s.SourceAccount.Trim()).FirstOrDefault()?.AccountName.ToUpper()) : "N/A",
						   AccountClosingBalance = s.AccountClosingBalance.ToString("N2"),
						   DebitAmount = s.DebitAmount.ToString("N2"),
						   DebitRRN = s.DebitRRN == null ? "" : s.DebitRRN,
						   DebitBillReferenceNo = s.DebitBillReferenceNo == null ? "" : s.DebitBillReferenceNo,
						   DebitNarration = s.DebitNarration == null ? "" : s.DebitNarration.ToUpper(),
						   DebitStatus = s.DebitStatus == 1 ? "Success" : s.DebitStatus == 0 ? "PENDING" : "Failed",
						   CreditAmount = s.SweepType == 1 ? s.CreditAmount.ToString("N2"): "N/A",
						   CreditRRN = s.SweepType == 1 ? (s.CreditRRN == null ? "" : s.CreditRRN): "N/A",
						   CreditBillReferenceNo = s.SweepType == 1 ? ( s.CreditBillReferenceNo == null ? "" : s.CreditBillReferenceNo) : "N/A",
						   CreditNarration = s.SweepType == 1 ? s.CreditNarration == null ? "" : s.CreditNarration.ToUpper() : "N/A",
						   CreditStatus = s.SweepType == 1 ? (s.CreditStatus == 1 ? "Success" : s.CreditStatus == 0 ? "PENDING" : "Failed") : "N/A",
						   DestinationAccount = s.DestinationAccount == null ? "" : s.DestinationAccount.ToUpper(),
						   DestinationBank = s.SweepType == 1 ?"SELF": s.DestinationBank == null ? "" : s.DestinationBank.ToUpper(),
						   TellerID = s.TellerID == null ? "" : s.TellerID,
						   Status = s.Status == 1 ? "Success" : s.Status == 0 ? "PENDING" : "Failed",
						   Created = s.Created.ToString("dd-MMM-yyyy HH:mm:ss"),
						   Updated = s.Updated.ToString("dd-MMM-yyyy  HH:mm:ss"),
						   CreatedBy = s.CreatedBy,
						   RowVersion = s.RowVersion.ToString(),
						   DestinationAccountName = s.SweepType == 1 ?( accounts.Where(a => a.AccountNo == s.DestinationAccount).FirstOrDefault()?.AccountName.ToUpper()) : "N/A",

					   }).ToList();
			}
			catch (Exception ex)
			{
				throw ex;
			}


			return Task.FromResult<IList<SweepModel>>(sweeps);
		}


		public async Task<SweepStatus> SweepInterBank ( string sourceAccountNo, string destinationAccountNo, string destinationBankCode, decimal amount, string tellerId, string userId )
		{
			DateTime sweepDate = DateTime.Now;

			var response = new SweepStatus();
			//get CRA Account
			decimal sourceAccountBalance = 0;
			decimal lucClosingBalance = 0;

			var balRequest = new BalanceEnqRequest(sourceAccountNo, _qoreSetting.AuthenticationKey, true);
			var balEnqResponse = await _qoreClient.GetBalance(balRequest);
			var destAccount = await this.ValidateExternalAccount(destinationBankCode, destinationAccountNo);

			if (destAccount == null)
			{
				response.Status = "Failed";
				response.StatusMessage = "Destination Account is not valid or does not exist!";
                 Log.Debug(string.Format("Destination Account {0} ::: {1} is invalid or does not exits", destAccount, destinationBankCode));


                return response;
			}
			if (destAccount.Status.ToUpper() != "SUCCESS")
            {
                response.Status = "Failed";
                response.StatusMessage = "Destination Account is not valid or does not exist! ::: " + destAccount.StatusMessage;
                Log.Debug(string.Format("Destination Account {0} ::: {1} is invalid or does not exits", destAccount, destinationBankCode));
                return response;
            }

            if (balEnqResponse != null && balEnqResponse.AvailableBalance != null)
			{
				sourceAccountBalance = balEnqResponse.AvailableBalance.Value;
			}

			if (sourceAccountBalance < amount)
			{
				response.Status = "Failed";
				response.StatusMessage = "Source Account has insufficient balance!";
                 Log.Debug(string.Format("Source Account {0} has insufficient balance! {1}", sourceAccountNo, sourceAccountBalance));

                return response;
			}

			if (sourceAccountBalance > 0)
			{

                 Log.Debug(string.Format("INTER-BANk SWEEP :::> Generating bill for SWEEP Debit Leg :: {0}", amount));
                var genGenResponse = _billMgmtService.GenerateBillReference(_sweepSettings.PayerID, _sweepSettings.PayerName, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, "SWEEP", "NGN", "SWEEP", -amount, userId);

				if (genGenResponse.Status.ToUpper() != "SUCCESS")
				{
					response.Status = "Failed";
					response.StatusMessage = "INTER-BANk SWEEP::> Bill cannot be generated for the SWEEP Interbank ::: " + genGenResponse.StatusMessage;

                     Log.Debug(string.Format("INTER-BANk SWEEP :::>  Bill cannot be generated for the SWEEP Interbank :: {0}", amount));

                    return response;

				}

                 Log.Debug(string.Format("INTER-BANk SWEEP :::> Bill {0} for SWEEP generated  Leg :: {1}. ", genGenResponse.BillReferenceNo, amount));
                var sweepId = await this.CreateSweepEntry(sweepDate, 2, sourceAccountNo, "SELF", destinationAccountNo, destinationBankCode, amount , tellerId, userId);

                 Log.Debug(string.Format("INTER-BANk SWEEP :::>   SWEEP Entry Created :: {0}. ", sweepId.ToString()));

                 Log.Debug(string.Format("INTER-BANk SWEEP :::>   Attempting to push debit leg to EBS-RCm :: {0} {1} {2}. ", _sweepSettings.PayerID, genGenResponse.BillReferenceNo.ToString(), amount.ToString()));

                var billGenResponse = await _ebsRcmService.GenerateBillReference(_sweepSettings.PayerID, genGenResponse.BillReferenceNo, _sweepSettings.AgencyCode, _sweepSettings.IntrabankRevenueCode, -amount, sweepDate.ToString("dd-MMM-yyyy"), genGenResponse.AssessmentRefNo);

				if (billGenResponse.Status.ToUpper() != "SUCCESS")
				{
					response.Status = "Failed";
					response.StatusMessage = "EBS-RCM:> Bill cannot be generated for the SWEEP Interbank ::: " + billGenResponse.StatusMessage;
					return response;

				}

                 Log.Debug(string.Format("INTER-BANk SWEEP :::>   Bill Pushed to EBS-RCM Successful :: {0} {1} {2}. ", genGenResponse.BillReferenceNo, billGenResponse.BillReferenceNo.ToString(), amount.ToString()));


                _billMgmtService.UpdateBillReferenceStatus(genGenResponse.BillReferenceNo, billGenResponse.BillReferenceNo, "Generated", userId);
				//generate narration
				var narration = CommonHelper.EnsureExactLength("DR: ITR " + this.GenerateSweepNarration(sourceAccountNo, "SELF", destinationAccountNo, destinationBankCode, _sweepSettings.InterbankRevenueCode, _sweepSettings.PayerID, billGenResponse.BillReferenceNo, _sweepSettings.PayerName), 100);
				//generate RRN
				var rrn = _qoreClient.GenerateRetrievalReferenceNo(_sweepSettings.InterbankRevenueCode);

				//Call Interbank Service to generate Bill Reference for Debit Leg
				var interBankRequest = new InterBankRequest((amount).ToString(), sourceAccountNo, balEnqResponse.Name, sourceAccountNo, destinationAccountNo, "", destinationBankCode, "", destAccount.Name, "", "", narration, rrn, "", _qoreSetting.AuthenticationKey);

				var interBankResponse = await _qoreClient.PostInterBankTransfer(interBankRequest);
				//post bill to EBS-RCM
				if (interBankResponse != null)
				{
                    if (interBankResponse.Status.ToUpper() == "SUCCESS")
                    {

                        Log.Debug(string.Format("INTER-BANk SWEEP :::>   SWEEP Debit Leg Posted to Qore Successful  :: {0} {1} {2}. ", sourceAccountNo, amount.ToString(), narration));
                        //UPDATE SWEEP ENTRY
                        await this.UpdateSweepDebitLeg(sweepId, -amount, rrn, billGenResponse.BillReferenceNo, narration, interBankResponse.Status, userId);
                        //Push Notification
                        Log.Debug(string.Format("INTER-BANk SWEEP :::>   Pushing SWEEP Debit Notification  :: {0} {1} {2}. ", _sweepSettings.PayerID, billGenResponse.BillReferenceNo.ToString(), amount.ToString()));


                        try
                        {
                            //post to EBS-RCM
                            var notification = await this.PushSweepNotification(_sweepSettings.PayerID, billGenResponse.BillReferenceNo, -amount, rrn, sourceAccountNo, sweepDate, "SWEEP", "BRANCH", "SWEEP", tellerId);

                            if (notification.Status.ToUpper() == "SUCCESS")
                            {
                                if (notification.Status != "Failed")
                                {
                                    response.Status = "Success";
                                    response.StatusMessage = "Push Notification for CR Successful::: " + notification.StatusMessage;


                                    Log.Debug(string.Format("INTER-BANk SWEEP :::>  EBS-RCM:> Push Notification for Interbank SWEEP Successful   :: {0} {1} {2} Failed! :::> {3}", _sweepSettings.PayerID, billGenResponse.BillReferenceNo.ToString(), amount.ToString(), notification.StatusMessage.ToString()));
                                }
                                else
                                {
                                    response.Status = "Failed";
                                    response.StatusMessage = "Push Notification for Interbank SWEEP Failed: " + notification.StatusMessage;

                                    Log.Debug(string.Format("INTER-BANk SWEEP :::>  EBS-RCM:> Push Notification for Interbank SWEEP Failed   :: {0} {1} {2} Failed! :::> {3}", _sweepSettings.PayerID, billGenResponse.BillReferenceNo.ToString(), amount.ToString(), notification.StatusMessage.ToString()));
                                }



                            }
                            else
                            {
                                response.Status = "Failed";
                                response.StatusMessage = "EBS-RCM::::> Bill Pushing failed for SWEEP Trxn on Bill::: " + billGenResponse.BillReferenceNo + " with RESPONSE ::: " + notification.StatusMessage;

                                Log.Debug(string.Format("INTER-BANk SWEEP :::>  EBS-RCM:> Bill pushing failed for SWEEP debit  leg   ::: {0} {1} {2} Failed! :::> {3}", _sweepSettings.PayerID, billGenResponse.BillReferenceNo.ToString(), amount.ToString(), notification.StatusMessage.ToString()));
                            }
                        }
                        catch (Exception ex)
                        {

                            Log.Debug(string.Format("INTER-BANk SWEEP :::>  EBS-RCM:> Bill pushing failed for SWEEP debit  leg   :: {0} {1} {2} Failed! :::> {3}", _sweepSettings.PayerID, billGenResponse.BillReferenceNo.ToString(), amount.ToString(), ex.ToString()));
                        }



                    }
                    else
                    {
                        response.Status = "Failed";
                        response.StatusMessage = "Inter-Bank Transfer failed for SWEEP";

                        Log.Debug(string.Format("INTER-BANk SWEEP :::>  Qore> Inter-Bank Transfer failed for SWEEP! {0}", interBankResponse.StatusMessage));
                    }
                }
				else 
				{
                    response.Status = "Failed";
                    response.StatusMessage = "Inter-Bank Transfer failed for SWEEP";
					Log.Debug("INTER-BANk SWEEP :::>  Qore> Inter-Bank Transfer failed for SWEEP! Response is null"); 
                }
			
			}
			else
			{
				response.Status = "Failed";
				response.StatusMessage = "Source Account cannot be debitted. It has ZERO balance available";

                 Log.Debug(string.Format("INTER-BANk SWEEP :::>  Qore> Source Account cannot be debitted. It has ZERO balance available!"));

            }
			return response;
		}

	}
}