using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Repositories;
using NZWalks.API.Models.DTO;
using AutoMapper;
using NZWalks.API.CustomActionFilters;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
    //GET : https://localhost:7191/api/regions
    [Route("api/regions")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository,
            IMapper mapper, ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        // GET ALL VISIBLE REGIONS (For Public/Readers)
        // GET: https://localhost:7191/api/regions
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            logger.LogInformation("Get All Regions Action method was invoked");

            // Get Data from Database - Domain Models
            var regionsDomain = await regionRepository.GetAllAsync();

            // Filter to only return regions that are visible
            var visibleRegions = regionsDomain.Where(r => r.IsVisible).ToList();

            // Converting Domain Models to DTOs
            var regionsDTO = mapper.Map<List<RegionDTO>>(visibleRegions);

            logger.LogInformation($"Finished GetAllRegions request with data {JsonSerializer.Serialize(visibleRegions)}");

            return Ok(regionsDTO);
        }

        // GET SUPER SET REGIONS (For Writers and Admins)
        // GET: https://localhost:7191/api/regions/superset
        [HttpGet]
        [Route("superset")]
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> GetSuperSet()
        {
            logger.LogInformation("Get Super Set Regions Action method was invoked");

            // Returns ALL regions, regardless of visibility status
            var regionsDomain = await regionRepository.GetAllAsync();
            var regionsDTO = mapper.Map<List<RegionDTO>>(regionsDomain);

            logger.LogInformation($"Finished GetSuperSet request with data {JsonSerializer.Serialize(regionsDomain)}");

            return Ok(regionsDTO);
        }

        // GET REGION BY ID
        // GET: https://localhost:7191/api/regions/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            if (ModelState.IsValid)
            {
                var regionDomain = await regionRepository.GetByIdAsync(id);
                if (regionDomain == null)
                {
                    return NotFound();
                }

                // Map/Convert Region Domain Model to Region DTO
                var regionDTO = mapper.Map<RegionDTO>(regionDomain);
                return Ok(regionDTO);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        // POST TO CREATE A NEW REGION (Admins Only)
        // POST: https://localhost:7191/api/regions
        [HttpPost]
        [ValidateModel]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDTO addRegionRequestDTO)
        {
            // CONVERT DTO to Domain Model
            var regionDomainModel = mapper.Map<Region>(addRegionRequestDTO);

            // USE Domain Model to create a new region in the database
            regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);

            // Map domain model back to DTO
            var regionDTO = mapper.Map<RegionDTO>(regionDomainModel);

            return CreatedAtAction(nameof(GetById), new { id = regionDTO.Id }, regionDTO);
        }

        // UPDATE REGION (Writers and Admins - Also handles Soft Delete/IsVisible toggle)
        // PUT: https://localhost:7191/api/regions/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [ValidateModel]
        [Authorize(Roles = "Writer,Admin")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDTO updateRegionRequestDTO)
        {
            // Map DTO to Domain Model
            var regionDomainModel = mapper.Map<Region>(updateRegionRequestDTO);

            // Check if region exists and update
            regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);
            if (regionDomainModel == null)
            {
                return NotFound();
            }

            // Mapping Domain Model back to DTO
            var regionDTO = mapper.Map<RegionDTO>(regionDomainModel);
            return Ok(regionDTO);
        }

        // DELETE REGION (Admins Only - Hard Delete)
        // DELETE: https://localhost:7191/api/regions/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var regionDomainModel = await regionRepository.DeleteAsync(id);
            if (regionDomainModel == null)
            {
                return NotFound();
            }

            // Map domain model to DTO
            var regionDTO = mapper.Map<RegionDTO>(regionDomainModel);

            return Ok(regionDTO);
        }
    }
}