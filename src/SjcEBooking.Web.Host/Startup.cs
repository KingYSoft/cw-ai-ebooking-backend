using Abp.Dependency;
using Abp.Extensions;
using Abp.Reflection.Extensions;
using Castle.Facilities.Logging;
using Castle.MicroKernel.ModelBuilder.Inspectors;
using Castle.MicroKernel.SubSystems.Conversion;
using Facade.AspNetCore;
using Facade.AspNetCore.Configuration;
using Facade.Core.Configuration;
using Facade.NLogger;
using SjcEBooking.Application;
using SjcEBooking.DomainService;
using SjcEBooking.DomainService.Share;
using SjcEBooking.SqlServer;
using SjcEBooking.Web.Core.AspNetCore;
using SjcEBooking.Web.Core.Swagger;
using SjcEBooking.Web.Host.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Net.Http;
using SjcEBooking.Application.Baiwang;
using SjcEBooking.Application.ThirdPartyClient;

namespace SjcEBooking.Web.Host
{
    public class Startup
    {
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IWebHostEnvironment _env;

        public Startup(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.BuildConfiguration(new FacadeConfigurationBuilderOptions()
            {
                UserSecretsAssembly = typeof(SjcEBookingWebHostModule).GetAssembly()
            });
        }

        public IServiceProvider ConfigureServices(IServiceCollection services)
        {
            services.ConfigureSjcEBookingService(_appConfiguration);

            services.AddHttpClient<BaiwangOpenApiClient>()
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    return new HttpClientHandler()
                    {
                        UseDefaultCredentials = false,
                        UseCookies = false,
                        UseProxy = false,
                        ClientCertificateOptions = ClientCertificateOption.Manual,
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; },
                        SslProtocols = System.Security.Authentication.SslProtocols.Tls12
                                             | System.Security.Authentication.SslProtocols.Tls13
                    };
                });

            services.AddHttpClient<ThirdPartyOCRApiClient>()
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    return new HttpClientHandler()
                    {
                        UseDefaultCredentials = false,
                        UseCookies = false,
                        UseProxy = false,
                        ClientCertificateOptions = ClientCertificateOption.Manual,
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => { return true; },
                        SslProtocols = System.Security.Authentication.SslProtocols.Tls12
                                             | System.Security.Authentication.SslProtocols.Tls13
                    };
                });

            services.AddHttpClient<SjcEBooking.Application.Booking.FreightBookingImportClient>()
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    UseProxy = false
                });

            if (_env.IsDevelopment() || _env.EnvironmentName.Equals("Test", StringComparison.OrdinalIgnoreCase))
            {
                // Swagger - Enable this line and the related lines in Configure method to enable swagger UI
                services.AddSwaggerGen(options =>
                {
                    options.ConfigureSjcEBooking();

                    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SjcEBooking API", Version = "v1" });
                    options.DocInclusionPredicate((docName, description) =>
                    {
                        description.TryGetMethodInfo(out MethodInfo mi);

                        var attr = mi.DeclaringType.GetCustomAttribute<ApiExplorerSettingsAttribute>();
                        if (attr != null)
                        {
                            if (docName == "v1")
                            {
                                return true;
                            }
                            else
                            {
                                return attr.GroupName == docName;
                            }
                        }
                        else
                        {
                            return docName == "v1";
                        }
                    });

                    var types = new Type[]
                    {
                        typeof(SjcEBookingWebHostModule),
                        typeof(SjcEBookingApplicationModule),
                        typeof(SjcEBookingDomainServiceModule),
                        typeof(SjcEBookingDomainServiceShareModule),
                        typeof(SjcEBookingSqlServerModule),
                    };
                    foreach (var t in types)
                    {
                        var xmlFile = $"{t.GetAssembly().GetName().Name}.xml";
                        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                        options.IncludeXmlComments(xmlPath, true);
                    }
                });
            }
            // Configure Abp and Dependency Injection
            return services.AddFacade<SjcEBookingWebHostModule>(
                // Configure Log4Net logging
                options =>
                {
                    options.IocManager.IocContainer.AddFacility<LoggingFacility>(f =>
                    {
                        f.UseFacadeNLog($"{_env.ContentRootPath}\\NLog.config");
                    });
                    var propInjector = options.IocManager.IocContainer.Kernel.ComponentModelBuilder
                    .Contributors
                    .OfType<PropertiesDependenciesModelInspector>()
                    .Single();

                    options.IocManager.IocContainer.Kernel.ComponentModelBuilder.RemoveContributor(propInjector);
                    options.IocManager.IocContainer.Kernel.ComponentModelBuilder.AddContributor(new AbpPropertiesDependenciesModelInspector(new DefaultConversionManager()));
                });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            app.ConfigureSjcEBookingApp(_appConfiguration);

            app.UseEndpoints(c =>
            {
                c.MapHub<SjcEBookingHub>("/signalr");
                c.MapControllers();
            });
            if (_env.IsDevelopment() || _env.EnvironmentName.Equals("Test", StringComparison.OrdinalIgnoreCase))
            {
                // Enable middleware to serve generated Swagger as a JSON endpoint
                app.UseSwagger(v =>
                {
                    v.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi2_0;
                    // v.SerializeAsV2 = true;
                });
                // Enable middleware to serve swagger-ui assets (HTML, JS, CSS etc.)
                app.UseSwaggerUI(options =>
                {
                    options.ConfigureUISjcEBooking();
                    options.IndexStream = () =>
                    {
                        return Assembly.GetExecutingAssembly().GetManifestResourceStream("SjcEBooking.Web.Host.wwwroot.swagger.ui.index.html");
                    };
                    options.SwaggerEndpoint(_appConfiguration["App:ServerRootAddress"].EnsureEndsWith('/') + "swagger/v1/swagger.json", "SjcEBooking API V1");

                }); // URL: /swagger
            }
        }
    }
}
