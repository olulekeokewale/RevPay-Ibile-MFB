using System.Linq.Expressions;
 

namespace Acds.Core.Applications
{
    /// <summary>
    /// Menu service interface
    /// </summary>
    public partial interface IMenuService
    {
        /// <summary>
        /// Gets a Menu by identifier
        /// </summary>
        /// <param name="MenuId">Menu identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Menu
        /// </returns>
        Task<Menu> GetMenuByIdAsync(Int64 menuId);

        /// <summary>
        /// Gets a Menu by identifier
        /// </summary>
        /// <param name="MenuId">Menu identifier</param>
        /// <returns>
        /// The Menu
        /// </returns>
        Menu GetMenuById(Int64 menuId);

        /// <summary>
        /// Deletes a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteMenuAsync(Menu Menu);

        /// <summary>
        /// Deletes a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        void DeleteMenu(Menu Menu);

        /// <summary>
        /// Deletes Menus
        /// </summary>
        /// <param name="Menus">Menus</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteMenusAsync(IList<Menu> Menus);

        /// <summary>
        /// Get Menu by key
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="tenantId">tenant identifier</param>
        /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all tenants) value should be loaded if a value specific for a certain is not found</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Menu
        /// </returns>
        Task<Menu> GetMenuAsync(string key, Int64 tenantId = 0, bool loadSharedValueIfNotFound = false);

        /// <summary>
        /// Get Menu by key
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="tenantId">tenant identifier</param>
        /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all tenants) value should be loaded if a value specific for a certain is not found</param>
        /// <returns>
        /// The Menu
        /// </returns>
        Menu GetMenu(string key, Int64 tenantId = 0, bool loadSharedValueIfNotFound = false);

		/// <summary>
		/// Get Menu value by key
		/// </summary>
		/// <typeparam name="T">Type</typeparam>
		/// <param name="key">Key</param>
		/// <param name="tenantId">tenant identifier</param>
		/// <param name="defaultValue">Default value</param>
		/// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all tenants) value should be loaded if a value specific for a certain is not found</param>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the Menu value
		/// </returns>
		Task<T> GetMenuByKeyAsync<T>(string key, T defaultValue = default,
			Int64 tenantId = 0, bool loadSharedValueIfNotFound = false);

		/// <summary>
		/// Get Menu value by key
		/// </summary>
		/// <typeparam name="T">Type</typeparam>
		/// <param name="key">Key</param>
		/// <param name="tenantId">tenant identifier</param>
		/// <param name="defaultValue">Default value</param>
		/// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all tenants) value should be loaded if a value specific for a certain is not found</param>
		/// <returns>
		/// Menu value
		/// </returns>
		T GetMenuByKey<T>(string key, T defaultValue = default,
			Int64 tenantId = 0, bool loadSharedValueIfNotFound = false);

        /// <summary>
        /// Set Menu value
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <param name="tenantId">tenant identifier</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task SetMenuAsync<T>(string key, T value, Int64 tenantId = 0, bool clearCache = true);

        /// <summary>
        /// Set Menu value
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <param name="tenantId">tenant identifier</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        void SetMenu<T>(string key, T value, Int64 tenantId = 0, bool clearCache = true);

        /// <summary>
        /// Gets all Menus
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Menus
        /// </returns>
        Task<IList<Menu>> GetAllMenusAsync();

        /// <summary>
        /// Gets all Menus
        /// </summary>
        /// <returns>
        /// Menus
        /// </returns>
        IList<Menu> GetAllMenus();

        

        /// <summary>
        /// Adds a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertMenuAsync(Menu Menu, bool clearCache = true);

        /// <summary>
        /// Adds a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        void InsertMenu(Menu Menu, bool clearCache = true);

        /// <summary>
        /// Updates a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task UpdateMenuAsync(Menu Menu, bool clearCache = true);

        /// <summary>
        /// Updates a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        void UpdateMenu(Menu Menu, bool clearCache = true);
         
    }
}