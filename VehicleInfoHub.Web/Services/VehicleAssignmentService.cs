using System.Text;
using System.Text.Json;
using VehicleInfoHub.Web.Models;

namespace VehicleInfoHub.Web.Services
{
    public class VehicleAssignmentService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public VehicleAssignmentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<VehicleAssignmentDto>> GetAllVehicleAssignmentsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/vehicleassignments");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<VehicleAssignmentDto>>(json, _jsonOptions) ?? new List<VehicleAssignmentDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting vehicle assignments: {ex.Message}");
                return new List<VehicleAssignmentDto>();
            }
        }

        public async Task<VehicleAssignmentDto?> GetVehicleAssignmentByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/vehicleassignments/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<VehicleAssignmentDto>(json, _jsonOptions);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting vehicle assignment: {ex.Message}");
                return null;
            }
        }

        public async Task<VehicleAssignmentDto?> CreateVehicleAssignmentAsync(CreateVehicleAssignmentDto createDto)
        {
            try
            {
                var json = JsonSerializer.Serialize(createDto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/vehicleassignments", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<VehicleAssignmentDto>(responseJson, _jsonOptions);
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error creating vehicle assignment: {response.StatusCode} - {errorContent}");
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating vehicle assignment: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdateVehicleAssignmentAsync(int id, UpdateVehicleAssignmentDto updateDto)
        {
            try
            {
                var json = JsonSerializer.Serialize(updateDto, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"api/vehicleassignments/{id}", content);
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error updating vehicle assignment: {response.StatusCode} - {errorContent}");
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating vehicle assignment: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteVehicleAssignmentAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/vehicleassignments/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error deleting vehicle assignment: {response.StatusCode} - {errorContent}");
                }
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting vehicle assignment: {ex.Message}");
                return false;
            }
        }

        public async Task<List<VehicleAssignmentDto>> SearchVehicleAssignmentsAsync(string? vehicleNumber = null, string? terminal = null, string? assignedByName = null)
        {
            try
            {
                var queryParams = new List<string>();
                if (!string.IsNullOrEmpty(vehicleNumber))
                    queryParams.Add($"vehicleNumber={Uri.EscapeDataString(vehicleNumber)}");
                if (!string.IsNullOrEmpty(terminal))
                    queryParams.Add($"terminal={Uri.EscapeDataString(terminal)}");
                if (!string.IsNullOrEmpty(assignedByName))
                    queryParams.Add($"assignedByName={Uri.EscapeDataString(assignedByName)}");

                var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
                var response = await _httpClient.GetAsync($"api/vehicleassignments/search{queryString}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<VehicleAssignmentDto>>(json, _jsonOptions) ?? new List<VehicleAssignmentDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching vehicle assignments: {ex.Message}");
                return new List<VehicleAssignmentDto>();
            }
        }
    }
}
