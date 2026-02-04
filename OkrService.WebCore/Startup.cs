using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service;
using OKRService.Service.AutoMapper;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Response;
using OKRService.WebCore;
using OKRService.WebCore.Filters;
using OKRService.WebCore.Middleware;
using Polly;
using System;
using System.Diagnostics.CodeAnalysis;

namespace OkrService.WebCore
{
    [ExcludeFromCodeCoverage]
    public class Startup
    {
        public static IWebHostEnvironment AppEnvironment { get; private set; }
        public IConfiguration Configuration { get; }
        public Startup(IWebHostEnvironment env, IConfiguration configuration)
        {
            AppEnvironment = env;
            Configuration = configuration;
            string envName = env?.EnvironmentName;
            Console.Write("********* Environment :" + envName);
        }

        public void ConfigureServices(IServiceCollection services)
        {

            services.AddHttpContextAccessor();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddControllers().AddNewtonsoftJson(opt =>
            opt.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
            );
            services.AddLogging();
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = Configuration.GetValue<string>("Redis:ConnectionString");
                options.InstanceName = Configuration.GetValue<string>("Redis:InstanceName");
            });
            DatabaseVaultResponse keyVault = new DatabaseVaultResponse();
            services.AddDbContext<OkrServiceDbContext>((serviceProvider, options) =>
            {
                IHttpContextAccessor httpContextAccessor = serviceProvider.GetService<IHttpContextAccessor>();
                if (httpContextAccessor != null)
                {
                    HttpContext httpContext = httpContextAccessor.HttpContext;
                    bool hasTenant = httpContext.Request.Headers.TryGetValue("TenantId", out Microsoft.Extensions.Primitives.StringValues tenantId);
                    if ((!hasTenant && httpContext.Request.Host.Value.Contains("localhost")))
                        tenantId = Configuration.GetValue<string>("TenantId");

                    if (!string.IsNullOrEmpty(tenantId))
                    {
                        string tenantString = Encryption.DecryptRijndael(tenantId, Constants.EncryptionPrivateKey);
                        string key = tenantString + "-Connection" + Configuration.GetValue<string>("KeyVaultConfig:PostFix");
                        keyVault.ConnectionString = Configuration.GetValue<string>(key);
                        Polly.Retry.RetryPolicy retryPolicy = Policy.Handle<Exception>().Retry(2, (ex, count, context) =>
                        {
                            (Configuration as IConfigurationRoot)?.Reload();
                            keyVault.ConnectionString = Configuration.GetValue<string>(key);
                        });
                        retryPolicy.Execute(() =>
                        {
                            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking).UseSqlServer(keyVault?.ConnectionString);
                        });
                    }
                    else
                    {
                        Console.WriteLine("Invalid tenant is received");
                    }
                }
            });


            services.AddTransient<IOperationStatus, OperationStatus>();
            services.AddTransient<IUnitOfWorkAsync, UnitOfWork>();
            services.AddTransient<IServicesAggregator, ServicesAggregator>();
            services.AddTransient<ISystemService, SystemService>();

            //services.AddAutoMapper(Assembly.Load("OKRService.Service"));
            MapperConfiguration mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);

            services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", options => options
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });

            services.AddMvc(options => options.Filters.Add(typeof(ExceptionFiltersAttribute)));

            services.AddMvc(options => options.Filters.Add(typeof(ResultFilter)));

            services.AddMvc(options => options.Filters.Add(typeof(ActionFilter)));


            services.AddSwaggerGen(c =>
            {
                c.OperationFilter<CustomHeaderSwaggerFilter>();
                c.SwaggerDoc("v2", new OpenApiInfo()
                {
                    Version = "v2",
                    Title = "Okr-" + AppEnvironment?.EnvironmentName,
                    Description = "OkrService API"
                });
                c.AddServer(new OpenApiServer()
                {
                    Url = "/okr"
                });
            });

            services.AddTransient<IMyGoalsService, MyGoalsService>();
            services.AddTransient<ICommonService, CommonService>();
            services.AddTransient<IPeopleService, PeopleService>();
            services.AddTransient<IDashboardService, DashboardService>();
            services.AddTransient<IAlignmentService, AlignmentService>();
            services.AddTransient<IReportService, ReportService>();
            services.AddTransient<INotificationService, NotificationService>();
            services.AddTransient<IProgressBarCalculationService, ProgressBarCalculationService>();
            services.AddTransient<IKeyVaultService, KeyVaultService>();
            services.AddTransient<IDapper, DapperService>();
            services.AddTransient<IStrategicObjectiveService, StrategicObjectiveService>();
            services.AddTransient<IConfidenceService, ConfidenceService>();
            services.AddTransient<IImportService, ImportService>();
            services.AddTransient<IChatGPTService, ChatGPTService>();
            services.AddTransient<IRecommendationService, RecommendationService>();
            services.AddTransient<TokenManagerMiddleware>();
            services.AddTransient<IDefaultOkrService, DefaultOkrService>();


            // Inject Application Insight Dependency
            services.AddApplicationInsightsTelemetry(Configuration.GetValue<string>("ApplicationInsights:InstrumentationKey"));

            // Add health check dependency
            services.AddHealthChecks()
                    .AddCheck<ApplicationHealthCheck>("Application Health Check");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseSwagger(options =>
            {
                options.SerializeAsV2 = true;
            });
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint(Configuration.GetSection("SwaggerEndpoint").Value, "OkrService API");
                c.DisplayRequestDuration();
            });
            app.UseRouting();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }
            app.UseCors(x => x
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            app.UseAuthentication();

            app.UseMiddleware<TokenManagerMiddleware>();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.Map("/health", health =>
            {
                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapHealthChecks("/health");
                });
            });
            app.Map("/okr", health =>
            {
                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapControllers();
                });
            });
        }
    }
}
