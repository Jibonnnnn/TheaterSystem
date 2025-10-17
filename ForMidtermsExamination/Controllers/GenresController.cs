using ForMidtermsExamination.Entities;
using ForMidtermsExamination.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace ForMidtermsExamination.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IGenresRepository _genresRepository;

        //For LifeCycleServices
        private readonly TransientService _transientService1;
        private readonly TransientService _transientService2;
        private readonly ScopedService _scopedService1;
        private readonly ScopedService _scopedService2;
        private readonly SingletonService _singletonService;
        public GenresController(IGenresRepository genresRepository, TransientService transientService1, 
                                TransientService transientService2, ScopedService scopedService1, 
                                ScopedService scopedService2, SingletonService singletonService)
        {
            _genresRepository = genresRepository;
            _transientService1 = transientService1;
            _transientService2 = transientService2;
            _scopedService1 = scopedService1;
            _scopedService2 = scopedService2;
            _singletonService = singletonService;
        }

        [HttpGet("for-lifecycle-services")]
        public IActionResult GetLifecycleServices()
        {
            return Ok(new
            {
                Transients = new
                {
                    transientService1 = _transientService1.GetId(),
                    transientService2 = _transientService2.GetId()
                },

                Scopeds = new
                {
                    scopedService1 = _scopedService1.GetId(),
                    scopedService2 = _scopedService2.GetId()
                },

                Singleton = new
                {
                    singletonService = _singletonService.GetId()
                }
            });
        }

        [HttpGet("all-genres")]
        public List<Genres> Get()
        {
            var genres = _genresRepository.GetAllGenres();
            return genres;
        }

        [HttpGet("{id}")]
        [OutputCache]
        public async Task<ActionResult<Genres>> Get(int id)
        {
            var genre = await _genresRepository.GetGenreByIdAsync(id);
            
            if (genre is null)
            {
                return NotFound();
            }
            return Ok(genre);
        }

        [HttpPost]
        public ActionResult<Genres> Post([FromBody] Genres genres)
        {
            var genreWithSameName = _genresRepository.GetByName(genres.Name);

            if (genreWithSameName is not null)
            {
                return BadRequest($" The genre with the name {genres.Name} already exists.");
            }

            _genresRepository.AddGenre(genres);
            return CreatedAtAction(nameof(Get), new { id = genres.Id }, genres);
        }
    }
}
