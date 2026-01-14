using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VehicleInfoHub.Api.Models
{
    public class VehicleAssignment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string VehicleNumber { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Terminal { get; set; }

        [StringLength(50)]
        public string? LocationNumber { get; set; }

        [StringLength(50)]
        public string? FobNumber { get; set; }

        [StringLength(50)]
        public string? DataKey { get; set; }

        [StringLength(50)]
        public string? SealNumber { get; set; }

        [StringLength(100)]
        public string? AssignedByName { get; set; }

        [StringLength(20)]
        public string? AssignedByPNumber { get; set; }

        [Required]
        public DateTime DateAssigned { get; set; } = DateTime.Now;

        [Required]
        public DateTime DateUpdated { get; set; } = DateTime.Now;

        [Required]
        public bool IsDeleted { get; set; } = false;
    }
}
