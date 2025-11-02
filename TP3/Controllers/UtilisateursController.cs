using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP3.Models.DataManager;
using TP3.Models.EntityFramework;
using TP3.Models.Repository;
using TP3.Models.DTO; // ajout

namespace TP3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UtilisateursController : ControllerBase
    {
        // private readonly dataRepository dataRepository;
        //private readonly SeriesDbContext _context;
        private readonly IDataRepository<Utilisateur> dataRepository;
        public UtilisateursController(IDataRepository<Utilisateur> dataRepo)
        {
            dataRepository = dataRepo;
        }

        // GET: api/Utilisateurs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Utilisateur>>>
            GetUtilisateurs()
        {
            return dataRepository.GetAll();
        }

        // GET: api/Utilisateurs/5
        [HttpGet]
        [Route("[action]/{id}")]
        [ActionName("GetById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Utilisateur>> GetUtilisateurById(int id)
        {
            var utilisateur = dataRepository.GetById(id);
            // var utilisateur = await _context.Utilisateurs.FindAsync(id);

            if (utilisateur == null)
            {
                return NotFound();
            }

            return utilisateur;
        }

        // GET: api/Utilisateurs/toto@titi.fr
        [HttpGet]
        [Route("[action]/{email}")]
        [ActionName("GetByEmail")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Utilisateur>> GetUtilisateurByEmail(
            string email)
        {
            // Passage à la version asynchrone du repository
            var utilisateur = await dataRepository.GetByStringAsync(email);

            if (utilisateur == null)
            {
                return NotFound();
            }

            return utilisateur;
        }

        // PUT: api/Utilisateurs/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> PutUtilisateur(int id,
            Utilisateur utilisateur)
        {
            if (id != utilisateur.UtilisateurId)
            {
                return BadRequest();
            }

            var userToUpdate = dataRepository.GetById(id);

            if (userToUpdate == null)
            {
                return NotFound();
            }
            else
            {
                dataRepository.Update(userToUpdate.Value, utilisateur);
                return NoContent();
            }
        }

        // POST: api/Utilisateurs
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Utilisateur>> PostUtilisateur(
            Utilisateur utilisateur)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            dataRepository.Add(utilisateur);

            return CreatedAtAction("GetById",
                new { id = utilisateur.UtilisateurId },
                utilisateur); // GetById : nom de l’action
        }

        // DELETE: api/Utilisateurs/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteUtilisateur(int id)
        {
            var utilisateur = dataRepository.GetById(id);
            if (utilisateur == null)
            {
                return NotFound();
            }

            dataRepository.Delete(utilisateur.Value);
            return NoContent();
        }

        // GET: api/Utilisateurs/dto
        [HttpGet("dto")]
        public async Task<ActionResult<IEnumerable<UtilisateurDTO>>> GetUtilisateursDto()
        {
            if (dataRepository is UtilisateurManager mgr)
            {
                var dtos = await mgr.GetAllDtoAsync();
                return Ok(dtos);
            }
            return StatusCode(StatusCodes.Status500InternalServerError, "Manager incompatible pour DTO");
        }

        // GET: api/Utilisateurs/notations/dto
        [HttpGet("notations/dto")]
        public async Task<ActionResult<IEnumerable<NotationDTO>>> GetNotationsDto()
        {
            if (dataRepository is UtilisateurManager mgr)
            {
                var dtos = await mgr.GetAllNotationsDtoAsync();
                return Ok(dtos);
            }
            return StatusCode(StatusCodes.Status500InternalServerError, "Manager incompatible pour DTO");
        }

        // private bool UtilisateurExists(int id)
        // {
        //     return _context.Utilisateurs.Any(e => e.UtilisateurId == id);
        // }
    }
}
