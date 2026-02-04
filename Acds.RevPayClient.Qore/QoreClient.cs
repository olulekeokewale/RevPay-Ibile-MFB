using Acds.Core.CommonHelper;
using Acds.RevPayClient.Qore.Requests;
using Acds.RevPayClient.Qore.Responses;
using log4net;
using Newtonsoft.Json;
using System.Text;

namespace Acds.RevPayClient.Qore
{

	public class QoreClient : IQoreClient
	{
		private readonly QoreSetting _qoreSettings;
		private static readonly ILog Log = LogManager.GetLogger(typeof(QoreClient));
		public QoreClient ( QoreSetting qoreSettings )
		{

			_qoreSettings = qoreSettings;

		}
		//Generate RRN
		public string GenerateRetrievalReferenceNo ( string code )
		{
			string refNo = CommonHelper.EnsureMaximumLength(code + CommonHelper.GenerateRandomDigitCode(6), 12);

			return refNo;
		}

		//Generate Narration
		public string GenerateNarration ( string revenueCode, string payerId, string billReferenceNo, string payerName )
		{
			//B.   4010001 by C-1172544 / 11725441 - 3708968 - 160 / A - STAR HOTEL
			//	4010001: The Revenue Code
			//	C - 1172444: Payer Id
			//	11725441 - 3708968 - 160: Bill Reference
			//	A STAR HOTEL: Name of the Payer

			return $"{revenueCode} by {payerId}/{billReferenceNo}/{payerName}";
		}
		//Debit API
		public async Task<DebitResponse> PostDebit ( DebitRequest request )
		{

			var response = new DebitResponse();

			var client = new HttpClient();

			//RetrievalReference
			//AccountNumber
			//NibssCode
			//Amount
			//Fee
			//Narration
			//Token
			//GLCode
			try
			{

				var jsonBody = new
				{
					RetrievalReference = request.RetrievalReference,
					AccountNumber = request.AccountNumber,
					NibssCode = request.NibssCode,
					Amount = request.Amount * 100,
					Fee = request.Fee * 100,
					Narration = request.Narration,
					Token = request.AuthToken,
					GLCode = request.GLCode
				};
				var jsonData = JsonConvert.SerializeObject(jsonBody); // or use JsonConvert.SerializeObject(body) for Newtonsoft.Json
				if (Log.IsDebugEnabled)
				{
					Log.Debug("PostDebit ::::: " + jsonBody);
				}
				var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

				// Add headers
				client.DefaultRequestHeaders.Add("Accept", "application/json");

				// Send a POST request
				var serverResponse = await client.PostAsync(_qoreSettings.DebitTrxnUrl, content);
				// Handle the response
				if (serverResponse.IsSuccessStatusCode)
				{
					Console.WriteLine("Data sent successfully");

					// Read and deserialize the JSON response
					var jsonResponse = await serverResponse.Content.ReadAsStringAsync();

					// Deserialize the JSON into an object (replace ResponseObject with your expected class)
					response = JsonConvert.DeserializeObject<DebitResponse>(jsonResponse);
                    Log.Debug("PostDebit ::::: Response >> " + jsonResponse);
                }
				else
				{
					Console.WriteLine("Error sending data");
				}

				//response = JsonConvert.DeserializeObject<DebitResponse>(strResponse);
				if (response != null)
				{
					if (response.ResponseCode == "00")
					{
						response.Status = "Success";
						response.StatusMessage = "Transaction Successful!";
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = response.ResponseMessage;
					}
				}
				else
				{
					response = new DebitResponse();
					response.Status = "Failed";
					response.StatusMessage = "An error occurred while processing your transaction.";

				}
			}
			catch (Exception ex)
			{
				response = new DebitResponse();
				response.Status = "Failed";
				response.StatusMessage = "An error occurred while processing your transaction.";

			}


			return response;


		}
		//Credit API
		public async Task<CreditResponse> PostCredit ( CreditRequest request )
		{
			var response = new CreditResponse();

			var client = new HttpClient();

			//RetrievalReference
			//AccountNumber
			//NibssCode
			//Amount
			//Fee
			//Narration
			//Token
			//GLCode

			try
			{

				var jsonBody = new
				{
					RetrievalReference = request.RetrievalReference,
					AccountNumber = request.AccountNumber,
					NibssCode = request.NibssCode,
					Amount = request.Amount * 100,
					Fee = request.Fee * 100,
					Narration = request.Narration,
					Token = request.AuthToken,
					GLCode = request.GLCode
				};
				if (Log.IsDebugEnabled)
				{
					Log.Debug("PostCredit ::::: " + jsonBody);
				}
				var jsonData = JsonConvert.SerializeObject(jsonBody); // or use JsonConvert.SerializeObject(body) for Newtonsoft.Json

				var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

				// Add headers
				client.DefaultRequestHeaders.Add("Accept", "application/json");

				// Send a POST request
				var serverResponse = await client.PostAsync(_qoreSettings.CreditTrxnUrl, content);
				// Handle the response
				if (serverResponse.IsSuccessStatusCode)
				{
					Console.WriteLine("Data sent successfully");

					// Read and deserialize the JSON response
					var jsonResponse = await serverResponse.Content.ReadAsStringAsync();
                    Log.Debug("PostCredit ::::: Response ::: " + jsonResponse);
                    // Deserialize the JSON into an object (replace ResponseObject with your expected class)
                    response = JsonConvert.DeserializeObject<CreditResponse>(jsonResponse);
				}
				else
				{
                    Log.Error("Error PostCredit ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ResponseMessage);

                    Console.WriteLine("Error sending data");
				}

				//response = JsonConvert.DeserializeObject<DebitResponse>(strResponse);
				if (response != null)
				{
					if (response.ResponseCode == "00")
					{
						response.Status = "Success";
						response.StatusMessage = "Transaction Successful!";
                        Log.Debug("GetBalance ::::: Response ::: " + response.StatusMessage);
                    }
					else
					{
						response.Status = "Failed";
						response.StatusMessage = response.ResponseMessage;
						Log.Error("Error PostCredit ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ResponseMessage);

                       // Log.Error("Error GetBalance ::::: Response ::: " + response.StatusMessage);
                    }
				}
				else
				{
					response = new CreditResponse();
					response.Status = "Failed";
					response.StatusMessage = "An error occurred while processing your transaction.";
                    Log.Error("Error PostCredit ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ResponseMessage);

                }
            }
			catch (Exception ex)
			{
				Log.Error("Error PostCredit ::::: " + ex);

			}


			return response;
		}
		//Webhook 
		//Transaction status query
		public async Task<TransactionResponse> GetTransaction ( TransactionRequest request )
		{
			var response = new TransactionResponse();
			var client = new HttpClient();

			try
			{

				var jsonBody = new
				{
					RetrievalReference = request.RetrievalReference,
					TransactionDate = request.TransactionDate,
					TransactionType = request.TransactionType,
                    AccountNumber = request.AccountToCredit,
                    Amount = request.Amount,
					Token = _qoreSettings.AuthenticationKey
				};

				if (Log.IsDebugEnabled)
				{
					Log.Debug("GetTransaction ::::: " + jsonBody);
				}
				var jsonData = JsonConvert.SerializeObject(jsonBody); // or use JsonConvert.SerializeObject(body) for Newtonsoft.Json

				var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

				// Add headers
				client.DefaultRequestHeaders.Add("Accept", "application/json");

				// Send a POST request
				var serverResponse = await client.PostAsync(_qoreSettings.DebitTrxnUrl, content);
				// Handle the response
				if (serverResponse.IsSuccessStatusCode)
				{
					Console.WriteLine("Data sent successfully");

					// Read and deserialize the JSON response
					var jsonResponse = await serverResponse.Content.ReadAsStringAsync();

					// Deserialize the JSON into an object (replace ResponseObject with your expected class)
					response = JsonConvert.DeserializeObject<TransactionResponse>(jsonResponse);
				}
				else
				{
					Console.WriteLine("Error sending data");
					Log.Error("Error GetTransaction ::::: Response Code ::: " + serverResponse.StatusCode + " - Response Description ::: " + serverResponse.Content.ToString());

				}

				//response = JsonConvert.DeserializeObject<DebitResponse>(strResponse);
				if (response != null)
				{
					if (response.ResponseCode == "00")
					{
						response.Status = "Success";
						response.StatusMessage = "Transaction Successful!";
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = response.ResponseMessage;
						Log.Error("Error GetTransaction ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ResponseMessage);
					}
				}
				else
				{
					response = new TransactionResponse();
					response.Status = "Failed";
					response.StatusMessage = "An error occurred while processing your transaction.";
					Log.Error("Error GetTransaction ::::: Response Code ::: " + serverResponse.StatusCode + " - Response Description ::: " + serverResponse.Content.ToString());

				}
			}
			catch (Exception ex)
			{
				Log.Error("Error GetTransaction ::::: Response Code ::: " + ex );

				response = new TransactionResponse();
				response.Status = "Failed";
				response.StatusMessage = "An error occurred while processing your transaction.";

			}


			return response;


		}
		//Reversal Api
		public async Task<ReversalResponse> PostReversal ( ReversalRequest request )
		{
			var client = new HttpClient();
			var response = new ReversalResponse();
			//request.AddHeader("accept", "application/json");
			//request.AddJsonBody("{\"RetrievalReference\":\"sfdffs\",\"TransactionDate\":\"sfs\",\"TransactionType\":\"sfs\",\"Amount\":\"3333\",\"Token\":\"fsdfd\"}", false);

			string jsonBody = "{ ";
			jsonBody = jsonBody + "'RetrievalReference' : '" + request.RetrievalReference + "',";
			jsonBody = jsonBody + "'TransactionDate' : '" + request.TransactionDate + "',";
			jsonBody = jsonBody + "'TransactionType': '" + request.TransactionType + "',";
			jsonBody = jsonBody + "'Amount': '" + request.Amount + "',";
			jsonBody = jsonBody + "'Token': '" + request.AuthToken + "'";
			jsonBody = jsonBody + "}";
			var content = new StringContent(jsonBody, null, "application/json");

			if (Log.IsDebugEnabled)
			{
				Log.Debug("PostReversal ::::: " + jsonBody);
			}
			var clientReq = new HttpRequestMessage(HttpMethod.Post, _qoreSettings.ReversalUrl);
			clientReq.Headers.Add("accept", "application/json");
			clientReq.Content = content;
			// request.Content.
			//request.Headers.Add("clientId", _ebsSettings.ClientId);
			//request.Headers.Add("state", _ebsSettings.Server);
			//request.Headers.Add("hash", _hash);

			var serverResponse = await client.SendAsync(clientReq);
			serverResponse.EnsureSuccessStatusCode();

			var strResponse = await serverResponse.Content.ReadAsStringAsync();


			var reversalResponse = JsonConvert.DeserializeObject<ReversalResponse>(strResponse);


			return reversalResponse;
		}
		//BankOne Balance enquiry API
		public async Task<BalanceEnqResponse> GetBalance ( BalanceEnqRequest request )
		{
			// var client = new HttpClient();
			//			{
			//				"AuthenticationCode": "c1143bfa-803b-4457-9ec2-1f74bafda126",
			//  "AccountNo": "1100298224"
			//}
			//"https://staging.mybankone.com/thirdpartyapiservice/apiservice/Account/AccountEnquiry"
			var response = new BalanceEnqResponse();
			try
			{
				var paramString = "";
				string jsonBody = "{ ";
				jsonBody = jsonBody + "\"AuthenticationCode\" : \"" + request.AuthToken + "\",";
				jsonBody = jsonBody + "\"AccountNo\" : \"" + request.AccountNumber + "\" ";

				jsonBody = jsonBody + "}";
				var content = new StringContent(jsonBody, null, "application/json");


				//if (Log.IsDebugEnabled)
					Log.Debug("GetBalance ::::: " + jsonBody);

                using (HttpClient client = new HttpClient())
				{
					client.DefaultRequestHeaders.Accept.Clear();
					//client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
					//client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/xml"));
					//client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

					try
					{
						// Add headers
						client.DefaultRequestHeaders.Add("Accept", "application/json");

						// Send a POST request
						var serverResponse = await client.PostAsync(_qoreSettings.BalanceEnquiryUrl, content);
						// Handle the response
						if (serverResponse.IsSuccessStatusCode)
						{
							Console.WriteLine("Data sent successfully");

							// Read and deserialize the JSON response
							var jsonResponse = await serverResponse.Content.ReadAsStringAsync();
                            Log.Debug("GetBalance ::::: Response ::: " + jsonResponse);
                            // Deserialize the JSON into an object (replace ResponseObject with your expected class)
                            response = JsonConvert.DeserializeObject<BalanceEnqResponse>(jsonResponse);
							response.AvailableBalance = response.AvailableBalance / 100;

							if (response.AvailableBalance == 0) response.ResponseDescription = "Successful";
                         


                        }
                        else
						{
							Console.WriteLine("Error sending data");
						//	Log.Debug("Error getting balance- " + serverResponse.Content.ToString());
							Log.Error("Error GetBalance ::::: Response Code ::: " + serverResponse.StatusCode + " - Response Description ::: " + serverResponse.Content.ToString());

						}


						//response = JsonConvert.DeserializeObject<DebitResponse>(strResponse);
						if (response != null)
						{
							if (response.ResponseDescription == "Successful")
							{
								response.Status = "Success";
								response.ResponseMessage = "Transaction Successful!";
							}
							else
							{
								response.Status = "Failed";
								response.ResponseMessage = response.ResponseMessage;
								//Log.Debug("Error getting balance- " + response.ResponseMessage);
								Log.Error("Error GetBalance ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ResponseMessage);

							}
						}
						else
						{
							response = new BalanceEnqResponse();
							response.Status = "Failed";
							response.ResponseMessage = "An error occurred while processing your transaction.";
							//Log.Debug("Error getting balance-An error occurred while processing your transaction.");
							Log.Error("Error GetBalance ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ResponseDescription);

						}

					}
					catch (Exception ex)
					{
						Log.Error("Error GetBalance ::::: Error getting balance", ex); 
						//Log.Debug("Error GetBalance ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ResponseDescription);

					}



				}


			}
			catch (Exception ex)
			{
				response = new BalanceEnqResponse();
				response.Status = "Failed";
				response.ResponseMessage = "Account not found! Endpoint returned unkown format.";

				Log.Debug("Error PostInterBankTransfer ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ToString());
			}


			return response;
		}
		//Account Statement API
		public async Task<StatmentEnqResponse> GetAccountStatement ( StatmentEnqRequest request )
		{
			//"https://staging.mybankone.com/BankOneWebAPI/api/Account/GenerateAccountStatement2/2"
			var response = new StatmentEnqResponse();
			var client = new HttpClient();
			var paramString = "";

			if (!string.IsNullOrEmpty(request.AuthToken))
			{
				paramString = string.Format("authToken={0}", request.AuthToken);
			}
			if (!string.IsNullOrEmpty(request.AccountNumber))
			{
				paramString += string.Format("&accountNumber={0}", request.AccountNumber);
			}
			if (!string.IsNullOrEmpty(request.FromDate))
			{
				paramString += string.Format("&fromDate={0}", request.FromDate);
			}
			if (!string.IsNullOrEmpty(request.ToDate))
			{
				paramString += string.Format("&toDate={0}", request.ToDate);
			}
			if (!string.IsNullOrEmpty(request.InstitutionCode))
			{
				paramString += string.Format("&institutionCode={0}", request.InstitutionCode);
			}
			paramString += string.Format("&arrangeAsc={0}", request.ArrangeAsc);
			paramString += string.Format("&isPdf={0}", request.IsPdf);
			paramString += string.Format("&showSerialNumber={0}", request.ShowSerialNumber);
			paramString += string.Format("&showTransactionDate={0}", request.ShowTransactionDate);
			paramString += string.Format("&showReversedTransactions={0}", request.ShowReversedTransactions);
			paramString += string.Format("&showInstrumentNumber={0}", request.ShowInstrumentNumber);



			var url = _qoreSettings.StatementEnquiryUrl + paramString;

			if (Log.IsDebugEnabled)
			{
				Log.Debug("GetBalance ::::: " + url);
			}
			var clientRequest = new HttpRequestMessage(HttpMethod.Post, url);

			var callResponse = await client.SendAsync(clientRequest);
			callResponse.EnsureSuccessStatusCode();

			var strResponse = await callResponse.Content.ReadAsStringAsync();


			response = JsonConvert.DeserializeObject<StatmentEnqResponse>(strResponse);



			return response;
			//return response;
		}

		public async Task<TransactionResponse> PostTransaction ( TransactionRequest request )
		{
			var response = new TransactionResponse();
			//var billValidation = await _ebsRcmService.ValidateReference(bill.BillReferenceNo, bill.BillType, null, tellerId, bill.Currency, "");

			//get GL balance
			var balEnqRequest = new BalanceEnqRequest();
			balEnqRequest.ComputeWithdrawableBalance = true;
			balEnqRequest.AuthToken = _qoreSettings.AuthenticationKey;
			balEnqRequest.AccountNumber = request.AccountToCredit;
			//balEnqRequest.
			var balEnqResponse = await this.GetBalance(balEnqRequest);

			if (balEnqResponse != null)
			{
				if (balEnqResponse.Status == "Success")
				{


					//Credit Account
					var tranNaration = "";
					var creditRequest = new CreditRequest(_qoreSettings.AuthenticationKey, request.RetrievalReference, request.AccountToCredit, _qoreSettings.NibssCode, request.Amount, 0, _qoreSettings.CrGLAccount, request.Narration);

					CreditResponse creditResponse = await this.PostCredit(creditRequest);

					if (creditResponse.IsSuccessful && creditResponse.ResponseCode == "00")
					{
						response.RetrievalReferenceNo = creditResponse.Reference;
						response.Status = "Success";
						response.StatusMessage = "Account Credit Successful. " + creditResponse.ResponseDescription;
                        Log.Debug("PostTransaction ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + request.Narration);

                        return response;
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = "Account Credit Failed. " + creditResponse.ResponseDescription;
						Log.Error("Error PostTransaction ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + request.Narration);

						return response;
					}
				}
				else
				{
					response.Status = "Failed";
					response.StatusMessage = "Balance enquiry failed. " + balEnqResponse.ResponseMessage;
					Log.Error("Error PostTransaction ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + balEnqResponse.ResponseMessage);

					return response;
				}
			}
			else
			{
				response.Status = "Failed";
				response.StatusMessage = "Balance enquiry failed. Unknown erro has occurred. Check Logs for more information.";
                Log.Error("Error PostTransaction ::::: Response Code ::: " + "Balance enquiry failed. Unknown erro has occurred. Check Logs for more information.");

                return response;
			}
			//return response;
		}

		public async Task<BanksResponse> GetAllBanks ()
		{
			var response = new BanksResponse();
			var client = new HttpClient();

			try
			{
				var commercialBankUrl = _qoreSettings.CommercialBanksUrl;

				//https://staging.mybankone.com/ThirdPartyAPIService/APIService/BillsPayment/GetCommercialBanks/Token
				var completeUrl = string.Format(commercialBankUrl, _qoreSettings.AuthenticationKey);
				// Add headers
				client.DefaultRequestHeaders.Add("Accept", "application/json");

				// Send a POST request
				var serverResponse = await client.GetAsync(completeUrl);
				// Handle the response
				if (serverResponse.IsSuccessStatusCode)
				{
					Console.WriteLine("Data sent successfully");

					// Read and deserialize the JSON response
					var jsonResponse = await serverResponse.Content.ReadAsStringAsync();

					// Deserialize the JSON into an object (replace ResponseObject with your expected class)
					List<CommercialBank> banks = JsonConvert.DeserializeObject<List<CommercialBank>>(jsonResponse);
					if (banks != null && banks.Count > 0)
					{
						response.Banks = banks.OrderBy(b => b.Code).ToList();
						response.Status = "Success";
						response.StatusMessage = "Banks retrieved successfully!";
					}
					else
					{
						response.Status = "Failed";
						response.StatusMessage = "An error occurred while  retrieving commercial banks.";
					}
				}
				else
				{
					Console.WriteLine("Error sending data");
				}


			}
			catch (Exception ex)
			{
				response = new BanksResponse();
				response.Status = "Failed";
				response.StatusMessage = "An error occurred while retrieving commercial banks.";

			}


			return response;

		}

		//Interbank name enquiry API
		public async Task<NameEnquiryResponse> NameEnquiry ( NameEnquiryRequest request )
		{

			var response = new NameEnquiryResponse();

			var client = new HttpClient();

			try
			{
                Log.Debug( request.ToString()); // or use JsonConvert.SerializeObject(body) for Newtonsoft.Json
                //"{\"AccountNumber\":\"121211\",\"BankCode\":\"11111\",\"Token\":\"11111\"}"
                var jsonBody = new
				{
					AccountNumber = request.AccountNumber,
					BankCode = request.BankCode,
					Token = request.AuthToken,
				};
				var jsonData = JsonConvert.SerializeObject(jsonBody); // or use JsonConvert.SerializeObject(body) for Newtonsoft.Json
				if (Log.IsDebugEnabled)
				{
					Log.Debug("NameEnquiry ::::: " + jsonBody);
				}
				var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

				// Add headers
				client.DefaultRequestHeaders.Add("Accept", "application/json");

				// Send a POST request
				var serverResponse = await client.PostAsync(_qoreSettings.InterBankNameEnqUrl, content);
				// Handle the response
				if (serverResponse.IsSuccessStatusCode)
				{
					Console.WriteLine("Data sent successfully");

					// Read and deserialize the JSON response
					var jsonResponse = await serverResponse.Content.ReadAsStringAsync();
                    Log.Debug("NameEnquiry ::::: Response ::: " + jsonResponse);

                    // Deserialize the JSON into an object (replace ResponseObject with your expected class)
                    response = JsonConvert.DeserializeObject<NameEnquiryResponse>(jsonResponse);

				}
				else
				{
					Console.WriteLine("Error sending data");
					response.Status = "Failed";
					response.StatusMessage = "An error occurred validating account number.";

					Log.Debug("Error NameEnquiry ::::: Response Code ::: " + serverResponse.StatusCode + " - Response Description ::: " + serverResponse.ToString());

				}

				//response = JsonConvert.DeserializeObject<DebitResponse>(strResponse);

			}
			catch (Exception ex)
			{

				response.Status = "Failed";
				response.StatusMessage = "An error occurred validating account number.";

			}


			return response;


		}

		public async Task<InterBankResponse> PostInterBankTransfer ( InterBankRequest request )
		{
			var response = new InterBankResponse();

			var client = new HttpClient();

            //			{
            //				"Amount":"5000",
            //    "AppzoneAccount":"",
            //    "Payer":"Sylvestre Rice",
            //    "PayerAccountNumber" :"1100037557",
            //    "ReceiverAccountNumber":"2100036200",
            //    "ReceiverAccountType":"",
            //    "ReceiverBankCode":"076",
            //    "ReceiverPhoneNumber":"",
            //    "ReceiverName":"",
            //    "ReceiverBVN":"",
            //    "ReceiverKYC":"",
            //    "Narration":"Trf to Jason Bourne",
            //    "TransactionReference":"TF24107924",
            //    "NIPSessionID":"",
            //    "Token":"xxxxxxxxxxxxxxxxxxxxxxxxxxx"
            //}
            if (Log.IsDebugEnabled)
            {
                Log.Debug("PostInterBankTransfer ::::: InterBankRequest :::: " + request.ToString());
            }
            try
			{

				var jsonBody = new
				{
					Amount = Convert.ToDecimal( request.Amount)*100,
					AppzoneAccount = request.AppzoneAccount,
					Payer = request.Payer,
					PayerAccountNumber = request.PayerAccountNumber,
					ReceiverAccountNumber = request.ReceiverAccountNumber,
					ReceiverAccountType = request.ReceiverAccountType,
					ReceiverBankCode = request.ReceiverBankCode,
					ReceiverPhoneNumber = request.ReceiverPhoneNumber,
					ReceiverName = request.ReceiverName,
					ReceiverBVN = request.ReceiverBVN,
					ReceiverKYC = request.ReceiverKYC,
					Narration = request.Narration,
					TransactionReference = request.TransactionReference,
					NIPSessionID = request.NIPSessionID,
					Token = request.Token
				};

				if (Log.IsDebugEnabled)
				{
					Log.Debug("PostInterBankTransfer ::::: Request ::: " + jsonBody);
				}
				var jsonData = JsonConvert.SerializeObject(jsonBody); // or use JsonConvert.SerializeObject(body) for Newtonsoft.Json

				var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

				// Add headers
				client.DefaultRequestHeaders.Add("Accept", "application/json");

				// Send a POST request
				var serverResponse = await client.PostAsync(_qoreSettings.InterBankTransferUrl, content);
				// Handle the response
				if (serverResponse.IsSuccessStatusCode)
				{
					Console.WriteLine("Data sent successfully");

					// Read and deserialize the JSON response
					var jsonResponse = await serverResponse.Content.ReadAsStringAsync();
                    if (Log.IsDebugEnabled)
                    {
                        Log.Debug("PostInterBankTransfer ::::: Response :::: " + jsonResponse);
                    }
                    // Deserialize the JSON into an object (replace ResponseObject with your expected class)
                    response = JsonConvert.DeserializeObject<InterBankResponse>(jsonResponse);
				}
				else
				{
					Console.WriteLine("Error sending data");
				}

				//response = JsonConvert.DeserializeObject<DebitResponse>(strResponse);
				if (response != null)
				{
					if (response.ResponseCode == "00" && response.Status.ToUpper()=="SUCCESSFUL")
					{
						response.Status = "Success";
						response.StatusMessage = "Transaction Successful!";
                        Log.Debug("SUCCESS PostInterBankTransfer ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ToString());
                    }
					else
					{
						response.Status = "Failed";
						response.StatusMessage = response.ResponseDescription;
						Log.Debug("Error PostInterBankTransfer ::::: Response Code ::: " + response.ResponseCode + " - Response Description ::: " + response.ToString());
					}
				}
				else
				{
					response = new InterBankResponse();
					response.Status = "Failed";
					response.StatusMessage = "An error occurred while processing your transaction.";

				}
			}
			catch (Exception ex)
			{
                if (Log.IsDebugEnabled)
                {
                    Log.Error("ERROR PostInterBankTransfer ::::: Response :::: " + ex.Message);
                }
            }


			return response;
		}
	}
}
