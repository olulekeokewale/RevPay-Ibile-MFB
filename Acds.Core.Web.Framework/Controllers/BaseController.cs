using Acds.Core.AccessManagement.Authentications;
using Acds.Core.AuditManagement.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace Acds.Core.Web.Framework.Controllers
{

	/// Base controller
	/// </summary>
	//[HttpsRequirement]
	//[PublishModelEvents]
	//[SignOutFromExternalAuthentication]
	//[ValidatePassword]
	//[SaveIpAddress]
	//[SaveLastActivity]
	//[SaveLastVisitedPage]
	//[ForceMultiFactorAuthentication]
	//[ServiceFilter(typeof(AuditLogActionFilter))]
	[AuditLogAction]
	//[ExpiredClaimsCheck]
	[SessionExpire]
	public abstract partial class BaseController : Controller
	{
		public readonly IWebHelper _webHelper;

		public BaseController ( IWebHelper webHelper )
		{
			_webHelper = webHelper;
		}
		#region Rendering




		#endregion
		public override void OnActionExecuting ( ActionExecutingContext context )
		{
			if (context.HttpContext.Request.Method == "POST")
			{
				// Ensure this logic is not causing redundant execution
			}
			base.OnActionExecuting(context);
		}
		#region Notifications

		/// <summary>
		/// Error's JSON data
		/// </summary>
		/// <param name="error">Error text</param>
		/// <returns>Error's JSON data</returns>
		protected JsonResult ErrorJson ( string error )
		{
			return Json(new
			{
				error
			});
		}

		/// <summary>
		/// Error's JSON data
		/// </summary>
		/// <param name="errors">Error messages</param>
		/// <returns>Error's JSON data</returns>
		protected JsonResult ErrorJson ( object errors )
		{
			return Json(new
			{
				error = errors
			});
		}
		/// <summary>
		/// Display "Edit" (manage) link (in public store)
		/// </summary>
		/// <param name="editPageUrl">Edit page URL</param>
		protected virtual void DisplayEditLink ( string editPageUrl )
		{

		}

		#endregion

		#region Localization


		#endregion

		#region Security

		/// <summary>
		/// Access denied view
		/// </summary>
		/// <returns>Access denied view</returns>
		protected virtual IActionResult AccessDeniedView ()
		{


			//return Challenge();
			return RedirectToAction("AccessDenied", "Security", new { pageUrl = _webHelper.GetRawUrl(Request) });
		}

		/// <summary>
		/// Access denied JSON data for DataTables
		/// </summary>
		/// <returns>
		/// A task that represents the asynchronous operation
		/// The task result contains the access denied JSON data
		/// </returns>
		//protected virtual async Task<JsonResult> AccessDeniedDataTablesJson()
		//{
		//    var localizationService = EngineContext.Current.Resolve<ILocalizationService>();

		//    return ErrorJson(await localizationService.GetResourceAsync("Admin.AccessDenied.Description"));
		//}

		#endregion

	}

}
