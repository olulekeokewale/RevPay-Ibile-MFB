namespace Acds.RevPayClient.Qore.Responses
{
    public class CommercialBank
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Gateway { get; set; }
        public string Name { get; set; }
        public bool Status { get; set; }
        public string StatusDetails { get; set; }
        public bool RequestStatus { get; set; }
        public string ResponseDescription { get; set; }
        public string ResponseStatus { get; set; }
    }
}
