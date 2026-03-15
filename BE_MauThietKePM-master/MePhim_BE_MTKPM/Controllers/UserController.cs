using Microsoft.AspNetCore.Mvc;
using MePhim_BE_MTKPM.DTOs.Request.User;
using MePhim_BE_MTKPM.DTOs.Response.Common;
using MePhim_BE_MTKPM.DTOs.Response.User;
using MePhim_BE_MTKPM.Services.Interfaces;

namespace MePhim_BE_MTKPM.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET api/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAllAsync();
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // GET api/users/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var result = await _userService.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        // PUT api/users/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateUserRequest request)
        {
            var result = await _userService.UpdateAsync(id, request);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // DELETE api/users/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _userService.DeleteAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // POST api/users/{id}/favorites/{slug}
        [HttpPost("{id}/favorites/{slug}")]
        public async Task<IActionResult> AddFavorite(string id, string slug)
        {
            var result = await _userService.AddFavoriteAsync(id, slug);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // DELETE api/users/{id}/favorites/{slug}
        [HttpDelete("{id}/favorites/{slug}")]
        public async Task<IActionResult> RemoveFavorite(string id, string slug)
        {
            var result = await _userService.RemoveFavoriteAsync(id, slug);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}