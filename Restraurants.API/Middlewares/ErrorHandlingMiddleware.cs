
using Restraurants.Domain.Exceptions;

namespace Restraurants.API.Middlewares
{
    public class ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger) : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next.Invoke(context);
            }
            // we can add here all the exceptions that we have custom defined in the application like notfoundexception, badrequestexception etc.
            catch (NotFoundException ex)
            {
                logger.LogError(ex, ex.Message);
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync(ex.Message);
            }
            catch(ForbidException ex){
                logger.LogError(ex, ex.Message);
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("You are not authorized to perform this action");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Something went wrong");
            }
        }
    }
}
