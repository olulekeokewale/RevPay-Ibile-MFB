using System.Text.Json;

namespace Acds.RevPayClient.WebCore.Areas.Teller.Models.Bills
{
	public class BillValidationRequest
	{
		public string BillReferenceNo { get; set; }
		public string? Date { get; set; }
		public string? TellerId { get; set; }
		public string? Currency { get; set; }
		public string? CbnCode { get; set; }
		public string? Type { get; set; }
        public override string ToString ()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
