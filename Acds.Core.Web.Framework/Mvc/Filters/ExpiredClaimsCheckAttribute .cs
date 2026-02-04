

namespace Acds.Core.AccessManagement.Authentications
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Authentication;
    using System;
    using System.Threading.Tasks;

    public class ExpiredClaimsCheckAttribute : TypeFilterAttribute
    {
        public ExpiredClaimsCheckAttribute () : base(typeof(ExpiredClaimsCheckFilter)) { }

        private class ExpiredClaimsCheckFilter : IAsyncActionFilter
        {
            public async Task OnActionExecutionAsync ( ActionExecutingContext context, ActionExecutionDelegate next )
            {
                var user = context.HttpContext.User;

                // Check if user is authenticated
                if (user?.Identity?.IsAuthenticated == true)
                {
                    var expClaim = user.FindFirst("exp")?.Value;

                    // Validate expiration claim
                    if (!string.IsNullOrEmpty(expClaim) && long.TryParse(expClaim, out var expUnixTime))
                    {
                        var expiryTime = DateTimeOffset.FromUnixTimeSeconds(expUnixTime);

                        if (expiryTime < DateTimeOffset.UtcNow)
                        {
                            // Session expired → Sign out & redirect
                            await context.HttpContext.SignOutAsync();
                            context.Result = new RedirectToActionResult("Login", "Account", null);
                            return; // Stop further execution
                        }
                    }
                }

                // Continue processing if valid
                await next();
            }
        }
    }
    //   public class ExpiredClaimsCheckAttribute : Attribute, IAsyncActionFilter
    //{
    //	public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    //	{
    //		var user = context.HttpContext.User;
    //		if(user != null && user.Identity != null && user.Identity.IsAuthenticated)
    //		{
    //			await next();	
    //		}
    //		if (user.Identity.IsAuthenticated)
    //		{
    //			var expClaim = user.FindFirst("exp")?.Value;
    //			if (!string.IsNullOrEmpty(expClaim) &&
    //				DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim)) < DateTimeOffset.UtcNow)
    //			{
    //				// User session expired, sign them out
    //				await context.HttpContext.SignOutAsync();

    //				// Redirect to login page
    //				context.Result = new RedirectToActionResult("Login", "Account", null);
    //				return;
    //			}
    //		}

    //		await next(); // Continue if claims are still valid
    //	}
    //}

}
