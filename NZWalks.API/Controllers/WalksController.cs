using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;
using NZWalks.API.Repositories;
using NZWalks.API.Models.DTO;
using NZWalks.API.CustomActionFilters;
using System.Net;
namespace NZWalks.API.Controllers
{
    // /api/  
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
        //CREATE WALK
        //POST: https://localhost:7191/api/walks
        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> CreateAsync([FromBody] AddWalkRequestDTO addWalkRequestDTO)
        {
            
            //Map add request DTO to  walk Domain Model
            var walkDomainModel = mapper.Map<Walk>(addWalkRequestDTO);
            await walkRepository.CreateAsync(walkDomainModel);

            //map walk Domain Model to walk DTO
            var walkDTO = mapper.Map<WalkDTO>(walkDomainModel);
            return Ok(walkDTO);

        }

        //GET ALL WALKS
        //GET: api/walks?filterOn=Name&filterQuery=Track&sortBy=Name&isAscending=true&pageNumber=1&pageSize=10
        [HttpGet]

        public async Task<IActionResult> GetAll([FromQuery] string? filterOn, [FromQuery] string? filterQuery,
            [FromQuery] string? sortBy, [FromQuery] bool? isAscending,
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize= 1000)
        {
           

                var walksDomainModel = await walkRepository.GetAllAsync(filterOn, filterQuery, sortBy, isAscending ?? true, pageNumber, pageSize);

                var walksDTO = mapper.Map<List<WalkDTO>>(walksDomainModel);

                return Ok(walksDTO);
           
        }

        //Get walk by id
        //GET: https://localhost:7191/api/walks/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var walksDomainModel = await walkRepository.GetByIdAsync(id);
            if (walksDomainModel == null)
            {
                return NotFound();
            }
            //Map walk Domain Model to walk DTO

            return Ok(mapper.Map<WalkDTO>(walksDomainModel));
        }

        //Update Walk By Id
        //PUT: https://localhost:7191/api/walks/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateWalkRequestDTO updateWalkRequestDTO)
        {
            
            //Map update request DTO to  walk Domain Model
            var walkDomainModel = mapper.Map<Walk>(updateWalkRequestDTO);
            var updatedWalkDomainModel = await walkRepository.UpdateByIdAsync(id, walkDomainModel);
            if (updatedWalkDomainModel == null)
            {
                return NotFound();
            }
            //map walk Domain Model to walk DTO
            var walkDTO = mapper.Map<WalkDTO>(updatedWalkDomainModel);

            walkDomainModel = await walkRepository.UpdateByIdAsync(id, walkDomainModel);
            if (walkDomainModel == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<WalkDTO>(walkDomainModel));

        }

        //Delete Walk By Id
        //DELETE: https://localhost:7191/api/walks/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var walkDomainModel = await walkRepository.GetByIdAsync(id);
            if (walkDomainModel == null)
            {
                return NotFound();
            }
            //Delete the walk
            var deletedWalkDomainModel = await walkRepository.DeleteByIdAsync(id);
            if (deletedWalkDomainModel == null)
            {
                return NotFound();
            }
            //map walk Domain Model to walk DTO
            var walkDTO = mapper.Map<WalkDTO>(deletedWalkDomainModel);
            return Ok(walkDTO);
        }
    }
}