using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;
using System.Text.Json;

namespace NZWalks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize] // All the endpoints in this controller require authentication by default
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;
        private readonly ILogger<RegionsController> logger;

        public RegionsController(NZWalksDbContext dbContext, 
            IRegionRepository regionRepository,
            IMapper mapper,
            ILogger<RegionsController> logger)
        {
            this.dbContext = dbContext;
            this.regionRepository = regionRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        // GET : GetAllRegions
        // GET: https://localhost:portNumber/api/regions
        [HttpGet]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetAll()
        {
            //logger.LogInformation("GetAllRegions Action Method was invoked");
            //logger.LogWarning("This is a warning log");
            //logger.LogError("This is a error log");

            try
            {
                //throw new Exception("This is a custom exception");
                // Get Data from Database - Domain Models
                //var regionsDomain = await dbContext.Regions.ToListAsync();

                var regionsDomain = await regionRepository.GetAllAsync();

                // Map Domain models to DTOs - Data Transfer Objects
                //var regionDTOs = new List<RegionDTO>();
                //regionsDomain.ForEach((e) => regionDTOs.Add(new RegionDTO
                //{
                //    Id = e.Id,
                //    Name = e.Name,
                //    Code = e.Code,
                //    RegionImageUrl = e.RegionImageUrl
                //}));


                logger.LogInformation($"GetAllRegions Request finished with the data: {JsonSerializer.Serialize(regionsDomain)}");  // Converts Object to JSON format data  

                // Map Domain models to DTOs - Data Transfer Objects using AutoMapper
                var regionDTOs = mapper.Map<List<RegionDTO>>(regionsDomain);

                // Return DTOs
                return Ok(regionDTOs);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw;
            }
        }

        // GET : Get Single Region (Get Region by Id)
        // GET: https://localhost:portNumber/api/regions/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Reader")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            //var region = dbContext.Regions.Find(id);

            // Get Region Domain Model from Database
            var regionDomain = await regionRepository.GetbyIdAsync(id);
            if (regionDomain == null)
            {
                return NotFound();
            }

            // Map/Convert Domain Model to DTO
            //var regionDTO = new RegionDTO
            //{
            //    Id = regionDomain.Id,
            //    Name = regionDomain.Name,
            //    Code = regionDomain.Code,
            //    RegionImageUrl = regionDomain.RegionImageUrl
            //};

            var regionDTO = mapper.Map<RegionDTO>(regionDomain);

            // Return DTO back to client
            return Ok(regionDTO);
        }


        // POST : Add new Region
        // POST: https://localhost:portNumber/api/regions
        [HttpPost]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDTO addRegionRequestDTO)
        {
            

            // Map DTO to Domain Model
            //var regionDomainModel = new Region
            //{
            //    Code = addRegionRequestDTO.Code,
            //    Name = addRegionRequestDTO.Name,
            //    RegionImageUrl = addRegionRequestDTO.RegionImageUrl
            //};

            var regionDomainModel = mapper.Map<Region>(addRegionRequestDTO);

            // Use Domain Model to create a new Region
            regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);

            // Map Domain Model back to DTO
            //var regionDTO = new RegionDTO
            //{
            //    Id = regionDomainModel.Id,
            //    Code = regionDomainModel.Code,
            //    Name = regionDomainModel.Name,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //};

            var regionDTO = mapper.Map<RegionDTO>(regionDomainModel);

            // Return the DTO back to client
            return CreatedAtAction(nameof(GetById), new { id = regionDTO.Id }, regionDTO);
        }


        // PUT : Update Region
        // PUT: https://localhost:portNumber/api/regions/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        //[Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateRegion([FromRoute] Guid id, 
            [FromBody] UpdateRegionRequestDTO updateRegionRequestDTO)
        {
           
            // Map DTO to Domain Model
            //var regionDomainModel = new Region
            //{
            //    Name = updateRegionRequestDTO.Name,
            //    Code = updateRegionRequestDTO.Code,
            //    RegionImageUrl = updateRegionRequestDTO.RegionImageUrl
            //};

            var regionDomainModel = mapper.Map<Region>(updateRegionRequestDTO);

            regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);
            if (regionDomainModel == null)
            {
                return NotFound();
            }

            // Map Domain Model back to DTO
            //var regionDTO = new RegionDTO
            //{
            //    Id = regionDomainModel.Id,
            //    Name = regionDomainModel.Name,
            //    Code = regionDomainModel.Code,
            //    RegionImageUrl = regionDomainModel.RegionImageUrl
            //};

            var regionDTO = mapper.Map<RegionDTO>(regionDomainModel);

            return Ok(regionDTO);
        }


        // DELETE : Delete Region
        // DELETE: https://localhost:portNumber/api/regions/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        //[Authorize(Roles = "Writer,Reader")]
        public async Task<IActionResult> DeleteRegion([FromRoute] Guid id)
        {
            // Check if region exists
            var existingRegionDomain = await regionRepository.DeleteAsync(id);
            if (existingRegionDomain == null)
            {
                return NotFound();
            }

            // Map Domain Model back to DTO
            //var regionDTO = new RegionDTO
            //{
            //    Id = existingRegionDomain.Id,
            //    Name = existingRegionDomain.Name,
            //    Code = existingRegionDomain.Code,
            //    RegionImageUrl = existingRegionDomain.RegionImageUrl
            //};

            var regionDTO = mapper.Map<RegionDTO>(existingRegionDomain);

            return Ok(regionDTO);
        }

    }
}
