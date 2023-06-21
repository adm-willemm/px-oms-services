
# OMS.WMS.MasterData.Api
Design-time project used to generate code-first database change support by using EntityFrameworkCore library.

## Scaffolding Existing Database
In case you need to re-scaffold from a source database.

```
dotnet ef dbcontext scaffold 
    "Name=ConnectionStrings:oms-wms-db" Microsoft.EntityFrameworkCore.SqlServer 
    -p "OMS.WMS.MasterData.Api.csproj" 
    -c OMSWMSDbContext --context-dir "..\..\Shared\OMS.WMS.Data\" --context-namespace OMS.WMS.Data 
    -o "..\..\Shared\OMS.WMS.Models\Entities" 
    -n OMS.WMS.Models.Entities 
    --force --data-annotations --no-build --use-database-names --data-annotations --no-onconfiguring -v
```

```
Options:
  -d|--data-annotations                  Use attributes to configure the model (where possible). If omitted, only the fluent API is used.
  -c|--context <NAME>                    The name of the DbContext. Defaults to the database name.
  --context-dir <PATH>                   The directory to put the DbContext file in. Paths are relative to the project directory.
  -f|--force                             Overwrite existing files.
  -o|--output-dir <PATH>                 The directory to put files in. Paths are relative to the project directory.
  --schema <SCHEMA_NAME>...              The schemas of tables to generate entity types for.
  -t|--table <TABLE_NAME>...             The tables to generate entity types for.
  --use-database-names                   Use table and column names directly from the database.
  --json                                 Show JSON output. Use with --prefix-output to parse programatically.
  -n|--namespace <NAMESPACE>             The namespace to use. Matches the directory by default.
  --context-namespace <NAMESPACE>        The namespace of the DbContext class. Matches the directory by default.
  --no-onconfiguring                     Don't generate DbContext.OnConfiguring.
  --no-pluralize                         Don't use the pluralizer.
  -p|--project <PROJECT>                 The project to use. Defaults to the current working directory.
  -s|--startup-project <PROJECT>         The startup project to use. Defaults to the current working directory.
  --framework <FRAMEWORK>                The target framework. Defaults to the first one in the project.
  --configuration <CONFIGURATION>        The configuration to use.
  --runtime <RUNTIME_IDENTIFIER>         The runtime to use.
  --msbuildprojectextensionspath <PATH>  The MSBuild project extensions path. Defaults to "obj".
  --no-build                             Don't build the project. Intended to be used when the build is up-to-date.
  -h|--help                              Show help information
  -v|--verbose                           Show verbose output.
  --no-color                             Don't colorize output.
  --prefix-output                        Prefix output with level.
 ```

## Code-First Migrations

Make alterations to the Entity classes. Collect model changes into a migration for deployment.
> NB! Ensure correct root & default project selection before running any commands

![VS package manager console root](https://user-images.githubusercontent.com/1781692/212891910-072d3493-e820-4255-9645-333fc4be3ea5.png)

```
dotnet ef migrations add <your-changeset-name> -s "OMS.WMS.MasterData.Api.csproj" -p "..\..\Shared\OMS.WMS.Data\OMS.WMS.Data.csproj" -o "Migrations/OMSWMSDbContext" -c OMS.WMS.Data.OMSWMSDbContext -n Migrations.OMSWMSDbContext
```

![Migrations Folder](https://user-images.githubusercontent.com/1781692/212895383-758334b8-574e-4e31-af34-74d8b6d0ed3d.png)

### Production Migration with Scripts
Pushing changes via the usual code-first automatic-migration not advisable. Use the ***script*** switch to generate a migration script that can first be tested on a restored production copy.

```
Usage: dotnet ef migrations [options] [command]

Options:
  -h|--help        Show help information
  -v|--verbose     Show verbose output.
  --no-color       Don't colorize output.
  --prefix-output  Prefix output with level.

Commands:
  add     Adds a new migration.
  bundle  Creates an executable to update the database.
  list    Lists available migrations.
  remove  Removes the last migration.
  script  Generates a SQL script from migrations.
```
## Update Database
Push changes directly to target database...
```
dotnet ef database update -p "OMS.WMS.MasterData.Api.csproj" -s "OMS.WMS.MasterData.Api.csproj" -c OMS.WMS.Data.OMSWMSDbContext 
```
