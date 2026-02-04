namespace Acds.Core.MessagingServices.Sms
{
	/// <summary>
	/// Queued email service
	/// </summary>
	public partial class QueuedSmsService : IQueuedSmsService
	{
		#region Fields


		private readonly IQueuedSmsRepository _queuedSmsRepository;

		#endregion

		#region Ctor

		public QueuedSmsService(
			IQueuedSmsRepository queuedSmsRepository)
		{


			this._queuedSmsRepository = queuedSmsRepository;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Inserts a queued email
		/// </summary>
		/// <param name="QueuedSms">Queued email</param>        
		public virtual void InsertQueuedSms(QueuedSms QueuedSms)
		{
			if (QueuedSms == null)
				throw new ArgumentNullException(nameof(QueuedSms));

			_queuedSmsRepository.Add(QueuedSms);


		}

		/// <summary>
		/// Updates a queued email
		/// </summary>
		/// <param name="QueuedSms">Queued email</param>
		public virtual void UpdateQueuedSms(QueuedSms QueuedSms)
		{
			if (QueuedSms == null)
				throw new ArgumentNullException(nameof(QueuedSms));

			_queuedSmsRepository.Update(QueuedSms);

			//event notification
			//   _eventPublisher.EntityUpdated(QueuedSms);
		}

		/// <summary>
		/// Deleted a queued email
		/// </summary>
		/// <param name="QueuedSms">Queued email</param>
		public virtual void DeleteQueuedSms(QueuedSms QueuedSms)
		{
			if (QueuedSms == null)
				throw new ArgumentNullException(nameof(QueuedSms));

			_queuedSmsRepository.Delete(QueuedSms);

			//event notification
			//  _eventPublisher.EntityDeleted(QueuedSms);
		}

		/// <summary>
		/// Deleted a queued emails
		/// </summary>
		/// <param name="QueuedSmss">Queued emails</param>
		public virtual void DeleteQueuedSmss(IList<QueuedSms> QueuedSmss)
		{
			if (QueuedSmss == null)
				throw new ArgumentNullException(nameof(QueuedSmss));
			foreach (var QueuedSms in QueuedSmss)
				_queuedSmsRepository.Delete(QueuedSms);

			//event notification
			//foreach (var QueuedSms in QueuedSmss)
			//{
			//    _eventPublisher.EntityDeleted(QueuedSms);
			//}
		}

		/// <summary>
		/// Gets a queued email by identifier
		/// </summary>
		/// <param name="QueuedSmsId">Queued email identifier</param>
		/// <returns>Queued email</returns>
		public virtual QueuedSms GetQueuedSmsById(Int64 QueuedSmsId)
		{
			if (QueuedSmsId == 0)
				return null;

			return _queuedSmsRepository.Find(q => q.Id == QueuedSmsId);
		}

		/// <summary>
		/// Get queued emails by identifiers
		/// </summary>
		/// <param name="QueuedSmsIds">queued email identifiers</param>
		/// <returns>Queued emails</returns>
		public virtual IList<QueuedSms> GetQueuedSmssByIds(Int64[] QueuedSmsIds)
		{
			if (QueuedSmsIds == null || QueuedSmsIds.Length == 0)
				return new List<QueuedSms>();

			var query = from qe in _queuedSmsRepository.GetAll().AsEnumerable()
						where QueuedSmsIds.Contains(qe.Id)
						select qe;
			var QueuedSmss = query.ToList();
			//sort by passed identifiers
			var sortedQueuedSmss = new List<QueuedSms>();
			foreach (var id in QueuedSmsIds)
			{
				var QueuedSms = QueuedSmss.Find(x => x.Id == id);
				if (QueuedSms != null)
					sortedQueuedSmss.Add(QueuedSms);
			}

			return sortedQueuedSmss;
		}

		/// <summary>
		/// Gets all queued emails
		/// </summary>
		/// <param name="fromEmail">From Email</param>
		/// <param name="toEmail">To Email</param>
		/// <param name="createdFromUtc">Created date from (UTC); null to load all records</param>
		/// <param name="createdToUtc">Created date to (UTC); null to load all records</param>
		/// <param name="loadNotSentItemsOnly">A value indicating whether to load only not sent emails</param>
		/// <param name="loadOnlyItemsToBeSent">A value indicating whether to load only emails for ready to be sent</param>
		/// <param name="maxSendTries">Maximum send tries</param>
		/// <param name="loadNewest">A value indicating whether we should sort queued email descending; otherwise, ascending.</param>
		/// <param name="pageIndex">Page index</param>
		/// <param name="pageSize">Page size</param>
		/// <returns>Email item list</returns>
		public virtual IPagedList<QueuedSms> SearchSmss(string fromGateway,
			string toNumber, DateTime? createdFromUtc, DateTime? createdToUtc,
			bool loadNotSentItemsOnly, bool loadOnlyItemsToBeSent, int maxSendTries,
			bool loadNewest, int pageIndex = 0, int pageSize = int.MaxValue)
		{
			fromGateway = (fromGateway ?? string.Empty).Trim();
			toNumber = (toNumber ?? string.Empty).Trim();

			var query = _queuedSmsRepository.GetAll().AsEnumerable();
			if (!string.IsNullOrEmpty(fromGateway))
				query = query.Where(qe => qe.From.Contains(fromGateway));
			if (!string.IsNullOrEmpty(toNumber))
				query = query.Where(qe => qe.ToNumber.Contains(toNumber));
			if (createdFromUtc.HasValue)
				query = query.Where(qe => qe.Created >= createdFromUtc);
			if (createdToUtc.HasValue)
				query = query.Where(qe => qe.Created <= createdToUtc);
			if (loadNotSentItemsOnly)
				query = query.Where(qe => !qe.SentOnUtc.HasValue);
			if (loadOnlyItemsToBeSent)
			{
				var nowUtc = DateTime.UtcNow;
				query = query.Where(qe => !qe.DontSendBeforeDateUtc.HasValue || qe.DontSendBeforeDateUtc.Value <= nowUtc);
			}

			query = query.Where(qe => qe.SentTries < maxSendTries);
			query = loadNewest ?
				//load the newest records
				query.OrderByDescending(qe => qe.Created) :
				//load by priority
				query.OrderByDescending(qe => qe.Priority).ThenBy(qe => qe.Created);
			query = query.Take(pageSize);
			var QueuedSmss = new PagedList<QueuedSms>(query.ToList(), pageIndex, pageSize);
			return QueuedSmss;
		}

		/// <summary>
		/// Delete all queued emails
		/// </summary>
		public virtual void DeleteAllSmss()
		{
			//do all databases support "Truncate command"?
			//var QueuedSmsTableName = _dbContext.GetTableName<QueuedSms>();
			//_dbContext.ExecuteSqlCommand($"TRUNCATE TABLE [{QueuedSmsTableName}]");

			//var QueuedSmss = _queuedSmsRepository.Table.ToList();
			//foreach (var qe in QueuedSmss)
			//    _queuedSmsRepository.Delete(qe);
		}

		#endregion
	}
}