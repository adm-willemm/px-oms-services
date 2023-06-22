# OMS-WMS
Service Layer for OMS Warehouse Management System comprising the following;

## Shared Libraries
Common functionalit across services.

### OMS.WMS.Utilities
Global utility functionality like...

### OMS.WMS.Models
.Net6.0 Class Library containing database entities outputted from scaffolding using the DbContext in **OMS.WMS.Data**

- ***ResponseHandler.cs*** provides uniform http-response handling with generic outputs.

### OMS.WMS.Data
.Net6.0 Class Library supporting EntityFrameworkCore DbContext, for distribution across internal service implementationss in other Api's. The full ```dotnet ef dbcontext/migrations/database``` command functionality can only be executed from a Project file having a .Net framework element in the **\*.csproj file** in this case command executions are to be performed from ***OMS.WMS.MasterData.Api.csproj***.

- **Extensions**
- Framework extension supporting linq-query writing preferably using generics as far as possible

- **Migrations**
```dotnet ef ...``` support for code-first change detection

**Todo:**|Ambient Pattern Implementation

## Service Api's
Micro-Services layer, no gateway implementatoin yet - still needs to be discussed.

### OMS.WMS.Barcoding.Api
Manages all barcoding CRUD operations.

Barcoded entities are;
- **Warehouses**, for location-id will also serve as the default recieve/dispatch location when stock is moved from bins.
- **Bin Locations**, identify specific internal warehouse locations.
- **Inventory**, product identification as well as in-field asset identification.
- **Documents**, each document will have a unique barcode printed on it.

### OMS.WMS.BarcodeScan.Api
Purely for looking-up scanned barcodes. Support provided via the following methods.

- **FromCache**, high-performance read-only from cached barcode list.
- **Extended**, make a call to the database directly to try find a recent insert
- **Push**, support fast-insert to cache & database

> **Todo:**|Redis-Cache Implementation

### OMS.WMS.Inventory.Api
Manage warehouse stock with CRUD operations. Also, records ***stock-transactions*** triggered from ***receiving/dispatch*** operations.

### OMS.WMS.MasterData.Api
Distributes ***master-data*** across the system, Also supports ```dotnet ef ...``` functionality across the DAL libraries during development. 

### OMS.WMS.Retailer.Api
Manages all access to ***Retailer*** customer. Currently, ***vetting*** is unsupported as an external process.

### OMS.WMS.StockTicket.Api
Generic entities crossing WMS processes such as ***Transfer Orders(TO)***, ***Picking Slips*** and ***Goods Received Notes*** ...etc! Also **transforms** the various Stock-Tickets (produce one type from another with item variances between transformations)

### OMS.WMS.Warehouse.Api
Manage warehouse configuration with CRUD operations. Collates & synchronises certain warehouse processes.

### OMS.WMS.Workflow.Api
Manage workflow/rules configuration with CRUD operations. Also, enforces stock-ticket transaction status' between warehouses, includes applicatoin of warehouse/global wms rules.

### OMS.WMS.Approval.Api
Manage approval configuration with CRUD operations. Responsible for supporting generating approval-requests, collecting user responses and digitally signing approvals.

### OMS.WMS.WMSCertificate.Api
Manage warehouse digital certificates for use in securing/signing various processes & data items.

### OMS.WMS.IDSUser.Api
Identity Server user integration service. Integate with IDS to push/retrieve user data, claims & roles.

## Testing Libraries
Support for NUnit test libraries.

> **Todo:**|SonarLint Implementation.

## Service Proxies
External tool dependancy to ***NSwag Studio*** used to generate proxy-clients for hard-coded api definitions. Api-to-Api integrations are unmanageable using the string-suffix usage pattern, especially with multiple developers coding across api-service layer.
