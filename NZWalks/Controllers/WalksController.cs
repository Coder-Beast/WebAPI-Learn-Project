using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.CustomActionFilters;
using NZWalks.Models.Domains;
using NZWalks.Models.DTOs;
using NZWalks.Repositories;

namespace NZWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalksController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IWalkRepository walkRepository;

        public WalksController(IMapper mapper, IWalkRepository walkRepository)
        {
            this.mapper = mapper;
            this.walkRepository = walkRepository;
        }





        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var walksDomain = await walkRepository.GetAllAsync();
            var walkDto = mapper.Map<List<WalkDto>>(walksDomain);

            return Ok(walkDto);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walkDomain = await walkRepository.GetByIdAsync(id);

            // if not found
            if (walkDomain == null) return NotFound();
            //DTO -> Domain
            var walkDto = mapper.Map<WalkDto>(walkDomain);

            return Ok(walkDto);

        }
        // CREATE Walk
        //POST
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddWalkRequestDto addWalkRequestDto)
        {

            //DTO -> Domain
            var walkDomain = mapper.Map<Walk>(addWalkRequestDto);
            await walkRepository.CreateAsync(walkDomain);

            return Ok(mapper.Map<WalkDto>(walkDomain));
        }

        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, UpdateWalkRequestDto updateWalkRequestDto)
        {

            var walkDomain = mapper.Map<Walk>(updateWalkRequestDto);
            var updatedWalkDomain = await walkRepository.UpdateAsync(id, walkDomain);

            if (updatedWalkDomain == null) return NotFound();

            var returnWalkDto = mapper.Map<WalkDto>(updatedWalkDomain);

            return Ok(returnWalkDto);

        }
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var walkDomainModel = await walkRepository.DeleteAsync(id);
            if (walkDomainModel == null)
                return NotFound();


            var walkDto = mapper.Map<WalkDto>(walkDomainModel);
            return Ok(walkDto);
        }
    }
}
