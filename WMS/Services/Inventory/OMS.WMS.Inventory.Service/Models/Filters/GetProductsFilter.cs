using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OMS.WMS.Inventory.Service.Models.Filters 
{
    using BuildingBlocks.Domain.Entities;
    using OMS.WMS.Inventory.Service.Contract;
    public class GetProductsFilter
    {
        public string? ProductStatusName { get; set; }

        public string? ProductClassName { get; set; }

        public string? ProductCategoryName { get; set; }

        public string? ProductTypeName { get; set; }
        public string? Search { get; set; }

        public string? Description { get; set; }

        public string? SupplierName { get; set; }

        public bool MustApplyFilter()
        {
            return
                  !string.IsNullOrEmpty(this.ProductStatusName) ||
                   !string.IsNullOrEmpty(this.ProductClassName) ||
                    !string.IsNullOrEmpty(this.ProductCategoryName) ||
                     !string.IsNullOrEmpty(this.ProductTypeName) ||
                      !string.IsNullOrEmpty(this.Description) ||
                        !string.IsNullOrEmpty(this.SupplierName) ||
                !string.IsNullOrEmpty(this.Search);
        }
    }
}
