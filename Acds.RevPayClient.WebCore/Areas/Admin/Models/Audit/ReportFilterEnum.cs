using System.ComponentModel;

namespace Acds.RevPayClient.WebCore.Areas.Teller.Models.Reports
{
	public enum AuditReportFilterEnum
	{
		[Description("All")]
		All = 0,
		[Description("Payer ID")]
		TaxPayerId = 1,
		[Description("Teller ID")]
		TellerId = 2,
		[Description("Webguid/Bill Reference No")]
		BillReferenceNo = 3,
		[Description("Payment Reference No")]
		PaymentReference = 4,
		[Description("Transaction Status")]
		Status = 5,

	}
}


//< option > WEBGUID </ option >
//                                         < option > Payer ID </ option >
//                                         < option > Teller ID </ option >
//                                         < option > Payment Reference </ option >
//                                         < option > Status </ option >
