

namespace Acds.Core.MessagingServices.Sms
{
	/// <summary>
	/// queued sms service
	/// </summary>
	public partial interface IQueuedSmsService
	{
		/// <summary>
		/// Inserts a queued sms
		/// </summary>
		/// <param name="QueuedSms">queued sms</param>
		void InsertQueuedSms(QueuedSms queuedSms);

		/// <summary>
		/// Updates a queued sms
		/// </summary>
		/// <param name="QueuedSms">queued sms</param>
		void UpdateQueuedSms(QueuedSms queuedSms);

		/// <summary>
		/// Deleted a queued sms
		/// </summary>
		/// <param name="QueuedSms">queued sms</param>
		void DeleteQueuedSms(QueuedSms queuedSms);

		/// <summary>
		/// Deleted a queued smss
		/// </summary>
		/// <param name="QueuedSmss">queued smss</param>
		void DeleteQueuedSmss(IList<QueuedSms> queuedSmsList);

		/// <summary>
		/// Gets a queued sms by identifier
		/// </summary>
		/// <param name="QueuedSmsId">queued sms identifier</param>
		/// <returns>queued sms</returns>
		QueuedSms GetQueuedSmsById(Int64 queuedSmsId);

		/// <summary>
		/// Get queued smss by identifiers
		/// </summary>
		/// <param name="QueuedSmsIds">queued sms identifiers</param>
		/// <returns>queued smss</returns>
		IList<QueuedSms> GetQueuedSmssByIds(Int64[] QueuedSmsIds);

		/// <returns>queued smss</returns>
		IPagedList<QueuedSms> SearchSmss(string fromGateway,
			string toNumber, DateTime? createdFromUtc, DateTime? createdToUtc,
			bool loadNotSentItemsOnly, bool loadOnlyItemsToBeSent, int maxSendTries,
			bool loadNewest, int pageIndex = 0, int pageSize = int.MaxValue);

		/// <summary>
		/// Delete all queued smss
		/// </summary>
		void DeleteAllSmss();
	}
}
