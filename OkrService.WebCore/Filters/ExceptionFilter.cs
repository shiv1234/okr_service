using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OKRService.Common;
using OKRService.ViewModel.Request;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace OKRService.WebCore.Filters
{
    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ExceptionFiltersAttribute : ExceptionFilterAttribute
    {
        private readonly ILogger<ExceptionFiltersAttribute> _logger;
        public IConfiguration Configuration { get; }
        public ExceptionFiltersAttribute(ILoggerFactory loggerFactory, IConfiguration configuration)
        {
            _logger = loggerFactory.CreateLogger<ExceptionFiltersAttribute>();
            Configuration = configuration;
        }
        public override void OnException(ExceptionContext context)
        {
            string controller = string.Empty;
            string action = string.Empty;
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
            string envName = Configuration.GetValue<string>("ApplicationInsights:EnviromentName");
            context.HttpContext.Response.ContentType = "application/json";
            context.HttpContext.Response.StatusCode = (int)statusCode;
            string tenantId = Configuration.GetValue<string>("TenantId");
            bool hasOrigin = context.HttpContext.Request.Headers.TryGetValue("OriginHost", out Microsoft.Extensions.Primitives.StringValues origin);
            if (!hasOrigin && context.HttpContext.Request.Host.Value.Contains("localhost"))
                origin = new Uri(Configuration.GetValue<string>("FrontEndUrl")).Host;
            if (hasOrigin)
                origin = new Uri(origin).Host;
            bool hasIdentity = context.HttpContext.Request.Headers.TryGetValue("UserIdentity", out Microsoft.Extensions.Primitives.StringValues userIdentity);
            UserIdentity Identity = new UserIdentity();
            if (hasIdentity)
            {
                string decryptVal = Encryption.DecryptStringAes(userIdentity, Constants.EncryptionSecretKey, Constants.EncryptionSecretIvKey);
                Identity = JsonConvert.DeserializeObject<UserIdentity>(decryptVal);
            }
            if (context.RouteData != null)
            {
                action = context.RouteData.Values["action"].ToString();
                controller = context.RouteData.Values["controller"].ToString();
            }
            context.Result = new JsonResult(new
            {
                error = new[] { context.Exception.Message },
                stackTrace = context.Exception.StackTrace
            });
            context.ExceptionHandled = true;
            _logger.LogError("Service Name : OKR, Env Name: " + envName + ", Login EmployeeId: " + Identity?.EmployeeId + "TenantId: " + tenantId + ": " + "FrontendURL: " + origin + ": " + controller + "/" + action + ": " + context.Exception.ToString() + "StackTrace: " + context.Exception.StackTrace);
        }
    }
}
