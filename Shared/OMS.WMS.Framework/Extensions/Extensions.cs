using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.ResponseCompression;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;
using OMS.WMS.Framework.Configuration;

namespace OMS.WMS.Framework.Extensions;

public static class Extensions
{
    public static T BindConfigSection<T>(this IConfiguration configuration) where T : new()
    {
        T configSection = new T();
        configuration.GetSection(typeof(T).Name).Bind(configSection);

        return configSection;
    }
}
