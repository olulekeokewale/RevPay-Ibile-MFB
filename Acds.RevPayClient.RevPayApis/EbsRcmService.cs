namespace Acds.RevPayClient.RevPayApis
{
    using Acds.RevPayClient.RevPayApis.Bills;
    using Acds.RevPayClient.RevPayApis.Payers;
    using Acds.RevPayClient.RevPayApis.Payments;
    using log4net;
    using Newtonsoft.Json;
    using System.Security.Cryptography;
    using System.Text;
    using static System.Net.Mime.MediaTypeNames;


    public class EbsRcmService : IEbsRcmService
    {
        private readonly EbsRcmSettings _ebsSettings;
        private static readonly ILog Log = LogManager.GetLogger(typeof(EbsRcmService));
        // private static readonly HttpClient client = new HttpClient();

        public string _hash { get; set; }


        private string ComputeHash ( string hashKey, string server )
        {

            //SHA512(Key + State )'
            string strEnc = hashKey + server;
            string hash = "";

            using (var sha512 = SHA512.Create())
            {

                byte[] bytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(strEnc));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                hash = builder.ToString();

            }

            return hash;
        }
        private string ComputeHash ( string hashKey, string webguid, string server )
        {

            //S SHA512(Key + WebGuid + State)

            string strEnc = hashKey + webguid + server;
            string hash = "";

            using (var sha512 = SHA512.Create())
            {

                byte[] bytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(strEnc));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                hash = builder.ToString();

            }

            return hash;
        }
        private string ComputeHash ( string hashKey, string webguid, string server, string amount )
        {

            //S SHA512(Key + WebGuid + State)

            string strEnc = hashKey + webguid + server + amount;
            string hash = "";

            using (var sha512 = SHA512.Create())
            {

                byte[] bytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(strEnc));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                hash = builder.ToString();

            }

            return hash;
        }
        private string ComputeHashWithAgHead ( string hashKey, string agencyHead, string server )
        {

            //S SHA512(Key + WebGuid + State)

            string strEnc = hashKey + server + agencyHead;
            string hash = "";

            using (var sha512 = SHA512.Create())
            {

                byte[] bytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(strEnc));

                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                hash = builder.ToString();

            }

            return hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ebsSettings"></param>
        public EbsRcmService ( EbsRcmSettings ebsSettings )
        {

            _ebsSettings = ebsSettings;
            _hash = string.Empty;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<IList<BillType>> GetBillTypes ()
        {
            var billTypes = new List<BillType>();
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(3600) // Set timeout to 10 seconds
            };
            var url = _ebsSettings.BaseUrl + "Billtype";

            _hash = ComputeHash(_ebsSettings.HashKey, _ebsSettings.Server);

            string jsonBody = "{ ";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "'";
            jsonBody = jsonBody + "}";
            var content = new StringContent(jsonBody, null, "application/json");

            if (Log.IsDebugEnabled)
            {
                Log.Debug("GetBillTypes ::::: " + jsonBody);
            }
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;
            // request.Content.
            //request.Headers.Add("clientId", _ebsSettings.ClientId);
            //request.Headers.Add("state", _ebsSettings.Server);
            //request.Headers.Add("hash", _hash);



            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var strResponse = await response.Content.ReadAsStringAsync();
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("GetBillTypes=> Response ::::: " + strResponse);
                }
                billTypes = JsonConvert.DeserializeObject<List<BillType>>(strResponse);


                return billTypes;
            }
            catch (Exception ex)
            {
                Log.Error("GetAgencyCode ::::: " + ex.Message);
            }

            return new List<BillType>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<IList<AgencyCode>> GetAgencyCode ()
        {
            var agencyCode = new List<AgencyCode>();
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(3600) // Set timeout to 10 seconds
            };
            var url = _ebsSettings.BaseUrl + "AgencyCode";

            _hash = ComputeHash(_ebsSettings.HashKey, _ebsSettings.Server);

            string jsonBody = "{ ";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "'";
            jsonBody = jsonBody + "}";
            var content = new StringContent(jsonBody, null, "application/json");

            if (Log.IsDebugEnabled)
            {
                Log.Debug("GetAgencyCode ::::: " + jsonBody);
            }
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;
            // request.Content.
            //request.Headers.Add("clientId", _ebsSettings.ClientId);
            //request.Headers.Add("state", _ebsSettings.Server);
            //request.Headers.Add("hash", _hash);



            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var strResponse = await response.Content.ReadAsStringAsync();
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("GetAgencyCode=> Response ::::: " + strResponse);
                }
                agencyCode = JsonConvert.DeserializeObject<List<AgencyCode>>(strResponse);
                return agencyCode;
            }
            catch (Exception ex)
            {
                Log.Error("GetAgencyCode ::::: " + ex.Message);
            }
            return new List<AgencyCode>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="agencyHead"></param>
        /// <returns></returns>
        public async Task<IList<RevenueCode>> GetRevenueCodes ( string agencyHead )
        {
            var revenueCode = new List<RevenueCode>();
            using HttpClient client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(300) // Set timeout to 10 seconds
            };
            //Base URL     : https://revpay.ebs-rcm.com/BankPay/interface/
            var url = _ebsSettings.BaseUrl + "RevCodeByAgencyRef";

            _hash = ComputeHashWithAgHead(_ebsSettings.HashKey, agencyHead, _ebsSettings.Server);

            string jsonBody = "{ ";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "',";
            jsonBody = jsonBody + "'agencyHead': '" + agencyHead + "'";
            jsonBody = jsonBody + "}";
            var content = new StringContent(jsonBody, null, "application/json");

            if (Log.IsDebugEnabled)
            {
                Log.Debug("GetRevenueCodes ::::: " + jsonBody);
            }
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;
            // request.Content.
            //request.Headers.Add("clientId", _ebsSettings.ClientId);
            //request.Headers.Add("state", _ebsSettings.Server);
            //request.Headers.Add("hash", _hash);


            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var strResponse = await response.Content.ReadAsStringAsync();
                revenueCode = JsonConvert.DeserializeObject<List<RevenueCode>>(strResponse);

                return revenueCode;
            }
            catch (Exception ex)
            {
                Log.Error("GetRevenueCodes ::::: " + ex.Message);

            }

            return new List<RevenueCode>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="payerId"></param>
        /// <returns></returns>
        public async Task<Payer> ValidatePayerId ( string payerId )
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(3600) // Set timeout to 10 seconds
            };
            var url = _ebsSettings.BaseUrl + "VerifyPID";

            //https://xxsg.ebs-rcm.com/Interface/VerifyPID
            //Hash Computation : SHA512(Key + Pid + State)
            _hash = ComputeHash(_ebsSettings.HashKey, payerId, _ebsSettings.Server);

            string jsonBody = "{ ";
            jsonBody = jsonBody + "'Pid' : '" + payerId + "',";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "'";
            jsonBody = jsonBody + "}";

            if (Log.IsDebugEnabled)
            {
                Log.Debug("ValidatePayerId ::::: " + jsonBody);
            }
            var content = new StringContent(jsonBody, null, "application/json");
            Payer payer = new Payer();

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;
            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    var strResponse = await response.Content.ReadAsStringAsync();
                    if (Log.IsDebugEnabled)
                    {
                        Log.Debug("ValidatePayerId=> Response ::::: " + strResponse);
                    }
                    payer = JsonConvert.DeserializeObject<Payer>(strResponse);
                }
                else
                {
                    payer.ResponseCode = "Failed";
                }



                //payer = JsonConvert.DeserializeObject<Payer>(strResponse);

            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                payer.ResponseCode = "Failed";
                payer.Status = "Not Found";
                payer.StatusMessage = "Payer not found.";
                // Handle 404 specifically
                //Console.WriteLine($"Resource not found: {ex.Message}");
                Log.Error("ValidatePayerId ::::: " + ex.Message);
            }
            catch (HttpRequestException ex)
            {
                // Handle other HTTP errors
                payer.ResponseCode = "Failed";
                //Console.WriteLine($"HTTP request error: {ex.Message}");
                Log.Error("ValidatePayerId ::::: Http Error " + ex.Message);
            }
            catch (Exception ex)
            {
                payer.ResponseCode = "Failed";
                // Handle other errors (e.g., network issues)
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Log.Error("ValidatePayerId ::::: " + ex.Message);
            }




            return payer;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="referenceNo"></param>
        /// <param name="date"></param>
        /// <param name="tellerId"></param>
        /// <param name="currency"></param>
        /// <param name="cbnCode"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<BillReference> ValidateReference ( string referenceNo, string type, string? date = null, string? tellerId = null, string? currency = null, string? cbnCode = null )
        {

            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(3600) // Set timeout to 10 seconds
            };
            var url = _ebsSettings.BaseUrl + "Validate";
            //Hash Computation : SHA512(Key + WebGuid + State)

            _hash = ComputeHash(_ebsSettings.HashKey, referenceNo, _ebsSettings.Server);

            string jsonBody = "{ ";
            jsonBody = jsonBody + "'WebGuid' : '" + referenceNo + "',";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "',";
            jsonBody = jsonBody + "'tellerId': '" + (tellerId == null ? "" : tellerId.Trim()) + "',";
            jsonBody = jsonBody + "'Currency': '" + (currency == null ? "" : currency.Trim()) + "',";
            jsonBody = jsonBody + "'CbnCode': '" + (cbnCode == null ? "" : cbnCode.Trim()) + "',";
            jsonBody = jsonBody + "'Type': '" + (type == null ? "" : type.Trim()) + "'";
            jsonBody = jsonBody + "}";


            var content = new StringContent(jsonBody, null, "application/json");

            if (Log.IsDebugEnabled)
            {
                Log.Debug("ValidateReference ::::: " + jsonBody);
            }
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;



            BillReference billRef = new BillReference();

            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var strResponse = await response.Content.ReadAsStringAsync();
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("GenerateBillReference=> Response ::::: " + strResponse);
                }
                billRef = JsonConvert.DeserializeObject<BillReference>(strResponse);

                return billRef;
            }
            catch (Exception ex)
            {
                Log.Error("ValidateReference ::::: " + ex.Message);
                billRef.Status = "Failed";
                billRef.StatusMessage = ex.Message;

            }

            return billRef;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="payerId"></param>
        /// <param name="referenceNo"></param>
        /// <param name="agencyCode"></param>
        /// <param name="revenueCode"></param>
        /// <param name="amount"></param>
        /// <param name="appliedDate"></param>
        /// <param name="assessRfNo"></param>
        /// <returns></returns>
        public async Task<BillResponse> GenerateBillReference ( string payerId, string referenceNo, string agencyCode, string revenueCode, decimal amount, string appliedDate, string assessRfNo )
        {
            //https://xxsg.ebs-rcm.com/Interface/Webguid
            var billRef = new BillResponse();
            var url = _ebsSettings.BaseUrl + "Webguid";
            //Hash Computation :  SHA512(Key + PID + State + Amount)
            _hash = ComputeHash(_ebsSettings.HashKey, payerId, _ebsSettings.Server, amount.ToString());


            string jsonBody = "{ ";
            jsonBody = jsonBody + "'Pid' : '" + payerId + "',";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'Amount' : '" + amount.ToString() + "',";
            jsonBody = jsonBody + "'AgencyCode' : '" + agencyCode + "',";
            jsonBody = jsonBody + "'RevCode' : '" + revenueCode + "',";
            jsonBody = jsonBody + "'AppliedDate' : '" + appliedDate + "',";
            jsonBody = jsonBody + "'AssessmentRef' : '" + assessRfNo + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "',";
            jsonBody = jsonBody + "}";

            if (Log.IsDebugEnabled)
            {
                Log.Debug("GenerateBillReference ::::: " + jsonBody);
            }
            var content = new StringContent(jsonBody, null, "application/json");
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(3600) // Set timeout to 10 seconds
            };

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;


            try
            {
                var response = await client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                var strResponse = await response.Content.ReadAsStringAsync();
                if (Log.IsDebugEnabled)
                {
                    Log.Debug("GenerateBillReference=> Response ::::: " + strResponse);
                }
                billRef = JsonConvert.DeserializeObject<BillResponse>(strResponse);
                return billRef;
            }
            catch (Exception ex)
            {
                Log.Error("GenerateBillReference Error ::::: " + ex.Message);
                billRef.Status = "Failed";
                billRef.StatusMessage = ex.Message;

            }


            return billRef;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="payment"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<NotificationResponse> PushPaymentNotification ( string payerId, string referenceNo, string amountpaid, string paymentref, string creditaccount, string tranDate, string paymentChannel, string tellerName, string bankNote, string tellerID )
        {
            var notificationResponse = new NotificationResponse();
            //Hash Computation : SHA512(Key + WebGuid + State + Amount
            //https://xxsg.ebs-rcm.com/Interface/Payment
            var url = _ebsSettings.BaseUrl + "Payment";
            //Hash Computation :  SHA512(Key + PID + State + Amount)
            _hash = ComputeHash(_ebsSettings.HashKey, referenceNo, _ebsSettings.Server, amountpaid.ToString());

            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(3600) // Set timeout to 10 seconds
            };
            string jsonBody = "{ ";
            jsonBody = jsonBody + "'webguid' : '" + referenceNo + "',";
            jsonBody = jsonBody + "'amountpaid' : '" + amountpaid + "',";
            jsonBody = jsonBody + "'paymentref' : '" + paymentref + "',";
            jsonBody = jsonBody + "'creditaccount' : '" + creditaccount + "',";
            jsonBody = jsonBody + "'date' : '" + tranDate + "',";
            jsonBody = jsonBody + "'PaymentChannel' : '" + paymentChannel + "',";
            jsonBody = jsonBody + "'TellerName' : '" + tellerName + "',";
            jsonBody = jsonBody + "'BankNote' : '" + bankNote + "',";
            jsonBody = jsonBody + "'tellerID' : '" + tellerID.Replace("N-","") + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "'";
            jsonBody = jsonBody + "}";

            if (Log.IsDebugEnabled)
            {
                Log.Debug("PushPaymentNotification-> Request :::::  " + jsonBody);
            }
            var content = new StringContent(jsonBody, null, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;

            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var strResponse = await response.Content.ReadAsStringAsync();
            try
            {
                Log.Debug("PushPaymentNotification->Response ::::: " + strResponse);
                notificationResponse = JsonConvert.DeserializeObject<NotificationResponse>(strResponse);
                if (notificationResponse != null) {

                    if (notificationResponse.ResponseCode != null)
                    {
                        if (notificationResponse.ResponseCode.ToUpper() == "SUCCESSFULL")
                        {
                            notificationResponse.Status = "SUCCESS";
                            Log.Debug("PushPaymentNotification->Response ::::: " + strResponse + " >>> SUCCESS");
                        }
                        else
                        {
                            notificationResponse.Status = "Failed";
                            Log.Debug("PushPaymentNotification->Response ::::: " + strResponse + " >>> FAILED");
                        }
                    }

                    return notificationResponse;

                }
                else
                {
                    notificationResponse = new NotificationResponse();
                    notificationResponse.Status = "Failed";
                    notificationResponse.StatusMessage = "No Response from EBS RCM";
                }
                
            }
            catch (Exception ex)
            {
                notificationResponse = new NotificationResponse();
                notificationResponse.Status = "Failed";
                notificationResponse.StatusMessage = ex.Message;

                Log.Error("PushPaymentNotification ::::: " + ex.Message);
            }


            return notificationResponse;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paymentRef"></param>
        /// <returns></returns>
        public async Task<ReceiptResponse> ReceiptReprint ( string paymentRef )
        {


            //https://xxsg.ebs-rcm.com/Interface/ReceiptByPaymentRef


            var client = new HttpClient();
            var url = _ebsSettings.BaseUrl + "ReiptByPaymentRef";
            //    Hash Computation : SHA512(Key + PaymentRef + State)
            _hash = ComputeHash(_ebsSettings.HashKey, paymentRef, _ebsSettings.Server);

            string jsonBody = "{ ";
            jsonBody = jsonBody + "'PaymentRef' : '" + paymentRef + "',";
            jsonBody = jsonBody + "'State' : '" + _ebsSettings.Server + "',";
            jsonBody = jsonBody + "'Hash' : '" + _hash + "',";
            jsonBody = jsonBody + "'clientId': '" + _ebsSettings.ClientId + "'";
            jsonBody = jsonBody + "}";
            var content = new StringContent(jsonBody, null, "application/json");

            if (Log.IsDebugEnabled)
            {
                Log.Debug("ReceiptReprint ::::: " + jsonBody);
            }
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Content = content;
            // request.Content.
            //request.Headers.Add("clientId", _ebsSettings.ClientId);
            //request.Headers.Add("state", _ebsSettings.Server);
            //request.Headers.Add("hash", _hash);

            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var strResponse = await response.Content.ReadAsStringAsync();
            if (Log.IsDebugEnabled)
            {
                Log.Debug("ReceiptReprint=> Response ::::: " + strResponse);
            }

            var receipt = JsonConvert.DeserializeObject<ReceiptResponse>(strResponse);


            return receipt;
        }

        public Task<string> ExtractType(string payerId)
        {
            // IDE0057: Substring(0) is equivalent to the original string, so just return the string as is.
            return Task.FromResult(string.IsNullOrEmpty(payerId)
    ? string.Empty
    : payerId.Substring(0, 1));
        }
    }
}









































