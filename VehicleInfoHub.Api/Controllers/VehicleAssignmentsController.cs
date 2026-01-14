using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleInfoHub.Api.Data;
using VehicleInfoHub.Api.DTOs;
using VehicleInfoHub.Api.Models;

namespace VehicleInfoHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehicleAssignmentsController : ControllerBase
    {
        private readonly VehicleInfoHubContext _context;
        private readonly ILogger<VehicleAssignmentsController> _logger;

        public VehicleAssignmentsController(VehicleInfoHubContext context, ILogger<VehicleAssignmentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/VehicleAssignments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleAssignmentDto>>> GetVehicleAssignments()
        {
            try
            {
                var vehicleAssignments = await _context.VehicleAssignments
                    .Where(v => !v.IsDeleted)
                    .OrderBy(v => v.VehicleNumber)
                    .Select(v => new VehicleAssignmentDto
                    {
                        Id = v.Id,
                        VehicleNumber = v.VehicleNumber,
                        Terminal = v.Terminal,
                        LocationNumber = v.LocationNumber,
                        FobNumber = v.FobNumber,
                        DataKey = v.DataKey,
                        SealNumber = v.SealNumber,
                        AssignedByName = v.AssignedByName,
                        AssignedByPNumber = v.AssignedByPNumber,
                        DateAssigned = v.DateAssigned,
                        DateUpdated = v.DateUpdated,
                        IsDeleted = v.IsDeleted
                    })
                    .ToListAsync();

                return Ok(vehicleAssignments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving vehicle assignments");
                return StatusCode(500, "An error occurred while retrieving vehicle assignments");
            }
        }

        // GET: api/VehicleAssignments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleAssignmentDto>> GetVehicleAssignment(int id)
        {
            try
            {
                var vehicleAssignment = await _context.VehicleAssignments
                    .Where(v => v.Id == id && !v.IsDeleted)
                    .Select(v => new VehicleAssignmentDto
                    {
                        Id = v.Id,
                        VehicleNumber = v.VehicleNumber,
                        Terminal = v.Terminal,
                        LocationNumber = v.LocationNumber,
                        FobNumber = v.FobNumber,
                        DataKey = v.DataKey,
                        SealNumber = v.SealNumber,
                        AssignedByName = v.AssignedByName,
                        AssignedByPNumber = v.AssignedByPNumber,
                        DateAssigned = v.DateAssigned,
                        DateUpdated = v.DateUpdated,
                        IsDeleted = v.IsDeleted
                    })
                    .FirstOrDefaultAsync();

                if (vehicleAssignment == null)
                {
                    return NotFound($"Vehicle assignment with ID {id} not found");
                }

                return Ok(vehicleAssignment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving vehicle assignment with ID {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the vehicle assignment");
            }
        }

        // POST: api/VehicleAssignments
        [HttpPost]
        public async Task<ActionResult<VehicleAssignmentDto>> CreateVehicleAssignment(CreateVehicleAssignmentDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if vehicle number already exists
                var existingVehicle = await _context.VehicleAssignments
                    .AnyAsync(v => v.VehicleNumber == createDto.VehicleNumber && !v.IsDeleted);

                if (existingVehicle)
                {
                    return Conflict($"Vehicle with number {createDto.VehicleNumber} already exists");
                }

                var vehicleAssignment = new VehicleAssignment
                {
                    VehicleNumber = createDto.VehicleNumber,
                    Terminal = createDto.Terminal,
                    LocationNumber = createDto.LocationNumber,
                    FobNumber = createDto.FobNumber,
                    DataKey = createDto.DataKey,
                    SealNumber = createDto.SealNumber,
                    AssignedByName = createDto.AssignedByName,
                    AssignedByPNumber = createDto.AssignedByPNumber,
                    DateAssigned = DateTime.Now,
                    DateUpdated = DateTime.Now,
                    IsDeleted = false
                };

                _context.VehicleAssignments.Add(vehicleAssignment);
                await _context.SaveChangesAsync();

                var resultDto = new VehicleAssignmentDto
                {
                    Id = vehicleAssignment.Id,
                    VehicleNumber = vehicleAssignment.VehicleNumber,
                    Terminal = vehicleAssignment.Terminal,
                    LocationNumber = vehicleAssignment.LocationNumber,
                    FobNumber = vehicleAssignment.FobNumber,
                    DataKey = vehicleAssignment.DataKey,
                    SealNumber = vehicleAssignment.SealNumber,
                    AssignedByName = vehicleAssignment.AssignedByName,
                    AssignedByPNumber = vehicleAssignment.AssignedByPNumber,
                    DateAssigned = vehicleAssignment.DateAssigned,
                    DateUpdated = vehicleAssignment.DateUpdated,
                    IsDeleted = vehicleAssignment.IsDeleted
                };

                return CreatedAtAction(nameof(GetVehicleAssignment), new { id = vehicleAssignment.Id }, resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating vehicle assignment");
                return StatusCode(500, "An error occurred while creating the vehicle assignment");
            }
        }

        // PUT: api/VehicleAssignments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVehicleAssignment(int id, UpdateVehicleAssignmentDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var vehicleAssignment = await _context.VehicleAssignments
                    .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted);

                if (vehicleAssignment == null)
                {
                    return NotFound($"Vehicle assignment with ID {id} not found");
                }

                // Check if vehicle number already exists for a different record
                var existingVehicle = await _context.VehicleAssignments
                    .AnyAsync(v => v.VehicleNumber == updateDto.VehicleNumber && v.Id != id && !v.IsDeleted);

                if (existingVehicle)
                {
                    return Conflict($"Vehicle with number {updateDto.VehicleNumber} already exists");
                }

                // Update the entity
                vehicleAssignment.VehicleNumber = updateDto.VehicleNumber;
                vehicleAssignment.Terminal = updateDto.Terminal;
                vehicleAssignment.LocationNumber = updateDto.LocationNumber;
                vehicleAssignment.FobNumber = updateDto.FOBNumber;
                vehicleAssignment.DataKey = updateDto.DataKey;
                vehicleAssignment.SealNumber = updateDto.SealNumber;
                vehicleAssignment.AssignedByName = updateDto.AssignedByName;
                vehicleAssignment.AssignedByPNumber = updateDto.AssignedByPNumber;
                vehicleAssignment.DateUpdated = DateTime.Now;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating vehicle assignment with ID {Id}", id);
                return StatusCode(500, "An error occurred while updating the vehicle assignment");
            }
        }

        // DELETE: api/VehicleAssignments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehicleAssignment(int id)
        {
            try
            {
                var vehicleAssignment = await _context.VehicleAssignments
                    .FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted);

                if (vehicleAssignment == null)
                {
                    return NotFound($"Vehicle assignment with ID {id} not found");
                }

                // Soft delete
                vehicleAssignment.IsDeleted = true;
                vehicleAssignment.DateUpdated = DateTime.Now;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vehicle assignment with ID {Id}", id);
                return StatusCode(500, "An error occurred while deleting the vehicle assignment");
            }
        }

        // GET: api/VehicleAssignments/search?vehicleNumber=VH001
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<VehicleAssignmentDto>>> SearchVehicleAssignments(
            [FromQuery] string? vehicleNumber = null,
            [FromQuery] string? terminal = null,
            [FromQuery] string? assignedByName = null)
        {
            try
            {
                var query = _context.VehicleAssignments.Where(v => !v.IsDeleted);

                if (!string.IsNullOrEmpty(vehicleNumber))
                {
                    query = query.Where(v => v.VehicleNumber.Contains(vehicleNumber));
                }

                if (!string.IsNullOrEmpty(terminal))
                {
                    query = query.Where(v => v.Terminal != null && v.Terminal.Contains(terminal));
                }

                if (!string.IsNullOrEmpty(assignedByName))
                {
                    query = query.Where(v => v.AssignedByName != null && v.AssignedByName.Contains(assignedByName));
                }

                var vehicleAssignments = await query
                    .OrderBy(v => v.VehicleNumber)
                    .Select(v => new VehicleAssignmentDto
                    {
                        Id = v.Id,
                        VehicleNumber = v.VehicleNumber,
                        Terminal = v.Terminal,
                        LocationNumber = v.LocationNumber,
                        FobNumber = v.FobNumber,
                        DataKey = v.DataKey,
                        SealNumber = v.SealNumber,
                        AssignedByName = v.AssignedByName,
                        AssignedByPNumber = v.AssignedByPNumber,
                        DateAssigned = v.DateAssigned,
                        DateUpdated = v.DateUpdated,
                        IsDeleted = v.IsDeleted
                    })
                    .ToListAsync();

                return Ok(vehicleAssignments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching vehicle assignments");
                return StatusCode(500, "An error occurred while searching vehicle assignments");
            }
        }
    }
}
