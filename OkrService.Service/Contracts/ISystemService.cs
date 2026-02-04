using Microsoft.AspNetCore.Http;
using System;
using System.Net.Http;

namespace OKRService.Service.Contracts
{
    public interface ISystemService
    {
        HttpClient SystemHttpClient();
        Uri SystemUri(string path);
        HttpContext HttpContext { get; }
        string LoggedInUserEmail { get; }
        string UserToken { get; }
        string TenantId { get; }
        bool IsTokenActive { get; }
        string OriginHost { get; }
        IKeyVaultService KeyVaultService { get; }


        string ImpersonatedByUserName { get; }
        string ImpersonatedBy { get; }
        string ImpersonatedById { get; }
        string ImpersonatedUserId { get; }
        string ImpersonatedUserName { get; }
        bool IsSSO { get; }
        string EncryptIdentity { get; }

    }
}
