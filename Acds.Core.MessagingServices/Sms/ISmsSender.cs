namespace Acds.Core.MessagingServices.Sms
{

	/// <summary>
	/// SMS sender
	/// </summary>
	public partial interface ISmsSender
	{

		SendSmsResult SendSms(SmsAccount smsAccount, string body, string toNumber, string toName);
		SendSmsResult SendSms(string apiUrl, string body, string toNumber);
	}
}
