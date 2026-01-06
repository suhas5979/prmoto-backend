using System;
using System.Collections.Generic;
using System.Text;

namespace PaynowAPI.BusinessService.Interfaces
{
    public interface IPaynowConfigManager
    {
        string BaseUrl { get; }
        string Encryption_privateUrl { get; }
        string Decryption_privateUrl { get; }
        string HashKey_EncryptionUrl { get; }
        string Auth { get; }
        string Kyc_EncryptionUrl { get; }
        string Kyc_DecryptionUrl { get; }
        string Kyc_partnerKey { get; }
        string IV { get; }
        string SORBaseUrl { get; }

        string LogLocation { get;}
    }
}
