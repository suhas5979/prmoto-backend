using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Request.Inventory
{
    public class AddInventoryVendorRequest
    {
        // _userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
        [Required]
        public string userid { get; set; }
        [Required]
        public string vendorName { get; set; }
        [Required]
        public string vendorType { get; set; }
        [Required]
        public string vendorAddress { get; set; }
        [Required]
        public string vendorCategory { get; set; }
        public string gst { get; set; }
        public string mobile { get; set; }
        public string state { get; set; }
        public string city { get; set; }
    }

    public class EditInventoryVendorRequest
    {
        // _userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
        [Required]
        public string userid { get; set; }
        [Required]
        public string vendorId { get; set; }
        [Required]
        public string vendorName { get; set; }
        [Required]
        public string vendorType { get; set; }
        [Required]
        public string vendorAddress { get; set; }
        [Required]
        public string vendorCategory { get; set; }
    }

    public class DeleteInventoryVendorRequest
    {
        // _userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
        [Required]
        public string userid { get; set; }
        [Required]
        public string vendorId { get; set; }
    }

    public class GetInventoryVendorsRequest
    {
        // _userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
        [Required]
        public string userid { get; set; }
    }

    public class GetInventoryMasterItemsRequest
    {
        public string userid { get; set; }
        public string categoryId { get; set; }
    }

    public class GetInventoryMasterCategoriesRequest
    {
        public string userid { get; set; }
        public string recordPerPage { get; set; }
        public string pageIndex { get; set; }
    }

    public class GetInventoryCategoriesRequest
    {
        // _userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
        [Required]
        public string userid { get; set; }
    }
    public class GetInventorySubCategoriesRequest
    {
        // _userid VARCHAR(20), _vendorName VARCHAR(20), _vendorType VARCHAR(20), _vendorAddress VARCHAR(20), _vendorCategory VARCHAR(20)
        [Required]
        public string userid { get; set; }
        public string category { get; set; }
    }

    public class InsertInventorySubCategoryRequest
    {
        public string userid { get; set; }
        public string subCategory { get; set; }
        public string category { get; set; }
        public string subCategoryImage { get; set; }
    }


    public class InsertInventoryCategoryRequest
    {
        public string userid { get; set; }
        public string category { get; set; }
        public string subCategoryImage { get; set; }
    }

    public class GetSearchInventoryCategoryRequest
    {
        public string userid { get; set; }
        public string searchWord { get; set; }
    }
}
