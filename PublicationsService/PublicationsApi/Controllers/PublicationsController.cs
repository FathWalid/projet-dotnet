using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Services;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicationsController : ControllerBase
    {
        private readonly IPublicationService _service;
        private readonly ILogger<PublicationsController> _logger;

        public PublicationsController(IPublicationService service, ILogger<PublicationsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all publications (includes Articles, Chapters, and Communications)
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Publication>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Publication>>> GetAll()
        {
            try
            {
                var publications = await _service.GetAllAsync();
                return Ok(publications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving publications");
                return StatusCode(500, "An error occurred while retrieving publications");
            }
        }

        /// <summary>
        /// Get publications by researcher ID
        /// </summary>
        [HttpGet("researcher/{researcherId}")]
        [ProducesResponseType(typeof(IEnumerable<Publication>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Publication>>> GetByResearcherId(long researcherId)
        {
            try
            {
                var publications = await _service.GetByChercheurIdAsync(researcherId);
                return Ok(publications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving publications for researcher {ResearcherId}", researcherId);
                return StatusCode(500, "An error occurred while retrieving publications");
            }
        }

        /// <summary>
        /// Get publication by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Publication), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Publication>> GetById(long id)
        {
            try
            {
                var publication = await _service.GetByIdAsync(id);
                if (publication == null)
                {
                    return NotFound($"Publication with ID {id} not found");
                }
                return Ok(publication);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving publication with ID {PublicationId}", id);
                return StatusCode(500, "An error occurred while retrieving the publication");
            }
        }

        /// <summary>
        /// Get publication with chercheur (from WebApplication1) - JOIN between services
        /// </summary>
        [HttpGet("{id}/chercheur")]
        [ProducesResponseType(typeof(Publication), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Publication>> GetWithChercheur(long id)
        {
            try
            {
                var publication = await _service.GetWithChercheurAsync(id);
                if (publication == null)
                {
                    return NotFound($"Publication with ID {id} not found");
                }
                return Ok(publication);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving publication with chercheur for ID {PublicationId}", id);
                return StatusCode(500, "An error occurred while retrieving the publication");
            }
        }

        /// <summary>
        /// Create a new publication
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Publication), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Publication>> Create([FromBody] Publication publication)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(publication);
                _logger.LogInformation("Publication created with ID {PublicationId}", created.Id);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating publication");
                return StatusCode(500, "An error occurred while creating the publication");
            }
        }

        /// <summary>
        /// Update an existing publication
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(long id, [FromBody] Publication publication)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != publication.Id)
            {
                return BadRequest("ID mismatch");
            }

            try
            {
                var updated = await _service.UpdateAsync(id, publication);
                if (updated == null)
                {
                    return NotFound($"Publication with ID {id} not found");
                }
                _logger.LogInformation("Publication with ID {PublicationId} updated", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating publication with ID {PublicationId}", id);
                return StatusCode(500, "An error occurred while updating the publication");
            }
        }

        /// <summary>
        /// Delete a publication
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
                    return NotFound($"Publication with ID {id} not found");
                }
                _logger.LogInformation("Publication with ID {PublicationId} deleted", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting publication with ID {PublicationId}", id);
                return StatusCode(500, "An error occurred while deleting the publication");
            }
        }
    }
}
