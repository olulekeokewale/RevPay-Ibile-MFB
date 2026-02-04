namespace Acds.RevPayClient.Web.Areas.Supervisor.Models
{
    public class SweepReportFilter
    {
        public string SourceAccountNo { get; set; }
        public string DestinationAccountNo { get; set; }
        public string SourceBank { get; set; }
        public string DestinatonBank { get; set; }
        public DateTime? sweepDate { get; set; }
        public int? sweepTypeId { get; set; }

    }
}
