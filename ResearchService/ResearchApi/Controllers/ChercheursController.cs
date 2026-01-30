using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChercheursController : ControllerBase
    {
        private readonly IChercheurService _service;
        private readonly ILogger<ChercheursController> _logger;

        public ChercheursController(IChercheurService service, ILogger<ChercheursController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all chercheurs
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Chercheur>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Chercheur>>> GetAll()
        {
            try
            {
                var chercheurs = await _service.GetAllAsync();
                return Ok(chercheurs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chercheurs");
                return StatusCode(500, "An error occurred while retrieving chercheurs");
            }
        }

        /// <summary>
        /// Get chercheur by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Chercheur), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Chercheur>> GetById(long id)
        {
            try
            {
                var chercheur = await _service.GetByIdAsync(id);
                if (chercheur == null)
                {
                    return NotFound($"Chercheur with ID {id} not found");
                }
                return Ok(chercheur);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving chercheur with ID {ChercheurId}", id);
                return StatusCode(500, "An error occurred while retrieving the chercheur");
            }
        }

        /// <summary>
        /// Get publications of a chercheur (from Publications service).
        /// NOTE: This is a simple cross-service SELECT (no join/DTO aggregation).
        /// </summary>
        [HttpGet("{id}/publications")]
        [ProducesResponseType(typeof(IEnumerable<PublicationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<PublicationDto>>> GetPublications(long id, [FromServices] IPublicationService publicationService)
        {
            try
            {
                var chercheur = await _service.GetByIdAsync(id);
                if (chercheur == null)
                {
                    return NotFound($"Chercheur with ID {id} not found");
                }

                var publications = await publicationService.GetByChercheurIdAsync(id);
                return Ok(publications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving publications for chercheur ID {ChercheurId}", id);
                return StatusCode(500, "An error occurred while retrieving publications");
            }
        }

        /// <summary>
        /// Create a new chercheur
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(Chercheur), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Chercheur>> Create([FromBody] Chercheur chercheur)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var created = await _service.CreateAsync(chercheur);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating chercheur");
                return StatusCode(500, "An error occurred while creating the chercheur");
            }
        }

        /// <summary>
        /// Update an existing chercheur
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Chercheur), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Chercheur>> Update(long id, [FromBody] Chercheur chercheur)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var updated = await _service.UpdateAsync(id, chercheur);
                if (updated == null)
                {
                    return NotFound($"Chercheur with ID {id} not found");
                }
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating chercheur with ID {ChercheurId}", id);
                return StatusCode(500, "An error occurred while updating the chercheur");
            }
        }

        /// <summary>
        /// Delete a chercheur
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
                    return NotFound($"Chercheur with ID {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting chercheur with ID {ChercheurId}", id);
                return StatusCode(500, "An error occurred while deleting the chercheur");
            }
        }
    }
}
