

namespace Acds.Core.Data
{
	using Microsoft.EntityFrameworkCore;
	using System;
	using System.Collections.Generic;
	using System.Linq;
	using System.Linq.Expressions;
	using System.Threading.Tasks;
	using System.Transactions;

	public class Repository<TEntity, TKey> : IRepository<TEntity, TKey>
		where TEntity : class, IEntity<TKey>
	{

		protected DbContext _context;
		private DbSet<TEntity> _dbSet;


		#region Utilities

		/// <summary>
		/// Rollback of entity changes and return full error message
		/// </summary>
		/// <param name="exception">Exception</param>
		/// <returns>Error message</returns>
		protected string GetFullErrorTextAndRollbackEntityChanges ( DbUpdateException exception )
		{
			//rollback entity changes
			if (_context is DbContext dbContext)
			{
				var entries = dbContext.ChangeTracker.Entries()
					.Where(e => e.State == Microsoft.EntityFrameworkCore.EntityState.Added || e.State == EntityState.Modified).ToList();

				entries.ForEach(entry => entry.State = EntityState.Unchanged);
			}

			_context.SaveChanges();
			return exception.ToString();
		}



		/// <summary>
		/// Adds "deleted" filter to query which contains <see cref="ISoftDeletedEntity"/> entries, if its need
		/// </summary>
		/// <param name="query">Entity entries</param>
		/// <param name="includeDeleted">Whether to include deleted items</param>
		/// <returns>Entity entries</returns>
		protected virtual IQueryable<TEntity> AddDeletedFilter ( IQueryable<TEntity> query, in bool includeDeleted )
		{
			if (includeDeleted)
				return query;

			if (typeof(TEntity).GetInterface(nameof(ISoftDeletedEntity)) == null)
				return query;

			return query.OfType<ISoftDeletedEntity>().Where(entry => !entry.Deleted).OfType<TEntity>();
		}

		/// <summary>
		/// Transactionally deletes a list of entities
		/// </summary>
		/// <param name="entities">Entities to delete</param>
		protected virtual async Task DeleteAsync ( IList<TEntity> entities )
		{
			using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
			// await _dataProvider.BulkDeleteEntitiesAsync(entities);
			transaction.Complete();
		}

		/// <summary>
		/// Soft-deletes <see cref="ISoftDeletedEntity"/> entities
		/// </summary>
		/// <param name="entities">Entities to delete</param>
		protected virtual async Task DeleteAsync<T> ( IList<T> entities ) where T : ISoftDeletedEntity, TEntity
		{
			foreach (var entity in entities)
				entity.Deleted = true;
			//  await _dataProvider.UpdateEntitiesAsync(entities);
		}
		#endregion

		#region Sync Methods



		public Repository ( DbContext context, DbSet<TEntity> dbSet )
		{
			_context = context;
			_dbSet = dbSet;
		}

		public IQueryable<TEntity> GetAll ()
		{
			return _dbSet;
		}

		public virtual TEntity Get ( Int64 id )
		{
			return _dbSet.Find(id);
			// return _dbSet.Find(id);
		}

		public virtual TEntity Add ( TEntity t )
		{

			_dbSet.Add(t);
			_context.SaveChanges();
			return t;
		}

		public virtual TEntity Find ( Expression<Func<TEntity, bool>> match )
		{
			return _dbSet.FirstOrDefault(match);
		}

		public ICollection<TEntity> FindAll ( Expression<Func<TEntity, bool>> match )
		{
			return _dbSet.Where(match).ToList();
		}

		public virtual void Delete ( TEntity entity )
		{
			_dbSet.Remove(entity);
			_context.SaveChanges();
		}

		public virtual TEntity Update ( TEntity t, object key )
		{
			if (t == null)
				return null;
			TEntity exist = _dbSet.Find(key);

			if (exist != null)
			{
				_context.Entry(exist).CurrentValues.SetValues(t);
				_context.Entry(exist).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
				try
				{
					_context.SaveChanges();
				}
				catch (Exception ex)
				{

				}

			}


			return exist;
		}

		public int Count ()
		{
			return _dbSet.Count();
		}

		public virtual void Save ()
		{

			_context.SaveChanges();
		}

		public virtual IQueryable<TEntity> FindBy ( Expression<Func<TEntity, bool>> predicate )
		{
			IQueryable<TEntity> query = _dbSet.Where(predicate);
			return query;
		}

		public IQueryable<TEntity> GetAllIncluding ( params Expression<Func<TEntity, object>>[] includeProperties )
		{

			IQueryable<TEntity> queryable = GetAll();
			foreach (Expression<Func<TEntity, object>> includeProperty in includeProperties)
			{

				queryable = queryable.Include<TEntity, object>(includeProperty);
			}

			return queryable;
		}

		private bool disposed = false;

		/// <summary>
		/// Gets a table
		/// </summary>
		public virtual IQueryable<TEntity> Table => Entities;

		/// <summary>
		/// Gets a table with "no tracking" enabled (EF feature) Use it only when you load record(s) only for read-only operations
		/// </summary>
		public virtual IQueryable<TEntity> TableNoTracking => Entities.AsNoTracking();

		protected virtual void Dispose ( bool disposing )
		{
			if (!this.disposed)
			{
				if (disposing)
				{
					_context.Dispose();
				}
				this.disposed = true;
			}
		}

		public void Dispose ()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		public TEntity GetById ( object id )
		{
			return Entities.Find(id);
		}

		/// <summary>
		/// Get paged list of all entity entries
		/// </summary>
		/// <param name="func">Function to select entries</param>
		/// <param name="pageIndex">Page index</param>
		/// <param name="pageSize">Page size</param>
		/// <param name="getOnlyTotalCount">Whether to get only the total number of entries without actually loading data</param>
		/// <param name="includeDeleted">Whether to include deleted items (applies only to <see cref="Nop.Core.Domain.Common.ISoftDeletedEntity"/> entities)</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the paged list of entity entries
		/// </returns>
		public virtual async Task<IPagedList<TEntity>> GetAllPagedAsync ( Func<IQueryable<TEntity>, Task<IQueryable<TEntity>>> func = null,
			int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false, bool includeDeleted = true )
		{
			var query = AddDeletedFilter(Table, includeDeleted);

			query = func != null ? await func(query) : query;

			return await query.ToPagedListAsync(pageIndex, pageSize, getOnlyTotalCount);
		}

		/// <summary>
		/// Insert entity
		/// </summary>
		/// <param name="entity">Entity</param>
		//public virtual void Insert ( TEntity entity )
		//{
		//	if (entity == null)
		//		throw new ArgumentNullException(nameof(entity));

		//	try
		//	{
		//		Entities.Add(entity);
		//		_context.SaveChanges();
		//	}
		//	catch (DbUpdateException exception)
		//	{
		//		//ensure that the detailed error text is saved in the Log
		//		throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
		//	}
		//}
        /// <summary>
        /// Insert entity
        /// </summary>
        /// <param name="entity">Entity</param>
        public virtual TEntity Insert ( TEntity entity )
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            try
            { 
                var entry =   Entities.Add(entity);
                _context.SaveChanges();
                return entry.Entity;               // Entity now contains the generated ID
            }
            catch (DbUpdateException exception)
            {
                //ensure that the detailed error text is saved in the Log
                throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
            }
        }

        /// <summary>
        /// Insert entities
        /// </summary>
        /// <param name="entity">IEnumerable<TEntity></param>
        public virtual void Insert ( IEnumerable<TEntity> entities )
		{
			if (entities == null)
				throw new ArgumentNullException(nameof(entities));

			try
			{
				Entities.AddRange(entities);
				_context.SaveChanges();
			}
			catch (DbUpdateException exception)
			{
				//ensure that the detailed error text is saved in the Log
				throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
			}
		}

		/// <summary>
		/// Update entity
		/// </summary>
		/// <param name="entity">Entity</param>
		public virtual void Update ( TEntity entity )
		{
			if (entity == null)
				throw new ArgumentNullException(nameof(entity));

			try
			{
				Entities.Update(entity);
				_context.SaveChanges();
			}
			catch (DbUpdateException exception)
			{
				//ensure that the detailed error text is saved in the Log
				throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
			}
		}

		/// <summary>
		/// Update entities
		/// </summary>
		/// <param name="entities">Entities</param>
		public virtual void Update ( IEnumerable<TEntity> entities )
		{
			if (entities == null)
				throw new ArgumentNullException(nameof(entities));

			try
			{
				Entities.UpdateRange(entities);
				_context.SaveChanges();
			}
			catch (DbUpdateException exception)
			{
				//ensure that the detailed error text is saved in the Log
				//    throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
			}
		}


		/// <summary>
		/// Delete entities
		/// </summary>
		/// <param name="entities">Entities</param>
		public virtual void Delete ( IEnumerable<TEntity> entities )
		{
			if (entities == null)
				throw new ArgumentNullException(nameof(entities));

			try
			{
				Entities.RemoveRange(entities);
				_context.SaveChanges();
			}
			catch (DbUpdateException exception)
			{
				//ensure that the detailed error text is saved in the Log
				throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
			}
		}


		/// <summary>
		/// Gets an entity set
		/// </summary>
		protected virtual DbSet<TEntity> Entities
		{
			get
			{
				if (_dbSet == null)
					_dbSet = _context.Set<TEntity>();

				return _dbSet;
			}
		}

		#endregion

		#region Async Methods  





		/// <summary>
		/// Get paged list of all entity entries
		/// </summary>
		/// <param name="func">Function to select entries</param>
		/// <param name="pageIndex">Page index</param>
		/// <param name="pageSize">Page size</param>
		/// <param name="getOnlyTotalCount">Whether to get only the total number of entries without actually loading data</param>
		/// <param name="includeDeleted">Whether to include deleted items (applies only to <see cref="Nop.Core.Domain.Common.ISoftDeletedEntity"/> entities)</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the paged list of entity entries
		/// </returns>
		public virtual async Task<IPagedList<TEntity>> GetAllPagedAsync ( Func<IQueryable<TEntity>, IQueryable<TEntity>> func = null,
			int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false, bool includeDeleted = true )
		{
			var query = AddDeletedFilter(Table, includeDeleted);

			query = func != null ? func(query) : query;

			return await query.ToPagedListAsync(pageIndex, pageSize, getOnlyTotalCount);
		}



		/// <summary>
		/// Insert the entity entry
		/// </summary>
		/// <param name="entity">Entity entry</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task InsertAsync ( TEntity entity, bool publishEvent = true )
		{
			if (entity == null)
				throw new ArgumentNullException(nameof(entity));

			try
			{
				await Entities.AddAsync(entity);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateException exception)
			{
				//ensure that the detailed error text is saved in the Log
				throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
			}
		}



		/// <summary>
		/// Insert entity entries
		/// </summary>
		/// <param name="entities">Entity entries</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task InsertAsync ( IList<TEntity> entities, bool publishEvent = true )
		{
			if (entities == null)
				throw new ArgumentNullException(nameof(entities));

			using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
			//await _dataProvider.BulkInsertEntitiesAsync(entities);
			transaction.Complete();

			if (!publishEvent)
				return;

			//event notification
			//foreach (var entity in entities)
			//    await _eventPublisher.EntityInsertedAsync(entity);
		}

		/// <summary>
		/// Insert entity entries
		/// </summary>
		/// <param name="entities">Entity entries</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		public virtual void Insert ( IList<TEntity> entities, bool publishEvent = true )
		{
			if (entities == null)
				throw new ArgumentNullException(nameof(entities));

			using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
			//_dataProvider.BulkInsertEntities(entities);
			transaction.Complete();

			if (!publishEvent)
				return;

			//event notification
			//foreach (var entity in entities)
			//    _eventPublisher.EntityInserted(entity);
		}


		/// <summary>
		/// Update the entity entry
		/// </summary>
		/// <param name="entity">Entity entry</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task UpdateAsync ( TEntity entity, bool publishEvent = true )
		{
			if (entity == null)
				throw new ArgumentNullException(nameof(entity));

			// await _dataProvider.UpdateEntityAsync(entity);
			try
			{
				Entities.Update(entity);
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateException exception)
			{
				//ensure that the detailed error text is saved in the Log
				throw new Exception(GetFullErrorTextAndRollbackEntityChanges(exception), exception);
			}
			////event notification
			//if (publishEvent)
			//    await _eventPublisher.EntityUpdatedAsync(entity);
		}


		/// <summary>
		/// Update entity entries
		/// </summary>
		/// <param name="entities">Entity entries</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task UpdateAsync ( IList<TEntity> entities, bool publishEvent = true )
		{
			if (entities == null)
				throw new ArgumentNullException(nameof(entities));
			if (entities.Count == 0)
				return;

			//   await _dataProvider.UpdateEntitiesAsync(entities);

			//event notification
			if (!publishEvent)
				return;

			//foreach (var entity in entities)
			//    await _eventPublisher.EntityUpdatedAsync(entity);
		}


		/// <summary>
		/// Delete the entity entry
		/// </summary>
		/// <param name="entity">Entity entry</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task DeleteAsync ( TEntity entity, bool publishEvent = true )
		{
			switch (entity)
			{
				case null:
					throw new ArgumentNullException(nameof(entity));

				case ISoftDeletedEntity softDeletedEntity:
					softDeletedEntity.Deleted = true;
					// await _dataProvider.UpdateEntityAsync(entity);
					break;

				default:
					//await _dataProvider.DeleteEntityAsync(entity);
					break;
			}

			//event notification
			//if (publishEvent)
			//    await _eventPublisher.EntityDeletedAsync(entity);
		}


		/// <summary>
		/// Delete entity entries
		/// </summary>
		/// <param name="entities">Entity entries</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task DeleteAsync ( IList<TEntity> entities, bool publishEvent = true )
		{
			if (entities == null)
				throw new ArgumentNullException(nameof(entities));

			if (!entities.Any())
				return;

			await DeleteAsync(entities);

			//event notification
			if (!publishEvent)
				return;

			//foreach (var entity in entities)
			//    await _eventPublisher.EntityDeletedAsync(entity);
		}

		/// <summary>
		/// Delete entity entries by the passed predicate
		/// </summary>
		/// <param name="predicate">A function to test each element for a condition</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the number of deleted records
		/// </returns>
		public virtual async Task<int> DeleteAsync ( Expression<Func<TEntity, bool>> predicate )
		{
			if (predicate == null)
				throw new ArgumentNullException(nameof(predicate));

			using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
			var countDeletedRecords = 0;// await _dataProvider.BulkDeleteEntitiesAsync(predicate);
			transaction.Complete();

			return countDeletedRecords;
		}


		/// <summary>
		/// Truncates database table
		/// </summary>
		/// <param name="resetIdentity">Performs reset identity column</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		public virtual async Task TruncateAsync ( bool resetIdentity = false )
		{
			//await _dataProvider.TruncateAsync<TEntity>(resetIdentity);
		}

		#endregion
	}

}
