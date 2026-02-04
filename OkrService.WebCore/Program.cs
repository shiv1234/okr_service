using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Diagnostics.CodeAnalysis;

namespace OkrService.WebCore
{
    [ExcludeFromCodeCoverage]
    public static class Program
    {
        public static void Main(string[] args)
        {
            IHost host = CreateWebHostBuilder(args).Build();
            host.Run();
        }

        public static IHostBuilder CreateWebHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args).ConfigureWebHostDefaults(webBuilder =>
            webBuilder.ConfigureAppConfiguration((context, config) =>
                {
                    IConfigurationRoot builtConfig = config.Build();
                    string kvUrl = builtConfig["KeyVaultConfig:KVUrl"];
                    string kvTenantId = builtConfig["KeyVaultConfig:TenantId"];
                    string kvClientId = builtConfig["KeyVaultConfig:ClientId"];
                    string kvClientSecretId = builtConfig["KeyVaultConfig:ClientSecretId"];

                    ClientSecretCredential credentials = new ClientSecretCredential(kvTenantId, kvClientId, kvClientSecretId);
                    SecretClient client = new SecretClient(new Uri(kvUrl), credentials);
                    config.AddAzureKeyVault(client, new AzureKeyVaultConfigurationOptions() { ReloadInterval = TimeSpan.FromMinutes(15) });
                }).UseStartup<Startup>());
    }
}
