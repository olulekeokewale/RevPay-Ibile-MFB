using System.Text.Json;

namespace Acds.RevPayClient.RevPayApis.Bills
{
	public class BillResponse
	{
		public string BillReferenceNo
		{
			get
			{
				return Webguid;
			}
		}
		public string Webguid { get; set; }
		public string Status { get; set; }
		public string StatusMessage { get; set; }

        public string ToString ()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
