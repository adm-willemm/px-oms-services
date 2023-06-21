using System.IO.Compression;
using System.Net;
using System.Net.Mime;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using OMS.WMS.Framework.Extensions;
using OMS.WMS.Framework.Helpers;

namespace OMS.WMS.MasterData.Api
{
    public class Startup
    {
        public Startup(IConfiguration config)
        {
            this.Configuration = config;
        }

        public IConfiguration Configuration { get; set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddControllers(options =>
            {
                options.CacheProfiles.Add(
                            Framework.Enums.Constants.DefaultCachePolicyName, new CacheProfile
                            {
                                Duration = 3600,
                                Location = ResponseCacheLocation.Client,
                                NoStore = false
                            });
            });

            var adminConfigSection = this.Configuration.BindConfigSection<Framework.Configuration.AdminConfiguration>();
            if (adminConfigSection.UseCors)
            {
                services.UseCors(adminConfigSection);
            }
            
            //services.AddSingleton<ITempDataProvider, CookieTempDataProvider>();
            services.AddResponseCaching(
                                    options =>
                                    {
                                        options.MaximumBodySize = 1024;
                                        options.UseCaseSensitivePaths = true;
                                    });
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
                options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
            });
            services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
            services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddMemoryCache(options => options.TrackStatistics = true);
        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            var securityConfigSection = this.Configuration.BindConfigSection<Framework.Configuration.SecurityConfiguration>();

            app.UseCookiePolicy();
            app.AddForwardHeaders();
            
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            if (securityConfigSection.UseHsts)
            {
                app.UseHsts();
            }

            //app.UseSecurityHeaders(securityConfigSection.CspTrustedDomains);

            //app.UseStaticFiles();
            //var options =
            //    new StaticFileOptions
            //    {
            //        FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "wwwroot", "oms-wms-web")),
            //        RequestPath = "/oms-wms-web"
            //    };

            //app.UseStaticFiles(options);
            //app.UseStaticFiles(new StaticFileOptions
            //{
            //    HttpsCompression = HttpsCompressionMode.Compress,
            //    ContentTypeProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider(),
            //    OnPrepareResponse = context =>
            //    {
            //        context.Context.Response.Headers.Append("Cache-Control", "public, max-age=60");

            //        if (context.Context.Request.Path.Value.EndsWith("menu.json"))
            //        {
            //            context.Context.Response.Headers.Append("Cache-Control", "public, max-age=60");
            //        }
            //    }
            //});

            //app.Use(async (context, next) =>
            //{
            //    context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'; script-src 'self' http://localhost:4200 http://localhost:7225 https://localhost/oms.media; style-src 'self' http://localhost:4200 https://localhost:7225 https://localhost/oms.media https://fonts.googleapis.com https://fonts.gstatic.com 'unsafe-inline'; img-src 'self' http://localhost:4200 https://localhost:7225 https://localhost/oms.media https://fonts.googleapis.com https://fonts.gstatic.com; font-src 'self' http://localhost:4200 https://localhost:7225 https://localhost/oms.media https://fonts.googleapis.com https://fonts.gstatic.com");
            //    await next();

            //});

            app.UseRouting();
            app.UseHttpsRedirection();

            if (this.Configuration.BindConfigSection<Framework.Configuration.AdminConfiguration>().UseCors)
            {
                app.UseCors();
            }
            
            app.UseAuthorization();
            app.UseResponseCaching();
            app.Use(async (context, next) =>
            {
                context.Response.GetTypedHeaders().CacheControl =
                    new Microsoft.Net.Http.Headers.CacheControlHeaderValue()
                    {
                        Public = true,
                        MaxAge = TimeSpan.FromSeconds(10)
                    };
                context.Response.Headers[Microsoft.Net.Http.Headers.HeaderNames.Vary] =
                    new string[] { "Accept-Encoding" };

                await next();
            });
            app.UseResponseCompression();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("{client}/{restype}/{filename}", async context =>
                {
                    string contentType = string.Empty, fullPath = string.Empty;

                    if (!TryGetLocalFilePath(context, out fullPath, out contentType))
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                        return;
                    }
                    
                    byte[] fileBytes;
                    using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true))
                    {
                        fileBytes = new byte[fileStream.Length];
                        await fileStream.ReadAsync(fileBytes, 0, (int)fileStream.Length);
                    }
                    
                    context.Response.ContentType = contentType;
                    context.Response.ContentLength = fileBytes.Length;

                    switch (context.Request?.RouteValues["restype"]?.ToString())
                    {
                        case "i18n":
                        case "data":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self' https://localhost:4200;");
                            break;
                        case "fonts":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self' https://localhost:4200 https://fonts.googleapis.com https://fonts.gstatic.com;font-src 'self' https://fonts.googleapis.com https://fonts.gstatic.com;");
                            break;
                        case "images":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self';img-src 'self' https://localhost:4200;");
                            break;
                        case "scripts":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self';script-src 'self' https://localhost:4200;");
                            break;
                        case "styles":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self';style-src 'self'  https://localhost:4200 'unsafe-inline';");
                            break;
                        default:
                            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                            return;
                    }
                    //context.Response.Headers.Add("Content-Security-Policy", "img-src 'self' https://localhost:4200 https://localhost/oms.media https://localhost:7225");
                    
                    await context.Response.Body.WriteAsync(fileBytes, 0, fileBytes.Length);
                });
            });

            static bool TryGetLocalFilePath(HttpContext context, out string fullPath, out string contentType)
            {
                var hasFile = false;

                var client = context.Request?.RouteValues["client"]?.ToString();
                var restype = context.Request?.RouteValues["restype"]?.ToString();
                var filename = context.Request?.RouteValues["filename"]?.ToString();

                fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", client, restype, filename);
                
                if (!new FileExtensionContentTypeProvider().TryGetContentType(fullPath, out string ctype))
                {
                    ctype = "application/octet-stream";
                }
                contentType = ctype;

                return (File.Exists(fullPath));
            }
        }
    }
}
