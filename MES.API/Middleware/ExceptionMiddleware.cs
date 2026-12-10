using MES.API.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace MES.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API 發生未預期的錯誤");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();

                int statusCode = 500;
                string message = "系統發生未預期的錯誤。";

                if (ex is BusinessException businessEx)
                {
                    statusCode = businessEx.StatusCode;
                    message = businessEx.Message;
                }
                else if (ex is DbUpdateConcurrencyException)
                {
                    statusCode = 409;
                    message = "資料已被其他使用者修改，請重新查詢。";
                }

                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    status = statusCode,
                    message = message
                });
            }
        }
    }
}