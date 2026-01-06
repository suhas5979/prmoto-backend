using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace PaynowAPI.Objects.DbModel
{
    public class SP_GetAgents
    {
        [Key]
        public long? agentId { get; set; }
        public string txnId { get; set; }
        public long? agentMob { get; set; }
        public int? clientAgentId { get; set; }
        public string agentName { get; set; }
        public DateTime? dateOfBirth { get; set; }
        public string email { get; set; }
        public int? partnerId { get; set; }
        public string gender { get; set; }
        public string aadhaarToken { get; set; }
        public string fatherName { get; set; }
        public string spouseName { get; set; }
        public string category { get; set; }
        public int handicapped { get; set; }
        public string shopName { get; set; }
        public string shopType { get; set; }
        public string altMobNo1 { get; set; }
        public string altMobNo2 { get; set; }
        public string pancard { get; set; }
        public string votersId { get; set; }
        public string passport { get; set; }
        public string drivingLicense { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string state { get; set; }
        public string pinCode { get; set; }
        public string altOccupationType { get; set; }
        public string bankRefNumber { get; set; }
        public string highestQualification { get; set; }
        public int? isCorporate { get; set; }
        public DateTime? activityFrom { get; set; }
        public string allocationIFSC { get; set; }
        public int? agentType { get; set; }
        public decimal? minCashHandlingLimit { get; set; }
        public string course { get; set; }
        public DateTime? passingDate { get; set; }
        public DateTime? expFromDate { get; set; }
        public DateTime? expToDate { get; set; }
        public string deviceName { get; set; }

        public string deviceCode { get; set; }
        public DateTime? givenDate { get; set; }

        public string connectivityType { get; set; }
        public string connectivityProvider { get; set; }

        public string providerPhoneNum { get; set; }
        public string primarySSA { get; set; }

        public string primaryVillegeCode { get; set; }
        public string primaryPinCode { get; set; }

        public int? primarySunday { get; set; }
        public int? primaryMonday { get; set; }

        public int? primaryTuesday { get; set; }
        public int? primaryWednesday { get; set; }

        public int? primaryThursday { get; set; }
        public int? primaryFriday { get; set; }

        public int? primarySaturday { get; set; }
        public string secondaryVillegeCode { get; set; }

        public string secondaryVillegeDetails { get; set; }
        public int? secondarySunday { get; set; }

        public int? secondaryMonday { get; set; }
        public int? secondaryTuesday { get; set; }

        public int? secondaryWednesday { get; set; }
        public int? secondaryThursday { get; set; }

        public int? secondaryFriday { get; set; }
        public int? secondarySaturday { get; set; }

        public int? remunMonth { get; set; }
        public int? remunYear { get; set; }

        public string nreGaCard { get; set; }
        public string altOccupationDetails { get; set; }

        public int? corporatedId { get; set; }
        public string productGroup { get; set; }

        public string accountNumber { get; set; }
        public string  numberOfComplaints { get; set; }

        public string instituteName { get; set; }
        public string reasonForLeaving { get; set; }

        public string primaryStartTime { get; set; }
        public string primaryEndTime { get; set; }

        public string secondaryPinCode { get; set; }
        public string secondaryStartTime { get; set; }

        public string secondaryEndTime { get; set; }
        public int? channel { get; set; }

        public int? nbfcStatus { get; set; }
        public long ? CreatedBy { get; set; }
        public long ? ModifyBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifyOn { get; set; }

        [JsonIgnore]
        public int? RecordCount { get; set; }
    }
}
