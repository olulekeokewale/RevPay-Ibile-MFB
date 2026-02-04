namespace Acds.Core.MessagingServices.Sms
{
	/// <summary>
	/// SMS template service
	/// </summary>
	public partial interface ISmsTemplateService
	{
		/// <summary>
		/// Delete a Sms template
		/// </summary>
		/// <param name="SmsTemplate">Sms template</param>
		void DeleteSmsTemplate(SmsTemplate smsTemplate);

		/// <summary>
		/// Inserts a Sms template
		/// </summary>
		/// <param name="SmsTemplate">Sms template</param>
		void InsertSmsTemplate(SmsTemplate smsTemplate);

		/// <summary>
		/// Updates a Sms template
		/// </summary>
		/// <param name="SmsTemplate">Sms template</param>
		void UpdateSmsTemplate(SmsTemplate smsTemplate);

		/// <summary>
		/// Gets a Sms template by identifier
		/// </summary>
		/// <param name="SmsTemplateId">Sms template identifier</param>
		/// <returns>Sms template</returns>
		SmsTemplate GetSmsTemplateById(int smsTemplateId);


		IList<SmsTemplate> GetSmsTemplatesByName(string smsTemplateName);


		IList<SmsTemplate> GetAllSmsTemplates();

		/// <summary>
		/// Create a copy of Sms template with all depended data
		/// </summary>
		/// <param name="SmsTemplate">Sms template</param>
		/// <returns>Sms template copy</returns>
		SmsTemplate CopySmsTemplate(SmsTemplate SmsTemplate);
	}
}
