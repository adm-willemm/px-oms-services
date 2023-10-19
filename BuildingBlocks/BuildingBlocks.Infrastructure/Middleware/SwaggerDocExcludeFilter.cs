using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace BuildingBlocks.Infrastructure.Middleware;

/// <summary>
/// modify built-in swagger handling of schema mappings being pushed to the swagger document
/// (NB!!!
///     this code-block is strictly to control swagger de-serialization of the model for documentation purposes as outputted into the swagger document when api is run
///     has nothing todo with serializing depth of the model entity references being returned to caller by the api to external callers
///     serialization to callers is controlled by JsonConverter global settings & the Mapster max-depth limiter!!!)
/// </summary>
public class SwaggerDocExcludeFilter : IDocumentFilter
{
    public SwaggerDocExcludeFilter()
    {
    }

    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        LimitSchemaDepth(swaggerDoc.Components.Schemas, 0);
    }

    private void LimitSchemaDepth(IDictionary<string, OpenApiSchema> schemas, int depth)
    {
        if (depth <= 0)
        {
            //  once depth-limit is reached: remove all properties referencing other schemas
            schemas.Values.ToList().ForEach(schema => schema.Properties.Clear());
        }
        else
        {
            //  reduce depth & recursively process referenced schemas
            foreach (var schema in schemas.Values.ToList())
            {
                //  check this schema has properties referencing other schemas
                var referencedSchemas = GetReferencedSchemas(schema);
                //  recursively limit depth of referenced schemas
                LimitSchemaDepth(referencedSchemas, depth - 1);
            }
        }
    }
    private IDictionary<string, OpenApiSchema> GetReferencedSchemas(OpenApiSchema schema)
    {
        //  collect references schema from properties with a reference
        var referencedSchemas = new Dictionary<string, OpenApiSchema>();
        foreach (var property in schema.Properties)
        {
            if (property.Value.Reference != null)
            {
                var refSchemaName = property.Value.Reference.Id;
                //  create a new schema with the reerence properly set
                var refSchema = new OpenApiSchema { Reference = property.Value.Reference };

                if (!referencedSchemas.ContainsKey(refSchemaName))
                {
                    referencedSchemas[refSchemaName] = refSchema;
                }
            }
        }

        return referencedSchemas;
    }
}
