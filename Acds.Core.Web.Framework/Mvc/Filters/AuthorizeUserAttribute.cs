using Acds.Core.AccessManagement.Services;
using Acds.Core.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
namespace Acds.Core.Web.Framework.Mvc.Filters
{
	/// <summary>
	/// Represents a filter attribute that confirms access to the admin panel
	/// </summary>
	public sealed class AuthorizeUserAttribute : TypeFilterAttribute
	{
		#region Ctor

		/// <summary>
		/// Create instance of the filter attribute
		/// </summary>
		/// <param name="ignore">Whether to ignore the execution of filter actions</param>
		public AuthorizeUserAttribute(bool ignore = false) : base(typeof(AuthorizeUserFilter))
		{
			IgnoreFilter = ignore;
			Arguments = new object[] { ignore };
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets a value indicating whether to ignore the execution of filter actions
		/// </summary>
		public bool IgnoreFilter { get; }

		#endregion

		#region Nested filter

		/// <summary>
		/// Represents a filter that confirms access to the 
		/// </summary>
		private class AuthorizeUserFilter : IAsyncAuthorizationFilter
		{
			#region Fields

			protected readonly bool _ignoreFilter;
			protected readonly IPermissionService _permissionService;
			protected readonly IPageService _pageService;

			#endregion

			#region Ctor

			public AuthorizeUserFilter(bool ignoreFilter, IPermissionService permissionService, IPageService pageService)
			{
				_ignoreFilter = ignoreFilter;
				_permissionService = permissionService;
				_pageService = pageService;
			}

			#endregion

			#region Utilities

			/// <summary>
			/// Called early in the filter pipeline to confirm request is authorized
			/// </summary>
			/// <param name="context">Authorization filter context</param>
			/// <returns>A task that represents the asynchronous operation</returns>
			private async Task AuthorizeAdminAsync(AuthorizationFilterContext context)
			{
				if (context == null)
					throw new ArgumentNullException(nameof(context));

				if (!DataSettingsManager.IsDatabaseInstalled())
					return;

				//check whether this filter has been overridden for the action
				var actionFilter = context.ActionDescriptor.FilterDescriptors
					.Where(filterDescriptor => filterDescriptor.Scope == FilterScope.Action)
					.Select(filterDescriptor => filterDescriptor.Filter)
					.OfType<AuthorizeUserAttribute>()
					.FirstOrDefault();

				//ignore filter (the action is available even if a customer hasn't access to the admin area)
				if (actionFilter?.IgnoreFilter ?? _ignoreFilter)
					return;
				// Retrieve the action descriptor
				var actionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;



				//there is AdminAuthorizeFilter, so check access
				if (context.Filters.Any(filter => filter is AuthorizeUserFilter))
				{
					//authorize permission of access
					// Get the action name
					var actionName = actionDescriptor.ActionName;
					// Get the controller name
					var controllerName = actionDescriptor.ControllerName;
					//get logged on role
					string roleClaim = ((ClaimsIdentity)context.HttpContext.User.Identity).FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role").Value;

					if (!await _permissionService.AuthorizeAsync(actionName, controllerName, roleClaim))
						context.Result = new ChallengeResult();
				}
			}

			#endregion

			#region Methods

			/// <summary>
			/// Called early in the filter pipeline to confirm request is authorized
			/// </summary>
			/// <param name="context">Authorization filter context</param>
			/// <returns>A task that represents the asynchronous operation</returns>
			public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
			{
				await AuthorizeAdminAsync(context);
			}

			#endregion
		}

		#endregion
	}
}