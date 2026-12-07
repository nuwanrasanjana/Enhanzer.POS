
using Enhanzer.POS.Application.DTOs;
using Enhanzer.POS.Application.Interfaces.Services;
using Enhanzer.POS.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Enhanzer.POS.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocationDetailService _locationDetailService;
        private readonly IConfiguration _configuration;

        public AuthService(
            HttpClient httpClient,
            ILocationDetailService locationDetailService,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _locationDetailService = locationDetailService;
            _configuration = configuration;
        }

        public async Task<LoginResponseDTO> LoginAsync(
            LoginRequestDto loginRequest)
        {
            string? loginAPI = _configuration["ExternalApi:LoginEndpoint"];

            if (string.IsNullOrWhiteSpace(loginRequest.Username) ||
                string.IsNullOrWhiteSpace(loginRequest.Password))
            {
                return new LoginResponseDTO
                {
                    StatusCode = 400,
                    Message = "Username and password are required."
                };
            }

            var externalRequest = new ExternalLoginRequestDTO
            {
                APIAction = "GetLoginData",
                DeviceId = "D001",
                SyncTime = "",
                CompanyCode = loginRequest.Username,
                Credentials = new ExternalCredentials
                {
                    Username = loginRequest.Username,
                    Pw = loginRequest.Password
                }
            };

            string requestJson = JsonSerializer.Serialize(
                externalRequest,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null
                }
            );

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                loginAPI
            );

            request.Content = new StringContent(
                requestJson,
                Encoding.UTF8,
                "application/json"
            );

            using var httpResponse = await _httpClient.SendAsync(request);

            if (!httpResponse.IsSuccessStatusCode)
            {
                return new LoginResponseDTO
                {
                    StatusCode = (int)httpResponse.StatusCode,
                    Message = "External API request failed."
                };
            }

            // Deserialize external API response
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var externalResponse =
                await httpResponse.Content.ReadFromJsonAsync<ExternalLoginResponseDto>(
                    jsonOptions
                );

            if (externalResponse == null)
            {
                return new LoginResponseDTO
                {
                    StatusCode = 500,
                    Message = "Invalid response from external API."
                };
            }

            if (externalResponse.StatusCode != 200 ||
                externalResponse.ResponseBody == null)
            {
                return new LoginResponseDTO
                {
                    StatusCode = externalResponse.StatusCode,
                    Message = externalResponse.Message ?? "Unable to login."
                };
            }

            var existingLocations =
                await _locationDetailService.GetLocationDetailsAsync();

            var newLocations = externalResponse.ResponseBody
                .SelectMany(x =>
                    x.UserLocations ?? new List<ExternalLocationDto>())
                .Select(x => new LocationDetail
                {
                    Id = Guid.NewGuid(),
                    LocationCode = x.LocationCode,
                    LocationName = x.LocationName
                })
                .ToList();

            if (existingLocations.Any() && newLocations.Any())
            {
                await _locationDetailService.DeleteAllLocationDetailsAsync();
                await _locationDetailService.SaveLocationDetailsAsync(
                    newLocations
                );
            }
            else if (!existingLocations.Any() && newLocations.Any())
            {
                await _locationDetailService.SaveLocationDetailsAsync(
                    newLocations
                );
            }

            return new LoginResponseDTO
            {
                StatusCode = externalResponse.StatusCode,
                Message = externalResponse.Message
            };
        }
    }
}
