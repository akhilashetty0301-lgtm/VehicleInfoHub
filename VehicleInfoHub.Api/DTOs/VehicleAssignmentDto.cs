using System.ComponentModel.DataAnnotations;

namespace VehicleInfoHub.Api.DTOs
{
    public class VehicleAssignmentDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vehicle Number is required")]
        [StringLength(50, ErrorMessage = "Vehicle Number cannot exceed 50 characters")]
        public string VehicleNumber { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Terminal cannot exceed 50 characters")]
        public string? Terminal { get; set; }

        [StringLength(50, ErrorMessage = "Location Number cannot exceed 50 characters")]
        public string? LocationNumber { get; set; }

        [StringLength(50, ErrorMessage = "FOB Number cannot exceed 50 characters")]
        public string? FobNumber { get; set; }

        [StringLength(50, ErrorMessage = "Data Key cannot exceed 50 characters")]
        public string? DataKey { get; set; }

        [StringLength(50, ErrorMessage = "Seal Number cannot exceed 50 characters")]
        public string? SealNumber { get; set; }

        [StringLength(100, ErrorMessage = "Assigned By Name cannot exceed 100 characters")]
        public string? AssignedByName { get; set; }

        [StringLength(20, ErrorMessage = "Assigned By PNumber cannot exceed 20 characters")]
        public string? AssignedByPNumber { get; set; }

        public DateTime DateAssigned { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class CreateVehicleAssignmentDto
    {
        [Required(ErrorMessage = "Vehicle Number is required")]
        [StringLength(50, ErrorMessage = "Vehicle Number cannot exceed 50 characters")]
        public string VehicleNumber { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Terminal cannot exceed 50 characters")]
        public string? Terminal { get; set; }

        [StringLength(50, ErrorMessage = "Location Number cannot exceed 50 characters")]
        public string? LocationNumber { get; set; }

        [StringLength(50, ErrorMessage = "FOB Number cannot exceed 50 characters")]
        public string? FobNumber { get; set; }

        [StringLength(50, ErrorMessage = "DataKey cannot exceed 50 characters")]
        public string? DataKey { get; set; }

        [StringLength(50, ErrorMessage = "Seal Number cannot exceed 50 characters")]
        public string? SealNumber { get; set; }

        [StringLength(100, ErrorMessage = "Assigned By Name cannot exceed 100 characters")]
        public string? AssignedByName { get; set; }

        [StringLength(20, ErrorMessage = "Assigned By PNumber exceed 20 characters")]
        public string? AssignedByPNumber { get; set; }
    }

    public class UpdateVehicleAssignmentDto
    {
        [Required(ErrorMessage = "Vehicle Number is required")]
        [StringLength(50, ErrorMessage = "Vehicle Number cannot exceed 50 characters")]
        public string VehicleNumber { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Terminal cannot exceed 50 characters")]
        public string? Terminal { get; set; }

        [StringLength(50, ErrorMessage = "Location Number cannot exceed 50 characters")]
        public string? LocationNumber { get; set; }

        [StringLength(50, ErrorMessage = "FOB Number cannot exceed 50 characters")]
        public string? FOBNumber { get; set; }

        [StringLength(50, ErrorMessage = "DataKey cannot exceed 50 characters")]
        public string? DataKey { get; set; }

        [StringLength(50, ErrorMessage = "Seal Number cannot exceed 50 characters")]
        public string? SealNumber { get; set; }

        [StringLength(100, ErrorMessage = "Assigned By Name cannot exceed 100 characters")]
        public string? AssignedByName { get; set; }

        [StringLength(20, ErrorMessage = "Assigned By PNumber cannot exceed 20 characters")]
        public string? AssignedByPNumber { get; set; }
    }
}
