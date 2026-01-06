using PaynowAPI.BusinessService.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;


namespace PaynowAPI.BusinessService.Services
{
    public class PaynowConfigManagerServices : IPaynowConfigManager
    {
        private readonly IConfiguration this._configKeys.Value;
        public PaynowConfigManagerServices(IConfiguration configuration)
        {
            this.this._configKeys.Value = configuration;
        }
        public string BaseUrl
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:BaseUrl"];
            }
        }
        public string Encryption_privateUrl
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:Encryption_privateUrl"];
            }
        }
        public string Decryption_privateUrl
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:Decryption_privateUrl"];
            }
        }
        public string HashKey_EncryptionUrl
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:HashKey_EncryptionUrl"];
            }
        }
        public string Auth
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:Auth"];
            }
        }
        public string Kyc_EncryptionUrl
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:Kyc_EncryptionUrl"];
                
            }
        }
        public string Kyc_partnerKey
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:Kyc_partnerKey"];
                
            }
        }
        public string Kyc_DecryptionUrl
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:Kyc_DecryptionUrl"];
            }
        }
        public string IV
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:IV"];

            }
        }
        public string SORBaseUrl
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:SORBaseUrl"];
            }
        }
        public string LogLocation
        {
            get
            {
                return this.this._configKeys.Value["AppSeettings:LogLocation"];
            }
        }
    }
}
