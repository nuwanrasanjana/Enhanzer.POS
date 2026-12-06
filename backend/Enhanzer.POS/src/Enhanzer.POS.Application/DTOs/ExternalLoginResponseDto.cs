using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Enhanzer.POS.Application.DTOs
{
    public class ExternalLoginResponseDto
    {
        [JsonPropertyName("Status_Code")]
        public int StatusCode { get; set; }

        [JsonPropertyName("Sync_Time")]
        public string? SyncTime { get; set; }

        [JsonPropertyName("Message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("Response_Body")]
        public List<ExternalLoginResponseBodyDto>? ResponseBody { get; set; }
    }

    public class ExternalLoginResponseBodyDto
    {
        [JsonPropertyName("User_Code")]
        public string UserCode { get; set; } = string.Empty;

        [JsonPropertyName("User_Display_Name")]
        public string UserDisplayName { get; set; } = string.Empty;

        [JsonPropertyName("Email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("User_Employee_Code")]
        public string UserEmployeeCode { get; set; } = string.Empty;

        [JsonPropertyName("Company_Code")]
        public string CompanyCode { get; set; } = string.Empty;

        [JsonPropertyName("User_Locations")]
        public List<ExternalLocationDto> UserLocations { get; set; } = new();

        [JsonPropertyName("User_Permissions")]
        public List<ExternalPermissionDto> UserPermissions { get; set; } = new();

        [JsonPropertyName("Invoice_Types")]
        public List<ExternalInvoiceTypeDto> InvoiceTypes { get; set; } = new();

        [JsonPropertyName("Initial_Codes")]
        public List<ExternalInitialCodeDto> InitialCodes { get; set; } = new();
    }
    public class ExternalLocationDto
    {
        [JsonPropertyName("Location_Code")]
        public string LocationCode { get; set; } = string.Empty;

        [JsonPropertyName("Location_Name")]
        public string LocationName { get; set; } = string.Empty;

        [JsonPropertyName("Stock_Handle")]
        public int StockHandle { get; set; }

        [JsonPropertyName("Address")]
        public string Address { get; set; } = string.Empty;

        [JsonPropertyName("Phone")]
        public string Phone { get; set; } = string.Empty;

        [JsonPropertyName("Status")]
        public int Status { get; set; }
    }
    public class ExternalPermissionDto
    {
        [JsonPropertyName("Permisson_Name")]
        public string PermissionName { get; set; } = string.Empty;

        [JsonPropertyName("Permission_Status")]
        public string PermissionStatus { get; set; } = string.Empty;
    }
    public class ExternalInvoiceTypeDto
    {
        [JsonPropertyName("Type_Code")]
        public string TypeCode { get; set; } = string.Empty;

        [JsonPropertyName("Type_Name")]
        public string TypeName { get; set; } = string.Empty;

        [JsonPropertyName("Tax_Code")]
        public string TaxCode { get; set; } = string.Empty;

        [JsonPropertyName("Tax_Name")]
        public string TaxName { get; set; } = string.Empty;

        [JsonPropertyName("Tax_Value")]
        public decimal TaxValue { get; set; }
    }
    public class ExternalInitialCodeDto
    {
        [JsonPropertyName("Location_Code")]
        public string LocationCode { get; set; } = string.Empty;

        [JsonPropertyName("Type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("Current_Count")]
        public int CurrentCount { get; set; }
    }
}
