using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Framework.Middleware;

public class CSPHeader
{
    private readonly RequestDelegate _next;

    public CSPHeader(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'; script-src 'self' https://your-domain.com; style-src 'self' https://your-domain.com; img-src 'self' https://your-domain.com; font-src 'self' https://your-domain.com");

        await _next(context);
    }
}
