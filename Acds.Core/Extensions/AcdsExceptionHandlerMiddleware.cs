using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Acds.Core.Extensions
{
	public class AcdsExceptionHandlerMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<AcdsExceptionHandlerMiddleware> _logger;

		public AcdsExceptionHandlerMiddleware(RequestDelegate next, ILogger<AcdsExceptionHandlerMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task InvokeAsync(HttpContext httpContext)
		{
			try
			{
				await _next(httpContext);
			}
			catch (Exception ex)
			{
				_logger.LogError($"Something went wrong: {ex}");
				await HandleExceptionAsync(httpContext, ex);
			}
		}

		private static Task HandleExceptionAsync(HttpContext context, Exception exception)
		{
           
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
			context.Response.Redirect("/Home/Error");
			return Task.CompletedTask;

		}
	}
}
