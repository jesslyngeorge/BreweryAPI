using BreweryAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BreweryAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]

    [Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]

    public class BreweriesController : ControllerBase
    {
        private readonly IBreweryService _service;

        public BreweriesController(IBreweryService service)
        {
            _service = service;
        }

        [HttpGet]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> Get(string? search, string? sortBy, string? city)
        {
            try
            {

                if (!string.IsNullOrEmpty(search) && search.Length < 3)
                {
                    return BadRequest(new
                    {
                        message = "Please enter at least 3 characters for search"
                    });
                }

                var result = await _service.GetBreweriesAsync(search, sortBy, city, null, null);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [HttpGet]
        [MapToApiVersion("2.0")]
        [AllowAnonymous]
        public async Task<IActionResult> GetV2(string? search, string? sortBy, string? city)
        {

            if (!string.IsNullOrEmpty(search) && search.Length < 3)
            {
                return BadRequest(new
                {
                    message = "Please enter at least 3 characters for search"
                });
            }

            var result = await _service.GetBreweriesAsync(search, sortBy, city, null, null);


            var v2Data = result.Select(b => new BreweryV2Dto
            {
                Name = b.Name,
                Latitude = null,
                Longitude = null
            }).ToList();

            return Ok(v2Data);

        }

    }
}