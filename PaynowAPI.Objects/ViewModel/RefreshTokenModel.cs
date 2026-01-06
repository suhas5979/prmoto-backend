using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace PaynowAPI.Objects.ViewModel
{
    public class RefreshTokenModel
    {
        [JsonPropertyName("refreshToken")]
        public string RefreshToken { get; set; }
    }
}
