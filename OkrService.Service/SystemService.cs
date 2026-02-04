using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OKRService.Service.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net.Http;

namespace OKRService.Service
{
    [ExcludeFromCodeCoverage]
    public class SystemService : ISystemService
    {
        protected ServiceBusClient _client = null;
        protected ServiceBusSender _clientSender = null;

        public HttpClient SystemHttpClient()
        {
            return new HttpClient();
        }

        public Uri SystemUri(string path)
        {
            return new Uri(path);
        }

        public HttpContext HttpContext => new HttpContextAccessor().HttpContext;
        public string LoggedInUserEmail => HttpContext.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "email")?.Value;
        public string UserToken => HttpContext.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "token")?.Value;
        public string TenantId => HttpContext.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "tenantId")?.Value;
        public string OriginHost => HttpContext.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "origin")?.Value;
        public bool IsTokenActive => (!string.IsNullOrEmpty(LoggedInUserEmail) && !string.IsNullOrEmpty(UserToken));
        private IKeyVaultService keyVaultService;
        public IKeyVaultService KeyVaultService => keyVaultService ??= HttpContext.RequestServices.GetRequiredService<IKeyVaultService>();



        public string ImpersonatedBy => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "impersonateBy")?.Value;
        public string ImpersonatedById => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "impersonateById")?.Value;
        public string ImpersonatedByUserName => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "impersonateByUserName")?.Value;
        public string ImpersonatedUserId => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "impersonateUserId")?.Value;
        public string ImpersonatedUserName => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "name")?.Value;
        public bool IsSSO => Convert.ToBoolean(HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "isSSO")?.Value);
        public string EncryptIdentity => HttpContext?.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(x => x.Type == "encryptIdentity")?.Value;
    }
}
