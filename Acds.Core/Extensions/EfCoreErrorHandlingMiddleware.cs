using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data.SqlTypes;

namespace Acds.Core.Extensions
{
	public class EfCoreErrorHandlingMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<EfCoreErrorHandlingMiddleware> _logger;
		private readonly IHttpContextAccessor _contextAccessor;

		public EfCoreErrorHandlingMiddleware(RequestDelegate next, IHttpContextAccessor contextAccessor, ILogger<EfCoreErrorHandlingMiddleware> logger)
		{
			_next = next;
			_logger = logger;
			_contextAccessor = contextAccessor;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (DbUpdateException dbEx)
			{
				// await LogErrorAsync(dbContext, dbEx);
				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				await context.Response.WriteAsync("A database update error occurred.");
			}
			catch (SqlNullValueException concurrencyEx)
			{


				// await LogErrorAsync(dbContext, concurrencyEx);
				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				await context.Response.WriteAsync("A NULL Exception occurred.");
			}
			catch (Exception ex)
			{
				//HttpContext.Features.Get<IRoutingFeature>()?.RouteData;
				var controller = context.GetRouteValue("controller")?.ToString();
				var action = context.GetRouteValue("action")?.ToString();

				context.Response.StatusCode = StatusCodes.Status500InternalServerError;
				await context.Response.WriteAsync("An internal server error occurred.");
			}
		}

		//private async Task LogErrorAsync(ApplicationDbContext dbContext, Exception ex)
		//{
		//    var errorLog = new ErrorLog
		//    {
		//        TimeOccurred = DateTime.UtcNow,
		//        Message = ex.Message,
		//        StackTrace = ex.StackTrace,
		//        Source = ex.Source
		//    };

		//    dbContext.ErrorLogs.Add(errorLog);
		//    await dbContext.SaveChangesAsync();
		//}
	}
}
