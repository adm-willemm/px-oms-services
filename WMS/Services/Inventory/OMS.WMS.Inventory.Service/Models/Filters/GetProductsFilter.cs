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
        public int? ProductStatusId { get; set; }

        public int? ProductClassId { get; set; }

        public int? ProductCategoryId { get; set; }

        public int? ProductTypeId { get; set; }

        public string? ProductName { get; set; }

        public string? ProductCode { get; set; }

        public string? SupplierName { get; set; }

        public bool? IsComposite { get; set; }

        

        public bool MustApplyFilter()
        {
            return
                    IsComposite.HasValue ||
                   (this.ProductStatusId.HasValue && this.ProductStatusId.Value > 0) ||
                   (this.ProductClassId.HasValue && this.ProductClassId.Value > 0) ||
                   (this.ProductCategoryId.HasValue && this.ProductCategoryId.Value > 0) ||
                   (this.ProductTypeId.HasValue && this.ProductTypeId.Value > 0) ||
                   !string.IsNullOrEmpty(this.ProductName) ||
                     !string.IsNullOrEmpty(this.ProductCode) ||
                        !string.IsNullOrEmpty(this.SupplierName);
        }
    }
}
