using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.DependencyInjection;
using OMS.WMS.Framework.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Framework.Helpers;

public static class StartupHelper
{
    public static void AddForwardHeaders(this IApplicationBuilder app)
    {
        var forwardingOptions = new ForwardedHeadersOptions()
        {
            ForwardedHeaders = ForwardedHeaders.All
        };

        forwardingOptions.KnownNetworks.Clear();
        forwardingOptions.KnownProxies.Clear();

        app.UseForwardedHeaders(forwardingOptions);
    }
    public static void UseSecurityHeaders(this IApplicationBuilder app, List<string> cspTrustedDomains)
    {
        app.UseXXssProtection(options => options.EnabledWithBlockMode());
        app.UseXContentTypeOptions();
        app.UseXfo(options => options.SameOrigin());
        app.UseReferrerPolicy(options => options.NoReferrer());

        // CSP Configuration to be able to use external resources
        if (cspTrustedDomains != null && cspTrustedDomains.Any())
        {
            app.UseCsp(csp =>
            {
                var imagesCustomSources = new List<string>();
                imagesCustomSources.AddRange(cspTrustedDomains);
                imagesCustomSources.Add("data:");

                csp.ImageSources(options =>
                {
                    options.SelfSrc = true;
                    options.CustomSources = imagesCustomSources;
                    options.Enabled = true;
                });
                csp.FontSources(options =>
                {
                    options.SelfSrc = true;
                    options.CustomSources = cspTrustedDomains;
                    options.Enabled = true;
                });
                csp.ScriptSources(options =>
                {
                    options.SelfSrc = true;
                    options.CustomSources = cspTrustedDomains;
                    options.Enabled = true;
                    options.UnsafeInlineSrc = true;
                    options.UnsafeEvalSrc = true;
                });
                csp.StyleSources(options =>
                {
                    options.SelfSrc = true;
                    options.CustomSources = cspTrustedDomains;
                    options.Enabled = true;
                    options.UnsafeInlineSrc = true;
                });
                csp.DefaultSources(options =>
                {
                    options.SelfSrc = true;
                    options.CustomSources = cspTrustedDomains;
                    options.Enabled = true;
                });
                csp.ConnectSources(options =>
                {
                    options.Enabled = true;
                    options.SelfSrc = true;
                    options.CustomSources = cspTrustedDomains;
                });
            });
        }
    }
    public static IServiceCollection UseCors(this IServiceCollection services, AdminConfiguration adminApiConfiguration)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(
                builder =>
                {
                    if (adminApiConfiguration.CorsAllowAnyOrigin)
                    {
                        builder.AllowAnyOrigin();
                    }
                    else
                    {
                        builder.WithOrigins(adminApiConfiguration.CorsAllowOrigins);
                    }

                    builder.AllowAnyHeader();
                    builder.AllowAnyMethod();
                });
        });

        return services;
    }
}
