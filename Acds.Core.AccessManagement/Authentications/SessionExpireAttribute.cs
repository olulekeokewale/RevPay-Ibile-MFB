namespace Acds.Core.AccessManagement.Authentications;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

public class SessionExpireAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting ( ActionExecutingContext context )
    {
        var user = context.HttpContext.User;

        // Check if user is authenticated
        if (user?.Identity?.IsAuthenticated != true)
        {
            // Redirect to login page if not authenticated
            context.Result = new RedirectToActionResult("Index", "Home", null);
            return; // Skip further execution
        }

        // Optional: Check token/claim expiration (e.g., JWT "exp" claim)
        var expClaim = user.FindFirst("exp")?.Value;
        if (!string.IsNullOrEmpty(expClaim) && long.TryParse(expClaim, out var expUnixTime))
        {
            var expiryTime = DateTimeOffset.FromUnixTimeSeconds(expUnixTime);
            if (expiryTime < DateTimeOffset.UtcNow)
            {
                // Session expired → Sign out & redirect
                context.HttpContext.SignOutAsync().Wait(); // Force synchronous sign-out
                context.Result = new RedirectToActionResult("Index", "Home", null);
                return;
            }
        }

        base.OnActionExecuting(context);
    }
}
