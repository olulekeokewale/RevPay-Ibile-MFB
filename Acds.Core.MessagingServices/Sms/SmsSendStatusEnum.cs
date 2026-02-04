namespace Acds.Core.MessagingServices.Sms
{

	using System.ComponentModel;
	public enum SmsSendStatusEnum
	{
		[Description("New")] New = 0,
		[Description("Sent")] Sent = 1,
		[Description("Pending")] Pending = -1,
		[Description("Failed")] Paid = -2,

	}

}
