

namespace Acds.Core.MessagingServices.Sms
{
	using System.Collections.Generic;
	using System.Linq;
	public class SendSmsResult
	{
		public SendSmsResult()
		{
			this.Errors = new List<string>();
		}

		/// <summary>
		/// Gets a value indicating whether request has been completed successfully
		/// </summary>
		public bool Success => !Errors.Any();

		public SmsSendStatusEnum SmsSendStatus { get; set; }
		/// <summary>
		/// Add error
		/// </summary>
		/// <param name="error">Error</param>
		public void AddError(string error)
		{
			Errors.Add(error);
		}

		/// <summary>
		/// Errors
		/// </summary>
		public IList<string> Errors { get; set; }
		public string Message { get; set; }
	}
}
