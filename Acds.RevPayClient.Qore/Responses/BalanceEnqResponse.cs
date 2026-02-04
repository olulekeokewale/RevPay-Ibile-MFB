namespace Acds.RevPayClient.Qore.Responses
{
    public class BalanceEnqResponse
    {
        //{
        //  "AvailableBalance": "1,010.00",
        //  "LedgerBalance": "1,010.00",
        //  "WithdrawableBalance": "510.00",
        //  "AccountType": "Savings/Current Account"
        //}


        public string Name { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public string Nuban { get; set; }
        public string Number { get; set; }
        public string ProductCode { get; set; }
        public string PhoneNuber { get; set; }
        public string BVN { get; set; }
        public decimal? AvailableBalance { get; set; }
        public decimal LedgerBalance { get; set; }
        public string AccountType { get; set; }
        public string ResponseCode { get; set; }
        public string Status { get; set; }
        public string ResponseDescription { get; set; }
        public string ResponseMessage { get; set; }
        public string ResponseStatus { get; set; }
        public string RequestStatus { get; set; }
        public string FreezeStatus { get; set; }
        public string LienStatus { get; set; }
        public string PNDStatus { get; set; }
        public bool IsSuccessful { get; set; }
    }
}
