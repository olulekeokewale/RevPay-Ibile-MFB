using Microsoft.AspNetCore.Http;

namespace Acds.Core.Extensions
{
	public class OriginalUrlMiddleware
	{
		private readonly RequestDelegate _next;

		public OriginalUrlMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			context.Items["OriginalUrl"] = context.Request.Path + context.Request.QueryString;
			await _next(context);
		}
	}
}
