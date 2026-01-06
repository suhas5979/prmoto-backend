using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PaynowAPI.Objects.Response.Admin
{
    public class GetAllCommissionChartResponse
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<Data> data { get; set; }
        public class Data
        {
            //     id  service   provider    service_alias   charges   ret_com  dist_com   cnf_com  slab_from
            //     slab_to  status  indate               update               updated_by  fk_group_id 
            [Key]
            public string id { get; set; }
            public string service { get; set; }
            public string provider { get; set; }
            public string service_alias { get; set; }
            public string charges { get; set; }
            public string ret_com { get; set; }
            public string dist_com { get; set; }
            public string cnf_com { get; set; }
            public string slab_from { get; set; }
            public string slab_to { get; set; }
            public string status { get; set; }
            public string indate { get; set; }
            public string update { get; set; }
            public string updated_by { get; set; }
            public string fk_group_id { get; set; }
            public string charge_type { get; set; }
            public string us_type { get; set; }

        }

    }

    public class GetAllCommissionChartResponse2
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<Data> data { get; set; }
        public class Data
        {
            //     id  service   provider    service_alias   charges   ret_com  dist_com   cnf_com  slab_from
            //     slab_to  status  indate               update               updated_by  fk_group_id 
            [Key]
            public string id { get; set; }
            public string service { get; set; }
            public string user_type { get; set; }

            public string service_alias { get; set; }
            public List<Data2> slabs { get; set; }


        }

        public class Data2
        {
            [Key]
            public string id { get; set; }
            public string provider { get; set; }
            public string charges { get; set; }
            public string ret_com { get; set; }
            public string slab_from { get; set; }
            public string slab_to { get; set; }
            public string status { get; set; }
            public string indate { get; set; }
            public string update { get; set; }
            public string updated_by { get; set; }
            public string fk_group_id { get; set; }
            public string charge_type { get; set; }
        }
    }
    public class GetAllCommissionChartResponse3
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<Data> data { get; set; }
        public class Data
        {
            //     id  service   provider    service_alias   charges   ret_com  dist_com   cnf_com  slab_from
            //     slab_to  status  indate               update               updated_by  fk_group_id 
            [Key]
            public string id { get; set; }
            public string service { get; set; }
            public string user_type { get; set; }

            public string service_alias { get; set; }
            public List<Data3> slabs { get; set; }


        }
        public class Data3
        {
            [Key]
            public string id { get; set; }
            public string provider { get; set; }
            public string charges { get; set; }
            public string ret_com { get; set; }
            public string dist_com { get; set; }
            public string slab_from { get; set; }
            public string slab_to { get; set; }
            public string status { get; set; }
            public string indate { get; set; }
            public string update { get; set; }
            public string updated_by { get; set; }
            public string fk_group_id { get; set; }
            public string charge_type { get; set; }
        }
    }
    public class GetAllCommissionChartResponse4
    {
        public string status { get; set; }
        public string msg { get; set; }
        public List<Data> data { get; set; }
        public class Data
        {
            //     id  service   provider    service_alias   charges   ret_com  dist_com   cnf_com  slab_from
            //     slab_to  status  indate               update               updated_by  fk_group_id 
            [Key]
            public string id { get; set; }
            public string service { get; set; }
            public string user_type { get; set; }

            public string service_alias { get; set; }
            public List<Data4> slabs { get; set; }


        }

        public class Data4
        {
            [Key]
            public string id { get; set; }
            public string provider { get; set; }
            public string charges { get; set; }
            public string ret_com { get; set; }
            public string dist_com { get; set; }
            public string cnf_com { get; set; }
            public string slab_from { get; set; }
            public string slab_to { get; set; }
            public string status { get; set; }
            public string indate { get; set; }
            public string update { get; set; }
            public string updated_by { get; set; }
            public string fk_group_id { get; set; }
            public string charge_type { get; set; }
        }
    }

}
