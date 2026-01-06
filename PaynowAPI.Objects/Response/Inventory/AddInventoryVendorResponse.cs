using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Inventory
{
    public class AddInventoryVendorResponse
    {
    }

    public class AddInventoryVendorSPResponse
    {
        [Key]
        public string Id { get; set; }
        public string Message { get; set; }
        public string Extra { get; set; }
    }

    public class GetInventoryVendorsSPResponse
    {

        //     id  vendorName  vendorType  vendorAddress  vendorCategory  createdOn 
        [Key]
        public string id { get; set; }
        public string vendorName { get; set; }
        public string vendorType { get; set; }
        public string vendorAddress { get; set; }
        public string vendorCategory { get; set; }
        public string gst { get; set; }
        public string mobile { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string createdOn { get; set; }
    }

    public class GetInventoryCategorySPResponse
    {
        [Key]
        public string category { get; set; }
        public string subCategoryImage { get; set; }
        public string createdOn { get; set; }

    }


    public class GetInventorySubCategorySPResponse
    {
        [Key]
        public string id { get; set; }
        public string subCategory { get; set; }
        public string category { get; set; }
        public string subCategoryImage { get; set; }
        public string createdOn { get; set; }
    }
}
