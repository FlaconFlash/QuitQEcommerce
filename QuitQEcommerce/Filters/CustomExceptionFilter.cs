using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QuitQEcommerce.Models.DTOs.Common;
using log4net;

namespace QuitQEcommerce.Filters
{
    public class CustomExceptionFilter : ExceptionFilterAttribute
    {
        private readonly ILog _logger;

        public CustomExceptionFilter()
        {
            _logger = LogManager.GetLogger(typeof(CustomExceptionFilter));
        }

        public override void OnException(ExceptionContext context)
        {
            _logger.Error($"An unhandled exception occurred: {context.Exception.Message}", context.Exception);

            var errorResponse = new ErrorObjectDTO
            {
                ErrorMessage = context.Exception.Message,
                ErrorNumber = 500
            };

            context.Result = new BadRequestObjectResult(errorResponse);
        }
    }
} 