namespace Acds.RevPayClient.Qore.Responses
{
    public class NameEnquiryResponse
    {
        public string Name { get; set; }
        public string BVN { get; set; }
        public string KYC { get; set; }
        public bool IsSuccessful { get; set; }
        public string SessionID { get; set; }
        public string ResponseMessage { get; set; }
        public string DefaultGateWay { get; set; }
        public string InstitutionCode { get; set; }
        public string StatusMessage { get; set; }
        public string Status { get; set; }

        public NameEnquiryResponse ()
        {
            Status = "";
            StatusMessage = "";

        }
    }
}
