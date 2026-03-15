using MePhim_BE_MTKPM.DTOs.Request.Movie;
using MePhim_BE_MTKPM.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MePhim_BE_MTKPM.Controllers
{
     [ApiController]
    [Route("api/movies")]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _MovieService;

        public MovieController(IMovieService movieService)
        {
            this._MovieService = movieService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] MovieFilterRequest filter)
        {
            var rs = await _MovieService.GetAllAsync(filter);
            return rs.Success ? Ok(rs.Data) : NotFound(rs.Message);
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var rs = await _MovieService.GetBySlugAsync(slug);
            return rs.Success ? Ok(rs.Data) : NotFound(rs.Message);
        }

        [HttpGet("recent")]
        public async Task<IActionResult> getRecent([FromQuery] int limit)
        {
            var rs = await _MovieService.GetRecentAsync(limit);
            return rs.Success ? Ok(rs.Data) : NotFound(rs.Message);
        }
        //search

        [HttpGet("search")]
        public async Task<IActionResult> search([FromQuery] string keyword)
        {
            var rs = await _MovieService.SearchAsync(keyword);
            return rs.Success ? Ok(rs.Data) : NotFound(rs.Message);
        }


    }
}
