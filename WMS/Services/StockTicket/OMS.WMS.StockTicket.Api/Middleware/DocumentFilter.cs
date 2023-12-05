using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

namespace OMS.WMS.StockTicket.Api.Middleware
{
    public class DocumentFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            FilterObjectToTwoLevelsDeep(schema);
        }

        private void FilterObjectToTwoLevelsDeep(OpenApiSchema schema)
        {
            if (schema.Type == "object")
            {
                schema.Properties = schema.Properties
                    .Where(p => p.Value.Type == "string" || p.Value.Type == "integer")
                    .ToDictionary(p => p.Key, p => p.Value);

                if (schema.Properties.Count > 0)
                {
                    foreach (var property in schema.Properties.Values)
                    {
                        property.ReadOnly = true;
                        // Recursively filter the sub-properties to one more level
                        FilterObjectToTwoLevelsDeep(property);
                    }
                }
                else
                {
                    schema.Type = "string";
                }
            }
        }
    }
}
