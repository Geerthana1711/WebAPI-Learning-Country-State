using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Metrics;
using World.API.DTO.Country;
using World.API.DTO.State;
using World.API.Models;
using World.API.Repository.IRepository;

namespace World.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateRepository _stateRepository;

        private readonly IMapper _mapper;
        public StateController(IStateRepository stateRepository, IMapper mapper)
        {
            _stateRepository = stateRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public  async Task<ActionResult<IEnumerable<StateDTO>>> GetAll()
        {
            var states = await _stateRepository.GetAll();
            var statesDto = _mapper.Map<List<StateDTO>>(states);
            if (states == null || states.Count == 0)
            {
                return NoContent();
            }
            return Ok(statesDto);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<StateDTO>> GetById(int id)
        {
           //var state = await _stateRepository.GetById(id);
            var state = await _stateRepository.Get(id);
            var stateDto = _mapper.Map<StateDTO>(state);
            if (state == null)
            {
                return NoContent();
            }
            return Ok(stateDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreateStateDTO>> Create([FromBody] CreateStateDTO stateDto)
        {
            //var result = _stateRepository.IsStateExists(stateDto.Name);
            var result = _stateRepository.IsRecordExists(x=> x.Name == stateDto.Name);
            if (result)
            {
               return Conflict($"{stateDto.Name} already exists");
            }

            var state = _mapper.Map<State>(stateDto);
            await _stateRepository.Create(state);
            return CreatedAtAction("GetById", new { id = state.Id }, state);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<ActionResult<UpdateStateDTO>> Update (int id, [FromBody] UpdateStateDTO stateDto)
        {
            if(id != stateDto.Id && stateDto == null)
            {
                return BadRequest("State ID mismatch");
            }
            var state = _mapper.Map<State>(stateDto);
            await _stateRepository.Update(state);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            //var state = await _stateRepository.GetById(id);
            var state = await _stateRepository.Get(id);

            if (state == null)
            {
                return NotFound();
            }

            await _stateRepository.Delete(state);
            return NoContent();
        }

    }
}
