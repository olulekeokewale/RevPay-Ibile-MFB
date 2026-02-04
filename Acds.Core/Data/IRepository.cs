
using System.Linq.Expressions;
namespace Acds.Core.Data
{

	public interface IRepository<TEntity, TKey>
		where TEntity : IEntity<TKey>
	{

		TEntity Add(TEntity t);
		int Count();
		void Delete(TEntity entity);
		void Dispose();
		TEntity Find(Expression<Func<TEntity, bool>> match);
		ICollection<TEntity> FindAll(Expression<Func<TEntity, bool>> match);
		IQueryable<TEntity> FindBy(Expression<Func<TEntity, bool>> predicate);
		TEntity Get(Int64 id);
		IQueryable<TEntity> GetAll();
		IQueryable<TEntity> GetAllIncluding(params Expression<Func<TEntity, object>>[] includeProperties);
		void Save();
		TEntity Update(TEntity t, object key);


		///
		////
		////
		#region Methods


		TEntity GetById(object id);
		///void Insert(TEntity entity);
        TEntity Insert ( TEntity entity );
        void Insert(IEnumerable<TEntity> entities);
		void Update(TEntity entity);
		void Update(IEnumerable<TEntity> entities);
		void Delete(IEnumerable<TEntity> entities);

		#endregion


		IQueryable<TEntity> Table { get; }

		/// <summary>
		/// Gets a table with "no tracking" enabled (EF feature) Use it only when you load record(s) only for read-only operations
		/// </summary>
		IQueryable<TEntity> TableNoTracking { get; }

		#region Async Methods 

		/// <summary>
		/// Get all entity entries
		/// </summary>
		/// <param name="func">Function to select entries</param>
		/// <param name="getCacheKey">Function to get a cache key; pass null to don't cache; return null from this function to use the default key</param>
		/// <param name="includeDeleted">Whether to include deleted items (applies only to <see cref="Nop.Core.Domain.Common.ISoftDeletedEntity"/> entities)</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the entity entries
		/// </returns>
		// Task<IList<TEntity>> GetAllAsync(Func<IQueryable<TEntity>, IQueryable<TEntity>> func = null,  bool includeDeleted = true);


		/// <summary>
		/// Get all entity entries
		/// </summary>
		/// <param name="func">Function to select entries</param>
		/// <param name="getCacheKey">Function to get a cache key; pass null to don't cache; return null from this function to use the default key</param>
		/// <param name="includeDeleted">Whether to include deleted items (applies only to <see cref="Nop.Core.Domain.Common.ISoftDeletedEntity"/> entities)</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the entity entries
		/// </returns>
		// Task<IList<TEntity>> GetAllAsync(Func<IQueryable<TEntity>, Task<IQueryable<TEntity>>> func,  bool includeDeleted = true);

		/// <summary>
		/// Get all entity entries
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
		Task<IPagedList<TEntity>> GetAllPagedAsync(Func<IQueryable<TEntity>, IQueryable<TEntity>> func = null,
			int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false, bool includeDeleted = true);

		/// <summary>
		/// Get all entity entries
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
		Task<IPagedList<TEntity>> GetAllPagedAsync(Func<IQueryable<TEntity>, Task<IQueryable<TEntity>>> func = null,
			int pageIndex = 0, int pageSize = int.MaxValue, bool getOnlyTotalCount = false, bool includeDeleted = true);

		/// <summary>
		/// Insert the entity entry
		/// </summary>
		/// <param name="entity">Entity entry</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task InsertAsync(TEntity entity, bool publishEvent = true);



		/// <summary>
		/// Insert entity entries
		/// </summary>
		/// <param name="entities">Entity entries</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task InsertAsync(IList<TEntity> entities, bool publishEvent = true);


		/// <summary>
		/// Update the entity entry
		/// </summary>
		/// <param name="entity">Entity entry</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task UpdateAsync(TEntity entity, bool publishEvent = true);


		/// <summary>
		/// Update entity entries
		/// </summary>
		/// <param name="entities">Entity entries</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task UpdateAsync(IList<TEntity> entities, bool publishEvent = true);


		/// <summary>
		/// Delete the entity entry
		/// </summary>
		/// <param name="entity">Entity entry</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task DeleteAsync(TEntity entity, bool publishEvent = true);


		/// <summary>
		/// Delete entity entries
		/// </summary>
		/// <param name="entities">Entity entries</param>
		/// <param name="publishEvent">Whether to publish event notification</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task DeleteAsync(IList<TEntity> entities, bool publishEvent = true);

		/// <summary>
		/// Delete entity entries by the passed predicate
		/// </summary>
		/// <param name="predicate">A function to test each element for a condition</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the number of deleted records
		/// </returns>
		Task<int> DeleteAsync(Expression<Func<TEntity, bool>> predicate);



		/// <summary>
		/// Loads the original copy of the entity entry
		/// </summary>
		/// <param name="entity">Entity entry</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the copy of the passed entity entry
		/// </returns>
		// Task<TEntity> LoadOriginalCopyAsync(TEntity entity);

		/// <summary>
		/// Truncates database table
		/// </summary>
		/// <param name="resetIdentity">Performs reset identity column</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		Task TruncateAsync(bool resetIdentity = false);

		#endregion

	}
}

