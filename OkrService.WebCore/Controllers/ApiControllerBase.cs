using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OKRService.EF;
using System.Linq;
using System.Net;

namespace OKRService.WebCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiControllerBase : ControllerBase
    {
        protected ILogger<ApiControllerBase> Logger { get; set; }
        public ApiControllerBase(ILoggerFactory loggerFactory)
        {
            Logger = loggerFactory.CreateLogger<ApiControllerBase>();

        }
        protected string LoggedInUserEmail => HttpContext.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "email")?.Value;

        protected string UserToken => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "token")?.Value;

        protected bool IsActiveToken => (!string.IsNullOrEmpty(LoggedInUserEmail) && !string.IsNullOrEmpty(UserToken));
        protected string TenantId => HttpContext.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "tenantId")?.Value;
        protected string ImpersonateBy => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "IsImpersonateUser")?.Value;
        protected string IsImpersonateUser => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "ImpersonateBy")?.Value;
        protected string ImpersonateById => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "ImpersonateById")?.Value;
        protected CommonLogModel CommonLogModel => new CommonLogModel
        {
            TenantId = HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "tenantId")?.Value,
            Origin = HttpContext?.Request.HttpContext?.Request?.Host.Value,
            Service = HttpContext?.Request.HttpContext?.Request?.PathBase,
            Action = HttpContext?.Request.HttpContext?.Request?.Path,
            EmailId = LoggedInUserEmail,
        };

        public PayloadCustom<T> GetPayloadStatus<T>(PayloadCustom<T> payload)
        {
            foreach (System.Collections.Generic.KeyValuePair<string, Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateEntry> state in ModelState)
            {
                foreach (Microsoft.AspNetCore.Mvc.ModelBinding.ModelError error in state.Value.Errors)
                {
                    if (!payload.MessageList.ContainsKey(state.Key))
                    {
                        payload.MessageList.Add(state.Key, error.ErrorMessage);
                    }
                }
            }

            payload.IsSuccess = false;
            payload.Status = (int)HttpStatusCode.BadRequest;
            return payload;
        }
    }
}
