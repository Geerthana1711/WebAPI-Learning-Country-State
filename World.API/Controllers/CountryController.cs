using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using World.API.Data;
using World.API.DTO.Country;
using World.API.Models;
using World.API.Repository.IRepository;


namespace World.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        //private readonly ApplicationDbContext _dbContext;
        private readonly ICountryRepository _countryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CountryController> _logger;

        public CountryController(ICountryRepository countryRepository, IMapper mapper, ILogger<CountryController> logger)
        {
            _countryRepository = countryRepository;
            _mapper = mapper;
            _logger = logger;
        }
        //public CountryController(ApplicationDbContext dbContext, IMapper mapper)
        //{
        //    _dbContext = dbContext;
        //    _mapper = mapper;
        //}

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<ActionResult<IEnumerable<CountryDTO>>> GetAll()
        {
            //var countries = _dbContext.Countries.ToList();
            var countries = await _countryRepository.GetAll();
           

            if (countries == null)
            {
                return NoContent();
            }
            var countriesDto = _mapper.Map<List<CountryDTO>>(countries);
            return Ok(countriesDto);
        }
        //public ActionResult<IEnumerable<Country>> GetAll()
        //{
        //    var countries = _dbContext.Countries.ToList();

        //    if(countries == null || countries.Count == 0)
        //    {
        //        return NoContent();
        //    }
        //    return Ok(countries);
        //}

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<ActionResult<CountryDTO>> GetById(int id)
        {
            //var country = _dbContext.Countries.Find(id);
            //var country = await _countryRepository.GetById(id);
            var country = await _countryRepository.Get(id);
           

            if (country == null)
            {
                _logger.LogError($"Country with id: {id} not found.");
                return NoContent();
            }

            var countriesDto = _mapper.Map<CountryDTO>(country);
            return Ok(countriesDto);
        }
        //public ActionResult<Country> GetById(int id)
        //{
        //    var country = _dbContext.Countries.Find(id);

        //    if(country == null)
        //    {
        //        return NoContent();
        //    }
        //    return Ok(country);
        //}

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]

        public async Task<ActionResult<CreateCountryDTO>> Create([FromBody] CreateCountryDTO countryDto)
        {
            //var result = _dbContext.Countries.AsQueryable().Where(c => c.Name.ToLower() == countryDto.Name.ToLower().Trim()).Any();
            //var result = _countryRepository.IsCountryExists (countryDto.Name);
            var result = _countryRepository.IsRecordExists(x=> x.Name == countryDto.Name);
            if (result)
            {
                return Conflict($"Country with name {countryDto.Name} already exists.");
            }

            //Country country = new Country();
            //country.Name = countryDto.Name;
            //country.ShortName = countryDto.ShortName;
            //country.CountryCode = countryDto.CountryCode;

            var country = _mapper.Map<Country>(countryDto); // Using AutoMapper to map CreateCountryDTO to Country model

            //Country country = new Country()
            //{
            //    Name = countryDto.Name,
            //    ShortName = countryDto.ShortName,
            //    CountryCode = countryDto.CountryCode
            //};
            await _countryRepository.Create(country);
            //_dbContext.Countries.Add(country);
            //_dbContext.SaveChanges();
            //return Ok(country);
            return CreatedAtAction("GetById", new { id = country.ID },country);
        }
        //public ActionResult<Country> Create([FromBody]Country country)
        //{
        //    var result = _dbContext.Countries.AsQueryable().Where(c => c.Name.ToLower() == country.Name.ToLower().Trim()).Any();

        //    if(result)
        //    {
        //        return Conflict($"Country with name {country.Name} already exists.");
        //    }

        //    _dbContext.Countries.Add(country);
        //    _dbContext.SaveChanges();
        //    //return Ok(country);
        //    return CreatedAtAction("GetById",new {id =  country.ID});
        //}

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<Country>> Update(int id, [FromBody] UpdateCountryDTO countryDto)
        {
            if (id != countryDto.ID && countryDto == null)
            {
                return BadRequest("Country ID mismatch.");
            }

                        
            var country = _mapper.Map<Country>(countryDto);

            await _countryRepository.Update(country);
            //_dbContext.Countries.Update(country);
            //_dbContext.SaveChanges();
            return NoContent();
        }
        //public ActionResult<Country> Update(int id,[FromBody]Country country)
        //{
        //    if(id != country.ID && country == null)
        //    {
        //        return BadRequest("Country ID mismatch.");
        //    }

        //    var existingCountry = _dbContext.Countries.Find(id);

        //    if(existingCountry == null)
        //    {
        //        return NotFound();
        //    }
        //    existingCountry.Name = country.Name;
        //    existingCountry.ShortName = country.ShortName;
        //    existingCountry.CountryCode = country.CountryCode;

        //    _dbContext.Countries.Update(existingCountry);
        //    _dbContext.SaveChanges();
        //    return NoContent();
        //}

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> DeleteById(int id)
        {
            if(id <= 0)
            {
                return BadRequest();
            }

            //var country = _dbContext.Countries.Find(id);

            //var country = await _countryRepository.GetById(id);
            var country = await _countryRepository.Get(id);

            if (country == null)
            {
                return NotFound();
            }
            await _countryRepository.Delete(country); 
            //_dbContext.Countries.Remove(country);
            //_dbContext.SaveChanges();
            return NoContent();
        }
    }
}
