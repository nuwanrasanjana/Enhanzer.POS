using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Enhanzer.POS.Application.DTOs
{
    public class ExternalLoginRequestDTO
    {
        [JsonPropertyName("API_Action")]
        public string APIAction { get; set; } = string.Empty;
        [JsonPropertyName("Device_Id")]
        public string DeviceId { get; set; } = string.Empty;
        [JsonPropertyName("Sync_Time")]
        public string SyncTime { get; set; } = string.Empty;
        [JsonPropertyName("Company_Code")]
        public string CompanyCode { get; set; } = string.Empty;
        [JsonPropertyName("API_Body")]
        public ExternalCredentials Credentials { get; set; } = new ExternalCredentials();
    }

    public class ExternalCredentials
    {
        [JsonPropertyName("Username")]
        public string Username { get; set; } = string.Empty;
        [JsonPropertyName("Pw")]
        public string Pw { get; set; } = string.Empty;
    }
}
