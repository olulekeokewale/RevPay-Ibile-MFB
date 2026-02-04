using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;


namespace Acds.RevPayClient.WebCore.Areas.Teller.Models.Bills
{
	public class BillViewModel
	{
		public string SNo { get; set; }
		public string RequestToken { get; set; }
		public string PayerId { get; set; }
        public string PayerType { get; set; }
        public string PayerName { get; set; }
		public string AgencyCode { get; set; }
		public string RevenueCode { get; set; }
		public string Amount { get; set; }
		public string AmountCollected { get; set; }
		public string AmountOutstanding { get; set; }


		public string Currency { get; set; }

		public string BillType { get; set; }

		public string BillReferenceNo { get; set; }
		public Int64 TransactionId { get; set; }

		public string AppliedDate { get; set; }
		public DateTime DateCreated { get; set; }
		public string LastModifiedBy { get; set; }
		public DateTime LastModifiedDate { get; set; }
		public string CreatedBy { get; set; }
		public string BillStatus { get; set; }
		public int ViewRights { get; set; } // 0 = No rights, 1 = Collect Payment, 2 = Authorize Collection 
		public int Authorized { get; set; } //1 = Authorized, 0 = Not Authorized

		public IList<SelectListItem> BillTypes { get; set; }
        public bool IsAuthorized { get;   set; }
        public bool IsCompleted { get;   set; }
        public string? TransactionToken { get;   set; }

        public BillViewModel ()
		{
			ViewRights = 0;
			BillTypes = new List<SelectListItem>();
		}

		public BillViewModel ( string payerId )
		{
			PayerId = payerId;
			ViewRights = 0;
			BillTypes = new List<SelectListItem>();

		}

        public string ToString ()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
