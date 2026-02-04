using Acds.Core.Data;
using Acds.Core.CommonHelper;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection;
 

namespace Acds.Core.Applications
{
    /// <summary>
    /// Menu manager
    /// </summary>
    public partial class MenuService : IMenuService
	{
        #region Fields

        protected readonly IMenuRepository  _menuRepository;
        
        #endregion

        #region Ctor

        public MenuService(IMenuRepository menuRepository )
        {
            _menuRepository = menuRepository;
            
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Gets all menus
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the menus
        /// </returns>
        protected virtual async Task<IDictionary<string, IList<Menu>>> GetAllMenusDictionaryAsync()
        {
			var menus = await GetAllMenusAsync();
			var dictionary = new Dictionary<string, IList<Menu>>();
			foreach (var s in menus)
			{
				var resourceName = s.Name.ToLowerInvariant();
                var menuForCaching = new Menu
                {
                    Id = s.Id,
                    Name = s.Name,
                    Action = s.Action,
                    Controller = s.Controller,
                    Icon = s.Icon,
                    Description = s.Description,
                    ParentMenuId = s.ParentMenuId,
                    Order = s.Order,
                    Created = s.Created,
                    Updated = s.Updated,
                    Visible = s.Visible,
                    CreatedBy = s.CreatedBy,
                    LastModifiedBy = s.LastModifiedBy,
                    TenantId = s.TenantId
                };

				if (!dictionary.ContainsKey(resourceName))
					//first Menu
					dictionary.Add(resourceName, new List<Menu>
						{
							menuForCaching
						});
				else
					//already added
					//most probably it's the Menu with the same name but for some certain store (TenantId > 0)
					dictionary[resourceName].Add(menuForCaching);
			}

			return dictionary;
			 
        }

        /// <summary>
        /// Gets all menus
        /// </summary>
        /// <returns>
        /// Menus
        /// </returns>
        protected virtual IDictionary<string, IList<Menu>> GetAllMenusDictionary()
        {
			var menus = GetAllMenus();

			var dictionary = new Dictionary<string, IList<Menu>>();
			foreach (var s in menus)
			{
				var resourceName = s.Name.ToLowerInvariant();
				var menuForCaching = new Menu
				{
					Id = s.Id,
					Name = s.Name,
					SystemName=s.SystemName,
					Action = s.Action,
					Controller = s.Controller,
					Icon = s.Icon,
					Description = s.Description,
					ParentMenuId = s.ParentMenuId,
					Order = s.Order,
					Created = s.Created,
					Updated = s.Updated,
					Visible = s.Visible,
					CreatedBy = s.CreatedBy,
					LastModifiedBy = s.LastModifiedBy,
					TenantId = s.TenantId
				};
				if (!dictionary.ContainsKey(resourceName))
					//first Menu
					dictionary.Add(resourceName, new List<Menu>
						{
							menuForCaching
						});
				else
					//already added
					//most probably it's the Menu with the same name but for some certain store (TenantId > 0)
					dictionary[resourceName].Add(menuForCaching);
			}

			return dictionary;
		}

        /// <summary>
        /// Set Menu value
        /// </summary>
        /// <param name="type">Type</param>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        protected virtual async Task SetMenuAsync(Type type, string key, object value, Int64 tenantId = 0, bool clearCache = true)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));
            key = key.Trim().ToLowerInvariant();
            var valueStr = TypeDescriptor.GetConverter(type).ConvertToInvariantString(value);

            var allMenus = await GetAllMenusDictionaryAsync();
            var menuForCaching = allMenus.TryGetValue(key, out var menus) ?
                menus.FirstOrDefault(x => x.TenantId == tenantId) : null;
            if (menuForCaching != null)
            {
                //update
                var Menu = await GetMenuByIdAsync(menuForCaching.Id);
                Menu.SystemName = valueStr;
                await UpdateMenuAsync(Menu, clearCache);
            }
            else
            {
                //insert
                var Menu = new Menu
                {
                    Name = key,
					SystemName = valueStr,
                    TenantId = tenantId
                };
                await InsertMenuAsync(Menu, clearCache);
            }
        }

        /// <summary>
        /// Set Menu value
        /// </summary>
        /// <param name="type">Type</param>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        protected virtual void SetMenu(Type type, string key, object value, Int64 tenantId = 0, bool clearCache = true)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));
            key = key.Trim().ToLowerInvariant();
            var valueStr = TypeDescriptor.GetConverter(type).ConvertToInvariantString(value);

            var allMenus = GetAllMenusDictionary();
            var menuForCaching = allMenus.TryGetValue(key, out var menus) ?
                menus.FirstOrDefault(x => x.TenantId == tenantId) : null;

            if (menuForCaching != null)
            {
                //update
                var Menu = GetMenuById(menuForCaching.Id);
                Menu.SystemName = valueStr;
                UpdateMenu(Menu, clearCache);
            }
            else
            {
                //insert
                var Menu = new Menu
                {
                    Name = key,
					SystemName = valueStr,
                    TenantId = tenantId
				};
                InsertMenu(Menu, clearCache);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertMenuAsync(Menu Menu, bool clearCache = true)
        {
             _menuRepository.Insert(Menu);

            //cache
            //if (clearCache)
                //await ClearCacheAsync();
        }

        /// <summary>
        /// Adds a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        public virtual void InsertMenu(Menu Menu, bool clearCache = true)
        {
            _menuRepository.Insert(Menu);

            //cache
           // if (clearCache)
                //ClearCache();
        }

        /// <summary>
        /// Updates a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateMenuAsync(Menu Menu, bool clearCache = true)
        {
            if (Menu == null)
                throw new ArgumentNullException(nameof(Menu));

             _menuRepository.Update(Menu);

            //cache
            //if (clearCache)
            //    await ClearCacheAsync();
        }

        /// <summary>
        /// Updates a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        public virtual void UpdateMenu(Menu Menu, bool clearCache = true)
        {
            if (Menu == null)
                throw new ArgumentNullException(nameof(Menu));

            _menuRepository.Update(Menu);

            //cache
            //if (clearCache)
            //    ClearCache();
        }

        /// <summary>
        /// Deletes a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteMenuAsync(Menu Menu)
        {
             _menuRepository.Delete(Menu);

            //cache
           // await ClearCacheAsync();
        }

        /// <summary>
        /// Deletes a Menu
        /// </summary>
        /// <param name="Menu">Menu</param>
        public virtual void DeleteMenu(Menu Menu)
        {
            _menuRepository.Delete(Menu);

            //cache
           // ClearCache();
        }

        /// <summary>
        /// Deletes menus
        /// </summary>
        /// <param name="menus">Menus</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteMenusAsync(IList<Menu> menus)
        {
             _menuRepository.Delete(menus);

            //cache
          //  await ClearCacheAsync();
        }

        /// <summary>
        /// Gets a Menu by identifier
        /// </summary>
        /// <param name="menuId">Menu identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Menu
        /// </returns>
        public virtual async Task<Menu> GetMenuByIdAsync(Int64 menuId)
        {
            return  _menuRepository.GetById(menuId);
        }

        /// <summary>
        /// Gets a Menu by identifier
        /// </summary>
        /// <param name="menuId">Menu identifier</param>
        /// <returns>
        /// The Menu
        /// </returns>
        public virtual Menu GetMenuById(Int64 menuId)
        {
            return _menuRepository.GetById(menuId);
        }

        /// <summary>
        /// Get Menu by key
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all stores) value should be loaded if a value specific for a certain is not found</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Menu
        /// </returns>
        public virtual async Task<Menu> GetMenuAsync(string key, Int64 tenantId = 0, bool loadSharedValueIfNotFound = false)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            var menus = await GetAllMenusDictionaryAsync();
            key = key.Trim().ToLowerInvariant();
            if (!menus.ContainsKey(key))
                return null;

            var menusByKey = menus[key];
            var Menu = menusByKey.FirstOrDefault(x => x.TenantId == tenantId);

            //load shared value?
            if (Menu == null && tenantId > 0 && loadSharedValueIfNotFound)
                Menu = menusByKey.FirstOrDefault(x => x.TenantId == 0);

            return Menu != null ? await GetMenuByIdAsync(Menu.Id) : null;
        }

        /// <summary>
        /// Get Menu by key
        /// </summary>
        /// <param name="key">Key</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all stores) value should be loaded if a value specific for a certain is not found</param>
        /// <returns>
        /// The Menu
        /// </returns>
        public virtual Menu GetMenu(string key, Int64 tenantId = 0, bool loadSharedValueIfNotFound = false)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            var menus = GetAllMenusDictionary();
            key = key.Trim().ToLowerInvariant();
            if (!menus.ContainsKey(key))
                return null;

            var menusByKey = menus[key];
            var Menu = menusByKey.FirstOrDefault(x => x.TenantId == tenantId);

            //load shared value?
            if (Menu == null && tenantId > 0 && loadSharedValueIfNotFound)
                Menu = menusByKey.FirstOrDefault(x => x.TenantId == 0);

            return Menu != null ? GetMenuById(Menu.Id) : null;
        }

        /// <summary>
        /// Get Menu value by key
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">Key</param>
        /// <param name="defaultValue">Default value</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all stores) value should be loaded if a value specific for a certain is not found</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the Menu value
        /// </returns>
        public virtual async Task<T> GetMenuByKeyAsync<T>(string key, T defaultValue = default,
			Int64 tenantId = 0, bool loadSharedValueIfNotFound = false)
        {
            if (string.IsNullOrEmpty(key))
                return defaultValue;

            var menus = await GetAllMenusDictionaryAsync();
            key = key.Trim().ToLowerInvariant();
            if (!menus.ContainsKey(key))
                return defaultValue;

            var menusByKey = menus[key];
            var Menu = menusByKey.FirstOrDefault(x => x.TenantId == tenantId);

            //load shared value?
            if (Menu == null && tenantId > 0 && loadSharedValueIfNotFound)
                Menu = menusByKey.FirstOrDefault(x => x.TenantId == 0);

            return Menu != null ? CommonHelper.CommonHelper.To<T>(Menu.SystemName) : defaultValue;
        }

        /// <summary>
        /// Get Menu value by key
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">Key</param>
        /// <param name="defaultValue">Default value</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="loadSharedValueIfNotFound">A value indicating whether a shared (for all stores) value should be loaded if a value specific for a certain is not found</param>
        /// <returns>
        /// Menu value
        /// </returns>
        public virtual T GetMenuByKey<T>(string key, T defaultValue = default,
            Int64 tenantId = 0, bool loadSharedValueIfNotFound = false)
        {
            if (string.IsNullOrEmpty(key))
                return defaultValue;

            var menus = GetAllMenusDictionary();
            key = key.Trim().ToLowerInvariant();
            if (!menus.ContainsKey(key))
                return defaultValue;

            var menusByKey = menus[key];
            var Menu = menusByKey.FirstOrDefault(x => x.TenantId == tenantId);

            //load shared value?
            if (Menu == null && tenantId > 0 && loadSharedValueIfNotFound)
                Menu = menusByKey.FirstOrDefault(x => x.TenantId == 0);

            return Menu != null ? CommonHelper.CommonHelper.To<T>(Menu.SystemName) : defaultValue;
        }

        /// <summary>
        /// Set Menu value
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task SetMenuAsync<T>(string key, T value, Int64 tenantId = 0, bool clearCache = true)
        {
            await SetMenuAsync(typeof(T), key, value, tenantId, clearCache);
        }

        /// <summary>
        /// Set Menu value
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="key">Key</param>
        /// <param name="value">Value</param>
        /// <param name="TenantId">Store identifier</param>
        /// <param name="clearCache">A value indicating whether to clear cache after Menu update</param>
        public virtual void SetMenu<T>(string key, T value, Int64 tenantId = 0, bool clearCache = true)
        {
            SetMenu(typeof(T), key, value, tenantId, clearCache);
        }

        /// <summary>
        /// Gets all menus
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the menus
        /// </returns>
        public virtual async Task<IList<Menu>> GetAllMenusAsync()
        {
            var menus =  _menuRepository.GetAll( );

            return menus.ToList();
        }

        /// <summary>
        /// Gets all menus
        /// </summary>
        /// <returns>
        /// Menus
        /// </returns>
        public virtual IList<Menu> GetAllMenus()
        {
            var menus = _menuRepository.GetAll ();

            return menus.ToList();
        }

        /// <summary>
        /// Determines whether a Menu exists
        /// </summary>
        /// <typeparam name="T">Entity type</typeparam>
        /// <typeparam name="TPropType">Property type</typeparam>
        /// <param name="menus">Entity</param>
        /// <param name="keySelector">Key selector</param>
        /// <param name="TenantId">Store identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the true -Menu exists; false - does not exist
        /// </returns>
   

        /// <summary>
        /// Determines whether a Menu exists
        /// </summary>
        /// <typeparam name="T">Entity type</typeparam>
        /// <typeparam name="TPropType">Property type</typeparam>
        /// <param name="menus">Entity</param>
        /// <param name="keySelector">Key selector</param>
        /// <param name="TenantId">Store identifier</param>
        /// <returns>
        /// The true -Menu exists; false - does not exist
        /// </returns>

        /// <summary>
        /// Load menus
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="TenantId">Store identifier for which menus should be loaded</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        //public virtual async Task<T> LoadMenuAsync<T>(Int64 tenantId = 0) where T : IMenus, new()
        //{
        //    return (T)await LoadMenuAsync(typeof(T), tenantId);
        //}

        /// <summary>
        /// Load menus
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="TenantId">Store identifier for which menus should be loaded</param>
        //public virtual T LoadMenu<T>(Int64 tenantId = 0) where T : IMenus, new()
        //{
        //    return (T)LoadMenu(typeof(T), tenantId);
        //}

        /// <summary>
        /// Load menus
        /// </summary>
        /// <param name="type">Type</param>
        /// <param name="TenantId">Store identifier for which menus should be loaded</param>
        /// <returns>A task that represents the asynchronous operation</returns>
 #endregion
    }
}
