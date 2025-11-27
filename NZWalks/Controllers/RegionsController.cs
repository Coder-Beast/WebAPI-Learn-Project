using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.CustomActionFilters;
using NZWalks.Data;
using NZWalks.Models.Domains;
using NZWalks.Models.DTOs;
using NZWalks.Repositories;

namespace NZWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly IMapper mapper;

        public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository, IMapper Mapper)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            mapper = Mapper;
        }

        public NZWalksDbContext dbContext { get; }
        public IRegionRepository regionRepository { get; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var regionDomains = await regionRepository.GetAllRegionsAsync();
            //DTO setting
            var regionDtos = mapper.Map<List<RegionDto>>(regionDomains);
            return Ok(regionDtos);
        }
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var regionDomain = await regionRepository.GetRegionAsync(id);



            if (regionDomain == null)
            {
                return NotFound();
            }

            // map region domain model to DTO
            var regionDto = mapper.Map<RegionDto>(regionDomain);

            return Ok(regionDto);
        }



        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {
            if (!ModelState.IsValid) return BadRequest();
            //convert Dto to domain model
            var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);
            //Add entry to database
            regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);
            // Convert domain model back to dto for returning to client

            var regionDto = mapper.Map<RegionDto>(regionDomainModel);

            return CreatedAtAction(nameof(GetById), new { id = regionDto.Id }, regionDto);







        }




        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {


            var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);


            regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);
            if (regionDomainModel == null)
            {
                return NotFound();
            }




            var regionDto = mapper.Map<RegionDto>(regionDomainModel);


            return Ok(regionDto);
        }


        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var regionDomainModel = await regionRepository.DeleteAsync(id);
            if (regionDomainModel == null)
                return NotFound();


            var regionDto = mapper.Map<RegionDto>(regionDomainModel);
            return Ok(regionDto);
        }
    }
}
