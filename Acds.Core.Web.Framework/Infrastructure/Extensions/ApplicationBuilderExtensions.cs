using Acds.Core.Data;
using Microsoft.AspNetCore.Builder;


namespace Acds.Core.Web.Framework.Infrastructure.Extensions
{
	/// <summary>
	/// Represents extensions of IApplicationBuilder
	/// </summary>
	public static class ApplicationBuilderExtensions
	{


		/// <summary>
		/// Configure middleware checking whether requested page is keep alive page
		/// </summary>
		///// <param name="application">Builder for configuring an application's request pipeline</param>
		//public static void UseKeepAlive(this IApplicationBuilder application)
		//{
		//    application.UseMiddleware<KeepAliveMiddleware>();
		//}

		/// <summary>
		/// Adds the authentication middleware, which enables authentication capabilities.
		/// </summary>
		/// <param name="application">Builder for configuring an application's request pipeline</param>
		//public static void UseAcdsAuthentication(this IApplicationBuilder application)
		//{
		//    //check whether database is installed
		//    if (!DataSettingsManager.IsDatabaseInstalled())
		//        return;

		//    application.UseMiddleware<AuthenticationMiddleware>();
		//}




		/// <summary>
		/// Configure WebMarkupMin
		/// </summary>
		/// <param name="application">Builder for configuring an application's request pipeline</param>
		public static void UseAcdsWebMarkupMin(this IApplicationBuilder application)
		{
			//check whether database is installed
			if (!DataSettingsManager.IsDatabaseInstalled())
				return;

			// application.UseWebMarkupMin();
		}
	}
}
