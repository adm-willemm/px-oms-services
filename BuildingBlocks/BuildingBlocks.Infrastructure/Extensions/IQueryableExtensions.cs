using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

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
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Company> ExtendCompanyIncludes(this IQueryable<Company> query)
        {
            var wer = query.ExtendOrderBy(e => e.Created);
            return query.Include(c => c.CompanyType)
                        .Include(c => c.RetailerProfile)
                        .Include(c => c.Supplier)
                        .Include(c => c.Courier)
                        .Include(c => c.ParentCompany)
                        .Include(c => c.BillToParentCompany)
                        .Include(c => c.Region).ThenInclude(c => c.Province)
                        .Include(c => c.Warehouses)
                        .Include(c => c.Route)
                        .Include(c => c.ContactDetails)
                        .Include(c => c.CompanyContactPeople)
                        .Include(c => c.CompanyAddresses).ThenInclude(c => c.AddressType)
                        .Include(c => c.CompanyBankDetails);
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
            return query.Include(c => c.Company)
                        .Include(c => c.Inventories)
                        .Include(c => c.StockTransactions)
                        .Include(c => c.InverseParentWarehouse)
                        .Include(c => c.MobileWarehouses)
                        .Include(c => c.ParentWarehouse)
                        .Include(c => c.Region).ThenInclude(c => c.Province)
                        .Include(c => c.StockTakes)
                        .Include(c => c.StockTicketFromWarehouses)
                        .Include(c => c.StockTicketToWarehouses)
                        .Include(c => c.WarehouseBarcodes)
                        .Include(c => c.WarehouseCertificates)
                        .Include(c => c.WarehouseLocations)
                        .Include(c => c.WarehouseType);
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
                        .Include(c => c.CourierDrivers);
        }

        /// <summary>
        /// apply includes list to source query
        /// NB! must only use for GET queries!
        /// </summary>
        /// <param name="query">source query being modified</param>
        /// <returns>modified query</returns>
        public static IQueryable<Device> ExtendDeviceIncludes(this IQueryable<Device> query)
        {
            return query.Include(c => c.Company)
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
        public static IQueryable<CompanyContactPerson> ExtendContactIncludes(this IQueryable<CompanyContactPerson> query)
        {
            return query
                    .Include(r => r.Person)
                    .Include(r => r.ContactType);
        }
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
    }
}
