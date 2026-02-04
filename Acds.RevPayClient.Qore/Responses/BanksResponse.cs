namespace Acds.RevPayClient.Qore.Responses
{
    public class BanksResponse
    {
        public string StatusMessage { get; set; }
        public string Status { get; set; }
        public List<CommercialBank> Banks { get; set; }

        public BanksResponse ()
        {
            Status = "";
            StatusMessage = "";
            Banks = new List<CommercialBank>();
        }
    }
}
