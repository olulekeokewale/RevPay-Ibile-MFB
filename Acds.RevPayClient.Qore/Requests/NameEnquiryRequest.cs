namespace Acds.RevPayClient.Qore.Requests
{
    public class NameEnquiryRequest
    {
        //        {
        //  "AccountNumber": "12345567",
        //  "BankCode": "033",
        //  "Token": "c1143bfa-803b-4457-9ec2-1f74bafda126"
        //}
        public string AuthToken { get; set; }
        public string AccountNumber { get; set; }
        public string BankCode { get; set; }


        public NameEnquiryRequest () { }
        public NameEnquiryRequest ( string token, string acctNo, string bankCode )
        {
            AuthToken = token;
            AccountNumber = acctNo;
            BankCode = bankCode;


        }

        public override string ToString ()
        {
            return $"{{ \"AccountNumber\": \"{AccountNumber}\", \"BankCode\": \"{BankCode}\", \"Token\": \"{AuthToken}\" }}";
        }
    }
}
