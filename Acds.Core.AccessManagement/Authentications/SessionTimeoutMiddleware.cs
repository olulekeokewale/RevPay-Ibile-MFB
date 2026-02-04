using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace Acds.Core.AccessManagement.Authentications
{
	public class SessionTimeoutMiddleware
	{
		private readonly RequestDelegate _next;

		public SessionTimeoutMiddleware ( RequestDelegate next )
		{
			_next = next;
		}

		public async Task InvokeAsync ( HttpContext context )
		{
			if (context.User.Identity.IsAuthenticated)
			{
				var expiresUtc = context.Session.GetString("SessionExpiresAt");

				if (string.IsNullOrEmpty(expiresUtc) || DateTime.UtcNow > DateTime.Parse(expiresUtc))
				{
					await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
					context.Response.Redirect("/signin"); // Redirect to login page
					return;
				}

				// Extend session expiration if active
				//  context.Session.SetString("SessionExpiresAt", DateTime.UtcNow.AddMinutes(30).ToString());
			}

			await _next(context);
		}
	}

}
