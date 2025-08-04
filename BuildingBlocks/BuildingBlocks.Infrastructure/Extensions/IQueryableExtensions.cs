using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace BuildingBlocks.Infrastructure.Extensions
{
    public static class IQueryableExtensions
    {
        /// <summary>
        /// apply where clause, if specified
        /// </summary>
        /// <typeparam name="T">generic type specified at caller</typeparam>
        /// <param name="query">source query being modified</param>
        /// <param name="filter">where clause details</param>
        /// <returns>modified query</returns>
        public static IQueryable<T> ExtendWhere<T>(this IQueryable<T> query, Expression<Func<T, bool>>? filter)
            => filter == null ? query : query.Where(filter);
        /// <summary>
        /// apply incldues list to source query
        /// </summary>
        /// <typeparam name="T">generic type specified at caller</typeparam>
        /// <param name="query">source query being modified</param>
        /// <param name="includeFunc">query modifier function</param>
        /// <returns>modified query</returns>
        public static IQueryable<T> ExtendIncludes<T>(this IQueryable<T> query, Func<IQueryable<T>, IQueryable<T>>? includeFunc = null)
            => includeFunc == null ? query : includeFunc(query);
        /// <summary>
        /// apply pagination model, if specified
        /// </summary>
        /// <typeparam name="T">generic type specified at caller</typeparam>
        /// <param name="query">source query being modified</param>
        /// <param name="model">pagination details</param>
        /// <returns>modified query</returns>
        public static IQueryable<T> ExtendPagination<T>(this IQueryable<T> query, PaginationModel? model)
            => model == null ? query : query.Skip((model.Page - 1) * model.PageSize).Take(model.PageSize);
        /// <summary>
        /// apply order by clause asc|desc
        /// </summary>
        /// <typeparam name="T">generic type specified at caller</typeparam>
        /// <param name="query">source query being modified</param>
        /// <param name="orderByExpression">order by statement</param>
        /// <param name="ascending">order by direction</param>
        /// <returns>modified query</returns>
        public static IQueryable<T> ExtendOrderBy<T>(this IQueryable<T> query, Expression<Func<T, object>>? orderBy, bool ascending = true)
            => orderBy == null ? query : (ascending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy));
        /// <summary>
        /// build order-by clause from string specifier
        /// </summary>
        /// <typeparam name="T">generic type specified at caller</typeparam>
        /// <param name="query">source query being modified</param>
        /// <param name="sortString">comma-separated sorting instructions in the format: {field}|{optional: asc/desc}, ...etc! defaulting to asc if sort-direction not specified</param>
        /// <returns>modified query</returns>
        public static IQueryable<T> ExtendOrderBy<T>(this IQueryable<T> query, string sortString)
        {
            if (string.IsNullOrEmpty(sortString))
                return query;

            //  parse sorting instruction
            foreach (var sortInstruction in sortString.Split(','))
            {
                var parts = sortInstruction.Split('|');
                string sort_field = parts[0].Trim(),
                    sort_dir = parts.Length > 1 ? parts[1] : "asc";

                var parameter = Expression.Parameter(typeof(T), "e");
                var property = Expression.PropertyOrField(parameter, sort_field);
                var conversion = Expression.Convert(property, typeof(object));
                var lambda = Expression.Lambda<Func<T, object>>(conversion, parameter);

                //  if we have an existing sort expression, apply then-by...
                if (query.Expression.Type == typeof(IOrderedQueryable<T>))
                {
                    query = (sort_dir == "asc") ?
                            Queryable.ThenBy((IOrderedQueryable<T>)query, lambda) :
                            Queryable.ThenByDescending((IOrderedQueryable<T>)query, lambda);
                }
                else
                {
                    query = (sort_dir == "asc") ?
                            Queryable.OrderBy((IQueryable<T>)query, lambda) :
                            Queryable.OrderByDescending((IQueryable<T>)query, lambda);
                }
            }

            //  return modified query
            return query;
        }
        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Company> ExtendCompanyIncludes(this IQueryable<Company> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.CompanyType)
                        .Include(c => c.CompanyStatus)
                        .Include(c => c.Addresses)
                        .Include(c => c.RetailerProfile).ThenInclude(c => c.MagisterialDistrict)
                        .Include(c => c.Supplier)
                        .Include(c => c.Courier)
                        .Include(c => c.ParentCompany)
                        .Include(c => c.BillToParentCompany)
                        .Include(c => c.Region).ThenInclude(c => c.Province)
                        .Include(c => c.Warehouses)
                        .Include(c => c.Route)
                        .Include(c => c.ContactDetails)
                        //.Include(c => c.CompanyContactPeople)
                        //.Include(c => c.CompanyAddresses).ThenInclude(c => c.AddressType)
                        .Include(c => c.CompanyBankDetails)
                        .Include(c => c.BusinessCategory)
                        .Include(c => c.CRMCases)
                        .Include(c => c.CompanyPersons)
                        .Include(c => c.WHTClass)
                        .Include(c => c.GroupOption)
                        .Include(c => c.KeyAccountOption);

        }

        public static IQueryable<Person> ExtendPersonIncludes(this IQueryable<Person> query)
        {
            return query.Include(c => c.ContactDetails)
                        .Include(c => c.Companies)
                        .Include(c => c.Addresses);
        }

        public static IQueryable<Questionnaire> ExtendQuestionnaireIncludes(this IQueryable<Questionnaire> query)
        {
            return query.Include(c => c.JobCardType)
                        .Include(c => c.QuestionnaireResponses)
                        .Include(c => c.Questions)
                        .Include(c => c.QuestionSections);
        }

        public static IQueryable<Question> ExtendQuestionIncludes(this IQueryable<Question> query)
        {
            return query.Include(x => x.Questionnaire)
                        .Include(x => x.QuestionResponses)
                        .Include(x => x.QuestionSection);
        }
        public static IQueryable<CRMCase> ExtendCRMCaseIncludes(this IQueryable<CRMCase> query)
        {
            return query.Include(e => e.CRMCaseProblemType)
                        .Include(e => e.CRMCasePriority)
                        .Include(e => e.CRMCaseCategory)
                        .Include(e => e.CRMCaseRequestType)
                        .Include(e => e.CRMCaseType)
                        .Include(e => e.CRMCaseResolutionType)
                        .Include(e => e.CRMCaseServiceType)
                        .Include(e => e.CRMCaseProblemReason)
                        .Include(e => e.CRMCaseStatus)
                        .Include(e => e.CRMCaseSource)
                        .Include(e => e.CRMCaseReporterType)
                        .Include(e => e.CRMCaseChannel)
                        .Include(e => e.Company).ThenInclude(e=> e.RetailerProfile)
                        .Include(e => e.Region)
                        .Include(e => e.CompanyAddress)
                        .Include(e => e.CompanyContactPerson)
                        .Include(e => e.CRMCaseStatusChanges).ThenInclude(navigationPropertyPath: assignedBy => assignedBy.ActionedByPerson)
                        .Include(e => e.CRMCaseAssignedToTeam).ThenInclude(navigationPropertyPath: assigned => assigned.CRMTeam)
                        .Include(e => e.CRMCaseAssignedToUser).ThenInclude(navigationPropertyPath: assigned => assigned.Person);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Warehouse> ExtendWarehouseIncludes(this IQueryable<Warehouse> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.InverseParentWarehouse)
                        .Include(c => c.Person)
                        .Include(c => c.ParentWarehouse)
                        .Include(c => c.Region).ThenInclude(c => c.Province)
                        .Include(c => c.WarehouseBarcodes)
                        .Include(c => c.WarehouseCertificates)
                        .Include(c => c.WarehouseLocations)
                        .Include(c => c.WarehouseType)
                        .Include(c => c.Company).ThenInclude(c => c.RetailerProfile);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<WarehouseLocation> ExtendWarehouseLocationIncludes(this IQueryable<WarehouseLocation> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Warehouse);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Courier> ExtendCourierIncludes(this IQueryable<Courier> query)
        {
            return query.Include(c => c.Company)
                        .Include(c => c.Company).ThenInclude(c => c.CourierDrivers);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Device> ExtendDeviceIncludes(this IQueryable<Device> query)
        {
            return query.Include(c => c.Person)
                        .Include(c => c.DeviceStatus)
                        .Include(c => c.DeviceType);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CourierDriver> ExtendCourierDriverIncludes(this IQueryable<CourierDriver> query)
        {
            return query.Include(c => c.Courier)
                        .Include(c => c.Person);
        }


        /// <summary>
        /// similarly.... see <see cref="ExtendCompanyIncludes(IQueryable{Company})"/>
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        //public static IQueryable<CompanyContactPerson> ExtendContactIncludes(this IQueryable<CompanyContactPerson> query)
        //{
        //    return query
        //            .Include(r => r.Person)
        //            .Include(r => r.ContactType);
        //}
        /// <summary>
        /// similarly.... see <see cref="ExtendCompanyIncludes(IQueryable{Company})"/>
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<JobCard> ExtendJobCardIncludes(this IQueryable<JobCard> query)
        {
            return query
                    .Include(r => r.CRMCase)
                    .Include(r => r.CurrentStatus)
                    .Include(r => r.JobCardCaseDetail)
                    .Include(r => r.JobCardType)
                    .Include(r => r.JobCardStatusChanges);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<JobCardAudit> ExtendJobCardAuditIncludes(this IQueryable<JobCardAudit> query)
        {
            return query.AsNoTracking()
                        .Include(c => c.AssignedTo).AsNoTracking()
                        .Include(r => r.CurrentStatus).AsNoTracking();
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Bank> ExtendBankIncludes(this IQueryable<Bank> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.CompanyBankDetails);

        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CompanyBankDetail> ExtendCompanyBankDetailsIncludes(this IQueryable<CompanyBankDetail> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Bank)
                        .Include(c => c.BankAccountType)
                        .Include(c => c.BankBranch)
                        .Include(c => c.Company);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Person> ExtendPersonsIncludes(this IQueryable<Person> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Designation)
                        .Include(c => c.Gender)
                        .Include(c => c.Title);
            //.Include(c => c.UserProfile);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Region> ExtendRegionsIncludes(this IQueryable<Region> query)
        {
            var wer = query.ExtendOrderBy(e => e.Description);
            return query.Include(c => c.Country)
                        .Include(c => c.Province);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Country> ExtendCountriesIncludes(this IQueryable<Country> query)
        {
            var wer = query.ExtendOrderBy(e => e.Description);
            return query.Include(c => c.Provinces)
                        .Include(c => c.Regions);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>

        public static IQueryable<StockTicket> ExtendStockTicketsIncludes(this IQueryable<StockTicket> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.StockTicketType)
                        .Include(c => c.StockTicketStatus)
                        .Include(c => c.FromWarehouse)
                        .Include(c => c.ToWarehouse)
                        .Include(c => c.Parent)
                        .Include(c => c.StockTicketItems).ThenInclude(c => c.StockTicketItemStatus)
                        .Include(c => c.StockTicketItems).ThenInclude(c => c.Inventory).ThenInclude(c => c.Product);
        }

        public static IQueryable<Workflow> ExtendWorkFlowIncludes(this IQueryable<Workflow> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.CRMCaseWorkflows)
                        .Include(c => c.StockTicketWorkflows)
                        .Include(c => c.CRMCaseWorkflows);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Inventory> ExtendInventoriesIncludes(this IQueryable<Inventory> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Warehouse)
                .Include(c => c.WarehouseLocation)
                .Include(c => c.Product)
                .Include(c => c.UOM)
                .Include(c => c.InventoryStatus);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<StockTicketWorkflow> ExtendStockTicketWorkflowIncludes(this IQueryable<StockTicketWorkflow> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Workflow)
                .Include(c => c.WarehouseType)
                .Include(c => c.NoteType)
                .Include(c => c.StockTicketWorkflowAction)
                .Include(c => c.FromStatus)
                .Include(c => c.ToStatus);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CRMCaseWorkflow> ExtendCRMCaseWorkflowIncludes(this IQueryable<CRMCaseWorkflow> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Workflow);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Document> ExtendDocumentIncludes(this IQueryable<Document> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.DocumentCategory)
                        .Include(c => c.DocumentType)
                        .Include(c => c.CompanyDocuments);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CompanyDocument> ExtendCompanyDocumentIncludes(this IQueryable<CompanyDocument> query)
        {
            return query.Include(c => c.Document).ThenInclude(c => c.DocumentCategory)
                        .Include(c => c.Document).ThenInclude(c => c.DocumentType);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CRMCaseDocument> ExtendCRMCaseDocumentIncludes(this IQueryable<CRMCaseDocument> query)
        {
            return query.Include(c => c.Document).ThenInclude(c => c.DocumentCategory)
                        .Include(c => c.Document).ThenInclude(c => c.DocumentType);
        }

        public static IQueryable<WarehouseLocation> ExtendWarehouseLocationsIncludes(this IQueryable<WarehouseLocation> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Warehouse);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<RetailerTerminal> ExtendRetailerTerminalIncludes(this IQueryable<RetailerTerminal> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.TerminalType);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<RetailerTeller> ExtendRetaileTellerIncludes(this IQueryable<RetailerTeller> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Company)
                        .Include(c => c.TellerType);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<ContactDetail> ExtendContactDetailIncludes(this IQueryable<ContactDetail> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(x => x.Company).Include(x => x.Person).ThenInclude(x => x.Title)
            .Include(x => x.Person).ThenInclude(x => x.Designation)
             .Include(x => x.Person).ThenInclude(x => x.Gender)
                .Include(x => x.ContactDetailType).Include(x => x.ContactType);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Address> ExtendAddressIncludes(this IQueryable<Address> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.AddressType)
                        .Include(c => c.Company)
                        .Include(c => c.Person)
                        .Include(c => c.Province)
                        .Include(c => c.SalesArea);
            //.Include(c => c.UserProfile);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CompanyBusinessHour> ExtendCompanyBusinessHoursIncludes(this IQueryable<CompanyBusinessHour> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Company)
                        .Include(c => c.BusinessDay);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<BankBranch> ExtendBankBranchIncludes(this IQueryable<BankBranch> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Bank);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Company> ExtendLeanCompanyIncludes(this IQueryable<Company> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.CompanyType)
                        .Include(c => c.CompanyStatus)
                        .Include(c => c.RetailerProfile)
                        .Include(c => c.Region)
                        .Include(c => c.BusinessCategory);

        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Warehouse> ExtendLeanWarehouseIncludes(this IQueryable<Warehouse> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Region).ThenInclude(c => c.Province)
                        .Include(c => c.WarehouseType)
                        .Include(c => c.Company).ThenInclude(c => c.RetailerProfile);
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CompanyWorkflow> ExtendCompanyWorkflowIncludes(this IQueryable<CompanyWorkflow> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Workflow)
                .Include(c => c.CompanyWorkflowAction)
                .Include(c => c.FromStatus)
                .Include(c => c.ToStatus);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CompanyAudit> ExtendCompanyAuditIncludes(this IQueryable<CompanyAudit> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.CompanyType)
                        .Include(c => c.CompanyStatus)
                        .Include(c => c.ParentCompany)
                        .Include(c => c.BillToParentCompany)
                        .Include(c => c.Region)
                        .Include(c => c.Route)
                        .Include(c => c.BusinessCategory)
                        .Include(c => c.WHTClass)
                        .Include(c => c.VATType)
                        .Include(c => c.GroupOption)
                        .Include(c => c.KeyAccountOption);

        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<RetailerProfileAudit> ExtendRetailerProfileAuditIncludes(this IQueryable<RetailerProfileAudit> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.RetailerType)
                        .Include(c => c.CashingType)
                        .Include(c => c.FinancialClass)
                        .Include(c => c.ITCRiskType)
                        .Include(c => c.MagisterialDistrict)
                        .Include(c => c.OnlineType)
                        .Include(c => c.StoreTypeNavigation)
                         .Include(c => c.B2BChannel)
                          .Include(c => c.RetailerStatus)
                           .Include(c => c.CommissionClass);

        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<PersonAudit> ExtendPersonAuditIncludes(this IQueryable<PersonAudit> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Designation)
                        .Include(c => c.Gender)
                        .Include(c => c.Title);

        }

        ///// <summary>
        ///// apply includes list to source query
        ///// NB! must only use for GET queries!
        ///// </summary>
        ///// <param name="query">source query being modified</param>
        ///// <returns>modified query</returns>
        //public static IQueryable<ContactDetailAudit> ExtendContactDetailAuditIncludes(this IQueryable<ContactDetailAudit> query)
        //{
        //    var wer = query.ExtendOrderBy(e => e.Created);
        //    return query.Include(c => c.ContactDetailType)
        //                .Include(c => c.ContactType);
        //                //.Include(c => c.Person);
        //}

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<DocumentAudit> ExtendDocumentAuditIncludes(this IQueryable<DocumentAudit> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.DocumentCategory)
                        .Include(c => c.DocumentType);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<AddressAudit> ExtendAddressAuditIncludes(this IQueryable<AddressAudit> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.SalesArea)
                        .Include(c => c.AddressType)
                        .Include(c => c.Person)
                        .Include(c => c.Province);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CompanyBankDetailAudit> ExtendCompanyBankDetailAuditIncludes(this IQueryable<CompanyBankDetailAudit> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Bank)
                        .Include(c => c.BankBranch)
                        .Include(c => c.BankAccountType)
                        .Include(c => c.Company);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<CompanyBusinessHoursAudit> ExtendCompanyBusinessHoursAuditIncludes(this IQueryable<CompanyBusinessHoursAudit> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.BusinessDay);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<JobCardStatusChange> ExtendJobCardStatusChangeIncludes(this IQueryable<JobCardStatusChange> query)
        {
            return query.AsNoTracking()
                        .Include(c => c.JobCard).AsNoTracking()
                        .Include(r => r.JobCardStatus).AsNoTracking();
        }

        // <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<JobCardWorkflow> ExtendJobCardWorkflowIncludes(this IQueryable<JobCardWorkflow> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.Workflow)
                .Include(c => c.JobCardType)
                .Include(c => c.JobCardWorkflowAction)
                .Include(c => c.FromStatus)
                .Include(c => c.ToStatus);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<JobCardDocument> ExtendJobCardDocumentIncludes(this IQueryable<JobCardDocument> query)
        {
            return query.AsNoTracking()
                        .Include(c => c.JobCard).AsNoTracking()
                        .Include(r => r.Document).AsNoTracking();
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<StockAudit> ExtendStockAuditIncludes(this IQueryable<StockAudit> query)
        {
            return query.Include(c => c.StockAuditStatus)
                        .Include(c => c.StockAuditType)
                        .Include(c => c.AssignedTo)
                        .Include(c => c.CRMTeam)
                        .Include(c => c.Warehouse).ThenInclude(g => g.Region)
                        .Include(c => c.Warehouse).ThenInclude(g => g.WarehouseType)
                        .Include(c => c.StockAuditItems).ThenInclude(c => c.Product);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Vehicle> ExtendVehicleIncludes(this IQueryable<Vehicle> query)
        {
            return query.Include(c => c.FuelType)
                        .Include(c => c.FleetType)
                        .Include(c => c.Supplier)
                        .Include(c => c.VehicleStatus);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<VehicleFuel> ExtendVehicleFuelIncludes(this IQueryable<VehicleFuel> query)
        {
            return query.Include(c => c.FuelType)
                        .Include(c => c.Supplier)
                        .Include(c => c.Vehicle)
                        .Include(c => c.Driver);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<VehicleAllocation> ExtendVehicleAllocationIncludes(this IQueryable<VehicleAllocation> query)
        {
            return query.Include(c => c.Region)
                        .Include(c => c.Driver)
                        .Include(c => c.Vehicle)
                        .Include(c => c.FleetType);
        }

        public static IQueryable<VehicleRepair> ExtendVehicleRepairIncludes(this IQueryable<VehicleRepair> query)
        {
            return query.Include(c => c.Driver)
                        .Include(c => c.Vehicle)
                        .Include(c => c.Supplier)
                        .Include(c => c.Vehicle.FleetType);
        }

        public static IQueryable<vwFleetManagement> ExtendFleetManagementIncludes(this IQueryable<vwFleetManagement> query)
        {
            return query;
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<VehicleReturn> ExtendVehicleReturnIncludes(this IQueryable<VehicleReturn> query)
        {
            return query.Include(c => c.Allocation)
                        .ThenInclude(c => c.Region)
                        .Include(c => c.Allocation)
                        .ThenInclude(c => c.Driver)
                        .Include(c => c.Allocation)
                        .ThenInclude(c => c.Vehicle)
                        .Include(c => c.Allocation)
                        .ThenInclude(c => c.FleetType);
        }
    }
}
