using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommunicationsController : ControllerBase
    {
        private readonly ICommunicationService _service;
        private readonly ILogger<CommunicationsController> _logger;

        public CommunicationsController(ICommunicationService service, ILogger<CommunicationsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all communications
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Communication>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Communication>>> GetAll()
        {
            try
            {
                var communications = await _service.GetAllAsync();
                return Ok(communications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving communications");
                return StatusCode(500, "An error occurred while retrieving communications");
            }
        }

        /// <summary>
        /// Get communication by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Communication), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Communication>> GetById(long id)
        {
            try
            {
                var communication = await _service.GetByIdAsync(id);
                if (communication == null)
                {
                    return NotFound($"Communication with ID {id} not found");
                }
                return Ok(communication);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving communication with ID {CommunicationId}", id);
                return StatusCode(500, "An error occurred while retrieving the communication");
            }
        }

        /// <summary>
        /// Create a new communication
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Communication), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Communication>> Create([FromBody] Communication communication)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(communication);
                _logger.LogInformation("Communication created with ID {CommunicationId}", created.Id);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating communication");
                return StatusCode(500, "An error occurred while creating the communication");
            }
        }

        /// <summary>
        /// Update an existing communication
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(long id, [FromBody] Communication communication)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != communication.Id)
            {
                return BadRequest("ID mismatch");
            }

            try
            {
                var updated = await _service.UpdateAsync(id, communication);
                if (updated == null)
                {
                    return NotFound($"Communication with ID {id} not found");
                }
                _logger.LogInformation("Communication with ID {CommunicationId} updated", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating communication with ID {CommunicationId}", id);
                return StatusCode(500, "An error occurred while updating the communication");
            }
        }

        /// <summary>
        /// Delete a communication
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (!deleted)
                {
                    return NotFound($"Communication with ID {id} not found");
                }
                _logger.LogInformation("Communication with ID {CommunicationId} deleted", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting communication with ID {CommunicationId}", id);
                return StatusCode(500, "An error occurred while deleting the communication");
            }
        }
    }
}
