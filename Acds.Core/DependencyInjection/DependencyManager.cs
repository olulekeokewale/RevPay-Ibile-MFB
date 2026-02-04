using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;


namespace Acds.Core.DependencyInjection
{
	/// <summary>
	/// Represents Dependency Manager
	/// </summary>
	public class DependencyManager : IDependencyManager
	{
		#region Properties
		private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(DependencyManager));

		public DependencyManager(IServiceProvider serviceProvider)//IHttpContextAccessor httpContextAccessor)
		{
			_serviceProvider = serviceProvider;
		}
		/// <summary>F
		/// Gets or sets service provider
		/// </summary>
		private IServiceProvider _serviceProvider { get; set; }
		// private readonly IHttpContextAccessor _httpContextAccessor;

		#endregion

		#region Utilities

		/// <summary>
		/// Get IServiceProvider
		/// </summary>
		/// <returns>IServiceProvider</returns>
		protected IServiceProvider GetServiceProvider()
		{
			var accessor = _serviceProvider.GetService<IHttpContextAccessor>();
			if (accessor == null)
				Log.Debug("accessor is null");
			//else
			//    Log.Debug(accessor.ToString());


			var context = accessor.HttpContext;
			//if (context == null) {
			//    Log.Debug("context is null");
			//    Log.Debug(context);
			//    return ServiceProvider;
			//}
			//else
			//{
			//Log.Debug(context.ToString());
			return context?.RequestServices ?? ServiceProvider;
			// }


		}



		#endregion

		#region Methods


		/// <summary>
		/// Resolve dependency
		/// </summary>
		/// <typeparam name="T">Type of resolved service</typeparam>
		/// <returns>Resolved service</returns>
		public T Resolve<T>() where T : class
		{
			// Log.Debug(T.Name);
			return (T)GetServiceProvider().GetRequiredService(typeof(T));
		}

		/// <summary>
		/// Resolve dependency
		/// </summary>
		/// <param name="type">Type of resolved service</param>
		/// <returns>Resolved service</returns>
		public object Resolve(Type type)
		{
			Log.Debug(type.Name);
			return GetServiceProvider().GetRequiredService(type);
		}

		/// <summary>
		/// Resolve dependencies
		/// </summary>
		/// <typeparam name="T">Type of resolved services</typeparam>
		/// <returns>Collection of resolved services</returns>
		public IEnumerable<T> ResolveAll<T>()
		{
			return (IEnumerable<T>)GetServiceProvider().GetServices(typeof(T));
		}

		/// <summary>
		/// Resolve unregistered service
		/// </summary>
		/// <param name="type">Type of service</param>
		/// <returns>Resolved service</returns>
		public virtual object ResolveUnregistered(Type type)
		{
			Exception innerException = null;
			foreach (var constructor in type.GetConstructors())
			{
				try
				{
					//try to resolve constructor parameters
					var parameters = constructor.GetParameters().Select(parameter =>
					{
						var service = Resolve(parameter.ParameterType);
						if (service == null)
							throw new AcdsException("Unknown dependency");
						return service;
					});

					//all is ok, so create instance
					return Activator.CreateInstance(type, parameters.ToArray());
				}
				catch (Exception ex)
				{
					innerException = ex;
				}
			}

			throw new AcdsException("No constructor was found that had all the dependencies satisfied.", innerException);
		}

		#endregion

		#region Properties

		/// <summary>
		/// Service provider
		/// </summary>
		public virtual IServiceProvider ServiceProvider => _serviceProvider;

		#endregion
	}
}
