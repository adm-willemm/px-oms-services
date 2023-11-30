
dotnet ef scaffolding must run out of a suitable projhect type: chose api project in this case, cant use a normal library project

procedure...
	make db changes
	delete ALL classes from /entities folder here: BuildingBlocks.Domain.Entities
	run cli-cmd below

NB! 
	new/removed schema changes need to be manually propogated onto the dto-models namespace here: BuildingBlocks.Domain.Models
	partial db-context class auto-generated in on location here: OMS.WMS.Data.OMSWMSDbContext
	the other partial db-context class here OMSWMSDbContext.Partial.cs remains unchanged, thats where global lazy-loading is turned off for this project
	be sure to remove these entities, they not used anywhere:
		CURR_ACTIVE_USERS
		CURR_PROFILE_MATRIX
	ALWAYS perform BUILD-ALL {ctrl}+{shift}+B BEFORE checking model changes in, otherwise the services layer build fails across the enterprise

--	these are the relevant scaffolding sections that need to be configured properly to piont to the right project/folder outputs
dotnet ef dbcontext scaffold 
	"Name=ConnectionStrings:oms-wms-conn"  Microsoft.EntityFrameworkCore.SqlServer 
	-p "BuildingBlocks.Data.csproj" 
	-c OMSWMSDbContext 
	--context-dir "..\BuildingBlocks.Infrastructure\" 
	--context-namespace OMS.WMS.Data 
	-o "..\BuildingBlocks.Domain\Entities\" 
	-n BuildingBlocks.Domain.Entities 
	--force --no-build --use-database-names --no-onconfiguring -v

--	the full command line to reverse-engineer the database changes
dotnet ef dbcontext scaffold "Name=ConnectionStrings:oms-wms-conn"  Microsoft.EntityFrameworkCore.SqlServer -p "BuildingBlocks.Data.csproj" -c OMSWMSDbContext --context-dir "..\BuildingBlocks.Infrastructure\" --context-namespace OMS.WMS.Data -o "..\BuildingBlocks.Domain\Entities\" -n BuildingBlocks.Domain.Entities --force --no-build --use-database-names --no-onconfiguring -v
