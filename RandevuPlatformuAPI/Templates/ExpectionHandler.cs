using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;

namespace RandevuPlatformuAPI.Templates
{
    public class ExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;
        public ExceptionHandler(ILogger<ExceptionHandler> logger) => _logger = logger;
    
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken ct)
        {
            var (status, message) = ex switch
            {
                KeyNotFoundException         => (404, ex.Message),
                InvalidOperationException    => (409, ex.Message),
                _                            => (500, "Beklenmeyen bir hata oluştu.")
            };
    
            if (status == 500) _logger.LogError(ex, "Yakalanmamış hata");
    
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { message }, ct);
            return true;  
        }
    }
}